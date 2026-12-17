// RigChargeHw.cs — Tài nguyên DÙNG CHUNG cho chuỗi sạc/HV chạy NHIỀU kênh trong MỘT tiến trình. CLEAN-ROOM Red-Blue.
// Lý do một-tiến-trình: driver DAQNavi độc quyền card PCI-1734 theo tiến trình (tiến trình 2 báo "device not available").
// Bậc 2 (sạc/HV song song): mỗi kênh một luồng chạy RigCharge.RunHw với tài nguyên TIÊM VÀO (card, E-STOP/guard,
//   writer tủ, realtime theo kênh, Victor theo nhóm) thay vì tự mở. Đường subprocess cũ (shared=null) KHÔNG đổi.
// MỌI lệnh năng lượng vẫn qua SafetyGuard; E-STOP dừng CẢ các kênh (guard dùng chung). Dọn theo kênh = ZeroChannel.
namespace RbCabinetHost;

/// <summary>Tham số RIÊNG của từng kênh cho một lần chạy sạc/HV. Đường subprocess đọc từ tham số dòng lệnh (static);
/// đường in-process (nhiều kênh) truyền ctx riêng cho mỗi luồng để KHÔNG dùng chung static (tránh kênh này đè kênh kia).</summary>
public sealed class ChargeCtx
{
    /// <summary>Giới hạn "limits" của hồ sơ pack (khoá -> min/max) cho mục tự dừng theo bước; null = không có.</summary>
    public Dictionary<string, (double? min, double? max)>? SpecLim;
    /// <summary>Mục kiểm trước/trong/sau của model (hồ sơ --spec); null = không kiểm. SpecJudge = mục không đạt làm cả lần chạy FAIL.</summary>
    public List<SpecItem>? Spec; public bool SpecJudge = true; public string DbcName = "";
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
    public IChannelDo Dio = null!;             // một card (thật: Pci1734Daq; mô phỏng: SimChannelDo); mỗi kênh một port (ZeroChannel) — KHÔNG AllZero giữa chừng
    public Pci1734Do Pci = null!;              // lớp relay qua guard (ghi bit có khoá trong Pci1734Daq)
    public ISxWriter CabWriter = null!;        // kết nối tủ 10001 dùng chung (LockedSxWriter), cabinet là server nên nhiều lệnh theo kênh OK
    public bool CabOk;                         // tủ đã nối + có realtime
    public Func<int, ChannelRt?> RtOf = null!; // realtime mới nhất của một kênh (demux từ MỘT bộ nghe UDP 10000)
    public VictorScpi? VictorA, VictorB;       // .3 (kênh 1,2) / .4 (kênh 3,4); mỗi kênh một SOURce, chia sẻ một kết nối có khoá
    public readonly object VicLockA = new(), VicLockB = new();
    /// <summary>Victor + khoá cho một kênh (kênh 1,2 -> A; 3,4 -> B). null nếu nhóm chưa mở.</summary>
    public (VictorScpi? v, object lk) VictorFor(int ch) => ch <= 2 ? (VictorA, VicLockA) : (VictorB, VicLockB);

    // ── Kết nối CANET GIỮ CHUNG tới khi kênh cuối xong ──
    // Thực đo 09/12/2026 trên CANET 10.227.234.5: ĐÓNG kết nối một cổng (4001) thì CANET tự đóng luôn kết nối cổng kia (4003).
    // Lần chạy song song đầu tiên: kênh 1 kết thúc -> đóng 4001 -> kênh 2 đang Running mất CAN, luồng chết. Vì vậy trong một tiến trình
    // nhiều kênh, KHÔNG kênh nào tự đóng kết nối CANET của mình; tất cả đóng một lượt khi kênh cuối xong (CloseBuses).
    private readonly Dictionary<int, CanetTcp> _bus = new();
    /// <summary>Kết nối CANET của kênh: dùng lại nếu còn sống (bỏ dữ liệu cũ), không thì mở mới. null = không nối được.</summary>
    public CanetTcp? BusFor(int ch, string ip, int port)
    {
        lock (_bus)
        {
            if (_bus.TryGetValue(ch, out var b)) { if (b.Alive) { b.Drain(); return b; } _bus.Remove(ch); try { b.Dispose(); } catch { } }
            var n = new CanetTcp(ip, port, 0);
            if (!n.Connect(4000)) { n.Dispose(); return null; }
            _bus[ch] = n; return n;
        }
    }
    public void CloseBuses() { lock (_bus) { foreach (var b in _bus.Values) try { b.Dispose(); } catch { } _bus.Clear(); } }

    // ── Chỗ cắm cho MÔ PHỎNG (RigSim) — chạy thật để null ──
    public Func<int, (string ip, int port)>? CanEndpoint;   // địa chỉ CANET giả theo kênh
    public Func<int, int>? CabinetReadyFn;                   // thay cho đọc module DC ở cổng 10004 của tủ thật
    public Func<int, string>? LivePathFn;                    // file trạng thái trực tiếp riêng (không lẫn vào giao diện thật)
    public int VictorPort = 8010;
}
#endif

#if RB_SERIAL
/// <summary>MỘT E-STOP (COM5) + MỘT SafetyGuard dùng chung cả tiến trình: cổng serial chỉ mở được một lần, nên mọi đường
/// (chuỗi sạc nhiều kênh, nút điều khiển của Dashboard) phải dùng chung. Mở một lần, giữ suốt đời tiến trình (không Dispose).</summary>
public static class RigEstop
{
    private static readonly object _lk = new();
    private static SerialEstop? _estop; private static SafetyGuard? _guard;
    /// <summary>Guard dùng chung (lazy-open COM5). Ném nếu không mở được cổng (fail-loud — không im lặng bỏ qua E-STOP).</summary>
    public static SafetyGuard Guard
    {
        get
        {
            lock (_lk)
            {
                if (_guard == null)
                {
                    _estop = new SerialEstop(); _guard = new SafetyGuard(_estop);
                    System.Threading.Thread.Sleep(300);   // cho luồng poll COM5 có số đọc đầu
                }
                return _guard;
            }
        }
    }
    public static bool Opened { get { lock (_lk) return _guard != null; } }
    public static string EstopInfo { get { lock (_lk) return _estop == null ? "chưa mở" : $"{_estop.Name} nhả/an toàn={_estop.EstopOk}"; } }
}
#endif

#if RB_DAQNAVI && RB_SERIAL
/// <summary>Điều phối chạy sạc/HV NHIỀU kênh trong MỘT tiến trình (console --live): mở tài nguyên dùng chung lần đầu
/// (E-STOP/guard, card PCI-1734, writer tủ của Dashboard, realtime demux, Victor theo nhóm), mỗi kênh một luồng chạy
/// RigCharge.RunHwShared; kênh cuối xong thì đóng card + Victor (guard COM5 giữ suốt đời). Kênh đang chạy không nhận lại.</summary>
public static class ChargeManager
{
    private static readonly object _gate = new();
    private static RigShared? _shared;
    /// <summary>CHỈ dùng cho mô phỏng (--sim-charge2): dựng tài nguyên dùng chung GIẢ thay vì mở E-STOP/card thật.</summary>
    public static Func<ISxWriter, Func<int, ChannelRt?>, bool, RigShared>? SimShared;
    private static readonly HashSet<int> _channels = new();

    public static int ActiveCount { get { lock (_gate) return _channels.Count; } }
    public static bool IsBusy(int ch) { lock (_gate) return _channels.Contains(ch); }
    public static IReadOnlyCollection<int> ActiveChannels { get { lock (_gate) return _channels.ToArray(); } }

    /// <summary>Khởi động chuỗi sạc/HV cho MỘT kênh trên luồng nền, dùng chung tài nguyên. onDone(rc) gọi khi luồng kết thúc.
    /// cabWriter/rtOf: kết nối tủ + realtime dùng chung (của Dashboard). Trả (ok, msg) — ok=false nếu không mở được tài nguyên.</summary>
    public static (bool ok, string msg) Start(ChargeCtx ctx, ISxWriter cabWriter, Func<int, ChannelRt?> rtOf, bool cabOk, Action<int>? onDone)
    {
        lock (_gate)
        {
            int ch = ctx.Channel;
            if (ch is < 1 or > 4) return (false, "kênh ngoài 1..4");
            if (_channels.Contains(ch)) return (false, $"kênh {ch} đang chạy");
            if (_shared == null && SimShared != null) _shared = SimShared(cabWriter, rtOf, cabOk);   // mô phỏng: không mở E-STOP COM5, không mở card thật
            if (_shared == null)
            {
                SafetyGuard guard; try { guard = RigEstop.Guard; } catch (Exception ex) { return (false, "không mở được E-STOP COM5: " + ex.Message); }
                if (!guard.Arm()) return (false, "KHÔNG ARM được (E-STOP nhấn/đứt/không echo) [fail-safe]");
                Pci1734Daq dio; try { dio = new Pci1734Daq(); } catch (Exception ex) { return (false, "không mở được card PCI-1734: " + ex.Message + " (SystemPlatform/HSBT còn giữ? hoặc có lần chạy --rig-* khác?)"); }
                try { dio.AllZero(); } catch (Exception ex) { try { dio.Dispose(); } catch { } return (false, "card không ghi được: " + ex.Message); }
                _shared = new RigShared { Guard = guard, Dio = dio, Pci = new Pci1734Do(dio, guard), CabWriter = cabWriter, RtOf = rtOf, CabOk = cabOk };
            }
            var shared = _shared;
            if (!ctx.NoCrash && !EnsureVictor(shared, ch, ctx.VictorArg, out string vwhy))
            { if (_channels.Count == 0) CloseSharedLocked(); return (false, vwhy); }

            _channels.Add(ch);
            var th = new System.Threading.Thread(() =>
            {
                int rc = 4;
                try { rc = RigCharge.RunHwShared(ctx, shared); }
                catch (Exception ex) { Console.WriteLine($"[charge ch{ch}] LỖI luồng: {ex.Message}"); }
                finally
                {
                    lock (_gate) { _channels.Remove(ch); if (_channels.Count == 0) CloseSharedLocked(); }
                    try { onDone?.Invoke(rc); } catch { }
                }
            }) { IsBackground = true, Name = $"charge-ch{ch}" };
            th.Start();
            return (true, $"luồng charge-ch{ch} (đang chạy {_channels.Count} kênh, dùng chung card)");
        }
    }

    /// <summary>Mở Victor cho nhóm của kênh nếu chưa mở (kênh 1,2 -> A/.3; 3,4 -> B/.4). victorArg ghi đè IP nhóm khi mở lần đầu.</summary>
    private static bool EnsureVictor(RigShared sh, int ch, string? victorArg, out string why)
    {
        why = "";
        bool groupA = ch <= 2;
        if ((groupA ? sh.VictorA : sh.VictorB) != null) return true;
        var (ipDef, _) = VictorCrashSignal.ForChannel(ch);
        var v = new VictorScpi(victorArg ?? ipDef, sh.VictorPort);
        if (!v.Connect()) { v.Dispose(); why = $"KHÔNG nối Victor {(groupA ? "A" : "B")} ({victorArg ?? ipDef}) cho crash-PWM. Dùng --no-crash nếu trạm không cần."; return false; }
        if (groupA) sh.VictorA = v; else sh.VictorB = v;
        return true;
    }

    private static void CloseSharedLocked()   // gọi trong lock(_gate), khi không còn kênh chạy
    {
        var sh = _shared; _shared = null; if (sh == null) return;
        try { sh.Dio.AllZero(); } catch { }
        try { sh.Dio.Dispose(); } catch { }
        try { sh.CloseBuses(); } catch { }   // CANET: đóng MỘT lượt khi không còn kênh nào chạy
        try { sh.VictorA?.Dispose(); } catch { }
        try { sh.VictorB?.Dispose(); } catch { }
        try { sh.Guard.Disarm(); } catch { }   // hạ ARM; guard/COM5 (RigEstop) giữ mở suốt đời tiến trình
        Console.WriteLine("[charge] kênh cuối đã xong -> đóng card + Victor, hạ ARM. [fail-safe]");
    }
}
#endif

#if RB_DAQNAVI && RB_SERIAL
public static partial class RigCharge
{
    /// <summary>Entry cho ChargeManager: chạy chuỗi sạc/HV của MỘT kênh với tài nguyên dùng chung + ctx riêng.
    /// adv/add không dùng ở nấc hv/charge (orchestrator tự dựng 0x0211/0x0202 từ cfg).</summary>
    public static int RunHwShared(ChargeCtx ctx, RigShared shared)
        => RunHw(ctx.Channel, ctx.Stage, ctx.Ip, ctx.Prof, ctx.Dbc, ctx.Cfg, ctx.Lim,
                 Array.Empty<byte>(), Array.Empty<byte>(), ctx.VictorArg, ctx.NoCrash, ctx.HoldMs, shared, ctx);
}
#endif
