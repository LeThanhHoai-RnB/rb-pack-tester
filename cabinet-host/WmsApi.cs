// WmsApi.cs — REST API cho WMS/MES kích hoạt & theo dõi chạy test (P4, thay NATS docking Haosen). CLEAN-ROOM.
// In-box (HttpListener + System.Text.Json), KHÔNG NuGet. API-key cơ bản. Handle() thuần -> test offline.
// AN TOÀN: /run/start chỉ ĐẶT yêu cầu; thực thi năng lượng đi qua executor (orchestrator + SafetyGuard) ->
//   không có rig/E-STOP thì guard chặn. API KHÔNG tự phát lệnh tủ.
using System.Net;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

public sealed class StartReq { public string Model { get; set; } = ""; public string Flow { get; set; } = ""; public int Channel { get; set; } = 1; public string BarCode { get; set; } = ""; public string Pn { get; set; } = ""; }
public sealed class StopReq { public int Channel { get; set; } = 1; }
public sealed class CtlReq { public int Channel { get; set; } = 1; public int Arg { get; set; } }

// Hợp đồng "e09" của RB-WMS: WMS là client, gọi POST /jobs rồi tự poll GET /jobs/{id} và /jobs/{id}/result.
public sealed class JobPack { public string Sn { get; set; } = ""; public string Pn { get; set; } = ""; public string Model { get; set; } = ""; }
public sealed class JobReq
{
    [System.Text.Json.Serialization.JsonPropertyName("job_id")] public string JobId { get; set; } = "";
    public JobPack? Pack { get; set; }
    public string Bin { get; set; } = "";
    public int? Channel { get; set; }       // tuỳ chọn; không có thì tra bảng bin→kênh của trạm
}
public sealed class JobState { public string JobId = "", RunId = "", Status = "", Bin = "", Error = ""; public int Channel; }

public sealed class LoginReq { public string User { get; set; } = ""; public string Pass { get; set; } = ""; }

public sealed class WmsApi
{
    private readonly IHisStore _his;
    private readonly Func<StartReq, (bool ok, string runIdOrErr)> _onStart;
    private readonly Func<int, bool> _onStop;
    private readonly Func<string, int, int, (bool ok, string msg)>? _onCtl;   // op,channel,arg (pause/continue/jump/reset/clear/complete)
    private readonly string? _apiKey;
    private readonly AuthService? _auth;
    private readonly Dictionary<string, JobState> _jobs = new();          // job_id → phiên (trong bộ nhớ: mất khi khởi động lại)
    /// <summary>Bảng bin → kênh của trạm (vd "bin-19" → 1). Rỗng + WMS không gửi channel → từ chối REJECTED_BIN_UNKNOWN.</summary>
    public Dictionary<string, int> BinMap { get; } = new(StringComparer.OrdinalIgnoreCase);
    // Trạng thái cổng để giao diện hiển thị (trang Cài đặt → Kết nối WMS)
    public volatile bool Listening; public volatile string ListenError = ""; public long Requests; public volatile string LastFrom = "", LastAt = "", LastPath = "";
    /// <summary>Bảng job cho giao diện: tự cập nhật trạng thái cuối theo Lịch sử (không chờ WMS gọi GET /jobs/{id}), kèm kết quả và lý do.</summary>
    public List<object> JobsView(int max = 10)
    {
        lock (_jobs) return _jobs.Values.Reverse().Take(max).Select(j =>
        {
            RunRecord? run = null; try { run = j.RunId.Length > 0 ? _his.GetRun(j.RunId) : null; } catch { }
            bool done = run != null && !string.Equals(run.Result, "running", StringComparison.OrdinalIgnoreCase);
            if (done && j.Status == "STARTED") j.Status = "COMPLETED";
            bool pass = done && string.Equals(run!.Result, "Pass", StringComparison.OrdinalIgnoreCase);
            return (object)new { job_id = j.JobId, status = j.Status, run_id = j.RunId, channel = j.Channel, bin = j.Bin, error = j.Error,
                result = done ? (pass ? "PASS" : "FAIL") : "", cause = done && !pass ? (string.IsNullOrEmpty(run!.Reasons) ? run.Result : run.Reasons) : "" };
        }).ToList();
    }
    private static readonly string[] CtlOps = { "pause", "continue", "jump", "reset", "clear", "complete" };
    private static readonly JsonSerializerOptions J = new() { PropertyNameCaseInsensitive = true };

    public WmsApi(IHisStore his, Func<StartReq, (bool, string)> onStart, Func<int, bool> onStop,
                  string? apiKey = null, AuthService? auth = null, Func<string, int, int, (bool, string)>? onCtl = null)
    { _his = his; _onStart = onStart; _onStop = onStop; _apiKey = apiKey; _auth = auth; _onCtl = onCtl; }

    /// <summary>Xử lý 1 request (THUẦN — test offline). token = header X-Token (khi bật auth).</summary>
    public (int status, string json) Handle(string method, string path, string body, string? apiKey, string? token = null)
    {
        if (_apiKey != null && apiKey != _apiKey) return (401, "{\"error\":\"unauthorized\"}");
        try
        {
            // Đăng nhập (khi bật auth) — không cần token
            if (_auth != null && method == "POST" && path == "/api/login")
            {
                var lr = JsonSerializer.Deserialize<LoginReq>(body, J) ?? new();
                var tk = _auth.Login(lr.User, lr.Pass);
                return tk != null ? Ok(new { token = tk }) : (401, "{\"error\":\"sai tài khoản/mật khẩu\"}");
            }
            // Gate quyền: start/stop cần Operator trở lên
            if (_auth != null && method == "POST" && (path == "/api/run/start" || path == "/api/run/stop")
                && !_auth.Require(token, Role.Operator))
                return (403, "{\"error\":\"cần đăng nhập (Operator+)\"}");
            // ── Hợp đồng e09 (RB-WMS): /jobs ─────────────────────────────────────────────
            if (method == "POST" && path == "/jobs")
            {
                if (_auth != null && !_auth.Require(token, Role.Operator)) return (403, "{\"error\":\"cần đăng nhập (Operator+)\"}");
                var jr = JsonSerializer.Deserialize<JobReq>(body, J) ?? new();
                if (string.IsNullOrWhiteSpace(jr.JobId)) return (400, "{\"error\":\"job_id required\"}");
                lock (_jobs)
                {
                    if (_jobs.TryGetValue(jr.JobId, out var old)) return Ok(JobView(old));      // trùng job_id → trả job đang có (idempotent)
                    var js = new JobState { JobId = jr.JobId, Bin = jr.Bin };
                    _jobs[jr.JobId] = js;
                    int ch = jr.Channel ?? (BinMap.TryGetValue(jr.Bin, out var m) ? m : 0);
                    if (string.IsNullOrWhiteSpace(jr.Pack?.Pn) || string.IsNullOrWhiteSpace(jr.Pack?.Sn)) js.Status = "REJECTED_IDENTITY";
                    else if (string.IsNullOrWhiteSpace(jr.Pack!.Model)) js.Status = "REJECTED_MODEL_UNKNOWN";
                    else if (ch <= 0) js.Status = "REJECTED_BIN_UNKNOWN";
                    else
                    {
                        js.Channel = ch;
                        var (ok, res) = _onStart(new StartReq { Model = jr.Pack.Model, Channel = ch, BarCode = jr.Pack.Sn, Pn = jr.Pack.Pn });
                        if (ok) { js.RunId = res; js.Status = "STARTED"; } else { js.Status = "REJECTED_START"; js.Error = res; }
                    }
                    return Ok(JobView(js));
                }
            }
            if (method == "GET" && path.StartsWith("/jobs/"))
            {
                var rest = path["/jobs/".Length..]; bool wantResult = rest.EndsWith("/result");
                var jid = wantResult ? rest[..^"/result".Length] : rest;
                JobState? js; lock (_jobs) _jobs.TryGetValue(jid, out js);
                if (js is null) return (404, "{\"error\":\"not found\"}");
                var run = js.RunId.Length > 0 ? _his.GetRun(js.RunId) : null;
                bool done = run != null && !string.Equals(run.Result, "running", StringComparison.OrdinalIgnoreCase);
                if (!wantResult) { if (done && js.Status == "STARTED") js.Status = "COMPLETED"; return Ok(JobView(js)); }
                if (!done) return (200, "{\"result\":null}");
                bool pass = string.Equals(run!.Result, "Pass", StringComparison.OrdinalIgnoreCase);
                return Ok(new { result = new { process_result = pass ? "PASS" : "FAIL", event_id = run.Id, session_id = run.Id,
                    measured = new { }, terminal_cause = pass ? null : (string.IsNullOrEmpty(run.Reasons) ? run.Result : run.Reasons) } });
            }
            if (method == "GET" && path == "/api/status")
                return Ok(new { app = "rb-cabinet-host", version = "wms-1", time = DateTime.Now.ToString("o"), runs = _his.ListRuns().Count });
            if (method == "GET" && path == "/api/runs")
                return Ok(_his.ListRuns());
            if (method == "GET" && path.StartsWith("/api/run/"))
            {
                var id = path["/api/run/".Length..];
                var r = _his.GetRun(id);
                return r != null ? Ok(r) : (404, "{\"error\":\"not found\"}");
            }
            if (method == "POST" && path == "/api/run/start")
            {
                var req = JsonSerializer.Deserialize<StartReq>(body, J) ?? new();
                if (string.IsNullOrWhiteSpace(req.Model)) return (400, "{\"error\":\"model required\"}");
                var (ok, res) = _onStart(req);
                return ok ? Ok(new { runId = res, status = "started" }) : (409, JsonSerializer.Serialize(new { error = res }));
            }
            if (method == "POST" && path == "/api/run/stop")
            {
                var req = JsonSerializer.Deserialize<StopReq>(body, J) ?? new();
                return Ok(new { ok = _onStop(req.Channel), channel = req.Channel });
            }
            // Lệnh điều khiển kênh: POST /api/run/{pause|continue|jump|reset|clear|complete}
            if (method == "POST" && path.StartsWith("/api/run/") && CtlOps.Contains(path["/api/run/".Length..]))
            {
                string op = path["/api/run/".Length..];
                if (_auth != null && !_auth.Require(token, Role.Operator)) return (403, "{\"error\":\"cần đăng nhập (Operator+)\"}");
                if (_onCtl == null) return (501, "{\"error\":\"control chưa nối (rig)\"}");
                var req = JsonSerializer.Deserialize<CtlReq>(body, J) ?? new();
                var (ok, msg) = _onCtl(op, req.Channel, req.Arg);
                return Ok(new { ok, op, channel = req.Channel, msg });
            }
            return (404, "{\"error\":\"no route\"}");
        }
        catch (Exception e) { return (400, JsonSerializer.Serialize(new { error = e.Message })); }
    }

    private static object JobView(JobState j) => new { job_id = j.JobId, status = j.Status, run_id = j.RunId, channel = j.Channel, bin = j.Bin, error = j.Error };
    private static (int, string) Ok(object o) => (200, JsonSerializer.Serialize(o));

    // (CabinetExecutor ở cuối file — cầu API↔orchestrator.)

    private static string? Bearer(string? h) => h != null && h.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? h[7..].Trim() : null;

    /// <summary>Phục vụ HTTP tới khi ct hủy.</summary>
    public async Task Serve(int port, CancellationToken ct, string bind = "localhost")
    {
        using var http = new HttpListener();
        http.Prefixes.Add($"http://{bind}:{port}/");   // mặc định chỉ localhost; mở ra LAN cần --bind <IP> + quyền urlacl/firewall
        for (int attempt = 0; ; attempt++)
        {   // thử lại vài lần: khi đổi cấu hình, cổng cũ có thể chưa kịp nhả
            try { http.Start(); break; }
            catch (Exception e)
            {
                if (attempt < 4 && !ct.IsCancellationRequested) { try { await Task.Delay(300, ct); } catch { return; } continue; }
                ListenError = e.Message; Console.WriteLine($"  WMS API lỗi mở ({e.Message})."); return;
            }
        }
        Listening = true;
        ct.Register(() => { Listening = false; try { http.Stop(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext cx;
            try { cx = await http.GetContextAsync(); } catch { break; }
            Interlocked.Increment(ref Requests); LastFrom = cx.Request.RemoteEndPoint?.Address.ToString() ?? ""; LastAt = DateTime.Now.ToString("HH:mm:ss"); LastPath = cx.Request.HttpMethod + " " + (cx.Request.Url?.AbsolutePath ?? "/");
            string reqBody = ""; using (var sr = new StreamReader(cx.Request.InputStream, cx.Request.ContentEncoding)) reqBody = await sr.ReadToEndAsync();
            var (st, json) = Handle(cx.Request.HttpMethod, cx.Request.Url?.AbsolutePath ?? "/", reqBody, cx.Request.Headers["X-API-Key"] ?? Bearer(cx.Request.Headers["Authorization"]), cx.Request.Headers["X-Token"]);
            var buf = Encoding.UTF8.GetBytes(json);
            cx.Response.StatusCode = st; cx.Response.ContentType = "application/json; charset=utf-8"; cx.Response.ContentLength64 = buf.Length;
            try { await cx.Response.OutputStream.WriteAsync(buf, ct); } catch { }
            cx.Response.Close();
        }
        Listening = false;
    }
}

/// <summary>Cầu API↔thực thi: giữ orchestrator đang chạy theo kênh. WMS /api/run/stop → Stop(ch) →
/// orchestrator.Stop() (phát 0x0302 êm qua SafetyGuard). API KHÔNG tự phát lệnh tủ — mọi năng lượng qua đây.</summary>
public sealed class CabinetExecutor
{
    private readonly Dictionary<int, StartOrchestrator> _running = new();
    private readonly Dictionary<int, ChannelControl> _ctl = new();
    public void Register(int channel, StartOrchestrator o, ChannelControl? ctl = null)
    { lock (_running) { _running[channel] = o; if (ctl != null) _ctl[channel] = ctl; } }
    public void Unregister(int channel) { lock (_running) { _running.Remove(channel); _ctl.Remove(channel); } }
    public bool IsRunning(int channel) { lock (_running) return _running.ContainsKey(channel); }

    /// <summary>Dừng êm 1 kênh: có phiên → orchestrator.Stop() + gỡ đăng ký, trả true; không có → false.</summary>
    public bool Stop(int channel)
    {
        StartOrchestrator? o; lock (_running) _running.TryGetValue(channel, out o);
        if (o is null) return false;
        o.Stop("WMS /api/run/stop"); Unregister(channel); return true;
    }

    /// <summary>Lệnh điều khiển kênh (pause/continue/jump/reset/clear/complete) qua ChannelControl đã đăng ký.</summary>
    public (bool ok, string msg) Ctl(string op, int channel, int arg)
    {
        ChannelControl? c; lock (_running) _ctl.TryGetValue(channel, out c);
        if (c is null) return (false, $"kênh {channel} không có phiên");
        try
        {
            switch (op)
            {
                case "pause": c.Pause(channel); break;
                case "continue": c.Continue(channel); break;
                case "jump": c.Jump(channel, arg); break;
                case "reset": return (false, "reset (0x0306) bị cấm gửi từ RB");
                case "clear": c.ClearFault(channel); break;
                case "complete": c.MarkComplete(channel); break;
                default: return (false, $"op lạ: {op}");
            }
            return (true, op);
        }
        catch (Exception e) { return (false, e.Message); }
    }
}
