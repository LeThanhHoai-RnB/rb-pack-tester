// RigMulti.cs — Chạy NHIỀU kênh trong MỘT tiến trình, dùng chung 1 card PCI-1734 + 1 E-STOP. CLEAN-ROOM Red-Blue.
// Lý do: driver DAQNavi độc quyền card theo tiến trình (test 08/12/2026: tiến trình 2 báo "device not available").
// Bậc 1 (an toàn): CHỈ BMS (BMS+/KL15 + rest-bus + đọc), KHÔNG HV, KHÔNG crash-PWM (crash chỉ cần cho pha HV).
//   -> mỗi kênh một luồng, một PORT DO riêng (kênh n = port n−1), một cổng CANET riêng; card ghi có khoá đa luồng.
// Bậc 2 (sạc/HV song song) là mốc an toàn riêng, CHƯA làm ở đây.
using System.Collections.Concurrent;

namespace RbCabinetHost;

public static class RigMulti
{
    public static int RunBmsMulti(int[] channels, int secs, string profilePath, string dbcPath)
    {
#if RB_DAQNAVI && RB_SERIAL
        if (channels.Length == 0) { Console.WriteLine("[rig-bms-multi] không có kênh hợp lệ (1..4)."); return 1; }

        // rest-bus từ profile (JSON có chú thích) — dùng chung cho mọi kênh
        var frames = new List<(uint id, int period, byte[] init, bool protect, string name)>();
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(profilePath),
                new System.Text.Json.JsonDocumentOptions { CommentHandling = System.Text.Json.JsonCommentHandling.Skip, AllowTrailingCommas = true });
            System.Text.Json.JsonElement? rb = null;
            void Find(System.Text.Json.JsonElement e)
            {
                if (rb != null) return;
                if (e.ValueKind == System.Text.Json.JsonValueKind.Object)
                    foreach (var p in e.EnumerateObject()) { if (p.NameEquals("RestBus") && p.Value.ValueKind == System.Text.Json.JsonValueKind.Array) { rb = p.Value; return; } Find(p.Value); }
                else if (e.ValueKind == System.Text.Json.JsonValueKind.Array) foreach (var x in e.EnumerateArray()) Find(x);
            }
            Find(doc.RootElement);
            if (rb == null) { Console.WriteLine("  profile không có RestBus."); return 1; }
            foreach (var f in rb.Value.EnumerateArray())
            {
                if (f.TryGetProperty("Enabled", out var en) && en.ValueKind == System.Text.Json.JsonValueKind.False) continue;
                var init = f.GetProperty("InitHex").GetString()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(h => Convert.ToByte(h, 16)).ToArray();
                bool prot = !(f.TryGetProperty("Protection", out var pr) && pr.GetString() == "none");
                frames.Add((f.GetProperty("Id").GetUInt32(), f.GetProperty("PeriodMs").GetInt32(), init, prot, f.GetProperty("Name").GetString() ?? ""));
            }
        }
        catch (Exception ex) { Console.WriteLine($"  LỖI đọc profile {profilePath}: {ex.Message}"); return 1; }

        Pci1734Daq dio;
        try { dio = new Pci1734Daq(); } catch (Exception ex) { Console.WriteLine($"  LỖI mở card: {ex.Message} (SystemPlatform/HSBT còn giữ?)"); return 1; }
        using (dio)
        using (var estop = new SerialEstop())
        {
            var guard = new SafetyGuard(estop); var pci = new Pci1734Do(dio, guard);
            System.Threading.Thread.Sleep(300);
            Console.WriteLine($"[rig-bms-multi] kênh {string.Join(",", channels)} — MỘT tiến trình, MỘT card dùng chung, mỗi kênh một luồng + một port DO + một cổng CANET. KHÔNG HV, KHÔNG crash-PWM. E-STOP chung {secs}s.");
            Console.WriteLine($"  card={dio.Name}, E-STOP nhả/an toàn = {estop.EstopOk}; rest-bus {frames.Count} khung");
            dio.AllZero();
            if (!guard.Arm()) { Console.WriteLine("  KHÔNG ARM (E-STOP nhấn/đứt/không echo) -> dừng. [fail-safe]"); return 2; }

            var results = new ConcurrentDictionary<int, string>();
            var threads = channels.Select(ch => new System.Threading.Thread(() => RunOneBms(ch, secs, frames, dbcPath, dio, pci, guard, results)) { IsBackground = false, Name = $"bms-ch{ch}" }).ToList();
            foreach (var t in threads) t.Start();
            foreach (var t in threads) t.Join();

            dio.AllZero();   // dọn cuối: cả card về 0 [fail-safe]
            Console.WriteLine("  [fail-safe] mọi KL15/BMS+ OFF, 32 DO = 0.");
            Console.WriteLine("  KẾT QUẢ:");
            bool allOk = true;
            foreach (var ch in channels) { string r = results.GetValueOrDefault(ch, "(không có kết quả)"); if (!r.Contains("ONLINE")) allOk = false; Console.WriteLine($"    A9-{ch}: {r}"); }
            Console.WriteLine(allOk ? "  => TẤT CẢ kênh BMS online cùng lúc trong MỘT tiến trình." : "  => Có kênh chưa thấy BMS (xem từng dòng).");
            return 0;
        }
#else
        Console.WriteLine("[rig-bms-multi] cần build -p:RbDaqnavi=true -p:RbSerial=true"); return 1;
#endif
    }

#if RB_DAQNAVI && RB_SERIAL
    private static void RunOneBms(int ch, int secs,
        List<(uint id, int period, byte[] init, bool protect, string name)> frames,
        string dbcPath, Pci1734Daq dio, Pci1734Do pci, SafetyGuard guard, ConcurrentDictionary<int, string> results)
    {
        string canIp = ch <= 2 ? "10.227.234.5" : "10.227.234.6";
        int p1 = ch % 2 == 1 ? 4001 : 4003;                 // mỗi kênh một cổng CANET (bus điều khiển)
        try
        {
            using var bus1 = new CanetTcp(canIp, p1, 0);
            if (!bus1.Connect(4000)) { results[ch] = $"CANET {canIp}:{p1} LỖI nối"; return; }
            pci.SetLine(ch, ChLine.BmsPower, true);           // BMS+ (port riêng của kênh — ghi có khoá)
            System.Threading.Thread.Sleep(1500);
            pci.SetLine(ch, ChLine.Kl15, true);               // KL15
            var due = new long[frames.Count]; var rc = new byte[frames.Count];
            var seen = new SortedDictionary<uint, int>(); long sent = 0, t0 = Environment.TickCount64; long firstRx = -1; bool bms215 = false;
            while (Environment.TickCount64 - t0 < secs * 1000L)
            {
                if (!guard.WriteAllowed()) { results[ch] = "E-STOP mất an toàn -> dừng"; break; }
                long now = Environment.TickCount64 - t0;
                for (int i = 0; i < frames.Count; i++)
                {
                    if (now < due[i]) continue;
                    var f = frames[i]; var d = (byte[])f.init.Clone();
                    if (f.protect && d.Length == 8) { d[1] = (byte)((d[1] & 0xF0) | (rc[i] & 0x0F)); d[0] = Crc8.J1850Xor(d.AsSpan(1)); rc[i] = (byte)((rc[i] + 1) & 0x0F); }
                    bus1.Send(f.id, d, f.id > 0x7FF); due[i] = now + f.period; sent++;
                }
                foreach (var fr in bus1.ReadFrames(1)) { seen[fr.id] = seen.GetValueOrDefault(fr.id) + 1; if (firstRx < 0) firstRx = now; if (fr.id == 0x215) bms215 = true; }
            }
            if (!results.ContainsKey(ch))
                results[ch] = $"nhận {seen.Values.Sum()} khung / {seen.Count} ID; BMS {(bms215 ? "ONLINE (có 0x215)" : "chưa thấy 0x215")}; khung đầu {(firstRx >= 0 ? firstRx + " ms" : "—")}; phát {sent}";
        }
        catch (Exception ex) { results[ch] = "LỖI: " + ex.Message; }
        finally
        {
            try { pci.SetLine(ch, ChLine.Kl15, false); } catch { }
            System.Threading.Thread.Sleep(500);
            try { dio.ZeroChannel(ch); } catch { }           // dọn CHỈ port của kênh này (không đụng kênh khác đang chạy)
        }
    }
#endif
}
