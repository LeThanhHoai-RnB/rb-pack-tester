// Ops.cs — Vận hành nâng cao: watchdog + interlock matrix (E2) + multi-channel scheduler (E3).
// CLEAN-ROOM Red-Blue. Gắn vào SafetyGuard (interlock) để chặn lệnh-ghi khi liên động/treo.
namespace RbCabinetHost;

/// <summary>E2: watchdog — không được Feed trong timeout -> coi như treo (fail-safe).</summary>
public sealed class Watchdog
{
    private readonly long _timeoutMs;
    private long _last;
    public Watchdog(long timeoutMs, long nowMs = 0) { _timeoutMs = timeoutMs; _last = nowMs; }
    public void Feed(long nowMs) => _last = nowMs;
    public bool Ok(long nowMs) => nowMs - _last <= _timeoutMs;
}

/// <summary>E2: bảng liên động — tập điều kiện bool phải ĐÚNG hết. Gắn vào SafetyGuard.AddInterlock.</summary>
public sealed class InterlockMatrix
{
    private readonly Dictionary<string, bool> _state = new();
    public void Set(string name, bool ok) => _state[name] = ok;
    public (bool ok, List<string> failing) Check()
    { var f = _state.Where(kv => !kv.Value).Select(kv => kv.Key).ToList(); return (f.Count == 0, f); }
    /// <summary>Đăng ký làm interlock của guard.</summary>
    public void AttachTo(SafetyGuard g) => g.AddInterlock(() => { var (ok, f) = Check(); return (ok, "interlock: " + string.Join(",", f)); });
}

public enum ChanState { Idle, Running, Done, Error }
public sealed class ChannelSlot { public int Channel; public ChanState State = ChanState.Idle; public FlowRunner? Runner; public string? Model; }

/// <summary>E3: điều phối N kênh chạy song song + hàng đợi. Dispatch gán run vào kênh rảnh.</summary>
public sealed class ChannelScheduler
{
    private readonly List<ChannelSlot> _slots;
    private readonly Queue<(TestFlow flow, string model)> _queue = new();
    public ChannelScheduler(int channels) =>
        _slots = Enumerable.Range(1, channels).Select(c => new ChannelSlot { Channel = c }).ToList();

    public void Enqueue(TestFlow flow, string model) => _queue.Enqueue((flow, model));
    public int QueueLen => _queue.Count;
    public int IdleCount => _slots.Count(s => s.State == ChanState.Idle);
    public int RunningCount => _slots.Count(s => s.State == ChanState.Running);
    public IReadOnlyList<ChannelSlot> Slots => _slots;

    /// <summary>Gán run từ hàng đợi vào các kênh rảnh. Trả số run vừa khởi động.</summary>
    public int Dispatch(long nowMs)
    {
        int n = 0;
        foreach (var s in _slots)
        {
            if (s.State != ChanState.Idle || _queue.Count == 0) continue;
            var (flow, model) = _queue.Dequeue();
            s.Runner = new FlowRunner(flow); s.Runner.Start(nowMs); s.Model = model; s.State = ChanState.Running; n++;
        }
        return n;
    }

    /// <summary>Tiến 1 kênh với đo lường. Chuyển Done/Error khi flow kết thúc.</summary>
    public void Tick(int channel, StepMeas m, long nowMs)
    {
        var s = _slots.FirstOrDefault(x => x.Channel == channel);
        if (s?.Runner == null || s.State != ChanState.Running) return;
        var st = s.Runner.Tick(m, nowMs);
        if (st != FlowState.Running) s.State = st == FlowState.Complete ? ChanState.Done : ChanState.Error;
    }
    public void Reset(int channel) { var s = _slots.FirstOrDefault(x => x.Channel == channel); if (s != null) { s.State = ChanState.Idle; s.Runner = null; } }
}
