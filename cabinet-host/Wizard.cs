// Wizard.cs — Commissioning wizard (A2): RIG-CHECKLIST tương tác trên web + self-test. CLEAN-ROOM Red-Blue.
// In-box (HttpListener + System.Text.Json). Chỉ hướng dẫn + self-test (không xâm lấn); chạy thật qua SafetyGuard.
using System.Net;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

public sealed class Wizard
{
    private readonly string _dir;
    public Wizard(string dir) { _dir = dir; Directory.CreateDirectory(dir); }

    public (int status, string ctype, string body) Handle(string method, string path, string? query, string reqBody)
    {
        try
        {
            if (method == "GET" && (path == "/" || path == "/wizard")) return (200, "text/html; charset=utf-8", WizardHtml.Page);
            if (method == "POST" && path == "/api/selftest")
            {
                var g = new SafetyGuard(new MockEstop(true));
                var res = RigSelfTest.Run(new MockEstop(true), new MockDigitalOut(), new MockCanPort(), g)
                    .Select(c => new { device = c.Device, ok = c.Ok, note = c.Note });
                return Json(new { allOk = res.All(x => x.ok), checks = res });
            }
            if (method == "POST" && path == "/api/wizard-save")
            {
                var name = Q(query, "name") ?? "default";
                File.WriteAllText(System.IO.Path.Combine(_dir, Safe(name) + ".json"), reqBody);
                return Json(new { ok = true });
            }
            if (method == "GET" && path == "/api/wizard-load")
            {
                var name = Q(query, "name") ?? "default";
                var p = System.IO.Path.Combine(_dir, Safe(name) + ".json");
                return File.Exists(p) ? (200, "application/json", File.ReadAllText(p)) : (200, "application/json", "{}");
            }
            return (404, "application/json", "{\"error\":\"no route\"}");
        }
        catch (Exception e) { return (400, "application/json", JsonSerializer.Serialize(new { error = e.Message })); }
    }

    private static (int, string, string) Json(object o) => (200, "application/json", JsonSerializer.Serialize(o));
    private static string? Q(string? q, string k)
    { if (string.IsNullOrEmpty(q)) return null; foreach (var kv in q.TrimStart('?').Split('&')) { var i = kv.IndexOf('='); if (i > 0 && kv[..i] == k) return Uri.UnescapeDataString(kv[(i + 1)..]); } return null; }
    private static string Safe(string n) => new(n.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());

    public async Task Serve(int port, CancellationToken ct)
    {
        using var http = new HttpListener(); http.Prefixes.Add($"http://localhost:{port}/");
        try { http.Start(); } catch (Exception e) { Console.WriteLine($"  Wizard lỗi mở ({e.Message})."); return; }
        ct.Register(() => { try { http.Stop(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext cx; try { cx = await http.GetContextAsync(); } catch { break; }
            string b = ""; using (var sr = new StreamReader(cx.Request.InputStream, cx.Request.ContentEncoding)) b = await sr.ReadToEndAsync();
            var (st, ctype, body) = Handle(cx.Request.HttpMethod, cx.Request.Url?.AbsolutePath ?? "/", cx.Request.Url?.Query, b);
            var buf = Encoding.UTF8.GetBytes(body);
            cx.Response.StatusCode = st; cx.Response.ContentType = ctype; cx.Response.ContentLength64 = buf.Length;
            try { await cx.Response.OutputStream.WriteAsync(buf, ct); } catch { }
            cx.Response.Close();
        }
    }
}
