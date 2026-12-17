// SpecCheck.cs — Bảng kiểm Pack trước / trong / sau khi sạc (yêu cầu VinFast 16/12/2026: mục 1, 2, 4, 6, 9). CLEAN-ROOM Red-Blue.
// Danh mục mục kiểm có sẵn chỉ là tên + nguồn số đo; GIỚI HẠN và mục thêm riêng lấy từ hồ sơ pack (ngoài repo), không có số nào ở đây.
//   Hồ sơ: "limits" (giới hạn dùng chung) · "checkItems": { "<id>": { min, max, off, stop } } (chỉnh riêng từng mục)
//          "checks": [ { stage, name, signal, min, max, unit, stop, off } ] (mục nhà máy tự thêm, signal = tên tín hiệu trong DBC)
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RbCabinetHost;

public sealed class SpecItem
{
    public string Id { get; set; } = ""; public string Stage { get; set; } = "before"; public string Name { get; set; } = ""; public string Vf { get; set; } = "";
    /// <summary>"@soc" số đo của bộ giám sát · "T:CellVMax" số đo BmsTelemetry · "S:A|B" tín hiệu DBC có tên kết thúc bằng A (hoặc B) · "N:Tên" đúng tên tín hiệu.</summary>
    public string Src { get; set; } = ""; public string LimitKey { get; set; } = ""; public string Unit { get; set; } = ""; public double Scale { get; set; } = 1; public int Digits { get; set; } = 1;
    /// <summary>Chỉ lấy số đo ở đoạn dòng đã ổn định (mục dòng điện và mục tự thêm).</summary>
    public bool Settle { get; set; }
    public bool Custom { get; set; } public string Signal { get; set; } = "";
    public double? Min { get; set; } public double? Max { get; set; }           // giới hạn đang áp dụng
    public double? OwnMin { get; set; } public double? OwnMax { get; set; }     // chỉnh riêng cho mục này (null = theo giới hạn dùng chung)
    public bool On { get; set; } = true; public bool Stop { get; set; }
}

/// <summary>Một dòng của bảng kiểm. Status: pass | fail | nodata (có giới hạn nhưng không có số đo) | info (không có giới hạn) | skip (không áp dụng ở lần chạy này) | wait (chưa tới).</summary>
public sealed class SpecRow
{
    public string Id { get; set; } = ""; public string Stage { get; set; } = ""; public string Name { get; set; } = ""; public string Vf { get; set; } = ""; public string Signal { get; set; } = "";
    public double? Lo { get; set; } public double? Hi { get; set; } public double? Min { get; set; } public double? Max { get; set; } public string Unit { get; set; } = ""; public int Digits { get; set; }
    public string Status { get; set; } = "wait"; public bool Stop { get; set; }
}

public static class SpecSet
{
    public static readonly string[] Stages = { "before", "during", "after" };
    public static string StageName(string s) => s switch { "before" => "Trước khi sạc", "during" => "Trong khi sạc", _ => "Sau khi sạc" };
    private static SpecItem I(string id, string name, string vf, string src, string key, string unit, int dg, double scale = 1, bool settle = false)
        => new() { Id = id, Stage = id[..id.IndexOf('.')], Name = name, Vf = vf, Src = src, LimitKey = key, Unit = unit, Digits = dg, Scale = scale, Settle = settle };

    /// <summary>Danh mục mục kiểm có sẵn (tên tiếng Anh theo mẫu bảng của VinFast).</summary>
    public static List<SpecItem> Builtin()
    {
        var l = new List<SpecItem>();
        foreach (var st in new[] { "before", "after" })
        {
            bool b = st == "before"; string when = b ? "Before" : "After";
            if (b) l.Add(I("before.ins", "Điện trở cách điện", "Insulation", "@ins", "insulation", "kΩ", 0));
            l.Add(I(st + ".soc", "SOC", "SOC", "@soc", b ? "soc" : "socAfter", "%", 1));
            l.Add(I(st + ".ocv", "Điện áp pack (OCV)", "Pack OCV", "@v", "ocv" + when, "V", 1));
            l.Add(I(st + ".cvmax", "Điện áp cell cao nhất", "Max Cell Voltage", "T:CellVMax", "cellV" + when, "V", 3));
            l.Add(I(st + ".cvmaxno", "Số thứ tự cell cao nhất", "Max Cell Voltage (Probe)", "T:CellVMaxNo", "", "", 0));
            l.Add(I(st + ".cvmin", "Điện áp cell thấp nhất", "Min Cell Voltage", "T:CellVMin", "cellV" + when, "V", 3));
            l.Add(I(st + ".cvminno", "Số thứ tự cell thấp nhất", "Min Cell Voltage (Probe)", "T:CellVMinNo", "", "", 0));
            l.Add(I(st + ".cvdiff", "Chênh áp cell", "Bank voltage difference", "T:CellVDiff", "cellVdiff", "mV", 0, 1000));
            l.Add(I(st + ".tmax", "Nhiệt độ cell cao nhất", "Max cell temperature", "T:CellTMax", "tempC", "°C", 0));
            l.Add(I(st + ".tmaxno", "Số đầu dò nhiệt cao nhất", "Max cell temperature (Probe)", "T:ProbeTMax", "", "", 0));
            l.Add(I(st + ".tmin", "Nhiệt độ cell thấp nhất", "Min cell temperature", "T:CellTMin", "tempC", "°C", 0));
            l.Add(I(st + ".tminno", "Số đầu dò nhiệt thấp nhất", "Min cell temperature (Probe)", "T:ProbeTMin", "", "", 0));
            l.Add(I(st + ".tdiff", "Chênh nhiệt độ", "Bank temperature difference", "@tdiff", "tempDiff", "°C", 0));
            l.Add(I(st + ".hvilhs", "HVIL HS", "HVIL HS", "S:HVIL_HS_Volt|HVIL_HS", "hvil", "V", 3));
            l.Add(I(st + ".hvills", "HVIL LS", "HVIL LS", "S:HVIL_LS_Volt|HVIL_LS", "hvil", "V", 3));
            l.Add(I(st + ".shunt", "Nhiệt độ shunt", "Shunt_temp", "S:Shunt_temp|ShuntTemp", "shuntTemp", "°C", 1));
            l.Add(I(st + ".err", "Mức lỗi Pack (ERROR Level)", "Pack ERROR Level", "S:ERR_LEV|ErrorLevel", "errorLevel", "", 0));
            if (!b) continue;
            l.Add(I("during.ichg", "Dòng sạc (BMS đo, đoạn ổn định)", "BMS_PackCur_MEAS (charge)", "@ichg", "chargeCurrent", "A", 1, 1, true));
            l.Add(I("during.idis", "Dòng xả (BMS đo, đoạn ổn định)", "BMS_PackCur_MEAS (discharge)", "@idis", "dischargeCurrent", "A", 1, 1, true));
            l.Add(I("during.cvmax", "Điện áp cell cao nhất", "Max Cell Voltage", "T:CellVMax", "cellVRun", "V", 3));
            l.Add(I("during.cvmin", "Điện áp cell thấp nhất", "Min Cell Voltage", "T:CellVMin", "cellVRun", "V", 3));
            l.Add(I("during.tmax", "Nhiệt độ cell cao nhất", "Max cell temperature", "T:CellTMax", "tempC", "°C", 0));
            l.Add(I("during.tmin", "Nhiệt độ cell thấp nhất", "Min cell temperature", "T:CellTMin", "tempC", "°C", 0));
            l.Add(I("during.hvsts", "Trạng thái HV", "BMS_HV_Sts", "S:BMS_HV_Sts", "hvSts", "", 0));
            l.Add(I("during.rlpos", "Rơ-le dương chính", "BMS_MainPosRelay_STS", "S:MainPosRelay_STS", "relaySts", "", 0));
            l.Add(I("during.rlneg", "Rơ-le âm tổng", "BMS_TotalNegRelay_STS", "S:TotalNegRelay_STS", "relaySts", "", 0));
            l.Add(I("during.shunt", "Nhiệt độ shunt", "Shunt_temp", "S:Shunt_temp|ShuntTemp", "shuntTemp", "°C", 1));
            l.Add(I("during.err", "Mức lỗi BMS (Error Level)", "BMS Error Level", "S:ERR_LEV|ErrorLevel", "errorLevel", "", 0));
        }
        return l.OrderBy(x => Array.IndexOf(Stages, x.Stage)).ToList();
    }

    private static JsonNode? G(JsonObject? o, string k) => o?.FirstOrDefault(kv => string.Equals(kv.Key, k, StringComparison.OrdinalIgnoreCase)).Value;
    private static double? D(JsonNode? n) { try { return n == null ? null : n.GetValue<double>(); } catch { return null; } }
    private static bool B(JsonNode? n) { try { return n != null && n.GetValue<bool>(); } catch { return false; } }
    private static string S(JsonNode? n) { try { return n?.GetValue<string>() ?? ""; } catch { return ""; } }
    public static readonly JsonDocumentOptions DocOpt = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public static List<SpecItem> Load(string path) => Parse(File.ReadAllText(path));
    /// <summary>Mọi mục kiểm của hồ sơ (kể cả mục đang tắt) với giới hạn đang áp dụng.</summary>
    public static List<SpecItem> Parse(string json)
    {
        var root = JsonNode.Parse(json, null, DocOpt) as JsonObject ?? new JsonObject();
        var lim = G(root, "limits") as JsonObject; var own = G(root, "checkItems") as JsonObject; var l = Builtin();
        (double?, double?) Lim(string key)
        {
            if (key == "") return (null, null);
            if (key == "insulation") return (D(G(lim, "insulationMinKohm")), null);
            return G(lim, key) is JsonObject o ? (D(G(o, "min")), D(G(o, "max"))) : (null, null);
        }
        foreach (var it in l)
        {
            (it.Min, it.Max) = Lim(it.LimitKey);
            if (it.Min == null && it.Max == null && it.LimitKey is "cellVBefore" or "cellVAfter") (it.Min, it.Max) = Lim("cellV");
            if (G(own, it.Id) is not JsonObject o) continue;
            it.OwnMin = D(G(o, "min")); it.OwnMax = D(G(o, "max")); it.On = !B(G(o, "off")); it.Stop = B(G(o, "stop"));
            if (it.OwnMin != null || it.OwnMax != null) (it.Min, it.Max) = (it.OwnMin, it.OwnMax);
        }
        if (G(root, "checks") is JsonArray arr)
        {
            int n = 0;
            foreach (var x in arr.OfType<JsonObject>())
            {
                string st = S(G(x, "stage")).ToLowerInvariant(), sig = S(G(x, "signal")).Trim(); if (!Stages.Contains(st) || sig == "") continue;
                string nm = S(G(x, "name")).Trim(); if (nm == "") nm = sig; double? mn = D(G(x, "min")), mx = D(G(x, "max"));
                l.Add(new SpecItem { Id = $"{st}.x{++n}", Stage = st, Name = nm, Vf = nm, Src = "N:" + sig, Signal = sig, Custom = true, Settle = true, Unit = S(G(x, "unit")), Digits = 3,
                    Min = mn, Max = mx, OwnMin = mn, OwnMax = mx, On = !B(G(x, "off")), Stop = B(G(x, "stop")) });
            }
        }
        return l.OrderBy(x => Array.IndexOf(Stages, x.Stage)).ToList();   // OrderBy giữ nguyên thứ tự trong cùng giai đoạn
    }

    // ô giá trị của khung đánh số (điện áp từng cell, từng đầu dò) đổi nghĩa theo số khung nên không chọn làm mục kiểm được
    private static bool InFrameSeq(DbcMessage m, string n) => m.Signals.Any(s => s.Name.IndexOf("FrameNumber", StringComparison.OrdinalIgnoreCase) is > 0 and var c && n.StartsWith(s.Name[..c], StringComparison.OrdinalIgnoreCase));
    /// <summary>Tín hiệu BMS phát trong DBC (nhà máy chọn khi thêm mục).</summary>
    public static List<(string name, string unit, string msg)> BmsSignals(Dbc dbc)
        => dbc.Messages.Where(m => m.Transmitter.Contains("BMS", StringComparison.OrdinalIgnoreCase)).SelectMany(m => m.Signals.Where(s => !InFrameSeq(m, s.Name)).Select(s => (name: s.Name, unit: s.Unit, msg: m.Name)))
            .Where(x => !BmsTelemetry.IsNoise(x.name)).GroupBy(x => x.name).Select(g => g.First()).OrderBy(x => x.name, StringComparer.OrdinalIgnoreCase).ToList();
    /// <summary>Tên dùng được trong điều kiện "ngoài khoảng" ngoài tên tín hiệu DBC.</summary>
    public static string SrcOf(string signal) => SignalCatalog.SrcOf(signal);

    /// <summary>Mục tự thêm / điều kiện ngoài khoảng dùng tín hiệu mà DBC của model không có -> lỗi (không chạy, tránh bỏ sót âm thầm). "" = đủ.</summary>
    public static string MissingSignal(IEnumerable<SpecItem> items, IEnumerable<TestStep> steps, Dbc dbc)
    {
        var have = BmsSignals(dbc).Select(x => x.name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items) if (it.On && it.Custom && !have.Contains(it.Signal)) return $"mục kiểm '{it.Name}': DBC của model không có tín hiệu BMS '{it.Signal}'";
        foreach (var s in steps) foreach (var n in SignalCatalog.UsedBy(s)) if (SignalCatalog.Find(n) == null && !have.Contains(n)) return $"bước '{s.Name}': DBC của model không có tín hiệu BMS '{n}'";
        return "";
    }
}

/// <summary>Chấm bảng kiểm trong một lần chạy. Thuần tính (test offline): nơi gọi đưa số đo qua hàm get(nguồn) — NaN = không có số đo.</summary>
public sealed class SpecRun
{
    /// <summary>Bỏ 5 s đầu mỗi đoạn dòng và 2 s cuối (dòng đang lên/xuống) cho mục cần đoạn ổn định; vượt liên tục 2 s mới tự dừng.</summary>
    public const long SettleMs = 5000, TailMs = 2000, HoldMs = 2000;
    /// <summary>Điều kiện ngoài khoảng của bước: số bước tủ báo về trễ 1–2 s so với dòng BMS, nên giữ 4 s để lúc chuyển bước không bị tính là ngoài khoảng.</summary>
    public const long RangeHoldMs = 4000;
    private sealed class Acc { public double Lo = double.NaN, Hi = double.NaN; public readonly Queue<(long t, double v)> Pend = new(); public long BadSince = -1;
        public void Add(double v) { if (double.IsNaN(Lo) || v < Lo) Lo = v; if (double.IsNaN(Hi) || v > Hi) Hi = v; } }
    private readonly List<SpecItem> _items; private readonly Dictionary<string, Acc> _acc = new(); private readonly HashSet<string> _done = new();
    private long _segAt = -1, _stepAt = -1, _longChg, _longDis; private int _segStep = -1, _segSign, _rStep = -1; private readonly Dictionary<string, long> _rBad = new();
    private bool _chg, _dis, _ended; public readonly bool Judge;
    public double? TBefore, TAfter;
    /// <summary>Cách điện BMS báo trong bước đo cách điện. Một số BMS ngừng báo (về 0) sau khi nhận rest-bus nên không lấy số lúc đã đóng HV (lần chạy 10/12/2026).</summary>
    public double InsKohm = -1;
    public SpecRun(IEnumerable<SpecItem> items, bool judge = true) { _items = items.Where(x => x.On).ToList(); foreach (var i in _items) _acc[i.Id] = new Acc(); Judge = judge; }
    public bool BeforeDone => _done.Contains("before"); public bool AfterDone => _done.Contains("after");

    private static bool Bad(double lo, double hi, SpecItem it) => (it.Min is { } a && lo < a - 1e-9) || (it.Max is { } b && hi > b + 1e-9);
    private static string F(double v, SpecItem it) => v.ToString("F" + it.Digits, CultureInfo.InvariantCulture) + (it.Unit == "" ? "" : " " + it.Unit);

    /// <summary>Chụp số đo trước (HV đã đóng, chưa có dòng) hoặc sau (dòng đã về 0, KL15 còn). Trả lý do nếu một mục "dừng khi NG" không đạt.</summary>
    public string? Snap(string stage, double tS, Func<string, double> get)
    {
        if (!_done.Add(stage)) return null;
        if (stage == "before") TBefore = tS; else TAfter = tS;
        string? why = null;
        foreach (var it in _items.Where(x => x.Stage == stage))
        {
            double v = (it.Src == "@ins" && InsKohm >= 0 ? InsKohm : get(it.Src)) * it.Scale; if (!double.IsNaN(v)) _acc[it.Id].Add(v);
            if (why == null && it.Stop && (it.Min != null || it.Max != null) && (double.IsNaN(v) || Bad(v, v, it)))
                why = $"kiểm {SpecSet.StageName(stage).ToLowerInvariant()}: {it.Name} {(double.IsNaN(v) ? "không có số đo" : F(v, it) + " ngoài giới hạn")} — mục này đặt dừng khi NG";
        }
        return why;
    }

    /// <summary>Một nhịp trong lúc quy trình chạy. i = dòng BMS (dương = sạc). Trả lý do dừng hoặc null.</summary>
    public string? During(long now, int step, double i, Func<string, double> get)
    {
        if (_ended || double.IsNaN(i) || Math.Abs(i) <= 1) { EndSeg(); return null; }
        int sign = Math.Sign(i); if (_segAt < 0 || step != _segStep || sign != _segSign) { EndSeg(); _segAt = now; _segStep = step; _segSign = sign; }
        if (sign > 0) _chg = true; else _dis = true;
        long dur = now - _segAt; if (sign > 0) _longChg = Math.Max(_longChg, dur); else _longDis = Math.Max(_longDis, dur); bool settled = dur >= SettleMs; string? why = null;
        foreach (var it in _items)
        {
            if (it.Stage != "during" || (it.Settle && !settled)) continue;
            if ((it.Src == "@ichg" && sign < 0) || (it.Src == "@idis" && sign > 0)) continue;
            var a = _acc[it.Id]; double v = (it.Src is "@ichg" or "@idis" ? Math.Abs(i) : get(it.Src)) * it.Scale; if (double.IsNaN(v)) continue;
            if (it.Settle) { a.Pend.Enqueue((now, v)); while (a.Pend.Count > 0 && now - a.Pend.Peek().t >= TailMs) a.Add(a.Pend.Dequeue().v); } else a.Add(v);
            if (!it.Stop || !Bad(v, v, it)) { a.BadSince = -1; continue; }
            if (a.BadSince < 0) a.BadSince = now;
            else if (now - a.BadSince >= HoldMs) { a.Add(v); why ??= $"kiểm trong khi sạc: {it.Name} {F(v, it)} ngoài giới hạn (liên tục {now - a.BadSince} ms) — mục này đặt dừng khi NG"; }
        }
        return why;
    }
    private void EndSeg() { if (_segAt < 0) return; _segAt = -1; foreach (var a in _acc.Values) { a.Pend.Clear(); a.BadSince = -1; } }
    /// <summary>Bắt đầu dừng: không lấy thêm số đo "trong khi sạc" (dòng đang về 0).</summary>
    public void End() { EndSeg(); _ended = true; }

    /// <summary>Điều kiện "ngoài khoảng thì FAIL, dừng sạc" khai ở cột Điều kiện cắt của bước. Không xét 5 s đầu bước; ngoài khoảng liên tục RangeHoldMs mới dừng.
    /// Không có số đo liên tục cũng coi là ngoài khoảng.</summary>
    public string? CheckRanges(long now, int stepNo, TestStep step, Func<string, double> get)
    {
        if (stepNo != _rStep) { _rStep = stepNo; _stepAt = now; _rBad.Clear(); }
        if (step.Ranges == null || now - _stepAt < SettleMs) return null;
        foreach (var r in step.Ranges)
        {
            double v = get(SpecSet.SrcOf(r.Signal));
            if (!double.IsNaN(v) && v >= r.Min - 1e-9 && v <= r.Max + 1e-9) { _rBad.Remove(r.Signal); continue; }
            if (!_rBad.TryGetValue(r.Signal, out var t0)) { _rBad[r.Signal] = now; continue; }
            if (now - t0 >= RangeHoldMs) return $"bước {stepNo} '{step.Name}': {r.Signal} = {(double.IsNaN(v) ? "không có số đo" : v.ToString("0.###", CultureInfo.InvariantCulture))}, ngoài khoảng đã đặt liên tục {now - t0} ms -> FAIL, dừng";
        }
        return null;
    }

    public List<SpecRow> Rows(bool final = false)
    {
        var l = new List<SpecRow>();
        foreach (var it in _items)
        {
            var a = _acc[it.Id]; bool has = !double.IsNaN(a.Lo), lim = it.Min != null || it.Max != null, done = final || _done.Contains(it.Stage);
            // "trong khi sạc" không áp dụng khi lần chạy không ra dòng, không có chiều dòng đó, hoặc đoạn dòng quá ngắn để có đoạn ổn định
            bool na = it.Stage == "during" && (it.Src == "@ichg" ? !_chg : it.Src == "@idis" ? !_dis : !_chg && !_dis);
            long longest = it.Src == "@ichg" ? _longChg : it.Src == "@idis" ? _longDis : Math.Max(_longChg, _longDis); na |= it.Settle && it.Stage == "during" && longest < SettleMs + TailMs + 500;
            string st = has ? !lim ? "info" : Bad(a.Lo, a.Hi, it) ? "fail" : "pass" : !done ? "wait" : na ? "skip" : lim ? "nodata" : "info";
            double? R(double v) => double.IsNaN(v) ? null : Math.Round(v, 4);
            l.Add(new SpecRow { Id = it.Id, Stage = it.Stage, Name = it.Name, Vf = it.Vf, Signal = it.Signal, Lo = R(a.Lo), Hi = R(a.Hi), Min = it.Min, Max = it.Max, Unit = it.Unit, Digits = it.Digits, Status = st, Stop = it.Stop });
        }
        return l;
    }
    /// <summary>Các mục làm lần chạy không đạt (ngoài giới hạn, hoặc có giới hạn mà không có số đo). Rỗng khi model không xét bảng kiểm.</summary>
    public List<string> Fails() => !Judge ? StepNg.ToList() : Rows(true).Where(r => r.Status is "fail" or "nodata").Select(r => $"{SpecSet.StageName(r.Stage).ToLowerInvariant()}: {r.Name}{(r.Status == "nodata" ? " (không có số đo)" : "")}").Concat(StepNg).ToList();
    /// <summary>Điều kiện "ghi NG" của bước đã xảy ra: luôn làm lần chạy không đạt, kể cả khi model không xét bảng kiểm (người soạn quy trình đã chọn NG).</summary>
    public List<string> StepNg = new();
    public string Dbc = "";   // tên file DBC đã dùng (in trên báo cáo)
    public string Json() => JsonSerializer.Serialize(new { judge = Judge, dbc = Dbc, tBefore = TBefore, tAfter = TAfter, stepNg = StepNg, rows = Rows(true) });

    /// <summary>Nguồn số đo từ bộ giám sát + telemetry đang chạy.</summary>
    public static Func<string, double> Getter(RigFeedback fb, BmsTelemetry t)
    {
        double V(string k) => t.Val.TryGetValue(k, out var x) ? x : double.NaN;
        double Find(Func<string, bool> f) { foreach (var kv in t.All) if (f(kv.Key[(kv.Key.IndexOf('.') + 1)..])) return kv.Value; return double.NaN; }
        return src => src switch
        {
            "@ins" => fb.InsulationKohm < 0 ? double.NaN : fb.InsulationKohm, "@soc" => fb.Soc < 0 ? double.NaN : fb.Soc, "@v" => fb.BmsVolt <= 1 ? double.NaN : fb.BmsVolt, "@i" => fb.PackCur, "@iabs" => Math.Abs(fb.PackCur),
            "@tdiff" => V("CellTMax") - V("CellTMin"),
            _ when src.StartsWith("T:") => V(src[2..]),
            _ when src.StartsWith("N:") => Find(n => string.Equals(n, src[2..], StringComparison.OrdinalIgnoreCase)),
            _ when src.StartsWith("S:") => src[2..].Split('|').Select(s => Find(n => n.EndsWith(s, StringComparison.OrdinalIgnoreCase))).FirstOrDefault(x => !double.IsNaN(x), double.NaN),
            _ => double.NaN,
        };
    }
}

/// <summary>--spec-replay: chấm lại bảng kiểm từ khung CAN đã ghi của một lần chạy cũ (chỉ đọc; không sửa hồ sơ lần chạy, không mở thiết bị nào).</summary>
public static class SpecReplay
{
    public static SpecRun Run(string runDir, RigProfile prof, Dbc dbc, List<SpecItem> items, int cells)
    {
        var inv = CultureInfo.InvariantCulture; var ph = new List<(double t, string p)>(); var steps = new List<(double t, int s)>(); double tStop = double.MaxValue, ins = -1;
        foreach (var ln in File.ReadLines(Path.Combine(runDir, "events.csv")).Skip(1))
        {
            var f = ln.Split(',', 4); if (f.Length < 4 || !double.TryParse(f[1], NumberStyles.Float, inv, out var t)) continue;
            if (f[2] == "phase" && System.Text.RegularExpressions.Regex.Match(f[3], @"cách điện (\d+)kΩ ≥") is { Success: true } im) ins = double.Parse(im.Groups[1].Value, inv);
            if (f[2] == "phase") ph.Add((t, f[3].Trim('"').Split(':')[0])); else if (f[2] == "stop" && t < tStop) tStop = t;
        }
        foreach (var ln in File.ReadLines(Path.Combine(runDir, "tele.csv")).Skip(1)) { var f = ln.Split(','); if (f.Length > 3 && double.TryParse(f[0], NumberStyles.Float, inv, out var t) && int.TryParse(f[2].Split('/')[0], out var s)) steps.Add((t, s)); }
        double At(string p) => ph.Where(x => x.p == p).Select(x => x.t).DefaultIfEmpty(double.MaxValue).First();
        double tB = At("OcvChecked"), tR = At("Running"), tA = At("StopKl15Off"); var sr = new SpecRun(items) { InsKohm = ins }; var fb = new RigFeedback(); var tele = new BmsTelemetry(prof, dbc) { CellCount = cells }; var get = SpecRun.Getter(fb, tele);
        string nI = prof.Name(dbc, "PackCurrent", "PackCur_MEAS") ?? "", nV = prof.Name(dbc, "PackVoltage", "HVPackVol_MEAS") ?? "", nS = prof.Name(dbc, "Soc", "SocActual_EST") ?? "", nIns = prof.Name(dbc, "Insulation", "PackInsuRes") ?? ""; int si = 0, step = 0;
        foreach (var ln in File.ReadLines(Path.Combine(runDir, "can.csv")))
        {
            var f = ln.Split(','); if (f.Length < 3 || !long.TryParse(f[0], out var ms)) continue; double t = ms / 1000.0;
            if (t >= tB) sr.Snap("before", tB, get);
            if (t >= tStop) sr.End(); if (t >= tA) { sr.Snap("after", tA, get); break; }
            uint id = Convert.ToUInt32(f[1], 16); var m = dbc.ById(id); if (m == null || !m.Transmitter.Contains("BMS", StringComparison.OrdinalIgnoreCase)) continue;
            var d = Convert.FromHexString(f[2]); tele.Feed(m, d);
            foreach (var s in m.Signals) { if (s.Name == nI) fb.PackCur = SignalCodec.UnpackPhys(s, d); else if (s.Name == nV) fb.BmsVolt = SignalCodec.UnpackPhys(s, d); else if (s.Name == nS) fb.Soc = SignalCodec.UnpackPhys(s, d); else if (s.Name == nIns) fb.InsulationKohm = SignalCodec.UnpackPhys(s, d); }
            while (si < steps.Count && steps[si].t <= t) step = steps[si++].s;
            if (t >= tR && t < tStop) sr.During(ms, step, fb.PackCur, get);
        }
        return sr;
    }
}
