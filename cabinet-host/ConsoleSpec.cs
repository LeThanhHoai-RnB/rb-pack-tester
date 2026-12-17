// ConsoleSpec.cs — phần console cho yêu cầu VinFast 16/12/2026: mục kiểm thêm/xóa/sửa (2), DBC riêng từng model (10), xuất log tổng hợp (14). CLEAN-ROOM Red-Blue.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RbCabinetHost;

public sealed partial class RbConsole
{
    private static readonly JsonSerializerOptions ProfileJson = new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static string? ArgOf(List<string> a, string k) { int i = a.IndexOf(k); return i >= 0 && i + 1 < a.Count ? a[i + 1] : null; }
    /// <summary>File DBC mà lần chạy của model sẽ dùng. Thứ tự: khai ở model → khai trong PackRun của model → khai chung cho trạm → mặc định.
    /// File chung của trạm KHÔNG đè lên model đã có file riêng (mỗi dòng pack một ma trận CAN khác nhau).</summary>
    public static (string path, string source) EffDbc(PackModel pm, StationSettings st)
    {
        if (!string.IsNullOrWhiteSpace(pm.Dbc)) return (pm.Dbc.Trim(), "model");
        if (st.PackRun.TryGetValue(pm.Name, out var ex) && ArgOf(SplitArgs(ex), "--dbc") is { Length: > 0 } d) return (d, "packrun");
        if (!string.IsNullOrWhiteSpace(st.DbcPath)) return (st.DbcPath.Trim(), "station");
        return (RigCharge.DefaultDbc, "default");
    }
    private static string[] DbcFiles(string p) => p.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Kiểm file DBC có dùng được cho model không: đọc được, có khung BMS, đủ tín hiệu bắt buộc của chuỗi đóng HV. Trả lỗi ("" = dùng được).</summary>
    private (Dbc? dbc, string err) CheckDbc(string path, PackModel pm, StationSettings st)
    {
        var fs = DbcFiles(path); if (fs.Length == 0) return (null, "chưa khai đường dẫn");
        foreach (var f in fs) { if (!f.EndsWith(".dbc", StringComparison.OrdinalIgnoreCase)) return (null, "phải là file .dbc: " + Path.GetFileName(f)); if (!File.Exists(f)) return (null, "không có file: " + f); }
        Dbc dbc; try { dbc = Dbc.LoadFiles(path); } catch (Exception e) { return (null, "không đọc được DBC: " + e.Message); }
        int n = SpecSet.BmsSignals(dbc).Count; if (n == 0) return (null, "file không có khung nào do BMS phát");
        string pf = (st.PackRun.TryGetValue(pm.Name, out var ex) ? ArgOf(SplitArgs(ex), "--profile") : null) ?? RigCharge.DefaultProfile;
        if (!File.Exists(pf)) return (dbc, "");   // chưa có hồ sơ rest-bus: lần chạy sẽ tự kiểm đủ tín hiệu trước khi mở thiết bị
        try
        {
            var prof = RigProfile.Load(pf);
            var miss = RigCharge.MustSignals.Where(k => prof.Name(dbc, k.key, k.suffix) is not { } nm || !dbc.Messages.Any(m => m.Sig(nm) != null)).Select(k => k.key).ToArray();
            if (miss.Length > 0) return (dbc, "DBC thiếu tín hiệu bắt buộc: " + string.Join(", ", miss));
        }
        catch (Exception e) { return (dbc, "không đọc được hồ sơ rest-bus: " + e.Message); }
        return (dbc, "");
    }

    private (int, string, string) ModelDbc(string method, string name, string reqBody, string who)
    {
        var st = LoadSettings(); var pm = FindModel(name); if (pm == null) return Err(404, "no_model");
        if (method == "POST")
        {
            string p; try { p = (JsonNode.Parse(reqBody) as JsonObject)?["path"]?.GetValue<string>() ?? ""; } catch { return Err(400, "bad_json"); }
            p = string.Join(";", DbcFiles(Clip(p, 600).Trim().Trim('"')));
            if (p != "") { var (_, err) = CheckDbc(p, pm, st); if (err != "") return (400, "application/json", JsonSerializer.Serialize(new { error = err })); }
            lock (_lock)
            {
                var list = LoadModels(); var m = list.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)); if (m == null) return Err(404, "no_model");
                if (m.Dbc != p) { m.Dbc = p; m.ApprovedBy = ""; m.ApprovedAt = ""; m.FlowHash = ""; File.WriteAllText(ModelsPath, JsonSerializer.Serialize(list, JW)); }   // đổi DBC = phải duyệt lại
                pm = m;
            }
            _audit.Record(who, "model-dbc", $"{pm.Name} · {(p == "" ? "bỏ khai riêng" : string.Join(" + ", DbcFiles(p).Select(Path.GetFileName)))}");
        }
        var (path, src) = EffDbc(pm, st); var (dbc, e2) = CheckDbc(path, pm, st);
        var near = new List<string>(); try { foreach (var d in DbcFiles(path).Select(Path.GetDirectoryName).Distinct()) if (d != null && Directory.Exists(d)) near.AddRange(Directory.GetFiles(d, "*.dbc").Select(x => x.Replace('\\', '/'))); } catch { }
        return Json(new { path, source = src, own = pm.Dbc, error = e2, signals = dbc == null ? 0 : SpecSet.BmsSignals(dbc).Count, files = near.Distinct().OrderBy(x => x).ToArray(),
            modified = DbcFiles(path).Where(File.Exists).Select(f => Path.GetFileName(f) + " · " + File.GetLastWriteTime(f).ToString("yyyy-MM-dd HH:mm")).ToArray() });
    }
    private (int, string, string) ModelSignals(string name)
    {
        var pm = FindModel(name); if (pm == null) return Err(404, "no_model");
        try { return Json(SpecSet.BmsSignals(Dbc.LoadFiles(EffDbc(pm, LoadSettings()).path)).Select(s => new { s.name, s.unit, s.msg })); } catch { return Err(400, "bad_dbc"); }
    }

    public sealed class CheckReq { public bool Judge { get; set; } = true; public List<CheckEdit> Items { get; set; } = new(); public List<CheckEdit> Checks { get; set; } = new(); }
    public sealed class CheckEdit { public string Id { get; set; } = ""; public string Stage { get; set; } = ""; public string Name { get; set; } = ""; public string Signal { get; set; } = ""; public string Unit { get; set; } = ""; public double? Min { get; set; } public double? Max { get; set; } public bool On { get; set; } = true; public bool Stop { get; set; } }
    /// <summary>Bảng kiểm trước/trong/sau của model: đọc, thêm, xóa, sửa. Lưu trong hồ sơ pack (ngoài repo). Nhật ký không ghi giá trị giới hạn.</summary>
    private (int, string, string) ModelChecks(string method, string name, string reqBody, string who)
    {
        var pm = FindModel(name); if (pm == null) return Err(404, "no_model");
        if (string.IsNullOrEmpty(pm.Profile) || !File.Exists(pm.Profile)) return Err(400, "no_profile");
        (int, string, string) Bad(string m) => (400, "application/json", JsonSerializer.Serialize(new { error = m }));
        if (method == "GET") return Json(new { judge = pm.SpecJudge, items = SpecSet.Load(pm.Profile) });
        CheckReq q; try { q = JsonSerializer.Deserialize<CheckReq>(reqBody, J) ?? new(); } catch { return Err(400, "bad_json"); }
        if (q.Checks.Count > 60) return Bad("tối đa 60 mục tự thêm");
        var known = SpecSet.Builtin().Select(x => x.Id).ToHashSet();
        foreach (var x in q.Items.Concat(q.Checks))
        {
            if (x.Min is { } a && x.Max is { } b && a > b) return Bad($"mục '{(x.Name == "" ? x.Id : x.Name)}': nhỏ nhất lớn hơn lớn nhất");
            if (x.Min is { } c && !double.IsFinite(c) || x.Max is { } d && !double.IsFinite(d)) return Bad("giới hạn phải là số");
        }
        if (q.Items.FirstOrDefault(x => !known.Contains(x.Id)) is { } unk) return Bad("không có mục kiểm " + unk.Id);
        if (q.Checks.Count > 0)
        {
            HashSet<string> have; try { have = SpecSet.BmsSignals(Dbc.LoadFiles(EffDbc(pm, LoadSettings()).path)).Select(s => s.name).ToHashSet(StringComparer.OrdinalIgnoreCase); } catch (Exception e) { return Bad("không đọc được DBC của model: " + e.Message); }
            foreach (var x in q.Checks) { if (!SpecSet.Stages.Contains(x.Stage)) return Bad("giai đoạn không hợp lệ"); if (!have.Contains(x.Signal.Trim())) return Bad($"DBC của model không có tín hiệu BMS '{x.Signal}'"); }
        }
        bool profChanged = false; int judgeChanged = 0;
        lock (_lock)
        {
            if (JsonNode.Parse(File.ReadAllText(pm.Profile), null, SpecSet.DocOpt) is not JsonObject root) return Err(400, "bad_profile");
            var own = new JsonObject();
            foreach (var x in q.Items)
            {
                var o = new JsonObject(); if (x.Min != null) o["min"] = x.Min; if (x.Max != null) o["max"] = x.Max; if (!x.On) o["off"] = true; if (x.Stop) o["stop"] = true;
                if (o.Count > 0) own[x.Id] = o;
            }
            var add = new JsonArray();
            foreach (var x in q.Checks)
            {
                var o = new JsonObject { ["stage"] = x.Stage, ["name"] = Clip(x.Name, 60) is { Length: > 0 } nm ? nm : x.Signal.Trim(), ["signal"] = x.Signal.Trim() };
                if (x.Min != null) o["min"] = x.Min; if (x.Max != null) o["max"] = x.Max; if (Clip(x.Unit, 12) is { Length: > 0 } u) o["unit"] = u; if (!x.On) o["off"] = true; if (x.Stop) o["stop"] = true; add.Add(o);
            }
            string Cur(string k) => root.FirstOrDefault(kv => string.Equals(kv.Key, k, StringComparison.OrdinalIgnoreCase)) is { Key: not null } kv2 ? kv2.Value?.ToJsonString() ?? "" : "";
            profChanged = Cur("checkItems") != (own.Count > 0 ? own.ToJsonString() : "") || Cur("checks") != (add.Count > 0 ? add.ToJsonString() : "");
            if (profChanged)
            {
                foreach (var k in root.Select(kv => kv.Key).Where(k => k.Equals("checkItems", StringComparison.OrdinalIgnoreCase) || k.Equals("checks", StringComparison.OrdinalIgnoreCase)).ToList()) root.Remove(k);
                if (own.Count > 0) root["checkItems"] = own; if (add.Count > 0) root["checks"] = add;
                File.Copy(pm.Profile, pm.Profile + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), true); File.WriteAllText(pm.Profile, root.ToJsonString(ProfileJson));
            }
            var list = LoadModels();
            foreach (var x in list)
            {
                bool me = string.Equals(x.Name, pm.Name, StringComparison.OrdinalIgnoreCase), chg = profChanged && string.Equals(x.Profile, pm.Profile, StringComparison.OrdinalIgnoreCase);
                if (me && x.SpecJudge != q.Judge) { x.SpecJudge = q.Judge; chg = true; judgeChanged = 1; }
                if (chg) { x.ApprovedBy = ""; x.ApprovedAt = ""; x.FlowHash = ""; }   // đổi bảng kiểm = phải duyệt lại
            }
            if (profChanged || judgeChanged > 0) File.WriteAllText(ModelsPath, JsonSerializer.Serialize(list, JW));
        }
        if (profChanged || judgeChanged > 0) _audit.Record(who, "model-checks", $"{pm.Name} · {Path.GetFileName(pm.Profile)} · {q.Checks.Count} mục tự thêm · {q.Items.Count(x => !x.On)} mục tắt · {(q.Judge ? "xét vào kết quả" : "không xét vào kết quả")}");
        return Json(new { ok = true, changed = profChanged || judgeChanged > 0 });
    }

    // ── Xuất log tổng hợp theo ngày (mẫu VinFast: S/N, SOC thực tế, Kênh sạc, Ngày giờ sạc xả, Program Result) ──
    private static bool InDays(string iso, string from, string to) { string d = iso.Length >= 10 ? iso[..10] : ""; return (from == "" || string.CompareOrdinal(d, from) >= 0) && (to == "" || string.CompareOrdinal(d, to) <= 0); }
    private static string Day(string? s) => DateTime.TryParseExact(s ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ? s! : "";
    private (int, string, string) RunsExport(string? query, string who)
    {
        string f = Day(Q(query, "from")), t = Day(Q(query, "to")), r = (Q(query, "result") ?? "all").ToLowerInvariant(); bool sim = Q(query, "sim") == "1";
        if (r is not ("all" or "pass" or "fail")) return Err(400, "bad_result");
        if (f != "" && t != "" && string.CompareOrdinal(f, t) > 0) return Err(400, "bad_dates");
        var sb = new StringBuilder("\uFEFFS/N,SOC thực tế,Kênh sạc,Ngày giờ sạc xả,Program Result\r\n"); int n = 0;
        foreach (var x in _his.ListRuns().Where(x => (sim || x.Source != "sim") && x.BarCode != "" && x.EndIso != "" && InDays(x.StartIso, f, t)).OrderBy(x => x.StartIso, StringComparer.Ordinal))
        {
            bool pass = string.Equals(x.Result, "Pass", StringComparison.OrdinalIgnoreCase); if (r != "all" && pass != (r == "pass")) continue;
            string at = DateTime.TryParse(x.StartIso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var d) ? d.ToString("yyMMdd_HHmmss") : x.StartIso;
            string bc = new(x.BarCode.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_' or '.' or ' ' or '/').ToArray());
            sb.Append($"{bc},{LastSoc(x.Id)},A9-{x.Channel},{at},{(pass ? "PASS" : "FAIL")}\r\n"); n++;
        }
        _audit.Record(who, "runs-export", $"{(f == "" ? "đầu" : f)} → {(t == "" ? "nay" : t)} · {r} · {n} lần chạy");
        return (200, "text/csv; charset=utf-8", sb.ToString());
    }
    private string LastSoc(string id)
    {
        try
        {
            string p = _his.SamplesCsvPath(id); if (!File.Exists(p)) return ""; string? last = File.ReadLines(p).Skip(1).LastOrDefault(l => l.Length > 0);
            var c = last?.Split(','); return c is { Length: >= 8 } && double.TryParse(c[^2], NumberStyles.Float, CultureInfo.InvariantCulture, out var s) && s > 0 ? s.ToString("0.#", CultureInfo.InvariantCulture) + "%" : "";
        }
        catch { return ""; }
    }
    private (int, string, string) RunChecks(string id)
    {
        id = SafeId(id); if (_his.GetRun(id) == null) return Err(404, "no_run");
        string p = Path.Combine(Path.GetDirectoryName(_his.SamplesCsvPath(id))!, "checks.json");
        return (200, "application/json", File.Exists(p) ? File.ReadAllText(p) : "null");
    }
}
