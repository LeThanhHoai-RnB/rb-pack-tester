// CanetPump.cs — Bơm khung BMS qua ZLG CANET theo nhịp (P1). CLEAN-ROOM Red-Blue.
// Mục tiêu nghiệm thu P1: bơm các ID BMS đúng chu kỳ -> ĐÁNH THỨC BMS -> 0x1004 thoát -1 (có pack).
// CLEAN-ROOM: KHÔNG nhúng DBC khách. Payload mỗi ID do lớp trên nạp (từ DBC khách lúc chạy),
//   CanetPump chỉ lo LỊCH + nhịp + cổng. Mọi Send qua SafetyGuard (fail-safe).
// Lịch thuần tính (đồng hồ truyền vào) -> test offline không cần HW/thời gian thực.
namespace RbCabinetHost;

public sealed class CanFrameSpec
{
    public uint Id;
    public int PeriodMs;
    public Func<byte[]> Payload = () => new byte[8];   // nạp từ DBC khách lúc chạy (không nhúng)
    public long NextDueMs;
}

public sealed class CanetPump
{
    private readonly ICanPort _can;
    private readonly SafetyGuard _guard;
    private readonly List<CanFrameSpec> _specs = new();

    public CanetPump(ICanPort can, SafetyGuard guard) { _can = can; _guard = guard; }

    /// <summary>Đăng ký 1 ID bơm tuần hoàn. periodMs>0.</summary>
    public void Add(uint id, int periodMs, Func<byte[]> payload)
    {
        if (periodMs <= 0) throw new ArgumentOutOfRangeException(nameof(periodMs));
        _specs.Add(new CanFrameSpec { Id = id, PeriodMs = periodMs, Payload = payload, NextDueMs = 0 });
    }

    public int IdCount => _specs.Count;

    /// <summary>Gọi định kỳ với đồng hồ (ms). Bơm các ID tới hạn. QUA guard: không ARM -> không bơm.</summary>
    /// <returns>Số khung đã phát lần này.</returns>
    public int Tick(long nowMs)
    {
        if (!_guard.WriteAllowed()) return 0;         // fail-safe: chưa an toàn thì im lặng
        int sent = 0;
        foreach (var s in _specs)
        {
            if (nowMs < s.NextDueMs) continue;
            _guard.RequireWrite($"CAN 0x{s.Id:X}");    // chặt: đổi trạng thái giữa chừng vẫn an toàn
            byte[] d; try { d = s.Payload() ?? Array.Empty<byte>(); } catch { continue; }
            _can.Send(s.Id, d, s.Id > 0x7FF);          // ID ≤0x7FF = standard 11-bit; >0x7FF = extended 29-bit

            s.NextDueMs = nowMs + s.PeriodMs;
            sent++;
        }
        return sent;
    }

    /// <summary>Hạ lịch (dừng bơm) — đặt lại hạn phát.</summary>
    public void Reset() { foreach (var s in _specs) s.NextDueMs = 0; }
}
