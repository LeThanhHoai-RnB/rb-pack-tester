using System.Text.Json;

namespace RbCabinetHost;

/// <summary>Danh mục ô tích cho từng chu trình (yêu cầu VinFast 16/12/2026): nhóm số liệu đưa vào báo cáo và mục "vượt giới hạn thì tự dừng".
/// Chỉ là tên khoá — giới hạn lấy từ mục "limits" của hồ sơ pack (ngoài repo), không có số nào ở đây.</summary>
public static class StepOpt
{
    public static readonly string[] ReadGroups = { "state", "insulation", "voltage", "soc", "cellV", "temp", "error", "balance", "hvil", "ambient" };
    public static readonly string[] RunGroups = { "current", "curDiff", "energy", "cellV", "temp", "allow", "error", "insulation" };
    public static readonly string[] RestGroups = { "ocv", "cellV", "residual" };
    public static readonly string[] Phases = { "before", "hvOn", "after", "powerOff" };
    public static readonly string[] StopKeys = { "cellVRun", "cellVdiff", "tempC", "tempDiff", "errorLevel", "insulation", "curDiff" };

    public static string[] GroupsFor(TestStep s) => s.Mode == StepMode.Rest ? RestGroups : RunGroups;

    /// <summary>Lỗi khai báo lựa chọn của quy trình ("" = hợp lệ). Dùng khi lưu quy trình và trước khi chạy.</summary>
    public static string Problem(TestFlow f)
    {
        for (int i = 0; i < f.Steps.Count; i++)
        {
            var s = f.Steps[i]; string at = $"bước {i + 1} '{s.Name}': ";
            if (s.Measure != null) foreach (var g in s.Measure) if (!GroupsFor(s).Contains(g)) return at + $"nhóm số liệu '{g}' không có cho loại bước này";
            if (s.StopOn != null) foreach (var k in s.StopOn) if (!StopKeys.Contains(k)) return at + $"mục tự dừng '{k}' không hợp lệ";
            if (s.LogMs != 0 && (s.LogMs < 500 || s.LogMs > 60000)) return at + "chu kỳ ghi phải từ 500 đến 60000 ms (0 = mặc định)";
            if (s.SettleMvPerMin < 0 || s.SettleMvPerMin > 1000) return at + "ngưỡng ổn định áp phải từ 0 đến 1000 mV/phút";
            if (s.SettleMvPerMin > 0 && s.Mode != StepMode.Rest) return at + "ổn định áp chỉ dùng cho bước nghỉ";
            foreach (var r in s.Ranges ?? new())
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(r.Signal ?? "", @"^\w{1,80}$")) return at + "điều kiện ngoài khoảng thiếu tên tín hiệu";
                if (double.IsNaN(r.Min) || double.IsNaN(r.Max) || r.Min > r.Max) return at + $"khoảng của '{r.Signal}' không hợp lệ (số nhỏ phải đứng trước)";
                if (s.Mode == StepMode.Loop) return at + "bước lặp không dùng được điều kiện ngoài khoảng";
            }
            if (s.LimitByBms && s.Mode is not (StepMode.CC or StepMode.CCCV)) return at + "giới hạn dòng theo BMS chỉ dùng cho bước CC / CC-CV";
        }
        if (FlowCheck.RuleProblem(f) is { Length: > 0 } rp) return rp;
        if (f.Phases != null) foreach (var (k, v) in f.Phases)
        {
            if (!Phases.Contains(k)) return $"giai đoạn '{k}' không hợp lệ";
            if (k is "before" or "after") foreach (var g in v) if (!ReadGroups.Contains(g)) return $"giai đoạn '{k}': nhóm số liệu '{g}' không hợp lệ";
        }
        return "";
    }

    /// <summary>Đọc mục "limits" của hồ sơ pack: chỉ lấy các khoá có dạng { "min": .., "max": .. } và "insulationMinKohm".</summary>
    public static Dictionary<string, (double? min, double? max)> LoadLimits(string path)
    {
        var r = new Dictionary<string, (double?, double?)>();
        using var doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("limits", out var l) || l.ValueKind != JsonValueKind.Object) return r;
        static double? N(JsonElement o, string k) => o.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
        foreach (var p in l.EnumerateObject())
        {
            if (p.Value.ValueKind == JsonValueKind.Object) { var mn = N(p.Value, "min"); var mx = N(p.Value, "max"); if (mn != null || mx != null) r[p.Name] = (mn, mx); }
            else if (p.NameEquals("insulationMinKohm") && p.Value.ValueKind == JsonValueKind.Number) r["insulation"] = (p.Value.GetDouble(), null);
        }
        return r;
    }
}

/// <summary>Số đo đưa vào xét tự dừng. NaN = không có số đo (không xét). CellVDiff tính bằng V (như BMS phát); giới hạn cellVdiff trong hồ sơ tính bằng mV.</summary>
public struct StepGuardMeas
{
    public double CellVMax, CellVMin, CellVDiff, TempMax, TempMin, ErrorLevel, InsulationKohm, CabI, BmsI;
    public static StepGuardMeas Empty => new() { CellVMax = double.NaN, CellVMin = double.NaN, CellVDiff = double.NaN, TempMax = double.NaN, TempMin = double.NaN,
        ErrorLevel = double.NaN, InsulationKohm = double.NaN, CabI = double.NaN, BmsI = double.NaN };
}

/// <summary>Tự dừng khi một mục ĐÃ TÍCH của bước đang chạy vượt giới hạn của hồ sơ liên tục HoldMs. Thuần tính (test offline).
/// Mục không tích, mục chưa có giới hạn trong hồ sơ, hoặc không có số đo thì không xét. Kết quả chỉ là dừng có trình tự — không gửi lệnh nào khác.</summary>
public sealed class RigStepGuard
{
    public const long HoldMs = 2000;
    private readonly Dictionary<string, (double? min, double? max)> _lim;
    private readonly Dictionary<string, long> _since = new(); private int _step = -1;
    public RigStepGuard(Dictionary<string, (double? min, double? max)>? lim) { _lim = lim ?? new(); }

    private static string? Out(double v, (double? min, double? max) l, string unit, string fmt)
    {
        if (double.IsNaN(v)) return null;
        if (l.max is { } mx && v > mx) return $"{v.ToString(fmt)}{unit} vượt mức cao nhất của hồ sơ";
        if (l.min is { } mn && v < mn) return $"{v.ToString(fmt)}{unit} dưới mức thấp nhất của hồ sơ";
        return null;
    }
    private string? Eval(string key, in StepGuardMeas m)
    {
        if (!_lim.TryGetValue(key, out var l)) return null;
        switch (key)
        {
            case "cellVRun": return Out(m.CellVMax, (null, l.max), " V", "F3") is { } a ? "điện áp cell cao nhất " + a : Out(m.CellVMin, (l.min, null), " V", "F3") is { } b ? "điện áp cell thấp nhất " + b : null;
            case "cellVdiff": return Out(m.CellVDiff * 1000, l, " mV", "F0") is { } c ? "chênh áp cell " + c : null;
            case "tempC": return Out(m.TempMax, (null, l.max), " °C", "F0") is { } d ? "nhiệt độ cao nhất " + d : Out(m.TempMin, (l.min, null), " °C", "F0") is { } e ? "nhiệt độ thấp nhất " + e : null;
            case "tempDiff": return Out(m.TempMax - m.TempMin, l, " °C", "F0") is { } f ? "chênh nhiệt " + f : null;
            case "errorLevel": return Out(m.ErrorLevel, l, "", "F0") is { } g ? "mức lỗi BMS " + g : null;
            case "insulation": return Out(m.InsulationKohm < 0 ? double.NaN : m.InsulationKohm, l, " kΩ", "F0") is { } h ? "điện trở cách điện " + h : null;
            case "curDiff": return Out(Math.Abs(m.CabI - m.BmsI), (null, l.max), " A", "F1") is { } k ? "lệch dòng tủ–BMS " + k : null;
        }
        return null;
    }

    /// <summary>step = bước đang chạy (đã tích gì thì xét nấy). Trả lý do dừng, hoặc null.</summary>
    public string? Check(int stepNo, TestStep? step, in StepGuardMeas m, long now)
    {
        if (stepNo != _step) { _step = stepNo; _since.Clear(); }
        if (step?.StopOn == null) return null;
        foreach (var key in step.StopOn)
        {
            var why = Eval(key, m);
            if (why == null) { _since.Remove(key); continue; }
            if (!_since.TryGetValue(key, out var t0)) { _since[key] = now; continue; }
            if (now - t0 >= HoldMs) return $"bước {stepNo} '{step.Name}': {why} (liên tục {now - t0} ms) — mục này được tích tự dừng";
        }
        return null;
    }

    /// <summary>Hạ dòng các bước đã tích "giới hạn theo BMS" xuống mức BMS cho phép LÚC BẮT ĐẦU (một lần, trước khi nạp bước cho tủ). Chỉ hạ, không bao giờ tăng.
    /// Mức cho phép dưới 1 A hoặc không đọc được thì giữ nguyên bước (bảo vệ "dòng vượt mức BMS cho phép" lúc chạy vẫn còn). Trả ghi chú từng bước đã hạ.</summary>
    public static List<string> ClampToBms(List<TestStep> steps, double allowChg, double allowDis)
    {
        var notes = new List<string>();
        foreach (var s in steps)
        {
            if (!s.LimitByBms || s.Mode is not (StepMode.CC or StepMode.CCCV) || s.Current == 0) continue;
            double allow = s.Current > 0 ? allowChg : allowDis;
            if (double.IsNaN(allow) || allow < 1) { notes.Add($"'{s.Name}': chưa đọc được mức BMS cho phép -> giữ {Math.Abs(s.Current):0.#} A"); continue; }
            double a = Math.Floor(allow);
            if (Math.Abs(s.Current) > a) { notes.Add($"'{s.Name}': {Math.Abs(s.Current):0.#} A -> {a:0} A (BMS cho phép {allow:0.#} A)"); s.Current = Math.Sign(s.Current) * a; }
        }
        return notes;
    }
}

/// <summary>Bước nghỉ "tới khi điện áp ổn định": cửa sổ trượt WindowMs trên điện áp pack; ổn định khi đã nghỉ đủ một cửa sổ và độ trôi (trung bình nửa sau − nửa đầu cửa sổ) nhỏ hơn ngưỡng (mV/phút).</summary>
public sealed class RestSettle
{
    public const long WindowMs = 60000;
    private readonly Queue<(long t, double v)> _q = new(); private long _t0 = -1;
    public void Reset() { _q.Clear(); _t0 = -1; }
    public bool Feed(long now, double v, double mvPerMin)
    {
        if (double.IsNaN(v) || v <= 1 || mvPerMin <= 0) return false;
        if (_t0 < 0) _t0 = now;
        _q.Enqueue((now, v));
        while (_q.Count > 1 && now - _q.Peek().t > WindowMs) _q.Dequeue();
        if (now - _t0 < WindowMs) return false;
        // Độ trôi = chênh trung bình nửa sau so với nửa đầu cửa sổ, quy ra mV/phút. Không dùng (lớn nhất − nhỏ nhất): BMS báo áp pack theo nấc 0,1 V
        // nên số đo nhảy qua lại một nấc (100 mV) dù pack đã đứng yên — lượt chạy thật A9-1 ngày 16/12/2026 vì thế không bao giờ đạt ngưỡng 20 mV/phút.
        long mid = now - WindowMs / 2; double s1 = 0, s2 = 0; int n1 = 0, n2 = 0;
        foreach (var (t, x) in _q) { if (t < mid) { s1 += x; n1++; } else { s2 += x; n2++; } }
        if (n1 < 3 || n2 < 3) return false;
        return Math.Abs(s2 / n2 - s1 / n1) * 1000 / (WindowMs / 2 / 60000.0) < mvPerMin;
    }
}
