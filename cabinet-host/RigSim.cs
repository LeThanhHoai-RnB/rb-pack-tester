// RigSim.cs — MÔ PHỎNG chuỗi sạc/HV NHIỀU kênh trong một tiến trình (--sim-charge2). CLEAN-ROOM Red-Blue.
// Chạy ĐÚNG đoạn mã thật (RigCharge.StartInProcess -> ChargeManager -> RunHw mỗi kênh một luồng) nhưng mọi thiết bị là GIẢ, trên 127.0.0.1:
//   tủ (ISxWriter + realtime), BMS + CANET (TCP, khung 13 byte), Victor (SCPI TCP), card DO (SimChannelDo), E-STOP (MockEstop).
// KHÔNG mở COM5, KHÔNG mở card PCI-1734, KHÔNG nối tủ/CANET/Victor thật. Tên tín hiệu lấy từ hồ sơ + DBC lúc chạy (không nhúng).
// Hành vi CANET giả bám số đo thật 09/12/2026: một kết nối đóng -> CANET đóng mọi kết nối còn lại.
#if RB_DAQNAVI && RB_SERIAL
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace RbCabinetHost;

public static class RigSim
{
    private static long Ms => Environment.TickCount64;

    // ── Console: vừa in vừa giữ lại để kiểm ──
    private sealed class Tee : TextWriter
    {
        private readonly TextWriter _o; private readonly StringBuilder _sb = new(); private readonly object _lk = new();
        public Tee(TextWriter o) { _o = o; }
        public override Encoding Encoding => _o.Encoding;
        public override void Write(char c) { lock (_lk) { _sb.Append(c); _o.Write(c); } }
        public override void Write(string? s) { lock (_lk) { _sb.Append(s); _o.Write(s); } }
        public override void WriteLine(string? s) { lock (_lk) { _sb.Append(s).Append('\n'); _o.WriteLine(s); } }
        public string Take() { lock (_lk) { var s = _sb.ToString(); _sb.Clear(); return s; } }
    }

    // ── Victor giả: OUTPutN ON/OFF, OUTPutN? ; trả lời cắt làm hai mảnh để lộ lỗi xen luồng nếu thiếu khoá ──
    private sealed class FakeVictor : IDisposable
    {
        private readonly TcpListener _l = new(IPAddress.Loopback, 0); private volatile bool _stop;
        public readonly bool[] Out = new bool[3]; public int Port { get; }
        public FakeVictor()
        {
            _l.Start(); Port = ((IPEndPoint)_l.LocalEndpoint).Port;
            new Thread(() => { while (!_stop) { try { var c = _l.AcceptTcpClient(); new Thread(() => Serve(c)) { IsBackground = true }.Start(); } catch { break; } } }) { IsBackground = true }.Start();
        }
        private void Serve(TcpClient c)
        {
            try
            {
                using var ns = c.GetStream(); var sb = new StringBuilder(); var b = new byte[1];
                while (!_stop && ns.Read(b, 0, 1) == 1)
                {
                    if (b[0] != '\n') { sb.Append((char)b[0]); continue; }
                    string line = sb.ToString().Trim(); sb.Clear();
                    var m = System.Text.RegularExpressions.Regex.Match(line, @"^OUTPut([12])(\?| ON| OFF)$");
                    if (!m.Success) continue;
                    int n = m.Groups[1].Value[0] - '0';
                    if (m.Groups[2].Value == " ON") lock (Out) Out[n] = true;
                    else if (m.Groups[2].Value == " OFF") lock (Out) Out[n] = false;
                    else
                    {
                        bool on; lock (Out) on = Out[n]; var r = Encoding.ASCII.GetBytes(on ? "ON\n" : "OFF\n");
                        ns.Write(r, 0, 1); ns.Flush(); Thread.Sleep(3); ns.Write(r, 1, r.Length - 1);
                    }
                }
            }
            catch { }
        }
        public void Dispose() { _stop = true; try { _l.Stop(); } catch { } }
    }

    // ── Tủ giả ──
    private sealed class FakeCab : ISxWriter
    {
        public sealed class Ch { public int Status = (int)ChannelStatus.Complete, StepId = 3, StepNum = 3; public double I, Scale = 1; public long StepStart; public bool Running; }
        private readonly object _lk = new(); private byte _sn = 1;
        private readonly Dictionary<(ushort, byte), SxAck> _acks = new();
        private readonly Dictionary<int, ChannelRt> _rt = new();
        public readonly Dictionary<int, Ch> Chs = new() { [1] = new Ch(), [2] = new Ch() };
        public readonly List<(long ms, ushort cmd, int ch)> Log = new();
        public List<TestStep> Steps = new(); public Func<int, double> VoltOf = _ => 0;
        public volatile bool Frozen, Dead;
        public string Name => "SIM-CABINET";
        public byte Send(ushort cmd, byte[] p)
        {
            lock (_lk)
            {
                if (Dead) throw new IOException("sim: mất kết nối tủ");
                byte sn = _sn++; int ch = 0;
                if (cmd == (ushort)SxCmd.FileStart && p.Length >= 88) ch = BinaryPrimitives.ReadInt16LittleEndian(p.AsSpan(86, 2));
                else if (cmd == (ushort)SxCmd.Stop && p.Length >= 4) ch = BinaryPrimitives.ReadInt16LittleEndian(p.AsSpan(2, 2));
                else if (cmd == (ushort)SxCmd.Jump && p.Length >= 48) ch = BinaryPrimitives.ReadInt16LittleEndian(p.AsSpan(46, 2));
                Log.Add((Ms, cmd, ch));
                if (Chs.TryGetValue(ch, out var c))
                {
                    if (cmd == (ushort)SxCmd.FileStart) { c.Running = true; c.StepId = 1; c.StepNum = Steps.Count; c.StepStart = Ms; }
                    else if (cmd == (ushort)SxCmd.Jump) { c.StepId = BinaryPrimitives.ReadInt32LittleEndian(p.AsSpan(40, 4)); c.StepStart = Ms; }
                    else if (cmd == (ushort)SxCmd.Stop) { c.Running = false; c.I = 0; c.Status = (int)ChannelStatus.Stop; }
                }
                _acks[(cmd, sn)] = new SxAck(0, Array.Empty<(short, short)>());
                return sn;
            }
        }
        public SxAck? Poll(ushort cmd, byte sn) { lock (_lk) return _acks.TryGetValue((cmd, sn), out var a) ? a : null; }
        public ChannelRt? RtOf(int ch) { lock (_lk) return _rt.TryGetValue(ch, out var r) ? r : null; }
        public double CurrentOf(int ch) { lock (_lk) return Chs[ch].I; }
        public bool IsRunning(int ch) { lock (_lk) return Chs[ch].Running && Chs[ch].Status is (int)ChannelStatus.Charge or (int)ChannelStatus.Discharge or (int)ChannelStatus.Shelve; }
        public void Tick()
        {
            lock (_lk)
            {
                foreach (var (n, c) in Chs)
                {
                    if (c.Running && c.StepId >= 1 && c.StepId <= Steps.Count)
                    {
                        var s = Steps[c.StepId - 1];
                        c.I = s.Mode == StepMode.Rest ? 0 : s.Current * c.Scale;
                        c.Status = (int)(s.Mode == StepMode.Rest ? ChannelStatus.Shelve : s.Current >= 0 ? ChannelStatus.Charge : ChannelStatus.Discharge);
                        var tc = s.Cutoffs.FirstOrDefault(x => x.Type == CutoffType.Time);
                        if (tc != null && Ms - c.StepStart >= tc.Value * 1000)
                        {
                            if (tc.Action == CutoffAction.Next && c.StepId < Steps.Count) { c.StepId++; c.StepStart = Ms; }
                            else { c.Running = false; c.I = 0; c.Status = (int)ChannelStatus.Complete; }
                        }
                    }
                    if (!Frozen) _rt[n] = new ChannelRt { Ch = n, Status = c.Status, StepId = c.StepId, StepNum = c.StepNum, I = c.I, V = VoltOf(n), T = 28 };
                }
            }
        }
    }

    // ── BMS giả của một kênh ──
    private sealed class BmsModel
    {
        private readonly int _ch; private readonly Dbc _dbc; private readonly SimChannelDo _do; private readonly FakeVictor _vic; private readonly FakeCab _cab;
        private readonly DbcMessage _reqMsg; private readonly DbcSignal _reqSig;
        private readonly List<(DbcMessage m, DbcSignal s, Func<double> val)> _sig = new();
        private volatile bool _hvReq; private long _hvSince = -1, _last = Ms; private int _hv;
        public double Soc, Ocv, CapAh, Volt, Temp = 28; public bool TempSilent; public string TempSig = ""; private uint _tempId; public readonly List<string> Problems = new();
        public BmsModel(int ch, RigProfile prof, Dbc dbc, SimChannelDo dio, FakeVictor vic, FakeCab cab, double ocv, double soc, double capAh)
        {
            _ch = ch; _dbc = dbc; _do = dio; _vic = vic; _cab = cab; Ocv = ocv; Volt = ocv; Soc = soc; CapAh = capAh;
            string nReq = prof.Name(dbc, "HvReq", "HVOnOff_REQ")!; _reqMsg = dbc.Messages.First(m => m.Sig(nReq) != null); _reqSig = _reqMsg.Sig(nReq)!;
            void Add(string key, string suffix, Func<double> v)
            {
                var n = prof.Name(dbc, key, suffix); var m = n == null ? null : dbc.Messages.FirstOrDefault(x => x.Sig(n) != null);
                if (m == null) { Problems.Add($"kênh {ch}: không tìm thấy tín hiệu {key} trong DBC"); return; }
                if (!m.Transmitter.Contains("BMS", StringComparison.OrdinalIgnoreCase)) Problems.Add($"kênh {ch}: khung của {key} không do BMS phát trong DBC");
                _sig.Add((m, m.Sig(n!)!, v));
            }
            Add("HvSts", "HVOnOff_STS", () => _hv); Add("SysSts", "Sys_STS", () => 1); Add("Hvil", "HVIL_STS", () => 0);
            Add("Insulation", "PackInsuRes", () => 3000); Add("PackVoltage", "HVPackVol_MEAS", () => Volt); Add("PackCurrent", "PackCur_MEAS", () => Cur);
            Add("Soc", "SocActual_EST", () => Soc); Add("AllowChgCurr", "AllowChgCurr", () => 60); Add("CellTempMax", "MaxCellTemp", () => Temp);
            TempSig = prof.Name(dbc, "CellTempMax", "MaxCellTemp") ?? ""; _tempId = dbc.Messages.FirstOrDefault(x => x.Sig(TempSig) != null)?.Id ?? 0;
        }
        public double Cur { get; private set; }
        public bool Powered => _do.GetBit((_ch - 1) * 8 + (int)ChLine.BmsPower) && _do.GetBit((_ch - 1) * 8 + (int)ChLine.Kl15);
        public void OnRx(uint id, byte[] d) { if (id == _reqMsg.Id && d.Length >= _reqMsg.Dlc) _hvReq = SignalCodec.UnpackPhys(_reqSig, d) >= 0.5; }
        /// <summary>Tiến mô hình; trả các khung BMS cần phát (rỗng nếu BMS chưa có nguồn).</summary>
        public List<(uint id, byte[] data)> Tick()
        {
            long now = Ms; double dt = (now - _last) / 1000.0; _last = now; var outp = new List<(uint, byte[])>();
            if (!Powered) { _hv = 0; _hvSince = -1; _hvReq = false; Cur = 0; return outp; }
            bool crash; lock (_vic.Out) crash = _vic.Out[_ch % 2 == 1 ? 1 : 2];
            bool want = _hvReq && crash;
            if (!want) { _hvSince = -1; _hv = 0; } else { if (_hvSince < 0) _hvSince = now; _hv = now - _hvSince > 600 ? 2 : 1; }
            Cur = _hv == 2 ? _cab.CurrentOf(_ch) : 0;
            Soc += Cur * dt / 3600.0 / CapAh * 100.0; Volt = Ocv + Cur * 0.05;
            var frames = new Dictionary<uint, byte[]>();
            foreach (var (m, s, v) in _sig) { if (!frames.TryGetValue(m.Id, out var d)) frames[m.Id] = d = new byte[8]; SignalCodec.PackPhys(s, v(), d); }
            foreach (var kv in frames) if (!(TempSilent && kv.Key == _tempId)) outp.Add((kv.Key, kv.Value));
            return outp;
        }
    }

    // ── CANET giả: mỗi kênh một cổng TCP; MỘT kết nối đóng -> đóng MỌI kết nối (như CANET thật) ──
    private sealed class FakeCanet : IDisposable
    {
        private readonly Dictionary<int, TcpListener> _l = new(); private readonly Dictionary<int, TcpClient> _c = new(); private readonly object _lk = new();
        private readonly ICanetCodec _codec = new ZlgCanet13(); private volatile bool _stop; private readonly Func<int, BmsModel?> _bms;
        public readonly List<long> KillAllAt = new();   // thời điểm CANET giả đóng dây chuyền các kết nối còn lại
        public FakeCanet(Func<int, BmsModel?> bms)
        {
            _bms = bms;
            foreach (int ch in new[] { 1, 2 })
            {
                var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); _l[ch] = l; int chv = ch;
                new Thread(() => { while (!_stop) { try { var c = l.AcceptTcpClient(); c.NoDelay = true; lock (_lk) _c[chv] = c; new Thread(() => Rx(chv, c)) { IsBackground = true }.Start(); } catch { break; } } }) { IsBackground = true }.Start();
            }
            new Thread(Tx) { IsBackground = true }.Start();
        }
        public int Port(int ch) => ((IPEndPoint)_l[ch].LocalEndpoint).Port;
        private void Rx(int ch, TcpClient c)
        {
            var buf = new List<byte>(); var t = new byte[4096]; bool clientClosed = false;
            try
            {
                var ns = c.GetStream();
                while (!_stop)
                {
                    int n = ns.Read(t, 0, t.Length); if (n <= 0) { clientClosed = true; break; }
                    for (int i = 0; i < n; i++) buf.Add(t[i]);
                    while (buf.Count >= 13) { var (id, d) = _codec.Decode(buf); buf.RemoveRange(0, 13); _bms(ch)?.OnRx(id, d); }
                }
            }
            catch { clientClosed = true; }
            bool mine; lock (_lk) { mine = _c.TryGetValue(ch, out var cur) && ReferenceEquals(cur, c); if (mine) _c.Remove(ch); }
            try { c.Close(); } catch { }
            if (mine && clientClosed && !_stop)
            {   // hành vi thật: phía PC đóng một cổng -> CANET đóng luôn các cổng còn lại
                List<TcpClient> rest; lock (_lk) { rest = _c.Values.ToList(); _c.Clear(); }
                if (rest.Count > 0) lock (KillAllAt) KillAllAt.Add(Ms);
                foreach (var o in rest) try { o.Close(); } catch { }
            }
        }
        private void Tx()
        {
            while (!_stop)
            {
                foreach (int ch in new[] { 1, 2 })
                {
                    var frames = _bms(ch)?.Tick(); TcpClient? c; lock (_lk) _c.TryGetValue(ch, out c);
                    if (c == null || frames == null) continue;
                    try { var ns = c.GetStream(); foreach (var (id, d) in frames) { var p = _codec.Encode(id, d, id > 0x7FF, 0); ns.Write(p, 0, p.Length); } } catch { }
                }
                Thread.Sleep(50);
            }
        }
        /// <summary>Chèn lỗi: CANET tự cắt kết nối của MỘT kênh (không kéo theo kênh khác).</summary>
        public void Drop(int ch) { TcpClient? c; lock (_lk) { _c.TryGetValue(ch, out c); _c.Remove(ch); } try { c?.Client.Close(0); } catch { } }
        public void Dispose() { _stop = true; foreach (var l in _l.Values) try { l.Stop(); } catch { } lock (_lk) foreach (var c in _c.Values) try { c.Close(); } catch { } }
    }

    private static string? A(List<string> a, string k) { int i = a.IndexOf(k); return i >= 0 && i + 1 < a.Count ? a[i + 1] : null; }

    /// <summary>--sim-charge2 [--scenario ok|canloss|rtloss|estop|range|all] --profile1/--dbc1/--limits1 … --profile2/--dbc2/--limits2 …
    /// (bỏ trống = mặc định của --rig-charge). Mã thoát 0 = mọi kiểm đạt.</summary>
    public static int Run(List<string> a)
    {
        string which = (A(a, "--scenario") ?? "all").ToLowerInvariant();
        var all = new[] { "ok", "canloss", "rtloss", "estop", "range", "rule", "rulelost" };
        var list = which == "all" ? all : all.Where(x => x == which).ToArray();
        if (list.Length == 0) { Console.WriteLine("--scenario phải là ok | canloss | rtloss | estop | range | rule | rulelost | all"); return 1; }
        var tee = new Tee(Console.Out); Console.SetOut(tee);
        int fail = 0; var summary = new List<string>();
        foreach (var sc in list)
        {
            Console.WriteLine($"\n===== MÔ PHỎNG 2 KÊNH — tình huống '{sc}' =====");
            var checks = new List<(bool ok, string what)>();
            try { One(a, sc, tee, checks); } catch (Exception ex) { checks.Add((false, "mô phỏng ném lỗi: " + ex)); }
            foreach (var (ok, what) in checks) { Console.WriteLine($"  [{(ok ? "ĐẠT" : "HỎNG")}] {what}"); summary.Add($"{sc}: [{(ok ? "ĐẠT" : "HỎNG")}] {what}"); if (!ok) fail++; }
        }
        Console.WriteLine("\n===== TỔNG KẾT MÔ PHỎNG =====");
        foreach (var s in summary) Console.WriteLine("  " + s);
        Console.WriteLine(fail == 0 ? "== MÔ PHỎNG: TẤT CẢ ĐẠT ==" : $"== MÔ PHỎNG: {fail} mục HỎNG ==");
        return fail == 0 ? 0 : 1;
    }

    private static void One(List<string> a, string sc, Tee tee, List<(bool ok, string what)> chk)
    {
        tee.Take();
        var dio = new SimChannelDo(); var estop = new MockEstop(true); var guard = new SafetyGuard(estop);
        using var vic = new FakeVictor(); var cab = new FakeCab();
        var bms = new Dictionary<int, BmsModel>();
        using var canet = new FakeCanet(ch => bms.TryGetValue(ch, out var b) ? b : null);
        string tmp = Path.Combine(Path.GetTempPath(), "rb-sim-charge2"); Directory.CreateDirectory(tmp);
        string flow = Path.Combine(tmp, "sim-flow.json");
        File.WriteAllText(flow, """
        {"Name":"sim-xa-sac-nghi","Steps":[
         {"Name":"Discharge","Mode":"CC","Current":-20,"Cutoffs":[{"Type":"Soc","Cmp":"Le","Value":30.0,"Action":"Next","SignalKey":0},{"Type":"Time","Cmp":"Ge","Value":3000,"Action":"Stop","SignalKey":0}]},
         {"Name":"Charge","Mode":"CC","Current":20,"Cutoffs":[{"Type":"Soc","Cmp":"Ge","Value":30.6,"Action":"Next","SignalKey":0},{"Type":"Time","Cmp":"Ge","Value":3000,"Action":"Stop","SignalKey":0}]},
         {"Name":"Rest","Mode":"Rest","Current":0,"Cutoffs":[{"Type":"Time","Cmp":"Ge","Value":4,"Action":"Stop","SignalKey":0}]}]}
        """);
        // bảng kiểm giả (số của mô phỏng, không phải giới hạn pack) + Lịch sử riêng của mô phỏng
        string hisDir = Path.Combine(tmp, "data"), specF = Path.Combine(tmp, "sim-spec.json"); try { Directory.Delete(hisDir, true); } catch { } Directory.CreateDirectory(hisDir);
        File.WriteAllText(specF, "{\"limits\":{\"insulationMinKohm\":100,\"soc\":{\"min\":5,\"max\":95},\"socAfter\":{\"min\":5,\"max\":95},\"chargeCurrent\":{\"min\":19,\"max\":21},\"dischargeCurrent\":{\"min\":19,\"max\":21}}}");
        if (sc == "range") File.WriteAllText(flow, "{\"Name\":\"sim-ngoai-khoang\",\"Steps\":[{\"Name\":\"Charge\",\"Mode\":\"CC\",\"Current\":20,\"Ranges\":[{\"Signal\":\"Current\",\"Min\":19,\"Max\":21}],\"Cutoffs\":[{\"Type\":\"Time\",\"Cmp\":\"Ge\",\"Value\":30,\"Action\":\"Next\"}]},{\"Name\":\"Rest\",\"Mode\":\"Rest\",\"Cutoffs\":[{\"Type\":\"Time\",\"Cmp\":\"Ge\",\"Value\":6,\"Action\":\"Stop\"}]}]}");
        if (sc.StartsWith("rule"))
        {   // điều kiện theo tín hiệu DBC: nhiệt độ lấy đúng tên tín hiệu trong DBC của từng kênh không biết trước -> quy trình dùng DBC kênh 1; hai kênh phải cùng DBC
            string p1 = A(a, "--profile1") ?? @"C:\RnB\rnbc-r059-hwtest\hwtest\profiles\vf3-ckd.json", d1 = A(a, "--dbc1") ?? @"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc"; string ts = RigProfile.Load(p1).Name(Dbc.LoadFiles(d1), "CellTempMax", "MaxCellTemp")!;
            string T(string op, double v, string act, string more = "") => "{\"When\":[{\"Signal\":\"" + ts + "\",\"Op\":\"" + op + "\",\"Value\":" + v.ToString(System.Globalization.CultureInfo.InvariantCulture) + "}" + more + "],\"HoldS\":1,\"Action\":" + act + "}";
            File.WriteAllText(flow, "{\"Name\":\"sim-tin-hieu\",\"Steps\":[" +
                "{\"Name\":\"Charge\",\"Mode\":\"CC\",\"Current\":20,\"Cutoffs\":[{\"Type\":\"Time\",\"Value\":60,\"Action\":\"Stop\"}],\"Rules\":[" + T("Ge", 45, "\"Fail\"") + "," + T("Ge", 31, "\"Ng\"") + "," + T("Ge", 31, "\"JumpTo\",\"JumpTo\":3", ",{\"Signal\":\"Time\",\"Op\":\"Ge\",\"Value\":12}") + "]}," +
                "{\"Name\":\"KhongChay\",\"Mode\":\"CC\",\"Current\":-20,\"Cutoffs\":[{\"Type\":\"Time\",\"Value\":60,\"Action\":\"Next\"}]}," +
                "{\"Name\":\"Rest\",\"Mode\":\"Rest\",\"Cutoffs\":[{\"Type\":\"Time\",\"Value\":4,\"Action\":\"Stop\"}]}]}");
        }
        if (A(a, "--sim-flow") is { } userFlow) flow = userFlow;   // thử một quy trình có sẵn (vd toàn bước nghỉ, dòng 0)
        cab.Steps = TestFlow.LoadActive(flow).Steps;
        var args = new Dictionary<int, List<string>>();
        foreach (int ch in new[] { 1, 2 })
        {
            var l = new List<string> { "--rig-charge", ch.ToString(), "--stage", "charge", "--flow", flow, "--victor", "127.0.0.1", "--ins-settle", "2", "--restbus-settle", "2", "--max-secs", "180", "--his", hisDir, "--barcode", "SIM-A9-" + ch, "--spec", A(a, "--sim-spec") ?? specF, "--go" };
            foreach (var k in new[] { "profile", "dbc", "limits" }) if (A(a, $"--{k}{ch}") is { } v) { l.Add("--" + k); l.Add(v); }
            args[ch] = l;
            string profPath = A(a, $"--profile{ch}") ?? @"C:\RnB\rnbc-r059-hwtest\hwtest\profiles\vf3-ckd.json", dbcPath = A(a, $"--dbc{ch}") ?? @"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc",
                limPath = A(a, $"--limits{ch}") ?? @"D:\A9 Charger - Khảo Sát\pack-ho-so-LOCAL\vf3-ckd.json";
            var prof = RigProfile.Load(profPath); var dbc = Dbc.LoadFiles(dbcPath); var ocvb = PackProfile.Load(limPath).Limits!.OcvBefore!;
            bms[ch] = new BmsModel(ch, prof, dbc, dio, vic, cab, (ocvb.Min!.Value + ocvb.Max!.Value) / 2, 30.3, ch == 1 ? 5 : 12);   // kênh 1 xong sớm hơn kênh 2
            foreach (var p in bms[ch].Problems) chk.Add((false, p));
        }
        cab.VoltOf = ch => bms[ch].Volt;
        bool run = true; var cabTh = new Thread(() => { while (run) { cab.Tick(); Thread.Sleep(300); } }) { IsBackground = true }; cabTh.Start();
        ChargeManager.SimShared = (w, rt, ok) => { guard.Arm(); return new RigShared { Guard = guard, Dio = dio, Pci = new Pci1734Do(dio, guard), CabWriter = w, RtOf = rt, CabOk = ok,
            CanEndpoint = ch => ("127.0.0.1", canet.Port(ch)), CabinetReadyFn = _ => 0, LivePathFn = ch => Path.Combine(tmp, $"live-ch{ch}.json"), VictorPort = vic.Port }; };
        var rc = new Dictionary<int, int>(); var endAt = new Dictionary<int, long>(); long t0 = Ms;
        try
        {
            foreach (int ch in new[] { 1, 2 })
            {
                int chv = ch; int s = RigCharge.StartInProcess(args[ch], cab, cab.RtOf, true, code => { lock (rc) { rc[chv] = code; endAt[chv] = Ms; } });
                if (s != 0) { chk.Add((false, $"kênh {ch} không khởi động được (mã {s})")); lock (rc) { rc[ch] = -99; endAt[ch] = Ms; } }
            }
            // chờ cả hai kênh đang chạy bước rồi chèn lỗi (nếu có)
            long injectAt = -1; bool injected = false; long limit = Ms + 150_000;
            while (Ms < limit)
            {
                lock (rc) if (rc.Count == 2) break;
                if (!injected && cab.IsRunning(1) && cab.IsRunning(2))
                {
                    if (injectAt < 0) injectAt = Ms + 1500;
                    if (Ms >= injectAt)
                    {
                        injected = true;
                        if (sc == "canloss") { Console.WriteLine("  >>> [sim] CHÈN LỖI: CANET cắt kết nối kênh 2"); canet.Drop(2); }
                        else if (sc == "rtloss") { Console.WriteLine("  >>> [sim] CHÈN LỖI: tủ ngừng gửi realtime (cả hai kênh)"); cab.Frozen = true; }
                        else if (sc == "range") { if (Ms < injectAt + 6000) injected = false; else { Console.WriteLine("  >>> [sim] CHÈN LỖI: dòng kênh 2 tụt còn một nửa"); cab.Chs[2].Scale = 0.5; } }
                        else if (sc == "rule") { if (Ms < injectAt + 5000) injected = false; else { Console.WriteLine("  >>> [sim] nhiệt độ BMS: kênh 1 lên 33, kênh 2 lên 50"); bms[1].Temp = 33; bms[2].Temp = 50; } }
                        else if (sc == "rulelost") { Console.WriteLine("  >>> [sim] CHÈN LỖI: BMS kênh 2 ngừng phát khung nhiệt độ, các khung khác vẫn phát"); bms[2].TempSilent = true; }
                        else if (sc == "estop") { Console.WriteLine("  >>> [sim] CHÈN LỖI: nhấn E-STOP"); estop.EstopOk = false; }
                    }
                }
                Thread.Sleep(50);
            }
            long wEnd = Ms + 5000; while (ChargeManager.ActiveCount > 0 && Ms < wEnd) Thread.Sleep(50);
        }
        finally { run = false; ChargeManager.SimShared = null; }
        string outp = tee.Take();
        int Rc(int ch) { lock (rc) return rc.TryGetValue(ch, out var v) ? v : -1; }
        long End(int ch) { lock (rc) return endAt.TryGetValue(ch, out var v) ? v : -1; }
        List<(long ms, ushort cmd, int ch)> clog; lock (cab) clog = cab.Log.ToList();
        int Cnt(SxCmd c, int ch) => clog.Count(x => x.cmd == (ushort)c && x.ch == ch);
        // thứ tự an toàn: Stop 0x0302 của kênh phải tới tủ TRƯỚC (hoặc cùng lúc) khi KL15/BMS+ của kênh đó mở, tính từ lúc tủ nhận Start
        bool StopBeforeRelay(int ch)
        {
            long st = clog.Where(x => x.cmd == (ushort)SxCmd.FileStart && x.ch == ch).Select(x => x.ms).DefaultIfEmpty(-1).First(); if (st < 0) return false;
            long stop = clog.Where(x => x.cmd == (ushort)SxCmd.Stop && x.ch == ch && x.ms >= st).Select(x => x.ms).DefaultIfEmpty(-1).First(); if (stop < 0) return false;
            int b0 = (ch - 1) * 8; long off = dio.Log.Where(x => !x.on && x.ms >= st && (x.bit == b0 + (int)ChLine.Kl15 || x.bit == b0 + (int)ChLine.BmsPower)).Select(x => x.ms).DefaultIfEmpty(long.MaxValue).First();
            return stop <= off;
        }
        chk.Add((Rc(1) != -1 && Rc(2) != -1, $"cả hai luồng kênh kết thúc trong hạn (mã kênh 1 = {Rc(1)}, kênh 2 = {Rc(2)}; {(Ms - t0) / 1000} s)"));
        chk.Add((!dio.AnyOn, "kết thúc: mọi rơ-le (32 DO giả) đều mở"));
        chk.Add((!vic.Out[1] && !vic.Out[2], "kết thúc: crash-PWM hai ngõ ra đều tắt"));
        chk.Add((!outp.Contains("[victor] OUTPut") , "Victor dùng chung: không có trả lời lẫn/lạ nào (khoá hoạt động)"));
        if (sc == "canloss") chk.Add((outp.Contains("đã gửi Stop 0x0302 xuống tủ trước khi cắt KL15") || outp.Contains("BMS im lặng"), "kênh mất CAN: dừng có kiểm soát (Stop gửi trước khi cắt KL15)"));
        else chk.Add((!outp.Contains("LỖI luồng") && !outp.Contains("LỖI bất ngờ"), "không luồng kênh nào chết vì lỗi chưa bắt"));
        chk.Add((Cnt(SxCmd.FileStart, 1) == 1 && Cnt(SxCmd.FileStart, 2) == 1, "tủ nhận đúng một Start cho mỗi kênh"));
        chk.Add((!clog.Any(x => x.cmd is 0x0306 or 0x0106), "không gửi lệnh cấm 0x0306 / 0x0106"));
        chk.Add((StopBeforeRelay(1) && StopBeforeRelay(2), "mỗi kênh: Stop 0x0302 tới tủ TRƯỚC khi mở KL15/BMS+"));
        JsonSpec(1, out var f1, out var r1); JsonSpec(2, out var f2, out var r2);
        void JsonSpec(int ch, out List<SpecRow> rows, out string result)
        {
            rows = new(); result = ""; var st = new FileHisStore(Path.Combine(hisDir, "his")); var run = st.ListRuns().FirstOrDefault(x => x.Channel == ch); if (run == null) return; result = run.Result + " — " + run.Reasons;
            string p = Path.Combine(hisDir, "his", run.Id, "checks.json"); if (!File.Exists(p)) return;
            using var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(p)); rows = System.Text.Json.JsonSerializer.Deserialize<List<SpecRow>>(d.RootElement.GetProperty("rows").GetRawText())!;
        }
        string RS(List<SpecRow> l, string id) => l.FirstOrDefault(x => x.Id == id)?.Status ?? "";
        chk.Add((f1.Count > 0 && f2.Count > 0, "mỗi kênh ghi bảng kiểm riêng (checks.json)"));
        switch (sc)
        {
            case "range":
                chk.Add((Rc(1) == 0 && r1.StartsWith("Pass"), "kênh 1 trong khoảng suốt (kể cả lúc chuyển bước sạc → nghỉ): chạy hết, PASS"));
                chk.Add((Rc(2) != 0 && r2.StartsWith("Fail") && r2.Contains("ngoài khoảng"), "kênh 2 dòng ra ngoài khoảng: tự dừng, FAIL, ghi đúng lý do"));
                chk.Add((RS(f2, "during.ichg") == "fail" && RS(f1, "during.ichg") == "pass", "bảng kiểm 'trong khi sạc': dòng sạc kênh 2 NG, kênh 1 OK"));
                break;
            case "rule":
                chk.Add((Cnt(SxCmd.Jump, 1) == 1 && outp.Contains("nhảy bước 3"), "kênh 1: hai điều kiện ghép VÀ cùng đúng -> PC gửi đúng một lệnh nhảy thẳng tới bước 3"));
                chk.Add((Rc(1) == 0 && r1.StartsWith("Fail") && r1.Contains("ngoài mức đặt"), "kênh 1: điều kiện 'ghi NG' không dừng quy trình, nhưng kết quả chung FAIL"));
                chk.Add((Rc(2) != 0 && Cnt(SxCmd.Jump, 2) == 0 && r2.StartsWith("Fail") && r2.Contains("FAIL, dừng"), "kênh 2: điều kiện 'FAIL và dừng' theo tín hiệu DBC -> dừng có trình tự, ghi đúng lý do"));
                break;
            case "rulelost":
                chk.Add((Rc(2) != 0 && r2.Contains("mất tín hiệu"), "kênh 2: tín hiệu đang dùng làm điều kiện ngừng phát -> trạm dừng, dù BMS vẫn phát khung khác"));
                chk.Add((Rc(1) == 0 && Cnt(SxCmd.Jump, 1) == 0, "kênh 1: tín hiệu còn phát, không điều kiện nào đạt -> chạy tới hết thời gian của bước"));
                break;
            case "ok":
                if (A(a, "--sim-spec") == null) chk.Add((new[] { f1, f2 }.All(f => new[] { "before.ins", "before.soc", "after.soc", "during.ichg", "during.idis" }.All(k => RS(f, k) == "pass" || (k.StartsWith("during") && RS(f, k) == "skip"))) && (RS(f1, "during.ichg") == "pass" || RS(f2, "during.ichg") == "pass") && r1.StartsWith("Pass") && r2.StartsWith("Pass"), "bảng kiểm trước / trong / sau: đạt (đoạn dòng quá ngắn = không áp dụng), kết quả chung PASS"));
                chk.Add((Rc(1) == 0 && Rc(2) == 0, "cả hai kênh chạy hết quy trình xả → sạc → nghỉ (mã 0)"));
                chk.Add((End(1) > 0 && End(2) > End(1) + 3000, $"kênh 1 xong trước kênh 2 {(End(2) - End(1)) / 1000.0:F1} s mà kênh 2 vẫn chạy tiếp tới hết"));
                {   // kết nối CANET chỉ được đóng SAU khi kênh cuối đã dừng (Stop cuối cùng đã tới tủ); đóng sớm hơn = kênh xong trước kéo sập kênh còn chạy
                    long lastStop = clog.Where(x => x.cmd == (ushort)SxCmd.Stop).Select(x => x.ms).DefaultIfEmpty(0).Max(); bool early; lock (canet.KillAllAt) early = canet.KillAllAt.Any(t => t < lastStop);
                    chk.Add((!early, "kênh xong trước KHÔNG đóng kết nối CANET khi kênh kia còn chạy (chỉ đóng một lượt ở cuối)"));
                }
                chk.Add((Cnt(SxCmd.Jump, 1) >= 2 && Cnt(SxCmd.Jump, 2) >= 2, $"PC gửi nhảy bước theo SOC cho từng kênh (kênh 1: {Cnt(SxCmd.Jump, 1)}, kênh 2: {Cnt(SxCmd.Jump, 2)})"));
                break;
            case "canloss":
                chk.Add((Rc(2) != 0, "kênh 2 (mất CAN) dừng bảo vệ, không báo đạt"));
                chk.Add((Rc(1) == 0, "kênh 1 KHÔNG bị ảnh hưởng, chạy hết quy trình"));
                break;
            case "rtloss":
                chk.Add((Rc(1) != 0 && Rc(2) != 0 && outp.Contains("mất realtime của tủ"), "cả hai kênh tự dừng vì 'mất realtime của tủ'"));
                break;
            case "estop":
                chk.Add((Rc(1) != 0 && Rc(2) != 0 && outp.Contains("E-STOP"), "E-STOP: cả hai kênh dừng"));
                {
                    long tE = dio.Log.Where(x => !x.on).Select(x => x.ms).DefaultIfEmpty(0).Max();
                    long tS = clog.Where(x => x.cmd == (ushort)SxCmd.Stop).Select(x => x.ms).DefaultIfEmpty(0).Min();
                    chk.Add((tS > 0 && Cnt(SxCmd.Stop, 1) >= 1 && Cnt(SxCmd.Stop, 2) >= 1, "E-STOP: Stop 0x0302 vẫn tới tủ cho cả hai kênh"));
                }
                break;
        }
    }
}
#endif
