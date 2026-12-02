// Data.cs — Thống kê/yield (D3) + cảnh báo chủ động (D4). CLEAN-ROOM Red-Blue. In-box (không NuGet).
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

public sealed class HisStats
{
    public int Total, Pass, Fail, Aborted, Other;
    public double PassRatePct, AvgDurationSec;
    public override string ToString() =>
        $"tổng {Total} · PASS {Pass} ({PassRatePct:F1}%) · FAIL {Fail} · ABORT {Aborted} · TB {AvgDurationSec:F0}s";
}

/// <summary>D3: thống kê run từ kho lịch sử.</summary>
public static class HisAnalyze
{
    public static HisStats Compute(IHisStore his)
    {
        var s = new HisStats(); double durSum = 0; int durN = 0;
        foreach (var r in his.ListRuns())
        {
            s.Total++;
            if (r.Result is "Pass" or "Complete") s.Pass++;
            else if (r.Result == "Fail") s.Fail++;
            else if (r.Result == "Aborted") s.Aborted++;
            else s.Other++;
            if (DateTime.TryParse(r.StartIso, out var st) && DateTime.TryParse(r.EndIso, out var et) && et > st)
            { durSum += (et - st).TotalSeconds; durN++; }
        }
        s.PassRatePct = s.Total > 0 ? 100.0 * s.Pass / s.Total : 0;
        s.AvgDurationSec = durN > 0 ? durSum / durN : 0;
        return s;
    }
}

public enum AlertLevel { Info, Warn, Critical }
public sealed class Alert { public string Time = "", Source = "", Message = ""; public AlertLevel Level; public override string ToString() => $"[{Level}] {Time} {Source}: {Message}"; }

/// <summary>D4: cảnh báo chủ động — raise -> các sink (console/file/webhook Slack-email-gateway).</summary>
public sealed class AlertManager
{
    private readonly List<Action<Alert>> _sinks = new();
    private readonly List<Alert> _recent = new();
    private readonly object _lock = new();
    public IReadOnlyList<Alert> Recent { get { lock (_lock) return _recent.ToList(); } }

    public void AddSink(Action<Alert> s) { _sinks.Add(s); }
    public void Raise(AlertLevel lvl, string source, string message)
    {
        var a = new Alert { Time = DateTime.Now.ToString("o"), Level = lvl, Source = source, Message = message };
        lock (_lock) { _recent.Add(a); if (_recent.Count > 500) _recent.RemoveAt(0); }
        foreach (var s in _sinks) { try { s(a); } catch { } }
    }

    // ---- sink dựng sẵn ----
    public static Action<Alert> ConsoleSink(AlertLevel min = AlertLevel.Info) => a => { if (a.Level >= min) Console.WriteLine("ALERT " + a); };
    public static Action<Alert> FileSink(string path) => a => { try { File.AppendAllText(path, a + "\n"); } catch { } };
    /// <summary>POST JSON {text} tới webhook (Slack / email-gateway). min lọc mức.</summary>
    public static Action<Alert> WebhookSink(string url, AlertLevel min = AlertLevel.Warn)
    {
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        return a =>
        {
            if (a.Level < min) return;
            try
            {
                var body = JsonSerializer.Serialize(new { text = $"[{a.Level}] {a.Source}: {a.Message}" });
                http.PostAsync(url, new StringContent(body, Encoding.UTF8, "application/json"));
            }
            catch { }
        };
    }
}
