// Dashboard.cs — Dashboard web CHỈ ĐỌC (P0) cho app thay Haosen. CLEAN-ROOM Red-Blue.
// .NET HttpListener (stdlib). --demo: dữ liệu giả để xem UI không cần tủ.
// Thật: đọc version (0x3020) + đếm/nhịp realtime UDP 10000 (giải mã field = P0 kế, cần capture).
using System.Net;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

public sealed class ChanRow { public int Ch { get; set; } public string Status { get; set; } = "—";
    public double V { get; set; } public double I { get; set; } public double T { get; set; }
    public string Step { get; set; } = "—"; public string Alarm { get; set; } = "—";
    public string Limit { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore] public int Tick;
    public List<double> VHist { get; set; } = new(); public List<double> SocHist { get; set; } = new();  // D2 xu hướng
    public void Push(double v, double soc) { Add(VHist, v); Add(SocHist, soc); }
    private static void Add(List<double> l, double x) { l.Add(x); if (l.Count > 60) l.RemoveAt(0); } }

public sealed class SxState
{
    public bool Connected { get; set; }
    public bool Demo { get; set; }
    public string Ip { get; set; } = "";
    public string Version { get; set; } = "";
    public long RtCount { get; set; }
    public double RtRateHz { get; set; }
    public string LastRt { get; set; } = "—";
    public List<ChanRow> Channels { get; set; } = new();
    public List<string> LastFrames { get; set; } = new();
    public string Note { get; set; } = "";
    public RigLiveState? Rig { get; set; }     // lần chạy hv/charge mới nhất đang chạy (để giữ tương thích phần hiển thị cũ)
    public List<RigLiveState> Rigs { get; set; } = new();   // mọi kênh đang chạy/vừa xong (nhiều kênh song song in-process)
}

public static class Dashboard
{
    private static readonly SxState S = new();
    private static readonly object Lock = new();
    private static long _rtWindowStart, _rtWindowCount;

    // ── Một kết nối duy nhất tới tủ (10001): nhịp sống + lệnh điều khiển đi chung, như phần mềm gốc ──
    private static SxTcpWriter? _w; private static readonly object WLock = new();

    /// <summary>ISxWriter dùng chung cho chuỗi sạc in-process (ChargeManager): khoá WLock quanh Send/Poll trên _w (ping loop
    /// tái tạo _w khi tủ ngắt). Nhiều kênh gửi chung một kết nối; cabinet là server nên nhận lệnh theo kênh.</summary>
    private sealed class LiveCabWriterImpl : ISxWriter
    {
        public string Name => "SX-WRITE live(dashboard):10001";
        public byte Send(ushort cmd, byte[] payload) { lock (WLock) { if (_w == null) throw new InvalidOperationException("giao diện chưa nối tủ (10001)"); return _w.Send(cmd, payload); } }
        public SxAck? Poll(ushort cmd, byte sn) { lock (WLock) return _w?.Poll(cmd, sn); }
    }
    public static ISxWriter LiveCabWriter { get; } = new LiveCabWriterImpl();
    private static readonly SemaphoreSlim CmdGate = new(1, 1);
    private static readonly Dictionary<int, ChannelRt> Rt = new();
    private static string _ip = "";
    /// <summary>Các lệnh ghi cho phép đi qua cổng nội bộ của giao diện (đều đã chạy thật trên tủ 07/12/2026).</summary>
    private static readonly HashSet<ushort> Allowed = new() { 0x0211, 0x0202, 0x0301, 0x0302, 0x0303, 0x0304, 0x0310, 0x030D,
        0x0305 };   // 0x0306 (Reset) và 0x0106 bị CẤM ở mọi lối: xem SxReadable.IsForbidden

    public sealed class CmdStep { public int Cmd { get; set; } public string PayloadHex { get; set; } = ""; public int AckMs { get; set; } = 3000;
        public int WatchMs { get; set; } public string Label { get; set; } = ""; public bool Always { get; set; }
        /// <summary>Bỏ qua bước này nếu kênh đang ở đúng trạng thái này (vd đã Pause thì không gửi Pause nữa).</summary>
        public string SkipIfStatus { get; set; } = ""; }
    public sealed class CmdScript { public int Ch { get; set; } public List<CmdStep> Steps { get; set; } = new();
        /// <summary>Trạng thái kênh mà chuỗi lệnh này không được gửi (phần mềm gốc cũng chặn ở giao diện).</summary>
        public List<string> DenyStatus { get; set; } = new(); }

    private static int _port = 8080; private static readonly SemaphoreSlim OpGate = new(1, 1);
    /// <summary>Nút bấm trên giao diện: chạy đúng đường của dòng lệnh --rig-charge (cùng kiểm tra, cùng E-STOP), trả lại nhật ký.</summary>
    private static string RunOp(string op, int ch, int step = 2, string? restFlow = null, bool pauseAfter = false)
    {
        // Reset (0x0306) đã bỏ khỏi giao diện: tủ thật trả mã 2-15 cả 3 lần thử 07/12/2026, chưa rõ tham số; vẫn còn ở dòng lệnh --stage reset.
        if (op is not ("start" or "stop" or "clear" or "hold" or "resume" or "jump")) return "  thao tác không hỗ trợ\n";
        if (ch < 1 || ch > 4) return "  sai số kênh\n";
        if (!OpGate.Wait(0)) return "  ĐANG chạy một thao tác khác -> từ chối.\n";
        var old = Console.Out; var sw = new StringWriter();
        try
        {
            Console.SetOut(sw);
            var args = new List<string> { "--rig-charge", ch.ToString(), "--stage", op, "--go", "--via-port", _port.ToString() };
            if (op == "start" && restFlow != null) { args.Add("--rest-flow"); args.Add(restFlow); }
            else if (op is "start" or "reset") { args.Add("--rest-steps"); args.Add("3"); }       // 3 bước nghỉ để có đích cho Nhảy bước
            if (op == "start" && pauseAfter) args.Add("--pause-after");
            if (op == "jump") { args.Add("--step"); args.Add(Math.Clamp(step, 1, 99).ToString()); }
            InProcOp = true;
            int rc = RigCharge.Run(args);
            sw.WriteLine($"  (mã kết thúc {rc})");
        }
        catch (Exception ex) { sw.WriteLine($"  lỗi: {ex.Message}"); }
        finally { InProcOp = false; Console.SetOut(old); OpGate.Release(); }
        var txt = sw.ToString(); Console.Write(txt);
        // không đưa đường dẫn/giới hạn hồ sơ pack ra màn hình
        return string.Join("\n", txt.Split('\n').Where(l => !l.Contains("OCV") && !l.Contains("hồ sơ")));
    }

    private static string RtText(int ch)
    { lock (Lock) return Rt.TryGetValue(ch, out var r) ? $"{r.StatusName} V={r.V:F2} I={r.I:F3} DC=0x{r.DcAlarm:X} AC=0x{r.AcAlarm:X} step={r.StepId}/{r.StepNum} event={r.EventLog}" : "(không có realtime)"; }

    /// <summary>Chạy chuỗi lệnh ghi trên kết nối của giao diện. Mọi lệnh qua SafetyGuard (E-STOP). Bước Always (Stop) luôn được gửi.</summary>
    /// <summary>true trong lúc RunOp đang chạy trong CHÍNH tiến trình này (OpGate bảo đảm mỗi lúc một thao tác): chuỗi lệnh được
    /// trao thẳng cho RunScript, không vòng qua HTTP /api/run — cổng đó bị khóa khi chạy trong console (HttpCmdOff).</summary>
    internal static volatile bool InProcOp;
    internal static string RunScriptInProc(CmdScript sc) => RunScript(sc);
    private static string RunScript(CmdScript sc)
    {
        var log = new StringBuilder(); void L(string x) => log.AppendLine(x);
#if RB_SERIAL
        if (!CmdGate.Wait(0)) return "  ĐANG chạy một chuỗi lệnh khác -> từ chối.\n  KẾT QUẢ: LỖI\n";
        try
        {
            if (sc.Steps.Count == 0 || sc.Steps.Any(x => !Allowed.Contains((ushort)x.Cmd) || SxReadable.IsForbidden((ushort)x.Cmd))) { L("  Chuỗi có lệnh không nằm trong danh sách cho phép -> từ chối."); L("  KẾT QUẢ: LỖI"); return log.ToString(); }
            var busy = System.Diagnostics.Process.GetProcesses().Select(p => { try { return p.ProcessName; } catch { return ""; } })
                .Where(n => n.Contains("HSBT", StringComparison.OrdinalIgnoreCase) || n.Contains("SystemPlatform", StringComparison.OrdinalIgnoreCase)).Distinct().ToList();
            if (busy.Count > 0) { L($"  ĐANG CHẠY phần mềm gốc ({string.Join(", ", busy)}) -> từ chối."); L("  KẾT QUẢ: LỖI"); return log.ToString(); }
            SxTcpWriter? w; lock (WLock) w = _w;
            if (w == null) { L("  Giao diện chưa nối được tủ (10001) -> không gửi."); L("  KẾT QUẢ: LỖI"); return log.ToString(); }
            SafetyGuard guard; try { guard = RigEstop.Guard; } catch (Exception ex) { L("  KHÔNG mở được E-STOP COM5: " + ex.Message); L("  KẾT QUẢ: LỖI"); return log.ToString(); }   // một E-STOP dùng chung cả tiến trình (RigEstop)
            L($"  E-STOP: {RigEstop.EstopInfo}");
            if (!guard.Arm()) { L("  KHÔNG ARM (E-STOP) -> dừng. [fail-safe]"); L("  KẾT QUẢ: LỖI"); return log.ToString(); }
            L($"  realtime kênh {sc.Ch}: {RtText(sc.Ch)}");
            lock (Lock) if (!Rt.ContainsKey(sc.Ch)) { L("  Không có realtime -> không gửi lệnh ghi."); L("  KẾT QUẢ: LỖI"); return log.ToString(); }
            { ChannelRt? r0; lock (Lock) Rt.TryGetValue(sc.Ch, out r0);
              if (r0 != null && sc.DenyStatus.Contains(r0.StatusName)) { L($"  Kênh đang {r0.StatusName}: lệnh này chỉ dùng khi quy trình đang chạy / tạm dừng -> KHÔNG gửi gì."); L("  KẾT QUẢ: LỖI"); return log.ToString(); } }
            var gw = new GuardedWriter(w, guard); bool failed = false;
            foreach (var st in sc.Steps)
            {
                if (failed && !st.Always) continue;
                if (st.SkipIfStatus.Length > 0) { ChannelRt? r1; lock (Lock) Rt.TryGetValue(sc.Ch, out r1); if (r1 != null && r1.StatusName == st.SkipIfStatus) { L($"  (kênh đã {r1.StatusName} -> bỏ qua {st.Label})"); continue; } }
                ushort cmd = (ushort)st.Cmd; SxAck? ack = null; long ts = Environment.TickCount64;
                try
                {
                    byte sn; var pl = Convert.FromHexString(st.PayloadHex);
                    lock (WLock) sn = gw.Send(cmd, pl);
                    L($"  -> 0x{cmd:X4} {st.Label} sn={sn} ({pl.Length} B)");
                    while (ack == null && Environment.TickCount64 - ts < st.AckMs) { lock (WLock) ack = gw.Poll(cmd, sn); if (ack == null) Thread.Sleep(20); }
                }
                catch (Exception ex) { L($"  !! lỗi khi gửi/chờ 0x{cmd:X4}: {ex.Message}"); failed = true; continue; }
                L(ack == null ? $"  <- KHÔNG trả lời sau {(Environment.TickCount64 - ts) / 1000}s" : $"  <- 0x{cmd:X4} {ack} sau {Environment.TickCount64 - ts} ms");
                if (ack is not { Ok: true }) { failed = true; continue; }
                long te = Environment.TickCount64; string last = "";
                while (Environment.TickCount64 - te < st.WatchMs)
                {
                    string cur = RtText(sc.Ch);
                    if (cur != last) { L($"  [sau {st.Label} +{(Environment.TickCount64 - te) / 1000.0:F1}s] {cur}"); last = cur; }
                    ChannelRt? r; lock (Lock) Rt.TryGetValue(sc.Ch, out r);
                    if (r != null && (Math.Abs(r.I) > 1 || r.V > 60) && !st.Always) { L($"  !! đầu ra có điện bất ngờ (V={r.V:F1} I={r.I:F2}) -> dừng chuỗi"); failed = true; break; }
                    if (!guard.WriteAllowed()) { L("  !! E-STOP/guard không còn cho phép -> dừng chuỗi"); failed = true; break; }
                    Thread.Sleep(100);
                }
            }
            L($"  cuối cùng: {RtText(sc.Ch)}");
            L(failed ? "  KẾT QUẢ: LỖI" : "  KẾT QUẢ: OK");
        }
        finally { CmdGate.Release(); }
#else
        L("  Bản build này không có E-STOP (cần -p:RbSerial=true) -> không gửi lệnh ghi."); L("  KẾT QUẢ: LỖI");
#endif
        return log.ToString();
    }

    /// <summary>true khi chạy trong console (--console --live): cổng này chỉ để XEM, lệnh tới tủ phải đi qua console (đăng nhập, vai trò, duyệt model, nhật ký).</summary>
    public static bool HttpCmdOff;
    public static async Task<int> Run(string? ip, int port, int secs, bool demo)
    {
        S.Demo = demo; S.Ip = ip ?? "";
        for (int c = 0; c < 4; c++) S.Channels.Add(new ChanRow { Ch = c + 1 });
        S.Note = demo ? "DEMO — dữ liệu giả, không nối tủ."
                      : "Thật — CHỈ ĐỌC. Giải mã field realtime (0x1001/0x1004) là P0 kế, cần capture để chốt offset.";

        using var cts = RunLife.UntilIdleAfter(secs);   // hết giờ mà còn lần chạy pack -> giữ kết nối tủ tới khi xong
        var bg = demo ? DemoLoop(cts.Token) : WaitLinkThenReal(ip ?? "192.168.1.20", cts.Token);
        var http = Serve(port, cts.Token);
        Console.WriteLine($"[dashboard] http://localhost:{port}/  ({(demo ? "DEMO" : "tủ " + ip)}) — {secs}s");
        try { await Task.WhenAll(bg, http); } catch { }
        return 0;
    }

    /// <summary>Nấc hv/charge dòng lệnh đang giữ kết nối tủ thì chờ nó xong rồi mới nối (không chen vào kết nối 10001 dùng chung).</summary>
    private static async Task WaitLinkThenReal(string ip, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            bool told = false;
            while (!ct.IsCancellationRequested && CabinetLinkLock.HeldByOther())
            {
                if (!told) { told = true; Console.WriteLine("[dashboard] một lần chạy hv/charge bằng dòng lệnh đang giữ kết nối tủ -> nhả kết nối, chờ"); }
                lock (Lock) { S.Connected = false; S.RtRateHz = 0; }
                try { await Task.Delay(700, ct); } catch { return; }
            }
            if (ct.IsCancellationRequested) return;
            if (told) Console.WriteLine("[dashboard] lần chạy dòng lệnh đã xong -> nối lại tủ");
            // một phiên nối tủ; có tiến trình khác lấy khoá thì huỷ phiên (đóng TCP 10001 + UDP 10000) rồi quay lại chờ
            using var scts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            var watch = Task.Run(async () =>
            {
                while (!scts.IsCancellationRequested)
                {
                    if (CabinetLinkLock.HeldByOther()) { scts.Cancel(); break; }
                    try { await Task.Delay(500, scts.Token); } catch { break; }
                }
            });
            await RealLoop(ip, scts.Token);
            scts.Cancel(); try { await watch; } catch { }
        }
    }

    private static async Task DemoLoop(CancellationToken ct)
    {
        var rnd = new Random(1); string[] st = { "Charge", "Charge", "Rest", "Complete" };
        long t = 0;
        while (!ct.IsCancellationRequested)
        {
            lock (Lock)
            {
                S.Connected = true; S.Version = "DEMO M2587KDp241Up4.60-C8-S";
                S.RtCount = ++t; S.RtRateHz = 10; S.LastRt = DateTime.Now.ToString("HH:mm:ss");
                for (int c = 0; c < 4; c++)
                {
                    var r = S.Channels[c]; r.Status = st[c];
                    r.V = 350 + 70 * Math.Sin((t + c * 30) / 20.0); r.I = c == 3 ? 0 : 53;
                    r.T = 25 + 8 * Math.Sin((t + c * 15) / 30.0);
                    r.Step = $"{1 + (int)(t / 50) % 5}/5 t1 {t % 50}s";
                    r.Alarm = c == 2 && (t / 30) % 2 == 0 ? "E52 (工步启动超时)" : "—";
                    if (r.Limit.Length == 0) r.Limit = c == 2 ? "V -10–1100 · I -155–155" : "V 320–390 · I -53–53";
                }
                S.LastFrames.Insert(0, $"{S.LastRt}  demo 0x1001 ch{(t % 4) + 1} …");
                if (S.LastFrames.Count > 8) S.LastFrames.RemoveAt(8);
            }
            try { await Task.Delay(100, ct); } catch { break; }
        }
    }

    private static async Task RealLoop(string ip, CancellationToken ct)
    {
        try
        {
            using (var gdb = new SxTcp())
                if (gdb.Connect(ip, 10004))
                {
                    var b = gdb.Read(SxCmd.GdbVersion);
                    lock (Lock) { S.Connected = true; if (b != null) S.Version = AsciiOf(b); }
                    var cw = gdb.ReadIds(SxCmd.GdbChannelWin);     // cửa sổ giới hạn V/I/P từng kênh (0x3014)
                    if (cw != null)
                        lock (Lock)
                            foreach (var w in SxGdb.DecodeChannelWindow(SxGdb.PayloadFromBody(cw)))
                            {
                                var row = S.Channels.FirstOrDefault(x => x.Ch == w.Id);
                                if (row != null) row.Limit = $"V {w.Vlow:F0}–{w.Vhigh:F0} · I {w.Imin:F0}–{w.Imax:F0}";
                            }
                }
        }
        catch { }
        _rtWindowStart = Environment.TickCount64;
        _ip = ip;
        using var life = new SxLifesync(10000);
        var ping = Task.Run(async () =>
        {
            while (!ct.IsCancellationRequested)
            {
                lock (WLock)
                {
                    try
                    {
                        if (_w == null) { var nw = new SxTcpWriter(ip); if (nw.Connect(1500)) _w = nw; else nw.Dispose(); }
                        if (_w != null) { _w.LifeSync(); _w.Poll(0xFFFF, 0); }      // nhịp sống + hút trả lời
                    }
                    catch { try { _w?.Dispose(); } catch { } _w = null; }           // tủ ngắt -> lần sau nối lại
                }
                try { await Task.Delay(3000, ct); } catch { break; }
            }
            lock (WLock) { try { _w?.Dispose(); } catch { } _w = null; }
        });
        var cap = new List<byte>();
        var listen = life.Listen((src, dg) =>
        {
            lock (Lock)
            {
                S.Connected = true; S.RtCount++; _rtWindowCount++;
                long now = Environment.TickCount64;
                if (now - _rtWindowStart >= 1000)
                { S.RtRateHz = Math.Round(_rtWindowCount * 1000.0 / (now - _rtWindowStart), 1);
                  _rtWindowStart = now; _rtWindowCount = 0; }
                S.LastRt = DateTime.Now.ToString("HH:mm:ss");
            }
            lock (cap) cap.AddRange(dg);
        }, ct);
        var decode = DecodeLoop(cap, ct);
        try { await Task.WhenAll(ping, listen, decode); } catch { }
    }

    /// <summary>Lấy toàn bộ dữ liệu UDP đã nhận và XOÁ bộ đệm (không có gì mới -> mảng rỗng). Tách riêng để kiểm thử.</summary>
    public static byte[] TakeCap(List<byte> cap) { lock (cap) { if (cap.Count == 0) return Array.Empty<byte>(); var b = cap.ToArray(); cap.Clear(); return b; } }

    // Định kỳ ghép mảnh + bóc 0x1001/0x1004 -> cập nhật kênh.
    private static async Task DecodeLoop(List<byte> cap, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try { await Task.Delay(300, ct); } catch { break; }
            // LẤY RỒI XOÁ: mỗi vòng chỉ bóc dữ liệu MỚI nhận. Trước 09/12/2026 bộ đệm được giữ lại và bóc lại mỗi 300 ms, nên khi tủ NGỪNG gửi
            // realtime thì bản ghi cũ vẫn được "làm mới" liên tục -> chuỗi sạc chạy trong console không bao giờ thấy "mất realtime của tủ".
            byte[] buf = TakeCap(cap);
            if (buf.Length == 0) continue;
            var msgs = SxRealtime.Scan(buf).ToList();
            var last = msgs.LastOrDefault(m => m.Cmd == 0x1001);
            var bms = msgs.LastOrDefault(m => m.Cmd == 0x1004);
            if (last == null) continue;
            // lấy bản mới nhất của từng kênh thật (1..4); bỏ bản ghi rác từ gói chưa đủ/biến thể khác
            var chans = msgs.Where(m => m.Cmd == 0x1001).SelectMany(SxRealtime.Decode1001).Where(c => c.Ch >= 1 && c.Ch <= 4)
                .GroupBy(c => c.Ch).Select(g => g.Last()).ToList();
            if (chans.Count == 0) continue;
            lock (Lock)
            {
                foreach (var c in chans)
                {
                    Rt[c.Ch] = c;
                    var row = S.Channels.FirstOrDefault(x => x.Ch == c.Ch);
                    if (row == null) { row = new ChanRow { Ch = c.Ch }; S.Channels.Add(row); }
                    row.Status = c.StatusName; row.V = c.V; row.I = c.I; row.T = c.T;
                    if (++row.Tick % 3 == 0) row.Push(c.V, 0);          // xu hướng ~1 điểm/giây
                    row.Step = $"{c.StepId}/{c.StepNum} t{c.StepType} {c.RunMs / 1000:F0}s";
                    var al = DcAlarm.Decode(c.DcAlarm).ToList();
                    row.Alarm = al.Count > 0 ? string.Join(", ", al) : "—";
                }
                S.Note = "Thật — lệnh điều khiển chỉ nhận từ máy này (nút bấm hoặc dòng lệnh), đều qua E-STOP." +
                         (bms != null && SxRealtime.BmsNoPack(bms) ? " BMS: KHÔNG pack." : "");
            }
        }
    }

    // ── Cho console thống nhất chạy cùng tiến trình (--console --live): cùng một kết nối tới tủ, cùng đường lệnh có E-STOP ──
    public static bool LiveOn => _ip.Length > 0;
    /// <summary>Console đang giữ kết nối lệnh tới tủ và còn nhận realtime.</summary>
    public static bool CabinetConnected { get { lock (Lock) return S.Connected; } }
    public static string LiveStateJson() { lock (Lock) { ApplyRig(); return JsonSerializer.Serialize(S); } }
    /// <summary>Đang có lần chạy hv/charge bằng dòng lệnh: console không nối tủ, nên ô kênh lấy số đo tủ do lần chạy đó đọc.</summary>
    private static void ApplyRig()
    {   // nhiều kênh chạy sạc/HV song song (in-process): mỗi kênh một RigLive; phủ số đo tủ của từng kênh đang chạy lên ô kênh đó
        var all = RigLive.ReadAll(); S.Rigs = all;
        S.Rig = all.FirstOrDefault(r => !r.Done) ?? all.FirstOrDefault();
        foreach (var r in all)
        {
            if (r.Done) continue;
            var row = S.Channels.FirstOrDefault(x => x.Ch == r.Ch); if (row == null) continue;
            if (r.CabStatus != "") row.Status = r.CabStatus; if (r.CabV != null) row.V = r.CabV.Value; if (r.CabI != null) row.I = r.CabI.Value;
            if (r.TempMax != null) row.T = r.TempMax.Value; if (r.CabStep != "") row.Step = r.CabStep; S.LastRt = r.At;
        }
    }
    public static string LiveOp(string op, int ch, int step, string? restFlow = null, bool pauseAfter = false) => RunOp(op, ch, step, restFlow, pauseAfter);
    public static ChannelRt? LiveRt(int ch) { lock (Lock) return Rt.TryGetValue(ch, out var r) ? r : null; }

    private static readonly object CabLock = new(); private static string _cab = ""; private static long _cabAt;
    /// <summary>Thông tin CHỈ ĐỌC của tủ qua cổng 10004: module DC/AC + đuôi lịch sử cảnh báo. Giữ kết quả 5 s.</summary>
    public static string CabinetInfoJson(bool refresh)
    {
        lock (CabLock)
        {
            if (_cab != "" && (!refresh || Environment.TickCount64 - _cabAt < 5000)) return _cab;
            if (!refresh || !LiveOn) return "{\"at\":\"\",\"dc\":[],\"ac\":[],\"history\":[]}";
            try
            {
                using var gdb = new SxTcp();
                bool up = false; for (int k = 0; k < 3 && !up; k++) { up = gdb.Connect(_ip, 10004, 2000); if (!up) Thread.Sleep(400); }   // cổng đọc đôi khi từ chối lần nối đầu
                if (!up) return "{\"at\":\"\",\"error\":\"no_gdb\",\"dc\":[],\"ac\":[],\"history\":[]}";
                var dcb = gdb.ReadIds(SxCmd.GdbDcModule); var acb = gdb.ReadIds(SxCmd.GdbAcModule);
                var dc = dcb == null ? new() : SxGdb.DecodeDcModule(SxGdb.PayloadFromBody(dcb));
                var ac = acb == null ? new() : SxGdb.DecodeAcModule(SxGdb.PayloadFromBody(acb));
                var hb = gdb.ReadLargeGdb(SxCmd.GdbHistory); var hg = hb != null ? SxGdb.DecodeHistory(hb) : null;
                // bộ đệm vòng: ô sắp ghi = Next-1 (đo thật 07/12/2026: Next=151 thì bản mới nhất là #149, #150 là bản cũ nhất)
                var hist = hg == null ? new List<SxGdb.HistoryRecord>() : hg.Records.OrderBy(r => ((r.Index - (hg.Next - 1)) % Math.Max(1, hg.Size) + Math.Max(1, hg.Size)) % Math.Max(1, hg.Size)).TakeLast(40).Reverse().ToList();
                static string Who(string a) => long.TryParse(a, out var v) ? ((v >> 8) == 0x101 ? "module " + (v & 0xFF) : (v >> 4) == 0x1000 ? "kênh " + (v & 0xF) : v == 0x50000 ? "hệ thống" : "") : "";
                // SUY RA từ cấu trúc mã (chưa kiểm chứng bằng một sự kiện biết trước): 0x2NNNN = cảnh báo DC, NNNN = số bit trong bảng tên DC.
                static string HistName(string b) => long.TryParse(b, out var v) && (v >> 16) == 2 && (v & 0xFFFF) < 64 ? DcAlarm.Name((int)(v & 0xFFFF)) : "";
                static string Hx(string a) => long.TryParse(a, out var v) ? "0x" + v.ToString("X") : a;
                _cab = JsonSerializer.Serialize(new
                {
                    at = DateTime.Now.ToString("HH:mm:ss"),
                    dc = dc.Select(d => new { module = d.Module, comm = d.CommStatus, work = d.WorkState, temp = d.TempC, vbus = d.BusVolt, vbat = d.BatteryVolt, cur = d.Current, port = d.PortVolt,
                        alarm = "0x" + d.Alarm.ToString("X"), alarms = ModuleAlarm.DecodeDc(d.Alarm).ToList() }),
                    ac = ac.Select(m => new { module = m.Module, comm = m.CommStatus, vdc = m.DcVolt, idc = m.DcCurrent }),
                    history = hist.Select(r => new { index = r.Index, who = Who(r.CodeA), a = Hx(r.CodeA), b = Hx(r.CodeB), name = HistName(r.CodeB), start = r.Start, end = r.Open ? "" : r.End, flag = r.Flag }),
                });
                _cabAt = Environment.TickCount64;
            }
            catch (Exception e) { return JsonSerializer.Serialize(new { at = "", error = e.Message, dc = Array.Empty<int>(), ac = Array.Empty<int>(), history = Array.Empty<int>() }); }
            return _cab;
        }
    }

    // ── Hook cho demo ghép chuỗi (RunDemo cập nhật trạng thái + phục vụ web) ──
    public static void DemoMeta(string ver, string note)
    { lock (Lock) { S.Connected = true; S.Demo = false; S.Version = ver; S.Note = note; } }
    public static void DemoChannel(int ch, string status, double v, double i, double t, string step, string alarm = "—")
    {
        lock (Lock)
        {
            var r = S.Channels.FirstOrDefault(x => x.Ch == ch);
            if (r == null) { r = new ChanRow { Ch = ch }; S.Channels.Add(r); }
            r.Status = status; r.V = v; r.I = i; r.T = t; r.Step = step; r.Alarm = alarm;
            double soc = step.Contains("SOC=") && double.TryParse(new string(step.SkipWhile(c => c != '=').Skip(1).TakeWhile(char.IsDigit).ToArray()), out var sv) ? sv : 0;
            r.Push(v, soc);
            S.RtCount++; S.LastRt = DateTime.Now.ToString("HH:mm:ss");
        }
    }
    public static async Task ServeOnly(int port, int secs)
    { using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(secs)); try { await Serve(port, cts.Token); } catch { } }

    private static async Task Serve(int port, CancellationToken ct)
    {
        _port = port;
        using var http = new HttpListener();
        http.Prefixes.Add($"http://localhost:{port}/");
        try { http.Start(); }
        catch (Exception e) { Console.WriteLine($"  HttpListener lỗi ({e.Message}). Thử port khác hoặc quyền URL ACL."); return; }
        ct.Register(() => { try { http.Stop(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext cx;
            try { cx = await http.GetContextAsync(); } catch { break; }
            var cx0 = cx;
            _ = Task.Run(async () =>
            {
                
                string body; string ctype = "text/html; charset=utf-8";
                if (cx0.Request.Url?.AbsolutePath == "/api/run")
                {   // chỉ nhận từ chính máy này, POST, kèm header riêng (trang web lạ không gửi được)
                    ctype = "text/plain; charset=utf-8";
                    if (!cx0.Request.IsLocal || cx0.Request.HttpMethod != "POST" || cx0.Request.Headers["X-RB-Cmd"] != "1" || HttpCmdOff) { cx0.Response.StatusCode = 403; body = HttpCmdOff ? "từ chối: lệnh tới tủ chỉ nhận qua console (có đăng nhập)" : "từ chối"; }
                    else
                    {
                        try
                        {
                            using var rd = new StreamReader(cx0.Request.InputStream, Encoding.UTF8);
                            var sc = JsonSerializer.Deserialize<CmdScript>(await rd.ReadToEndAsync());
                            body = sc == null ? "  chuỗi lệnh rỗng\n  KẾT QUẢ: LỖI\n" : await Task.Run(() => RunScript(sc));
                        }
                        catch (Exception ex) { body = $"  lỗi: {ex.Message}\n  KẾT QUẢ: LỖI\n"; }
                    }
                }
                else if (cx0.Request.Url?.AbsolutePath == "/api/op")
                {
                    ctype = "text/plain; charset=utf-8";
                    if (!cx0.Request.IsLocal || cx0.Request.HttpMethod != "POST" || cx0.Request.Headers["X-RB-Cmd"] != "1" || S.Demo || HttpCmdOff) { cx0.Response.StatusCode = 403; body = HttpCmdOff ? "từ chối: lệnh tới tủ chỉ nhận qua console (có đăng nhập)" : "từ chối"; }
                    else
                    {
                        string op = cx0.Request.QueryString["op"] ?? ""; int.TryParse(cx0.Request.QueryString["ch"], out int och);
                        if (!int.TryParse(cx0.Request.QueryString["step"], out int ost)) ost = 2;
                        body = await Task.Run(() => RunOp(op, och, ost));
                    }
                }
                else if (cx0.Request.Url?.AbsolutePath == "/api/state")
                { lock (Lock) { ApplyRig(); body = JsonSerializer.Serialize(S); } ctype = "application/json"; }
                else body = Html;
                var buf = Encoding.UTF8.GetBytes(body);
                cx0.Response.ContentType = ctype; cx0.Response.ContentLength64 = buf.Length;
                try { await cx0.Response.OutputStream.WriteAsync(buf, ct); } catch { }
                cx0.Response.Close();
            });
        }
    }

    private static string AsciiOf(byte[] b)
    { var sb = new StringBuilder(); var r = new StringBuilder();
      void f() { if (r.Length >= 4) { sb.Append(r); sb.Append(' '); } r.Clear(); }
      foreach (var c in b) { if (c >= 0x20 && c < 0x7F) r.Append((char)c); else f(); } f();
      return sb.ToString().Trim(); }
    private static string HexOf(byte[] b, int m)
        => string.Join(" ", b.Take(m).Select(x => x.ToString("X2")));

    private const string Html = """
<!doctype html><html><head><meta charset=utf-8><title>rb-cabinet-host</title>
<style>body{font:14px system-ui;margin:16px;background:#0b0f14;color:#dce3ea}
h1{font-size:18px}table{border-collapse:collapse;margin:8px 0}td,th{border:1px solid #2a3340;padding:4px 10px}
.k{color:#8aa0b4}.ok{color:#5fd38a}.no{color:#e0776a}pre{background:#121923;padding:8px;border-radius:6px;white-space:pre-wrap}
#lang{float:right}#lang button{background:#1a2430;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;margin-left:4px;cursor:pointer;padding:2px 8px}
#lang button.sel{background:#2d6cdf;border-color:#2d6cdf}
#ctl{margin:10px 0}#ctl .row{margin:4px 0}#ctl button{background:#1a2430;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;margin-left:6px;cursor:pointer;padding:4px 12px}
#ctl button.go{border-color:#5fd38a;color:#5fd38a}#ctl button.st{border-color:#e0776a;color:#e0776a}#ctl button:disabled{opacity:.4;cursor:default}#cf button{background:#1a2430;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;margin-left:6px;cursor:pointer;padding:4px 12px}#cfy{border-color:#f0c040!important;color:#f0c040!important}</style></head><body>
<div id=lang></div>
<h1><span data-i18n=title></span> <span id=mode></span> <small class=k data-i18n=ro></small></h1>
<div><span data-i18n=conn></span>: <b id=conn>…</b> · <span data-i18n=rt></span>: <b id=rt>0</b> <span data-i18n=pkt></span> · <span data-i18n=rate></span> <b id=hz>0</b>Hz · <span id=last></span></div>
<div class=k id=ver></div>
<table id=ch></table>
<div id=ctl></div><pre id=oplog style="max-height:260px;overflow:auto"></pre>
<div class=k data-i18n=latest></div><pre id=frames></pre>
<div class=k id=note></div>
<script>
const I18N={
 vi:{_name:"Tiếng Việt",title:"rb-cabinet-host — monitor tủ",ro:"(theo dõi + điều khiển)",b_start:"Start (bước nghỉ)",b_stop:"Stop",b_hold:"Tạm dừng",b_resume:"Tiếp tục",q_hold:"Gửi Tạm dừng cho kênh {ch}?",q_resume:"Gửi Tiếp tục cho kênh {ch}?",b_jump:"Nhảy bước",b_reset:"Reset quy trình",q_jump:"Nhảy kênh {ch} tới bước {st} của quy trình RB vừa Start? (chỉ khi quy trình đang chạy/tạm dừng)",q_reset:"Reset quy trình kênh {ch}: nạp lại 3 bước NGHỈ dưới mã mới rồi gửi Reset về bước 1, không tự chạy tiếp? (tạm dừng kênh trước; chỉ khi quy trình đang chạy/tạm dừng)",b_clear:"Xoá lỗi",ctl:"Điều khiển kênh (qua E-STOP, chỉ trên máy này)",q_start:"Start kênh {ch}: nạp 3 bước NGHỈ (mỗi bước 60 s) rồi Start (không xuất dòng/áp). KHÔNG tự Stop. Tiếp tục?",q_stop:"Gửi Stop cho kênh {ch}?",q_clear:"Gửi xoá lỗi cho kênh {ch}?",sending:"đang gửi…",yes:"Xác nhận",no:"Huỷ",conn:"Kết nối",rt:"Realtime",pkt:"gói",rate:"nhịp",latest:"Gói realtime gần nhất:",ver:"Phiên bản",connected:"ĐANG NỐI",disconnected:"chưa nối",
  h_ch:"Kênh",h_st:"Trạng thái",h_step:"Bước",h_al:"Cảnh báo",h_lim:"Giới hạn (0x3014)",h_trend:"Xu hướng V",
  s_Charge:"Sạc",s_Discharge:"Xả",s_Shelve:"Nghỉ",s_Rest:"Nghỉ",s_Protect:"Bảo vệ",s_Pause:"Tạm dừng",s_Stop:"Dừng",s_Complete:"Hoàn tất",s_ErrRestart:"Lỗi/khởi động lại",s_InQueue:"Hàng đợi",s_Disconnect:"Mất kết nối"},
 en:{_name:"English",title:"rb-cabinet-host — cabinet monitor",ro:"(monitor + control)",b_start:"Start (rest step)",b_stop:"Stop",b_hold:"Pause",b_resume:"Continue",q_hold:"Send Pause to channel {ch}?",q_resume:"Send Continue to channel {ch}?",b_jump:"Jump to step",b_reset:"Reset flow",q_jump:"Jump channel {ch} to step {st} of the flow RB last started? (not yet run on the real cabinet)",q_reset:"Reset flow on channel {ch}: reload three REST steps under a new id, then Reset to step 1 without auto-continue? (not yet run on the real cabinet)",b_clear:"Clear fault",ctl:"Channel control (via E-STOP, this PC only)",q_start:"Start channel {ch}: load three 60 s REST steps then Start (no current/voltage output). No auto-Stop. Continue?",q_stop:"Send Stop to channel {ch}?",q_clear:"Send clear-fault to channel {ch}?",sending:"sending…",yes:"Confirm",no:"Cancel",conn:"Connection",rt:"Realtime",pkt:"pkts",rate:"rate",latest:"Latest realtime packets:",ver:"Version",connected:"CONNECTED",disconnected:"not connected",
  h_ch:"Channel",h_st:"Status",h_step:"Step",h_al:"Alarm",h_lim:"Limits (0x3014)",h_trend:"V trend",
  s_Charge:"Charge",s_Discharge:"Discharge",s_Shelve:"Rest",s_Rest:"Rest",s_Protect:"Protect",s_Pause:"Pause",s_Stop:"Stop",s_Complete:"Complete",s_ErrRestart:"Err/Restart",s_InQueue:"In queue",s_Disconnect:"Disconnect"}
 /* + thêm ngôn ngữ khác tại đây: sao chép khối "en", đổi _name + dịch giá trị. */
};
let lang=localStorage.getItem('lang')||'vi'; if(!I18N[lang])lang='vi';
function t(k){return (I18N[lang]&&I18N[lang][k])||I18N.en[k]||k;}
function buildLang(){let h='';for(const code in I18N)h+=`<button data-l="${code}" class="${code===lang?'sel':''}">${I18N[code]._name}</button>`;
 document.getElementById('lang').innerHTML=h;
 document.querySelectorAll('#lang button').forEach(b=>b.onclick=()=>{lang=b.dataset.l;try{localStorage.setItem('lang',lang)}catch(e){}buildLang();applyStatic();buildCtl();tick();});}
function applyStatic(){document.documentElement.lang=lang;document.querySelectorAll('[data-i18n]').forEach(e=>e.textContent=t(e.dataset.i18n));}
async function tick(){let s=await (await fetch('/api/state')).json();
 if(demo!==s.Demo){demo=s.Demo;buildCtl();}
 mode.textContent=s.Demo?'[DEMO]':s.Ip;
 conn.textContent=s.Connected?t('connected'):t('disconnected');conn.className=s.Connected?'ok':'no';
 rt.textContent=s.RtCount;hz.textContent=s.RtRateHz;last.textContent=s.LastRt;
 ver.textContent=t('ver')+': '+(s.Version||'—');note.textContent=s.Note;
 let h=`<tr><th>${t('h_ch')}<th>${t('h_st')}<th>V<th>A<th>T°C<th>${t('h_step')}<th>${t('h_al')}<th>${t('h_lim')}<th>${t('h_trend')}</tr>`;
 for(let c of s.Channels){let sk='s_'+c.Status,st=t(sk)!==sk?t(sk):c.Status;let al=c.Alarm&&c.Alarm!=='—'?`<span class=no>${c.Alarm}</span>`:'—';
  h+=`<tr><td>CH${c.Ch}<td>${st}<td>${c.V.toFixed(1)}<td>${c.I.toFixed(1)}<td>${c.T.toFixed(1)}<td>${c.Step}<td>${al}<td class=k>${c.Limit||'—'}<td>${spark(c.VHist)}</tr>`;}
 ch.innerHTML=h;frames.textContent=(s.LastFrames||[]).join('\n');}
function spark(arr){if(!arr||arr.length<2)return'<span class=k>—</span>';let w=90,h=24,mn=Math.min(...arr),mx=Math.max(...arr),rg=mx-mn||1;
 let pts=arr.map((v,i)=>`${(i/(arr.length-1)*w).toFixed(1)},${(h-(v-mn)/rg*(h-2)-1).toFixed(1)}`).join(' ');
 return `<svg width=${w} height=${h} style=vertical-align:middle><polyline fill=none stroke=#5fd38a stroke-width=1.5 points="${pts}"/></svg>`;}
let busy=false,demo=true,jst={};
function buildCtl(){if(demo){ctl.innerHTML='';return;}let h=`<div class=k>${t('ctl')}</div>`;
 for(let c=1;c<=4;c++)h+=`<div class=row>CH${c}<button class=go data-op=start data-ch=${c}>${t('b_start')}</button><button data-op=hold data-ch=${c}>${t('b_hold')}</button><button data-op=resume data-ch=${c}>${t('b_resume')}</button><button data-op=jump data-ch=${c}>${t('b_jump')}</button><input type=number min=1 max=99 value=${jst[c]||2} data-j=${c} style="width:44px;margin-left:4px;background:#121923;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;padding:3px"><button class=st data-op=stop data-ch=${c}>${t('b_stop')}</button><button data-op=clear data-ch=${c}>${t('b_clear')}</button></div>`;
 ctl.innerHTML=h;ctl.querySelectorAll('button').forEach(b=>{b.disabled=busy;b.onclick=()=>doOp(b.dataset.op,b.dataset.ch);});
 ctl.querySelectorAll('input').forEach(i=>i.oninput=()=>{jst[i.dataset.j]=i.value;});}
let pend=null;
function doOp(op,c){if(busy)return;pend={op,c};   // xác nhận ngay trên trang (không dùng hộp thoại của trình duyệt)
 oplog.innerHTML='';let d=document.createElement('div');d.id='cf';d.textContent=t('q_'+op).replace('{ch}',c).replace('{st}',jst[c]||2)+' ';
 let y=document.createElement('button');y.textContent=t('yes');y.id='cfy';y.onclick=()=>{let p=pend;pend=null;if(p)runOp(p.op,p.c);};
 let n=document.createElement('button');n.textContent=t('no');n.onclick=()=>{pend=null;oplog.textContent='';};
 d.appendChild(y);d.appendChild(n);oplog.appendChild(d);}
async function runOp(op,c){if(busy)return;
 busy=true;buildCtl();oplog.textContent=new Date().toLocaleTimeString()+' CH'+c+' '+op+': '+t('sending');
 try{let r=await fetch(`/api/op?op=${op}&ch=${c}&step=${jst[c]||2}`,{method:'POST',headers:{'X-RB-Cmd':'1'}});oplog.textContent=new Date().toLocaleTimeString()+' CH'+c+' '+op+'\n'+await r.text();}
 catch(e){oplog.textContent='lỗi: '+e;}
 busy=false;buildCtl();}
buildLang();applyStatic();tick().then(buildCtl);setInterval(tick,1000);
</script></body></html>
""";
}

/// <summary>Vòng đời tiến trình khi có lần chạy pack trong cùng tiến trình: không tự thoát lúc đang chạy; khi bị đóng thì yêu cầu dừng có trình tự trước.</summary>
public static class RunLife
{
    public static int ActivePackRuns()
    {
#if RB_DAQNAVI && RB_SERIAL
        return ChargeManager.ActiveCount;
#else
        return 0;
#endif
    }
    /// <summary>Token hủy sau secs giây, NHƯNG nếu lúc đó còn lần chạy pack thì chờ tới khi không còn kênh nào chạy.</summary>
    public static CancellationTokenSource UntilIdleAfter(int secs, Func<int>? active = null, int pollMs = 1000)
    {
        var cts = new CancellationTokenSource(); active ??= ActivePackRuns;
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Max(0, secs)));
                bool said = false;
                while (active() > 0)
                {
                    if (!said) { said = true; Console.WriteLine($"[vòng đời] hết {secs}s nhưng còn {active()} lần chạy pack -> CHƯA thoát, chờ chạy xong."); }
                    await Task.Delay(pollMs);
                }
                cts.Cancel();
            }
            catch { }
        });
        return cts;
    }
    /// <summary>Tiến trình sắp thoát (đóng cửa sổ, kill mềm): yêu cầu mọi kênh đang chạy dừng có trình tự (Stop tới tủ rồi mở rơ-le) và chờ tối đa maxMs.</summary>
    public static void StopAllAndWait(int maxMs)
    {
#if RB_DAQNAVI && RB_SERIAL
        try
        {
            var chs = ChargeManager.ActiveChannels; if (chs.Count == 0) return;
            Console.WriteLine($"[vòng đời] tiến trình đang thoát mà còn {chs.Count} lần chạy pack -> yêu cầu dừng có trình tự.");
            foreach (int ch in chs) { try { File.WriteAllText(RigCharge.StopReqPath(ch), "tiến trình console thoát " + DateTime.Now.ToString("o")); } catch { } }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (ChargeManager.ActiveCount > 0 && sw.ElapsedMilliseconds < maxMs) Thread.Sleep(100);
        }
        catch { }
#endif
    }
}
