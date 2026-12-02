// SafetyGuard.cs — Cổng AN TOÀN cho mọi lệnh-GHI tới tủ (P1). CLEAN-ROOM Red-Blue.
// FAIL-SAFE: mặc định CHẶN. Lệnh năng lượng/relay/Start chỉ qua khi ĐỦ cả 3:
//   (1) ĐÃ ARM chủ động (người vận hành bật rig), (2) E-STOP còn tín hiệu (COM5),
//   (3) không có interlock nào trip. Mất tín hiệu E-STOP = TRIP chốt (phải ack mới reset).
// Trên PC clone (không có E-STOP COM5) guard CHẶN hết — đúng thiết kế, KHÔNG được bỏ qua.
namespace RbCabinetHost;

/// <summary>Nguồn tín hiệu E-STOP (COM5). Mock cho test; thật = SerialEstop.</summary>
public interface IEstopSource
{
    /// <summary>TRUE khi mạch E-STOP đóng (an toàn). Fail-safe: lỗi đọc -> FALSE.</summary>
    bool EstopOk { get; }
    /// <summary>Tên/nguồn (để log).</summary>
    string Name { get; }
}

public enum SafetyState { Disarmed = 0, Armed = 1, Tripped = 2 }

/// <summary>Ném khi lệnh-ghi bị SAFETY chặn.</summary>
public sealed class SafetyBlockedException(string why) : Exception(why);

/// <summary>Cổng an toàn trung tâm — mọi driver GHI phải gọi RequireWrite() trước khi phát.</summary>
public sealed class SafetyGuard
{
    private readonly IEstopSource _estop;
    private readonly List<Func<(bool ok, string name)>> _interlocks = new();
    private SafetyState _state = SafetyState.Disarmed;
    private string _lastReason = "chưa ARM";
    private readonly object _lock = new();

    public SafetyGuard(IEstopSource estop) => _estop = estop;

    public SafetyState State { get { lock (_lock) { Refresh(); return _state; } } }
    public string LastReason { get { lock (_lock) { return _lastReason; } } }

    /// <summary>Thêm interlock phụ (vd nhiệt-ẩm Dwst5, cửa rig…). Trả (ok, tên).</summary>
    public void AddInterlock(Func<(bool, string)> chk) { lock (_lock) _interlocks.Add(chk); }

    /// <summary>Người vận hành ARM rig. Chỉ thành công nếu E-STOP ok + interlock ok.</summary>
    public bool Arm()
    {
        lock (_lock)
        {
            if (_state == SafetyState.Tripped) { _lastReason = "đang TRIP — phải Reset trước"; return false; }
            if (!EstopLive(out var r)) { _state = SafetyState.Tripped; _lastReason = r; return false; }
            _state = SafetyState.Armed; _lastReason = "ARMED";
            return true;
        }
    }

    /// <summary>Hạ ARM (dừng chủ động, không phải sự cố).</summary>
    public void Disarm() { lock (_lock) { if (_state != SafetyState.Tripped) { _state = SafetyState.Disarmed; _lastReason = "DISARMED"; } } }

    /// <summary>Ack + reset sau TRIP (chỉ khi E-STOP đã phục hồi). Trả về còn TRIP hay không.</summary>
    public bool Reset()
    {
        lock (_lock)
        {
            if (!EstopLive(out var r)) { _lastReason = r; return false; }
            _state = SafetyState.Disarmed; _lastReason = "reset OK (DISARMED)";
            return true;
        }
    }

    /// <summary>TRUE nếu lệnh-ghi được phép NGAY BÂY GIỜ (không ném).</summary>
    public bool WriteAllowed() { lock (_lock) { Refresh(); return _state == SafetyState.Armed; } }

    /// <summary>GỌI TRƯỚC mọi lệnh-ghi. Ném SafetyBlockedException nếu không an toàn.</summary>
    public void RequireWrite(string op)
    {
        lock (_lock)
        {
            Refresh();
            if (_state != SafetyState.Armed)
                throw new SafetyBlockedException($"CHẶN '{op}': {_lastReason} (state={_state})");
        }
    }

    // ---- nội bộ ----
    private void Refresh()
    {
        if (_state == SafetyState.Tripped) return;          // TRIP chốt tới khi Reset
        if (_state == SafetyState.Armed && !EstopLive(out var r)) { _state = SafetyState.Tripped; _lastReason = r; }
    }

    private bool EstopLive(out string reason)
    {
        bool e; try { e = _estop.EstopOk; } catch { e = false; }   // lỗi đọc = coi như MẤT (fail-safe)
        if (!e) { reason = $"E-STOP MẤT tín hiệu ({_estop.Name})"; return false; }
        foreach (var chk in _interlocks)
        {
            bool ok; string nm; try { (ok, nm) = chk(); } catch { ok = false; nm = "interlock lỗi"; }
            if (!ok) { reason = $"interlock chặn: {nm}"; return false; }
        }
        reason = "ok"; return true;
    }
}

/// <summary>Mock E-STOP cho test/dev (đặt tay). KHÔNG dùng chạy thật.</summary>
public sealed class MockEstop : IEstopSource
{
    public bool EstopOk { get; set; }
    public string Name => "MOCK";
    public MockEstop(bool ok = false) => EstopOk = ok;
}
