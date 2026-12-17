// Flow.cs — Mô hình quy trình test + executive mỗi kênh (P3 flow engine). CLEAN-ROOM Red-Blue.
// Recipe = chuỗi bước CC/CV/CP/CR/REST + LOOP; mỗi bước có điều kiện CẮT (cutoff) → chuyển/nhảy/dừng.
// FlowRunner: FSM mỗi kênh, đánh giá cutoff theo đo realtime (V/I/T/thời gian/dung lượng/SOC/cell).
//   Dùng 2 cách: (a) dry-run/sim trên PC; (b) theo dõi tiến trình khi TỦ chạy (map StepId từ 0x1001).
// Nạp lệnh bước xuống tủ (0x0202) = lớp GHI riêng (chờ DeepSeek R03 đuôi disasm) — KHÔNG ở file này.
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RbCabinetHost;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StepMode { Rest, CC, CV, CP, CR, CCCV, Loop, Pulse, Dcir, PackCccv, Cpcv }   // P1: thêm Pulse/DCIR/Pack CC-CV/CP-CV

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CutoffType { Time, Voltage, Current, Capacity, Soc, Temp, CellVMax, CellVMin,
                         Energy, Power, DeltaVNeg, Dcir }   // P1: năng lượng/công suất/−ΔV/nội trở

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Cmp { Ge, Le }

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CutoffAction { Next, Stop, JumpTo }

/// <summary>Đo lường cho đánh giá cutoff (từ 0x1001 + BMS). StepMs = thời gian trong bước hiện tại.</summary>
public struct StepMeas
{
    public double V, I, T, CapacityAh, Soc, CellVMax, CellVMin;
    public double EnergyWh, DvNeg, Dcir;   // P1: năng lượng tích luỹ (Wh), −ΔV (V tụt khỏi đỉnh), nội trở (mΩ)
    public long StepMs;
}

public sealed class Cutoff
{
    public CutoffType Type { get; set; }
    public Cmp Cmp { get; set; } = Cmp.Ge;
    public double Value { get; set; }
    public CutoffAction Action { get; set; } = CutoffAction.Next;
    public int JumpTo { get; set; }           // chỉ dùng khi Action=JumpTo
    public int SignalKey { get; set; }        // cắt theo tín hiệu BMS (Soc): khoá tín hiệu trong bảng DBC của tủ; 0 = RB tự cắt trên PC

    public bool Met(in StepMeas m)
    {
        double x = Type switch
        {
            CutoffType.Time => m.StepMs / 1000.0,
            CutoffType.Voltage => m.V,
            CutoffType.Current => Math.Abs(m.I),
            CutoffType.Capacity => m.CapacityAh,
            CutoffType.Soc => m.Soc,
            CutoffType.Temp => m.T,
            CutoffType.CellVMax => m.CellVMax,
            CutoffType.CellVMin => m.CellVMin,
            CutoffType.Energy => m.EnergyWh,
            CutoffType.Power => Math.Abs(m.V * m.I),
            CutoffType.DeltaVNeg => m.DvNeg,          // V tụt khỏi đỉnh (dương) — cắt sạc khi ≥ ngưỡng
            CutoffType.Dcir => m.Dcir,
            _ => 0,
        };
        return Cmp == Cmp.Ge ? x >= Value : x <= Value;
    }
}

/// <summary>Điều kiện "ngoài khoảng thì FAIL, dừng": Signal = Current/Voltage/Soc/Temp/CellVMax/CellVMin hoặc tên tín hiệu BMS trong DBC. Chỉ PC xét, không gửi xuống tủ.</summary>
public sealed class RangeRule { public string Signal { get; set; } = ""; public double Min { get; set; } public double Max { get; set; } }

public sealed class TestStep
{
    public string Name { get; set; } = "";
    public bool Enabled { get; set; } = true;   // on/off từng bước (VinFast yc #3) — bước tắt bị bỏ qua khi chạy
    public StepMode Mode { get; set; }
    public double Current { get; set; }        // A (CC/CCCV) — dương=sạc, âm=xả
    public double Voltage { get; set; }        // V (CV/CCCV)
    public double Power { get; set; }          // W (CP) / Ω (CR)
    public List<Cutoff> Cutoffs { get; set; } = new();
    // LOOP: lặp từ LoopStart (1-based) về bước này, Count lần.
    public int LoopStart { get; set; }
    public int LoopCount { get; set; }
    // Lựa chọn theo bước (VinFast 16/12/2026) — danh mục khoá ở StepOpt. Không khai = hành vi cũ.
    public List<string>? Measure { get; set; }      // nhóm số liệu được TÍCH đưa vào báo cáo của bước (null = tất cả)
    public List<string>? StopOn { get; set; }       // mục vượt giới hạn hồ sơ thì TỰ DỪNG (null/rỗng = chỉ ghi Không đạt)
    public bool LimitByBms { get; set; }            // hạ dòng bước xuống mức BMS cho phép lúc bắt đầu (chỉ hạ)
    public int LogMs { get; set; }                  // chu kỳ ghi số liệu của PC trong bước, ms (0 = mặc định 2000)
    public List<RangeRule>? Ranges { get; set; }    // tín hiệu phải nằm trong khoảng suốt bước; ngoài khoảng thì FAIL và dừng (VinFast yc #4)
    /// <summary>Điều kiện theo tín hiệu bất kỳ (xem StepRules.cs). PC xét, không gửi xuống tủ.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public List<StepRule>? Rules { get; set; }
    public double SettleMvPerMin { get; set; }      // bước nghỉ: kết thúc sớm khi điện áp pack trôi dưới ngưỡng này (0 = tắt)
}

public sealed class TestFlow
{
    public string Name { get; set; } = "";
    public List<TestStep> Steps { get; set; } = new();
    /// <summary>Ô tích theo giai đoạn ngoài các bước: "before"/"after" -> nhóm số liệu; "hvOn"/"powerOff" -> có mặt (danh sách bất kỳ) = đưa vào báo cáo, danh sách rỗng = bỏ. Thiếu khoá = tất cả.</summary>
    public Dictionary<string, List<string>>? Phases { get; set; }

    private static readonly JsonSerializerOptions Opt = new()
    { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
    public static TestFlow Parse(string json) => JsonSerializer.Deserialize<TestFlow>(json, Opt) ?? new();
    public static TestFlow Load(string path) => Parse(File.ReadAllText(path));

    /// <summary>Ghi chú của lần LoadActive gần nhất ("" nếu không bước nào tắt) — để in ra nhật ký lần chạy.</summary>
    [System.Text.Json.Serialization.JsonIgnore] public string ActiveNote { get; private set; } = "";
    /// <summary>Đọc quy trình để NẠP XUỐNG TỦ: bước đã tắt (Enabled=false) bị loại hẳn, tủ không nhận và không chạy bước đó.
    /// Ném InvalidDataException nếu không loại an toàn được (mọi bước đều tắt, hoặc có bước lặp/JumpTo nên số thứ tự bước sẽ lệch).
    /// Nếu bước cuối còn lại có điều kiện cắt "Next" (bước sau nó đã tắt) thì đổi thành "Stop": hết bước = dừng.</summary>
    public static TestFlow LoadActive(string path)
    {
        var f = Load(path);
        var off = f.Steps.Where(s => !s.Enabled).Select(s => s.Name).ToList();
        if (off.Count == 0) return f;
        if (f.Steps.Any(s => s.Mode == StepMode.Loop || s.Cutoffs.Any(c => c.Action == CutoffAction.JumpTo) || (s.Rules?.Any(r => r.Action == RuleAction.JumpTo) ?? false)))
            throw new InvalidDataException("quy trình có bước đang TẮT cùng với bước lặp/JumpTo — số thứ tự bước sẽ lệch; bật lại bước hoặc bỏ lặp/JumpTo");
        f.Steps.RemoveAll(s => !s.Enabled);
        if (f.Steps.Count == 0) throw new InvalidDataException("mọi bước của quy trình đều đang TẮT");
        int fixedN = 0;
        foreach (var c in f.Steps[^1].Cutoffs) if (c.Action == CutoffAction.Next) { c.Action = CutoffAction.Stop; fixedN++; }
        f.ActiveNote = $"bỏ {off.Count} bước đang tắt ({string.Join(", ", off)}), còn {f.Steps.Count} bước" + (fixedN > 0 ? "; bước cuối: 'sang bước kế' đổi thành 'dừng'" : "");
        return f;
    }
}

public enum FlowState { Idle, Running, Complete, Stopped, Error }

/// <summary>Executive 1 kênh: chạy flow, đánh giá cutoff theo đo realtime, chuyển/nhảy/lặp bước.</summary>
public sealed class FlowRunner
{
    private readonly TestFlow _flow;
    private int _cur = -1;
    private long _stepStart, _runStart;
    private readonly double _maxStepSec, _maxTotalSec;   // C2: trần an toàn (0 = tắt)
    private readonly Dictionary<int, int> _loopLeft = new();
    private StepRuleEngine? _rules;   // điều kiện theo tín hiệu: ở chạy thử nhanh chỉ xét được số đo chung, tín hiệu riêng của BMS thì bỏ qua

    public FlowState State { get; private set; } = FlowState.Idle;
    public int StepIndex => _cur;
    public int StepCount => _flow.Steps.Count;
    public TestStep? Current => _cur >= 0 && _cur < _flow.Steps.Count ? _flow.Steps[_cur] : null;
    public string Note { get; private set; } = "chưa bắt đầu";

    /// <summary>maxStepSeconds/maxTotalSeconds: trần an toàn C2 — bước/tổng vượt ngưỡng -> Error (0 = tắt).
    /// Chặn 1 bước thiếu cutoff (hoặc cutoff không bao giờ đạt) sạc vô hạn.</summary>
    public FlowRunner(TestFlow flow, double maxStepSeconds = 0, double maxTotalSeconds = 0)
    { _flow = flow; _maxStepSec = maxStepSeconds; _maxTotalSec = maxTotalSeconds; }

    public void Start(long nowMs)
    {
        _cur = FirstEnabled(0); _stepStart = nowMs; _runStart = nowMs; _loopLeft.Clear();
        State = _cur >= 0 ? FlowState.Running : FlowState.Complete;
        EnterStep();
    }
    public void Stop(string why) { State = FlowState.Stopped; Note = "STOP: " + why; }

    /// <summary>Tiến đánh giá 1 nhịp. nowMs = đồng hồ. Trả State.</summary>
    public FlowState Tick(StepMeas m, long nowMs)
    {
        if (State != FlowState.Running) return State;
        m.StepMs = nowMs - _stepStart;
        // C2: trần an toàn — chặn chạy vô hạn khi bước thiếu cutoff / cutoff không đạt.
        if (_maxTotalSec > 0 && (nowMs - _runStart) / 1000.0 > _maxTotalSec)
        { State = FlowState.Error; Note = $"VƯỢT tổng {_maxTotalSec:F0}s — DỪNG an toàn"; return State; }
        var s = _flow.Steps[_cur];
        if (s.Mode == StepMode.Loop) { HandleLoop(s, nowMs); return State; }
        if (_maxStepSec > 0 && m.StepMs / 1000.0 > _maxStepSec)
        { State = FlowState.Error; Note = $"bước {_cur + 1} '{s.Name}' VƯỢT {_maxStepSec:F0}s (cutoff không đạt) — DỪNG an toàn"; return State; }
        foreach (var c in s.Cutoffs)
        {
            if (!c.Met(m)) continue;
            switch (c.Action)
            {
                case CutoffAction.Stop: State = FlowState.Complete; Note = $"bước {_cur + 1} '{s.Name}' cắt → hoàn tất"; return State;
                case CutoffAction.JumpTo: Goto(c.JumpTo - 1, nowMs); return State;
                default: Advance(nowMs); return State;
            }
        }
        if (s.Rules is { Count: > 0 } && (_rules ??= new StepRuleEngine(_flow.Steps, ignoreLost: true)).Check(nowMs, _cur + 1, k => RuleGet(m, k)) is { rule: { } ru } hit)
        {
            if (ru.Action == RuleAction.Fail) { State = FlowState.Error; Note = hit.why + " → FAIL"; }
            else if (ru.Action == RuleAction.Stop) { State = FlowState.Complete; Note = hit.why + " → hoàn tất"; }
            else if (ru.Action == RuleAction.JumpTo) Goto(ru.JumpTo - 1, nowMs);
            else Advance(nowMs);
        }
        return State;
    }

    private static double RuleGet(in StepMeas m, string src) => src switch
    {
        "@stepS" => m.StepMs / 1000.0, "@soc" => m.Soc, "@v" or "@cabV" => m.V, "@iabs" or "@cabI" => Math.Abs(m.I), "@cabP" => Math.Abs(m.V * m.I), "T:CellTMax" => m.T, "@stepAh" => m.CapacityAh,
        _ => double.NaN,
    };

    /// <summary>Setpoint tủ cần áp cho bước hiện tại (để nạp 0x0202 / hiển thị).</summary>
    public (StepMode mode, double value) Setpoint()
    {
        var s = Current;
        return s?.Mode switch
        {
            StepMode.CC or StepMode.CCCV or StepMode.Pulse or StepMode.Dcir or StepMode.PackCccv => (s.Mode, s.Current),
            StepMode.CV or StepMode.Cpcv => (s.Mode, s.Voltage),
            StepMode.CP => (s.Mode, s.Power),
            _ => (s?.Mode ?? StepMode.Rest, 0),
        };
    }

    private void HandleLoop(TestStep s, long now)
    {
        if (!_loopLeft.ContainsKey(_cur)) _loopLeft[_cur] = s.LoopCount;
        if (_loopLeft[_cur] > 0) { _loopLeft[_cur]--; Goto(s.LoopStart - 1, now); }
        else { _loopLeft.Remove(_cur); Advance(now); }
    }
    private void Advance(long now)
    { int nxt = FirstEnabled(_cur + 1); if (nxt < 0) { State = FlowState.Complete; Note = "hết bước → hoàn tất"; } else Goto(nxt, now); }
    private void Goto(int idx, long now) { _cur = Math.Clamp(idx, 0, _flow.Steps.Count - 1); if (!_flow.Steps[_cur].Enabled) _cur = FirstEnabled(_cur); if (_cur < 0) { State = FlowState.Complete; Note = "hết bước → hoàn tất"; return; } _stepStart = now; EnterStep(); }
    private int FirstEnabled(int from) { for (int i = from; i < _flow.Steps.Count; i++) if (_flow.Steps[i].Enabled) return i; return -1; }
    private void EnterStep() { var s = Current; if (s != null) Note = $"bước {_cur + 1}/{_flow.Steps.Count} '{s.Name}' {s.Mode}"; }
}
