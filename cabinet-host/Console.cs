// Console.cs — Console web THỐNG NHẤT của RB (1 cổng, có điều hướng). CLEAN-ROOM Red-Blue.
// Gộp: tổng quan kênh · chạy MÔ PHỎNG · soạn quy trình · lịch sử/báo cáo · kiểm thiết bị (chỉ đọc) · nghiệm thu · trạng thái phần mềm.
// AN TOÀN: console KHÔNG điều khiển phần cứng. "Chạy" ở đây là mô phỏng trên PC (FlowRunner + kho lịch sử).
//   Lệnh năng lượng thật vẫn chỉ đi qua các lệnh --rig-* / orchestrator + SafetyGuard + E-STOP.
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RbCabinetHost;

public sealed class SimChannel
{
    public int Ch;
    public string Status = "Idle";          // Idle / Running / Pass / Fail / Stopped
    public double V, I, T = 25, Soc;
    public string Step = "—", Flow = "", Model = "", BarCode = "", RunId = "", Note = "";
    public int StepIdx, StepCount; public double ElapsedS, Ah;   // tiến độ (thời gian = giây MÔ PHỎNG)
    public List<double> VHist = new(), SocHist = new();
    [JsonIgnore] public CancellationTokenSource? Cts;
}

public sealed partial class RbConsole
{
    private static readonly JsonSerializerOptions J = new() { IncludeFields = true, PropertyNameCaseInsensitive = true };
    private readonly string _dir;
    private readonly FileHisStore _his;
    private readonly FlowEditor _flows;
    private readonly Wizard _wizard;
    private readonly SimChannel[] _ch = Enumerable.Range(1, 4).Select(i => new SimChannel { Ch = i }).ToArray();
    private readonly object _lock = new();
    private string _devCache = ""; private long _devCacheAt;
    // Đăng nhập: users.json chỉ chứa salt+hash. requireAuth=false (selftest / --no-auth) -> mọi request là Admin "local".
    private readonly bool _requireAuth;
    private readonly string _usersPath;
    private readonly AuthService _auth;
    private readonly AuditLog _audit;
    private readonly Dictionary<string, (int n, long until)> _fails = new(StringComparer.OrdinalIgnoreCase);

    private readonly bool _live;
    private readonly HashSet<int> _recording = new();
    /// <summary>Thư mục kho mã nguồn (git) để kiểm/cập nhật phiên bản; null = tắt tính năng. Đặt qua --repo.</summary>
    public string? RepoDir;

    public RbConsole(string dir, bool requireAuth = false, bool live = false)
    {
        _live = live;
        _dir = dir; Directory.CreateDirectory(dir);
        _his = new FileHisStore(Path.Combine(dir, "his")); DcAlarm.LoadNames(dir);
        _flows = new FlowEditor(Path.Combine(dir, "flows"));
        _wizard = new Wizard(Path.Combine(dir, "wizard"));
        _requireAuth = requireAuth;
        _usersPath = Path.Combine(dir, "users.json");
        _auth = AuthService.Load(_usersPath);
        _audit = new AuditLog(Path.Combine(dir, "audit.csv"));
    }

    public sealed class SimReq { public int Channel { get; set; } = 1; public string Flow { get; set; } = ""; public string Model { get; set; } = "VF3 CKD"; public string BarCode { get; set; } = ""; }
    public sealed class LiveReq { public int Channel { get; set; } = 1; public string Op { get; set; } = ""; public int Step { get; set; } = 2; public string Flow { get; set; } = ""; public bool WithPack { get; set; } public bool PauseAfter { get; set; } public string Model { get; set; } = ""; public string BarCode { get; set; } = ""; }
    /// <summary>Thông tin một bên (khách hàng / nhà cung cấp) — in ở đầu báo cáo. Người dùng tự điền, không có giá trị mặc định.</summary>
    public sealed class Party { public string Name { get; set; } = ""; public string Address { get; set; } = ""; public string Phone { get; set; } = ""; public string Email { get; set; } = ""; public string Website { get; set; } = ""; public string Contact { get; set; } = ""; }
    public sealed class StationSettings { public Party Customer { get; set; } = new(); public Party Vendor { get; set; } = new(); public string Plant { get; set; } = ""; public string Line { get; set; } = ""; public string Station { get; set; } = ""; public bool RequireBarcode { get; set; } = true; public bool RequireApproval { get; set; } = true; public string DbcPath { get; set; } = ""; public string ReportDir { get; set; } = ""; public string PackCodeSignal { get; set; } = "";
        // Chạy có pack (sạc/xả) từ nút Start: CHỈ model có tên trong PackRun mới được chạy; giá trị = tham số riêng của model cho chuỗi --rig-charge
        // (số cell, hồ sơ rest-bus, file giới hạn…). Quản trị sửa trực tiếp trong settings.json của trạm; giao diện không sửa được và không làm mất.
        public Dictionary<string, string> PackRun { get; set; } = new(StringComparer.OrdinalIgnoreCase); public string PackRunChannels { get; set; } = "1"; public int PackRunMaxSecs { get; set; } = 3600;
        /// <summary>Kết nối WMS (hợp đồng e09) khai trên giao diện; null = dùng tham số dòng lệnh (--wms-port/--wms-bind/--bin-map) nếu có.</summary>
        public WmsCfg? Wms { get; set; }
        /// <summary>Tự kiểm kết nối thiết bị mỗi 30 s khi tủ rảnh (chỉ thử TCP/cổng COM, không gửi lệnh nào). Mặc định tắt.</summary>
        public bool AutoProbe { get; set; } }
    public sealed class WmsCfg { public bool Enabled { get; set; } public string Bind { get; set; } = "localhost"; public int Port { get; set; } = 8090; public string Key { get; set; } = "";
        public Dictionary<string, int> BinMap { get; set; } = new(StringComparer.OrdinalIgnoreCase); }
    private readonly object _wmsGate = new(); private WmsApi? _wms; private CancellationTokenSource? _wmsCts; private WmsCfg? _wmsArgs; private string _wmsState = "off";
    private WmsCfg WmsEffective(out string source) { var w = LoadSettings().Wms; if (w != null) { source = "settings"; return w; } if (_wmsArgs != null) { source = "args"; return _wmsArgs; } source = "default"; return new WmsCfg(); }
    /// <summary>Mở (hoặc mở lại) cổng nhận job của RB-WMS theo cấu hình đang có hiệu lực. Chỉ mở khi console nối tủ thật.</summary>
    public void WmsApply(WmsCfg? fromArgs = null)
    {
        if (fromArgs != null) _wmsArgs = fromArgs;
        var c = WmsEffective(out _);
        lock (_wmsGate)
        {
            try { _wmsCts?.Cancel(); } catch { }
            _wmsCts = null; _wms = null;
            if (!_live) { _wmsState = "sim"; return; }
            if (!c.Enabled) { _wmsState = "off"; return; }
            var api = new WmsApi(_his, WmsStart, WmsStop, string.IsNullOrEmpty(c.Key) ? null : c.Key, jobsFile: Path.Combine(_dir, "wms-jobs.json"));
            api.ChannelBusy = ch => { var rl = RigLive.ReadCh(ch); bool b = rl != null && !rl.Done; lock (_lock) b |= _recording.Contains(ch); return b; };
            foreach (var kv in c.BinMap) if (kv.Value is >= 1 and <= 4) api.BinMap[kv.Key] = kv.Value;
            var cts = new CancellationTokenSource(); _wmsCts = cts; _wms = api; _wmsState = "on";
            Console.WriteLine($"[console] WMS e09 http://{c.Bind}:{c.Port}/jobs · bin→kênh: {api.BinMap.Count} mục · executor TỦ THẬT · key={(string.IsNullOrEmpty(c.Key) ? "tắt" : "BẬT")}");
            _ = api.Serve(c.Port, cts.Token, c.Bind);
        }
    }
    private static List<object> LocalIps()
    {
        var l = new List<object>();
        try
        {
            foreach (var ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != System.Net.NetworkInformation.OperationalStatus.Up || ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Loopback) continue;
                foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    if (ua.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork) l.Add(new { ip = ua.Address.ToString(), name = ni.Name });
            }
        } catch { }
        return l;
    }
    private (int, string, string) WmsRoute(string method, string reqBody, string who)
    {
        if (method == "GET")
        {
            var c = WmsEffective(out var src); WmsApi? w; string stt; lock (_wmsGate) { w = _wms; stt = _wmsState; }
            return Json(new { cfg = new { c.Enabled, c.Bind, c.Port, c.BinMap, keySet = !string.IsNullOrEmpty(c.Key) }, source = src, live = _live,
                state = stt == "on" ? (w!.Listening ? "listening" : w.ListenError != "" ? "error" : "starting") : stt, error = w?.ListenError ?? "", ips = LocalIps(),
                stats = new { requests = w?.Requests ?? 0, lastFrom = w?.LastFrom ?? "", lastAt = w?.LastAt ?? "", lastPath = w?.LastPath ?? "" }, jobs = w?.JobsView() ?? new List<object>() });
        }
        var q = JsonSerializer.Deserialize<WmsSave>(reqBody, J) ?? new();
        var prl = RigLive.Read(); bool busy = prl != null && !prl.Done; lock (_lock) busy |= _recording.Count > 0;
        if (busy) return Err(409, "wms_busy");
        string bind = Clip(q.Bind, 60); if (bind == "") bind = "localhost";
        if (bind != "localhost" && !LocalIps().Any(o => (string)o.GetType().GetProperty("ip")!.GetValue(o)! == bind)) return Err(400, "wms_bad_bind");
        if (q.Port < 1024 || q.Port > 65535) return Err(400, "wms_bad_port");
        var cur = LoadSettings(); var old = WmsEffective(out _);
        var n = new WmsCfg { Enabled = q.Enabled, Bind = bind, Port = q.Port, Key = q.Key == null ? old.Key : Clip(q.Key, 80) };
        foreach (var kv in q.BinMap ?? new())
        {
            string b = Clip(kv.Key, 40); if (b == "" || b.Any(ch => !(char.IsLetterOrDigit(ch) || ch is '-' or '_' or '.'))) return Err(400, "wms_bad_bin");
            if (kv.Value < 1 || kv.Value > 4) return Err(400, "wms_bad_channel");
            n.BinMap[b] = kv.Value; if (n.BinMap.Count > 64) return Err(400, "wms_bad_bin");
        }
        cur.Wms = n; lock (_lock) File.WriteAllText(SetPath, JsonSerializer.Serialize(cur, JW));
        _audit.Record(who, "wms-config", $"{(n.Enabled ? "bật" : "tắt")} · {n.Bind}:{n.Port} · {string.Join(", ", n.BinMap.Select(kv => kv.Key + "→" + kv.Value))} · khoá {(n.Key == "" ? "không" : "có")}");
        WmsApply();
        return Json(new { ok = true });
    }
    private sealed class AutoReq { public bool On { get; set; } }
    private sealed class WmsSave { public bool Enabled { get; set; } public string Bind { get; set; } = ""; public int Port { get; set; } = 8090; public string? Key { get; set; } public Dictionary<string, int>? BinMap { get; set; } }
    /// <summary>Khởi động chuỗi chạy có pack ở tiến trình riêng (mặc định: chính file chạy này với --rig-charge). Selftest thay bằng hàm giả.</summary>
    public Func<List<string>, string, Action<int>?, (bool ok, string msg)>? PackLauncher;
    /// <summary>Đang có lần chạy có pack khác? Mặc định xem file trạng thái + khoá kết nối tủ; selftest thay bằng hàm giả.</summary>
    public Func<bool>? PackBusy;
    public PackModel? FindModel(string name) => LoadModels().FirstOrDefault(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
    public static List<string> SplitArgs(string s)
    {
        var o = new List<string>(); var sb = new System.Text.StringBuilder(); bool q = false, any = false;
        foreach (char ch in s ?? "") { if (ch == '"') { q = !q; any = true; } else if (char.IsWhiteSpace(ch) && !q) { if (sb.Length > 0 || any) o.Add(sb.ToString()); sb.Clear(); any = false; } else sb.Append(ch); }
        if (sb.Length > 0 || any) o.Add(sb.ToString()); return o;
    }
    /// <summary>Start với quy trình có sạc/xả: chạy CHUỖI CÓ PACK (crash-PWM, BMS, cách điện, HV, OCV, giám sát BMS) ở tiến trình riêng, không gửi thẳng xuống tủ.
    /// Trả null nếu quy trình chỉ gồm bước nghỉ (đi đường cũ).</summary>
    public (int status, string ctype, string body)? PackStart(int ch, string fname, string fpath, PackModel? pm, string bc, bool pauseAfter, string who, bool withPack = false)
    {
        string? notRest; try { notRest = RigCharge.RestOnlyProblem(TestFlow.LoadActive(fpath)); } catch (Exception e) { return Err(400, "bad_flow: " + e.Message); }
        if (notRest == null && !withPack) return null;   // WithPack: quy trình toàn bước NGHỈ nhưng vẫn chạy CÓ PACK (đóng HV, dòng 0) — thử an toàn trước khi sạc/xả
        if (pm == null) return Err(409, "pack_need_model");
        if (!string.Equals(fname, pm.Flow, StringComparison.OrdinalIgnoreCase)) return Err(409, "flow_mismatch");
        if (pauseAfter) return Err(400, "pack_no_pause");
        var r = PackLaunch(ch, fpath, pm, bc, who);
        if (r.code != "") return Err(r.code == "need_barcode" ? 400 : 409, r.code);
        return r.ok
            ? Json(new { ok = true, pack = true, runId = r.id, log = $"Đã khởi động lần chạy CÓ PACK trên kênh {ch} ({r.msg}).\nModel {pm.Name} · quy trình {pm.Flow} · mã {bc}\nTheo dõi và dừng ở ô \"Lần chạy\" trên trang Tổng quan. Log: {r.log}" })
            : Json(new { ok = false, pack = true, log = "KHÔNG khởi động được lần chạy có pack: " + r.msg });
    }
    /// <summary>Kiểm điều kiện rồi khởi động chuỗi có pack cho một model. Lần chạy được tạo sẵn trong Lịch sử (mã trả về) để nơi gọi (giao diện, WMS) theo dõi;
    /// tiến trình con ghi tiếp vào đúng mã đó. Tiến trình con thoát mà lần chạy còn "running" -> ghi Không đạt kèm mã thoát.</summary>
    public (bool ok, string code, string id, string log, string msg) PackLaunch(int ch, string fpath, PackModel pm, string bc, string who)
    {
        var st = LoadSettings();
        if (ApprovalState(pm) != "approved") return (false, "not_approved", "", "", "");          // chạy có pack: luôn cần model đã duyệt, không phụ thuộc cài đặt
        if (bc == "") return (false, "need_barcode", "", "", "");
        if (!st.PackRun.TryGetValue(pm.Name, out var extra)) return (false, "pack_not_configured", "", "", "");
        if (!st.PackRunChannels.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries).Contains(ch.ToString())) return (false, "pack_channel", "", "", "");
        if ((PackBusy ?? (() => { var rl = RigLive.ReadCh(ch); return (rl != null && !rl.Done) || CabinetLinkLock.HeldByOther(); }))()) return (false, "rig_busy", "", "", "");   // bận theo KÊNH (nhiều kênh chạy song song in-process); link-lock = có subprocess --rig-* ngoài
        lock (_lock) if (_recording.Contains(ch)) return (false, "channel_busy", "", "", "");
        lock (_probeGate) { }   // chờ lượt kiểm thiết bị đang dở (nếu có) xong rồi mới khởi động chuỗi có pack
        string id; try { id = _his.StartRun(new RunRecord { Model = pm.Name, Flow = "rig-charge", Channel = ch, BarCode = bc, Source = "live" }); } catch (Exception e) { return (false, "", "", "", "không tạo được lần chạy trong Lịch sử: " + e.Message); }
        var args = new List<string> { "--rig-charge", ch.ToString(), "--stage", "charge", "--flow", fpath, "--model", pm.Name, "--barcode", bc, "--his", _dir, "--his-id", id, "--can-log",
            "--max-secs", Math.Clamp(st.PackRunMaxSecs, 60, 36000).ToString() };
        if (EffDbc(pm, st) is { source: "model" or "station" } ed) { args.Add("--dbc"); args.Add(ed.path); }   // file DBC theo model (yc #10); "packrun" đã có sẵn trong extra
        if (pm.Profile != "" && File.Exists(pm.Profile)) { args.Add("--spec"); args.Add(pm.Profile); }   // bảng kiểm trước/trong/sau (yc #1, #2)
        if (!pm.SpecJudge) args.Add("--no-spec-judge");
        if (!string.IsNullOrWhiteSpace(st.PackCodeSignal)) { args.Add("--pack-code"); args.Add(st.PackCodeSignal.Trim()); }  // check mã pack BMS (yc #8)
        args.AddRange(SplitArgs(extra)); args.Add("--go");
        string plog = Path.Combine(_dir, "pack-test-log", $"console-{DateTime.Now:yyyyMMdd-HHmmss}-ch{ch}.txt");
        void Orphan(string why) { try { var rec = _his.GetRun(id); if (rec != null && string.Equals(rec.Result, "running", StringComparison.OrdinalIgnoreCase)) { rec.Reasons = why; _his.SaveRun(rec); _his.EndRun(id, "Fail", DateTime.Now.ToString("o")); } } catch { } }
        var res = (PackLauncher ?? LaunchPackRun)(args, plog, code => { Orphan($"lần chạy có pack kết thúc trước khi ghi kết quả (mã thoát {code}) — xem {Path.GetFileName(plog)}"); System.Threading.Tasks.Task.Run(() => AutoExportReport(id)); });
        if (!res.ok) Orphan("không khởi động được lần chạy có pack: " + res.msg);
        _audit.Record(who, "pack-start", $"kênh {ch} · {pm.Flow} · {pm.Name} · {bc} · {(res.ok ? "đã khởi động " + id : "LỖI " + res.msg)}");
        return (res.ok, "", id, plog, res.msg);
    }
    /// <summary>Khởi động chuỗi có pack: khi console nối tủ thật (--live) và build có card -> chạy IN-PROCESS (nhiều kênh dùng chung
    /// MỘT card PCI-1734, writer + realtime của Dashboard); ngược lại -> tiến trình con như cũ. onExit(mã) gọi khi lần chạy kết thúc.</summary>
    private (bool ok, string msg) LaunchPackRun(List<string> args, string logPath, Action<int>? onExit)
    {
#if RB_DAQNAVI && RB_SERIAL
        if (_live && Dashboard.LiveOn)
        {
            try { Directory.CreateDirectory(Path.GetDirectoryName(logPath)!); File.WriteAllText(logPath, $"[console] chạy IN-PROCESS (dùng chung card PCI-1734) lúc {DateTime.Now:o}\n  args: {string.Join(' ', args)}\n  (nhật ký chi tiết: xem Lịch sử lần chạy + ô Lần chạy trên trang Tổng quan)\n"); } catch { }
            int rc = RigCharge.StartInProcess(args, Dashboard.LiveCabWriter, Dashboard.LiveRt, Dashboard.CabinetConnected, onExit);
            return rc == 0 ? (true, "in-process (dùng chung card)") : (false, $"in-process không khởi động được (mã {rc}) — xem console/{Path.GetFileName(logPath)}");
        }
#endif
        return SpawnPackRun(args, logPath, onExit);
    }
    private static (bool ok, string msg) SpawnPackRun(List<string> args, string logPath, Action<int>? onExit)
    {
        try
        {
            string exe = Path.Combine(AppContext.BaseDirectory, "rb-cabinet-host.exe"), dll = Path.Combine(AppContext.BaseDirectory, "rb-cabinet-host.dll");
            var psi = new System.Diagnostics.ProcessStartInfo { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = AppContext.BaseDirectory };
            if (File.Exists(exe)) psi.FileName = exe; else { psi.FileName = "dotnet"; psi.ArgumentList.Add(dll); }
            foreach (var a in args) psi.ArgumentList.Add(a);
            Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
            var p = System.Diagnostics.Process.Start(psi); if (p == null) return (false, "không khởi động được tiến trình");
            var w = new StreamWriter(logPath, false, new System.Text.UTF8Encoding(false)) { AutoFlush = true }; object wl = new();
            void Line(string? l) { if (l != null) lock (wl) try { w.WriteLine(l); } catch { } }
            p.OutputDataReceived += (_, e) => Line(e.Data); p.ErrorDataReceived += (_, e) => Line(e.Data); p.EnableRaisingEvents = true;
            p.Exited += (_, _) => { try { p.WaitForExit(2000); } catch { } int ec = -1; try { ec = p.ExitCode; } catch { } lock (wl) try { w.WriteLine($"[console] tiến trình kết thúc, mã thoát {ec}"); w.Dispose(); } catch { } try { onExit?.Invoke(ec); } catch { } };
            p.BeginOutputReadLine(); p.BeginErrorReadLine();
            return (true, $"pid {p.Id}");
        }
        catch (Exception e) { return (false, e.Message); }
    }
    /// <summary>Một model pack: mẫu mã sản xuất (khớp đúng hoặc tiền tố kết thúc '*') + quy trình test gắn với model.</summary>
    public sealed class PackModel
    {
        public string Name { get; set; } = ""; public string PnPattern { get; set; } = ""; public string Flow { get; set; } = ""; public string Note { get; set; } = "";
        // Tiêu chí Đạt/Không đạt — người dùng tự nhập (để trống = không xét). Lưu trong thư mục dữ liệu của trạm, ngoài git.
        public double? SocEndMin { get; set; } public double? SocEndMax { get; set; } public double? PackVMin { get; set; } public double? PackVMax { get; set; } public double? TempMax { get; set; }
        // Duyệt: quản trị duyệt đúng nội dung quy trình tại thời điểm đó (băm SHA-256). Sửa quy trình hoặc model -> phải duyệt lại.
        public string ApprovedBy { get; set; } = ""; public string ApprovedAt { get; set; } = ""; public string FlowHash { get; set; } = "";
        // Đường dẫn file hồ sơ giới hạn pack (pack-ho-so-LOCAL\*.json) để sinh báo cáo đầy đủ bằng công cụ python. Để trống = không bật nút Báo cáo đầy đủ.
        public string Profile { get; set; } = "";
        /// <summary>File DBC riêng của model (nhiều file cách nhau bằng ;). Trống = theo PackRun của model, rồi tới file chung của trạm.</summary>
        public string Dbc { get; set; } = "";
        /// <summary>true = mục không đạt trong bảng kiểm trước/trong/sau làm cả lần chạy FAIL. Model chỉ để thử hoặc sạc bù thì tắt.</summary>
        public bool SpecJudge { get; set; } = true;
    }
    /// <summary>Một model có thể có nhiều mẫu mã sản xuất, cách nhau bằng ; , hoặc khoảng trắng.</summary>
    public static string[] PnList(string? s) => (s ?? "").Split(new[] { ';', ',', ' ', '\t', '\r', '\n', '/' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    private string FlowPath(string name) => Path.Combine(_dir, "flows", name + ".json");
    private string FlowHashNow(string name) { try { return name != "" && File.Exists(FlowPath(name)) ? Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(FlowPath(name)))) : ""; } catch { return ""; } }
    /// <summary>"approved" = đã duyệt và quy trình chưa đổi; "stale" = quy trình đã đổi sau khi duyệt; "none" = chưa duyệt.</summary>
    private string ApprovalState(PackModel m) => m.FlowHash == "" ? "none" : m.FlowHash == FlowHashNow(m.Flow) ? "approved" : "stale";
    /// <summary>Đánh giá một lần chạy theo tiêu chí của model. socKnown=false khi chưa có SOC từ BMS (lần chạy tủ thật hiện nay).</summary>
    public static (string result, string reasons) Judge(PackModel? m, bool completed, bool protect, bool socKnown, double socEnd, double vMin, double vMax, double tMax)
    {
        var why = new List<string>(); var inv = CultureInfo.InvariantCulture;
        if (protect) why.Add("tủ vào Bảo vệ");
        if (!completed) why.Add("quy trình chưa hoàn tất");
        if (m != null)
        {
            if (m.SocEndMin is { } a || m.SocEndMax is { })
            {
                if (!socKnown) why.Add("chưa có SOC từ BMS để xét");
                else if (socEnd < (m.SocEndMin ?? double.MinValue) || socEnd > (m.SocEndMax ?? double.MaxValue)) why.Add(string.Format(inv, "SOC cuối {0:0.#} % ngoài [{1}–{2}]", socEnd, m.SocEndMin, m.SocEndMax));
            }
            if (m.PackVMin is { } vl && vMin < vl) why.Add(string.Format(inv, "áp thấp nhất {0:0.#} V < {1}", vMin, vl));
            if (m.PackVMax is { } vh && vMax > vh) why.Add(string.Format(inv, "áp cao nhất {0:0.#} V > {1}", vMax, vh));
            if (m.TempMax is { } th && tMax > th) why.Add(string.Format(inv, "nhiệt cao nhất {0:0.#} °C > {1}", tMax, th));
        }
        return why.Count == 0 ? ("Pass", m == null ? "hoàn tất, không có tiêu chí model" : "đạt mọi tiêu chí của model") : ("Fail", string.Join("; ", why));
    }
    /// <summary>Bảng tiêu chí nghiệm thu của model đối chiếu số đo (cùng ngưỡng với Judge). Rỗng khi model không đặt tiêu chí. skip = chưa đo được.</summary>
    public static List<CritRow> Criteria(PackModel? m, bool socKnown, double socEnd, double vMin, double vMax, double tMax)
    {
        var rows = new List<CritRow>(); if (m == null) return rows;
        var inv = CultureInfo.InvariantCulture; string F(double x) => x.ToString("0.#", inv);
        if (m.SocEndMin is not null || m.SocEndMax is not null)
        {
            string lim = $"[{(m.SocEndMin is { } lo ? F(lo) : "−∞")}–{(m.SocEndMax is { } hi ? F(hi) : "+∞")}] %";
            if (!socKnown) rows.Add(new CritRow { Key = "soc", Limit = lim, Measured = "", Status = "skip" });
            else { bool ok = socEnd >= (m.SocEndMin ?? double.MinValue) && socEnd <= (m.SocEndMax ?? double.MaxValue); rows.Add(new CritRow { Key = "soc", Limit = lim, Measured = F(socEnd) + " %", Status = ok ? "pass" : "fail" }); }
        }
        bool vMeas = vMin <= vMax;
        if (m.PackVMin is { } vl) rows.Add(new CritRow { Key = "vmin", Limit = "≥ " + F(vl) + " V", Measured = vMeas ? F(vMin) + " V" : "", Status = !vMeas ? "skip" : vMin >= vl ? "pass" : "fail" });
        if (m.PackVMax is { } vh) rows.Add(new CritRow { Key = "vmax", Limit = "≤ " + F(vh) + " V", Measured = vMeas ? F(vMax) + " V" : "", Status = !vMeas ? "skip" : vMax <= vh ? "pass" : "fail" });
        if (m.TempMax is { } th) { bool tMeas = tMax > double.MinValue; rows.Add(new CritRow { Key = "tmax", Limit = "≤ " + F(th) + " °C", Measured = tMeas ? F(tMax) + " °C" : "", Status = !tMeas ? "skip" : tMax <= th ? "pass" : "fail" }); }
        return rows;
    }
    private static readonly JsonSerializerOptions JW = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    private string SetPath => Path.Combine(_dir, "settings.json");
    private string ModelsPath => Path.Combine(_dir, "models.json");
    private StationSettings LoadSettings() { try { return File.Exists(SetPath) ? JsonSerializer.Deserialize<StationSettings>(File.ReadAllText(SetPath), JW) ?? new() : new(); } catch { return new(); } }
    private List<PackModel> LoadModels() { try { return File.Exists(ModelsPath) ? JsonSerializer.Deserialize<List<PackModel>>(File.ReadAllText(ModelsPath), JW) ?? new() : new(); } catch { return new(); } }
    private static string Clip(string? s, int n) { s = new string((s ?? "").Where(c => !char.IsControl(c)).ToArray()).Trim(); return s.Length > n ? s[..n] : s; }
    private static string FlowSafe(string? s) => new((s ?? "").Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_').ToArray());
    private static string Ver() { var a = typeof(RbConsole).Assembly; string built = ""; try { built = File.GetLastWriteTime(a.Location).ToString("yyyy-MM-dd HH:mm"); } catch { } return $"rb-cabinet-host {a.GetName().Version} · build {built}"; }
    public sealed class AuthReq { public string User { get; set; } = ""; public string Pass { get; set; } = ""; public string Old { get; set; } = ""; public string Role { get; set; } = ""; }

    private static (int, string, string) Err(int status, string code) => (status, "application/json", "{\"error\":\"" + code + "\"}");
    private static bool NameOk(string n) => n.Length is >= 1 and <= 32 && n.All(ch => char.IsLetterOrDigit(ch) || ch is '.' or '_' or '-');
    private const int MinPass = 8;

    private void SaveUsers() => AuthService.Save(_usersPath, _auth.Users);
    private int Admins() => _auth.Users.Count(u => u.Role == Role.Admin);

    /// <summary>Các route không cần token: trạng thái đăng nhập, tạo admin đầu tiên, đăng nhập, đăng xuất.</summary>
    private (int, string, string)? AuthRoutes(string method, string path, string body, string? token)
    {
        if (method == "GET" && path == "/api/me")
        {
            if (!_requireAuth) return Json(new { auth = false, setup = false, user = "local", role = "Admin" });
            var u = _auth.Validate(token);
            return Json(new { auth = true, setup = _auth.Count == 0, user = u?.Name, role = u?.Role.ToString() });
        }
        if (!_requireAuth || method != "POST") return null;
        if (path == "/api/setup")
        {   // chỉ khi CHƯA có user nào: người đứng máy tự đặt tài khoản quản trị đầu tiên (không có mật khẩu mặc định)
            var r = JsonSerializer.Deserialize<AuthReq>(body, J) ?? new();
            lock (_lock)
            {
                if (_auth.Count != 0) return Err(409, "setup_done");
                if (!NameOk(r.User)) return Err(400, "bad_user");
                if (r.Pass.Length < MinPass) return Err(400, "weak_pass");
                var (salt, hash) = PassHash.Create(r.Pass);
                _auth.Set(new AuthUser { Name = r.User, Role = Role.Admin, Salt = salt, Hash = hash }); SaveUsers();
            }
            _audit.Record(r.User, "setup", "tạo admin đầu tiên");
            return Json(new { ok = true, token = _auth.Login(r.User, r.Pass), user = r.User, role = "Admin" });
        }
        if (path == "/api/login")
        {
            var r = JsonSerializer.Deserialize<AuthReq>(body, J) ?? new();
            long now = Environment.TickCount64;
            lock (_lock) if (_fails.TryGetValue(r.User, out var f) && f.until > now) return Err(429, "locked");
            if (_auth.Find(r.User) == null) PassHash.Create(r.Pass);      // tốn thời gian như nhau dù user có hay không
            var tok = _auth.Login(r.User, r.Pass);
            if (tok == null)
            {
                lock (_lock)
                {
                    int n = (_fails.TryGetValue(r.User, out var f) ? f.n : 0) + 1;
                    _fails[r.User] = n >= 5 ? (0, now + 60_000) : (n, 0);   // sai 5 lần -> khoá 60 s
                    if (_fails.Count > 500) _fails.Clear();
                }
                _audit.Record(NameOk(r.User) ? r.User : "?", "login-fail");
                return Err(401, "bad_login");
            }
            lock (_lock) _fails.Remove(r.User);
            var u = _auth.Validate(tok)!;
            _audit.Record(u.Name, "login");
            return Json(new { ok = true, token = tok, user = u.Name, role = u.Role.ToString() });
        }
        if (path == "/api/logout")
        {
            var u = _auth.Validate(token);
            if (u != null) { _auth.Logout(token!); _audit.Record(u.Name, "logout"); }
            return Json(new { ok = true });
        }
        return null;
    }

    /// <summary>Quyền tối thiểu của 1 route. Đọc = Viewer; chạy mô phỏng / lưu = Operator; người dùng + nhật ký = Admin.</summary>
    private static Role Need(string method, string path) =>
        path.StartsWith("/api/users") || path == "/api/audit" || (method != "GET" && (path == "/api/settings" || path == "/api/wms" || path == "/api/backup" || path == "/api/update" || path.StartsWith("/api/models"))) ? Role.Admin
        : method == "GET" || path is "/api/validate" or "/api/password" ? Role.Viewer
        : Role.Operator;

    private (int, string, string) UserRoutes(string method, string path, string body, AuthUser me, string? token)
    {
        if (method == "GET" && path == "/api/users") return Json(_auth.Users.Select(u => new { name = u.Name, role = u.Role.ToString() }));
        if (method == "GET" && path == "/api/audit") return Json(_audit.Tail(201).Reverse().Where(l => !l.StartsWith("time,")).Take(200));
        var r = JsonSerializer.Deserialize<AuthReq>(body, J) ?? new();
        if (path == "/api/password")
        {
            if (!_requireAuth) return Err(400, "auth_off");
            if (!PassHash.Verify(r.Old, me.Salt, me.Hash)) return Err(403, "bad_old_pass");
            if (r.Pass.Length < MinPass) return Err(400, "weak_pass");
            var (salt, hash) = PassHash.Create(r.Pass);
            lock (_lock) { _auth.Set(new AuthUser { Name = me.Name, Role = me.Role, Salt = salt, Hash = hash }); SaveUsers(); }
            _auth.DropSessions(me.Name, keep: token);
            _audit.Record(me.Name, "password");
            return Json(new { ok = true });
        }
        if (path == "/api/users")
        {   // thêm mới (cần mật khẩu) hoặc sửa vai trò / đặt lại mật khẩu của user có sẵn
            if (!NameOk(r.User)) return Err(400, "bad_user");
            if (!Enum.TryParse<Role>(r.Role, true, out var role) || !Enum.IsDefined(role)) return Err(400, "bad_role");
            lock (_lock)
            {
                var old = _auth.Find(r.User);
                if (old == null && r.Pass.Length < MinPass) return Err(400, "weak_pass");
                if (r.Pass.Length is > 0 and < MinPass) return Err(400, "weak_pass");
                if (old != null && old.Role == Role.Admin && role != Role.Admin && Admins() <= 1) return Err(409, "last_admin");
                var (salt, hash) = r.Pass.Length > 0 ? PassHash.Create(r.Pass) : (old!.Salt, old.Hash);
                _auth.Set(new AuthUser { Name = old?.Name ?? r.User, Role = role, Salt = salt, Hash = hash }); SaveUsers();
                if (old != null) _auth.DropSessions(old.Name, keep: token);
                _audit.Record(me.Name, old == null ? "user-add" : "user-edit", $"{r.User} {role}{(old != null && r.Pass.Length > 0 ? " +đặt lại mật khẩu" : "")}");
            }
            return Json(new { ok = true });
        }
        if (path == "/api/users/delete")
        {
            lock (_lock)
            {
                var old = _auth.Find(r.User); if (old == null) return Err(404, "no_user");
                if (string.Equals(old.Name, me.Name, StringComparison.OrdinalIgnoreCase)) return Err(409, "self_delete");
                if (old.Role == Role.Admin && Admins() <= 1) return Err(409, "last_admin");
                _auth.Remove(old.Name); SaveUsers();
            }
            _audit.Record(me.Name, "user-delete", r.User);
            return Json(new { ok = true });
        }
        return Err(404, "no_route");
    }

    /// <summary>Quy trình mặc định khi chưa soạn: sạc CC tới SOC 31 % → nghỉ 5 phút (giá trị minh hoạ cho mô phỏng).</summary>
    public static TestFlow DefaultFlow() => TestFlow.Parse(
        "{\"name\":\"mac-dinh\",\"steps\":[{\"name\":\"Charge\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":31,\"action\":\"Next\"}]}," +
        "{\"name\":\"Rest\",\"mode\":\"Rest\",\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":300,\"action\":\"Stop\"}]}]}");

    public (int status, string ctype, string body) Handle(string method, string path, string? query, string reqBody, string? token = null)
    {
        try
        {
            if (method == "GET" && path == "/") return (200, "text/html; charset=utf-8", ConsoleHtml.Page);
            if (method == "GET" && path == "/api/logos") return Json(new { vendor = LogoDataUri(_dir, "vendor"), customer = LogoDataUri(_dir, "customer") });
            if (AuthRoutes(method, path, reqBody, token) is { } ar) return ar;

            var me = _requireAuth ? _auth.Validate(token) : new AuthUser { Name = "local", Role = Role.Admin };
            if (me == null) return Err(401, "login_required");
            if (me.Role < Need(method, path)) return Err(403, "forbidden");
            string who = me.Name;

            if (path.StartsWith("/api/users") || path is "/api/audit" or "/api/password") return UserRoutes(method, path, reqBody, me, token);
            // ── Tủ thật (chỉ khi chạy --console --live): cùng kết nối + cùng đường lệnh có E-STOP của màn theo dõi ──
            if (method == "GET" && path == "/api/live")
                return (200, "application/json", _live && Dashboard.LiveOn ? "{\"live\":true,\"state\":" + Dashboard.LiveStateJson() + "}" : "{\"live\":false}");
            if (path.StartsWith("/api/live/"))
            {
                if (!_live || !Dashboard.LiveOn) return Err(409, "live_off");
                if (method == "GET" && path == "/api/live/cabinet") return (200, "application/json", Dashboard.CabinetInfoJson(refresh: false));
                if (method == "POST" && path == "/api/live/cabinet") { _audit.Record(who, "cabinet-read"); return (200, "application/json", Dashboard.CabinetInfoJson(refresh: true)); }
                if (method == "POST" && path == "/api/live/op")
                {
                    var r = JsonSerializer.Deserialize<LiveReq>(reqBody, J) ?? new();
                    if (r.Channel < 1 || r.Channel > 4) return Err(400, "bad_channel");
                    if (r.Op is not ("start" or "stop" or "clear" or "hold" or "resume" or "jump")) return Err(400, "bad_op");
                    string fname = new string((r.Flow ?? "").Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_').ToArray());
                    string? fpath = null;
                    string model = Clip(r.Model, 40), bc = Clip(r.BarCode, 64).Replace(",", ""); PackModel? livePm = null;
                    if (r.Op == "start")
                    {   // mã sản xuất + model: model chọn tay, hoặc tự nhận theo mẫu mã; quy trình lấy theo model nếu không chọn riêng
                        var models = LoadModels();
                        if (LoadSettings().RequireBarcode && bc == "") return Err(400, "need_barcode");
                        if (model == "" && bc != "")
                        {
                            var hit = new PackRouter(models.SelectMany(m => PnList(m.PnPattern).Select(p => new PnRule { Pattern = p, Model = m.Name }))).Resolve(bc);
                            if (hit.ok) model = hit.model;
                        }
                        var pm = models.FirstOrDefault(m => string.Equals(m.Name, model, StringComparison.OrdinalIgnoreCase));
                        if (model != "" && pm == null) return Err(404, "no_model");
                        if (pm != null)
                        {
                            model = pm.Name; if (fname == "") fname = pm.Flow;
                            if (LoadSettings().RequireApproval)
                            {   // chạy tủ thật theo model: phải đúng quy trình của model và quy trình đó đã được duyệt, chưa bị sửa
                                if (!string.Equals(fname, pm.Flow, StringComparison.OrdinalIgnoreCase)) return Err(409, "flow_mismatch");
                                if (ApprovalState(pm) != "approved") return Err(409, "not_approved");
                            }
                        }
                        livePm = pm;
                    }
                    if (r.Op == "start" && fname != "")
                    {
                        fpath = Path.Combine(_dir, "flows", fname + ".json");
                        if (!File.Exists(fpath)) return Err(404, "no_flow");
                    }
                    if (r.Op == "start" && fpath != null && PackStart(r.Channel, fname, fpath, livePm, bc, r.PauseAfter, who, r.WithPack) is { } packRes) return packRes;
                    string log = Dashboard.LiveOp(r.Op, r.Channel, r.Step, fpath, r.PauseAfter);
                    bool ok = log.Contains("KẾT QUẢ: OK");
                    _audit.Record(who, "live-" + r.Op, $"kênh {r.Channel}{(r.Op == "jump" ? " bước " + r.Step : "")}{(fpath != null ? " · " + fname : "")}{(r.Op == "start" && model != "" ? " · " + model : "")}{(r.Op == "start" && bc != "" ? " · " + bc : "")} · {(ok ? "OK" : "LỖI")}");
                    if (ok && r.Op == "start") LiveRecord(r.Channel, fpath != null ? fname : "3 bước nghỉ", model == "" ? "tủ thật" : model, bc, livePm);
                    return Json(new { ok, log });
                }
                return Err(404, "no_route");
            }
            if (path == "/api/wms") return WmsRoute(method, reqBody, who);
            if (path == "/api/settings")
            {
                if (method == "GET") return Json(new { settings = LoadSettings(), version = Ver(), dataDir = _dir });
                var s = JsonSerializer.Deserialize<StationSettings>(reqBody, J) ?? new();
                static Party P(Party? p) { p ??= new(); return new Party { Name = Clip(p.Name, 120), Address = Clip(p.Address, 240), Phone = Clip(p.Phone, 60), Email = Clip(p.Email, 120), Website = Clip(p.Website, 120), Contact = Clip(p.Contact, 120) }; }
                var clean = new StationSettings { Customer = P(s.Customer), Vendor = P(s.Vendor), Plant = Clip(s.Plant, 120), Line = Clip(s.Line, 120), Station = Clip(s.Station, 120), RequireBarcode = s.RequireBarcode, RequireApproval = s.RequireApproval, DbcPath = Clip(s.DbcPath, 300), ReportDir = Clip(s.ReportDir, 300), PackCodeSignal = Clip(s.PackCodeSignal, 120) };
                { var cur = LoadSettings(); clean.PackRun = cur.PackRun; clean.PackRunChannels = cur.PackRunChannels; clean.PackRunMaxSecs = cur.PackRunMaxSecs; clean.Wms = cur.Wms; clean.AutoProbe = cur.AutoProbe; }   // phần chạy có pack chỉ sửa trong file của trạm
                lock (_lock) File.WriteAllText(SetPath, JsonSerializer.Serialize(clean, JW));
                _audit.Record(who, "settings-save");
                return Json(new { ok = true });
            }
            if (path == "/api/models/checks") return ModelChecks(method, Q(query, "name") ?? "", reqBody, who);
            if (path == "/api/models/dbc") return ModelDbc(method, Q(query, "name") ?? "", reqBody, who);
            if (method == "GET" && path == "/api/models/signals") return ModelSignals(Q(query, "name") ?? "");
            if (method == "GET" && path == "/api/runs/export") return RunsExport(query, who);
            if (method == "GET" && path == "/api/run/checks") return RunChecks(Q(query, "id") ?? "");
            if (path == "/api/models/limits") return ModelLimits(method, Q(query, "name") ?? "", reqBody, who);
            if (path == "/api/models")
            {
                if (method == "GET") return Json(LoadModels().Select(x => new { x.Name, x.PnPattern, x.Flow, x.Note, x.SocEndMin, x.SocEndMax, x.PackVMin, x.PackVMax, x.TempMax, x.SpecJudge, x.Dbc, x.ApprovedBy, x.ApprovedAt, Approval = ApprovalState(x) }));
                var m = JsonSerializer.Deserialize<PackModel>(reqBody, J) ?? new();
                m.ApprovedBy = ""; m.ApprovedAt = ""; m.FlowHash = "";     // lưu lại = phải duyệt lại
                if (LoadModels().FirstOrDefault(x => string.Equals(x.Name, m.Name, StringComparison.OrdinalIgnoreCase)) is { } was) { if (string.IsNullOrEmpty(m.Profile)) m.Profile = was.Profile; m.Dbc = was.Dbc; m.SpecJudge = was.SpecJudge; } else m.Dbc = "";   // sửa model trên giao diện không được làm mất hồ sơ giới hạn
                static double? Lim(double? v, double lo, double hi) => v is { } x && !double.IsNaN(x) ? Math.Clamp(x, lo, hi) : null;
                m.SocEndMin = Lim(m.SocEndMin, 0, 100); m.SocEndMax = Lim(m.SocEndMax, 0, 100); m.PackVMin = Lim(m.PackVMin, 0, 2000); m.PackVMax = Lim(m.PackVMax, 0, 2000); m.TempMax = Lim(m.TempMax, -50, 200);
                m.Name = Clip(m.Name, 40).Replace(",", ""); m.PnPattern = string.Join("; ", PnList(Clip(m.PnPattern, 300))); m.Flow = FlowSafe(m.Flow); m.Note = Clip(m.Note, 200);
                if (m.Name == "") return Err(400, "bad_model");
                if (m.Flow != "" && !File.Exists(Path.Combine(_dir, "flows", m.Flow + ".json"))) return Err(404, "no_flow");
                lock (_lock)
                {
                    var list = LoadModels(); list.RemoveAll(x => string.Equals(x.Name, m.Name, StringComparison.OrdinalIgnoreCase)); list.Add(m);
                    File.WriteAllText(ModelsPath, JsonSerializer.Serialize(list.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList(), JW));
                }
                _audit.Record(who, "model-save", $"{m.Name} · {(m.Flow == "" ? "chưa gắn quy trình" : m.Flow)}");
                return Json(new { ok = true });
            }
            if (method == "POST" && path == "/api/models/approve")
            {
                string name = Clip(Q(query, "name"), 40);
                lock (_lock)
                {
                    var list = LoadModels(); var m = list.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                    if (m == null) return Err(404, "no_model");
                    string h = FlowHashNow(m.Flow); if (h == "") return Err(404, "no_flow");
                    m.FlowHash = h; m.ApprovedBy = who; m.ApprovedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                    File.WriteAllText(ModelsPath, JsonSerializer.Serialize(list, JW));
                    _audit.Record(who, "model-approve", $"{m.Name} · {m.Flow} · {h[..12]}");
                }
                return Json(new { ok = true });
            }
            if (method == "POST" && path == "/api/backup")
            {   // nén dữ liệu trạm thành 1 file zip tại chỗ; KHÔNG kèm tài khoản (users.json) và file ghi mật khẩu
                string bdir = Path.Combine(_dir, "backup"); Directory.CreateDirectory(bdir);
                string zip = Path.Combine(bdir, $"rb-backup-{DateTime.Now:yyyyMMdd-HHmmss}.zip"); int n = 0;
                using (var z = System.IO.Compression.ZipFile.Open(zip, System.IO.Compression.ZipArchiveMode.Create))
                    foreach (var f in Directory.EnumerateFiles(_dir, "*", SearchOption.AllDirectories))
                    {
                        string rel = Path.GetRelativePath(_dir, f).Replace('\\', '/');
                        if (rel.StartsWith("backup/") || rel == "users.json" || rel.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) continue;
                        try { System.IO.Compression.ZipFileExtensions.CreateEntryFromFile(z, f, rel); n++; } catch { }
                    }
                _audit.Record(who, "backup", $"{n} file");
                return Json(new { ok = true, path = zip, files = n, bytes = new FileInfo(zip).Length });
            }
            if (method == "POST" && path == "/api/models/delete")
            {
                string name = Clip(Q(query, "name"), 40);
                lock (_lock)
                {
                    var list = LoadModels(); if (list.RemoveAll(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)) == 0) return Err(404, "no_model");
                    File.WriteAllText(ModelsPath, JsonSerializer.Serialize(list, JW));
                }
                _audit.Record(who, "model-delete", name);
                return Json(new { ok = true });
            }
            if (method == "GET" && path == "/api/report") return PnReport(Q(query, "barcode") ?? "");
            if (method == "GET" && path == "/api/run.report") return RunReportHtml(Q(query, "id") ?? "");
            if (method == "GET" && path == "/api/channels") { lock (_lock) return Json(new { mode = "SIM", channels = _ch }); }
            if (method == "POST" && path == "/api/sim/start")
            {
                var r = JsonSerializer.Deserialize<SimReq>(reqBody, J) ?? new();
                var res = SimStart(r);
                if (res.Item1 == 200) _audit.Record(who, "sim-start", $"kênh {r.Channel} · {(r.Flow == "" ? "mac-dinh" : r.Flow)} · {r.Model}");
                return res;
            }
            if (method == "POST" && path == "/api/sim/stop")
            {
                var r = JsonSerializer.Deserialize<SimReq>(reqBody, J) ?? new();
                var c = _ch.FirstOrDefault(x => x.Ch == r.Channel); c?.Cts?.Cancel();
                if (c != null) _audit.Record(who, "sim-stop", $"kênh {r.Channel}");
                return Json(new { ok = c != null });
            }
            if (method == "GET" && path == "/api/runs")
                return Json(_his.ListRuns().Where(r => InDays(r.StartIso, Day(Q(query, "from")), Day(Q(query, "to")))).Take(Day(Q(query, "from")) + Day(Q(query, "to")) == "" ? 200 : 2000).Select(r => new { r.Id, r.Model, r.Flow, r.BarCode, r.Channel, r.StartIso, r.EndIso, r.Result, r.Source, samples = _his.SampleCount(r.Id) }));
            if (method == "GET" && path == "/api/run") return RunDetail(Q(query, "id") ?? "");
            if (method == "POST" && path == "/api/rig/stop")
            {   // yêu cầu lần chạy dòng lệnh (hv/charge) dừng có trình tự: ghi file yêu cầu, tiến trình đang chạy tự đọc
                int.TryParse(Q(query, "ch"), out int sch);   // ?ch=n dừng đúng kênh đó; thiếu -> lần chạy đang chạy mới nhất
                var rl = sch is >= 1 and <= 4 ? RigLive.ReadCh(sch) : RigLive.Read(); if (rl == null || rl.Done) return Err(409, "no_rig_run");
                File.WriteAllText(RigCharge.StopReqPath(rl.Ch), who + " " + DateTime.Now.ToString("o")); _audit.Record(who, "rig-stop", $"kênh {rl.Ch} {rl.Stage}");
                return Json(new { ok = true });
            }
            if (method == "GET" && path == "/api/run/tele")
            {   // số đo mở rộng của lần chạy dòng lệnh (đồ thị, cell, đầu dò nhiệt, DCIR, sự kiện); lần chạy không có thì trả null
                var id = SafeId(Q(query, "id") ?? ""); if (_his.GetRun(id) == null) return Err(404, "no_run");
                return Json(new { tele = TeleLog.Load(Path.GetDirectoryName(_his.SamplesCsvPath(id))!) });
            }
            if (method == "GET" && path == "/api/run.csv")
            {
                var id = SafeId(Q(query, "id") ?? ""); var p = _his.SamplesCsvPath(id);
                if ((Q(query, "f") ?? "") is "tele" or "temps" or "cells" or "events" or "can" or "bms") p = Path.Combine(Path.GetDirectoryName(p)!, Q(query, "f") + ".csv");
                return _his.GetRun(id) != null && File.Exists(p) ? (200, "text/csv; charset=utf-8", File.ReadAllText(p)) : Err(404, "no_run");
            }
            if (method == "GET" && path == "/api/devices") return (200, "application/json", Devices(probe: false));
            if (path == "/api/devices/auto")
            {
                if (method == "GET") return Json(new { on = LoadSettings().AutoProbe, live = _live, busy = _live && RigBusyNow() });
                var aq = JsonSerializer.Deserialize<AutoReq>(reqBody, J) ?? new(); var cs = LoadSettings(); cs.AutoProbe = aq.On;
                lock (_lock) File.WriteAllText(SetPath, JsonSerializer.Serialize(cs, JW));
                _audit.Record(who, "device-auto", aq.On ? "bật" : "tắt"); return Json(new { on = aq.On });
            }
            if (method == "POST" && path == "/api/devices/probe") { _audit.Record(who, "device-probe"); lock (_probeGate) return (200, "application/json", Devices(probe: true)); }
            if (method == "GET" && path == "/api/status") return Json(SoftwareStatus.Items);
            if (method == "GET" && path == "/api/version") return VersionInfo();
            if (method == "POST" && path == "/api/update") return DoUpdate(who);
            if (method == "POST" && path == "/api/flow/delete")
            {
                var name = new string((Q(query, "name") ?? "").Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_').ToArray());
                var p = Path.Combine(_dir, "flows", name + ".json");
                if (name == "" || !File.Exists(p)) return Err(404, "no_flow");
                File.Delete(p); _audit.Record(who, "flow-delete", name);
                return Json(new { ok = true });
            }
            if (method == "GET" && path == "/api/flow/signals") return FlowSignals(query);
            if (path is "/api/flows" or "/api/flow" or "/api/validate")
            {
                List<string> fw = new(); if (method == "POST" && FlowGuard(path, query, reqBody, out fw) is { } stopIt) return stopIt;
                var res = _flows.Handle(method, path, query, reqBody); if (res.status == 200 && fw.Count > 0) res.body = WithWarnings(res.body, fw);
                if (method == "POST" && path == "/api/flow" && res.status == 200) _audit.Record(who, "flow-save", Q(query, "name") ?? "");
                return res;
            }
            if (path is "/api/selftest" or "/api/wizard-save" or "/api/wizard-load")
            {
                var res = _wizard.Handle(method, path, query, reqBody);
                if (path == "/api/wizard-save" && res.status == 200) _audit.Record(who, "wizard-save");
                return res;
            }
            return Err(404, "no_route");
        }
        catch (Exception e) { return (400, "application/json", JsonSerializer.Serialize(new { error = e.Message })); }
    }

    /// <summary>Ghi một lần chạy THẬT vào kho lịch sử: lấy mẫu realtime 1 s/lần từ lúc Start tới khi kênh về Dừng/Hoàn tất.</summary>
    /// <summary>Báo cáo theo một mã sản xuất: mọi lần chạy có cùng mã vạch, kết luận lấy theo lần đã kết thúc gần nhất.</summary>
    /// <summary>Số đo của 1 lần chạy từ samples.csv — ĐÚNG nguồn mà Judge dùng để chấm (khớp báo cáo lần chạy).</summary>
    private (bool socKnown, double socEnd, double vMin, double vMax, double tMax, int count) Measured(string id)
    {
        var p = _his.SamplesCsvPath(id);
        double socEnd = 0, vMin = double.MaxValue, vMax = double.MinValue, tMax = double.MinValue; bool socKnown = false; int cnt = 0;
        if (File.Exists(p))
            foreach (var line in File.ReadLines(p).Skip(1))
            {
                var f = line.Split(','); if (f.Length < 8) continue; int n = f.Length;
                double D(int k) => double.TryParse(f[k], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) ? x : 0;
                double v = D(n - 5), tt = D(n - 3), soc = D(n - 2);
                if (v < vMin) vMin = v; if (v > vMax) vMax = v; if (tt > tMax) tMax = tt; socEnd = soc; if (soc != 0) socKnown = true; cnt++;
            }
        return (socKnown, socEnd, vMin, vMax, tMax, cnt);
    }

    /// <summary>Sinh báo cáo ĐẦY ĐỦ (có bảng kiểm trước/sau, đồ thị, DCIR) bằng công cụ python trong kho mã, trả HTML để in. Cần --repo và model khai Profile.</summary>
    /// <summary>VinFast yc #5: sau MỖI lần chạy có pack, tự xuất báo cáo (HTML) + file log bảng (CSV) vào thư mục báo cáo,
    /// tên file = mã pack + ngày giờ + PASS/FAIL (công cụ báo cáo tự đặt tên khi --out là thư mục). Lỗi chỉ ghi nhật ký, không ảnh hưởng lần chạy.</summary>
    private void AutoExportReport(string id)
    {
        try
        {
            id = SafeId(id); var run = _his.GetRun(id); if (run == null || string.IsNullOrEmpty(RepoDir)) return;
            if (string.Equals(run.Result, "running", StringComparison.OrdinalIgnoreCase)) return;
            var pm = LoadModels().FirstOrDefault(x => string.Equals(x.Name, run.Model, StringComparison.OrdinalIgnoreCase));
            if (pm == null || string.IsNullOrEmpty(pm.Flow) || string.IsNullOrEmpty(pm.Profile) || !File.Exists(pm.Profile)) return;
            string flow = FlowPath(pm.Flow); string tool = Path.Combine(RepoDir, "cabinet-host", "tools", "bao_cao_lan_chay.py");
            if (!File.Exists(flow) || !File.Exists(tool) || !File.Exists(Path.Combine(_dir, "his", id, "tele.csv"))) return;
            string rd = LoadSettings().ReportDir; string dir = string.IsNullOrWhiteSpace(rd) ? Path.Combine(_dir, "bao-cao-tu-dong") : rd.Trim();
            Directory.CreateDirectory(dir);
            var psi = new System.Diagnostics.ProcessStartInfo("python") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
            foreach (var a in new[] { "-X", "utf8", tool, "--data", _dir, "--run", id, "--flow", flow, "--profile", pm.Profile, "--out", dir, "--ver", Ver() }) psi.ArgumentList.Add(a);
            using var p = System.Diagnostics.Process.Start(psi); if (p == null) return;
            string so = p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd();
            if (!p.WaitForExit(60000)) { try { p.Kill(true); } catch { } _audit.Record("system", "report-auto", $"{id} · quá thời gian"); return; }
            _audit.Record("system", "report-auto", p.ExitCode == 0 ? $"{id} · {dir}" : $"{id} · LỖI mã {p.ExitCode}");
        }
        catch (Exception e) { try { _audit.Record("system", "report-auto", $"{id} · LỖI {e.Message}"); } catch { } }
    }

    // Các thông số kiểm (spec) nhà máy sửa được trên giao diện — khoá trong "limits" của hồ sơ model.
    private static readonly string[] SpecKeys = { "soc", "ocvBefore", "cellVBefore", "socAfter", "ocvAfter", "cellVAfter", "cellV", "cellVRun", "cellVdiff", "tempC", "tempDiff",
        "hvil", "errorLevel", "shuntTemp", "chargeCurrent", "dischargeCurrent", "hvSts", "relaySts" };
    private (int, string, string) ModelLimits(string method, string name, string reqBody, string who)
    {
        var pm = LoadModels().FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)); if (pm == null) return Err(404, "no_model");
        if (string.IsNullOrEmpty(pm.Profile) || !File.Exists(pm.Profile)) return Err(400, "no_profile");
        var jopt = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
        System.Text.Json.Nodes.JsonObject? root; try { root = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(pm.Profile), null, jopt) as System.Text.Json.Nodes.JsonObject; } catch (Exception e) { return Err(400, "bad_profile: " + e.Message); }
        if (root == null) return Err(400, "bad_profile");
        string lk = root.Select(kv => kv.Key).FirstOrDefault(k => string.Equals(k, "limits", StringComparison.OrdinalIgnoreCase)) ?? "limits";
        var lim = root[lk] as System.Text.Json.Nodes.JsonObject; if (lim == null) { lim = new System.Text.Json.Nodes.JsonObject(); root[lk] = lim; }
        string? Find(string key) => lim.Select(kv => kv.Key).FirstOrDefault(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase));
        static double? D(System.Text.Json.Nodes.JsonNode? n) { try { return n == null ? null : n.GetValue<double>(); } catch { return null; } }
        double? Get(System.Text.Json.Nodes.JsonObject o, string k) { var kk = o.Select(kv => kv.Key).FirstOrDefault(x => string.Equals(x, k, StringComparison.OrdinalIgnoreCase)); return kk == null ? null : D(o[kk]); }
        if (method == "GET")
            return Json(new { profile = Path.GetFileName(pm.Profile), sharedBy = LoadModels().Where(x => string.Equals(x.Profile, pm.Profile, StringComparison.OrdinalIgnoreCase)).Select(x => x.Name).ToArray(),
                limits = SpecKeys.Select(k => { var o = Find(k) is { } f ? lim[f] as System.Text.Json.Nodes.JsonObject : null; return new { key = k, min = o == null ? null : Get(o, "min"), max = o == null ? null : Get(o, "max") }; }).ToArray() });
        Dictionary<string, Dictionary<string, double?>?>? body; try { body = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, double?>?>>(reqBody, J); } catch { return Err(400, "bad_limits"); }
        if (body == null) return Err(400, "bad_limits");
        var changed = new List<string>();
        foreach (var k in SpecKeys)
        {
            var hit = body.FirstOrDefault(kv => string.Equals(kv.Key, k, StringComparison.OrdinalIgnoreCase)); if (hit.Key == null) continue;
            double? mn = null, mx = null; if (hit.Value != null) { foreach (var kv in hit.Value) { if (string.Equals(kv.Key, "min", StringComparison.OrdinalIgnoreCase)) mn = kv.Value; if (string.Equals(kv.Key, "max", StringComparison.OrdinalIgnoreCase)) mx = kv.Value; } }
            if (mn is { } a1 && (double.IsNaN(a1) || double.IsInfinity(a1))) mn = null; if (mx is { } a2 && (double.IsNaN(a2) || double.IsInfinity(a2))) mx = null;
            if (mn != null && mx != null && mn > mx) return Err(400, $"bad_limits: {k} min > max");
            string? cur = Find(k); var old = cur != null ? lim[cur] as System.Text.Json.Nodes.JsonObject : null; double? omn = old == null ? null : Get(old, "min"), omx = old == null ? null : Get(old, "max");
            if (omn == mn && omx == mx) continue;
            if (k == "ocvBefore" && (omn != null && mn == null || omx != null && mx == null)) return (400, "application/json", JsonSerializer.Serialize(new { error = "điện áp pack trước khi đóng HV là điều kiện an toàn: sửa được, không để trống được" }));
            if (cur != null) lim.Remove(cur);
            if (mn != null || mx != null) { var o = new System.Text.Json.Nodes.JsonObject(); if (mn != null) o["min"] = mn; if (mx != null) o["max"] = mx; lim[cur ?? k] = o; }
            changed.Add(k);   // KHÔNG ghi giá trị vào nhật ký (giới hạn pack là dữ liệu của khách)
        }
        if (changed.Count == 0) return Json(new { ok = true, changed = 0 });
        lock (_lock)
        {
            File.Copy(pm.Profile, pm.Profile + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), true);
            File.WriteAllText(pm.Profile, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
            var list = LoadModels(); int n = 0;
            foreach (var x in list.Where(x => string.Equals(x.Profile, pm.Profile, StringComparison.OrdinalIgnoreCase) && x.ApprovedBy != "")) { x.ApprovedBy = ""; x.ApprovedAt = ""; x.FlowHash = ""; n++; }   // đổi spec = phải duyệt lại
            if (n > 0) File.WriteAllText(ModelsPath, JsonSerializer.Serialize(list.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList(), JW));
        }
        _audit.Record(who, "model-limits", $"{pm.Name} · {Path.GetFileName(pm.Profile)} · đổi: {string.Join(", ", changed)}");
        return Json(new { ok = true, changed = changed.Count });
    }

    private (int, string, string) RunReportHtml(string id)
    {
        id = SafeId(id);
        var run = _his.GetRun(id); if (run == null) return Err(404, "no_run");
        if (string.IsNullOrEmpty(RepoDir)) return Err(400, "no_repo");
        var pm = LoadModels().FirstOrDefault(x => string.Equals(x.Name, run.Model, StringComparison.OrdinalIgnoreCase));
        if (pm == null || string.IsNullOrEmpty(pm.Flow)) return Err(400, "no_model_flow");
        string flow = FlowPath(pm.Flow); if (!File.Exists(flow)) return Err(404, "no_flow");
        if (string.IsNullOrEmpty(pm.Profile) || !File.Exists(pm.Profile)) return Err(400, "no_profile");
        string tool = Path.Combine(RepoDir, "cabinet-host", "tools", "bao_cao_lan_chay.py"); if (!File.Exists(tool)) return Err(400, "no_tool");
        string outp = Path.Combine(Path.GetTempPath(), $"rb-report-{id}.html");
        var psi = new System.Diagnostics.ProcessStartInfo("python") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        foreach (var a in new[] { "-X", "utf8", tool, "--data", _dir, "--run", id, "--flow", flow, "--profile", pm.Profile, "--out", outp, "--ver", Ver() }) psi.ArgumentList.Add(a);
        try
        {
            using var p = System.Diagnostics.Process.Start(psi); if (p == null) return Err(500, "report_failed");
            p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd();
            if (!p.WaitForExit(60000)) { try { p.Kill(true); } catch { } return Err(504, "report_failed"); }
            if (p.ExitCode != 0 || !File.Exists(outp)) return Err(500, "report_failed");
            string html = File.ReadAllText(outp); try { File.Delete(outp); } catch { }
            return (200, "text/html; charset=utf-8", html);
        }
        catch (Exception) { return Err(500, "report_failed"); }
    }

    private (int, string, string) PnReport(string bc)
    {
        bc = Clip(bc, 64); if (bc == "") return Err(400, "need_barcode");
        var runs = _his.ListRuns().Where(r => string.Equals(r.BarCode, bc, StringComparison.OrdinalIgnoreCase)).OrderBy(r => r.StartIso).ToList();
        var last = runs.LastOrDefault(r => !string.Equals(r.Result, "running", StringComparison.OrdinalIgnoreCase));
        // Tiêu chí nghiệm thu của lần chạy đại diện (gần nhất đã xong) — đối chiếu số đo với giới hạn model
        var critRows = new List<CritRow>();
        if (last != null)
        {
            var m = Measured(last.Id);
            if (m.count > 0) critRows = Criteria(LoadModels().FirstOrDefault(x => string.Equals(x.Name, last.Model, StringComparison.OrdinalIgnoreCase)),
                m.socKnown, m.socEnd, m.vMin, m.vMax, m.tMax);
        }
        return Json(new { barcode = bc, settings = LoadSettings(), model = runs.LastOrDefault()?.Model ?? "", verdict = last?.Result ?? "", printed = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            criteriaRun = last?.Id ?? "", criteria = critRows,
            runs = runs.Select(r => { var mm = Measured(r.Id); return new { r.Id, r.Model, r.Flow, r.Channel, r.StartIso, r.EndIso, r.Result, r.Source, r.Reasons, samples = mm.count,
                socEnd = mm.socKnown ? (double?)Math.Round(mm.socEnd, 1) : null, tMax = mm.count > 0 && mm.tMax > double.MinValue ? (double?)Math.Round(mm.tMax, 0) : null }; }) });
    }

    private string LiveRecord(int ch, string flowName, string model, string barcode, PackModel? pm, bool autoStopOnProtect = false)
    {
        lock (_lock) if (!_recording.Add(ch)) return "";
        string id = "";
        try { id = _his.StartRun(new RunRecord { Model = model, Flow = flowName, Channel = ch, BarCode = barcode, Source = "live" }); }
        catch { lock (_lock) _recording.Remove(ch); return ""; }
        _ = Task.Run(async () =>
        {
            try
            {
                bool sawActive = false, sawProtect = false; string last = ""; long t0 = Environment.TickCount64; int idle = 0, protectFor = 0; bool autoStopped = false; double vMin = double.MaxValue, vMax = double.MinValue, tMax = double.MinValue;
                while (Environment.TickCount64 - t0 < 4 * 3600_000L)
                {
                    var r = Dashboard.LiveRt(ch);
                    if (r != null)
                    {
                        last = r.StatusName;
                        _his.AddSample(id, new SampleRecord { TimeIso = DateTime.Now.ToString("o"), StepIndex = Math.Max(0, r.StepId - 1), StepName = $"{r.StepId} {r.StatusName}", V = r.V, I = r.I, T = r.T, Soc = 0, CapacityAh = 0 });
                        bool rest = last is "Stop" or "Complete" or "ErrRestart" or "Disconnect";
                        if (!rest) { sawActive = true; vMin = Math.Min(vMin, r.V); vMax = Math.Max(vMax, r.V); tMax = Math.Max(tMax, r.T); } if (last == "Protect") sawProtect = true;
                        idle = rest ? idle + 1 : 0;
                        // lần chạy do WMS gọi: không có người đứng máy -> kênh ở Bảo vệ liên tục 10 s thì tự gửi Stop (0x0302) để job kết thúc là Không đạt
                        protectFor = last == "Protect" ? protectFor + 1 : 0;
                        if (autoStopOnProtect && !autoStopped && protectFor >= 10) { autoStopped = true; bool sok = Dashboard.LiveOp("stop", ch, 2).Contains("KẾT QUẢ: OK"); _audit.Record("wms", "live-stop", $"kênh {ch} · tự dừng vì Bảo vệ 10 s · {(sok ? "OK" : "LỖI")}"); }
                        if (idle >= 2 && (sawActive || Environment.TickCount64 - t0 > 8000)) break;
                    }
                    await Task.Delay(1000);
                }
                bool done = last == "Complete";
                var (res, why) = sawProtect || done ? Judge(pm, done, sawProtect, false, 0, vMin, vMax, tMax) : ("Stopped", "người vận hành dừng trước khi hoàn tất");
                var rec = _his.GetRun(id); if (rec != null) { rec.Reasons = why; _his.SaveRun(rec); }
                _his.EndRun(id, res, DateTime.Now.ToString("o"));
            }
            catch { if (id != "") try { _his.EndRun(id, "Stopped", DateTime.Now.ToString("o")); } catch { } }
            finally { lock (_lock) _recording.Remove(ch); }
        });
        return id;
    }

    public IHisStore His => _his;

    /// <summary>WMS (hợp đồng e09) yêu cầu chạy một pack trên TỦ THẬT. Chặt hơn nút Start của console:
    /// phải nhận ra model (theo mã PN/SN hoặc tên), model ĐÃ DUYỆT, quy trình toàn bước NGHỈ (bước sạc/xả chạy qua chuỗi HV, không qua đường này), kênh đang rảnh.
    /// Trả (true, mã lần chạy) hoặc (false, mã lỗi).</summary>
    public (bool ok, string runIdOrErr) WmsStart(StartReq req)
    {
        if (!_live || !Dashboard.LiveOn) return (false, "live_off");
        if (req.Channel < 1 || req.Channel > 4) return (false, "bad_channel");
        var models = LoadModels();
        var router = new PackRouter(models.SelectMany(m => PnList(m.PnPattern).Select(p => new PnRule { Pattern = p, Model = m.Name })));
        string name = "";
        foreach (var code in new[] { req.Pn, req.BarCode }) { if (name != "" || string.IsNullOrWhiteSpace(code)) continue; var hit = router.Resolve(code.Trim()); if (hit.ok) name = hit.model; }
        if (name == "") name = req.Model ?? "";
        var pm = models.FirstOrDefault(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
        if (pm == null) return (false, "no_model");
        if (pm.Flow == "") return (false, "no_flow");
        if (ApprovalState(pm) != "approved") return (false, "not_approved");
        string fpath = FlowPath(pm.Flow);
        if (!File.Exists(fpath)) return (false, "no_flow");
        string bc = Clip(req.BarCode, 64).Replace(",", "");
        try
        {
            if (RigCharge.RestOnlyProblem(TestFlow.LoadActive(fpath)) != null)
            {   // quy trình có sạc/xả -> chuỗi có pack (cùng điều kiện với nút Start của giao diện); job theo dõi qua mã lần chạy tạo sẵn
                var pr = PackLaunch(req.Channel, fpath, pm, bc, "wms");
                return pr.ok ? (true, pr.id) : (false, pr.code != "" ? pr.code : "start_failed: " + pr.msg);
            }
        }
        catch (Exception e) { return (false, "bad_flow: " + e.Message); }
        lock (_lock) if (_recording.Contains(req.Channel)) return (false, "channel_busy");
        string log = Dashboard.LiveOp("start", req.Channel, 2, fpath, false);
        bool ok = log.Contains("KẾT QUẢ: OK");
        _audit.Record("wms", "live-start", $"kênh {req.Channel} · {pm.Flow} · {pm.Name} · {bc} · {(ok ? "OK" : "LỖI")}");
        if (!ok) return (false, "start_failed: " + (log.Split('\n').Select(l => l.Trim()).LastOrDefault(l => l != "") ?? ""));
        string id = LiveRecord(req.Channel, pm.Flow, pm.Name, bc, pm, autoStopOnProtect: true);
        return id != "" ? (true, id) : (false, "record_failed");
    }

    /// <summary>WMS yêu cầu dừng kênh trên tủ thật (0x0302).</summary>
    public bool WmsStop(int ch)
    {
        if (!_live || !Dashboard.LiveOn || ch < 1 || ch > 4) return false;
        var prl = RigLive.ReadCh(ch);
        if (prl != null && !prl.Done && prl.Ch == ch)
        {   // đang chạy chuỗi có pack trên kênh này: console đã nhả kết nối tủ -> yêu cầu tiến trình đó dừng có trình tự (như nút Dừng lần chạy)
            try { File.WriteAllText(RigCharge.StopReqPath(ch), "wms " + DateTime.Now.ToString("o")); _audit.Record("wms", "rig-stop", $"kênh {ch} {prl.Stage}"); return true; } catch { return false; }
        }
        bool ok = Dashboard.LiveOp("stop", ch, 2).Contains("KẾT QUẢ: OK");
        _audit.Record("wms", "live-stop", $"kênh {ch} · {(ok ? "OK" : "LỖI")}");
        return ok;
    }

    private static string SafeId(string id) => new(id.Where(ch => char.IsLetterOrDigit(ch) || ch == '-').ToArray());

    // ── Mô phỏng 1 kênh (PC-only) ──────────────────────────────────────────────
    private (int, string, string) SimStart(SimReq r)
    {
        var c = _ch.FirstOrDefault(x => x.Ch == r.Channel);
        if (c == null) return Err(400, "bad_channel");
        lock (_lock) if (c.Status == "Running") return Err(409, "channel_busy");
        TestFlow flow;
        var fp = Path.Combine(_dir, "flows", new string(r.Flow.Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_').ToArray()) + ".json");
        flow = !string.IsNullOrWhiteSpace(r.Flow) && File.Exists(fp) ? TestFlow.Load(fp) : DefaultFlow();
        if (string.IsNullOrEmpty(flow.Name)) flow.Name = string.IsNullOrWhiteSpace(r.Flow) ? "mac-dinh" : r.Flow;
        var cts = new CancellationTokenSource();
        lock (_lock) { c.Cts = cts; c.Status = "Running"; c.Flow = flow.Name; c.Model = r.Model; c.BarCode = r.BarCode; c.VHist.Clear(); c.SocHist.Clear(); c.Note = ""; c.StepIdx = 0; c.StepCount = flow.Steps.Count; c.ElapsedS = 0; c.Ah = 0; }
        _ = Task.Run(() => SimRun(c, flow, r.Model, r.BarCode, cts.Token));
        return Json(new { ok = true, flow = flow.Name, steps = flow.Steps.Count });
    }

    /// <summary>Chạy flow bằng FlowRunner với mô hình pin đơn giản (52 Ah). 1 nhịp = 10 s mô phỏng. Ghi kho lịch sử + PASS/FAIL.</summary>
    public async Task SimRun(SimChannel c, TestFlow flow, string model, string barcode, CancellationToken ct, int tickDelayMs = 100)
    {
        const double capAh = 52, dtS = 10;
        var fr = new FlowRunner(flow, maxStepSeconds: 4 * 3600, maxTotalSeconds: 8 * 3600);   // C2: trần an toàn
        long t = 0; fr.Start(t); double soc = 20, ah = 0, temp = 25, tMax = 25, vLo = double.MaxValue, vHi = double.MinValue;
        var id = _his.StartRun(new RunRecord { Model = model, Flow = flow.Name, Channel = c.Ch, BarCode = barcode, Source = "sim" });
        lock (_lock) c.RunId = id;
        while (fr.State == FlowState.Running && !ct.IsCancellationRequested)
        {
            var sp = fr.Setpoint();
            double cur = sp.mode is StepMode.CC or StepMode.CCCV or StepMode.Pulse or StepMode.Dcir or StepMode.PackCccv ? sp.value : 0;
            soc = Math.Clamp(soc + cur * dtS / 3600 / capAh * 100, 0, 100); ah += Math.Abs(cur) * dtS / 3600;
            double v = 330 + soc * 0.6; temp = 25 + Math.Abs(cur) * 0.02; tMax = Math.Max(tMax, temp); vLo = Math.Min(vLo, v); vHi = Math.Max(vHi, v);
            _his.AddSample(id, new SampleRecord { TimeIso = DateTime.Now.ToString("o"), StepIndex = fr.StepIndex, StepName = fr.Current?.Name ?? "", V = v, I = cur, T = temp, Soc = soc, CapacityAh = ah });
            lock (_lock)
            {
                c.V = v; c.I = cur; c.T = temp; c.Soc = soc; c.Step = fr.Current?.Name ?? "—"; c.Note = fr.Note;
                c.StepIdx = fr.StepIndex + 1; c.StepCount = flow.Steps.Count; c.ElapsedS = t / 1000.0 + dtS; c.Ah = ah;
                c.VHist.Add(v); c.SocHist.Add(soc); if (c.VHist.Count > 120) { c.VHist.RemoveAt(0); c.SocHist.RemoveAt(0); }
            }
            t += (long)(dtS * 1000); fr.Tick(new StepMeas { Soc = soc, V = v, I = cur, T = temp, CapacityAh = ah }, t);
            if (tickDelayMs > 0) { try { await Task.Delay(tickDelayMs, ct); } catch (OperationCanceledException) { break; } }
        }
        string result, reasons;
        if (ct.IsCancellationRequested && fr.State == FlowState.Running) { result = "Stopped"; reasons = "người vận hành dừng trước khi hoàn tất"; }
        else
        {   // Đạt/Không đạt theo tiêu chí của model (trang Model pack); không có model -> chỉ xét quy trình hoàn tất
            var pm = LoadModels().FirstOrDefault(x => string.Equals(x.Name, model, StringComparison.OrdinalIgnoreCase));
            (result, reasons) = Judge(pm, fr.State.ToString() is "Complete" or "Pass", false, true, soc, vLo, vHi, tMax);
        }
        var rec = _his.GetRun(id); if (rec != null) { rec.Reasons = reasons; _his.SaveRun(rec); }
        _his.EndRun(id, result, DateTime.Now.ToString("o"));
        lock (_lock) { c.Status = result; c.I = 0; c.Note = fr.Note; c.Cts = null; }
    }

    // ── Lịch sử ───────────────────────────────────────────────────────────────
    private (int, string, string) RunDetail(string id)
    {
        id = SafeId(id);
        var run = _his.GetRun(id); if (run == null) return Err(404, "no_run");
        var recs = new List<SampleRecord>();
        var p = _his.SamplesCsvPath(id);
        if (File.Exists(p))
            foreach (var line in File.ReadLines(p).Skip(1))
            {
                var f = line.Split(','); if (f.Length < 8) continue; int n = f.Length;
                double D(int k) => double.TryParse(f[k], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) ? x : 0;
                recs.Add(new SampleRecord { TimeIso = f[0], StepIndex = int.TryParse(f[1], out var si) ? si : 0, StepName = string.Join(",", f[2..(n - 5)]).Trim('"'),
                    V = D(n - 5), I = D(n - 4), T = D(n - 3), Soc = D(n - 2), CapacityAh = D(n - 1) });
            }
        int stride = Math.Max(1, recs.Count / 600);
        var pts = recs.Where((_, k) => k % stride == 0).Select(s => new { step = s.StepName, v = s.V, i = s.I, t = s.T, soc = s.Soc, ah = s.CapacityAh });
        var anomalies = Anomaly.Check(recs);
        var pf = new PassFailResult { Pass = run.Result == "Pass", Reasons = { string.IsNullOrEmpty(run.Reasons) ? run.Result : run.Reasons } };
        // tóm tắt theo từng bước (gộp các mẫu liên tiếp cùng StepIndex) + số liệu chung, tính trên TOÀN BỘ mẫu
        var steps = new List<object>();
        for (int a = 0; a < recs.Count;)
        {
            int b = a; while (b + 1 < recs.Count && recs[b + 1].StepIndex == recs[a].StepIndex) b++;
            var seg = recs.GetRange(a, b - a + 1);
            steps.Add(new { index = recs[a].StepIndex + 1, name = recs[a].StepName, samples = seg.Count, socFrom = seg[0].Soc, socTo = seg[^1].Soc,
                vFrom = seg[0].V, vTo = seg[^1].V, iAvg = seg.Average(x => x.I), tMax = seg.Max(x => x.T), ah = seg[^1].CapacityAh - (a > 0 ? recs[a - 1].CapacityAh : 0) });
            a = b + 1;
        }
        object? kpi = recs.Count == 0 ? null : new { socFrom = recs[0].Soc, socTo = recs[^1].Soc, vMin = recs.Min(x => x.V), vMax = recs.Max(x => x.V),
            iMin = recs.Min(x => x.I), iMax = recs.Max(x => x.I), tMax = recs.Max(x => x.T), ah = recs[^1].CapacityAh };
        // Tiêu chí nghiệm thu của model đối chiếu số đo (dùng cùng ngưỡng với Judge)
        var pmRun = LoadModels().FirstOrDefault(x => string.Equals(x.Name, run.Model, StringComparison.OrdinalIgnoreCase));
        bool socKnown = recs.Any(r => r.Soc != 0);
        var criteria = recs.Count == 0 ? new List<CritRow>()
            : Criteria(pmRun, socKnown, recs[^1].Soc, recs.Min(x => x.V), recs.Max(x => x.V), recs.Max(x => x.T));
        return Json(new { run, count = recs.Count, points = pts, steps, kpi, anomalies, criteria, report = Report.Acceptance(run, pf, recs.Count, criteria), csv = p });
    }

    // ── Thiết bị (CHỈ ĐỌC: thử kết nối TCP + truy vấn *IDN?; KHÔNG mở card DO, KHÔNG phát CAN) ────────────
    // Chỉ kiểm khi người dùng BẤM (POST /api/devices/probe, quyền Operator): mở TCP tới CANET có thể chiếm chỗ
    // của một phiên phần cứng đang chạy (--rig-*), nên console KHÔNG tự kiểm khi mở trang. GET chỉ trả kết quả lần kiểm gần nhất.
    // Chữ hiển thị do giao diện dịch: rk = khoá vai trò, nk = khoá ghi chú, arg = dữ liệu kèm.
    private sealed record Dev(string name, string addr, string rk, bool ok, string nk, string arg, string check);
    private static readonly (string name, string addr, string rk, string check)[] DevList =
    {
        ("CANET A", "10.227.234.5:4001/4003", "canet12", "tcp"), ("CANET B", "10.227.234.6:4001/4003", "canet34", "tcp"),
        ("Victor A", "10.227.234.3:8010", "crash", "tcp"), ("Victor B", "10.227.234.4:8010", "crash", "tcp"),
        ("AC→DC", "192.168.1.20:10001", "cab", "tcp"), ("E-STOP", "COM5", "estop", "port"), ("DWST5", "COM6", "th", "port"),
        ("PCI-1734", "DO ×32", "do", "none"),
    };

    private readonly object _probeGate = new();
    private bool RigBusyNow() { var rl = RigLive.Read(); return (rl != null && !rl.Done) || CabinetLinkLock.HeldByOther(); }

    // ── Cập nhật phiên bản (git origin): báo có bản mới + cập nhật mã nguồn khi tủ rảnh. Không tự build/khởi động lại. ──
    /// <summary>Chạy git trong RepoDir, trả (thành công, stdout+stderr). Không dùng shell, không chuỗi để tránh lỗi tách tham số.</summary>
    private (bool ok, string output) Git(int timeoutMs, params string[] args)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo("git") { WorkingDirectory = RepoDir, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
            foreach (var a in args) psi.ArgumentList.Add(a);
            using var p = System.Diagnostics.Process.Start(psi); if (p == null) return (false, "không chạy được git");
            string o = p.StandardOutput.ReadToEnd(), e = p.StandardError.ReadToEnd();
            if (!p.WaitForExit(timeoutMs)) { try { p.Kill(true); } catch { } return (false, "git quá thời gian"); }
            return (p.ExitCode == 0, (o + e).Trim());
        }
        catch (Exception ex) { return (false, ex.Message); }
    }
    private bool RunActive() { var prl = RigLive.Read(); bool busy = prl != null && !prl.Done; lock (_lock) busy |= _recording.Count > 0; return busy || CabinetLinkLock.HeldByOther(); }
    private (int, string, string) VersionInfo()
    {
        string cur = Ver();
        if (string.IsNullOrEmpty(RepoDir) || !Directory.Exists(Path.Combine(RepoDir, ".git"))) return Json(new { current = cur, repo = false });
        Git(20000, "fetch", "--quiet");
        string branch = Git(5000, "rev-parse", "--abbrev-ref", "HEAD").output.Trim();
        string up = "origin/" + branch;
        int behind = int.TryParse(Git(5000, "rev-list", "--count", "HEAD.." + up).output.Trim(), out var b) ? b : 0;
        string localHead = Git(5000, "rev-parse", "--short", "HEAD").output.Trim();
        string lh = Git(5000, "log", "-1", "--format=%h", up).output.Trim();
        string ls = Git(5000, "log", "-1", "--format=%s", up).output.Trim();
        string ld = Git(5000, "log", "-1", "--format=%cd", "--date=short", up).output.Trim();
        bool clean = Git(5000, "status", "--porcelain", "--untracked-files=no").output.Trim() == "";   // file chưa theo dõi (tài liệu nội bộ) không tính là bẩn
        return Json(new { current = cur, repo = true, branch, behind, localHead, latestHash = lh, latestSubject = ls, latestDate = ld, clean, busy = RunActive() });
    }
    private (int, string, string) DoUpdate(string who)
    {
        if (string.IsNullOrEmpty(RepoDir) || !Directory.Exists(Path.Combine(RepoDir, ".git"))) return Err(400, "no_repo");
        if (RunActive()) return Err(409, "busy_run");                                   // chỉ cập nhật khi không có lần chạy nào
        if (Git(5000, "status", "--porcelain", "--untracked-files=no").output.Trim() != "") return Err(409, "repo_dirty");
        Git(20000, "fetch", "--quiet");
        var pull = Git(90000, "pull", "--ff-only");
        _audit.Record(who, "update", pull.ok ? "git pull --ff-only OK" : "git pull LỖI");
        return Json(new { ok = pull.ok, log = pull.output });
    }
    /// <summary>Vòng tự kiểm: chỉ chạy khi cài đặt AutoProbe bật, console nối tủ thật và KHÔNG có lần chạy nào giữ tủ.</summary>
    private async Task AutoProbeLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try { await Task.Delay(30000, ct); } catch { return; }
            try
            {
                if (!_live || !LoadSettings().AutoProbe || RigBusyNow()) continue;
                lock (_probeGate) { if (!RigBusyNow()) Devices(probe: true, auto: true); }
                Dashboard.CabinetInfoJson(refresh: true);
            } catch { }
        }
    }

    private string Devices(bool probe, bool auto = false)
    {
        lock (_lock) if (!probe || (_devCache != "" && Environment.TickCount64 - _devCacheAt < 5000))
            return _devCache != "" ? _devCache : JsonSerializer.Serialize(new { at = "", devices = DevList.Select(d => new Dev(d.name, d.addr, d.rk, false, d.check == "none" ? "do_skip" : "unchecked", "", "none")) });
        static bool Tcp(string ip, int port, int ms = 1200)
        { try { using var c = new TcpClient(); return c.ConnectAsync(ip, port).Wait(ms) && c.Connected; } catch { return false; } }
        static string Idn(string ip)
        { try { using var v = new VictorScpi(ip, 8010); return v.Connect(1200) ? v.Idn().Trim() : ""; } catch { return ""; } }
        static (bool, string, string) Canet(string ip) { bool a = Tcp(ip, 4001), b = Tcp(ip, 4003, 3000); return (a && b, "ports", $"4001 {(a ? "OK" : "✘")} · 4003 {(b ? "OK" : "✘")}"); }
        static (bool, string, string) VictorTcp(string ip) { bool a = Tcp(ip, 8010); return (a, a ? "tcp_ok" : "tcp_fail", "8010"); }
        static (bool, string, string) Victor(string ip) { var s = Idn(ip); bool any = s != ""; s = new string(s.Where(ch => ch >= 0x20 && ch < 0x7F).ToArray()).Trim(); return (any, !any ? "noidn" : "idn", s == "" ? "?" : s); }   // bỏ byte không in được (Victor B trả rác trước "cmd err", đo 08/12/2026)
#if RB_SERIAL
        string[] ports; try { ports = System.IO.Ports.SerialPort.GetPortNames(); } catch { ports = Array.Empty<string>(); }
        (bool, string, string) Com(string n, string okKey) => ports.Contains(n) ? (true, okKey, n) : (false, "com_missing", n);
#else
        static (bool, string, string) Com(string n, string okKey) => (false, "no_serial", n);
#endif
        var jobs = new Func<(bool ok, string nk, string arg)>[]
        {
            () => Canet("10.227.234.5"), () => Canet("10.227.234.6"),
            // tự kiểm: Victor chỉ thử TCP (không gửi *IDN?), tủ lấy theo kết nối console đang giữ (không mở thêm kết nối)
            () => auto ? VictorTcp("10.227.234.3") : Victor("10.227.234.3"), () => auto ? VictorTcp("10.227.234.4") : Victor("10.227.234.4"),
            () => { bool a = auto ? Dashboard.CabinetConnected : Tcp("192.168.1.20", 10001); return (a, a ? "cab_ok" : "cab_fail", ""); },
            () => Com("COM5", "com_estop"), () => Com("COM6", "com_ok"),
            () => (false, "do_skip", ""),
        };
        var res = jobs.AsParallel().AsOrdered().Select((f, k) =>
        {
            var d = DevList[k]; var (ok, nk, arg) = f();
            return new Dev(d.name, d.addr, d.rk, ok, nk, arg, nk is "no_serial" or "do_skip" ? "none" : d.check);
        }).ToList();
        var json = JsonSerializer.Serialize(new { at = DateTime.Now.ToString("HH:mm:ss"), auto, devices = res });
        lock (_lock) { _devCache = json; _devCacheAt = Environment.TickCount64; }
        return json;
    }

    /// <summary>Logo của trạm: file logo-vendor.* / logo-customer.* (png, jpg, svg, webp) trong thư mục dữ liệu, ngoài Git. Không có file -> "".
    /// Trả data URI để nhúng thẳng vào trang và báo cáo (in PDF không cần tải thêm). Giới hạn 1 MB.</summary>
    public static string LogoDataUri(string dir, string who)
    {
        foreach (var (ext, mime) in new[] { ("png", "image/png"), ("jpg", "image/jpeg"), ("jpeg", "image/jpeg"), ("svg", "image/svg+xml"), ("webp", "image/webp") })
        {
            try
            {
                string p = Path.Combine(dir, $"logo-{who}.{ext}"); if (!File.Exists(p)) continue;
                var b = File.ReadAllBytes(p); if (b.Length == 0 || b.Length > 1_000_000) continue;
                return $"data:{mime};base64,{Convert.ToBase64String(b)}";
            }
            catch { }
        }
        return "";
    }
    private static (int, string, string) Json(object o) => (200, "application/json", JsonSerializer.Serialize(o, J));
    private static string? Q(string? q, string k)
    { if (string.IsNullOrEmpty(q)) return null; foreach (var kv in q.TrimStart('?').Split('&')) { var i = kv.IndexOf('='); if (i > 0 && kv[..i] == k) return Uri.UnescapeDataString(kv[(i + 1)..]); } return null; }

    public async Task Serve(int port, CancellationToken ct)
    {
        using var http = new HttpListener(); http.Prefixes.Add($"http://localhost:{port}/");
        try { http.Start(); } catch (Exception e) { Console.WriteLine($"  Console lỗi mở cổng {port} ({e.Message})."); return; }
        _ = AutoProbeLoop(ct);
        ct.Register(() => { try { http.Stop(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext cx; try { cx = await http.GetContextAsync(); } catch { break; }
            _ = Task.Run(async () =>
            {
                try
                {
                    string b = ""; using (var sr = new StreamReader(cx.Request.InputStream, Encoding.UTF8)) b = await sr.ReadToEndAsync();
                    var hdr = cx.Request.Headers["Authorization"];       // token chỉ đi qua header (không cookie -> không dính CSRF)
                    var tok = hdr != null && hdr.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? hdr[7..].Trim() : null;
                    var (st, ctype, body) = Handle(cx.Request.HttpMethod, cx.Request.Url?.AbsolutePath ?? "/", cx.Request.Url?.Query, b, tok);
                    var buf = Encoding.UTF8.GetBytes(body);
                    cx.Response.Headers["Cache-Control"] = "no-store"; cx.Response.Headers["X-Content-Type-Options"] = "nosniff";
                    cx.Response.StatusCode = st; cx.Response.ContentType = ctype; cx.Response.ContentLength64 = buf.Length;
                    await cx.Response.OutputStream.WriteAsync(buf);
                }
                catch { }
                finally { try { cx.Response.Close(); } catch { } }
            });
        }
    }
}

/// <summary>Bảng trạng thái phần mềm — nói thật cái gì đã chạy trên phần cứng, cái gì mới mô phỏng, cái gì còn chờ.
/// level: hw = đã chạy trên phần cứng thật · sim = mới kiểm bằng selftest/mô phỏng · wait = chờ đặc tả/thiết bị · todo = chưa làm.</summary>
public static class SoftwareStatus
{
    public sealed record Item(string Area, string Name, string Level, string Note, string AreaEn, string NameEn, string NoteEn);
    private const string Dv = "Thiết bị", DvE = "Devices", Pr = "Giao thức tủ", PrE = "Cabinet protocol", St = "Trình tự Start", StE = "Start sequence",
        Fl = "Quy trình", FlE = "Test flow", Da = "Dữ liệu", DaE = "Data", In = "Tích hợp", InE = "Integration", Ui = "Giao diện", UiE = "User interface";
    public static readonly Item[] Items =
    {
        new(Dv, "Card DO PCI-1734 (relay C1/R1/BMS+/KL15)", "hw", "Đã đóng/mở thật qua --rig-wake; 12 V đo được tại BMS kênh 1.",
            DvE, "PCI-1734 DO card (relays C1/R1/BMS+/KL15)", "Switched for real via --rig-wake; 12 V measured at the channel-1 BMS."),
        new(Dv, "E-STOP qua COM5 (echo TX-RX)", "hw", "Đã kiểm nhấn/nhả thật; mất echo = không an toàn.",
            DvE, "E-STOP on COM5 (TX-RX echo)", "Press/release checked for real; lost echo = unsafe."),
        new(Dv, "Victor 2015H — tín hiệu crash", "sim", "Chuỗi SCPI đã đổi theo scheme VF3 của trạm (SOURceN, 83 %/9,99 V/offset 2,5 V/4,17 Hz/CMOS) — CHƯA chạy lại trên rig. Bản cũ (12 V/87 %, không SOURceN) từng đọc lại ON nhưng khác scheme. Chưa soi scope.",
            DvE, "Victor 2015H — crash signal", "SCPI now follows the station's VF3 scheme (SOURceN, 83 %/9.99 V/2.5 V offset/4.17 Hz/CMOS) — NOT yet re-run on the rig. The old set (12 V/87 %, no SOURceN) read back ON but differed from the scheme. Not checked on a scope."),
        new(Dv, "CANET — phát rest-bus", "hw", "Phát được. Khung TCP 13 byte khớp từng byte với CANET_TCP.dll của hãng (đo trên localhost). Chưa có cách xác nhận khung ra tới dây CAN: CANET không trả trạng thái lỗi qua cổng dữ liệu.",
            DvE, "CANET — rest-bus transmit", "Sends. The 13-byte TCP frame matches the vendor's CANET_TCP.dll byte-for-byte (measured on localhost). No way yet to confirm frames reach the CAN wire: the CANET reports no error state on its data port."),
        new(Dv, "CANET — nhận khung BMS", "wait", "Bộ giải mã 9 tín hiệu BMS đã đối chiếu với một phiên test thật của OP1 (--can-replay, gần 1 triệu khung): đọc đúng. Trên bộ rig này chưa nhận được khung nào từ BMS (pack không cell). Đã đối chiếu log CAN thật của Haosen: 16 khung rest-bus của RB khớp byte; sửa bộ đếm RC 0..14 → 0..15 và RC riêng từng ID. CHƯA thử lại trên rig sau khi sửa.",
            DvE, "CANET — receive BMS frames", "The decoder for the 9 BMS signals was checked against a real OP1 test session (--can-replay, nearly 1 million frames): correct. On this rig no frame has been received from the BMS yet (pack has no cells). Checked against Haosen's real CAN logs: RB's 16 rest-bus frames match byte-for-byte; rolling counter fixed from 0..14 to 0..15 and made per-ID. NOT retested on the rig since the fix."),
        new(Dv, "DWST5 nhiệt ẩm COM6", "hw", "Đáp Modbus ở slave 1; bảng thanh ghi chưa chốt (đọc ra 0).",
            DvE, "DWST5 temperature/humidity on COM6", "Answers Modbus at slave 1; register map not settled (reads 0)."),
        new(Dv, "Tủ AC→DC — đọc realtime/DevGdb", "hw", "Bộ giải mã khớp dữ liệu thật; console hiển thị trực tiếp 4 kênh, module DC/AC và lịch sử cảnh báo.",
            DvE, "AC→DC cabinet — realtime/DevGdb read", "Decoders match real data; the console shows the 4 channels, DC/AC modules and the alarm history live."),
        new(Pr, "Đọc 0x3011/13/14/3020/3101/3102, realtime 0x1001/1004", "hw", "Đối chiếu byte với capture thật.",
            PrE, "Read 0x3011/13/14/3020/3101/3102, realtime 0x1001/1004", "Compared byte-for-byte with real captures."),
        new(Pr, "Nạp recipe 0x0202 (header, bodyLen, 4 tham số, mã bước, mã cắt)", "hw", "Đã gửi thật 07/12/2026: quy trình bước NGHỈ (1 bước và 3 bước) tủ nhận. Bước sạc/xả CHƯA gửi tới tủ thật (cần pack).",
            PrE, "Recipe load 0x0202 (header, bodyLen, 4 parameters, step code, cutoff code)", "Sent for real on 07/12/2026: REST-step flows (1 and 3 steps) accepted. Charge/discharge steps NOT yet sent to a real cabinet (needs a pack)."),
        new(Pr, "Chuỗi lệnh trước khi start (so với Haosen)", "hw", "0x0211 → 0x0202 → 0x0301 tủ nhận thật (kênh 1, không pack, bước nghỉ). Phải chờ tầng công suất sẵn sàng (~2 phút sau khi bấm Start trên tủ), gửi sớm tủ trả mã 12. Còn thiếu: nạp bảng tín hiệu DBC (0x0105).",
            PrE, "Command chain before start (vs Haosen)", "0x0211 → 0x0202 → 0x0301 accepted for real (channel 1, no pack, rest step). The power stage must be ready (~2 min after the cabinet's Start button); sent earlier the cabinet answers code 12. Still missing: loading the DBC signal table (0x0105)."),
        new(Pr, "Lệnh khởi động quy trình", "hw", "0x0301 = start mới, đã chạy thật. Không pack thì kênh vào Bảo vệ sau ~1,5 s. 0x0309 (chạy tiếp từ file lịch sử) RB chưa làm.",
            PrE, "Flow start command", "0x0301 = fresh start, run for real. Without a pack the channel goes to Protect after ~1.5 s. 0x0309 (resume from a history file) is not implemented."),
        new(Pr, "Tham số bước (type/radio/value)", "sim", "type=0, radio=1.0, f64 — khớp file quy trình thật (CC 52 A). Áp CV của CCCV chưa có mẫu.",
            PrE, "Step parameters (type/radio/value)", "type=0, radio=1.0, f64 — matches a real flow file (CC 52 A). No sample yet for the CCCV voltage slot."),
        new(Pr, "Cắt theo SOC", "sim", "cutType = khoá tín hiệu DBC (file thật: 135173), optType 0x13/0x14. Chưa có khoá thì RB tự cắt trên PC.",
            PrE, "SOC cutoff", "cutType = DBC signal key (real file: 135173), optType 0x13/0x14. Without a key RB cuts off on the PC."),
        new(Pr, "Stop / Tạm dừng / Tiếp tục / Nhảy bước / Xoá lỗi", "hw", "Đã chạy thật 07/12/2026, tủ nhận cả 5 lệnh (0x0302/0303/0304/0305/0310). Nhảy bước chỉ nhận khi quy trình đang chạy/tạm dừng. Stop khi đang có dòng CHƯA thử (cần pack).",
            PrE, "Stop / Pause / Continue / Jump / Clear fault", "Run for real on 07/12/2026; all five accepted (0x0302/0303/0304/0305/0310). Jump only works while the flow is running/paused. Stop under real current NOT tested (needs a pack)."),
        new(Pr, "Reset quy trình (0x0306) / Barcode / Drycontact", "wait", "0x0306: tủ thật từ chối mã 2-15 cả 3 lần thử, chưa rõ tham số — đã bỏ khỏi giao diện. Barcode, drycontact chưa gửi tới tủ thật.",
            PrE, "Flow reset (0x0306) / Barcode / Drycontact", "0x0306: the real cabinet refused with code 2-15 in all 3 tries, parameter unknown — removed from the UI. Barcode and drycontact never sent to a real cabinet."),
        new(Pr, "Alarm của tủ (64 bit DC) — giải mã", "hw", "Console hiện cảnh báo từng kênh và lịch sử cảnh báo của tủ (trang Thiết bị). Mã lịch sử mới hiện dạng số, chưa có bảng tên đầy đủ.",
            PrE, "Cabinet alarms (64 DC bits) — decoding", "The console shows per-channel alarms and the cabinet's alarm history (Devices page). History codes are shown as numbers; no full name table yet."),
        new(Pr, "Bảng tín hiệu DBC nạp xuống tủ (0x0118)", "wait", "Chưa làm: chờ layout. Thiếu nó thì tủ không tự cắt theo tín hiệu BMS.",
            PrE, "DBC signal table loaded to the cabinet (0x0118)", "Not done: waiting for the layout. Without it the cabinet cannot cut off on BMS signals itself."),
        new(St, "FSM theo scheme VF3 (crash → BMS+ → KL15 → 0x217 → R1 → C1 → HV → recipe → start)", "sim", "Selftest đủ thứ tự. Chưa chạy trên phần cứng.",
            StE, "FSM per the VF3 scheme (crash → BMS+ → KL15 → 0x217 → R1 → C1 → HV → recipe → start)", "Order covered by self-test. Not run on hardware."),
        new(St, "Phản hồi thật từ tủ/BMS (LiveFeedback)", "sim", "Có bộ giải mã; chưa có vòng chạy thật vì BMS chưa phát CAN.",
            StE, "Real feedback from cabinet/BMS (LiveFeedback)", "Decoders exist; no real loop yet because the BMS sends no CAN."),
        new(St, "Chờ BMS ngủ (Sys_STS=6) trước khi cắt BMS+", "sim", "BeginStop: HV tắt → mở KL15 → chờ Sys_STS=6 → cắt BMS+ (có hạn chờ). Selftest; WMS Stop vẫn dùng dừng ngay.",
            StE, "Wait for BMS sleep (Sys_STS=6) before cutting BMS+", "BeginStop: HV off → open KL15 → wait Sys_STS=6 → cut BMS+ (with timeout). Self-test only; WMS Stop still stops immediately."),
        new(Fl, "Flow engine (CC/CV/CP/CR/CCCV/Rest/Loop/Pulse/DCIR) + cutoff", "sim", "Chạy mô phỏng trên PC.",
            FlE, "Flow engine (CC/CV/CP/CR/CCCV/Rest/Loop/Pulse/DCIR) + cutoffs", "Runs as a PC simulation."),
        new(Fl, "Trần thời gian bước/tổng (chặn sạc vô hạn)", "sim", "Áp trong mô phỏng của console; chưa nối giá trị từ từng hồ sơ pack.",
            FlE, "Step/total time ceilings (stops endless charging)", "Applied in the console simulation; values not yet taken from each pack profile."),
        new(Fl, "PASS/FAIL theo giới hạn model", "sim", "Console gọi PassFail.Evaluate cuối mỗi run mô phỏng.",
            FlE, "PASS/FAIL against model limits", "The console calls PassFail.Evaluate at the end of each simulated run."),
        new(Da, "Kho lịch sử (file/CSV), báo cáo nghiệm thu, phát hiện bất thường", "hw", "Lần chạy thật bấm từ console được ghi vào Lịch sử (V/I/T mỗi giây). Chưa có SOC/dung lượng vì BMS chưa phát CAN.",
            DaE, "History store (file/CSV), acceptance report, anomaly detection", "Real runs started from the console are recorded in History (V/I/T every second). No SOC/capacity yet because the BMS sends no CAN."),
        new(In, "WMS REST (hợp đồng e09: /jobs), license", "sim", "Console --live nhận job của RB-WMS (--wms-port) và chạy trên tủ thật: chỉ model đã duyệt, quy trình toàn bước nghỉ, kênh rảnh; kết quả ghi vào Lịch sử. Bước sạc/xả theo job WMS chưa làm (cần chuỗi HV). Chưa nối WMS-2 của nhà máy.",
            InE, "WMS REST (/api/run/…), licence", "Console --live accepts RB-WMS jobs (--wms-port) and runs them on the real cabinet: approved models only, rest-only flows, idle channel; results go to History. Charge/discharge from a WMS job is not done yet (needs the HV chain). Not connected to the plant WMS-2."),
        new(Ui, "Console web thống nhất (10 trang, VI/EN)", "hw", "Chạy với --live: Tổng quan/Kênh/Thiết bị dùng dữ liệu tủ thật. Phần mô phỏng trên PC vẫn giữ ở trang Kênh. Thêm trang Model pack và Cài đặt (07/12/2026).",
            UiE, "Unified web console (10 pages, VI/EN)", "With --live the Overview/Channels/Devices pages use real cabinet data. The PC simulation stays on the Channels page. Pack models and Settings pages added (07/12/2026)."),
        new(Ui, "Thông tin khách hàng / nhà cung cấp / trạm", "sim", "Trang Cài đặt (quyền Quản trị sửa); in ở đầu phiếu lần chạy và báo cáo theo mã sản xuất. Nội dung do người dùng tự điền — phần mềm không có giá trị mặc định.",
            UiE, "Customer / supplier / station details", "Settings page (Admin edits); printed at the top of the run sheet and of the report by production number. Content is typed by the user — the software ships no defaults."),
        new(Ui, "Model pack + quy trình theo model", "sim", "Trang Model pack: mỗi model gắn một quy trình và một mẫu mã sản xuất; trang Kênh tự nhận model theo mã rồi chọn quy trình. Mỗi model có tiêu chí Đạt/Không đạt (SOC cuối, áp pack, nhiệt) và phải được Quản trị duyệt; sửa quy trình sau khi duyệt thì phải duyệt lại, tủ thật từ chối chạy model chưa duyệt. SOC cuối chưa xét được trên tủ thật (chưa có SOC từ BMS). Có nút sao lưu dữ liệu ở Cài đặt.",
            UiE, "Pack models + flow per model", "Pack models page: each model has one flow and one production-number pattern; the Channels page detects the model from the number and picks its flow. Each model has pass/fail criteria (final SOC, pack voltage, temperature) and needs Admin approval; editing the flow afterwards requires re-approval, and the real cabinet refuses unapproved models. Final SOC cannot be judged on the real cabinet yet (no SOC from the BMS). Settings has a data backup button."),
        new(Ui, "Báo cáo theo mã sản xuất", "sim", "Lịch sử → bấm mã sản xuất: gộp mọi lần chạy của mã đó, kết luận theo lần kết thúc gần nhất, có đầu phiếu và ô ký, in được. Lần chạy tủ thật ghi kèm model + mã (bắt buộc nhập mã trước Start, tắt được ở Cài đặt). Mới thử với lần chạy mô phỏng.",
            UiE, "Report by production number", "History → click a production number: all runs of that number, verdict from the latest finished run, header and signature boxes, printable. Real-cabinet runs are stored with model + number (number required before Start; can be turned off in Settings). Only tried with simulated runs so far."),
        new(Ui, "Đăng nhập, 3 vai trò, nhật ký thao tác", "sim", "Viewer chỉ xem · Operator chạy mô phỏng, lưu quy trình · Admin quản lý người dùng. Mật khẩu chỉ lưu dạng băm. Chỉ nghe trên localhost, HTTP không mã hoá.",
            UiE, "Sign-in, 3 roles, audit log", "Viewer reads · Operator runs simulations and saves flows · Admin manages users. Passwords stored as hashes only. Listens on localhost only, plain HTTP."),
        new(Ui, "Điều khiển tủ từ giao diện", "hw", "Start / Tạm dừng / Tiếp tục / Nhảy bước / Stop / Xoá lỗi, quyền Vận hành trở lên, qua E-STOP — cả 6 nút đã bấm thật trên kênh 1 (07/12/2026, không pack). Start chạy được quy trình đã soạn nếu toàn bước nghỉ; có ô \"tạm dừng ngay sau Start\". CHƯA có: chạy quy trình sạc/xả đã soạn (bị từ chối tại chỗ), đóng relay/HV, CAN tới BMS — các nấc này vẫn chỉ ở dòng lệnh --rig-*.",
            UiE, "Cabinet control from the UI", "Start / Pause / Continue / Jump / Stop / Clear fault, Operator role or higher, through E-STOP — all six buttons clicked for real on channel 1 (07/12/2026, no pack). Start runs a saved flow when it is rest-only; there is a \"pause right after Start\" option. NOT yet: running an edited charge/discharge flow (refused locally), relays/HV, CAN to the BMS — those stages remain on the --rig-* command line."),
    };
}
