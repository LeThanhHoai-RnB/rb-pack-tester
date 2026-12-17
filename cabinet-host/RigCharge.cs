// RigCharge.cs — Chạy chuỗi Start trên TỦ THẬT theo từng nấc (--rig-charge). CLEAN-ROOM Red-Blue.
// Nấc "cmd": chỉ nói chuyện với tủ (nạp 0x0211 + 0x0202, đọc trả lời) — không relay, không CAN, không Start.
// Nấc "hv" : đánh thức BMS, đo cách điện, đóng HV, so OCV, GIỮ rồi cắt có trình tự — không gửi lệnh nào xuống tủ.
// Nấc "charge": trọn chuỗi + 0x0301, theo dõi và tự dừng theo điều kiện.
// Mặc định KHÔNG làm gì: thiếu --go thì chỉ in kế hoạch. Tên tín hiệu / khung rest-bus / giới hạn lấy từ FILE hồ sơ lúc chạy.
using System.Text.Json;

namespace RbCabinetHost;

/// <summary>Phản hồi sống cho orchestrator khi chạy rig: BMS qua CAN (DBC) + áp kênh từ realtime tủ.</summary>
public sealed class RigFeedback : ICabinetFeedback
{
    public bool BmsOnline { get; set; }
    public bool HvilOk { get; set; }
    public int SysSts { get; set; } = -1;
    public int HvSts { get; set; }
    public double PackVolt { get; set; }
    public double InsulationKohm { get; set; } = -1;
    public double Soc = -1, PackCur = double.NaN, AllowChg = -1, BmsVolt = -1, CellTempMax = double.NaN;
    public long LastBmsMs = -1;
    /// <summary>runMs lúc bắt đầu thấy dòng sạc vượt mức BMS cho phép (-1 = đang không vượt). Dùng để lọc mẫu đơn lẻ.</summary>
    public long AllowOverSinceMs = -1;
}

public sealed class RigLimits
{
    public double Amps, MaxSecs, SocTarget = -1, VMin = double.NaN, VMax = double.NaN;
    public long BmsSilentMs = 2000, RtSilentMs = 10000, StartGraceMs = 20000;
    /// <summary>Trạng thái tủ báo NGAY TRƯỚC Start (-1 = không rõ). Tủ cần một nhịp mới cập nhật realtime sau Start: trạng thái lỗi cũ y hệt trong StaleStatusMs đầu thì chưa coi là lỗi mới
    /// (07/12/2026, pack thật: kênh đang ErrRestart từ trước, Start được nhận ret=0 nhưng RB dừng sau 0 s vì đọc lại đúng trạng thái cũ).</summary>
    public int PreStatus = -1; public long StaleStatusMs = 5000;
}

/// <summary>Giám sát quy trình nhiều bước ở nấc charge (--flow). Tủ tự đếm thời gian/áp của từng bước; điều kiện cắt theo SOC
/// không có khoá tín hiệu (SignalKey = 0) thì tủ không tự cắt -> PC xét SOC của BMS và gửi 0x0305 nhảy bước, hoặc kết thúc.
/// Thuần tính (test offline). CHƯA chạy trên tủ thật với pack.</summary>
/// <summary>Khoá "đang giữ kết nối tủ" giữa các tiến trình RB trên máy này. Nấc hv/charge dòng lệnh giữ khoá suốt lần chạy;
/// console --live thấy khoá thì CHỜ, không nối tủ (tủ chỉ có một kết nối 10001 dùng chung — console mở lại giữa lúc đang sạc sẽ chen vào).
/// Khoá là một file mở độc quyền: tiến trình giữ khoá chết thì hệ điều hành tự nhả.</summary>
public static class CabinetLinkLock
{
    public static string PathOf => Path.Combine(Path.GetTempPath(), "rb-cabinet-link.lock");
    public static FileStream? TryHold(string? path = null)
    {   // thử lại tới 2 s: tiến trình khác có thể đang mở file trong tích tắc để KIỂM khoá (HeldByOther)
        long end = Environment.TickCount64 + 2000;
        while (true)
        {
            try { return new FileStream(path ?? PathOf, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { if (Environment.TickCount64 >= end) return null; System.Threading.Thread.Sleep(60); }
        }
    }
    private static FileStream? TryOnce(string path)
    { try { return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; } }
    public static bool HeldByOther(string? path = null) { using var f = TryOnce(path ?? PathOf); return f == null; }
}

/// <summary>Trạng thái trực tiếp của lần chạy hv/charge bằng dòng lệnh, ghi ra file để console hiển thị (console không giữ kết nối tủ lúc này).</summary>
public sealed class RigLiveState
{
    public int Ch { get; set; } public string Stage { get; set; } = ""; public string Model { get; set; } = ""; public string Phase { get; set; } = ""; public string Note { get; set; } = "";
    public string At { get; set; } = ""; public double Elapsed { get; set; } public bool Done { get; set; } public string Result { get; set; } = "";
    public int Hv { get; set; } public int Sys { get; set; } public bool HvilOk { get; set; } public double InsKohm { get; set; }
    public double? BmsV { get; set; } public double? BmsI { get; set; } public double? Soc { get; set; } public double? TempMax { get; set; } public double? AllowChg { get; set; }
    public string CabStatus { get; set; } = ""; public double? CabV { get; set; } public double? CabI { get; set; } public string CabStep { get; set; } = "";
    public List<string> Log { get; set; } = new();
    // số đo mở rộng (cell, đầu dò nhiệt, Ah/Wh) + mã lần chạy trong Lịch sử để console mở đồ thị
    public List<SpecRow> Checks { get; set; } = new();   // bảng kiểm trước / trong / sau khi sạc
    public string HisId { get; set; } = ""; public Dictionary<string, double?> Tele { get; set; } = new(); public double?[] Cells { get; set; } = Array.Empty<double?>(); public double?[] Temps { get; set; } = Array.Empty<double?>();
}
public static class RigLive
{
    /// <summary>Mỗi kênh một file trạng thái (nhiều kênh chạy song song trong một tiến trình, không đè nhau).</summary>
    public static string PathOf(int ch) => Path.Combine(Path.GetTempPath(), $"rb-rig-live-ch{ch}.json");
    public static double? N(double x) => double.IsNaN(x) || double.IsInfinity(x) ? null : Math.Round(x, 2);
    public static void Write(RigLiveState s, string? path = null)
    {
        try { string p = path ?? PathOf(s.Ch), tmp = p + ".tmp"; File.WriteAllText(tmp, System.Text.Json.JsonSerializer.Serialize(s)); File.Move(tmp, p, true); } catch { }
    }
    /// <summary>Đọc một file trạng thái còn mới: đang chạy = ghi trong 6 s gần đây; đã xong = giữ hiển thị 10 phút.</summary>
    private static RigLiveState? ReadFile(string p)
    {
        try
        {
            if (!File.Exists(p)) return null;
            double age = (DateTime.UtcNow - File.GetLastWriteTimeUtc(p)).TotalSeconds;
            var s = System.Text.Json.JsonSerializer.Deserialize<RigLiveState>(File.ReadAllText(p)); if (s == null) return null;
            return age <= (s.Done ? 600 : 6) ? s : null;
        }
        catch { return null; }
    }
    /// <summary>path != null: đọc đúng file đó (test / một kênh). path == null: quét 4 kênh, trả lần chạy ĐANG chạy mới nhất
    /// (dùng cho kiểm "đang bận"); không có kênh nào đang chạy thì trả lần vừa xong mới nhất.</summary>
    public static RigLiveState? Read(string? path = null)
    {
        if (path != null) return ReadFile(path);
        RigLiveState? act = null, done = null;
        for (int ch = 1; ch <= 4; ch++) { var s = ReadFile(PathOf(ch)); if (s == null) continue; if (!s.Done) act ??= s; else done = s; }
        return act ?? done;
    }
    public static RigLiveState? ReadCh(int ch) => ReadFile(PathOf(ch));
    /// <summary>Mọi kênh còn trạng thái mới (đang chạy hoặc vừa xong) — cho giao diện hiển thị nhiều kênh.</summary>
    public static List<RigLiveState> ReadAll() { var l = new List<RigLiveState>(); for (int ch = 1; ch <= 4; ch++) { var s = ReadFile(PathOf(ch)); if (s != null) l.Add(s); } return l; }
}

public sealed partial class RigFlowSupervisor
{
    public enum Act { None, Jump, Finish, Fault }
    public const int MaxTries = 3; public const long RetryMs = 5000; public const double Margin = 2;
    private readonly List<TestStep> _steps; private int _pendTo = -1, _tries; private long _pendAt;
    private readonly RestSettle _settle = new(); private int _settleStep = -1;
    public RigFlowSupervisor(List<TestStep> steps) { _steps = steps; }
    private static bool PcSoc(Cutoff c) => c.Type == CutoffType.Soc && c.SignalKey == 0;
    /// <summary>Quy trình có điều kiện cắt SOC mà PC phải tự xét.</summary>
    public static bool Needed(List<TestStep> steps) => steps.Any(s => s.Cutoffs.Any(PcSoc) || s.Rules is { Count: > 0 } || (s.Mode == StepMode.Rest && s.SettleMvPerMin > 0));
    public double MaxAmps => _steps.Count == 0 ? 0 : _steps.Max(s => Math.Abs(s.Current));
    public int Pending => _pendTo;
    /// <summary>Số bước tủ báo chỉ dùng được khi kênh ĐANG chạy bước (Charge/Discharge/Shelve). Ngay sau Start, realtime còn mang trạng thái của lần chạy TRƯỚC
    /// (vd "Complete, bước 2/2"); thực đo 08/12/2026: PC lấy số bước cũ đó, xét nhầm điều kiện cắt của bước 2 và nhảy thẳng sang bước nghỉ, bỏ cả xả lẫn sạc.</summary>
    public static bool StepUsable(int status) => status == (int)ChannelStatus.Charge || status == (int)ChannelStatus.Discharge || status == (int)ChannelStatus.Shelve;

    /// <summary>Số bước ĐẦU bỏ qua trước khi nạp cho tủ: bước có điều kiện cắt SOC (PC xét, hành động Next) đã thoả ngay với SOC ban đầu.
    /// Không bỏ bước cuối; quy trình có JumpTo thì không bỏ bước nào (số bước đích sẽ lệch).</summary>
    public static int SkipLeading(List<TestStep> steps, double soc)
    {
        if (double.IsNaN(soc) || soc < 0 || steps.Any(s => s.Cutoffs.Any(c => c.Action == CutoffAction.JumpTo) || (s.Rules?.Any(r => r.Action == RuleAction.JumpTo) ?? false))) return 0;
        int n = 0;
        while (n < steps.Count - 1 && steps[n].Cutoffs.Any(c => PcSoc(c) && c.Action == CutoffAction.Next && c.Met(new StepMeas { Soc = soc }))) n++;
        return n;
    }

    /// <summary>cabStep = bước tủ đang báo (1-based); soc, cur = SOC và dòng BMS đo (dương = sạc).</summary>
    public (Act act, int toStep, string why) Tick(int cabStep, double soc, double cur, long now, double packV = double.NaN)
    {
        bool hasSoc = !double.IsNaN(soc) && soc >= 0;   // chưa có SOC: vẫn phải gửi lại lệnh nhảy bước đang chờ
        // trần an toàn: SOC đã vượt MỌI ngưỡng cắt của quy trình mà dòng vẫn chạy -> dừng bảo vệ (kể cả khi không đọc được bước của tủ)
        var all = _steps.SelectMany(s => s.Cutoffs).Where(PcSoc).ToList();
        var ge = all.Where(c => c.Cmp == Cmp.Ge).ToList(); var le = all.Where(c => c.Cmp == Cmp.Le).ToList();
        if (hasSoc && !double.IsNaN(cur))
        {
            if (cur > 1 && ge.Count > 0 && soc >= ge.Max(c => c.Value) + Margin) return (Act.Fault, 0, $"SOC {soc:F1}% vượt ngưỡng cắt sạc của quy trình mà vẫn còn dòng sạc");
            if (cur < -1 && le.Count > 0 && soc <= le.Min(c => c.Value) - Margin) return (Act.Fault, 0, $"SOC {soc:F1}% dưới ngưỡng cắt xả của quy trình mà vẫn còn dòng xả");
        }
        if (_pendTo > 0)
        {
            if (cabStep == _pendTo) { _pendTo = -1; _tries = 0; }
            else if (now - _pendAt < RetryMs) return (Act.None, 0, "");
            else if (_tries >= MaxTries) return (Act.Fault, 0, $"tủ không sang bước {_pendTo} sau {MaxTries} lần gửi 0x0305");
            else { _tries++; _pendAt = now; return (Act.Jump, _pendTo, $"gửi lại lần {_tries}"); }
        }
        if (cabStep < 1 || cabStep > _steps.Count) return (Act.None, 0, "");
        var st = _steps[cabStep - 1];
        foreach (var c in st.Cutoffs)
        {
            if (!hasSoc || !PcSoc(c) || !c.Met(new StepMeas { Soc = soc })) continue;
            string why = $"bước {cabStep} '{st.Name}': SOC {soc:F1}% đạt điều kiện cắt";
            if (c.Action == CutoffAction.Stop || (c.Action == CutoffAction.Next && cabStep == _steps.Count)) return (Act.Finish, 0, why + " -> hết quy trình");
            int to = c.Action == CutoffAction.JumpTo ? c.JumpTo : cabStep + 1;
            if (to < 1 || to > _steps.Count || to == cabStep) return (Act.Fault, 0, why + $" nhưng bước đích {to} không hợp lệ");
            _pendTo = to; _tries = 1; _pendAt = now; return (Act.Jump, to, why + $" -> nhảy bước {to}");
        }
        // bước nghỉ "tới khi điện áp ổn định": đủ một cửa sổ mà áp pack trôi dưới ngưỡng -> coi như hết bước (như điều kiện cắt "sang bước kế")
        if (cabStep != _settleStep) { _settleStep = cabStep; _settle.Reset(); }
        if (st.Mode == StepMode.Rest && st.SettleMvPerMin > 0 && _settle.Feed(now, packV, st.SettleMvPerMin))
        {
            string why = $"bước {cabStep} '{st.Name}': điện áp pack đã ổn định (trôi dưới {st.SettleMvPerMin:0.#} mV/phút trong {RestSettle.WindowMs / 1000} s)";
            if (cabStep == _steps.Count) return (Act.Finish, 0, why + " -> hết quy trình");
            _pendTo = cabStep + 1; _tries = 1; _pendAt = now; return (Act.Jump, cabStep + 1, why + $" -> nhảy bước {cabStep + 1}");
        }
        return (Act.None, 0, "");
    }
}

/// <summary>Điều kiện dừng khi đang chạy. Thuần tính (test offline). null = đi tiếp.</summary>
public static class RigMonitor
{
    /// <summary>Dừng CÓ TRÌNH TỰ (không phải E-STOP): sau khi gửi Stop tới tủ, còn giữ yêu cầu HV bao lâu? Giữ tối thiểu 500 ms, rồi tới khi dòng về dưới 1 A, tối đa 3 s.
    /// Dòng lấy từ BMS (CAN, không trễ); không có thì lấy realtime của tủ. Thực đo 07/12/2026: yêu cầu HV bị hạ cùng lúc gửi Stop, BMS mở HV sau ~0,5 s trong khi realtime tủ còn báo 5 A.</summary>
    public static bool HoldHvAfterStop(long msSinceStop, double bmsI, double cabI)
    {
        if (msSinceStop < 500) return true; if (msSinceStop >= 3000) return false;
        double i = !double.IsNaN(bmsI) ? Math.Abs(bmsI) : !double.IsNaN(cabI) ? Math.Abs(cabI) : 0;
        return i >= 1;
    }
    /// <summary>Dòng sạc phải vượt mức BMS cho phép liên tục bấy lâu mới dừng (lọc mẫu đơn lẻ).</summary>
    public const int AllowOverHoldMs = 500;
    public static (string why, bool done)? Check(ChannelRt? rt, long rtAgeMs, RigFeedback fb, long bmsAgeMs, RigLimits lim,
        long runMs, long baseDc, long baseAc, bool started, ref bool sawCharge)
    {
        if (bmsAgeMs > lim.BmsSilentMs) return ($"BMS im lặng {bmsAgeMs} ms", false);
        if (fb.HvSts != 2) return ($"BMS báo HV không còn ON (HV_Sts={fb.HvSts})", false);
        if (!fb.HvilOk) return ("HVIL hở", false);
        if (lim.SocTarget > 0 && fb.Soc >= lim.SocTarget) return ($"SOC {fb.Soc:F1}% đạt mục tiêu {lim.SocTarget:F1}%", true);
        if (lim.MaxSecs > 0 && runMs >= lim.MaxSecs * 1000) return ($"hết thời gian {lim.MaxSecs:F0}s", true);
        if (!started) return null;
        if (rtAgeMs > lim.RtSilentMs) return ($"mất realtime của tủ {rtAgeMs} ms", false);
        double iLim = lim.Amps * 1.1 + 2;
        if (!double.IsNaN(fb.PackCur) && Math.Abs(fb.PackCur) > iLim) return ($"dòng BMS đo {fb.PackCur:F1}A vượt {iLim:F1}A", false);
        // chỉ dòng SẠC (dương): khung BMS thật cho thấy lúc xả mức cho phép sạc về 0. Phải vượt LIÊN TỤC AllowOverHoldMs mới dừng:
        // thực đo 10/12/2026 trên A9-4, BMS phát một mẫu 0 A rồi trở lại, và mức cho phép với dòng đo nằm ở hai khung khác nhau.
        if (fb.AllowChg >= 0 && !double.IsNaN(fb.PackCur) && fb.PackCur > fb.AllowChg + 1)
        {
            if (fb.AllowOverSinceMs < 0) fb.AllowOverSinceMs = runMs;
            if (runMs - fb.AllowOverSinceMs >= AllowOverHoldMs) return ($"dòng {fb.PackCur:F1}A vượt mức BMS cho phép {fb.AllowChg:F1}A (liên tục {runMs - fb.AllowOverSinceMs} ms)", false);
        }
        else fb.AllowOverSinceMs = -1;
        if (rt == null) return null;
        if (Math.Abs(rt.I) > iLim) return ($"dòng tủ đo {rt.I:F1}A vượt {iLim:F1}A", false);
        if (!double.IsNaN(lim.VMax) && rt.V > lim.VMax) return ($"áp kênh {rt.V:F1}V vượt {lim.VMax:F1}V", false);
        if (!double.IsNaN(lim.VMin) && rt.V < lim.VMin && runMs > lim.StartGraceMs) return ($"áp kênh {rt.V:F1}V dưới {lim.VMin:F1}V", false);
        long newDc = rt.DcAlarm & ~baseDc, newAc = rt.AcAlarm & ~baseAc;
        if (newDc != 0) return ("tủ báo lỗi DC: " + string.Join(", ", DcAlarm.Decode(newDc)), false);
        if (newAc != 0) return ($"tủ báo lỗi AC 0x{newAc:X}", false);
        var st = (ChannelStatus)rt.Status;
        if (st is ChannelStatus.Charge or ChannelStatus.Discharge or ChannelStatus.Shelve) sawCharge = true;
        if (st == ChannelStatus.Complete)
        {   // Complete CŨ của lần chạy trước (tủ chưa kịp cập nhật sau Start) không phải là hết quy trình của lần này
            if (sawCharge || lim.PreStatus != (int)rt.Status) return ("tủ báo hết quy trình (Complete)", true);
            if (runMs > lim.StaleStatusMs) return ($"tủ vẫn báo Complete của lần chạy trước sau {lim.StaleStatusMs / 1000}s kể từ Start — quy trình không chạy", false);
            return null;
        }
        if (st is ChannelStatus.Protect or ChannelStatus.ErrRestart)
        {
            bool stale = !sawCharge && lim.PreStatus == (int)rt.Status && runMs <= lim.StaleStatusMs;   // vẫn là trạng thái cũ từ trước Start, tủ chưa kịp cập nhật
            if (!stale) return ($"tủ báo {st}" + (lim.PreStatus == (int)rt.Status && !sawCharge ? $" (không đổi sau {lim.StaleStatusMs / 1000}s kể từ Start)" : ""), false);
        }
        if ((st is ChannelStatus.Stop or ChannelStatus.Disconnect) && (sawCharge || runMs > lim.StartGraceMs)) return ($"tủ báo {st}", false);
        return null;
    }
}

/// <summary>Hồ sơ rest-bus + bảng tên tín hiệu (file JSON có chú thích, ngoài repo).</summary>
public sealed class RigProfile
{
    public readonly List<(uint id, int period, byte[] init, bool protect, string name)> Frames = new();
    public readonly Dictionary<string, string> Sig = new(StringComparer.OrdinalIgnoreCase);
    public double? VMin, VMax, PowerMaxW;

    public static RigProfile Load(string path)
    {
        var r = new RigProfile();
        using var doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        void Walk(JsonElement e)
        {
            if (e.ValueKind == JsonValueKind.Array) { foreach (var x in e.EnumerateArray()) Walk(x); return; }
            if (e.ValueKind != JsonValueKind.Object) return;
            foreach (var p in e.EnumerateObject())
            {
                if (p.NameEquals("RestBus") && p.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var f in p.Value.EnumerateArray())
                    {
                        if (f.TryGetProperty("Enabled", out var en) && en.ValueKind == JsonValueKind.False) continue;
                        var init = f.GetProperty("InitHex").GetString()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(h => Convert.ToByte(h, 16)).ToArray();
                        bool prot = !(f.TryGetProperty("Protection", out var pr) && pr.GetString() == "none");
                        r.Frames.Add((f.GetProperty("Id").GetUInt32(), f.GetProperty("PeriodMs").GetInt32(), init, prot, f.GetProperty("Name").GetString() ?? ""));
                    }
                }
                else if (p.NameEquals("SignalMap") && p.Value.ValueKind == JsonValueKind.Object)
                { foreach (var s in p.Value.EnumerateObject()) if (s.Value.ValueKind == JsonValueKind.String) r.Sig[s.Name] = s.Value.GetString()!; }
                else if (p.NameEquals("Limits") && p.Value.ValueKind == JsonValueKind.Object)
                {
                    double? N(string k) => p.Value.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
                    r.VMin = N("PackVoltageMin"); r.VMax = N("PackVoltageMax"); r.PowerMaxW = N("PowerMaxW");
                }
                else Walk(p.Value);
            }
        }
        Walk(doc.RootElement);
        return r;
    }

    /// <summary>Tên tín hiệu: lấy trong SignalMap; thiếu thì tìm trong DBC tín hiệu có tên kết thúc bằng hậu tố cho trước.</summary>
    public string? Name(Dbc dbc, string key, string suffix)
        => Sig.TryGetValue(key, out var n) ? n : dbc.Messages.SelectMany(m => m.Signals).FirstOrDefault(s => s.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))?.Name;
}

/// <summary>Ghi một lần chạy nấc hv/charge (dòng lệnh, console đang tắt) vào Lịch sử của console: {thư mục console}/his.
/// Đánh giá Đạt/Không đạt theo tiêu chí của model trong models.json (giá trị do người dùng nhập, không nằm trong mã).</summary>
public sealed class RigHis
{
    private readonly FileHisStore _s; private readonly string _dir, _model; private readonly bool _judgeModel;
    private double _vLo = double.MaxValue, _vHi = double.MinValue, _soc = -1, _tMax = double.MinValue;
    public string Id { get; }
    public string Dir => Path.Combine(_dir, "his", Id);
    private RigHis(string dir, int ch, string stage, string model, string barcode, string source = "live", string? id = null)
    {
        _dir = dir; _model = model; _judgeModel = stage == "charge"; _s = new FileHisStore(Path.Combine(dir, "his"));
        Id = _s.StartRun(new RunRecord { Id = id ?? "", Model = model, Flow = "rig-" + stage, BarCode = barcode, Channel = ch, StartIso = DateTime.Now.ToString("o"), Source = source });
    }
    public static RigHis? Open(string? dir, int ch, string stage, string model, string barcode, string source = "live", string? id = null)
    {
        if (string.IsNullOrWhiteSpace(dir)) return null;
        try { return new RigHis(dir, ch, stage, model, barcode, source, id); } catch (Exception ex) { Console.WriteLine($"  (không ghi được Lịch sử: {ex.Message})"); return null; }
    }
    /// <summary>Tìm model theo mã sản xuất, dùng mẫu mã trong models.json của console. Không khớp -> rỗng.</summary>
    public static string ModelOf(string dir, string barcode)
    {
        try
        {
            var ms = System.Text.Json.JsonSerializer.Deserialize<List<RbConsole.PackModel>>(File.ReadAllText(Path.Combine(dir, "models.json")), new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            var hit = new PackRouter(ms.SelectMany(m => RbConsole.PnList(m.PnPattern).Select(p => new PnRule { Pattern = p, Model = m.Name }))).Resolve(barcode);
            return hit.ok ? hit.model : "";
        }
        catch { return ""; }
    }
    public void Sample(string phase, double v, double i, double soc, double temp = double.NaN, double ah = 0, DateTime? at = null)
    {
        if (v <= 1 && soc < 0) return;   // BMS chưa lên tiếng: chưa có số đo, không ghi mẫu (tránh "SOC 0 %" và "V −1" trên phiếu)
        bool run = phase == "Running";   // chỉ xét áp/nhiệt khi đang chạy: lúc BMS vừa thức, khung đầu mang giá trị khởi động (chưa phải số đo)
        if (run && v > 1) { _vLo = Math.Min(_vLo, v); _vHi = Math.Max(_vHi, v); }
        if (soc >= 0) _soc = soc;
        if (run && !double.IsNaN(temp)) _tMax = Math.Max(_tMax, temp);
        try { _s.AddSample(Id, new SampleRecord { TimeIso = (at ?? DateTime.Now).ToString("o"), StepName = phase, V = v, I = double.IsNaN(i) ? 0 : i, Soc = Math.Max(soc, 0), T = double.IsNaN(temp) ? 0 : temp, CapacityAh = ah }); } catch { }
    }
    public (string result, string reasons) End(bool completed, bool userStop, string stopWhy, SpecRun? spec = null)
    {
        if (spec != null) try { File.WriteAllText(Path.Combine(Dir, "checks.json"), spec.Json()); } catch { }
        string result, reasons;
        if (userStop) { result = "Stopped"; reasons = "người vận hành dừng trước khi hoàn tất"; }
        else
        {
            RbConsole.PackModel? pm = null;
            if (_judgeModel && _model != "")
                try { pm = System.Text.Json.JsonSerializer.Deserialize<List<RbConsole.PackModel>>(File.ReadAllText(Path.Combine(_dir, "models.json")), new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.FirstOrDefault(x => string.Equals(x.Name, _model, StringComparison.OrdinalIgnoreCase)); } catch { }
            bool vKnown = _vHi > double.MinValue;
            (result, reasons) = RbConsole.Judge(pm, completed, false, _soc >= 0, _soc, vKnown ? _vLo : double.MaxValue, vKnown ? _vHi : double.MinValue, _tMax);
            var extra = new List<string>();
            if (pm != null && !vKnown && (pm.PackVMin != null || pm.PackVMax != null)) extra.Add("chưa có điện áp pack để xét");
            if (pm?.TempMax != null && _tMax == double.MinValue) extra.Add("chưa đọc nhiệt độ từ BMS để xét");
            if (_judgeModel && _model != "" && pm == null) extra.Add("không tìm thấy model trong models.json");
            if (extra.Count > 0) { reasons = result == "Pass" ? string.Join("; ", extra) : reasons + "; " + string.Join("; ", extra); result = "Fail"; }
            if (spec != null && spec.Fails() is { Count: > 0 } ng)   // bảng kiểm trước/trong/sau: chỉ ghi tên mục, số đo và giới hạn nằm trong checks.json
            { string s = $"bảng kiểm có {ng.Count} mục không đạt: " + string.Join(", ", ng); reasons = result == "Pass" ? s : reasons + "; " + s; result = "Fail"; }
            if (!completed && stopWhy != "") reasons += " (" + stopWhy + ")";
        }
        try { var r = _s.GetRun(Id); if (r != null) { r.Reasons = reasons; _s.SaveRun(r); } _s.EndRun(Id, result, DateTime.Now.ToString("o")); } catch { }
        return (result, reasons);
    }
}

public static partial class RigCharge
{
    private static string? Arg(List<string> a, string k) { int i = a.IndexOf(k); return i >= 0 && i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : null; }
    private static double Num(List<string> a, string k, double d) => double.TryParse(Arg(a, k), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : d;

    /// <summary>Kiểm OFFLINE: giải mã file khung CAN đã ghi (mỗi dòng "ms,idHex,dataHex") bằng đúng cách tra tín hiệu của nấc hv/charge.
    /// Không mở thiết bị nào. In số khung và dải giá trị của từng tín hiệu để đối chiếu trước khi chạy pack thật.</summary>
    public static int CanReplay(List<string> a)
    {
        string? file = Arg(a, "--can-replay"); if (file == null || !File.Exists(file)) { Console.WriteLine("dùng: --can-replay <file ms,idHex,dataHex> [--profile f] [--dbc f]"); return 1; }
        RigProfile prof; Dbc dbc;
        try { prof = RigProfile.Load(Arg(a, "--profile") ?? DefaultProfile); dbc = Dbc.LoadFiles(Arg(a, "--dbc") ?? DefaultDbc); }
        catch (Exception ex) { Console.WriteLine($"LỖI đọc hồ sơ/DBC: {ex.Message}"); return 1; }
        var keys = new (string key, string suffix)[] { ("HvSts", "HVOnOff_STS"), ("SysSts", "Sys_STS"), ("Hvil", "HVIL_STS"), ("Insulation", "PackInsuRes"), ("PackVoltage", "HVPackVol_MEAS"),
            ("PackCurrent", "PackCur_MEAS"), ("Soc", "SocActual_EST"), ("AllowChgCurr", "AllowChgCurr"), ("CellTempMax", "MaxCellTemp") };
        var want = new Dictionary<string, string>(); foreach (var (k, sfx) in keys) if (prof.Name(dbc, k, sfx) is { } nm) want[nm] = k;
        var st = keys.ToDictionary(k => k.key, _ => (n: 0L, lo: double.MaxValue, hi: double.MinValue, first: double.NaN, last: double.NaN, notBms: false));
        var run = keys.ToDictionary(k => k.key, _ => (n: 0L, lo: double.MaxValue, hi: double.MinValue));   // chỉ tính khi đang có dòng (|I| > 1 A)
        long total = 0, bms = 0, lastMs = 0, tempWarm = -1; double lastI = 0, temp0 = double.NaN; double lastSoc = double.NaN, lastAllow = double.NaN;
        var dir = new[] { (n: 0L, soc0: double.NaN, soc1: double.NaN, aLo: double.MaxValue, aHi: double.MinValue, over: 0L), (n: 0L, soc0: double.NaN, soc1: double.NaN, aLo: double.MaxValue, aHi: double.MinValue, over: 0L) }; var ids = new HashSet<uint>();   // dir[0] dòng dương, dir[1] dòng âm
        // --his <thư mục console>: dựng một lần chạy trong Lịch sử từ file khung đã ghi (để xem đồ thị / cell / DCIR trên console, không cần pack)
        string? hisDir = Arg(a, "--his"); var rh = hisDir != null ? RigHis.Open(hisDir, 1, "replay", Arg(a, "--model") ?? "phát lại CAN", Arg(a, "--barcode") ?? Path.GetFileName(file), "replay") : null;
        var tele = new BmsTelemetry(prof, dbc); using var tl = rh != null ? new TeleLog(rh.Dir) : null; long nextRow = 0; var t00 = DateTime.Now;
        double L(string k) => st[k].n > 0 ? st[k].last : double.NaN;
        foreach (var line in File.ReadLines(file))
        {
            var f = line.Split(','); if (f.Length < 3 || !long.TryParse(f[0], out long ms)) continue;
            uint id; byte[] data; try { id = Convert.ToUInt32(f[1], 16); data = Convert.FromHexString(f[2]); } catch { continue; }
            total++; lastMs = ms; var m = dbc.ById(id); if (m == null) continue;
            bool isBms = m.Transmitter.Contains("BMS", StringComparison.OrdinalIgnoreCase); if (isBms) { bms++; ids.Add(id); tele.Feed(m, data); }
            if (isBms && rh != null && tl != null)
            {
                double pv = L("PackVoltage"), pi = L("PackCurrent"), pvz = double.IsNaN(pv) ? 0 : pv;
                tele.Integrate(pi, pvz, ms);
                if (tele.DcirStep(ms, pi, pvz) is { } de) { tl.Dcir(de); tl.Event(ms / 1000.0, "dcir", $"bước dòng {de.I0:F1} -> {de.I1:F1} A, sau {de.Secs:F0} s: pack {de.PackMohm:F1} mΩ"); }
                foreach (var (fn, fv) in tele.FlagChanges) tl.Event(ms / 1000.0, "bms", $"{fn} = {fv}");
                if (ms >= nextRow)
                {
                    nextRow = ms + 2000; double soc = L("Soc"), ins = L("Insulation"), al = L("AllowChgCurr");
                    rh.Sample("Running", pvz, pi, double.IsNaN(soc) ? -1 : soc, L("CellTempMax"), tele.AhNet, t00.AddMilliseconds(ms));
                    tl.Row(ms / 1000.0, "Replay", "", pvz, pi, double.IsNaN(soc) ? -1 : soc, double.IsNaN(ins) ? -1 : ins, double.IsNaN(al) ? -1 : al, null, null, "", 0, tele);
                }
            }
            tele.FlagChanges.Clear();
            foreach (var s in m.Signals)
            {
                if (!want.TryGetValue(s.Name, out var k)) continue;
                var x = st[k]; if (!isBms) { x.notBms = true; st[k] = x; continue; }
                double v; try { v = SignalCodec.UnpackPhys(s, data); } catch { continue; }
                if (x.n == 0) x.first = v; x.n++; x.last = v; x.lo = Math.Min(x.lo, v); x.hi = Math.Max(x.hi, v); st[k] = x;
                if (k == "Soc") lastSoc = v; if (k == "AllowChgCurr") lastAllow = v;
                if (k == "PackCurrent")
                {
                    lastI = v;
                    if (Math.Abs(v) > 1 && !double.IsNaN(lastSoc))
                    {
                        ref var d = ref dir[v > 0 ? 0 : 1]; if (d.n == 0) d.soc0 = lastSoc; d.n++; d.soc1 = lastSoc;
                        if (!double.IsNaN(lastAllow)) { d.aLo = Math.Min(d.aLo, lastAllow); d.aHi = Math.Max(d.aHi, lastAllow); if (Math.Abs(v) > lastAllow + 1) d.over++; }
                    }
                }
                if (k == "CellTempMax") { if (double.IsNaN(temp0)) temp0 = v; else if (tempWarm < 0 && v != temp0) tempWarm = ms; }
                if (Math.Abs(lastI) > 1) { var r = run[k]; r.n++; r.lo = Math.Min(r.lo, v); r.hi = Math.Max(r.hi, v); run[k] = r; }
            }
        }
        if (rh != null) { tl!.CellsRow(lastMs / 1000.0, tele); var cs = tele.CellStats(); rh.End(true, false, ""); Console.WriteLine($"[can-replay] đã ghi Lịch sử {rh.Id}: {cs.n} cell ({cs.min:0.#} … {cs.max:0.#}), {tele.Temps.Count(x => !double.IsNaN(x))} đầu dò nhiệt, {tele.Dcir.Count} lần đo DCIR, Ah sạc {tele.AhChg:F2} / xả {tele.AhDis:F2}"); }
        Console.WriteLine($"[can-replay] {total} khung trong {lastMs / 1000.0:F0} s · {bms} khung từ BMS · {ids.Count} ID BMS khác nhau");
        int bad = 0; var inv = System.Globalization.CultureInfo.InvariantCulture;
        foreach (var (k, _) in keys)
        {
            var x = st[k]; bool named = want.ContainsValue(k);
            string msg = !named ? "KHÔNG có tên tín hiệu trong hồ sơ/DBC" : x.n == 0 ? (x.notBms ? "có khung nhưng DBC ghi nút phát KHÔNG phải BMS -> nấc hv/charge sẽ bỏ qua" : "KHÔNG thấy khung nào mang tín hiệu này")
                : string.Format(inv, "{0} mẫu · đầu {1:0.##} · cuối {2:0.##} · thấp nhất {3:0.##} · cao nhất {4:0.##}", x.n, x.first, x.last, x.lo, x.hi);
            if (!named || x.n == 0) bad++;
            if (run[k].n > 0) msg += string.Format(inv, " · khi có dòng: {0:0.##}…{1:0.##}", run[k].lo, run[k].hi);
            Console.WriteLine($"  {k,-13} {msg}");
        }
        for (int q = 0; q < 2; q++) if (dir[q].n > 0) Console.WriteLine(string.Format(inv, "  dòng {0}: {1} mẫu · SOC {2:0.#} -> {3:0.#} ({4}) · mức BMS cho phép sạc {5:0.#}…{6:0.#} · số mẫu |I| > cho phép + 1: {7}", q == 0 ? "DƯƠNG" : "ÂM", dir[q].n, dir[q].soc0, dir[q].soc1, dir[q].soc1 > dir[q].soc0 ? "SẠC" : dir[q].soc1 < dir[q].soc0 ? "XẢ" : "SOC không đổi", dir[q].aLo, dir[q].aHi, dir[q].over));
        if (!double.IsNaN(temp0)) Console.WriteLine(string.Format(inv, "  nhiệt độ: giá trị đầu {0:0.#} giữ tới t = {1} (giá trị khởi động của BMS, chưa phải số đo)", temp0, tempWarm < 0 ? "hết file" : (tempWarm / 1000.0).ToString("0.0", inv) + " s"));
        Console.WriteLine(bad == 0 ? "  -> cả 9 tín hiệu đọc được từ khung thật." : $"  -> {bad} tín hiệu KHÔNG đọc được.");
        return bad == 0 ? 0 : 2;
    }

    private static readonly object _runParseLock = new();   // chạy in-process nhiều kênh: khoá lúc PARSE (dùng chung static) rồi mới tách ctx

    /// <summary>Chạy một lệnh --rig-* (subprocess, đồng bộ). Giữ nguyên hành vi cũ.</summary>
    public static int Run(List<string> a) => RunCore(a, false, null, null, false, null);

    /// <summary>Chạy chuỗi sạc/HV IN-PROCESS nhiều kênh (console --live): KHÔNG lấy link-lock, KHÔNG qua ViaDashboard — dựng ctx rồi
    /// giao cho ChargeManager (mỗi kênh một luồng, dùng chung card/E-STOP/writer/realtime/Victor). Trả ngay sau khi khởi động.
    /// Khoá lúc parse vì phần phân tích tham số dùng chung các static của RigCharge.</summary>
    public static int StartInProcess(List<string> a, ISxWriter cabWriter, Func<int, ChannelRt?> rtOf, bool cabOk, Action<int>? onDone)
    { lock (_runParseLock) return RunCore(a, true, cabWriter, rtOf, cabOk, onDone); }

    private static int RunCore(List<string> a, bool inProcess, ISxWriter? cabWriter, Func<int, ChannelRt?>? rtOf, bool cabOk, Action<int>? onDone)
    {
        int channel = int.TryParse(Arg(a, "--rig-charge"), out var chv) ? chv : 1;
        string stage = (Arg(a, "--stage") ?? "cmd").ToLowerInvariant();
        if (stage is not ("cmd" or "stop" or "clear" or "complete" or "hold" or "resume" or "jump" or "reset" or "start" or "startstop" or "pause" or "hv" or "charge")) { Console.WriteLine("--stage phải là cmd | stop | clear | complete | hold | resume | jump | reset | start | startstop | pause | hv | charge"); return 1; }
        // Mặc định từ 08/12/2026 (anh Hoài duyệt): bit 58 (DBC offline) không làm RB dừng — RB tự đọc BMS qua CANET; --stop-on-dbc-offline = dừng như trước.
        _dcIgnore = a.Contains("--stop-on-dbc-offline") ? 0 : 1L << 58;
        if (_dcIgnore != 0) Console.WriteLine("  cảnh báo DC bit 58 (DBC offline) của tủ KHÔNG làm RB dừng (RB tự đọc BMS qua CANET). Tủ tự vào Protect, cảnh báo khác, hay BMS bất thường thì vẫn dừng.");
        _sup = null; _flowNote = ""; _mode = stage; _step = (int)Num(a, "--step", 2); _stepGiven = a.Contains("--step"); _action = (byte)Num(a, "--action", 0); _nRest = Math.Clamp((int)Num(a, "--rest-steps", 1), 1, 10);
        _canLog = a.Contains("--can-log"); _insReq = ParseInsReq(a.ToArray()); _maxAh = Num(a, "--max-ah", 0); _cellCount = (int)Num(a, "--cells", 0);
        _hisId = Arg(a, "--his-id"); if (_hisId != null && !System.Text.RegularExpressions.Regex.IsMatch(_hisId, @"^[0-9A-Za-z\-]{6,40}$")) _hisId = null;   // mã lần chạy do console tạo sẵn
        _hisDir = Arg(a, "--his"); DcAlarm.LoadNames(_hisDir); _hisModel = Arg(a, "--model") ?? ""; _hisBar = Arg(a, "--barcode") ?? "";   // ghi lần chạy hv/charge vào Lịch sử console
        if (stage == "reset") { Console.WriteLine("Nấc reset đã bị KHOÁ: lệnh 0x0306 không được gửi từ RB (tủ thật từ chối cả 3 lần thử 07/12/2026, tham số chưa rõ)."); return 1; }
        if (stage is "jump" or "reset") stage = "startstop";   // dùng chung quy trình bước NGHỈ; lệnh cuối khác (0x0305 / 0x0306)
        _noAutoStop = stage == "start"; if (_noAutoStop) stage = "startstop";   // nấc start = nạp + Start, KHÔNG tự Stop (chỉ chạy qua giao diện đang giữ kết nối)
        _pauseAfter = _noAutoStop && a.Contains("--pause-after");   // Start rồi Tạm dừng ngay, giữ ở Tạm dừng (để thử Nhảy bước/Reset)
        _withPause = stage == "pause"; if (_withPause) stage = "startstop";   // nấc pause = startstop + (Tạm dừng -> Tiếp tục) ngay sau Start
        string ip = Arg(a, "--ip") ?? "192.168.1.20";
        string profPath = Arg(a, "--profile") ?? DefaultProfile;
        string limPath = Arg(a, "--limits") ?? @"D:\A9 Charger - Khảo Sát\pack-ho-so-LOCAL\vf3-ckd.json";
        string dbcPath = Arg(a, "--dbc") ?? DefaultDbc;
        _packCodeSig = Arg(a, "--pack-code") ?? "";   // tên tín hiệu mã pack BMS (yc #8) — "Msg.Sig" hoặc "Sig"
        bool go = a.Contains("--go");

        RigProfile prof; PackProfile pack; Dbc dbc;
        try { prof = RigProfile.Load(profPath); pack = PackProfile.Load(limPath); dbc = Dbc.LoadFiles(dbcPath); }
        catch (Exception ex) { Console.WriteLine($"LỖI đọc hồ sơ/DBC: {ex.Message}"); return 1; }
        try { _specLim = StepOpt.LoadLimits(limPath); } catch { _specLim = null; }
        _spec = null; _specJudge = !a.Contains("--no-spec-judge"); _dbcName = string.Join(" + ", dbcPath.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Path.GetFileName));
        if (stage is "hv" or "charge") try { _spec = SpecSet.Load(Arg(a, "--spec") ?? limPath); } catch (Exception e) { Console.WriteLine($"  Không đọc được bảng kiểm của hồ sơ model: {e.Message} -> không chạy."); return 1; }
        var L = pack.Limits;
        if (L?.OcvBefore?.Min == null || L.OcvBefore.Max == null) { Console.WriteLine($"Hồ sơ {limPath} thiếu ocvBefore -> không chạy."); return 1; }
        L.ProtV ??= L.PackV ?? (prof.VMin != null && prof.VMax != null ? new NumRange { Min = prof.VMin, Max = prof.VMax } : null);
        L.ProtPowerW ??= prof.PowerMaxW;
        double maxA = L.ChargeCurrentA ?? 0;
        double amps = Num(a, "--amps", 0);
        if (stage == "charge" && Arg(a, "--flow") == null && (amps <= 0 || maxA <= 0 || amps > maxA)) { Console.WriteLine($"Nấc charge cần --amps trong (0, {maxA}] (trần lấy từ hồ sơ)."); return 1; }
        if (stage != "hv" && L.ProtV == null) { Console.WriteLine("Thiếu ngưỡng áp bảo vệ (protV / packV / PackVoltageMin-Max) -> không gửi 0x0211."); return 1; }
        var lim = new RigLimits
        {
            Amps = stage == "charge" ? amps : 0,
            MaxSecs = Num(a, "--max-secs", stage == "charge" ? Math.Min(L.MaxSeconds ?? 600, 600) : Num(a, "--hold", 20)),
            SocTarget = stage == "charge" ? Num(a, "--soc", L.SocTargetPct ?? -1) : -1,
            VMin = L.ProtV?.Min ?? double.NaN, VMax = L.ProtV?.Max ?? double.NaN,
        };
        var cfg = new StartConfig
        {
            Kl15OffHoldMs = (long)Num(a, "--kl15-hold", 12) * 1000,   // VinFast yc #13: tắt KL15 trước, chờ 10–15 s rồi mới cắt nguồn BMS
            InsulationSettleMs = (long)Num(a, "--ins-settle", 30) * 1000,
            RestBusAfterInsulation = !a.Contains("--restbus-at-wake"),   // mặc định từ 08/12/2026 (anh Hoài duyệt): BMS chỉ đo cách điện khi chưa có rest-bus; --restbus-at-wake = trình tự cũ
            RestBusSettleMs = (long)Num(a, "--restbus-settle", 15) * 1000,   // phiên Haosen 07/12: giá trị cách điện của BMS chỉ ổn định sau ~24 s kể từ lúc thức
            OcvSettleMs = 3000,   // realtime của tủ trễ 1–2 s: cho điện áp đo tối đa 3 s để vào cửa sổ OCV (đã gặp 59 V lúc vừa HV ON, 07/12/2026)
            Channel = channel, StepGuid = Arg(a, "--guid") ?? Guid.NewGuid().ToString(), BarCode = Arg(a, "--barcode") ?? "",
            PhaseTimeoutMs = (long)Num(a, "--phase-timeout", 15) * 1000, NoFileStart = stage == "hv",
        };
        pack.ApplyLimits(cfg); cfg.Limits = L;
        if (Arg(a, "--dbc-md5") is { } md5) cfg.DbcMd5 = md5;
        if (L.InsulationMinKohm is double ik) cfg.InsulationMinKohm = ik;
        if (!(cfg.InsulationMinKohm > 0)) { Console.WriteLine($"Hồ sơ {limPath} đặt cách điện tối thiểu bằng 0 hoặc âm: không được tắt kiểm cách điện -> không chạy."); return 1; }
        if (stage != "hv")
        {
            if (stage == "startstop" && Arg(a, "--rest-flow") is { } rf)
            {   // quy trình đã soạn ở console — CHỈ nhận khi mọi bước là NGHỈ, cắt theo thời gian (tủ không xuất dòng/áp)
                TestFlow tf; try { tf = TestFlow.LoadActive(rf); if (tf.ActiveNote != "") Console.WriteLine("  [quy trình] " + tf.ActiveNote); } catch (Exception e) { Console.WriteLine($"  Không đọc được quy trình: {e.Message}"); return 1; }
                string? why = RestOnlyProblem(tf);
                if (why != null) { Console.WriteLine($"  Quy trình '{tf.Name}' KHÔNG gửi tới tủ: {why}"); Console.WriteLine("  Từ giao diện chỉ chạy được quy trình toàn bước NGHỈ; bước sạc/xả cần pack và các nấc hv/charge ở dòng lệnh."); return 1; }
                cfg.Steps = tf.Steps; _nRest = tf.Steps.Count; _flowNote = $"quy trình '{tf.Name}': " + string.Join(" → ", tf.Steps.Select(x => $"{x.Cutoffs[0].Value:F0}s"));
            }
            else if (stage == "startstop")   // chỉ một bước NGHỈ: tủ không xuất dòng, không xuất áp
                cfg.Steps = Enumerable.Range(1, _nRest).Select(k => new TestStep { Name = _nRest == 1 ? "REST" : $"REST{k}", Mode = StepMode.Rest,
                    Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = 60, Action = k == _nRest ? CutoffAction.Stop : CutoffAction.Next } } }).ToList();
            else if (Arg(a, "--flow") is { } fp)
            {
                TestFlow tf; try { tf = TestFlow.LoadActive(fp); } catch (InvalidDataException e) { Console.WriteLine($"  Quy trình KHÔNG chạy: {e.Message}"); return 1; }
                if (tf.ActiveNote != "") Console.WriteLine("  [quy trình] " + tf.ActiveNote);
                cfg.Steps = tf.Steps; _flowNote = $"quy trình '{tf.Name}' {tf.Steps.Count} bước ({string.Join(" → ", tf.Steps.Select(x => x.Mode == StepMode.Rest ? "nghỉ" : x.Current < 0 ? "xả" : "sạc"))})";
                if (tf.Steps.Count is < 1 or > 10) { Console.WriteLine("Quy trình phải có 1–10 bước -> không chạy."); return 1; }
                if (tf.Steps.Any(x => x.Mode == StepMode.Loop || x.Cutoffs.Count == 0)) { Console.WriteLine("Quy trình có bước lặp hoặc bước thiếu điều kiện cắt -> không chạy ở nấc charge."); return 1; }
                if (FlowCheck.TimeProblem(tf) is { Length: > 0 } tBad) { Console.WriteLine($"  Quy trình KHÔNG chạy: {tBad}"); return 1; }
                if (tf.Steps.FirstOrDefault(x => x.Cutoffs.Any(c => c.Type == CutoffType.Dcir)) is { } dStep) { Console.WriteLine($"  Quy trình KHÔNG chạy: bước '{dStep.Name}' cắt theo nội trở (Dcir) chưa dùng được với pack thật"); return 1; }
                if (StepOpt.Problem(tf) is { Length: > 0 } optBad) { Console.WriteLine($"  Quy trình KHÔNG chạy: {optBad}"); return 1; }
                foreach (var x in tf.Steps.Where(x => x.StopOn is { Count: > 0 }))
                    foreach (var k in x.StopOn!.Where(k => _specLim == null || !_specLim.ContainsKey(k)))
                        Console.WriteLine($"  [lựa chọn] bước '{x.Name}': mục tự dừng '{k}' đã tích nhưng hồ sơ chưa có giới hạn -> không xét mục này");
                _sup = new RigFlowSupervisor(tf.Steps);
                lim.Amps = _sup.MaxAmps; lim.SocTarget = -1;   // SOC do từng bước của quy trình quyết định
            }
            else cfg.Steps = new() { new TestStep { Name = "CC", Mode = StepMode.CC, Current = stage == "charge" ? amps : Math.Min(1, maxA > 0 ? maxA : 1),
                Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = lim.MaxSecs > 0 ? lim.MaxSecs : 600, Action = CutoffAction.Stop } } } };
            if (cfg.Steps.Any(s => Math.Abs(s.Current) > maxA) && (maxA > 0 || _sup != null)) { Console.WriteLine($"Quy trình có bước vượt trần dòng của hồ sơ ({maxA} A) -> không chạy."); return 1; }
        }
        var adv = SxWrite.SetAdvStepInfo(AdvStepInfo.From(cfg.Limits, cfg.Steps, cfg.StepGuid, cfg.DbcMd5, cfg.RecordMs));
        var add = cfg.Steps.Count > 0 ? SxWrite.AddStep(cfg.StepGuid, 1, cfg.Steps) : Array.Empty<byte>();

        Console.WriteLine($"[rig-charge] kênh {channel}, nấc {stage.ToUpperInvariant()}, tủ {ip}:10001");
        Console.WriteLine($"  hồ sơ rest-bus: {profPath} ({prof.Frames.Count} khung) · giới hạn: {limPath} · DBC: {dbcPath}");
        Console.WriteLine($"  OCV cho phép [{cfg.OcvLow}-{cfg.OcvHigh}] V · cách điện ≥ {cfg.InsulationMinKohm} kΩ · bảo vệ áp [{lim.VMin}-{lim.VMax}] V · MD5 DBC {(cfg.DbcMd5.Length > 0 ? "có" : "KHÔNG gửi")}");
        Console.WriteLine(stage switch
        {
            "hold" => "  SẼ GỬI tới tủ: CHỈ 0x0303 Tạm dừng cho kênh này -> theo dõi 8 s. KHÔNG relay, KHÔNG CAN, KHÔNG nạp bước, KHÔNG Start.",
            "resume" => "  SẼ GỬI tới tủ: CHỈ 0x0304 Tiếp tục cho kênh này -> theo dõi 8 s. KHÔNG relay, KHÔNG CAN, KHÔNG nạp bước, KHÔNG Start.",
            "complete" => "  SẼ GỬI tới tủ: CHỈ 0x030D đánh dấu hoàn thành cho kênh này -> theo dõi 8 s. KHÔNG relay, KHÔNG CAN, KHÔNG nạp bước, KHÔNG Start.",
            "clear" => "  SẼ GỬI tới tủ: CHỈ 0x0310 xoá lỗi cho kênh này -> theo dõi 8 s. KHÔNG relay, KHÔNG CAN, KHÔNG nạp bước, KHÔNG Start.",
            "stop" => "  SẼ GỬI tới tủ: CHỈ 0x0302 Stop cho kênh này -> theo dõi 8 s. KHÔNG relay, KHÔNG CAN, KHÔNG nạp bước, KHÔNG Start.",
            "cmd" => $"  SẼ GỬI tới tủ: 0x0211 ({adv.Length} B) -> chờ trả lời -> 0x0202 ({add.Length} B) -> chờ trả lời. KHÔNG relay, KHÔNG CAN, KHÔNG 0x0301.",
            "startstop" when _mode == "jump" => $"  SẼ GỬI tới tủ: CHỈ 0x0305 nhảy tới bước {_step} của quy trình RB vừa Start trên kênh này -> theo dõi 8 s. Chỉ gửi khi quy trình đang chạy/tạm dừng (kênh Dừng/Hoàn tất/Lỗi: từ chối tại chỗ). KHÔNG relay, KHÔNG CAN.",
            "startstop" when _mode == "reset" => $"  SẼ GỬI tới tủ: 0x0211 ({adv.Length} B) -> 0x0202 ({add.Length} B, {_nRest} bước NGHỈ) -> 0x0306 Reset quy trình (bước 1, action={_action}) -> theo dõi 8 s. Trước đó 0x0303 Tạm dừng nếu kênh chưa tạm dừng. Chỉ gửi khi quy trình đang chạy/tạm dừng (kênh Dừng/Hoàn tất/Lỗi: từ chối tại chỗ). KHÔNG relay, KHÔNG CAN.",
            "startstop" => $"  SẼ GỬI tới tủ: 0x0211 ({adv.Length} B) -> 0x0202 ({add.Length} B, {(_flowNote != "" ? _flowNote : _nRest + " bước NGHỈ 60 s")}) -> 0x0301 Start{(_withPause ? " -> 0x0303 Tạm dừng -> 4 s -> 0x0304 Tiếp tục" : "")} {(_pauseAfter ? " -> 0x0303 Tạm dừng ngay -> theo dõi 5 s. KHÔNG tự Stop (bấm Stop khi xong)." : _noAutoStop ? " -> theo dõi 5 s. KHÔNG tự Stop (bấm Stop khi xong)." : $" -> theo dõi {Num(a, "--hold", 10):F0}s -> 0x0302 Stop -> theo dõi 8 s.")} KHÔNG relay, KHÔNG CAN. Bước nghỉ không xuất dòng/áp.",
            "hv" => $"  SẼ LÀM: crash-PWM -> BMS+ -> KL15 -> {(cfg.RestBusAfterInsulation ? "cách điện (BMS tự đo, chưa có rest-bus) -> rest-bus" : "rest-bus -> cách điện")} -> R1/C1 -> HvReq -> chờ HV ON -> so OCV -> GIỮ {lim.MaxSecs:F0}s -> cắt có trình tự. KHÔNG gửi lệnh nào xuống tủ.",
            _ when _sup != null => $"  SẼ LÀM: như nấc hv, rồi 0x0211 ({adv.Length} B) -> 0x0202 ({add.Length} B) -> 0x0301; chạy {_flowNote}, dòng lớn nhất {lim.Amps} A; PC xét SOC của BMS để gửi 0x0305 nhảy bước{(RigFlowSupervisor.Needed(cfg.Steps) ? "" : " (quy trình này không có điều kiện cắt SOC phía PC)")}; dừng khi hết quy trình hoặc {lim.MaxSecs:F0}s hoặc có điều kiện dừng. Đường nhiều bước CHƯA chạy với pack thật.",
            _ => $"  SẼ LÀM: như nấc hv, rồi 0x0211 ({adv.Length} B) -> 0x0202 ({add.Length} B) -> 0x0301; sạc {amps} A, dừng khi SOC ≥ {lim.SocTarget} % hoặc {lim.MaxSecs:F0}s hoặc có điều kiện dừng.",
        });
        if (stage is "hv" or "charge")
        {   // kiểm NGAY TRÊN GIẤY (không mở thiết bị): hồ sơ + DBC có đủ tên tín hiệu mà chuỗi HV cần không. Chỉ in khoá, không in tên tín hiệu.
            var need = new (string key, string suffix, bool must)[] { ("PackVoltage", "HVPackVol_MEAS", false), ("PackCurrent", "PackCur_MEAS", false), ("Soc", "SocActual_EST", false), ("AllowChgCurr", "AllowChgCurr", false), ("CellTempMax", "MaxCellTemp", false) }.Concat(MustSignals.Select(m => (m.key, m.suffix, must: true))).ToArray();
            var miss = need.Where(n => prof.Name(dbc, n.key, n.suffix) is not { } nm || !dbc.Messages.Any(m => m.Sig(nm) != null)).ToList();
            Console.WriteLine($"  tín hiệu BMS cần đọc/ghi: {need.Length - miss.Count}/{need.Length} tìm thấy trong DBC" + (miss.Count > 0 ? " · THIẾU: " + string.Join(", ", miss.Select(n => n.key + (n.must ? " (bắt buộc)" : ""))) : ""));
            Console.WriteLine($"  rest-bus: {prof.Frames.Count} khung · CANET {(channel <= 2 ? "10.227.234.5" : "10.227.234.6")}:{(channel % 2 == 1 ? 4001 : 4003)} · dừng khi: BMS im > {lim.BmsSilentMs} ms, HV không còn ON, HVIL hở, quá dòng/áp, tủ báo lỗi, hết {lim.MaxSecs:F0}s, E-STOP, Ctrl+C");
            if (miss.Any(n => n.must)) { Console.WriteLine("  -> thiếu tín hiệu bắt buộc: không chạy."); return 1; }
            if (SpecSet.MissingSignal(_spec ?? new(), cfg.Steps, dbc) is { Length: > 0 } noSig) { Console.WriteLine($"  KHÔNG chạy: {noSig}"); return 1; }
            if (SignalCatalog.MissingCommon(cfg.Steps, prof, dbc) is { Length: > 0 } noCom) { Console.WriteLine($"  KHÔNG chạy: {noCom}"); return 1; }
            if (_spec != null) Console.WriteLine($"  bảng kiểm: {_spec.Count(x => x.On && (x.Min != null || x.Max != null))} mục có giới hạn / {_spec.Count(x => x.On)} mục · {(_specJudge ? "mục không đạt làm cả lần chạy FAIL" : "chỉ ghi nhận, không xét vào kết quả")}");
            if (stage == "charge" && miss.Any(n => n.key is "Soc" or "PackCurrent")) Console.WriteLine("  !! thiếu SOC/dòng từ BMS: nấc charge sẽ không tự dừng theo SOC và không so được dòng BMS.");
        }
        var busy = System.Diagnostics.Process.GetProcesses().Select(p => { try { return p.ProcessName; } catch { return ""; } })
            .Where(n => n.Contains("HSBT", StringComparison.OrdinalIgnoreCase) || n.Contains("SystemPlatform", StringComparison.OrdinalIgnoreCase)).Distinct().ToList();
#if RB_DAQNAVI && RB_SERIAL
        if (inProcess && ChargeManager.SimShared != null) busy.Clear();   // mô phỏng (--sim-charge2): tủ, CANET, rơ-le, E-STOP đều giả, không tranh chấp tủ thật. Lần chạy thật vẫn bị chặn.
#endif
        if (busy.Count > 0) { Console.WriteLine($"  ĐANG CHẠY phần mềm gốc ({string.Join(", ", busy)}) -> không chạy song song. Tắt nó trước."); return 2; }
        if (_hisDir != null && _hisModel == "" && _hisBar != "") _hisModel = RigHis.ModelOf(_hisDir, _hisBar);   // tự nhận model theo mẫu mã sản xuất của trang Model pack
        if (stage is "hv" or "charge") Console.WriteLine(_hisDir != null ? $"  ghi Lịch sử console: {_hisDir} · model \"{_hisModel}\" · mã sản xuất \"{_hisBar}\"" : "  KHÔNG ghi Lịch sử console (thêm --his <thư mục console> --model <tên> --barcode <mã> để ghi)");
        if (!go) { Console.WriteLine("  (chưa có --go: chỉ in kế hoạch, không mở thiết bị nào)"); return 0; }
#if RB_DAQNAVI && RB_SERIAL
        if (inProcess)
        {   // IN-PROCESS nhiều kênh: chỉ nấc hv/charge; KHÔNG link-lock (Dashboard giữ kết nối), KHÔNG ViaDashboard. Dựng ctx riêng rồi giao ChargeManager.
            if (stage is not ("hv" or "charge")) { Console.WriteLine("  in-process chỉ dùng cho nấc hv/charge."); return 1; }
            var ictx = new ChargeCtx { Channel = channel, Stage = stage, Ip = ip, Prof = prof, Dbc = dbc, Cfg = cfg, Lim = lim,
                NoCrash = a.Contains("--no-crash"), HoldMs = (long)Num(a, "--hold", 10) * 1000, VictorArg = Arg(a, "--victor"),
                InsReq = _insReq, MaxAh = _maxAh, CellCount = _cellCount, CanLog = _canLog, DcIgnore = _dcIgnore, Sup = _sup, SpecLim = _specLim, Spec = _spec, SpecJudge = _specJudge, DbcName = _dbcName,
                HisDir = _hisDir, HisId = _hisId, HisModel = _hisModel, HisBar = _hisBar };
            var rr = ChargeManager.Start(ictx, cabWriter!, rtOf!, cabOk, onDone);
            Console.WriteLine(rr.ok ? $"  [in-process] đã khởi động {rr.msg}" : $"  [in-process] KHÔNG khởi động được: {rr.msg}");
            return rr.ok ? 0 : 2;
        }
#endif
        if (stage is "hv" or "charge")
        {
            _linkLock = CabinetLinkLock.TryHold();
            if (_linkLock == null) { Console.WriteLine("  Một tiến trình RB khác đang giữ kết nối tủ (khoá rb-cabinet-link) -> không chạy."); return 2; }
        }
        var via = ViaDashboard((int)Num(a, "--via-port", 8080), channel, stage, ip, cfg, adv, add, (long)Num(a, "--hold", 10) * 1000);
        if (via != null) return via.Value;
        if (_mode is "jump" or "reset") { Console.WriteLine($"  Nấc {_mode} chỉ chạy khi giao diện theo dõi đang mở và giữ kết nối tới tủ -> không gửi."); return 2; }
        if (_noAutoStop) { Console.WriteLine("  Nấc start (không tự Stop) chỉ chạy khi giao diện theo dõi đang mở và giữ kết nối tới tủ -> không gửi."); return 2; }
#if RB_DAQNAVI && RB_SERIAL
        return RunHw(channel, stage, ip, prof, dbc, cfg, lim, adv, add, Arg(a, "--victor"), a.Contains("--no-crash"), (long)Num(a, "--hold", 10) * 1000);
#else
        Console.WriteLine("  cần build -p:RbDaqnavi=true -p:RbSerial=true"); return 1;
#endif
    }

    private static bool _withPause, _noAutoStop, _pauseAfter, _stepGiven;
    private static string _flowNote = "";
    /// <summary>null nếu quy trình chỉ gồm bước NGHỈ cắt theo thời gian (loại đã chạy thật trên tủ); ngược lại trả lý do.</summary>
    public static string? RestOnlyProblem(TestFlow f)
    {
        if (f.Steps.Count is < 1 or > 10) return $"phải có 1–10 bước (đang có {f.Steps.Count})";
        for (int i = 0; i < f.Steps.Count; i++)
        {
            var st = f.Steps[i];
            if (st.Mode != StepMode.Rest) return $"bước {i + 1} '{st.Name}' là {st.Mode} (không phải NGHỈ)";
            if (st.Rules is { Count: > 0 }) return $"bước {i + 1} có điều kiện theo tín hiệu — phải chạy có pack để đọc BMS";
            if (st.Ranges is { Count: > 0 }) return $"bước {i + 1} có điều kiện ngoài khoảng — phải chạy có pack để đọc BMS";
            if (st.Cutoffs.Count != 1) return $"bước {i + 1} phải có đúng 1 điều kiện cắt theo thời gian";
            var c = st.Cutoffs[0];
            if (c.Type != CutoffType.Time || c.Cmp != Cmp.Ge) return $"bước {i + 1}: điều kiện cắt phải là Time >= giây";
            if (c.Value < 1 || c.Value > 3600) return $"bước {i + 1}: thời gian phải từ 1 đến 3600 s";
            if (c.Action == CutoffAction.JumpTo) return $"bước {i + 1}: JumpTo chưa chạy thật trên tủ";
        }
        if (f.Steps[^1].Cutoffs[0].Action != CutoffAction.Stop) return "bước cuối phải có hành động Stop";
        return null;
    }
    private static RigFlowSupervisor? _sup;
    private static Dictionary<string, (double? min, double? max)>? _specLim;
    /// <summary>--ins-req ID:BYTE:MASK:GIÂY (hex:thập phân:hex:giây) — xung yêu cầu trên một khung rest-bus: bật các bit MASK ở byte BYTE trong GIÂY giây (dạng 5 ô ID:BYTE:MASK:TRỄ:GIÂY: xoá bit trong TRỄ giây đầu rồi mới bật)
    /// kể từ lúc rest-bus chạy, sau đó xoá. Không có tuỳ chọn = phát đúng như hồ sơ. ID/bit do người chạy cấp, không nằm trong mã.</summary>
    private static (uint id, int idx, byte mask, long ms, long delay)? _insReq;
    public static (uint id, int idx, byte mask, long ms, long delay)? ParseInsReq(string[] a)
    {
        int i = Array.IndexOf(a, "--ins-req"); if (i < 0 || i + 1 >= a.Length) return null;
        var t = a[i + 1].Split(':'); if (t.Length is not (4 or 5)) throw new ArgumentException("--ins-req cần dạng ID:BYTE:MASK:GIÂY hoặc ID:BYTE:MASK:TRỄ:GIÂY, ví dụ 217:1:40:15");
        double delay = t.Length == 5 ? double.Parse(t[3], System.Globalization.CultureInfo.InvariantCulture) : 0; if (delay < 0 || delay > 600) throw new ArgumentException("--ins-req: TRỄ 0..600 s");
        uint id = Convert.ToUInt32(t[0], 16); int idx = int.Parse(t[1]); byte mask = Convert.ToByte(t[2], 16); double secs = double.Parse(t[^1], System.Globalization.CultureInfo.InvariantCulture);
        if (idx < 1 || idx > 7 || mask == 0 || secs <= 0 || secs > 120) throw new ArgumentException("--ins-req: BYTE 1..7, MASK khác 0, GIÂY 0..120");
        return (id, idx, mask, (long)(secs * 1000), (long)(delay * 1000));
    }
    /// <summary>Áp xung yêu cầu lên dữ liệu khung: trong thời gian xung bật bit, hết xung xoá bit. Trả true nếu đang bật.</summary>
    public static bool ApplyInsReq((uint id, int idx, byte mask, long ms, long delay) r, byte[] d, long sinceMs)
    {
        if (r.idx >= d.Length) return false; bool on = sinceMs >= r.delay && sinceMs < r.delay + r.ms;
        d[r.idx] = on ? (byte)(d[r.idx] | r.mask) : (byte)(d[r.idx] & ~r.mask); return on;
    }
    private static double _maxAh; private static int _cellCount;
    /// <summary>Yêu cầu dừng có trình tự cho MỘT kênh (console/WMS đặt file; luồng kênh thấy thì tự dừng). Mỗi kênh một file.</summary>
    public static string StopReqPath(int ch) => Path.Combine(Path.GetTempPath(), $"rb-rig-stop-ch{ch}.req");
    private static bool _canLog;            // --can-log: ghi mọi khung BMS của lần chạy vào can.csv trong thư mục Lịch sử
    public const string DefaultProfile = @"C:\RnB\rnbc-r059-hwtest\hwtest\profiles\vf3-ckd.json", DefaultDbc = @"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc";
    /// <summary>Tín hiệu DBC phải có thì chuỗi đóng HV mới chạy được (khoá hồ sơ, hậu tố tên).</summary>
    public static readonly (string key, string suffix)[] MustSignals = { ("HvSts", "HVOnOff_STS"), ("SysSts", "Sys_STS"), ("Hvil", "HVIL_STS"), ("Insulation", "PackInsuRes"), ("HvReq", "HVOnOff_REQ") };
    private static List<SpecItem>? _spec; private static bool _specJudge = true; private static string _dbcName = "";
    private static string _packCodeSig = "";   // tên tín hiệu mã pack BMS (--pack-code); rỗng = không kiểm
    private static long _dcIgnore;          // bit cảnh báo DC của tủ được được cho qua (mặc định bit 58 DBC offline; --stop-on-dbc-offline để dừng)
    private static FileStream? _linkLock;   // giữ tới khi tiến trình thoát
    private static string? _hisDir, _hisId; private static string _hisModel = "", _hisBar = "";
    private static string _mode = ""; private static int _step = 2, _nRest = 1; private static byte _action;
    /// <summary>GUID quy trình vừa Start/Reset của từng kênh — lệnh Nhảy bước (0x0305) cần đúng GUID đang chạy.</summary>
    private static string FlowFile(int ch) => Path.Combine(Path.GetTempPath(), $"rb-lastflow-ch{ch}.txt");

    /// <summary>Đo 07/12/2026: sau khi bấm Start trên tủ, phần động lực mất ~2 phút mới sẵn sàng; gửi 0x0301 sớm -> tủ từ chối mã 12.
    /// Sẵn sàng = module DC của kênh có truyền thông, trạng thái làm việc 0, bus đã lên. Trả 0 nếu sẵn sàng.</summary>
    private static readonly object _gdbLock = new();
    private static int CabinetReady(string ip, int channel)
    {
        // Nhiều kênh trong một tiến trình: hỏi LẦN LƯỢT (khoá) + thử lại. Thực đo 09/12/2026: hai kênh cùng mở cổng 10004 một lúc,
        // tủ chỉ trả lời một bên -> kênh kia báo "không đọc được trạng thái module DC" và không chạy.
        SxGdb.DcModule? mod = null;
        lock (_gdbLock)
        {
            for (int k = 0; k < 3 && mod == null; k++)
            {
                if (k > 0) System.Threading.Thread.Sleep(700);
                using var gdb = new SxTcp();
                var dcm = gdb.Connect(ip, 10004) ? gdb.ReadIds(SxCmd.GdbDcModule) : null;
                mod = dcm == null ? null : SxGdb.DecodeDcModule(SxGdb.PayloadFromBody(dcm)).FirstOrDefault(m => m.Module == channel);
            }
        }
        if (mod == null) { Console.WriteLine("  Không đọc được trạng thái module DC (cổng 10004) -> không gửi Start."); return 1; }
        Console.WriteLine($"  module DC kênh {channel}: truyền thông={mod.CommStatus} trạng thái={mod.WorkState} Vbus={mod.BusVolt:F0} V");
        if (mod.CommStatus != 0 || mod.WorkState != 0 || mod.BusVolt < 900)
        { Console.WriteLine("  TỦ CHƯA SẴN SÀNG (phần động lực chưa bật xong hoặc đang khởi động) -> không gửi lệnh. Chờ ~2 phút sau khi bấm Start trên tủ rồi chạy lại."); return 2; }
        return 0;
    }

    /// <summary>Nếu giao diện theo dõi đang chạy trên máy này thì nó đang giữ kết nối tới tủ -> chuyển chuỗi lệnh cho nó gửi
    /// (một kết nối duy nhất, vẫn qua E-STOP). Trả null nếu không có giao diện nào đang chạy.</summary>
    private static int? ViaDashboard(int port, int channel, string stage, string ip, StartConfig cfg, byte[] adv, byte[] add, long holdMs)
    {
        using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromMilliseconds(800) };
        try { using var r = http.GetAsync($"http://localhost:{port}/api/state").GetAwaiter().GetResult(); if (!r.IsSuccessStatusCode) return null; }
        catch { return null; }
        if (stage is "hv" or "charge")
        {   // console thấy khoá rb-cabinet-link thì tự nhả kết nối tủ; chờ nó báo đã nhả rồi mới chạy
            long end = Environment.TickCount64 + 12000;
            while (Environment.TickCount64 < end)
            {
                try { var js = http.GetStringAsync($"http://localhost:{port}/api/state").GetAwaiter().GetResult(); if (js.Contains("\"Connected\":false")) { Console.WriteLine($"  Giao diện (cổng {port}) đã nhả kết nối tủ -> chạy nấc {stage}; giao diện hiển thị trạng thái lần chạy này."); System.Threading.Thread.Sleep(800); return null; } }
                catch { return null; }
                System.Threading.Thread.Sleep(400);
            }
            Console.WriteLine($"  Giao diện theo dõi (cổng {port}) không nhả kết nối tủ sau 12 s -> không chạy nấc {stage}."); return 2;
        }
        Console.WriteLine($"  Giao diện theo dõi đang chạy (cổng {port}) -> gửi lệnh qua kết nối của nó.");
        if (stage == "startstop" && _mode != "jump") { int rc = CabinetReady(ip, channel); if (rc != 0) return rc; }
        short ch = (short)channel; var chl = Convert.ToHexString(SxWrite.ChannelList(ch));
        var steps = new List<Dashboard.CmdStep>();
        string his = Guid.NewGuid().ToString();   // mã lịch sử của lần chạy; Reset phải gửi lại đúng mã của lần Start (BTS.cs:195476)
        void Add(SxCmd c, string hex, string label, int watch = 0, bool always = false, long ack = 0)
            => steps.Add(new Dashboard.CmdStep { Cmd = (ushort)c, PayloadHex = hex, Label = label, WatchMs = watch, Always = always, AckMs = (int)(ack > 0 ? ack : cfg.AckTimeoutMs) });
        switch (stage)
        {
            case "stop": Add(SxCmd.Stop, chl, "Stop", 8000); break;
            case "clear": Add(SxCmd.ClearFault, chl, "xoá lỗi", 8000); break;
            case "complete": Add(SxCmd.MarkComplete, chl, "đánh dấu hoàn thành", 8000); break;
            case "startstop" when _mode == "jump":
            {
                string g = File.Exists(FlowFile(channel)) ? File.ReadAllLines(FlowFile(channel)).FirstOrDefault()?.Trim() ?? "" : "";
                if (g.Length == 0) { Console.WriteLine($"  Chưa có quy trình nào được Start/Reset cho kênh {channel} từ RB -> không biết GUID để nhảy bước."); return 2; }
                Add(SxCmd.Jump, Convert.ToHexString(SxWrite.Goto(g, _step, ch)), $"Nhảy tới bước {_step}", 8000); break;
            }
            case "startstop" when _mode == "reset":
                // Phần mềm gốc: Tạm dừng kênh trước rồi mới nạp lại bước và gửi 0x0306 (BTS.cs:7797-7810).
                Add(SxCmd.Pause, chl, "Tạm dừng", 2000); steps[^1].SkipIfStatus = "Pause";
                Add(SxCmd.SetAdvStepInfo, Convert.ToHexString(adv), "nạp ngưỡng"); Add(SxCmd.AddStep, Convert.ToHexString(add), "nạp bước");
                { var fl = File.Exists(FlowFile(channel)) ? File.ReadAllLines(FlowFile(channel)) : Array.Empty<string>();
                  if (fl.Length < 2 || fl[1].Trim().Length == 0) { Console.WriteLine($"  Chưa có mã lịch sử của lần Start kênh {channel} từ RB -> không Reset được (Start lại từ RB trước)."); return 2; }
                  his = fl[1].Trim(); }
                Add(SxCmd.ResetStep, Convert.ToHexString(SxWrite.ResetStep(cfg.StepGuid, _step > 0 && _stepGiven ? _step : 1, _action, his, ch)), "Reset quy trình", 8000, false, 30000);
                break;
            case "hold": Add(SxCmd.Pause, chl, "Tạm dừng", 8000); break;
            case "resume": Add(SxCmd.Continue, chl, "Tiếp tục", 8000); break;
            case "cmd":
                Add(SxCmd.SetAdvStepInfo, Convert.ToHexString(adv), "nạp ngưỡng"); Add(SxCmd.AddStep, Convert.ToHexString(add), "nạp bước", 3000); break;
            default:   // startstop (+ tạm dừng/tiếp tục)
                Add(SxCmd.SetAdvStepInfo, Convert.ToHexString(adv), "nạp ngưỡng"); Add(SxCmd.AddStep, Convert.ToHexString(add), "nạp bước");
                Add(SxCmd.FileStart, Convert.ToHexString(SxWrite.FileStart(cfg.StepGuid, 1, his, ch)), "Start", _pauseAfter ? 0 : _noAutoStop ? 5000 : _withPause ? 0 : (int)holdMs, false, cfg.StartAckTimeoutMs);
                if (_pauseAfter) Add(SxCmd.Pause, chl, "Tạm dừng", 5000);
                if (_noAutoStop) break;
                if (_withPause) { Add(SxCmd.Pause, chl, "Tạm dừng", 4000); Add(SxCmd.Continue, chl, "Tiếp tục", (int)holdMs); }
                Add(SxCmd.Stop, chl, "Stop", 8000, true);
                break;
        }
        var script = new Dashboard.CmdScript { Ch = channel, Steps = steps, DenyStatus = _mode is "jump" or "reset" ? new() { "Disconnect", "Stop", "Complete", "ErrRestart" } : new() };
        using var http2 = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(180) };
        using var rq = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Post, $"http://localhost:{port}/api/run");
        rq.Headers.Add("X-RB-Cmd", "1");
        rq.Content = new System.Net.Http.StringContent(System.Text.Json.JsonSerializer.Serialize(script), System.Text.Encoding.UTF8, "application/json");
        try
        {
            string txt;
            if (Dashboard.InProcOp) txt = Dashboard.RunScriptInProc(script);   // thao tác của chính console: trao thẳng, không qua cổng HTTP đã khóa (lỗi từ d3a3f9c: Stop/xoá lỗi/Start không pack đều bị 403)
            else { using var rs = http2.Send(rq); txt = new System.IO.StreamReader(rs.Content.ReadAsStream(), System.Text.Encoding.UTF8).ReadToEnd(); }
            Console.Write(txt);
            bool ok = txt.Contains("KẾT QUẢ: OK");
            if (ok && stage == "startstop" && _mode != "jump") { try { File.WriteAllText(FlowFile(channel), cfg.StepGuid + Environment.NewLine + his); } catch { } }
            return ok ? 0 : 3;
        }
        catch (Exception ex) { Console.WriteLine($"  !! không gọi được giao diện: {ex.Message}"); return 3; }
    }
#if RB_DAQNAVI && RB_SERIAL
    // shared != null: chạy IN-PROCESS nhiều kênh — dùng E-STOP/guard, card, writer tủ, realtime, Victor DÙNG CHUNG (không tự mở, không tự dọn chung).
    // shared == null: đường subprocess cũ — tự mở mọi thứ như trước (không hồi quy). ctx != null: tham số riêng của kênh thay cho static.
    private static int RunHw(int channel, string stage, string ip, RigProfile prof, Dbc dbc, StartConfig cfg, RigLimits lim, byte[] adv, byte[] add, string? victorArg, bool noCrash, long holdMs = 10000, RigShared? shared = null, ChargeCtx? ctx = null)
    {
        SerialEstop? estop = null; SafetyGuard guard;
        if (shared != null) guard = shared.Guard;   // E-STOP/guard dùng chung, đã ARM ở ChargeManager
        else
        {
            estop = new SerialEstop(); guard = new SafetyGuard(estop);
            System.Threading.Thread.Sleep(300);
            Console.WriteLine($"  E-STOP nhả/an toàn = {estop.EstopOk}");
            if (!guard.Arm()) { Console.WriteLine("  KHÔNG ARM (E-STOP) -> dừng. [fail-safe]"); estop.Dispose(); return 2; }
        }

        SxTcpWriter? ownWriter = shared == null ? new SxTcpWriter(ip) : null;
        ISxWriter writer = (ISxWriter?)ownWriter ?? shared!.CabWriter;   // shared: kết nối tủ dùng chung (LockedSxWriter)
        ChannelRt? rt = null; long rtAt = -1; var cap = new List<byte>(); ChannelRt? lastSharedRt = null;
        long t0 = Environment.TickCount64; long Now() => Environment.TickCount64 - t0;
        using var cts = new CancellationTokenSource(); SxLifesync? life = null;
        if (shared == null)   // tự nghe UDP 10000; shared: giao diện (Dashboard) nghe chung rồi demux theo kênh
        {
            try { life = new SxLifesync(10000); _ = life.Listen((_, dg) => { lock (cap) cap.AddRange(dg); }, cts.Token); }
            catch (Exception ex) { Console.WriteLine($"  KHÔNG mở được UDP 10000 ({ex.Message}) -> không có realtime của tủ."); if (stage != "hv") { ownWriter?.Dispose(); estop?.Dispose(); return 1; } }
        }
        long nextLife = 0, nextRt = 0;
        void Cabinet()
        {
            long now = Now();
            if (shared != null)
            {   // realtime dùng chung: đổi tham chiếu = có bản mới -> ghi nhận mốc theo đồng hồ của luồng kênh này
                var c = shared.RtOf(channel);
                if (c != null && !ReferenceEquals(c, lastSharedRt)) { lastSharedRt = c; rt = c; rtAt = now; }
                return;
            }
            if (now >= nextLife) { try { ownWriter!.LifeSync(); } catch { } nextLife = now + 3000; }
            if (now >= nextRt)
            {
                nextRt = now + 1000; byte[] b; lock (cap) { b = cap.ToArray(); cap.Clear(); }
                var c = SxRealtime.Scan(b).Where(m => m.Cmd == 0x1001).SelectMany(SxRealtime.Decode1001).LastOrDefault(x => x.Ch == channel);
                if (c != null) { rt = c; rtAt = now; }
            }
        }
        try
        {
            bool needCab = stage != "hv";
            bool cabOk = shared != null ? shared.CabOk : ownWriter!.Connect();
            Console.WriteLine($"  tủ {ip}:10001 = {(cabOk ? "đã nối" : "KHÔNG nối")}");
            if (!cabOk && needCab) return 1;
            if (cabOk) { long tw = Now(); while (Now() - tw < 4000 && guard.WriteAllowed()) { Cabinet(); System.Threading.Thread.Sleep(50); } }
            Console.WriteLine(rt != null ? $"  realtime kênh {channel}: {rt.StatusName} V={rt.V:F2} I={rt.I:F2} DC=0x{rt.DcAlarm:X} AC=0x{rt.AcAlarm:X} event={rt.EventLog}" : "  CHƯA nhận realtime của tủ.");
            if (needCab && rt == null) { Console.WriteLine("  Không có realtime -> không gửi lệnh ghi."); return 1; }

            if (stage is "startstop" or "charge") { int rc = shared?.CabinetReadyFn != null ? shared.CabinetReadyFn(channel) : CabinetReady(ip, channel); if (rc != 0) return rc; }

            if (stage is "stop" or "clear" or "complete" or "hold" or "resume")
            {
                var gw = new GuardedWriter(writer, guard);
                SxAck? ack = null; long ts = Now();
                ushort one = stage switch { "stop" => (ushort)SxCmd.Stop, "clear" => (ushort)SxCmd.ClearFault, "hold" => (ushort)SxCmd.Pause, "resume" => (ushort)SxCmd.Continue, _ => (ushort)SxCmd.MarkComplete }; string nm = stage switch { "stop" => "Stop", "clear" => "xoá lỗi", "hold" => "Tạm dừng", "resume" => "Tiếp tục", _ => "đánh dấu hoàn thành" };
                try
                {
                    byte sn = gw.Send(one, SxWrite.ChannelList((short)channel));
                    Console.WriteLine($"  -> 0x{one:X4} {nm} sn={sn}");
                    while (ack == null && Now() - ts < cfg.AckTimeoutMs && guard.WriteAllowed()) { Cabinet(); ack = gw.Poll(one, sn); if (ack == null) System.Threading.Thread.Sleep(20); }
                }
                catch (Exception ex) when (ex is System.IO.IOException or System.Net.Sockets.SocketException or ObjectDisposedException or InvalidOperationException)
                { Console.WriteLine($"  !! MẤT KẾT NỐI tới tủ khi gửi/chờ {nm}: {ex.Message}"); return 3; }
                Console.WriteLine(ack == null ? "  <- KHÔNG trả lời" : $"  <- 0x{one:X4} {ack} sau {Now() - ts} ms");
                string last = ""; long te = Now();
                while (Now() - te < 8000)
                {
                    Cabinet(); string cur = rt != null ? $"{rt.StatusName} V={rt.V:F2} I={rt.I:F3} DC=0x{rt.DcAlarm:X} AC=0x{rt.AcAlarm:X} step={rt.StepId}/{rt.StepNum}" : "";
                    if (cur != last) { Console.WriteLine($"  [sau {nm} +{(Now() - te) / 1000.0:F1}s] {cur}"); last = cur; }
                    System.Threading.Thread.Sleep(100);
                }
                return ack is { Ok: true } ? 0 : 3;
            }

            if (stage == "cmd")
            {
                var gw = new GuardedWriter(writer, guard);
                foreach (var (cmd, payload) in new[] { ((ushort)SxCmd.SetAdvStepInfo, adv), ((ushort)SxCmd.AddStep, add) })
                {
                    byte sn = gw.Send(cmd, payload); long ts = Now(); SxAck? ack = null;
                    Console.WriteLine($"  -> 0x{cmd:X4} sn={sn} ({payload.Length} B)");
                    while (ack == null && Now() - ts < cfg.AckTimeoutMs && guard.WriteAllowed()) { Cabinet(); ack = gw.Poll(cmd, sn); if (ack == null) System.Threading.Thread.Sleep(20); }
                    Console.WriteLine(ack == null ? $"  <- KHÔNG trả lời sau {(Now() - ts) / 1000}s -> dừng." : $"  <- 0x{cmd:X4} {ack} sau {Now() - ts} ms");
                    if (ack is not { Ok: true }) return 3;
                }
                long te = Now(); while (Now() - te < 3000) { Cabinet(); System.Threading.Thread.Sleep(50); }
                Console.WriteLine(rt != null ? $"  sau khi nạp: {rt.StatusName} V={rt.V:F2} I={rt.I:F2} DC=0x{rt.DcAlarm:X} step={rt.StepId}/{rt.StepNum}" : "");
                Console.WriteLine("  KẾT QUẢ nấc cmd: tủ NHẬN 0x0211 và 0x0202.");
                return 0;
            }

            if (stage == "startstop")
            {
                var gw = new GuardedWriter(writer, guard);
                string his = Guid.NewGuid().ToString();
                string Rt() => rt != null ? $"{rt.StatusName} V={rt.V:F2} I={rt.I:F3} DC=0x{rt.DcAlarm:X} AC=0x{rt.AcAlarm:X} step={rt.StepId}/{rt.StepNum} event={rt.EventLog}" : "(không có realtime)";
                SxAck? SendWait(ushort cmd, byte[] payload, long tmo)
                {
                    long ts = Now(); SxAck? ack = null;
                    try
                    {
                        byte sn = gw.Send(cmd, payload);
                        Console.WriteLine($"  -> 0x{cmd:X4} sn={sn} ({payload.Length} B)");
                        while (ack == null && Now() - ts < tmo && guard.WriteAllowed()) { Cabinet(); ack = gw.Poll(cmd, sn); if (ack == null) System.Threading.Thread.Sleep(20); }
                    }
                    catch (Exception ex) when (ex is System.IO.IOException or System.Net.Sockets.SocketException or ObjectDisposedException or InvalidOperationException)
                    { Console.WriteLine($"  !! MẤT KẾT NỐI tới tủ khi gửi/chờ 0x{cmd:X4}: {ex.Message}"); return null; }
                    Console.WriteLine(ack == null ? $"  <- KHÔNG trả lời sau {(Now() - ts) / 1000}s" : $"  <- 0x{cmd:X4} {ack} sau {Now() - ts} ms");
                    return ack;
                }
                void Watch(long ms, string tag)
                {
                    long te = Now(); string last = "";
                    while (Now() - te < ms && guard.WriteAllowed())
                    {
                        Cabinet(); string cur = Rt();
                        if (cur != last) { Console.WriteLine($"  [{tag} +{(Now() - te) / 1000.0:F1}s] {cur}"); last = cur; }
                        if (rt != null && (Math.Abs(rt.I) > 1 || rt.V > 60)) { Console.WriteLine($"  !! đầu ra có điện bất ngờ (V={rt.V:F1} I={rt.I:F2}) -> Stop ngay"); return; }
                        System.Threading.Thread.Sleep(100);
                    }
                }
                if (SendWait((ushort)SxCmd.SetAdvStepInfo, adv, cfg.AckTimeoutMs) is not { Ok: true }) return 3;
                if (SendWait((ushort)SxCmd.AddStep, add, cfg.AckTimeoutMs) is not { Ok: true }) return 3;
                bool stopped = false;
                Console.CancelKeyPress += (_, e) => { e.Cancel = true; holdMs = 0; };
                try
                {
                    var st = SendWait((ushort)SxCmd.FileStart, SxWrite.FileStart(cfg.StepGuid, 1, his, (short)channel), cfg.StartAckTimeoutMs);
                    Console.WriteLine(st is { Ok: true } ? "  tủ NHẬN Start." : "  tủ KHÔNG nhận Start (vẫn gửi Stop để chắc chắn).");
                    if (_withPause)
                    {
                        var pa = SendWait((ushort)SxCmd.Pause, SxWrite.ChannelList((short)channel), cfg.AckTimeoutMs);
                        Console.WriteLine(pa is { Ok: true } ? "  tủ NHẬN Tạm dừng." : "  tủ KHÔNG nhận Tạm dừng.");
                        Watch(4000, "sau Tạm dừng");
                        var co = SendWait((ushort)SxCmd.Continue, SxWrite.ChannelList((short)channel), cfg.AckTimeoutMs);
                        Console.WriteLine(co is { Ok: true } ? "  tủ NHẬN Tiếp tục." : "  tủ KHÔNG nhận Tiếp tục.");
                    }
                    Watch(holdMs, "sau Start");
                }
                finally
                {
                    var sp = SendWait((ushort)SxCmd.Stop, SxWrite.FileStop((short)channel), cfg.AckTimeoutMs);
                    stopped = sp is { Ok: true };
                    Console.WriteLine(stopped ? "  tủ NHẬN Stop." : "  !! tủ KHÔNG xác nhận Stop -> kiểm tủ, dùng E-STOP nếu cần.");
                    Watch(8000, "sau Stop");
                }
                Console.WriteLine($"  KẾT QUẢ nấc startstop: cuối cùng {Rt()}");
                return stopped ? 0 : 3;
            }

            // ---- nấc hv / charge ----
            // ctx == null (subprocess): tham số riêng của kênh lấy từ static (dòng lệnh). ctx != null (in-process nhiều kênh): từ ctx (không dùng chung static).
            ctx ??= new ChargeCtx { InsReq = _insReq, MaxAh = _maxAh, CellCount = _cellCount, CanLog = _canLog, DcIgnore = _dcIgnore, Sup = _sup, SpecLim = _specLim, Spec = _spec, SpecJudge = _specJudge, DbcName = _dbcName, HisDir = _hisDir, HisId = _hisId, HisModel = _hisModel, HisBar = _hisBar };
            string canIp = channel <= 2 ? "10.227.234.5" : "10.227.234.6"; int port = channel % 2 == 1 ? 4001 : 4003;
            var (vicIpDef, vicSrc) = VictorCrashSignal.ForChannel(channel);
            IChannelDo dio; bool ownCard = shared == null;
            if (shared != null) dio = shared.Dio; else { dio = new Pci1734Daq(); dio.AllZero(); }   // shared: một card chung, dọn theo kênh = ZeroChannel
            if (shared?.CanEndpoint != null) (canIp, port) = shared.CanEndpoint(channel);
            // shared: kết nối CANET do RigShared giữ tới khi kênh CUỐI xong (đóng một cổng làm CANET đóng luôn cổng kia — thực đo 09/12/2026)
            CanetTcp? busNew = shared != null ? shared.BusFor(channel, canIp, port) : new CanetTcp(canIp, port, 0);
            if (busNew == null || (shared == null && !busNew.Connect(4000))) { Console.WriteLine($"  KHÔNG nối CANET {canIp}:{port}"); if (shared == null) busNew?.Dispose(); if (ownCard) dio.Dispose(); return 1; }
            var bus = busNew; using var busOwn = shared == null ? bus : null;   // chỉ kết nối RIÊNG (đường một kênh) mới đóng ở đây
            VictorScpi? vic = null; VictorCrashSignal? crash = null;   // vic != null = Victor RIÊNG của kênh (dispose cuối); shared Victor KHÔNG dispose ở đây
            if (!noCrash)
            {
                if (shared != null)
                {
                    var (sv, slk) = shared.VictorFor(channel);
                    if (sv == null) { Console.WriteLine("  Victor dùng chung chưa mở cho nhóm kênh này -> không chạy."); if (ownCard) dio.Dispose(); return 1; }
                    crash = new VictorCrashSignal(sv, vicSrc, scpiLock: slk);   // chung một Victor theo nhóm, mỗi kênh một SOURce, khoá quanh SCPI
                }
                else
                {
                    vic = new VictorScpi(victorArg ?? vicIpDef, 8010);
                    if (!vic.Connect()) { Console.WriteLine("  KHÔNG nối Victor (crash-PWM). Dùng --no-crash nếu trạm không cần."); vic.Dispose(); return 1; }
                    crash = new VictorCrashSignal(vic, vicSrc);
                }
            }
            var pci = shared?.Pci ?? new Pci1734Do(dio, guard); var pump = new CanetPump(bus, guard);
            var fb = new RigFeedback();
            string? nHv = prof.Name(dbc, "HvSts", "HVOnOff_STS"), nSys = prof.Name(dbc, "SysSts", "Sys_STS"), nHvil = prof.Name(dbc, "Hvil", "HVIL_STS"),
                nIns = prof.Name(dbc, "Insulation", "PackInsuRes"), nV = prof.Name(dbc, "PackVoltage", "HVPackVol_MEAS"), nI = prof.Name(dbc, "PackCurrent", "PackCur_MEAS"),
                nSoc = prof.Name(dbc, "Soc", "SocActual_EST"), nAllow = prof.Name(dbc, "AllowChgCurr", "AllowChgCurr"), nReq = prof.Name(dbc, "HvReq", "HVOnOff_REQ"), nT = prof.Name(dbc, "CellTempMax", "MaxCellTemp");
            var reqMsg = nReq == null ? null : dbc.Messages.FirstOrDefault(m => m.Sig(nReq) != null);
            if (nHv == null || nSys == null || nHvil == null || nIns == null || reqMsg == null) { Console.WriteLine("  Hồ sơ/DBC thiếu tên tín hiệu HV/Sys/HVIL/cách điện/HvReq -> không chạy."); return 1; }
            var gwFlow = new GuardedWriter(writer, guard);
            var orch = new StartOrchestrator(guard, pci, dio, pump, gwFlow, cfg, crash);
            long stopAt = -1; bool hvHeld = false; long bmsFallMs = -1; double bmsIAtStop = double.NaN, lastTraceI = double.NaN; var fallTrace = new List<string>();
            bool HvReqOn()
            {
                if (orch.Phase is StartPhase.HvOn or StartPhase.OcvChecked or StartPhase.Started or StartPhase.Running) return true;
                // dừng có trình tự ở nấc charge: giữ yêu cầu HV tới khi dòng về dưới 1 A (tối đa 3 s) rồi mới cho BMS mở HV
                if (orch.Phase == StartPhase.StopHvOff && !cfg.NoFileStart && stopAt >= 0 && RigMonitor.HoldHvAfterStop(Now() - stopAt, fb.PackCur, rt != null ? rt.I : double.NaN)) { hvHeld = true; return true; }
                if (hvHeld) { hvHeld = false; Console.WriteLine($"  [dừng] giữ HV {Now() - stopAt} ms sau Stop (dòng BMS {fb.PackCur:F1} A) rồi mới hạ yêu cầu HV"); }
                return false;
            }
            long insReqT0 = -1; bool? insReqOn = null;
            for (int k = 0; k < prof.Frames.Count; k++)
            {
                var f = prof.Frames[k]; byte rc = 0;
                pump.Add(f.id, f.period, () =>
                {
                    var d = (byte[])f.init.Clone();
                    if (f.id == reqMsg.Id) SignalCodec.PackPhys(reqMsg.Sig(nReq!)!, HvReqOn() ? 1 : 0, d);
                    if (ctx.InsReq is { } ir && f.id == ir.id)
                    {
                        if (insReqT0 < 0) insReqT0 = Now(); bool on = ApplyInsReq(ir, d, Now() - insReqT0);
                        if (on != insReqOn) { insReqOn = on; Console.WriteLine($"  [0x{ir.id:X}] bit yêu cầu (byte {ir.idx}, mask 0x{ir.mask:X2}) -> {(on ? "BẬT" : "TẮT")} lúc {(Now() - insReqT0) / 1000.0:F1} s"); }
                    }
                    if (f.protect && d.Length == 8) { d[1] = (byte)((d[1] & 0xF0) | (rc & 0x0F)); d[0] = Crc8.J1850Xor(d.AsSpan(1)); rc = (byte)((rc + 1) & 0x0F); }
                    return d;
                });
            }
            bool userStop = false; Console.CancelKeyPress += (_, e) => { e.Cancel = true; userStop = true; };
            var rh = RigHis.Open(ctx.HisDir, channel, stage, ctx.HisModel, ctx.HisBar, id: ctx.HisId);
            var tele = new BmsTelemetry(prof, dbc) { CellCount = ctx.CellCount }; string stopWho = "người vận hành bấm Ctrl+C"; try { File.Delete(StopReqPath(channel)); } catch { } using var tl = rh != null ? new TeleLog(rh.Dir, ctx.CanLog) : null;
            var spec = ctx.Spec == null ? null : new SpecRun(ctx.Spec, ctx.SpecJudge && stage == "charge") { Dbc = ctx.DbcName }; var specGet = SpecRun.Getter(fb, tele); long nextSpec = 0;
            var meter = new StepMeter(fb, tele, new() { ["@soc"] = nSoc ?? "", ["@v"] = nV ?? "", ["@i"] = nI ?? "" }); StepRuleEngine? rules = null;   // điều kiện của bước theo tín hiệu (StepRules.cs)
            void Ev(string kind, string text) => tl?.Event(Now() / 1000.0, kind, text);
            string lastNote = ""; long fallMs = -1; double iAtStop = double.NaN; long nextRep = 0, runAt = -1, baseDc = 0, baseAc = 0; bool sawCharge = false; (string why, bool done)? res = null;
            Action<bool, string>? liveRef = null;   // để khối catch bên dưới báo "đã xong" cho giao diện (Live là hàm cục bộ trong try)
            try
            {
                var stepGuard = new RigStepGuard(ctx.SpecLim);
                bool trimDone = false; long nextLive = 0, lastDc = 0; string lastCab = ""; var liveLog = new List<string>(); bool packCodeChecked = false;
                liveRef = Live;
                void Live(bool done, string result)
                {
                    var ls = new RigLiveState { Ch = channel, Stage = stage, Model = ctx.HisModel ?? "", Phase = orch.Phase.ToString(), Note = orch.Note ?? "", At = DateTime.Now.ToString("HH:mm:ss"), Elapsed = Math.Round(Now() / 1000.0, 1), Done = done, Result = result,
                        Hv = fb.HvSts, Sys = fb.SysSts, HvilOk = fb.HvilOk, InsKohm = fb.InsulationKohm, BmsV = fb.BmsVolt < 0 ? null : RigLive.N(fb.BmsVolt), BmsI = RigLive.N(fb.PackCur), Soc = fb.Soc < 0 ? null : RigLive.N(fb.Soc), TempMax = RigLive.N(fb.CellTempMax), AllowChg = fb.AllowChg < 0 ? null : RigLive.N(fb.AllowChg),
                        CabStatus = rt?.StatusName ?? "", CabV = rt != null ? RigLive.N(rt.V) : null, CabI = rt != null ? RigLive.N(rt.I) : null, CabStep = rt != null ? $"{rt.StepId}/{rt.StepNum}" : "", Log = liveLog.TakeLast(14).ToList(),
                        HisId = rh?.Id ?? "", Cells = tele.Cells.Select(x => RigLive.N(x)).ToArray(), Temps = tele.Temps.Select(x => RigLive.N(x)).ToArray(), Tele = tele.Val.ToDictionary(kv => kv.Key, kv => RigLive.N(kv.Value)) };
                    if (spec != null) ls.Checks = spec.Rows(done);
                    ls.Tele["AhChg"] = Math.Round(tele.AhChg, 3); ls.Tele["AhDis"] = Math.Round(tele.AhDis, 3); ls.Tele["WhChg"] = Math.Round(tele.WhChg, 1); ls.Tele["WhDis"] = Math.Round(tele.WhDis, 1);
                    if (tele.Dcir.Count > 0) ls.Tele["DcirPackMohm"] = tele.Dcir[^1].PackMohm;
                    RigLive.Write(ls, shared?.LivePathFn?.Invoke(channel));
                }
                while (orch.Phase is not (StartPhase.Stopped or StartPhase.Error or StartPhase.Aborted))
                {
                    long now = Now();
                    foreach (var (id, data) in bus.ReadFrames(2))
                    {
                        var m = dbc.ById(id); if (m == null || !m.Transmitter.Contains("BMS", StringComparison.OrdinalIgnoreCase)) continue;
                        fb.BmsOnline = true; fb.LastBmsMs = now; tl?.Can(now, id, data); tele.Clock = now; tele.Feed(m, data);
                        foreach (var s in m.Signals)
                        {
                            if (s.Name != nHv && s.Name != nSys && s.Name != nHvil && s.Name != nIns && s.Name != nV && s.Name != nI && s.Name != nSoc && s.Name != nAllow && s.Name != nT) continue;
                            double v = SignalCodec.UnpackPhys(s, data);
                            if (s.Name == nHv) fb.HvSts = (int)Math.Round(v); else if (s.Name == nSys) fb.SysSts = (int)Math.Round(v);
                            else if (s.Name == nHvil) fb.HvilOk = Math.Abs(v) < 0.5; else if (s.Name == nIns) fb.InsulationKohm = v;
                            else if (s.Name == nV) fb.BmsVolt = v; else if (s.Name == nI) fb.PackCur = v; else if (s.Name == nSoc) fb.Soc = v; else if (s.Name == nAllow) fb.AllowChg = v; else if (s.Name == nT) fb.CellTempMax = v;
                        }
                    }
                    if (_packCodeSig != "" && !packCodeChecked && fb.BmsOnline)
                    {
                        var key = tele.All.Keys.FirstOrDefault(k => k.EndsWith(_packCodeSig, StringComparison.OrdinalIgnoreCase));
                        if (key != null && tele.All[key] is double val && val > 0)
                        {
                            packCodeChecked = true;
                            string bms = ((long)val).ToString();
                            string want = cfg.BarCode ?? "";
                            bool ok = want != "" && (want.Contains(bms) || bms.Contains(want));
                            string msg = $"[mã pack] BMS báo {bms} · mã quét {want} → {(ok ? "KHỚP" : "SAI — dừng")}";
                            Console.WriteLine("  " + msg); liveLog.Add(msg); Ev("packcode", msg);
                            if (!ok) { orch.Abort("mã pack BMS không khớp mã quét"); break; }
                        }
                    }
                    if (cabOk) Cabinet();
                    fb.PackVolt = rt != null && now - rtAt < 3000 && rt.V > 1 ? rt.V : fb.BmsVolt;
                    tele.Integrate(fb.PackCur, fb.BmsVolt, now);
                    if (tele.DcirStep(now, fb.PackCur, fb.BmsVolt) is { } dce)
                    {
                        var cm = dce.CellMohm.Where(x => x != null).Select(x => x!.Value).ToArray();
                        string dl = $"[DCIR] bước dòng {dce.I0:F1} -> {dce.I1:F1} A lúc t={dce.T:F0}s, sau {dce.Secs:F0} s: pack {dce.PackMohm:F1} mΩ" + (cm.Length > 0 ? $" · cell {cm.Min():F2} … {cm.Max():F2} mΩ ({cm.Length} cell)" : "");
                        Console.WriteLine("  " + dl); liveLog.Add(dl); tl?.Dcir(dce); Ev("dcir", dl);
                    }
                    if (tele.FlagChanges.Count > 0) { foreach (var (fn, fv) in tele.FlagChanges) { Console.WriteLine($"  t={now / 1000.0:F1}s [BMS] {fn} = {fv}"); Ev("bms", $"{fn} = {fv}"); } tele.FlagChanges.Clear(); }
                    if (!guard.WriteAllowed())
                    {   // E-STOP: Abort gửi 0x0302 Stop tới tủ rồi mở rơ-le NGAY, không chờ (anh Hoài quyết 07/12/2026)
                        orch.Abort("E-STOP/guard mất an toàn"); break;
                    }
                    if (spec != null) spec.InsKohm = orch.InsulationRead;
                    if (spec is { BeforeDone: false } && orch.Phase == StartPhase.OcvChecked)
                    {   // bảng kiểm "trước khi sạc": chụp lúc HV vừa đóng, chưa có dòng, trước khi nạp quy trình
                        string? sw = spec.Snap("before", now / 1000.0, specGet);
                        foreach (var r in spec.Rows().Where(r => r.Stage == "before" && r.Status is "fail" or "nodata")) { string m = $"[kiểm trước khi sạc] {r.Name}: {(r.Status == "fail" ? "ngoài giới hạn" : "không có số đo")}"; Console.WriteLine("  " + m); liveLog.Add(m); Ev("check", m); }
                        if (sw != null && res == null) { res = (sw, false); orch.BeginStop(now, sw); }
                    }
                    if (spec is { AfterDone: false } && orch.Phase == StartPhase.StopKl15Off) spec.Snap("after", now / 1000.0, specGet);   // "sau khi sạc": dòng đã về 0, số đo cuối BMS báo
                    if (ctx.Sup != null && !trimDone && orch.Phase == StartPhase.OcvChecked)
                    {   // SOC ban đầu đã thoả điều kiện cắt của các bước đầu (vd pack SOC thấp, bước 1 là xả tới SOC cao hơn) -> không nạp các bước đó, tránh tủ xả/sạc một nhịp rồi mới nhảy
                        trimDone = true; int skip = RigFlowSupervisor.SkipLeading(cfg.Steps, fb.Soc);
                        if (skip > 0)
                        {
                            Console.WriteLine($"  [quy trình] SOC ban đầu {fb.Soc:F1}% đã thoả điều kiện cắt của {skip} bước đầu ({string.Join(", ", cfg.Steps.Take(skip).Select(x => x.Name))}) -> bỏ qua, nạp {cfg.Steps.Count - skip} bước còn lại");
                            cfg.Steps = cfg.Steps.Skip(skip).ToList(); ctx.Sup = new RigFlowSupervisor(cfg.Steps);
                        }
                        // bước đã tích "giới hạn dòng theo BMS": hạ dòng xuống mức BMS cho phép đọc lúc này, trước khi nạp bước cho tủ (chỉ hạ)
                        foreach (var n in RigStepGuard.ClampToBms(cfg.Steps, fb.AllowChg, tele.Val.TryGetValue("AllowDis", out var ad) ? ad : double.NaN))
                        { Console.WriteLine("  [giới hạn theo BMS] " + n); liveLog.Add("[giới hạn theo BMS] " + n); Ev("flow", "giới hạn theo BMS: " + n); }
                    }
                    if (orch.Phase == StartPhase.Running)
                    {
                        pump.Tick(now);
                        if (runAt < 0) { runAt = now; baseDc = (rt?.DcAlarm ?? 0) | ctx.DcIgnore; baseAc = rt?.AcAlarm ?? 0; lim.PreStatus = rt != null ? (int)rt.Status : -1; }
                        res = userStop ? (stopWho, false)
                            : ctx.MaxAh > 0 && Math.Abs(tele.AhNet) >= ctx.MaxAh ? ($"đã đủ {ctx.MaxAh:0.###} Ah theo đếm dòng BMS (--max-ah)", true)
                            : RigMonitor.Check(rt, rtAt < 0 ? long.MaxValue : now - rtAt, fb, now - fb.LastBmsMs, lim, now - runAt, baseDc, baseAc, stage == "charge", ref sawCharge);
                        if (ctx.Sup != null && res is { done: true } rto && rto.why.StartsWith("hết thời gian")) res = (rto.why + " — quy trình chưa chạy hết", false);   // quy trình nhiều bước: hết giờ KHÔNG phải hoàn tất
                        if (res == null && ctx.Sup != null && rt != null && rtAt >= 0 && now - rtAt < 3000 && RigFlowSupervisor.StepUsable((int)rt.Status))
                        {
                            meter.Tick(now, rt.StepId, rt);
                            var fa = ctx.Sup.Tick(rt.StepId, fb.Soc, fb.PackCur, now, fb.BmsVolt);
                            if (fa.act == RigFlowSupervisor.Act.None && ctx.Sup.Pending < 0)
                            {   // điều kiện theo tín hiệu DBC / tủ / tính toán của bước đang chạy
                                rules ??= new StepRuleEngine(cfg.Steps);
                                if (rules.Check(now, rt.StepId, meter.Get) is { } rh2) fa = ctx.Sup.Apply(rh2.rule, rh2.why, rt.StepId, now);
                                foreach (var n in rules.Notes) { Console.WriteLine($"  t={now / 1000.0:F1}s [quy trình] {n}"); liveLog.Add($"t={now / 1000.0:F1}s [quy trình] {n}"); Ev("flow", n); } rules.Notes.Clear();
                                if (spec != null) spec.StepNg = rules.Ng;
                            }
                            if (fa.act == RigFlowSupervisor.Act.Finish) res = (fa.why, true);
                            else if (fa.act == RigFlowSupervisor.Act.Fault) res = (fa.why, false);
                            else if (fa.act == RigFlowSupervisor.Act.Jump)
                            {
                                Console.WriteLine($"  t={now / 1000.0:F1}s [quy trình] {fa.why}"); liveLog.Add($"t={now / 1000.0:F1}s [quy trình] {fa.why}"); Ev("flow", fa.why);
                                try { byte sn = gwFlow.Send((ushort)SxCmd.Jump, SxWrite.Goto(cfg.StepGuid, fa.toStep, (short)channel)); Console.WriteLine($"  -> 0x0305 sn={sn} (bước {fa.toStep})"); }
                                catch (Exception ex) when (ex is System.IO.IOException or System.Net.Sockets.SocketException or ObjectDisposedException or InvalidOperationException) { res = ("mất kết nối tới tủ khi gửi 0x0305: " + ex.Message, false); }
                            }
                        }
                        if (res == null && rt != null && rtAt >= 0 && now - rtAt < 3000 && RigFlowSupervisor.StepUsable((int)rt.Status) && rt.StepId >= 1 && rt.StepId <= cfg.Steps.Count)
                        {   // mục đã TÍCH "tự dừng" của bước đang chạy vượt giới hạn hồ sơ liên tục -> dừng có trình tự
                            double TV(string k) => tele.Val.TryGetValue(k, out var x) ? x : double.NaN;
                            double errLev = double.NaN; foreach (var kv in tele.All) if (kv.Key.EndsWith("ERR_LEV", StringComparison.OrdinalIgnoreCase)) { errLev = kv.Value; break; }
                            var gm = new StepGuardMeas { CellVMax = TV("CellVMax"), CellVMin = TV("CellVMin"), CellVDiff = TV("CellVDiff"), TempMax = TV("CellTMax"), TempMin = TV("CellTMin"),
                                ErrorLevel = errLev, InsulationKohm = fb.InsulationKohm, CabI = rt.I, BmsI = fb.PackCur };
                            if (stepGuard.Check(rt.StepId, cfg.Steps[rt.StepId - 1], gm, now) is { } gwhy) res = (gwhy, false);
                        }
                        if (res == null && spec != null && now >= nextSpec)
                        {   // bảng kiểm "trong khi sạc" + điều kiện ngoài khoảng của bước, 10 lần/giây
                            nextSpec = now + 100; bool live = rt != null && rtAt >= 0 && now - rtAt < 3000 && RigFlowSupervisor.StepUsable((int)rt.Status) && rt.StepId >= 1 && rt.StepId <= cfg.Steps.Count;
                            if (spec.During(now, live ? rt!.StepId : 0, fb.PackCur, specGet) is { } dw) res = (dw, false);
                            else if (live && (ctx.Sup == null || ctx.Sup.Pending < 0) && spec.CheckRanges(now, rt!.StepId, cfg.Steps[rt.StepId - 1], meter.Get) is { } rw) res = (rw, false);
                        }
                        if (res != null) { spec?.End(); orch.BeginStop(now, res.Value.why); }
                    }
                    else
                    {
                        if (userStop && orch.Phase is not (StartPhase.StopHvOff or StartPhase.StopKl15Off)) { res = (stopWho, false); orch.BeginStop(now, res.Value.why); }
                        orch.Advance(fb, now);
                    }
                    // đo thời gian tủ hạ dòng sau Stop (số đo thật để quyết trình tự mở rơ-le)
                    if (res != null && stopAt < 0) { stopAt = now; iAtStop = rt != null && now - rtAt < 3000 ? rt.I : double.NaN; Ev("stop", res.Value.why); }
                    if (stopAt >= 0 && now - stopAt <= 3000 && !double.IsNaN(fb.PackCur))
                    {   // đo hạ dòng bằng dòng BMS (CAN, không trễ như realtime của tủ)
                        if (double.IsNaN(bmsIAtStop)) bmsIAtStop = fb.PackCur;
                        if (double.IsNaN(lastTraceI) || Math.Abs(fb.PackCur - lastTraceI) >= 0.2) { lastTraceI = fb.PackCur; if (fallTrace.Count < 40) fallTrace.Add($"+{now - stopAt}ms {fb.PackCur:F1}A"); }
                        if (bmsFallMs < 0 && Math.Abs(bmsIAtStop) >= 1 && Math.Abs(fb.PackCur) < 1) { bmsFallMs = now - stopAt; Console.WriteLine($"  [đo BMS] dòng BMS từ {bmsIAtStop:F1} A về dưới 1 A sau {bmsFallMs} ms kể từ lúc gửi Stop"); liveLog.Add($"[đo BMS] dòng từ {bmsIAtStop:F1} A về dưới 1 A sau {bmsFallMs} ms kể từ lúc gửi Stop"); }
                    }
                    if (stopAt >= 0 && fallMs < 0 && Math.Abs(iAtStop) >= 1 && rt != null && rtAt > stopAt && Math.Abs(rt.I) < 1)
                    { fallMs = rtAt - stopAt; Console.WriteLine($"  [đo] dòng tủ từ {iAtStop:F1} A về dưới 1 A sau {fallMs} ms kể từ lúc gửi Stop"); }
                    if (orch.Note != lastNote) { lastNote = orch.Note; Console.WriteLine($"  t={now / 1000.0:F1}s [{orch.Phase}] {orch.Note}"); liveLog.Add($"t={now / 1000.0:F1}s [{orch.Phase}] {orch.Note}"); Ev("phase", $"{orch.Phase}: {orch.Note}"); nextLive = 0; }
                    if (now >= nextLive)
                    {
                        nextLive = now + 500; Live(false, "");
                        if (!userStop && File.Exists(StopReqPath(channel))) { try { File.Delete(StopReqPath(channel)); } catch { } userStop = true; stopWho = "người vận hành bấm Dừng trên console"; Console.WriteLine($"  t={now / 1000.0:F1}s nhận yêu cầu dừng từ console"); }
                    }
                    if (now >= nextRep)
                    {
                        int stepLog = rt != null && rt.StepId >= 1 && rt.StepId <= cfg.Steps.Count && cfg.Steps[rt.StepId - 1].LogMs > 0 ? Math.Clamp(cfg.Steps[rt.StepId - 1].LogMs, 500, 60000) : 2000;
                        nextRep = now + (orch.Phase == StartPhase.Running ? stepLog : 5000);
                        rh?.Sample(orch.Phase.ToString(), fb.BmsVolt > 1 ? fb.BmsVolt : fb.PackVolt, fb.PackCur,   // áp của BMS: trước khi đóng HV, số đo của tủ chỉ là điện áp trôi vài vôn
                             fb.Soc, fb.CellTempMax, tele.AhNet);
                        if (fb.BmsOnline)
                        {
                            string cst = rt?.StatusName ?? "", stp = rt != null ? $"{rt.StepId}/{rt.StepNum}" : "";
                            if (cst != lastCab || (rt?.DcAlarm ?? 0) != lastDc) { if (lastCab != "" || cst != "") Ev("cabinet", $"{cst} bước {stp} DC=0x{rt?.DcAlarm ?? 0:X}"); lastCab = cst; lastDc = rt?.DcAlarm ?? 0; }
                            tl?.Row(now / 1000.0, orch.Phase.ToString(), stp, fb.BmsVolt, fb.PackCur, fb.Soc, fb.InsulationKohm, fb.AllowChg, rt != null ? rt.V : null, rt != null ? rt.I : null, cst, rt?.DcAlarm ?? 0, tele);
                        }
                        Console.WriteLine($"    BMS: Sys={fb.SysSts} HV={fb.HvSts} HVIL={(fb.HvilOk ? "kín" : "hở")} cách điện={fb.InsulationKohm:F0}kΩ V={fb.BmsVolt:F1} I={fb.PackCur:F1} SOC={fb.Soc:F1}% T={fb.CellTempMax:F0}°C cho phép={fb.AllowChg:F1}A"
                            + (rt != null ? $" | tủ: {rt.StatusName} V={rt.V:F1} I={rt.I:F1} bước {rt.StepId}/{rt.StepNum} DC=0x{rt.DcAlarm:X}" : " | tủ: (chưa có realtime)"));
                    }
                }
                if (fallMs >= 0) liveLog.Add($"[đo] dòng tủ từ {iAtStop:F1} A về dưới 1 A sau {fallMs} ms kể từ lúc gửi Stop");
                tl?.CellsRow(Now() / 1000.0, tele); Ev("end", $"{orch.Phase} — {orch.Note} · Ah sạc {tele.AhChg:F3} · Ah xả {tele.AhDis:F3} · Wh sạc {tele.WhChg:F0} · Wh xả {tele.WhDis:F0}");
                Console.WriteLine($"  [đếm] Ah sạc {tele.AhChg:F3} · Ah xả {tele.AhDis:F3} · Wh sạc {tele.WhChg:F0} · Wh xả {tele.WhDis:F0}");
                Live(true, $"{orch.Phase} — {orch.Note}" + (res != null ? $" | lý do dừng: {res.Value.why}" : ""));
            }
            catch (SafetyBlockedException ex)
            {   // E-STOP nhấn ĐÚNG LÚC vòng lặp đang phát khung CAN / gửi lệnh (sau chỗ kiểm guard đầu vòng): lớp guard ném lỗi chặn.
                // Trước 09/12/2026 lỗi này thoát thẳng ra khối dọn -> rơ-le mở mà CHƯA gửi Stop cho tủ (mô phỏng 2 kênh bắt được).
                // Xử lý như mọi E-STOP: Abort gửi Stop 0x0302 trước rồi mới mở rơ-le; KHÔNG ném tiếp, kết thúc lần chạy bình thường (Aborted).
                Console.WriteLine($"  t={Now() / 1000.0:F1}s E-STOP/guard chặn giữa vòng lặp kênh {channel} ({ex.Message}) -> dừng khẩn");
                try { orch.Abort("E-STOP/guard mất an toàn"); } catch { }
                try { Ev("end", $"Aborted — {orch.Note}"); liveRef?.Invoke(true, $"{orch.Phase} — {orch.Note}"); } catch { }
            }
            catch (Exception ex)
            {   // Lỗi phần mềm/thiết bị phụ giữa chừng (09/12/2026: socket Victor hỏng làm luồng kênh chết SAU khi tủ đã Start):
                // Abort gửi Stop 0x0302 xuống tủ TRƯỚC rồi mới cắt crash/KL15/BMS+ -> tủ không còn ra dòng vào pack đã mở HV.
                Console.WriteLine($"  !! LỖI bất ngờ kênh {channel} ở pha {orch.Phase}: {ex}");
                try { orch.Abort("lỗi phần mềm: " + ex.Message); Console.WriteLine(orch.AbortStopSent ? "  đã gửi Stop 0x0302 xuống tủ trước khi cắt KL15. [fail-safe]" : "  (chưa tới pha gửi lệnh xuống tủ hoặc không gửi được Stop)"); } catch { }
                try { Ev("end", $"Aborted — lỗi phần mềm: {ex.Message}"); liveRef?.Invoke(true, "Aborted — lỗi phần mềm: " + ex.Message); } catch { }
                try { rh?.End(false, false, "lỗi phần mềm: " + ex.Message, spec); } catch { }
                throw;
            }
            finally
            {
                try { pci.SetLine(channel, ChLine.Kl15, false); } catch { }
                System.Threading.Thread.Sleep(1000);
                if (ownCard) dio.AllZero(); else dio.ZeroChannel(channel);   // shared: chỉ dọn port của kênh này, không đụng kênh khác đang chạy
                crash?.Off(); vic?.Dispose();   // vic != null chỉ khi Victor RIÊNG của kênh; shared Victor KHÔNG dispose ở đây
                Console.WriteLine(ownCard ? "  KL15 OFF -> BMS+ OFF -> crash OFF; 32 DO = 0. [fail-safe]" : $"  KL15 OFF -> BMS+ OFF -> crash OFF; DO kênh {channel} = 0. [fail-safe]");
                if (ownCard) dio.Dispose();
            }
            foreach (var l in orch.CmdLog) Console.WriteLine(l);
            if (fallTrace.Count > 0) Console.WriteLine("  [đo BMS] dòng BMS sau Stop: " + string.Join(" · ", fallTrace));
            if (stopAt >= 0 && Math.Abs(iAtStop) >= 1 && fallMs < 0 && bmsFallMs < 0) Console.WriteLine($"  [đo] lúc Stop dòng tủ {iAtStop:F1} A; KHÔNG thấy dòng về dưới 1 A trước khi kết thúc chuỗi dừng");
            Console.WriteLine($"  KẾT QUẢ nấc {stage}: {orch.Phase} — {orch.Note}" + (res != null ? $" | lý do dừng: {res.Value.why} ({(res.Value.done ? "đạt điều kiện kết thúc" : "DỪNG BẢO VỆ")})" : ""));
            if (rh != null) { var (jr, jw) = rh.End(orch.Phase == StartPhase.Stopped && res is { done: true }, userStop, res?.why ?? orch.Note, spec); Console.WriteLine($"  Lịch sử console: {rh.Id} -> {jr} — {jw}"); }
            return orch.Phase == StartPhase.Stopped && res is { done: true } ? 0 : 4;
        }
        finally { cts.Cancel(); life?.Dispose(); ownWriter?.Dispose(); estop?.Dispose(); }
    }
#endif
}
