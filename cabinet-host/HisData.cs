// HisData.cs — Lưu lịch sử chạy test + export (P3, thay HisData/HisRecordServer Haosen). CLEAN-ROOM Red-Blue.
// KHÔNG phụ thuộc NuGet: lưu file (run.json + samples.csv + alarms.csv) mỗi run. Lớp DB THAY ĐƯỢC (IHisStore)
//   → sau có thể cắm SQLite/MySQL mà không đổi lớp trên. Export CSV = sẵn trong samples.csv.
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

public sealed class RunRecord
{
    public string Id { get; set; } = "";
    public string Model { get; set; } = "";
    public string Flow { get; set; } = "";
    public string BarCode { get; set; } = "";
    public int Channel { get; set; }
    public string StartIso { get; set; } = "";
    public string EndIso { get; set; } = "";
    public string Result { get; set; } = "running";
    public string Reasons { get; set; } = "";     // lý do Đạt/Không đạt (theo tiêu chí của model)
    public string Source { get; set; } = "";      // "live" = tủ thật, "sim" = mô phỏng PC, rỗng = bản ghi cũ
}

public struct SampleRecord { public string TimeIso; public int StepIndex; public string StepName; public double V, I, T, Soc, CapacityAh; }
public struct AlarmRecord { public string TimeIso; public string Code, Name; public int Channel; }

/// <summary>Kho lịch sử (thay được: file / SQLite / MySQL).</summary>
public interface IHisStore
{
    string StartRun(RunRecord r);
    void AddSample(string runId, in SampleRecord s);
    void AddAlarm(string runId, in AlarmRecord a);
    void EndRun(string runId, string result, string endIso);
    IReadOnlyList<RunRecord> ListRuns();
    RunRecord? GetRun(string runId);
    string SamplesCsvPath(string runId);
}

/// <summary>Lưu theo thư mục: &lt;root&gt;/&lt;runId&gt;/{run.json, samples.csv, alarms.csv}. Zero-dependency.</summary>
public sealed class FileHisStore : IHisStore
{
    private readonly string _root;
    private static readonly JsonSerializerOptions J = new() { WriteIndented = true };
    private const string SampleHeader = "time,stepIndex,stepName,V,I,T,soc,capacityAh";
    private const string AlarmHeader = "time,code,name,channel";

    public FileHisStore(string root) { _root = root; Directory.CreateDirectory(root); }

    private string Dir(string runId) => Path.Combine(_root, runId);
    public string SamplesCsvPath(string runId) => Path.Combine(Dir(runId), "samples.csv");
    private string AlarmsCsvPath(string runId) => Path.Combine(Dir(runId), "alarms.csv");
    private string RunJsonPath(string runId) => Path.Combine(Dir(runId), "run.json");

    private static readonly object _idLock = new();
    public string StartRun(RunRecord r)
    {
        if (string.IsNullOrEmpty(r.StartIso)) r.StartIso = DateTime.Now.ToString("o");
        if (string.IsNullOrEmpty(r.Id))
            lock (_idLock)
            {   // hai kênh bắt đầu cùng một mili giây không được trùng mã (mô phỏng 2 kênh 16/12/2026: kênh sau mất Lịch sử)
                var t = DateTime.Now; while (Directory.Exists(Dir(t.ToString("yyyyMMdd-HHmmss-fff")))) t = t.AddMilliseconds(1);
                r.Id = t.ToString("yyyyMMdd-HHmmss-fff"); Directory.CreateDirectory(Dir(r.Id));
            }
        Directory.CreateDirectory(Dir(r.Id));
        File.WriteAllText(RunJsonPath(r.Id), JsonSerializer.Serialize(r, J));
        File.WriteAllText(SamplesCsvPath(r.Id), SampleHeader + "\n");
        File.WriteAllText(AlarmsCsvPath(r.Id), AlarmHeader + "\n");
        return r.Id;
    }

    private static string C(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    private static string Q(string s) => s.Contains(',') || s.Contains('"') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

    public void AddSample(string runId, in SampleRecord s) =>
        File.AppendAllText(SamplesCsvPath(runId),
            $"{s.TimeIso},{s.StepIndex},{Q(s.StepName)},{C(s.V)},{C(s.I)},{C(s.T)},{C(s.Soc)},{C(s.CapacityAh)}\n");

    public void AddAlarm(string runId, in AlarmRecord a) =>
        File.AppendAllText(AlarmsCsvPath(runId), $"{a.TimeIso},{Q(a.Code)},{Q(a.Name)},{a.Channel}\n");

    public void EndRun(string runId, string result, string endIso)
    {
        var r = GetRun(runId); if (r == null) return;
        r.Result = result; r.EndIso = endIso;
        File.WriteAllText(RunJsonPath(runId), JsonSerializer.Serialize(r, J));
    }

    /// <summary>Ghi lại bản ghi lần chạy (dùng khi bổ sung lý do Đạt/Không đạt).</summary>
    public void SaveRun(RunRecord r) => File.WriteAllText(RunJsonPath(r.Id), JsonSerializer.Serialize(r, J));

    public RunRecord? GetRun(string runId)
    {
        var p = RunJsonPath(runId);
        return File.Exists(p) ? JsonSerializer.Deserialize<RunRecord>(File.ReadAllText(p)) : null;
    }

    public IReadOnlyList<RunRecord> ListRuns()
    {
        if (!Directory.Exists(_root)) return Array.Empty<RunRecord>();
        var list = new List<RunRecord>();
        foreach (var d in Directory.GetDirectories(_root))
        {
            var r = GetRun(Path.GetFileName(d)); if (r != null) list.Add(r);
        }
        return list.OrderByDescending(x => x.StartIso).ToList();
    }

    public int SampleCount(string runId)
    { var p = SamplesCsvPath(runId); return File.Exists(p) ? Math.Max(0, File.ReadLines(p).Count() - 1) : 0; }
}
