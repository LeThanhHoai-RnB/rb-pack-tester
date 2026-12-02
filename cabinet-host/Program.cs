// Program.cs — P0 app thay Haosen: monitor CHỈ ĐỌC tủ Sinexcel. CLEAN-ROOM Red-Blue.
//   rb-cabinet-host --selftest            # kiểm codec (không cần tủ)
//   rb-cabinet-host --monitor <ip> [--secs N]   # đọc version + nghe realtime (mặc định ip 192.168.1.20)
using System.Text;
using RbCabinetHost;

static int SelfTest()
{
    int fails = 0;
    void CHK(bool ok, string m) { if (!ok) { Console.WriteLine("  FAIL: " + m); fails++; } }

    // 1. Khung yêu-cầu-đọc 0x3020 khớp mẫu đã xác minh trên tủ
    byte[] f = SxFrame.BuildRead((ushort)SxCmd.GdbVersion, 0x2A);
    byte[] want = { 0xEF,0xEF,0xEF,0xEF,0xEF,0xEF,0xEF,0xEF, 0x0A,0x00,
                    0x00,0x2A,0x01,0x01,0x20,0x30,0x00,0x00, 0xEE,0xEE };
    CHK(f.AsSpan().SequenceEqual(want), "BuildRead(0x3020,0x2A) khớp khung thật");

    // 2. Round-trip parse
    int used = SxFrame.TryParse(f, out var body, out var trl);
    CHK(used == f.Length && trl, "TryParse độ dài + trailer");
    CHK(SxFrame.CmdOf(body) == 0x3020, "CmdOf = 0x3020");
    CHK(body.Length == 8 && body[1] == 0x2A, "body đúng (sn=0x2A)");

    // 3. Chưa đủ byte -> 0 ; header sai -> -1
    CHK(SxFrame.TryParse(f.AsSpan(0, 12), out _, out _) == 0, "thiếu byte -> 0");
    CHK(SxFrame.TryParse(new byte[]{1,2,3,4,5,6,7,8,9,10,11,12}, out _, out _) == -1, "header sai -> -1");

    // 4. Lệnh GHI bị từ chối dựng khung
    bool threw = false;
    try { SxFrame.BuildRead((ushort)SxCmd.FileStart, 1); } catch { threw = true; }
    CHK(threw && SxReadable.IsWrite(0x0301), "từ chối dựng khung GHI 0x0301");

    // 5. Giải mã DC alarm (bit 51 E52 + bit 60 mất nguồn)
    long mask = (1L << 51) | (1L << 60);
    var names = DcAlarm.Decode(mask).ToList();
    CHK(names.Any(n => n.Contains("E52")) && names.Any(n => n.Contains("mất nguồn")), "DcAlarm decode bit51+bit60");

    // 6. Phân loại realtime (cấu trúc từ capture thật) + phát hiện BMS no-pack
    byte[] rtHdr(byte sub) => new byte[] { 0x08, 0x2A, 0x01, 0x01, sub, 0x10, 0x04, 0x00 };
    CHK(SxRealtime.Classify(rtHdr(0x01)) == RtKind.PerChannel, "classify 0x1001");
    CHK(SxRealtime.Classify(rtHdr(0x02)) == RtKind.Aux,        "classify 0x1002");
    CHK(SxRealtime.Classify(rtHdr(0x04)) == RtKind.Bms,        "classify 0x1004");
    var bmsNo = rtHdr(0x04).Concat(BitConverter.GetBytes(-1.0)).Concat(BitConverter.GetBytes(-1.0)).ToArray();
    var bmsYes = rtHdr(0x04).Concat(BitConverter.GetBytes(3.7)).Concat(BitConverter.GetBytes(3.65)).ToArray();
    CHK(SxRealtime.BmsNoPack(bmsNo) && !SxRealtime.BmsNoPack(bmsYes), "BMS no-pack (cell -1.0)");

    Console.WriteLine(fails == 0 ? "== PASS ==" : $"== {fails} FAIL ==");
    return fails == 0 ? 0 : 1;
}

static string Ascii(byte[] b)
{
    var sb = new StringBuilder(); var run = new StringBuilder();
    void flush() { if (run.Length >= 4) { sb.Append(run); sb.Append(' '); } run.Clear(); }
    foreach (var c in b) { if (c >= 0x20 && c < 0x7F) run.Append((char)c); else flush(); }
    flush(); return sb.ToString().Trim();
}
static string Hex(byte[] b, int max = 48)
    => string.Join(" ", b.Take(max).Select(x => x.ToString("X2"))) + (b.Length > max ? $" …(+{b.Length - max})" : "");

static async Task<int> Monitor(string ip, int secs)
{
    Console.WriteLine($"[monitor CHỈ ĐỌC] tủ {ip}  (an toàn: không gửi lệnh ghi)");
    // 1) Đọc version qua DevGdb 10004
    using (var gdb = new SxTcp())
    {
        if (!gdb.Connect(ip, 10004))
            Console.WriteLine("  10004: KHÔNG kết nối (tủ/đường link?).");
        else
        {
            var body = gdb.Read(SxCmd.GdbVersion);
            if (body is null) Console.WriteLine("  0x3020: không có đáp (timeout).");
            else { Console.WriteLine($"  0x3020 version ({body.Length}B): {Hex(body)}");
                   var s = Ascii(body); if (s.Length > 0) Console.WriteLine($"    chuỗi: {s}"); }
        }
    }
    // 2) LifeSync (10001) + nghe realtime UDP 10000
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(secs));
    using var pinger = new SxLifesyncPinger();
    using var life = new SxLifesync(10000);
    if (pinger.Connect(ip)) Console.WriteLine("  10001: LifeSync đang gửi nhịp 3s…");
    else Console.WriteLine("  10001: KHÔNG kết nối (chỉ nghe UDP thụ động).");
    int n = 0;
    var listen = life.Listen((src, dg) =>
    {
        n++;
        if (n <= 25)
        {
            int used = SxFrame.TryParse(dg, out var b, out _);
            var kind = used > 0 ? SxRealtime.Classify(b) : RtKind.Unknown;
            string extra = kind == RtKind.Bms ? (SxRealtime.BmsNoPack(b) ? "  [KHÔNG pack: BMS=-1]" : "  [có pack]") : "";
            Console.WriteLine($"  UDP #{n} {src} {dg.Length}B  {kind}{extra}");
        }
    }, cts.Token);
    var ping = pinger.Ping(TimeSpan.FromSeconds(3), cts.Token);
    Console.WriteLine($"  …nghe realtime {secs}s (Ctrl+C để dừng sớm)");
    try { await Task.WhenAll(listen, ping); } catch { }
    Console.WriteLine($"  Tổng {n} gói realtime. (Giải mã field 0x1001/0x1004 = bước P0 kế, cần capture thật để chốt offset.)");
    return 0;
}

static string? IpArg(List<string> a)
{
    int i = a.IndexOf("--monitor");
    return (i >= 0 && i + 1 < a.Count && !a[i + 1].StartsWith("--")) ? a[i + 1] : null;
}
static int IntArg(List<string> a, string flag, int def)
{
    int i = a.IndexOf(flag);
    return (i >= 0 && i + 1 < a.Count && int.TryParse(a[i + 1], out var v)) ? v : def;
}

// ---- entry ----
var a = args.ToList();
if (a.Count == 0 || a.Contains("--selftest")) return SelfTest();
if (a.Contains("--dashboard"))
{
    string? ip = IpArg(a);
    bool demo = a.Contains("--demo") || ip is null;
    return await Dashboard.Run(ip, IntArg(a, "--port", 8080), IntArg(a, "--secs", 120), demo);
}
if (a.Contains("--monitor"))
    return await Monitor(IpArg(a) ?? "192.168.1.20", IntArg(a, "--secs", 15));
Console.WriteLine("dùng: --selftest | --monitor <ip> [--secs N] | --dashboard [--monitor <ip>] [--demo] [--port N] [--secs N]");
return 0;
