// StartOrchestrator.cs — FSM chuỗi Start (lớp GHI, P2). CLEAN-ROOM Red-Blue.
// Trình tự VF3 đã khảo sát (A9-luong-start-E52 + bms-sim-spec): mở relay → map DBC → BMS+ → chờ 1,5s → KL15
//   → bơm BMS (vượt E52) → chờ BMS online + HVIL/Sys_STS → cách điện → C1 → HvReq → chờ HV ON → so OCV → FileStart.
// MỌI lệnh-ghi qua SafetyGuard. E-STOP trip bất kỳ lúc nào → ABORT: tắt DO TRỰC TIẾP (OFF luôn an toàn) + dừng bơm.
// CHỈ chạy trên RIG có E-STOP. Khung UNKNOWN (0x0105/0x0401…) chưa nối vào đây — xem SxWrite/ghi chú.
namespace RbCabinetHost;

/// <summary>Phản hồi tủ (từ realtime 0x1001/0x1004 + BMS). Mock cho test; thật = bóc realtime.</summary>
public interface ICabinetFeedback
{
    bool BmsOnline { get; }   // 0x1004 thoát -1
    bool HvilOk { get; }      // HVIL = 0
    int SysSts { get; }       // BMS_Sys_STS (≥1 = sẵn sàng)
    int HvSts { get; }        // trạng thái HV của BMS: CHỉ 2 = HV On (BMS_HVOnOff_STS: 0 off, 1 precharge, 2 on, 3 = đóng HV THẤT BẠI)
    double PackVolt { get; }  // OCV để so cửa sổ
    double InsulationKohm { get; } // điện trở cách điện đo được (kΩ); <0 = chưa đo
}

public enum StartPhase
{
    Idle, RelaysOpen, DbcMapped, BmsPowered, Kl15On, BmsWaking, BmsOnline,
    Insulation, ResistorDischarge, PrechargeC1, HvRequested, HvOn, OcvChecked, Started, Running,
    Aborted, Stopped, Error,
    StopHvOff, StopKl15Off,      // dừng êm có trình tự (scheme VF3 bước 12–15)
}

public sealed class StartConfig
{
    public int Channel = 1;
    public string StepGuid = "", HistoryDb = "", BarCode = "";
    public byte[] CanMap = Array.Empty<byte>();     // map kênh→bus CAN (0x0106)
    public double OcvLow = 356, OcvHigh = 380;       // cửa sổ OCV (VF3 LFP)
    public double InsulationMinKohm = 50;            // ngưỡng cách điện (VinFast ≥50kΩ)
    public long BmsPowerSettleMs = 1500;             // BMS+ → KL15
    /// <summary>Trình tự kiểu scheme gốc: KHÔNG phát rest-bus cho tới khi đọc xong cách điện (BMS tự đo khi chưa có khung VCU); đạt ngưỡng rồi mới phát rest-bus và chờ RestBusSettleMs trước khi đi tiếp.</summary>
    public bool RestBusAfterInsulation; public long RestBusSettleMs = 15000;
    public long InsulationSettleMs;                  // thời gian chờ BMS đo cách điện sau khi thức, trước khi xét ngưỡng (giá trị đầu của BMS là số mặc định, chưa phải số đo); 0 = xét ngay
    public long OcvSettleMs;                         // thời gian cho điện áp đo vào cửa sổ OCV sau khi HV ON (realtime của tủ trễ 1–2 s); 0 = xét ngay
    public long PhaseTimeoutMs = 10000;              // H1: timeout mỗi phase CHỜ (0 = tắt). Quá hạn -> Abort.
    public long StopStepTimeoutMs = 5000;            // dừng êm: hạn chờ mỗi bước (HV tắt / BMS ngủ); quá hạn vẫn cắt tiếp (fail-safe)
    public long Kl15OffHoldMs = 0;                   // sau khi mở KL15: giữ BMS+ ít nhất chừng này rồi mới cắt (VinFast: 10–15 s để BMS lưu SOC); 0 = cắt ngay khi BMS ngủ
    public int SleepSysSts = 6;                      // scheme VF3 bước 15: Sys_STS = 6 trước khi cắt BMS+
    public long R1PulseMs = 1000;                    // scheme VF3 bước 6: R1 đóng rồi mở (xả tụ) trước khi nạp C1. 0 = bỏ qua
    public List<(string msg, string sig, double val)> InsulationReqSignals = new();   // scheme VF3 bước 6: khung yêu cầu đo cách điện (0x217) — tên từ pack-profile
    public List<TestStep> Steps = new();             // A3: recipe nạp xuống tủ (0x0202) TRƯỚC FileStart
    public PackLimits? Limits;                       // A3: ngưỡng bảo vệ quy trình (0x0211) — từ hồ sơ pack
    public string DbcMd5 = "";                       // MD5 file DBC trạm (0x0211, mục mở rộng loại 3); rỗng = không gửi
    public double? RecordMs = 1000;                  // chu kỳ ghi (0x0211)
    public bool NoFileStart;                         // true = dừng ở "HV ON + OCV đạt", KHÔNG gửi lệnh nào xuống tủ (nấc thử hv)
    public long AckTimeoutMs = 60000;                // hạn chờ tủ trả lời 0x0401/0x0211/0x0202 (phần mềm gốc: 60 s)
    public long StartAckTimeoutMs = 30000;           // hạn chờ tủ trả lời 0x0301 (phần mềm gốc: 30 s)
    public List<(string msg, string sig, double val)> HvReqSignals = new();  // A4: tín hiệu VCU yêu cầu HV (tên lấy từ pack-profile — CLEAN-ROOM, không nhúng)
}

public sealed class StartOrchestrator
{
    private readonly SafetyGuard _g;
    private readonly Pci1734Do _pci;
    private readonly IDigitalOut _do;                 // tắt khẩn trực tiếp (bypass guard — OFF an toàn)
    private readonly CanetPump _pump;
    private readonly GuardedWriter _w;
    private readonly ICrashSignal? _crash;            // Victor crash-PWM (null = trạm không dùng) — H19
    private readonly StartConfig _c;
    private long _tBmsPower, _tR1, _tStop;
    private bool _insulReqOn, _r1Closed;
    private long _rbStartAt = -1;                      // mốc bắt đầu phát rest-bus khi RestBusAfterInsulation
    private long _phaseStart;                          // mốc vào phase hiện tại (cho timeout H1)
    private StartPhase _lastPhase = StartPhase.Idle;
    // Chuỗi lệnh Start gửi xuống tủ: gửi 1 lệnh -> chờ tủ trả lời retValue = 0 -> mới gửi lệnh kế.
    private List<(ushort cmd, byte[] payload, long timeoutMs)>? _seq;
    private int _seqIdx; private byte? _pendSn; private long _pendT0;
    private string? _fault;                            // lý do hỏng chuỗi Start (kết thúc ở Error sau khi cắt có trình tự)

    /// <summary>Nhật ký lệnh ghi + trả lời của tủ (để in ra phiếu thử).</summary>
    public readonly List<string> CmdLog = new();

    public StartPhase Phase { get; private set; } = StartPhase.Idle;
    public string Note { get; private set; } = "chưa bắt đầu";

    // Phase CHỜ phản hồi tủ/thiết bị — có thể kẹt vô hạn → phải có timeout (H1).
    private static bool IsWaitPhase(StartPhase p) =>
        p is StartPhase.BmsWaking or StartPhase.BmsOnline or StartPhase.Insulation or StartPhase.HvOn;

    private readonly BmsSim? _sim;                     // A4: set tín hiệu VCU (HvReq) vào khung bơm

    public StartOrchestrator(SafetyGuard g, Pci1734Do pci, IDigitalOut dout, CanetPump pump, GuardedWriter w, StartConfig c, ICrashSignal? crash = null, BmsSim? sim = null)
    { _g = g; _pci = pci; _do = dout; _pump = pump; _w = w; _c = c; _crash = crash; _sim = sim; }

    /// <summary>Tiến 1 bước nếu đủ điều kiện. nowMs = đồng hồ (cho chờ 1,5s). Trả Phase hiện tại.</summary>
    public StartPhase Advance(ICabinetFeedback fb, long nowMs)
    {
        if (Phase is StartPhase.Aborted or StartPhase.Stopped or StartPhase.Error or StartPhase.Running) return Phase;
        if (Phase != _lastPhase) { _lastPhase = Phase; _phaseStart = nowMs; }   // vào phase mới -> reset mốc
        if (!_g.WriteAllowed()) { Abort("E-STOP/guard mất an toàn"); return Phase; }
        if (Phase is StartPhase.StopHvOff or StartPhase.StopKl15Off) return AdvanceStop(fb, nowMs);
        // H1: phase CHỜ (BMS online / cách điện / HV) quá hạn -> ABORT, không giữ relay đóng mãi (giống E52 của tủ gốc).
        if (IsWaitPhase(Phase) && _c.PhaseTimeoutMs > 0 && nowMs - _phaseStart > _c.PhaseTimeoutMs + (Phase == StartPhase.Insulation ? _c.InsulationSettleMs + (_c.RestBusAfterInsulation ? _c.RestBusSettleMs : 0) : 0))
        { Abort($"timeout phase {Phase} (>{_c.PhaseTimeoutMs}ms)"); return Phase; }
        // A1: BMS cyclic keep-alive — BƠM khung đã đăng ký suốt cửa sổ wake→start (guard-gated; _pump.Reset() ở Kl15On).
        //   Pump rỗng (chưa register) -> no-op. Có specs + guard ARM -> phát khung BMS qua CANET mỗi nhịp.
        bool holdRestBus = _c.RestBusAfterInsulation && _rbStartAt < 0 && Phase is StartPhase.BmsWaking or StartPhase.BmsOnline or StartPhase.Insulation;
        if (holdRestBus) { }
        else if (Phase is StartPhase.BmsWaking or StartPhase.BmsOnline or StartPhase.Insulation
            or StartPhase.ResistorDischarge or StartPhase.PrechargeC1 or StartPhase.HvRequested or StartPhase.HvOn
            or StartPhase.OcvChecked or StartPhase.Started)
            _pump.Tick(nowMs);
        try
        {
            switch (Phase)
            {
                case StartPhase.Idle:
                    _pci.DropChannel(_c.Channel);
                    // Scheme VF3 bước 3: bật tín hiệu crash TRƯỚC khi cấp nguồn BMS (H19: đọc lại xác nhận).
                    if (_crash != null && !_crash.On()) { Set("KHÔNG xác nhận crash-PWM (Victor) — không cấp nguồn BMS [H19]", StartPhase.Error); break; }
                    Set(_crash != null ? "relay mở + crash-PWM ON (đã đọc lại)" : "relay mở (an toàn)", StartPhase.RelaysOpen); break;
                case StartPhase.RelaysOpen:
                    // 0x0106 là thao tác CẤU HÌNH riêng của phần mềm gốc, KHÔNG nằm trong chuỗi Start. Gửi bảng rỗng có thể xoá gán CAN của kênh
                    // -> KHÔNG bao giờ gửi (lệnh cấm, SxReadable.IsForbidden); luôn dùng cấu hình tủ đang giữ.
                    Set("giữ gán CAN/DBC của tủ (không gửi 0x0106)", StartPhase.DbcMapped);
                    break;
                case StartPhase.DbcMapped:
                    _pci.SetLine(_c.Channel, ChLine.BmsPower, true); _tBmsPower = nowMs; Set("BMS+ ON, chờ 1,5s", StartPhase.BmsPowered); break;
                case StartPhase.BmsPowered:
                    if (nowMs - _tBmsPower >= _c.BmsPowerSettleMs) { _pci.SetLine(_c.Channel, ChLine.Kl15, true); Set("KL15 ON", StartPhase.Kl15On); } break;
                case StartPhase.Kl15On:
                    _pump.Reset(); Set("bắt đầu bơm BMS (vượt E52)", StartPhase.BmsWaking); break;
                case StartPhase.BmsWaking:
                    if (fb.BmsOnline) Set("BMS online (0x1004 thoát -1)", StartPhase.BmsOnline); break;
                case StartPhase.BmsOnline:
                    if (fb.HvilOk && fb.SysSts >= 1) Set("HVIL=0, Sys_STS ok", StartPhase.Insulation); break;
                case StartPhase.Insulation:
                    if (!_insulReqOn) { foreach (var (mg, sg, vl) in _c.InsulationReqSignals) _sim?.Set(mg, sg, vl); _insulReqOn = true; }   // 0x217 On
                    if (_rbStartAt >= 0)
                    {   // cách điện đã đạt, rest-bus vừa bắt đầu: chờ BMS nhận khung VCU ổn định rồi mới đi tiếp
                        if (nowMs - _rbStartAt < _c.RestBusSettleMs) { Note = $"rest-bus đã phát, chờ {(nowMs - _rbStartAt) / 5000 * 5}/{_c.RestBusSettleMs / 1000} s"; break; }
                        Set("rest-bus ổn định sau khi đọc cách điện", StartPhase.ResistorDischarge); break;
                    }
                    if (fb.InsulationKohm < 0) break;   // chưa có số đo -> chờ thiết bị cách điện
                    if (nowMs - _phaseStart < _c.InsulationSettleMs)
                    {   // BMS cần thời gian đo (rơ-le HV còn mở): giá trị ngay sau khi thức là số mặc định
                        Note = $"chờ BMS đo cách điện {(nowMs - _phaseStart) / 5000 * 5}/{_c.InsulationSettleMs / 1000} s"; break;
                    }
                    if (fb.InsulationKohm >= _c.InsulationMinKohm)
                    {
                        InsulationRead = fb.InsulationKohm;
                        foreach (var (mg, sg, _) in _c.InsulationReqSignals) _sim?.Set(mg, sg, 0);                                          // 0x217 Off
                        if (_c.RestBusAfterInsulation) { _pump.Reset(); _rbStartAt = nowMs; Note = $"cách điện {fb.InsulationKohm:F0}kΩ ≥ {_c.InsulationMinKohm:F0} ĐẠT — bắt đầu phát rest-bus"; break; }
                        Set($"cách điện {fb.InsulationKohm:F0}kΩ ≥ {_c.InsulationMinKohm:F0} ĐẠT", StartPhase.ResistorDischarge);
                    }
                    else Set($"cách điện {fb.InsulationKohm:F0}kΩ < {_c.InsulationMinKohm:F0} — DỪNG", StartPhase.Error);
                    break;
                case StartPhase.ResistorDischarge:
                    // Scheme VF3 bước 6: R1 Close -> Wait -> R1 Open (xả tụ qua điện trở) trước khi đóng tụ nạp C1.
                    if (_c.R1PulseMs <= 0) { Set("bỏ qua xả R1 (R1PulseMs=0)", StartPhase.PrechargeC1); break; }
                    if (!_r1Closed) { _pci.SetLine(_c.Channel, ChLine.Relay, true); _r1Closed = true; _tR1 = nowMs; Note = "R1 đóng (xả tụ)"; break; }
                    if (nowMs - _tR1 >= _c.R1PulseMs) { _pci.SetLine(_c.Channel, ChLine.Relay, false); Set("R1 mở — xả tụ xong", StartPhase.PrechargeC1); }
                    break;
                case StartPhase.PrechargeC1:
                    // H19: crash-PWM đã bật từ đầu (bước 3); trước khi cấp HV phải CÒN đang phát.
                    if (_crash != null && !_crash.IsOn) { Set("mất crash-PWM (Victor) — KHÔNG cấp HV [H19]", StartPhase.Error); break; }
                    _pci.SetLine(_c.Channel, ChLine.Contactor, true);
                    Set("đóng C1 (tụ nạp)", StartPhase.HvRequested); break;
                case StartPhase.HvRequested:
                    // A4: VCU yêu cầu HV THẬT = set tín hiệu vào khung CAN đang bơm (tên tín hiệu từ pack-profile).
                    foreach (var (mg, sg, vl) in _c.HvReqSignals) _sim?.Set(mg, sg, vl);
                    Set(_c.HvReqSignals.Count > 0 ? "HvReq=1 (VCU qua CAN) — chờ HV ON" : "HvReq (chưa cấu hình tín hiệu) — chờ HV ON", StartPhase.HvOn); break;
                case StartPhase.HvOn:
                    if (_crash != null && !_crash.IsOn) { Abort("mất crash-PWM (Victor) khi chờ HV [H19]"); break; }  // đọc lại liên tục
                    if (fb.HvSts == 2)   // CHỈ 2 = HV On. DBC VF3: BMS_HVOnOff_STS 3 = "Fail to HV on" -> không được coi là đã đóng (chờ tiếp, quá hạn thì dừng)
                    {   // Scheme VF3 bước 8: HV On xong -> MỞ lại C1 (tụ nạp chỉ dùng lúc precharge).
                        _pci.SetLine(_c.Channel, ChLine.Contactor, false);
                        Set("HV ON, C1 mở lại", StartPhase.OcvChecked);
                    }
                    break;
                case StartPhase.OcvChecked:
                    if (_seq == null)
                    {
                        if ((fb.PackVolt < _c.OcvLow || fb.PackVolt > _c.OcvHigh) && nowMs - _phaseStart < _c.OcvSettleMs) break;   // số đo chưa kịp lên (tủ báo trễ): chờ, cửa sổ không đổi
                        if (fb.PackVolt < _c.OcvLow || fb.PackVolt > _c.OcvHigh)
                        { Set($"OCV {fb.PackVolt:F0}V NGOÀI [{_c.OcvLow:F0}-{_c.OcvHigh:F0}] — dừng", StartPhase.Error); break; }
                        if (_c.NoFileStart) { Set($"OCV {fb.PackVolt:F1}V đạt — giữ HV, KHÔNG gửi lệnh xuống tủ", StartPhase.Started); break; }
                        // Đường dẫn lịch sử của 0x0301: phần mềm gốc điền một GUID mới cho mỗi phiên khi không có sẵn.
                        if (string.IsNullOrEmpty(_c.HistoryDb)) _c.HistoryDb = Guid.NewGuid().ToString();
                        _seq = new();
                        if (!string.IsNullOrEmpty(_c.BarCode))
                            _seq.Add(((ushort)SxCmd.SetBarcode, SxWrite.SetBarcode(_c.Channel, _c.BarCode), _c.AckTimeoutMs));   // gán mã vạch trước Start
                        if (_c.Steps.Count > 0)
                        {   // A3: NẠP RECIPE TRƯỚC FileStart. Chuỗi như phần mềm gốc: 0x0211 → 0x0202 → 0x0301, CÙNG một GUID. 0x0201 không gửi.
                            _seq.Add(((ushort)SxCmd.SetAdvStepInfo, SxWrite.SetAdvStepInfo(AdvStepInfo.From(_c.Limits, _c.Steps, _c.StepGuid, _c.DbcMd5, _c.RecordMs)), _c.AckTimeoutMs));
                            _seq.Add(((ushort)SxCmd.AddStep, SxWrite.AddStep(_c.StepGuid, 1, _c.Steps), _c.AckTimeoutMs));
                        }
                        _seq.Add(((ushort)SxCmd.FileStart, SxWrite.FileStart(_c.StepGuid, 1, _c.HistoryDb, (short)_c.Channel), _c.StartAckTimeoutMs));
                        _seqIdx = 0; _pendSn = null;
                    }
                    while (Phase == StartPhase.OcvChecked)
                    {
                        if (_seqIdx >= _seq.Count)
                        { Set(_c.Steps.Count > 0 ? $"recipe {_c.Steps.Count} bước (0x0211/0202) + FileStart(0x0301): tủ đã nhận" : "FileStart (0x0301): tủ đã nhận", StartPhase.Started); break; }
                        var (cmd, payload, tmo) = _seq[_seqIdx];
                        if (_pendSn == null) { _pendSn = _w.Send(cmd, payload); _pendT0 = nowMs; Log((SxCmd)cmd, _pendSn.Value); }
                        var ack = _w.Poll(cmd, _pendSn.Value);
                        if (ack == null)
                        {
                            if (nowMs - _pendT0 > tmo) FailStart($"tủ KHÔNG trả lời 0x{cmd:X4} trong {tmo / 1000}s", nowMs, cmd == (ushort)SxCmd.FileStart);
                            else Note = $"chờ tủ trả lời 0x{cmd:X4} ({(nowMs - _pendT0) / 1000}s)";
                            break;
                        }
                        CmdLog.Add($"  <- 0x{cmd:X4} sn={_pendSn} {ack}");
                        if (!ack.Ok) { FailStart($"tủ TỪ CHỐI 0x{cmd:X4}: {ack}", nowMs, cmd == (ushort)SxCmd.FileStart); break; }
                        _seqIdx++; _pendSn = null;
                    }
                    break;
                case StartPhase.Started:
                    Set("đang chạy (CC/CV)", StartPhase.Running); break;
            }
        }
        catch (SafetyBlockedException ex) { Abort(ex.Message); }
        return Phase;
    }

    /// <summary>Dừng KHẨN do sự cố/E-STOP: tắt DO TRỰC TIẾP (không qua guard) + dừng bơm. OFF luôn an toàn.</summary>
    public bool AbortStopSent { get; private set; }
    public void Abort(string why)
    {
        // Từ lúc đã gửi lệnh xuống tủ: gửi Stop 0x0302 TRƯỚC (kể cả khi E-STOP đã chặn guard) để tủ ngừng ra dòng rồi mới mở rơ-le.
        if (!_c.NoFileStart && Phase >= StartPhase.DbcMapped && Phase is not (StartPhase.Stopped or StartPhase.Aborted)) { AbortStopSent = _w.SendStopAlways((short)_c.Channel); CmdLog.Add($"  -> 0x0302 Stop (dừng khẩn: {why}) {(AbortStopSent ? "đã gửi tới tủ" : "KHÔNG gửi được")}"); }
        _pump.Reset(); _crash?.Off();   // tắt crash-PWM: BMS chủ động cắt HV (fail-safe)
        for (int b = (_c.Channel - 1) * 8; b < (_c.Channel - 1) * 8 + 4; b++) _do.SetBit(b, false); // BMS+/KL15/C1/R1 OFF
        Note = "ABORT: " + why; Phase = StartPhase.Aborted;
    }

    /// <summary>Dừng ÊM chủ động (vận hành): phát lệnh Stop 0x0302 tới tủ (qua guard, để tủ ramp-down),
    /// rồi mở relay + dừng bơm. Khác Abort (khẩn, bypass guard). Nếu guard chặn → vẫn mở relay fail-safe.</summary>
    public void Stop(string why = "dừng chủ động")
    {
        if (!_c.NoFileStart)   // nấc hv (NoFileStart) không gửi lệnh nào xuống tủ, kể cả Stop
        {
            bool sent = false;
            try { if (_g.WriteAllowed()) { Log(SxCmd.Stop, _w.Send((ushort)SxCmd.Stop, SxWrite.FileStop((short)_c.Channel))); sent = true; } }
            catch (SafetyBlockedException) { }
            if (!sent) _w.SendStopAlways((short)_c.Channel);   // guard chặn (E-STOP): Stop vẫn phải tới tủ trước khi mở rơ-le
        }
        foreach (var (mg, sg, _) in _c.HvReqSignals) _sim?.Set(mg, sg, 0);   // scheme bước 12: 0x199 Off
        _pump.Reset(); _crash?.Off();
        for (int b = (_c.Channel - 1) * 8; b < (_c.Channel - 1) * 8 + 4; b++) _do.SetBit(b, false); // BMS+/KL15/C1/R1 OFF
        Note = "STOP: " + why; Phase = StartPhase.Stopped;
    }

    /// <summary>Dừng ÊM CÓ TRÌNH TỰ (scheme VF3 bước 12–15): Stop tủ + HvReq=0 → chờ HV tắt → mở C1/R1 + KL15
    /// → chờ Sys_STS = SleepSysSts → cắt BMS+ và crash. Gọi Advance() tiếp cho tới Stopped. Mỗi bước có hạn chờ;
    /// quá hạn vẫn cắt tiếp. E-STOP/guard mất giữa chừng → Advance tự Abort (cắt hết ngay).</summary>
    /// <summary>Giá trị cách điện (kΩ) BMS báo lúc bước đo cách điện đạt; -1 = chưa đo. Dùng cho bảng kiểm "trước khi sạc".</summary>
    public double InsulationRead { get; private set; } = -1;
    public void BeginStop(long nowMs, string why = "dừng chủ động", bool sendStop = true)
    {
        if (Phase is StartPhase.Aborted or StartPhase.Stopped or StartPhase.StopHvOff or StartPhase.StopKl15Off) return;
        if (Phase < StartPhase.BmsPowered || Phase == StartPhase.Error) { Stop(why); return; }   // chưa cấp nguồn BMS / đang lỗi: cắt ngay
        try { if (sendStop && !_c.NoFileStart && _g.WriteAllowed()) Log(SxCmd.Stop, _w.Send((ushort)SxCmd.Stop, SxWrite.FileStop((short)_c.Channel))); }
        catch (SafetyBlockedException) { Stop(why); return; }
        foreach (var (mg, sg, _) in _c.HvReqSignals) _sim?.Set(mg, sg, 0);   // bước 12: yêu cầu HV Off
        _tStop = nowMs; _lastPhase = StartPhase.StopHvOff; _phaseStart = nowMs;
        Note = "STOP: " + why + " — chờ HV tắt"; Phase = StartPhase.StopHvOff;
    }

    private StartPhase AdvanceStop(ICabinetFeedback fb, long nowMs)
    {
        bool late = nowMs - _tStop >= _c.StopStepTimeoutMs;
        if (Phase == StartPhase.StopHvOff)
        {
            _pump.Tick(nowMs);                                   // BMS còn cần rest-bus để nhận HvReq=0
            if (fb.HvSts != 2 || late)
            {
                for (int b = (_c.Channel - 1) * 8; b < (_c.Channel - 1) * 8 + 4; b++)
                    if (b != (_c.Channel - 1) * 8 + (int)ChLine.BmsPower) _do.SetBit(b, false);   // C1/R1/KL15 OFF, GIỮ BMS+
                _pump.Reset(); _tStop = nowMs;
                Set(late && fb.HvSts == 2 ? "HV chưa báo tắt (quá hạn) — vẫn mở KL15, chờ BMS ngủ" : "HV tắt, KL15 mở — chờ BMS ngủ", StartPhase.StopKl15Off);
            }
        }
        else if (nowMs - _tStop >= _c.Kl15OffHoldMs && (fb.SysSts == _c.SleepSysSts || late))
        {
            bool slept = fb.SysSts == _c.SleepSysSts;
            _crash?.Off();
            for (int b = (_c.Channel - 1) * 8; b < (_c.Channel - 1) * 8 + 4; b++) _do.SetBit(b, false);
            string end = slept ? $"Sys_STS={_c.SleepSysSts}, đã cắt BMS+" : $"BMS KHÔNG báo Sys_STS={_c.SleepSysSts} trong hạn — đã cắt BMS+";
            if (_fault != null) Set($"START HỎNG: {_fault} — đã cắt có trình tự ({end})", StartPhase.Error);
            else Set("STOP xong: " + end, StartPhase.Stopped);
        }
        return Phase;
    }

    private void Set(string note, StartPhase next) { Note = note; Phase = next; }
    private void Log(SxCmd cmd, byte sn) => CmdLog.Add($"  -> 0x{(ushort)cmd:X4} {cmd} sn={sn}");

    /// <summary>Chuỗi Start hỏng khi pack ĐÃ đóng HV: cắt có trình tự (HvReq=0 → chờ HV tắt → KL15 → BMS+), kết thúc ở Error.
    /// sendStop: chỉ gửi 0x0302 khi lệnh hỏng là 0x0301 (tủ có thể đã khởi động mà trả lời bị mất).</summary>
    private void FailStart(string why, long nowMs, bool sendStop)
    { _fault = why; CmdLog.Add("  !! " + why); BeginStop(nowMs, why, sendStop); }
}

/// <summary>Phản hồi tủ giả cho test/dev (đặt tay). KHÔNG dùng chạy thật.</summary>
public sealed class MockFeedback : ICabinetFeedback
{
    public bool BmsOnline { get; set; }
    public bool HvilOk { get; set; }
    public int SysSts { get; set; }
    public int HvSts { get; set; }
    public double PackVolt { get; set; }
    public double InsulationKohm { get; set; } = 100;   // mặc định ĐẠT cho test; thật = thiết bị đo
}
