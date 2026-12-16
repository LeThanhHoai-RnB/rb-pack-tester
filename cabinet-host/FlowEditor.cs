// FlowEditor.cs — Soạn quy trình test trên web (P4, thay WorkBuildEdit Haosen). CLEAN-ROOM Red-Blue.
// In-box (HttpListener + System.Text.Json). Soạn client-side; backend lưu/nạp/validate(dry-run). Song ngữ EN/VI.
// AN TOÀN: chỉ soạn + mô phỏng; KHÔNG phát lệnh tủ (chạy thật đi qua orchestrator + SafetyGuard).
using System.Net;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

public sealed class FlowEditor
{
    private readonly string _dir;
    private static readonly JsonSerializerOptions J = new() { PropertyNameCaseInsensitive = true, WriteIndented = true };

    public FlowEditor(string dir) { _dir = dir; Directory.CreateDirectory(dir); }

    /// <summary>Dry-run 1 flow: chạy FlowRunner với SOC ramp, trả các mốc chuyển bước + state cuối.</summary>
    public static object DryRun(TestFlow flow)
    {
        var fr = new FlowRunner(flow); long t = 0; fr.Start(t); double soc = 20; int prev = -1;
        var steps = new List<object>();
        for (int k = 0; k < 20000 && fr.State == FlowState.Running; k++)
        {
            if (fr.StepIndex != prev) { steps.Add(new { t = t / 1000, note = fr.Note, soc = Math.Round(soc) }); prev = fr.StepIndex; }
            var sp = fr.Setpoint();
            if (sp.mode is StepMode.CC or StepMode.CCCV) soc = Math.Clamp(soc + (sp.value > 0 ? 0.5 : -0.5), 0, 100);
            t += 1000; fr.Tick(new StepMeas { Soc = soc, V = 350, I = sp.value, T = 25 }, t);
        }
        return new { state = fr.State.ToString(), transitions = steps, note = fr.Note };
    }

    /// <summary>Xử lý request (THUẦN cho phần API). Trả (status, contentType, body).</summary>
    public (int status, string ctype, string body) Handle(string method, string path, string? query, string reqBody)
    {
        try
        {
            if (method == "GET" && (path == "/" || path == "/editor")) return (200, "text/html; charset=utf-8", Html);
            if (method == "GET" && path == "/api/flows")
            {
                var names = Directory.Exists(_dir)
                    ? Directory.GetFiles(_dir, "*.json").Select(Path.GetFileNameWithoutExtension).ToArray()
                    : Array.Empty<string?>();
                return Json(names);
            }
            if (method == "GET" && path == "/api/flow")
            {
                var name = Q(query, "name"); if (name == null) return (400, "application/json", "{\"error\":\"name?\"}");
                var p = Path.Combine(_dir, Safe(name) + ".json");
                return File.Exists(p) ? (200, "application/json", File.ReadAllText(p)) : (404, "application/json", "{\"error\":\"not found\"}");
            }
            if (method == "POST" && path == "/api/flow")
            {
                var name = Q(query, "name"); if (name == null) return (400, "application/json", "{\"error\":\"name?\"}");
                var flow = TestFlow.Parse(reqBody);                 // validate parse được
                if (StepOpt.Problem(flow) is { Length: > 0 } bad) return (400, "application/json", JsonSerializer.Serialize(new { error = bad }));
                File.WriteAllText(Path.Combine(_dir, Safe(name) + ".json"), JsonSerializer.Serialize(flow, J));
                return Json(new { ok = true, name, steps = flow.Steps.Count });
            }
            if (method == "POST" && path == "/api/validate")
            {
                var vf = TestFlow.Parse(reqBody);
                if (StepOpt.Problem(vf) is { Length: > 0 } bad) return (400, "application/json", JsonSerializer.Serialize(new { error = bad }));
                return Json(DryRun(vf));
            }
            return (404, "application/json", "{\"error\":\"no route\"}");
        }
        catch (Exception e) { return (400, "application/json", JsonSerializer.Serialize(new { error = e.Message })); }
    }

    private static (int, string, string) Json(object o) => (200, "application/json", JsonSerializer.Serialize(o));
    private static string? Q(string? query, string key)
    {
        if (string.IsNullOrEmpty(query)) return null;
        foreach (var kv in query.TrimStart('?').Split('&'))
        { var i = kv.IndexOf('='); if (i > 0 && kv[..i] == key) return Uri.UnescapeDataString(kv[(i + 1)..]); }
        return null;
    }
    private static string Safe(string n) => new(n.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());

    public async Task Serve(int port, CancellationToken ct)
    {
        using var http = new HttpListener();
        http.Prefixes.Add($"http://localhost:{port}/");
        try { http.Start(); } catch (Exception e) { Console.WriteLine($"  Flow editor lỗi mở ({e.Message})."); return; }
        ct.Register(() => { try { http.Stop(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext cx;
            try { cx = await http.GetContextAsync(); } catch { break; }
            string b = ""; using (var sr = new StreamReader(cx.Request.InputStream, cx.Request.ContentEncoding)) b = await sr.ReadToEndAsync();
            var (st, ctype, body) = Handle(cx.Request.HttpMethod, cx.Request.Url?.AbsolutePath ?? "/", cx.Request.Url?.Query, b);
            var buf = Encoding.UTF8.GetBytes(body);
            cx.Response.StatusCode = st; cx.Response.ContentType = ctype; cx.Response.ContentLength64 = buf.Length;
            try { await cx.Response.OutputStream.WriteAsync(buf, ct); } catch { }
            cx.Response.Close();
        }
    }

    private const string Html = FlowEditorHtml.Page;
}
