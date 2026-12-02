// Tandc.cs — Hỗ trợ Test & Commissioning: self-test rig (A1) + calibration (A3) + trace capture/replay (A4).
// CLEAN-ROOM Red-Blue. Self-test KHÔNG xâm lấn (chỉ đọc/đếm) — không bật relay thật.
using System.Text.Json;

namespace RbCabinetHost;

public sealed class CheckResult { public string Device = ""; public bool Ok; public string Note = ""; public override string ToString() => $"[{(Ok ? "OK " : "FAIL")}] {Device}: {Note}"; }

/// <summary>A1: kiểm nhanh thiết bị I/O trước khi chạy (không xâm lấn). Mock/thật đều dùng.</summary>
public static class RigSelfTest
{
    public static List<CheckResult> Run(IEstopSource? estop = null, IDigitalOut? dout = null, ICanPort? can = null, SafetyGuard? guard = null)
    {
        var r = new List<CheckResult>();
        void Chk(string dev, Func<(bool, string)> f)
        { try { var (ok, n) = f(); r.Add(new CheckResult { Device = dev, Ok = ok, Note = n }); } catch (Exception e) { r.Add(new CheckResult { Device = dev, Ok = false, Note = e.Message }); } }
        if (estop != null) Chk("E-STOP", () => (true, $"đọc được, tín hiệu={(estop.EstopOk ? "đóng" : "MẤT")} ({estop.Name})"));
        if (dout != null) Chk("PCI-1734 DO", () => (dout.Count >= 32, $"{dout.Count} ngõ ra"));
        if (can != null) Chk("CANET", () => (true, can.Name));
        if (guard != null) Chk("SafetyGuard", () => (true, $"state={guard.State} ({guard.LastReason})"));
        return r;
    }
    public static bool AllOk(IEnumerable<CheckResult> r) => r.All(x => x.Ok);
}

/// <summary>A3: hiệu chuẩn cảm biến — raw·gain+offset theo khoá (vd "ch1.V").</summary>
public sealed class CalPoint { public double Gain { get; set; } = 1; public double Offset { get; set; } public double Apply(double raw) => raw * Gain + Offset; }

public sealed class CalibrationSet
{
    public Dictionary<string, CalPoint> Points { get; set; } = new();
    public double Apply(string key, double raw) => Points.TryGetValue(key, out var c) ? c.Apply(raw) : raw;
    public void Set(string key, double gain, double offset) => Points[key] = new CalPoint { Gain = gain, Offset = offset };

    private static readonly JsonSerializerOptions J = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    public static CalibrationSet Load(string path) => File.Exists(path) ? JsonSerializer.Deserialize<CalibrationSet>(File.ReadAllText(path), J) ?? new() : new();
    public void Save(string path) => File.WriteAllText(path, JsonSerializer.Serialize(this, J));
}

/// <summary>A4: ghi/phát lại trace (realtime/CAN). Dòng CSV: tMs,hex. Nhẹ, zero-dependency.</summary>
public static class TraceStore
{
    public static void Record(string path, long tMs, byte[] data) => File.AppendAllText(path, $"{tMs},{Convert.ToHexString(data)}\n");
    public static IEnumerable<(long t, byte[] data)> Replay(string path)
    {
        if (!File.Exists(path)) yield break;
        foreach (var ln in File.ReadLines(path))
        {
            var p = ln.Split(','); if (p.Length == 2 && long.TryParse(p[0], out var t))
            { byte[] d; try { d = Convert.FromHexString(p[1]); } catch { continue; } yield return (t, d); }
        }
    }
    public static int Count(string path) => File.Exists(path) ? File.ReadLines(path).Count() : 0;
}
