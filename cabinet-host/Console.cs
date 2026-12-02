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
    public List<double> VHist = new(), SocHist = new();
    [JsonIgnore] public CancellationTokenSource? Cts;
}

public sealed class RbConsole
{
    private static readonly JsonSerializerOptions J = new() { IncludeFields = true, PropertyNameCaseInsensitive = true };
    private readonly string _dir;
    private readonly FileHisStore _his;
    private readonly FlowEditor _flows;
    private readonly Wizard _wizard;
    private readonly SimChannel[] _ch = Enumerable.Range(1, 4).Select(i => new SimChannel { Ch = i }).ToArray();
    private readonly object _lock = new();
    private string _devCache = ""; private long _devCacheAt;

    public RbConsole(string dir)
    {
        _dir = dir; Directory.CreateDirectory(dir);
        _his = new FileHisStore(Path.Combine(dir, "his"));
        _flows = new FlowEditor(Path.Combine(dir, "flows"));
        _wizard = new Wizard(Path.Combine(dir, "wizard"));
    }

    public sealed class SimReq { public int Channel { get; set; } = 1; public string Flow { get; set; } = ""; public string Model { get; set; } = "VF3 CKD"; public string BarCode { get; set; } = ""; }

    /// <summary>Quy trình mặc định khi chưa soạn: sạc CC tới SOC 31 % → nghỉ 5 phút (giá trị minh hoạ cho mô phỏng).</summary>
    public static TestFlow DefaultFlow() => TestFlow.Parse(
        "{\"name\":\"mac-dinh\",\"steps\":[{\"name\":\"Charge\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":31,\"action\":\"Next\"}]}," +
        "{\"name\":\"Rest\",\"mode\":\"Rest\",\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":300,\"action\":\"Stop\"}]}]}");

    public (int status, string ctype, string body) Handle(string method, string path, string? query, string reqBody)
    {
        try
        {
            if (method == "GET" && path == "/") return (200, "text/html; charset=utf-8", ConsoleHtml.Page);
            if (method == "GET" && path == "/api/channels") { lock (_lock) return Json(new { mode = "SIM", channels = _ch }); }
            if (method == "POST" && path == "/api/sim/start") return SimStart(JsonSerializer.Deserialize<SimReq>(reqBody, J) ?? new());
            if (method == "POST" && path == "/api/sim/stop")
            {
                var r = JsonSerializer.Deserialize<SimReq>(reqBody, J) ?? new();
                var c = _ch.FirstOrDefault(x => x.Ch == r.Channel); c?.Cts?.Cancel();
                return Json(new { ok = c != null });
            }
            if (method == "GET" && path == "/api/runs")
                return Json(_his.ListRuns().Take(200).Select(r => new { r.Id, r.Model, r.Flow, r.BarCode, r.Channel, r.StartIso, r.EndIso, r.Result, samples = _his.SampleCount(r.Id) }));
            if (method == "GET" && path == "/api/run") return RunDetail(Q(query, "id") ?? "");
            if (method == "GET" && path == "/api/devices") return (200, "application/json", Devices());
            if (method == "GET" && path == "/api/status") return Json(SoftwareStatus.Items);
            if (path is "/api/flows" or "/api/flow" or "/api/validate") return _flows.Handle(method, path, query, reqBody);
            if (path is "/api/selftest" or "/api/wizard-save" or "/api/wizard-load") return _wizard.Handle(method, path, query, reqBody);
            return (404, "application/json", "{\"error\":\"no route\"}");
        }
        catch (Exception e) { return (400, "application/json", JsonSerializer.Serialize(new { error = e.Message })); }
    }

    // ── Mô phỏng 1 kênh (PC-only) ──────────────────────────────────────────────
    private (int, string, string) SimStart(SimReq r)
    {
        var c = _ch.FirstOrDefault(x => x.Ch == r.Channel);
        if (c == null) return (400, "application/json", "{\"error\":\"kênh 1..4\"}");
        lock (_lock) if (c.Status == "Running") return (409, "application/json", "{\"error\":\"kênh đang chạy\"}");
        TestFlow flow;
        var fp = Path.Combine(_dir, "flows", new string(r.Flow.Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_').ToArray()) + ".json");
        flow = !string.IsNullOrWhiteSpace(r.Flow) && File.Exists(fp) ? TestFlow.Load(fp) : DefaultFlow();
        if (string.IsNullOrEmpty(flow.Name)) flow.Name = string.IsNullOrWhiteSpace(r.Flow) ? "mac-dinh" : r.Flow;
        var cts = new CancellationTokenSource();
        lock (_lock) { c.Cts = cts; c.Status = "Running"; c.Flow = flow.Name; c.Model = r.Model; c.BarCode = r.BarCode; c.VHist.Clear(); c.SocHist.Clear(); c.Note = ""; }
        _ = Task.Run(() => SimRun(c, flow, r.Model, r.BarCode, cts.Token));
        return Json(new { ok = true, flow = flow.Name, steps = flow.Steps.Count });
    }

    /// <summary>Chạy flow bằng FlowRunner với mô hình pin đơn giản (52 Ah). 1 nhịp = 10 s mô phỏng. Ghi kho lịch sử + PASS/FAIL.</summary>
    public async Task SimRun(SimChannel c, TestFlow flow, string model, string barcode, CancellationToken ct, int tickDelayMs = 100)
    {
        const double capAh = 52, dtS = 10;
        var fr = new FlowRunner(flow, maxStepSeconds: 4 * 3600, maxTotalSeconds: 8 * 3600);   // C2: trần an toàn
        long t = 0; fr.Start(t); double soc = 20, ah = 0, temp = 25, tMax = 25;
        var id = _his.StartRun(new RunRecord { Model = model, Flow = flow.Name, Channel = c.Ch, BarCode = barcode });
        lock (_lock) c.RunId = id;
        while (fr.State == FlowState.Running && !ct.IsCancellationRequested)
        {
            var sp = fr.Setpoint();
            double cur = sp.mode is StepMode.CC or StepMode.CCCV or StepMode.Pulse or StepMode.Dcir or StepMode.PackCccv ? sp.value : 0;
            soc = Math.Clamp(soc + cur * dtS / 3600 / capAh * 100, 0, 100); ah += Math.Abs(cur) * dtS / 3600;
            double v = 330 + soc * 0.6; temp = 25 + Math.Abs(cur) * 0.02; tMax = Math.Max(tMax, temp);
            _his.AddSample(id, new SampleRecord { TimeIso = DateTime.Now.ToString("o"), StepIndex = fr.StepIndex, StepName = fr.Current?.Name ?? "", V = v, I = cur, T = temp, Soc = soc, CapacityAh = ah });
            lock (_lock)
            {
                c.V = v; c.I = cur; c.T = temp; c.Soc = soc; c.Step = fr.Current?.Name ?? "—"; c.Note = fr.Note;
                c.VHist.Add(v); c.SocHist.Add(soc); if (c.VHist.Count > 120) { c.VHist.RemoveAt(0); c.SocHist.RemoveAt(0); }
            }
            t += (long)(dtS * 1000); fr.Tick(new StepMeas { Soc = soc, V = v, I = cur, T = temp, CapacityAh = ah }, t);
            if (tickDelayMs > 0) { try { await Task.Delay(tickDelayMs, ct); } catch (OperationCanceledException) { break; } }
        }
        string result;
        if (ct.IsCancellationRequested && fr.State == FlowState.Running) result = "Stopped";
        else
        {   // C4: PASS/FAIL thật qua PassFail.Evaluate (ngưỡng theo PackLimits; mô phỏng dùng giới hạn rỗng)
            var pf = PassFail.Evaluate(fr.State.ToString(), soc, 0, 0, tMax, 1e6, false, new PackLimits());
            result = pf.Pass ? "Pass" : "Fail";
        }
        _his.EndRun(id, result, DateTime.Now.ToString("o"));
        lock (_lock) { c.Status = result; c.I = 0; c.Note = fr.Note; c.Cts = null; }
    }

    // ── Lịch sử ───────────────────────────────────────────────────────────────
    private (int, string, string) RunDetail(string id)
    {
        id = new string(id.Where(ch => char.IsLetterOrDigit(ch) || ch == '-').ToArray());
        var run = _his.GetRun(id); if (run == null) return (404, "application/json", "{\"error\":\"không có run\"}");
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
        var pf = new PassFailResult { Pass = run.Result == "Pass", Reasons = { run.Result } };
        return Json(new { run, count = recs.Count, points = pts, anomalies, report = Report.Acceptance(run, pf, recs.Count), csv = p });
    }

    // ── Thiết bị (CHỈ ĐỌC: thử kết nối TCP + *IDN?; KHÔNG mở card DO, KHÔNG phát CAN) ────────────
    private string Devices()
    {
        lock (_lock) if (_devCache != "" && Environment.TickCount64 - _devCacheAt < 5000) return _devCache;
        static bool Tcp(string ip, int port, int ms = 1200)
        { try { using var c = new TcpClient(); return c.ConnectAsync(ip, port).Wait(ms) && c.Connected; } catch { return false; } }
        static string Idn(string ip)
        { try { using var v = new VictorScpi(ip, 8010); return v.Connect(1200) ? v.Idn().Trim() : ""; } catch { return ""; } }
        var jobs = new (string name, string addr, string role, Func<(bool ok, string note)> f)[]
        {
            ("CANET A", "10.227.234.5:4001/4003", "CAN tới BMS kênh 1–2", () => { bool a = Tcp("10.227.234.5", 4001), b = Tcp("10.227.234.5", 4003, 3000); return (a && b, $"4001 {(a ? "OK" : "lỗi")}, 4003 {(b ? "OK" : "lỗi")}"); }),
            ("CANET B", "10.227.234.6:4001/4003", "CAN tới BMS kênh 3–4", () => { bool a = Tcp("10.227.234.6", 4001), b = Tcp("10.227.234.6", 4003, 3000); return (a && b, $"4001 {(a ? "OK" : "lỗi")}, 4003 {(b ? "OK" : "lỗi")}"); }),
            ("Victor A", "10.227.234.3:8010", "tín hiệu crash (4,17 Hz)", () => { var s = Idn("10.227.234.3"); return (s != "", s == "" ? "không đáp *IDN?" : s); }),
            ("Victor B", "10.227.234.4:8010", "tín hiệu crash (4,17 Hz)", () => { var s = Idn("10.227.234.4"); return (s != "", s == "" ? "không đáp *IDN?" : s); }),
            ("Tủ AC→DC", "192.168.1.20:10001", "nguồn HV + realtime", () => { bool a = Tcp("192.168.1.20", 10001); return (a, a ? "nối được cổng lệnh" : "không nối được (tủ tắt hoặc rớt cáp Ethernet 2)"); }),
        };
        var res = jobs.AsParallel().AsOrdered().Select(j => { var (ok, note) = j.f(); return new { j.name, j.addr, j.role, ok, note, check = "tcp" }; }).ToList<object>();
#if RB_SERIAL
        string[] ports; try { ports = System.IO.Ports.SerialPort.GetPortNames(); } catch { ports = Array.Empty<string>(); }
        res.Add(new { name = "E-STOP", addr = "COM5", role = "dừng khẩn (echo TX-RX)", ok = ports.Contains("COM5"), note = ports.Contains("COM5") ? "có cổng — trạng thái nút đọc bằng --estop-check" : "không thấy COM5", check = "port" });
        res.Add(new { name = "DWST5", addr = "COM6", role = "nhiệt ẩm môi trường", ok = ports.Contains("COM6"), note = ports.Contains("COM6") ? "có cổng" : "không thấy COM6", check = "port" });
#else
        res.Add(new { name = "E-STOP / DWST5", addr = "COM5 / COM6", role = "dừng khẩn · nhiệt ẩm", ok = false, note = "bản build này không có hỗ trợ serial (-p:RbSerial=true)", check = "none" });
#endif
        res.Add(new { name = "PCI-1734", addr = "card DO 32 kênh", role = "relay C1/R1/BMS+/KL15", ok = false, note = "không kiểm ở đây: mở card sẽ ghi DO. Dùng --rig-io (ghi 0 toàn bộ).", check = "none" });
        var json = JsonSerializer.Serialize(new { at = DateTime.Now.ToString("HH:mm:ss"), devices = res });
        lock (_lock) { _devCache = json; _devCacheAt = Environment.TickCount64; }
        return json;
    }

    private static (int, string, string) Json(object o) => (200, "application/json", JsonSerializer.Serialize(o, J));
    private static string? Q(string? q, string k)
    { if (string.IsNullOrEmpty(q)) return null; foreach (var kv in q.TrimStart('?').Split('&')) { var i = kv.IndexOf('='); if (i > 0 && kv[..i] == k) return Uri.UnescapeDataString(kv[(i + 1)..]); } return null; }

    public async Task Serve(int port, CancellationToken ct)
    {
        using var http = new HttpListener(); http.Prefixes.Add($"http://localhost:{port}/");
        try { http.Start(); } catch (Exception e) { Console.WriteLine($"  Console lỗi mở cổng {port} ({e.Message})."); return; }
        ct.Register(() => { try { http.Stop(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext cx; try { cx = await http.GetContextAsync(); } catch { break; }
            _ = Task.Run(async () =>
            {
                try
                {
                    string b = ""; using (var sr = new StreamReader(cx.Request.InputStream, Encoding.UTF8)) b = await sr.ReadToEndAsync();
                    var (st, ctype, body) = Handle(cx.Request.HttpMethod, cx.Request.Url?.AbsolutePath ?? "/", cx.Request.Url?.Query, b);
                    var buf = Encoding.UTF8.GetBytes(body);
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
    public sealed record Item(string Area, string Name, string Level, string Note);
    public static readonly Item[] Items =
    {
        new("Thiết bị", "Card DO PCI-1734 (relay C1/R1/BMS+/KL15)", "hw", "Đã đóng/mở thật qua --rig-wake; 12 V đo được tại BMS kênh 1."),
        new("Thiết bị", "E-STOP qua COM5 (echo TX-RX)", "hw", "Đã kiểm nhấn/nhả thật; mất echo = không an toàn."),
        new("Thiết bị", "Victor 2015H — tín hiệu crash", "hw", "OUTP đọc lại = ON. Dạng sóng (4,17 Hz/12 V/87 %) chưa soi scope."),
        new("Thiết bị", "CANET — phát rest-bus", "hw", "Phát được (socket nhận). Chưa xác nhận khung lên bus: định dạng 13 byte chưa có khung thật đối chiếu."),
        new("Thiết bị", "CANET — nhận khung BMS", "wait", "Chưa nhận được khung nào từ BMS (pack không cell). Chờ bắt gói Haosen / ZCANPRO."),
        new("Thiết bị", "DWST5 nhiệt ẩm COM6", "hw", "Đáp Modbus ở slave 1; bảng thanh ghi chưa chốt (đọc ra 0)."),
        new("Thiết bị", "Tủ AC→DC — đọc realtime/DevGdb", "hw", "Bộ giải mã khớp dữ liệu thật. Hiện tủ đang tắt."),
        new("Giao thức tủ", "Đọc 0x3011/13/14/3020/3101/3102, realtime 0x1001/1004", "hw", "Đối chiếu byte với capture thật."),
        new("Giao thức tủ", "Nạp recipe 0x0202 (header, bodyLen, 4 tham số, mã bước, mã cắt)", "sim", "Theo decompile Haosen. Chưa gửi tới tủ thật."),
        new("Giao thức tủ", "Chuỗi lệnh trước khi start (so với Haosen)", "wait", "Haosen gửi 0x0211 → bảng tham số → 0x0118 (tín hiệu DBC) → 0x0202 → 0x0203 → 0x0301, không gửi 0x0201. RB đang gửi 0x0201 → 0x0202 → 0x0301. Chờ đặc tả 0x0211/0x0118."),
        new("Giao thức tủ", "Lệnh khởi động quy trình", "sim", "0x0301 = start mới (đúng như StartAction của Haosen). 0x0309 là chạy tiếp từ file lịch sử — RB chưa làm."),
        new("Giao thức tủ", "Tham số bước (type/radio/value)", "sim", "type=0, radio=1.0, f64 — khớp file quy trình thật (CC 52 A). Áp CV của CCCV chưa có mẫu."),
        new("Giao thức tủ", "Cắt theo SOC", "sim", "cutType = khoá tín hiệu DBC (file thật: 135173), optType 0x13/0x14. Chưa có khoá thì RB tự cắt trên PC."),
        new("Giao thức tủ", "Stop / Pause / Jump / Barcode / Drycontact", "sim", "Layout theo bộ đóng gói Haosen (barcode 128 byte, drycontact 10 byte). Chưa gửi tới tủ thật."),
        new("Trình tự Start", "FSM theo scheme VF3 (crash → BMS+ → KL15 → 0x217 → R1 → C1 → HV → recipe → start)", "sim", "Selftest đủ thứ tự. Chưa chạy trên phần cứng."),
        new("Trình tự Start", "Phản hồi thật từ tủ/BMS (LiveFeedback)", "sim", "Có bộ giải mã; chưa có vòng chạy thật vì BMS chưa phát CAN."),
        new("Trình tự Start", "Chờ BMS ngủ (Sys_STS=6) trước khi cắt BMS+", "sim", "BeginStop: HV tắt → mở KL15 → chờ Sys_STS=6 → cắt BMS+ (có hạn chờ). Selftest; WMS Stop vẫn dùng dừng ngay."),
        new("Quy trình", "Flow engine (CC/CV/CP/CR/CCCV/Rest/Loop/Pulse/DCIR) + cutoff", "sim", "Chạy mô phỏng trên PC."),
        new("Quy trình", "Trần thời gian bước/tổng (chặn sạc vô hạn)", "sim", "Áp trong mô phỏng của console; chưa nối giá trị từ từng hồ sơ pack."),
        new("Quy trình", "PASS/FAIL theo giới hạn model", "sim", "Console gọi PassFail.Evaluate cuối mỗi run mô phỏng."),
        new("Dữ liệu", "Kho lịch sử (file/CSV), báo cáo nghiệm thu, phát hiện bất thường", "sim", "Dùng trong console. Chưa có dữ liệu chạy thật."),
        new("Tích hợp", "WMS REST (/api/run/…), phân quyền, license", "sim", "Có API + selftest. Chưa nối WMS-2 thật; executor vẫn là mock."),
        new("Giao diện", "Console web thống nhất (7 trang, VI/EN)", "sim", "Kênh trong console là MÔ PHỎNG, không điều khiển phần cứng."),
        new("Giao diện", "Điều khiển phần cứng từ giao diện", "todo", "Cố ý chưa làm: lệnh năng lượng chỉ qua --rig-* có E-STOP."),
    };
}
