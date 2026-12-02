// PackRouter.cs — Nhận diện model theo PN (B1) + đánh giá PASS/FAIL theo model (B4). CLEAN-ROOM Red-Blue.
// Bảng PN→model là DỮ LIỆU runtime (pn-map.json, LOCAL vì PN là của VinFast) — router/eval là code clean-room.
using System.Text.Json;

namespace RbCabinetHost;

public sealed class PnRule
{
    public string Pattern { get; set; } = "";     // khớp đúng hoặc tiền-tố (kết thúc '*')
    public string Model { get; set; } = "";
    public string? Profile { get; set; }           // đường dẫn hồ sơ pack
    public bool Reject { get; set; }               // PN cũ/không SX → từ chối
}

/// <summary>B1: PN (BarCode) → model + hồ sơ, hoặc TỪ CHỐI (PN lạ/cũ).</summary>
public sealed class PackRouter
{
    private readonly List<PnRule> _rules;
    public PackRouter(IEnumerable<PnRule> rules) => _rules = rules.ToList();

    public (bool ok, string model, string? profile, string reason) Resolve(string pn)
    {
        foreach (var r in _rules)
            if (Match(pn, r.Pattern))
                return r.Reject ? (false, r.Model, null, $"PN {pn} BỊ TỪ CHỐI (model cũ/không SX)")
                                : (true, r.Model, r.Profile, "ok");
        return (false, "?", null, $"PN {pn} không khớp model nào — TỪ CHỐI");
    }
    private static bool Match(string pn, string pat) =>
        pat.EndsWith("*") ? pn.StartsWith(pat[..^1], StringComparison.OrdinalIgnoreCase)
                          : string.Equals(pn, pat, StringComparison.OrdinalIgnoreCase);

    public static PackRouter Load(string path) =>
        new(JsonSerializer.Deserialize<List<PnRule>>(File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new());
}

public sealed class PassFailResult { public bool Pass; public List<string> Reasons = new(); public override string ToString() => (Pass ? "PASS" : "FAIL") + ": " + string.Join("; ", Reasons); }

/// <summary>B4: đánh giá PASS/FAIL 1 run theo giới hạn model (đã VinFast xác nhận cho VF3 CKD).</summary>
public static class PassFail
{
    public static PassFailResult Evaluate(string runResult, double finalSoc, double cellVMax, double cellVMin,
        double tempMax, double insulationKohm, bool anyAlarm, PackLimits lim)
    {
        var r = new PassFailResult { Pass = true };
        void Fail(bool cond, string msg) { if (cond) { r.Pass = false; r.Reasons.Add(msg); } }
        Fail(runResult is not ("Complete" or "Pass"), $"run={runResult}");
        if (lim.SocAfter is { } sa) Fail(finalSoc < (sa.Min ?? 0) || finalSoc > (sa.Max ?? 100), $"SOC {finalSoc:F0}% ngoài [{sa.Min}-{sa.Max}]");
        if (lim.CellV is { } cv) { Fail(cellVMax > (cv.Max ?? 1e9), $"cellVmax {cellVMax:F3}>{cv.Max}"); Fail(cellVMin < (cv.Min ?? -1e9), $"cellVmin {cellVMin:F3}<{cv.Min}"); }
        if (lim.TempC is { } tp) Fail(tempMax > (tp.Max ?? 1e9), $"temp {tempMax:F0}>{tp.Max}");
        if (lim.InsulationMinKohm is { } ins) Fail(insulationKohm < ins, $"cách điện {insulationKohm:F0}<{ins}kΩ");
        Fail(anyAlarm, "có alarm");
        if (r.Pass) r.Reasons.Add("đạt mọi ngưỡng");
        return r;
    }
}
