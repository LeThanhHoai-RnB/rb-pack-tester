// Reporting.cs — Phiếu nghiệm thu (A5) + DBC diff (B3) + phát hiện bất thường (D5). CLEAN-ROOM Red-Blue.
using System.Text;

namespace RbCabinetHost;

/// <summary>Một dòng tiêu chí nghiệm thu: so số đo được với giới hạn của model. status: pass | fail | skip (chưa xét/chưa đo).</summary>
public sealed class CritRow
{
    public string Key { get; set; } = "";       // soc | vmin | vmax | tmax — giao diện tự dịch nhãn theo khoá
    public string Limit { get; set; } = "";      // chuỗi giới hạn, trung tính ngôn ngữ, vd "[29,5–31] %", "≥ 320 V"
    public string Measured { get; set; } = "";   // số đo được, hoặc "" khi chưa đo
    public string Status { get; set; } = "";     // pass | fail | skip
}

/// <summary>A5: sinh phiếu nghiệm thu (Markdown) cho 1 run + kết quả PASS/FAIL + bảng tiêu chí (nếu có).</summary>
public static class Report
{
    public static string Acceptance(RunRecord run, PassFailResult pf, int sampleCount, IReadOnlyList<CritRow>? criteria = null)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# Phiếu nghiệm thu — {run.Model}");
        sb.AppendLine($"- Run: `{run.Id}` · Kênh {run.Channel} · BarCode `{run.BarCode}`");
        sb.AppendLine($"- Bắt đầu: {run.StartIso} · Kết thúc: {run.EndIso}");
        sb.AppendLine($"- Flow: {run.Flow} · Mẫu ghi: {sampleCount}");
        sb.AppendLine($"- **Kết quả: {(pf.Pass ? "✅ PASS" : "❌ FAIL")}**");
        sb.AppendLine($"- Chi tiết: {string.Join("; ", pf.Reasons)}");
        if (criteria is { Count: > 0 })
        {
            sb.AppendLine();
            sb.AppendLine("## Tiêu chí — số đo đối chiếu giới hạn");
            sb.AppendLine("| Tiêu chí | Giới hạn | Đo được | Kết quả |");
            sb.AppendLine("|---|---|---|---|");
            foreach (var c in criteria)
            {
                string nm = c.Key switch { "soc" => "SOC cuối", "vmin" => "Áp thấp nhất", "vmax" => "Áp cao nhất", "tmax" => "Nhiệt cao nhất", _ => c.Key };
                string st = c.Status switch { "pass" => "Đạt", "fail" => "Không đạt", _ => "Chưa xét" };
                sb.AppendLine($"| {nm} | {c.Limit} | {(c.Measured == "" ? "—" : c.Measured)} | {st} |");
            }
        }
        return sb.ToString();
    }
}

/// <summary>B3: so khác biệt 2 DBC (theo message id): thêm/mất/đổi.</summary>
public static class DbcDiff
{
    public static (List<string> added, List<string> removed, List<string> changed) Compare(Dbc oldD, Dbc newD)
    {
        var oldById = oldD.Messages.ToDictionary(m => m.Id);
        var newById = newD.Messages.ToDictionary(m => m.Id);
        var added = newById.Keys.Where(id => !oldById.ContainsKey(id)).Select(id => $"0x{id:X} {newById[id].Name}").ToList();
        var removed = oldById.Keys.Where(id => !newById.ContainsKey(id)).Select(id => $"0x{id:X} {oldById[id].Name}").ToList();
        var changed = new List<string>();
        foreach (var id in oldById.Keys.Intersect(newById.Keys))
        {
            var o = oldById[id]; var n = newById[id];
            if (o.Dlc != n.Dlc || o.Signals.Count != n.Signals.Count)
                changed.Add($"0x{id:X} {n.Name}: dlc {o.Dlc}->{n.Dlc}, sig {o.Signals.Count}->{n.Signals.Count}");
        }
        return (added, removed, changed);
    }
}

/// <summary>D5: phát hiện bất thường từ chuỗi mẫu (stall SOC khi sạc, nhiệt tăng nhanh, áp tụt khi sạc).</summary>
public static class Anomaly
{
    public static List<string> Check(IReadOnlyList<SampleRecord> s, double socStallPct = 0.5, double dTempMax = 5.0)
    {
        var a = new List<string>();
        if (s.Count < 3) return a;
        // SOC stall: đang sạc (I>1) nhưng SOC gần như không đổi suốt đoạn
        var chg = s.Where(x => x.I > 1).ToList();
        if (chg.Count >= 3 && chg[^1].Soc - chg[0].Soc < socStallPct)
            a.Add($"SOC đứng khi sạc (Δ={chg[^1].Soc - chg[0].Soc:F2}% suốt {chg.Count} mẫu) — nghi BMS/đấu nối");
        // Nhiệt tăng nhanh giữa 2 mẫu liên tiếp
        for (int i = 1; i < s.Count; i++)
            if (s[i].T - s[i - 1].T > dTempMax) { a.Add($"nhiệt tăng {s[i].T - s[i - 1].T:F1}°C giữa 2 mẫu — nghi quá nhiệt"); break; }
        // Áp tụt khi đang sạc
        for (int i = 1; i < s.Count; i++)
            if (s[i].I > 1 && s[i].V < s[i - 1].V - 5) { a.Add($"áp tụt {s[i - 1].V - s[i].V:F1}V khi sạc — nghi mất kết nối"); break; }
        return a;
    }
}
