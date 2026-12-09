// RigChargeHw.cs — Tài nguyên DÙNG CHUNG cho chuỗi sạc/HV chạy NHIỀU kênh trong MỘT tiến trình. CLEAN-ROOM Red-Blue.
// Lý do một-tiến-trình: driver DAQNavi độc quyền card PCI-1734 theo tiến trình (tiến trình 2 báo "device not available").
// Bậc 2 (sạc/HV song song): mỗi kênh một luồng chạy RigCharge.RunHw với tài nguyên TIÊM VÀO (card, E-STOP/guard,
//   writer tủ, realtime theo kênh, Victor theo nhóm) thay vì tự mở. Đường subprocess cũ (shared=null) KHÔNG đổi.
// MỌI lệnh năng lượng vẫn qua SafetyGuard; E-STOP dừng CẢ các kênh (guard dùng chung). Dọn theo kênh = ZeroChannel.
namespace RbCabinetHost;

/// <summary>Số đo realtime của tủ cho MỘT kênh + mốc cập nhật (đồng hồ của luồng kênh). Thay cho cặp biến rt/rtAt cục bộ
/// để cùng một thân vòng lặp dùng được cho cả đường tự-nghe-UDP (subprocess) lẫn đường lấy realtime dùng chung (in-process).</summary>
public sealed class RtView { public ChannelRt? Rt; public long At = -1; }

/// <summary>Tham số RIÊNG của từng kênh cho một lần chạy sạc/HV. Đường subprocess đọc từ tham số dòng lệnh (static);
/// đường in-process (nhiều kênh) truyền ctx riêng cho mỗi luồng để KHÔNG dùng chung static (tránh kênh này đè kênh kia).</summary>
public sealed class ChargeCtx
{
    public int Channel = 1; public string Stage = "charge"; public string Ip = "192.168.1.20";
    public RigProfile Prof = null!; public Dbc Dbc = null!; public StartConfig Cfg = null!; public RigLimits Lim = null!;
    public bool NoCrash; public long HoldMs = 10000; public string? VictorArg;
    public (uint id, int idx, byte mask, long ms, long delay)? InsReq;
    public double MaxAh; public int CellCount; public bool CanLog; public long DcIgnore;
    public RigFlowSupervisor? Sup;
    public string? HisDir, HisId; public string HisModel = "", HisBar = "";
}

/// <summary>Bọc một ISxWriter để NHIỀU luồng kênh dùng chung một kết nối tủ (10001) an toàn: khoá quanh Send/Poll
/// (đọc socket + bảng trả lời của SxTcpWriter không an toàn đa luồng). sn là bộ đếm chung nên (cmd,sn) không đụng nhau giữa kênh.</summary>
public sealed class LockedSxWriter : ISxWriter
{
    private readonly ISxWriter _w; private readonly object _lk;
    public LockedSxWriter(ISxWriter w, object lk) { _w = w; _lk = lk; }
    public string Name => _w.Name;
    public byte Send(ushort cmd, byte[] payload) { lock (_lk) return _w.Send(cmd, payload); }
    public SxAck? Poll(ushort cmd, byte sn) { lock (_lk) return _w.Poll(cmd, sn); }
}

#if RB_DAQNAVI && RB_SERIAL
/// <summary>Tài nguyên DÙNG CHUNG cho mọi kênh trong một tiến trình: E-STOP/guard, card PCI-1734, kết nối tủ (writer),
/// realtime theo kênh, Victor theo nhóm. Do ChargeManager sở hữu; mỗi luồng kênh nhận tham chiếu (không tự mở, không tự dọn chung).</summary>
public sealed class RigShared
{
    public SafetyGuard Guard = null!;          // một E-STOP COM5 + một guard, đã ARM; E-STOP mất -> mọi kênh dừng
    public Pci1734Daq Dio = null!;             // một card; mỗi kênh một port (ZeroChannel) — KHÔNG AllZero giữa chừng
    public Pci1734Do Pci = null!;              // lớp relay qua guard (ghi bit có khoá trong Pci1734Daq)
    public ISxWriter CabWriter = null!;        // kết nối tủ 10001 dùng chung (LockedSxWriter), cabinet là server nên nhiều lệnh theo kênh OK
    public bool CabOk;                         // tủ đã nối + có realtime
    public Func<int, ChannelRt?> RtOf = null!; // realtime mới nhất của một kênh (demux từ MỘT bộ nghe UDP 10000)
    public VictorScpi? VictorA, VictorB;       // .3 (kênh 1,2) / .4 (kênh 3,4); mỗi kênh một SOURce, chia sẻ một kết nối có khoá
    public readonly object VicLockA = new(), VicLockB = new();
    /// <summary>Victor + khoá cho một kênh (kênh 1,2 -> A; 3,4 -> B). null nếu nhóm chưa mở.</summary>
    public (VictorScpi? v, object lk) VictorFor(int ch) => ch <= 2 ? (VictorA, VicLockA) : (VictorB, VicLockB);
}
#endif
