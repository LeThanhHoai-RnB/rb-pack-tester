// StepRules.cs — Danh sách tín hiệu chung + điều kiện của bước theo tín hiệu bất kỳ (giải pháp cấu hình linh hoạt R01, đợt 1). CLEAN-ROOM Red-Blue.
// Tín hiệu BMS lấy từ file DBC của model lúc chạy; trong mã chỉ có tên các số đo chung (SOC, áp, dòng, thời gian bước...), không có giới hạn nào của pack.
// Điều kiện ở đây do PC xét, phản ứng tính bằng giây: chỉ THÊM cách kết thúc bước hoặc dừng, không thay và không tắt được bảo vệ của tủ, BMS, RigMonitor, E-STOP.
using System.Globalization;
using System.Text.Json.Serialization;

namespace RbCabinetHost;

[JsonConverter(typeof(JsonStringEnumConverter))] public enum CondOp { Ge, Le, Eq, In, Out }
/// <summary>Next/Stop/JumpTo: kết thúc bước bình thường. Fail: dừng, không đạt. Ng: chạy tiếp nhưng lần chạy không đạt. Warn: chỉ ghi nhật ký.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))] public enum RuleAction { Next, Stop, JumpTo, Fail, Ng, Warn }

/// <summary>Một phép so: Ge/Le/Eq dùng Value; In/Out dùng khoảng Value..Value2.</summary>
public sealed class StepCond { public string Signal { get; set; } = ""; public CondOp Op { get; set; } public double Value { get; set; } public double Value2 { get; set; } }
/// <summary>Một điều kiện của bước: mọi phép so trong When cùng đúng (VÀ) liên tục HoldS giây thì làm Action. Nhiều điều kiện trong một bước = một trong các điều kiện (HOẶC).</summary>
public sealed class StepRule { public List<StepCond> When { get; set; } = new(); public double HoldS { get; set; } public RuleAction Action { get; set; } public int JumpTo { get; set; } }

public sealed record SigInfo(string Name, string Src, string Vi, string En, string Unit, string Get);

/// <summary>Danh sách tín hiệu chung của một model: số đo chung (BMS, tủ, tính toán) + mọi tín hiệu BMS trong DBC.</summary>
public static class SignalCatalog
{
    /// <summary>Tên trùng loại điều kiện cắt cũ (Time, Soc, Voltage...) là cố ý: quy trình cũ đọc lên vẫn đúng nghĩa.</summary>
    public static readonly SigInfo[] Common =
    {
        new("Time", "cab", "Thời gian của bước", "Step time", "s", "@stepS"),
        new("Soc", "bms", "SOC", "SOC", "%", "@soc"),
        new("Voltage", "bms", "Điện áp pack", "Pack voltage", "V", "@v"),
        new("Current", "bms", "Dòng điện (trị số)", "Current (magnitude)", "A", "@iabs"),
        new("Temp", "bms", "Nhiệt độ cell cao nhất", "Max cell temperature", "°C", "T:CellTMax"),
        new("TempMin", "bms", "Nhiệt độ cell thấp nhất", "Min cell temperature", "°C", "T:CellTMin"),
        new("CellVMax", "bms", "Điện áp cell cao nhất", "Max cell voltage", "V", "T:CellVMax"),
        new("CellVMin", "bms", "Điện áp cell thấp nhất", "Min cell voltage", "V", "T:CellVMin"),
        new("CabVoltage", "cab", "Điện áp tủ đo", "Cabinet voltage", "V", "@cabV"),
        new("CabCurrent", "cab", "Dòng tủ đo (trị số)", "Cabinet current (magnitude)", "A", "@cabI"),
        new("Power", "cab", "Công suất tủ (trị số)", "Cabinet power (magnitude)", "W", "@cabP"),
        new("Capacity", "calc", "Dung lượng trong bước", "Step capacity", "Ah", "@stepAh"),
        new("Energy", "calc", "Năng lượng trong bước", "Step energy", "Wh", "@stepWh"),
        new("CellVDiff", "calc", "Chênh áp cell", "Cell voltage spread", "mV", "@cvdiff"),
        new("TempDiff", "calc", "Chênh nhiệt độ cell", "Cell temperature spread", "°C", "@tdiff"),
        new("TempRise", "calc", "Độ tăng nhiệt trong bước", "Step temperature rise", "°C", "@trise"),
        new("CurDiff", "calc", "Lệch dòng tủ và BMS", "Cabinet/BMS current gap", "A", "@curdiff"),
    };
    private static readonly Dictionary<string, SigInfo> ByName = Common.ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);
    public static SigInfo? Find(string name) => ByName.TryGetValue(name ?? "", out var s) ? s : null;
    public static string SrcOf(string name) => Find(name)?.Get ?? "N:" + name;
    public static List<SigInfo> For(Dbc? dbc)
        => dbc == null ? Common.ToList() : Common.Concat(SpecSet.BmsSignals(dbc).Where(s => Find(s.name) == null).Select(s => new SigInfo(s.name, "dbc", s.msg, s.msg, s.unit, "N:" + s.name))).ToList();

    public static IEnumerable<string> UsedBy(TestStep s) => (s.Ranges ?? new()).Select(r => r.Signal).Concat((s.Rules ?? new()).SelectMany(r => r.When).Select(c => c.Signal));
    /// <summary>Số đo chung mà hồ sơ/DBC của model không có (vd không có nhiệt độ thấp nhất) -> tên; "" = đủ.</summary>
    public static string MissingCommon(IEnumerable<TestStep> steps, RigProfile prof, Dbc dbc)
    {
        bool Has(string key, string suffix) => prof.Name(dbc, key, suffix) is { } n && dbc.Messages.Any(m => m.Sig(n) != null);
        bool T(string k) => Has(k, BmsTelemetry.Keys.First(x => x.key == k).suffix);
        foreach (var s in steps) foreach (var n in UsedBy(s))
            if (Find(n) is { } i && !(i.Get switch { "@soc" => Has("Soc", "SocActual_EST"), "@v" => Has("PackVoltage", "HVPackVol_MEAS"), "@iabs" or "@curdiff" or "@stepAh" => Has("PackCurrent", "PackCur_MEAS"),
                "@stepWh" => Has("PackCurrent", "PackCur_MEAS") && Has("PackVoltage", "HVPackVol_MEAS"), "@tdiff" => T("CellTMax") && T("CellTMin"), "@trise" => T("CellTMax"), "@cvdiff" => T("CellVMax") && T("CellVMin"), var g when g.StartsWith("T:") => T(g[2..]), _ => true }))
                return $"bước '{s.Name}': model không có số đo '{i.Vi}' ({n})";
        return "";
    }
}

/// <summary>Số đo cho điều kiện của bước đang chạy. Tín hiệu BMS ngừng phát quá StaleMs, hoặc tủ ngừng báo, thì trả NaN (không dùng số cũ).</summary>
public sealed class StepMeter
{
    /// <summary>Đo trên khung CAN đã ghi 09–16/12/2026: khi CAN tốt, khung BMS thưa nhất cách nhau tối đa khoảng 1,3 s; khi CAN lỗi thì hàng chục giây.</summary>
    public const long StaleMs = 3000;
    private readonly RigFeedback _fb; private readonly BmsTelemetry _t; private readonly Func<string, double> _base; private readonly Dictionary<string, string> _names;
    private ChannelRt? _rt; private int _step = -1; private long _t0, _now; private double _ah0, _wh0, _tmp0 = double.NaN;
    /// <summary>names: nguồn của bộ giám sát ("@soc", "@v", "@i") -> tên tín hiệu DBC, để biết tín hiệu đó còn phát không.</summary>
    public StepMeter(RigFeedback fb, BmsTelemetry t, Dictionary<string, string> names) { _fb = fb; _t = t; _base = SpecRun.Getter(fb, t); _names = names; }
    public void Tick(long now, int step, ChannelRt? rt)
    {
        _now = now; _rt = rt;
        if (step != _step) { _step = step; _t0 = now; _ah0 = _t.AhNet; _wh0 = _t.WhChg - _t.WhDis; _tmp0 = double.NaN; }
        if (double.IsNaN(_tmp0)) _tmp0 = Get("T:CellTMax");
    }
    private bool Live(string sig) => sig == "" || _t.AgeMs(sig, _now) <= StaleMs;
    private bool LiveSrc(string src) => !_names.TryGetValue(src, out var n) || Live(n);
    public double Get(string src)
    {
        double I() => LiveSrc("@i") ? _fb.PackCur : double.NaN;
        switch (src)
        {
            case "@stepS": return (_now - _t0) / 1000.0;
            case "@stepAh": return double.IsNaN(I()) ? double.NaN : Math.Abs(_t.AhNet - _ah0);
            case "@stepWh": return double.IsNaN(I()) ? double.NaN : Math.Abs(_t.WhChg - _t.WhDis - _wh0);
            case "@cabV": return _rt?.V ?? double.NaN;
            case "@cabI": return _rt == null ? double.NaN : Math.Abs(_rt.I);
            case "@cabP": return _rt == null ? double.NaN : Math.Abs(_rt.V * _rt.I);
            case "@curdiff": return _rt == null ? double.NaN : Math.Abs(_rt.I - I());
            case "@cvdiff": return (Get("T:CellVMax") - Get("T:CellVMin")) * 1000;
            case "@tdiff": return Get("T:CellTMax") - Get("T:CellTMin");
            case "@trise": return Get("T:CellTMax") - _tmp0;
            case "@iabs": return Math.Abs(I());
            case "@soc": case "@v": return LiveSrc(src) ? _base(src) : double.NaN;
        }
        if (src.StartsWith("T:")) return _t.NameOf(src[2..]) is { } n && Live(n) ? _base(src) : double.NaN;
        if (src.StartsWith("N:")) return Live(src[2..]) ? _base(src) : double.NaN;
        return _base(src);
    }
}

/// <summary>Xét điều kiện theo tín hiệu của bước đang chạy. Thuần tính (test offline).</summary>
public sealed class StepRuleEngine
{
    /// <summary>Không xét 5 s đầu bước: dòng đang lên và số bước tủ báo về trễ 1–2 s.</summary>
    public const long SettleMs = 5000;
    /// <summary>Tín hiệu đang dùng làm điều kiện không có số đo liên tục bấy lâu thì dừng.</summary>
    public const long LostHoldMs = 4000;
    /// <summary>Điều kiện cắt kiểu cũ (áp, dòng, nhiệt, cell...) đã giao cho tủ: PC chỉ xét dự phòng, để tủ cắt trước.</summary>
    public const double BackupHoldS = 4;
    private sealed class R { public StepRule Rule = null!; public bool Backup; public long Since = -1, LostAt = -1; public bool Done; }
    private readonly List<TestStep> _steps; private readonly bool _ignoreLost; private List<R> _cur = new(); private int _step = -1; private long _at;
    /// <summary>Điều kiện "ghi NG" đã xảy ra: lần chạy chạy tiếp nhưng kết quả là không đạt.</summary>
    public readonly List<string> Ng = new();
    /// <summary>Ghi chú mới (NG, cảnh báo) để in nhật ký; nơi gọi lấy ra rồi xoá.</summary>
    public readonly List<string> Notes = new();
    public StepRuleEngine(List<TestStep> steps, bool ignoreLost = false) { _steps = steps; _ignoreLost = ignoreLost; }

    private static IEnumerable<R> Of(TestStep s, bool withBackup)
    {
        foreach (var r in s.Rules ?? new()) yield return new R { Rule = r };
        // SOC không có khoá tín hiệu do RigFlowSupervisor xét; nếu SOC ngừng phát thì phải dừng chứ không dùng số cũ -> chỉ theo dõi mất tín hiệu
        if (!withBackup) yield break;
        foreach (var c in s.Cutoffs)
            if (c.Type is CutoffType.Voltage or CutoffType.Current or CutoffType.Capacity or CutoffType.Temp or CutoffType.CellVMax or CutoffType.CellVMin or CutoffType.Energy or CutoffType.Power)
                yield return new R { Backup = true, Rule = new StepRule { When = { new StepCond { Signal = c.Type.ToString(), Op = c.Cmp == Cmp.Le ? CondOp.Le : CondOp.Ge, Value = c.Value } }, HoldS = BackupHoldS,
                    Action = c.Action switch { CutoffAction.Stop => RuleAction.Stop, CutoffAction.JumpTo => RuleAction.JumpTo, _ => RuleAction.Next }, JumpTo = c.JumpTo } };
    }
    public static bool Met(StepCond c, double v) => !double.IsNaN(v) && c.Op switch
    {
        CondOp.Ge => v >= c.Value - 1e-9, CondOp.Le => v <= c.Value + 1e-9, CondOp.Eq => Math.Abs(v - c.Value) < 1e-6,
        CondOp.In => v >= c.Value - 1e-9 && v <= c.Value2 + 1e-9, _ => v < c.Value - 1e-9 || v > c.Value2 + 1e-9,
    };
    private static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    private static string U(string sig) => SignalCatalog.Find(sig) is { Unit: { Length: > 0 } u } ? " " + u : "";
    public static string Text(StepCond c) => c.Signal + (c.Op switch { CondOp.Ge => " ≥ " + N(c.Value), CondOp.Le => " ≤ " + N(c.Value), CondOp.Eq => " = " + N(c.Value), CondOp.In => $" trong {N(c.Value)}–{N(c.Value2)}", _ => $" ngoài {N(c.Value)}–{N(c.Value2)}" }) + U(c.Signal);

    /// <summary>Một nhịp của bước step (1-based). Trả điều kiện vừa đạt (Next/Stop/JumpTo/Fail); rule null + why khác null = mất tín hiệu, phải dừng.</summary>
    public (StepRule? rule, string why)? Check(long now, int step, Func<string, double> get)
    {
        if (step < 1 || step > _steps.Count) return null;
        var st = _steps[step - 1];
        if (step != _step)
        {
            _step = step; _at = now; _cur = Of(st, !_ignoreLost).ToList();
            if (!_ignoreLost && st.Cutoffs.Any(c => c.Type == CutoffType.Soc && c.SignalKey == 0)) _cur.Add(new R { Done = true, Rule = new StepRule { When = { new StepCond { Signal = "Soc" } } } });
        }
        if (now - _at < SettleMs) return null;
        string at = $"bước {step} '{st.Name}': ";
        foreach (var r in _cur)
        {
            bool all = true, lost = false; string who = "";
            foreach (var c in r.Rule.When) { double v = get(SignalCatalog.SrcOf(c.Signal)); if (double.IsNaN(v)) { lost = true; if (who == "") who = c.Signal; } if (!Met(c, v)) all = false; }
            if (lost)
            {
                r.Since = -1; if (_ignoreLost || r.Backup) continue;
                if (r.LostAt < 0) { r.LostAt = now; continue; }
                if (now - r.LostAt < LostHoldMs) continue;
                if (r.Rule.Action == RuleAction.Warn) { if (!r.Done) { r.Done = true; Notes.Add($"cảnh báo — {at}không có số đo của '{who}'"); } continue; }
                return (null, $"{at}mất tín hiệu '{who}' đang dùng làm điều kiện (không có số đo liên tục {now - r.LostAt} ms) -> dừng");
            }
            r.LostAt = -1; if (r.Done) continue;
            if (!all) { r.Since = -1; continue; }
            if (r.Since < 0) r.Since = now;
            if (now - r.Since < r.Rule.HoldS * 1000) continue;
            string why = at + string.Join(" và ", r.Rule.When.Select(c => $"{Text(c)} (đo {N(get(SignalCatalog.SrcOf(c.Signal)))})")) + (r.Rule.HoldS > 0 ? $", giữ {N(r.Rule.HoldS)} s" : "");
            if (r.Rule.Action == RuleAction.Ng) { r.Done = true; Ng.Add(at + string.Join(" và ", r.Rule.When.Select(c => c.Signal)) + " ngoài mức đặt"); Notes.Add("NG — " + why); continue; }
            if (r.Rule.Action == RuleAction.Warn) { r.Done = true; Notes.Add("cảnh báo — " + why); continue; }
            return (r.Rule, why + (r.Backup ? " (PC cắt dự phòng)" : ""));
        }
        return null;
    }
}

/// <summary>Kiểm cấu hình quy trình trước khi lưu và trước khi chạy.</summary>
public static class FlowCheck
{
    /// <summary>Lỗi khai báo điều kiện theo tín hiệu ("" = hợp lệ). Không cần DBC.</summary>
    public static string RuleProblem(TestFlow f)
    {
        for (int i = 0; i < f.Steps.Count; i++)
        {
            var s = f.Steps[i]; string at = $"bước {i + 1} '{s.Name}': "; var rs = s.Rules ?? new();
            if (rs.Count > 0 && s.Mode == StepMode.Loop) return at + "bước lặp không dùng được điều kiện theo tín hiệu";
            if (rs.Count > 20) return at + "tối đa 20 điều kiện";
            string? Jump(int to) => to < 1 || to > f.Steps.Count || to == i + 1 ? at + $"nhảy tới bước {to} không hợp lệ" : null;
            foreach (var c in s.Cutoffs) if (c.Action == CutoffAction.JumpTo && Jump(c.JumpTo) is { } j0) return j0;
            foreach (var r in rs)
            {
                if (r.When.Count is < 1 or > 4) return at + "một điều kiện phải có 1 đến 4 tín hiệu";
                if (!double.IsFinite(r.HoldS) || r.HoldS < 0 || r.HoldS > 600) return at + "thời gian giữ phải từ 0 đến 600 giây";
                if (r.Action == RuleAction.JumpTo && Jump(r.JumpTo) is { } j1) return j1;
                foreach (var c in r.When)
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(c.Signal ?? "", @"^\w{1,80}$")) return at + "điều kiện thiếu tên tín hiệu";
                    if (!double.IsFinite(c.Value) || !double.IsFinite(c.Value2)) return at + $"giá trị của '{c.Signal}' không hợp lệ";
                    if (c.Op is CondOp.In or CondOp.Out && c.Value > c.Value2) return at + $"khoảng của '{c.Signal}' bị ngược (số nhỏ phải đứng trước)";
                }
            }
        }
        return "";
    }

    /// <summary>Bước nào cũng phải có thời gian tối đa (tủ tự đếm, không phụ thuộc PC hay BMS). "" = đủ.</summary>
    public static string TimeProblem(TestFlow f)
    {
        for (int i = 0; i < f.Steps.Count; i++)
        {
            var s = f.Steps[i]; if (!s.Enabled || s.Mode == StepMode.Loop) continue;
            var t = s.Cutoffs.Where(c => c.Type == CutoffType.Time && c.Cmp == Cmp.Ge).ToList();
            if (t.Count == 0) return $"bước {i + 1} '{s.Name}' chưa có thời gian tối đa";
            if (t.Any(c => !(c.Value >= 1 && c.Value <= 36000))) return $"bước {i + 1} '{s.Name}': thời gian tối đa phải từ 1 đến 36000 giây";
        }
        return "";
    }
}

public sealed partial class RigFlowSupervisor
{
    /// <summary>Đổi một điều kiện theo tín hiệu vừa đạt thành việc phải làm. Nhảy bước dùng chung cơ chế chờ tủ xác nhận / gửi lại của Tick.</summary>
    public (Act act, int toStep, string why) Apply(StepRule? r, string why, int cabStep, long now)
    {
        if (r == null) return (Act.Fault, 0, why);
        if (r.Action == RuleAction.Fail) return (Act.Fault, 0, why + " -> FAIL, dừng");
        if (r.Action == RuleAction.Stop || (r.Action == RuleAction.Next && cabStep == _steps.Count)) return (Act.Finish, 0, why + " -> hết quy trình");
        int to = r.Action == RuleAction.JumpTo ? r.JumpTo : cabStep + 1;
        if (to < 1 || to > _steps.Count || to == cabStep) return (Act.Fault, 0, why + $" nhưng bước đích {to} không hợp lệ");
        _pendTo = to; _tries = 1; _pendAt = now; return (Act.Jump, to, why + $" -> nhảy bước {to}");
    }
}
