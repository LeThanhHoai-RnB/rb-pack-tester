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

    // 6. Ghép mảnh + dispatch (PORT parse-rt.ps1): frame = EF×8 | len | ver sn num idx | payload
    byte[] Frame(byte ver, byte sn, byte num, byte idx, byte[] pl) {
        var fr = new List<byte>(); for (int k = 0; k < 8; k++) fr.Add(0xEF);
        int ln = pl.Length + 6; fr.Add((byte)(ln & 0xFF)); fr.Add((byte)(ln >> 8));
        fr.Add(ver); fr.Add(sn); fr.Add(num); fr.Add(idx); fr.AddRange(pl); return fr.ToArray();
    }
    var m1 = SxRealtime.Scan(Frame(8, 0x2A, 1, 1, new byte[]{0x04,0x10, 1,2,3,4})).ToList();
    CHK(m1.Count == 1 && SxRealtime.KindOf(m1[0]) == RtKind.Bms, "scan 1 mảnh -> 0x1004");
    var two = Frame(8, 0x30, 2, 1, new byte[]{0x01,0x10, 0xAA,0xBB})
              .Concat(Frame(8, 0x30, 2, 2, new byte[]{0xCC,0xDD})).ToArray();
    var m2 = SxRealtime.Scan(two).ToList();
    CHK(m2.Count == 1 && m2[0].Cmd == 0x1001 && m2[0].Data.Length == 6
        && m2[0].Data[4] == 0xCC && m2[0].Data[5] == 0xDD, "ghép 2 mảnh SN=0x30 -> 0x1001");

    // 7. Bóc 0x3014 cửa sổ kênh (verify vs gdb-info.json: CH1=[390,320,53,-53,21000,-21000])
    var pay = new List<byte> { 0x14, 0x30, 0, 0, 0, 0, 0x01, 0x00 };   // cmd + ret + count=1
    pay.AddRange(new byte[] { 0x01, 0x00 });                          // Id = 1
    foreach (var v in new[] { 390.0, 320.0, 53.0, -53.0, 21000.0, -21000.0 })
        pay.AddRange(BitConverter.GetBytes(v));
    var win = SxGdb.DecodeChannelWindow(pay.ToArray());
    CHK(win.Count == 1 && win[0].Id == 1 && win[0].Vhigh == 390 && win[0].Vlow == 320
        && win[0].Imax == 53 && win[0].Imin == -53 && win[0].Pmax == 21000 && win[0].Pmin == -21000,
        "0x3014 DecodeChannelWindow CH1 khớp gdb-info.json");
    CHK(SxGdb.DecodeChannelWindow(pay.ToArray().AsSpan(0, 20).ToArray()).Count == 0, "0x3014 record ngắn -> rỗng");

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
            // Cửa sổ áp/dòng/công suất từng kênh (0x3014)
            var cw = gdb.Read(SxCmd.GdbChannelWin);
            if (cw != null)
            {
                var wins = SxGdb.DecodeChannelWindow(SxGdb.PayloadFromBody(cw));
                if (wins.Count > 0) { Console.WriteLine("  0x3014 cửa sổ kênh:"); foreach (var w in wins) Console.WriteLine($"    {w}"); }
                else Console.WriteLine($"  0x3014 ({cw.Length}B): chưa bóc được (kiểm offset thật).");
            }
        }
    }
    // 2) LifeSync (10001) + nghe realtime UDP 10000
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(secs));
    using var pinger = new SxLifesyncPinger();
    using var life = new SxLifesync(10000);
    if (pinger.Connect(ip)) Console.WriteLine("  10001: LifeSync đang gửi nhịp 3s…");
    else Console.WriteLine("  10001: KHÔNG kết nối (chỉ nghe UDP thụ động).");
    int n = 0; var cap = new List<byte>();
    var listen = life.Listen((src, dg) => { n++; lock (cap) cap.AddRange(dg); }, cts.Token);
    var ping = pinger.Ping(TimeSpan.FromSeconds(3), cts.Token);
    Console.WriteLine($"  …nghe realtime {secs}s (Ctrl+C để dừng sớm)");
    try { await Task.WhenAll(listen, ping); } catch { }
    byte[] capBuf; lock (cap) capBuf = cap.ToArray();
    var msgs = SxRealtime.Scan(capBuf).ToList();
    Console.WriteLine($"  {n} datagram -> {msgs.Count} message (đã ghép mảnh).");
    PrintDecoded(msgs);
    return 0;
}

static void PrintDecoded(List<SxMessage> msgs)
{
    foreach (var g in msgs.GroupBy(m => m.Cmd).OrderBy(g => g.Key))
        Console.WriteLine($"    0x{g.Key:X4}: {g.Count()} msg");
    var last1001 = msgs.LastOrDefault(m => m.Cmd == 0x1001);
    if (last1001 != null)
    {
        Console.WriteLine("  0x1001 kênh (gần nhất):");
        foreach (var c in SxRealtime.Decode1001(last1001))
            Console.WriteLine($"    CH{c.Ch} {c.StatusName} V={c.V:F3} I={c.I:F3} T={c.T:F1} DC=0x{c.DcAlarm:X} step={c.StepId}/{c.StepNum}");
    }
    var bms = msgs.LastOrDefault(m => m.Cmd == 0x1004);
    if (bms != null) Console.WriteLine($"  0x1004 BMS: {(SxRealtime.BmsNoPack(bms) ? "KHÔNG pack (cell=-1)" : "có pack")}");
}

static int ParseFile(string path)
{
    if (!File.Exists(path)) { Console.WriteLine($"không thấy file: {path}"); return 1; }
    var msgs = SxRealtime.Scan(File.ReadAllBytes(path)).ToList();
    Console.WriteLine($"[parse] {path}: {msgs.Count} message");
    PrintDecoded(msgs);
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
if (a.Contains("--parse"))
{
    int i = a.IndexOf("--parse");
    if (i + 1 >= a.Count) { Console.WriteLine("dùng: --parse <udp-raw.bin>"); return 1; }
    return ParseFile(a[i + 1]);
}
if (a.Contains("--monitor"))
    return await Monitor(IpArg(a) ?? "192.168.1.20", IntArg(a, "--secs", 15));
Console.WriteLine("dùng: --selftest | --parse <bin> | --monitor <ip> [--secs N] | --dashboard [--monitor <ip>] [--demo] [--port N] [--secs N]");
return 0;
