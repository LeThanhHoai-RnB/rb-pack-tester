// SxWrite.cs — Encoder lệnh GHI Sinexcel + transport gate SafetyGuard (P2 lớp GHI). CLEAN-ROOM Red-Blue.
// NGUY HIỂM: phát lệnh năng lượng/Start tới tủ. CHỈ chạy trên RIG có E-STOP; mọi phát qua SafetyGuard.
// Byte-map từ SPEC-offset DeepSeek (DWARF/decomp) — FACT đánh dấu; framing UNKNOWN đánh dấu "CHƯA CHỐT".
// Khung GHI: [EF×8][len u16][00][sn][01][01][cmdLo][cmdHi][payload][EE×2].
using System.Buffers.Binary;
using System.Text;

namespace RbCabinetHost;

/// <summary>Giới hạn bảo vệ 1 bước (0x0201). Dựng từ TestStep + giới hạn pack đã xác nhận.</summary>
public sealed class StepInfo
{
    public string Guid = "", Creator = "RB", Remark = "";
    public long ProtectAllow = 0;
    public double VoltageLower, VoltageUpper, CurrentLower, CurrentUpper;
    public double DischargeCapUpper, ChargeCapUpper, PowerLower, PowerUpper;
    public double AuxVoltageLower, AuxVoltageUpper, AuxTempLower, AuxTempUpper, AuxVoltageDiff;
    public double BatTempLower, BatTempUpper;

    /// <summary>Dựng StepInfo từ 1 bước flow + giới hạn pack (PackLimits). Clean-room: giá trị từ hồ sơ runtime.</summary>
    public static StepInfo FromStep(TestStep step, PackLimits? lim, string guid = "")
    {
        var s = new StepInfo { Guid = guid, Remark = step.Name };
        if (lim?.PackV is { } pv) { s.VoltageLower = pv.Min ?? 0; s.VoltageUpper = pv.Max ?? 0; }
        double ic = lim?.ChargeCurrentA ?? Math.Abs(step.Current);
        s.CurrentLower = -ic; s.CurrentUpper = ic;
        if (lim?.CellV is { } cv) { s.AuxVoltageLower = cv.Min ?? 0; s.AuxVoltageUpper = cv.Max ?? 0; }
        if (lim?.TempC is { } t) { s.BatTempLower = t.Min ?? 0; s.BatTempUpper = t.Max ?? 0; }
        return s;
    }
}

/// <summary>Thông tin nâng cao của quy trình (0x0211): ngưỡng bảo vệ toàn quy trình, chu kỳ ghi, MD5 file DBC.
/// Giá trị lấy từ hồ sơ pack lúc chạy (PackLimits) — KHÔNG ghi cứng số của pack vào code.</summary>
public sealed class AdvStepInfo
{
    public string Guid = "";
    public double? VoltLower, VoltUpper, CurLower, CurUpper, PowLower, PowUpper;
    public int ProtectAction = 1;                    // 0 bảo vệ · 1 cắt · 2 không bo bảo vệ
    public double? RecordMs = 1000;                  // chu kỳ ghi theo thời gian (ms)
    public List<(byte Sn, string Md5)> Dbc = new();  // MD5 file DBC theo số thứ tự

    public static AdvStepInfo From(PackLimits? lim, List<TestStep> steps, string guid, string? dbcMd5 = null, double? recordMs = 1000)
    {
        var a = new AdvStepInfo { Guid = guid, RecordMs = recordMs, ProtectAction = lim?.ProtectAction ?? 1 };
        var v = lim?.ProtV ?? lim?.PackV;
        a.VoltLower = v?.Min; a.VoltUpper = v?.Max;
        double? ic = lim?.ProtCurrentA ?? lim?.ChargeCurrentA ?? (steps.Count > 0 ? steps.Max(s => Math.Abs(s.Current)) : null);
        if (ic is > 0) { a.CurLower = -ic; a.CurUpper = ic; }
        if (lim?.ProtPowerW is > 0) { a.PowLower = -lim.ProtPowerW; a.PowUpper = lim.ProtPowerW; }
        if (!string.IsNullOrWhiteSpace(dbcMd5)) a.Dbc.Add((1, dbcMd5!.Trim()));
        return a;
    }
}

public static class SxWrite
{
    // ── 0x0211 thông tin nâng cao của quy trình — gửi TRƯỚC 0x0202. Bố cục (đối chiếu bộ đóng gói Haosen, kiểm chéo R25):
    //    guid[40] · u8 số mục bảo vệ · mỗi mục { loại i32 · u8 số giá trị · N×{ phép so u8 · giá trị f64 } }
    //    · u8 số mục ghi · mỗi mục { loại u8 · giá trị f64 } · u8 số mục mở rộng · mỗi mục { loại u8 · độ dài i32 · dữ liệu }.
    //    Loại bảo vệ: 1 áp trên · 2 áp dưới · 3 dòng trên · 4 dòng dưới · 7 công suất trên · 8 công suất dưới · 15 hành động khi bảo vệ.
    //    Phép so: 1 = ngưỡng trên, 2 = ngưỡng dưới, 0 = không so. Thứ tự mục: 2,1,4,3,8,7,15 (như phần mềm gốc).
    //    Mục ghi loại 1 = chu kỳ thời gian (ms). Mục mở rộng loại 3 = [số DBC u8] + mỗi DBC { sn u8 · MD5 char[40] }.
    //    CHƯA chạy trên tủ thật. Loại 10/11 (bảo vệ theo tín hiệu BMS) chưa hỗ trợ.
    public static byte[] SetAdvStepInfo(AdvStepInfo a)
    {
        var o = new List<byte>();
        { var g = Encoding.UTF8.GetBytes(a.Guid); for (int i = 0; i < 40; i++) o.Add(i < g.Length ? g[i] : (byte)0); }
        var prot = new List<(int type, byte opt, double val)>();
        void P(int type, byte opt, double? v) { if (v.HasValue) prot.Add((type, opt, v.Value)); }
        P(2, 2, a.VoltLower); P(1, 1, a.VoltUpper); P(4, 2, a.CurLower); P(3, 1, a.CurUpper); P(8, 2, a.PowLower); P(7, 1, a.PowUpper);
        prot.Add((15, 0, a.ProtectAction));
        o.Add((byte)prot.Count);
        foreach (var (type, opt, val) in prot)
        { o.AddRange(BitConverter.GetBytes(type)); o.Add(1); o.Add(opt); o.AddRange(BitConverter.GetBytes(val)); }
        if (a.RecordMs is double ms) { o.Add(1); o.Add(1); o.AddRange(BitConverter.GetBytes(ms)); } else o.Add(0);
        if (a.Dbc.Count > 0)
        {
            var d = new byte[1 + 41 * a.Dbc.Count]; d[0] = (byte)a.Dbc.Count;
            for (int i = 0; i < a.Dbc.Count; i++) { d[1 + 41 * i] = a.Dbc[i].Sn; Ascii(a.Dbc[i].Md5, d, 2 + 41 * i, 40); }
            o.Add(1); o.Add(3); o.AddRange(BitConverter.GetBytes(d.Length)); o.AddRange(d);
        }
        else o.Add(0);
        return o.ToArray();
    }

    /// <summary>Dựng khung GHI đầy đủ (EF…EE) cho 1 lệnh + payload. Primitive nguy hiểm — chỉ gọi qua SxWriter.</summary>
    public static byte[] BuildWrite(ushort cmd, ReadOnlySpan<byte> payload, byte sn)
    {
        var body = new byte[6 + payload.Length];
        body[0] = 0x00; body[1] = sn; body[2] = 0x01; body[3] = 0x01;
        body[4] = (byte)(cmd & 0xFF); body[5] = (byte)(cmd >> 8);
        payload.CopyTo(body.AsSpan(6));
        var f = new byte[8 + 2 + body.Length + 2];
        int i = 0; for (; i < 8; i++) f[i] = SxFrame.HDR;
        int len = body.Length + 2;
        f[i++] = (byte)(len & 0xFF); f[i++] = (byte)(len >> 8);
        body.CopyTo(f.AsSpan(i)); i += body.Length;
        f[i++] = SxFrame.TRL; f[i] = SxFrame.TRL;
        return f;
    }

    private static void Ascii(string s, byte[] buf, int off, int n)   // char[n] cố định, zero-pad
    { var b = Encoding.ASCII.GetBytes(s); Array.Copy(b, 0, buf, off, Math.Min(b.Length, n)); }

    // ── 0x0301 FileStart (command=1) — FACT (net_dispatch.decomp): ─────────────────────────
    //   stepguid char[40]@0 · stepnum int@40 · historydb char[40]@44 · channelnumber short@84 · channel[] @86.
    //   Tổng = 86 + 2N byte (đối chiếu bộ đóng gói Haosen StartCmd.pack: StartCmdData Pack=1 = 86 byte, rồi chMap). Trước đây RB dư 2 byte 0.
    public static byte[] FileStart(string stepGuid, int stepNum, string historyDb, params short[] channels)
    {
        var p = new byte[86 + 2 * channels.Length];
        Ascii(stepGuid, p, 0, 40);
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(40, 4), stepNum);
        Ascii(historyDb, p, 44, 40);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(84, 2), (short)channels.Length);
        for (int i = 0; i < channels.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(86 + i * 2, 2), channels[i]);
        return p;
    }

    // ── 0x0302 Stop — [chNumber short@0][chMap short×N @2]. Khớp bộ đóng gói Haosen StopCmdPackage.pack (NetConnectHelper.cs:24049).
    public static byte[] FileStop(params short[] channels)
    {
        var p = new byte[2 + 2 * channels.Length];
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(0, 2), (short)channels.Length);
        for (int i = 0; i < channels.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(2 + i * 2, 2), channels[i]);
        return p;
    }

    // ── 0x0401 setBatBarcode — gán mã vạch pin cho kênh. Payload tạm: [channel int@0][barcode ascii[32]@4]. *** CHƯA CHỐT ***
    public static byte[] SetBarcode(int channel, string barcode)
    {   // channelNumber(i16) + N × { chId(i16) + barcode[128] } — tủ nói định dạng Haosen (128 byte), không phải 32 byte của Sinexcel.
        var p = new byte[2 + 2 + 128];
        BinaryPrimitives.WriteInt16LittleEndian(p, 1); BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(2), (short)channel);
        Ascii(barcode, p, 4, 128);
        return p;
    }

    // ── Lệnh điều khiển kênh — layout theo bộ đóng gói của phần mềm Haosen (đối chiếu 03/12/2026), CHƯA chạy trên tủ thật:
    //    0x0303 Pause / 0x0304 Continue / 0x030D MarkComplete / 0x0310 ClearFault: [chNumber short][chMap short×N]  (như 0x0302)
    public static byte[] ChannelList(params short[] channels) => FileStop(channels);

    //    0x0305 Jump: [stepGuid char[40]][stepId int] + [chNumber short][chMap short×N] = 46 + 2N
    public static byte[] Goto(string stepGuid, int stepId, params short[] channels)
    {
        var p = new byte[46 + 2 * channels.Length];
        Ascii(stepGuid, p, 0, 40);
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(40, 4), stepId);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(44, 2), (short)channels.Length);
        for (int i = 0; i < channels.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(46 + i * 2, 2), channels[i]);
        return p;
    }

    //    0x030C nhảy bước theo stepId: [stepId hiện tại int][stepId đích int][chNumber short][chMap short×N] = 10 + 2N. CHƯA chạy trên tủ.
    public static byte[] GotoByStepId(int currentStepId, int targetStepId, params short[] channels)
    {
        var p = new byte[10 + 2 * channels.Length];
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(0, 4), currentStepId);
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(4, 4), targetStepId);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(8, 2), (short)channels.Length);
        for (int i = 0; i < channels.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(10 + i * 2, 2), channels[i]);
        return p;
    }

    //    0x030A tắt còi/đèn báo: [clearCmd int]. Ý nghĩa giá trị clearCmd CHƯA BIẾT. CHƯA chạy trên tủ.
    /// <summary>0x0001 đặt giờ tủ: [f64 = mili-giây từ 1970-01-01 theo GIỜ ĐỊA PHƯƠNG]. Trạm này phần mềm gốc
    /// KHÔNG gửi (cấu hình tắt) nên RB cũng không gửi mặc định — chỉ dựng sẵn gói.</summary>
    public static byte[] TimeSync(DateTime local)
    {
        var p = new byte[8];
        BinaryPrimitives.WriteDoubleLittleEndian(p, (local - new DateTime(1970, 1, 1)).TotalMilliseconds);
        return p;
    }

    /// <summary>0x0804 đọc thông tin kênh chính: [chNum i16][kênh i16 × N] (cùng bố cục danh sách kênh).</summary>
    public static byte[] ReadMainChannelInfo(params short[] channels) => FileStop(channels);

    public static byte[] ClearVoiceLight(int clearCmd)
    { var p = new byte[4]; BinaryPrimitives.WriteInt32LittleEndian(p, clearCmd); return p; }

    //    0x0306 ResetStep: [stepGuid byte[40]][stepId int][action byte][hisPath byte[40]][chNumber short][chMap short×N] = 87 + 2N
    //    Ý nghĩa các giá trị của `action` CHƯA BIẾT.
    public static byte[] ResetStep(string stepGuid, int stepId, byte action, string historyDb, params short[] channels)
    {
        var p = new byte[87 + 2 * channels.Length];
        Ascii(stepGuid, p, 0, 40);
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(40, 4), stepId);
        p[44] = action;
        Ascii(historyDb, p, 45, 40);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(85, 2), (short)channels.Length);
        for (int i = 0; i < channels.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(87 + i * 2, 2), channels[i]);
        return p;
    }


    // ── 0x0106 bindCanToChannel — FACT: channelNumber int@0 · can.number uchar@4 · can[64]@5 (payload 69B) ──
    public static byte[] BindCanToChannel(int channelNumber, byte[] can)
    {
        var p = new byte[69];
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(0, 4), channelNumber);
        p[4] = (byte)Math.Min(can.Length, 64);
        Array.Copy(can, 0, p, 5, Math.Min(can.Length, 64));
        return p;
    }

    // ── 0x0201 setStepInfo (StepInfo 384B POD — FACT đầy đủ, SPEC-offset §2.3): giới hạn bảo vệ 1 bước.
    public static byte[] SetStepInfo(StepInfo s)
    {
        var p = new byte[384];
        Ascii(s.Guid, p, 0, 40); Ascii(s.Creator, p, 40, 32); Ascii(s.Remark, p, 72, 32);
        BinaryPrimitives.WriteInt64LittleEndian(p.AsSpan(104, 8), s.ProtectAllow);
        void D(int o, double v) => BinaryPrimitives.WriteDoubleLittleEndian(p.AsSpan(o, 8), v);
        D(112, s.VoltageLower); D(120, s.VoltageUpper); D(128, s.CurrentLower); D(136, s.CurrentUpper);
        D(144, s.DischargeCapUpper); D(152, s.ChargeCapUpper); D(160, s.PowerLower); D(168, s.PowerUpper);
        D(176, s.AuxVoltageLower); D(184, s.AuxVoltageUpper); D(192, s.AuxTempLower); D(200, s.AuxTempUpper);
        D(208, s.AuxVoltageDiff); D(216, s.BatTempLower); D(224, s.BatTempUpper);
        return p;
    }

    // ── 0x0202 addStep — encode bước từ flow. GIAO THỨC HAOSEN (NetConnectHelper.StructToBytes, cmd=514):
    //    gói = guid[40] + StepCount(i4) + startStepId(i4) + StepLen(i4) + [StepUnit…]
    //    StepUnit = stepId(i4) + bodyLen(i4) + body;  body =
    //      stepName(1) · 4×StepValueUnit{len(i4)+type(i4)+radio(f64)+len×value}  (SqliteDataServer new[4] + doc-07)
    //      · cond.number(1) + number×{cutType(i4)+optType(1)+jumpTpye(1)+stepId(i4)+value{len+type+radio+values}}
    //      · cycNumber(u4) · records.number(1)[+…] · advCount(i4)[+…]
    //    stepName = WorkTypes (SX_CommonLib): 0 Standby·1 CC+·2 CV+·3 CP+·4 CCCV+·5 CC-·6 CV-·7 CP-·8 CCCV-·9 CR-·10 Pulse·11 Rest·12 Cycle·14 Slope·15 PackCCCV·17 DCIR·18 CR+ (1/5 verify btstep001.dat).
    //    cutType = CutTypes (SX_NetConnectHelper): 1 T·2 V·3 I·4 CAP·5 ENG·6 Tmp·10 ΔV·18 cellVmax·19 cellVmin.
    private static byte StepNameCode(TestStep s)
    {
        bool chg = s.Current >= 0;   // dương=nạp, âm=xả
        return s.Mode switch
        {
            StepMode.Rest => 11,                            // Abeyance (SỬA: cũ 10 = Pulse!)
            StepMode.CC => (byte)(chg ? 1 : 5),             // verify capture btstep001.dat
            StepMode.CV => (byte)(chg ? 2 : 6),
            StepMode.CP => (byte)(chg ? 3 : 7),
            StepMode.CCCV => (byte)(chg ? 4 : 8),           // SỬA: cũ 14
            StepMode.CR => (byte)(chg ? 18 : 9),            // SỬA: cũ 4 (CRC=18 / CRD=9)
            StepMode.Pulse => 10,                           // SỬA: cũ 1/5
            StepMode.Dcir => 17,                            // SỬA: cũ 1/5 (WorkDCIR)
            StepMode.PackCccv => 15,                        // SỬA: cũ 14 (WorkPackCCCV)
            StepMode.Cpcv => (byte)(chg ? 3 : 7),           // CP-CV: không có WorkType riêng → map CP
            StepMode.Loop => 12,                            // Cycle (RB thường tự lặp PC-side)
            _ => 11,
        };
    }
    // StepValueUnit tham số bước: Haosen dựng từ chuỗi STEPPARAM bằng len=1, type=0, radio=1.0, value f64
    //   (đối chiếu file quy trình thật: bước CC sạc có STEPPARAM1 = "52" -> 52.0 A). type=1 (ghi i64) chỉ dùng cho
    //   bước tham số-biến (VALUEPARAM) — RB không dùng. Slot 1..3 (áp CV của CCCV…) CHƯA có mẫu thật -> để rỗng.
    private static (int type, double? val) StepParamOf(TestStep s) => s.Mode switch
    {
        StepMode.CC or StepMode.CCCV or StepMode.Pulse or StepMode.Dcir or StepMode.PackCccv => (0, Math.Abs(s.Current)),
        StepMode.CV or StepMode.Cpcv => (0, s.Voltage), StepMode.CP => (0, s.Power), _ => (0, null),
    };

    /// <summary>Khoá tín hiệu DBC = cutType của cutoff theo tín hiệu BMS (0x0202). CÔNG THỨC HAOSEN (WorkBuildEdit.cs:9646 — đã kiểm chéo):
    ///   key = ((ver==0?2:1)&lt;&lt;16) | ((canaddr&amp;0xF)&lt;&lt;12) | DBCSignals.id.
    ///   canaddr/ver/id lấy từ bảng DBC đã nạp của TRẠM (ĐỘNG — không hằng số). VF3 SocActual_EST(canaddr 0x10001, ver 0, id 5) = 135173 (0x21005).</summary>
    public static int DbcSignalKey(int canaddr, int ver, int id)
        => ((ver == 0 ? 2 : 1) << 16) | ((canaddr & 0xF) << 12) | id;

    /// <summary>cutType wire (CutTypes). Trả null = cutoff CHỈ đánh giá PC-side (tủ không có loại này) → không nạp tủ.</summary>
    private static int? CutoffTypeCode(Cutoff c) => c.Type switch
    {
        CutoffType.Time => 1, CutoffType.Voltage => 2, CutoffType.Current => 3, CutoffType.Capacity => 4,
        CutoffType.Energy => 5,                            // CutTypeENG
        CutoffType.Temp => 6,                              // SỬA: cũ 12 (CutTypeTmp)
        CutoffType.CellVMax => 18,                         // SỬA: cũ 10 (CutTypeSMV)
        CutoffType.CellVMin => 19,                         // SỬA: cũ 10 (CutTypeSNV)
        CutoffType.DeltaVNeg => 10,                        // SỬA: cũ 7 (CutTypeDeltaV)
        // SOC/tín hiệu BMS: cutType = KHOÁ TÍN HIỆU của bảng DBC đã nạp vào tủ (file thật: tín hiệu SOC -> 135173 = 0x21005).
        //   Khoá phụ thuộc bảng DBC của trạm nên lấy từ cấu hình (Cutoff.SignalKey). Chưa có khoá -> RB tự cắt PC-side.
        CutoffType.Soc => c.SignalKey != 0 ? c.SignalKey : null,
        CutoffType.Power or CutoffType.Dcir => null,       // tủ không có CutType Power/DCIR → RB tự cắt PC-side.
        _ => 1,
    };
    private static double CutoffWire(Cutoff c) => c.Type == CutoffType.Time ? c.Value * 1000.0 : c.Value;   // Time: s->ms

    /// <summary>Encode 0x0202 nạp recipe. startStepId thường = 1. Gói đơn (flow VF3 &lt; 357KB, không phân mảnh).</summary>
    public static byte[] AddStep(string flowGuid, int startStepId, List<TestStep> steps)
    {
        var outp = new List<byte>();
        void OI32(int v) => outp.AddRange(BitConverter.GetBytes(v));
        // header: guid[40] + StepCount + startStepId + StepLen (= số step gói này)
        { var g = Encoding.ASCII.GetBytes(flowGuid); for (int i = 0; i < 40; i++) outp.Add(i < g.Length ? g[i] : (byte)0); }
        OI32(steps.Count); OI32(startStepId); OI32(steps.Count);
        int id = startStepId;
        foreach (var s in steps)
        {
            var body = new List<byte>();
            void I32(int v) => body.AddRange(BitConverter.GetBytes(v));
            void F64(double v) => body.AddRange(BitConverter.GetBytes(v));
            void Param(int type, double? val) { I32(val.HasValue ? 1 : 0); I32(type); F64(1.0); if (val.HasValue) F64(val.Value); }

            body.Add(StepNameCode(s));
            var (ptype, pval) = StepParamOf(s);
            Param(ptype, pval); Param(0, null); Param(0, null); Param(0, null);   // ĐÚNG 4 StepValueUnit (slot0 chính + 3 rỗng) — đường gửi dùng new[4]
            var cuts = s.Cutoffs.Where(c => CutoffTypeCode(c) is not null).ToList();   // bỏ cutoff PC-only
            body.Add((byte)cuts.Count);
            foreach (var c in cuts)
            {
                byte jumpTpye = c.Action switch { CutoffAction.Stop => 1, CutoffAction.JumpTo => 3, _ => 0 };  // Next0/Stop1/Goto3
                int cutStepId = c.Action == CutoffAction.JumpTo ? c.JumpTo : 0;                               // đích goto
                // optType: cắt thường (thời gian/áp/dòng/dung lượng) Haosen để 0 — tủ tự suy chiều theo loại bước.
                //   Cắt theo tín hiệu BMS: nibble thấp = phép so (3 ">=", 4 "<="), nibble cao = logic (1 "hoặc").
                byte optType = c.Type == CutoffType.Soc ? (byte)(0x10 | (c.Cmp == Cmp.Le ? 4 : 3)) : (byte)0;
                I32(CutoffTypeCode(c)!.Value); body.Add(optType); body.Add(jumpTpye);
                I32(cutStepId); I32(1); I32(0); F64(1.0); F64(CutoffWire(c));   // value{len=1,type=0→double,radio=1.0,val}
            }
            I32(0); body.Add(0); I32(0);                                       // cycNumber, records.number, advCount
            OI32(id++); OI32(body.Count); outp.AddRange(body);                 // stepId + bodyLen + body
        }
        return outp.ToArray();
    }

    // ── 0x050B DrycontactCmd: chNumber(i16) + chMap[i16×N] + DrycontactID(i16) + Action(i32) (theo bộ đóng gói Haosen).
    //    Ý nghĩa DrycontactID / Action CHƯA đối chiếu trên tủ thật.
    public static byte[] Drycontact(short channel, short id, bool on)
    {
        var p = new byte[2 + 2 + 2 + 4];
        BinaryPrimitives.WriteInt16LittleEndian(p, 1); BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(2), channel);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(4), id); BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(6), on ? 1 : 0);
        return p;
    }
}

/// <summary>Transport GHI tới tủ — mọi phát qua SafetyGuard. Mock cho test; thật = SxTcp 10001.</summary>
/// <summary>Trả lời của tủ cho 1 lệnh GHI. Thân khung: [ver][sn][num][idx][cmd i16][retValue i32][n i16][n×{kênh i16, mã i16}].
/// retValue 0 = nhận; khác 0 = từ chối (kèm danh sách kênh lỗi nếu có). Phần mềm gốc ghép trả lời theo cmd + sn.</summary>
/// <summary>Tên mã trả về của tủ (số -> ý nghĩa, lời văn của RB). Nguồn: bảng mã lỗi phần mềm vận hành gốc;
/// mã 10 và 27 đã gặp trên tủ thật 07/12/2026 đúng tình trạng (phần động lực chưa có điện).</summary>
public static class SxRet
{
    private static readonly Dictionary<int, string> N = new()
    {
        [0] = "thành công", [1] = "thiết bị bận", [2] = "tham số ngoài dải", [3] = "sai chế độ điều khiển (tủ phải ở chế độ từ xa)",
        [4] = "lỗi file bước", [5] = "lỗi điều khiển quy trình (dừng rồi mới start)", [6] = "lỗi ghép song song kênh", [7] = "lỗi bỏ ghép song song",
        [8] = "kênh phụ chưa bật", [9] = "bộ đệm bộ điều khiển đầy", [10] = "lỗi truyền thông DC", [11] = "lỗi truyền thông AC",
        [12] = "lỗi DC", [13] = "lỗi AC", [14] = "lỗi ghi FLASH", [15] = "sai số kênh", [16] = "sai loại hệ thống", [17] = "lỗi nội bộ",
        [18] = "chức năng chưa hỗ trợ", [19] = "không có quyền", [20] = "gói dữ liệu không liên tục", [21] = "đặt xong, cần nối lại thiết bị",
        [22] = "đặt thất bại", [23] = "kiểm file thất bại", [24] = "file DBC không khớp", [25] = "thiết bị không khớp", [26] = "file đã tồn tại",
        [27] = "hệ thống đã mất điện", [28] = "tiếp điểm khô hở", [29] = "không có thẻ SD", [30] = "kênh phụ chưa ánh xạ",
        [31] = "lỗi tiếp điểm khô", [32] = "có kênh chưa ở trạng thái chờ", [33] = "chưa tắt ghi lúc nghỉ", [34] = "chưa truyền xong lịch sử",
        [35] = "lỗi gán biến", [36] = "đường dẫn + mã pin quá 248 ký tự", [37] = "lỗi ma trận", [38] = "sai tiếp điểm khô",
        [39] = "lỗi bảo vệ tỉ lệ nạp", [40] = "lỗi tốc độ đổi dung lượng (vòng lặp mở rộng)", [41] = "lỗi tỉ lệ giữ dung lượng (vòng lặp mở rộng)",
        [42] = "bo chuyển tiếp chưa bật truyền thẳng", [43] = "giao thức truyền thông không khớp",
    };
    public static string Name(int code) => N.TryGetValue(code, out var s) ? s : "chưa có tên";
}

public sealed record SxAck(int Ret, IReadOnlyList<(short Ch, short Err)> Errors)
{
    public bool Ok => Ret == 0;
    /// <summary>Mã lỗi của tủ = 16 bit thấp của Ret; 16 bit cao = mã phụ (phần mềm gốc hiển thị "tên-mã phụ").
    /// Đo 07/12/2026: 0x0301 trả 65546 = mã 10 phụ 1; 65548 = mã 12 phụ 1. Ý nghĩa mã phụ phía tủ CHƯA BIẾT.</summary>
    public int Code => Ret & 0xFFFF;
    public int Sub => (Ret >> 16) & 0xFFFF;
    public string Meaning => SxRet.Name(Code);
    public override string ToString() => Ok ? "ret=0" : $"ret={Ret} (mã {Code}{(Sub != 0 ? "-" + Sub : "")}: {Meaning})" + (Errors.Count > 0 ? " [" + string.Join(", ", Errors.Select(e => $"kênh {e.Ch}: mã {e.Err}")) + "]" : "");

    /// <summary>Bóc thân khung trả lời (phần giữa len và EE EE). false nếu quá ngắn.</summary>
    public static bool TryParse(ReadOnlySpan<byte> body, out ushort cmd, out byte sn, out SxAck ack)
    {
        cmd = 0; sn = 0; ack = new SxAck(-1, Array.Empty<(short, short)>());
        if (body.Length < 10) return false;
        sn = body[1]; cmd = BinaryPrimitives.ReadUInt16LittleEndian(body.Slice(4, 2));
        int ret = BinaryPrimitives.ReadInt32LittleEndian(body.Slice(6, 4));
        var errs = new List<(short, short)>();
        if (ret != 0 && body.Length >= 12)
        {
            int n = BinaryPrimitives.ReadInt16LittleEndian(body.Slice(10, 2));
            if (n > 0 && body.Length - 12 >= n * 4)
                for (int i = 0; i < n; i++)
                    errs.Add((BinaryPrimitives.ReadInt16LittleEndian(body.Slice(12 + i * 4, 2)), BinaryPrimitives.ReadInt16LittleEndian(body.Slice(14 + i * 4, 2))));
        }
        ack = new SxAck(ret, errs); return true;
    }

    /// <summary>Dựng thân khung trả lời (cho giả lập/test).</summary>
    public static byte[] BuildBody(ushort cmd, byte sn, int ret, params (short Ch, short Err)[] errs)
    {
        var b = new byte[10 + (ret != 0 && errs.Length > 0 ? 2 + errs.Length * 4 : 0)];
        b[1] = sn; b[2] = 1; b[3] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(b.AsSpan(4, 2), cmd); BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(6, 4), ret);
        if (b.Length > 10)
        {
            BinaryPrimitives.WriteInt16LittleEndian(b.AsSpan(10, 2), (short)errs.Length);
            for (int i = 0; i < errs.Length; i++) { BinaryPrimitives.WriteInt16LittleEndian(b.AsSpan(12 + i * 4, 2), errs[i].Ch); BinaryPrimitives.WriteInt16LittleEndian(b.AsSpan(14 + i * 4, 2), errs[i].Err); }
        }
        return b;
    }
}

/// <summary>Transport GHI tới tủ — mọi phát qua SafetyGuard. Mock cho test; thật = SxTcpWriter 10001.
/// Send trả số sn đã dùng; Poll(cmd, sn) KHÔNG chặn: trả trả lời của tủ nếu đã về, null nếu chưa.</summary>
public interface ISxWriter { byte Send(ushort cmd, byte[] payload); SxAck? Poll(ushort cmd, byte sn); string Name { get; } }

public sealed class MockWriter : ISxWriter
{
    public readonly List<(ushort Cmd, byte[] Payload)> Sent = new();
    /// <summary>Mã trả về giả theo lệnh (mặc định 0 = nhận).</summary>
    public readonly Dictionary<ushort, int> AckRet = new();
    /// <summary>Lệnh mà tủ giả KHÔNG trả lời (thử timeout).</summary>
    public readonly HashSet<ushort> Silent = new();
    private byte _sn = 1;
    public byte Send(ushort cmd, byte[] payload) { Sent.Add((cmd, (byte[])payload.Clone())); return _sn++; }
    public SxAck? Poll(ushort cmd, byte sn) => Silent.Contains(cmd) ? null
        : new SxAck(AckRet.GetValueOrDefault(cmd), AckRet.GetValueOrDefault(cmd) != 0 ? new[] { ((short)1, (short)AckRet[cmd]) } : Array.Empty<(short, short)>());
    public string Name => "MOCK-WRITE";
    public int Count(ushort cmd) => Sent.Count(x => x.Cmd == cmd);
}

/// <summary>Bọc transport GHI bằng SafetyGuard — KHÔNG phát nếu chưa an toàn.</summary>
public sealed class GuardedWriter
{
    private readonly ISxWriter _w; private readonly SafetyGuard _g;
    public GuardedWriter(ISxWriter w, SafetyGuard g) { _w = w; _g = g; }
    public byte Send(ushort cmd, byte[] payload)
    {
        if (SxReadable.IsForbidden(cmd)) throw new SafetyBlockedException($"CẤM 0x{cmd:X4}: lệnh này không được gửi từ RB");
        _g.RequireWrite($"WRITE 0x{cmd:X4}"); return _w.Send(cmd, payload);
    }
    /// <summary>CHỈ lệnh Stop 0x0302, gửi cả khi guard KHÔNG còn cho phép (E-STOP): dừng dòng của tủ là hướng an toàn,
    /// phải tới tủ TRƯỚC khi mở rơ-le. Không ném lỗi (mất kết nối -> false).</summary>
    public bool SendStopAlways(short channel)
    {
        try { _w.Send((ushort)SxCmd.Stop, SxWrite.FileStop(channel)); return true; } catch { return false; }
    }
    public SxAck? Poll(ushort cmd, byte sn) => _w.Poll(cmd, sn);   // đọc: không cần guard
}

/// <summary>Lệnh điều khiển kênh (Pause/Continue/Jump/Reset/MarkComplete/ClearFault) — mọi phát qua SafetyGuard.
/// Layout theo bộ đóng gói Haosen; chưa chạy trên tủ thật. Jump/Reset cần GUID quy trình đang chạy (và đường dẫn lịch sử cho Reset).</summary>
public sealed class ChannelControl
{
    private readonly GuardedWriter _w; private readonly string _guid, _his;
    public ChannelControl(GuardedWriter w, string stepGuid = "", string historyDb = "") { _w = w; _guid = stepGuid; _his = historyDb; }
    private void Op(SxCmd cmd, int channel) => _w.Send((ushort)cmd, SxWrite.ChannelList((short)channel));
    private void NeedGuid(string op) { if (_guid.Length == 0) throw new InvalidOperationException($"{op}: chưa biết GUID quy trình của kênh"); }

    public void Pause(int channel)        => Op(SxCmd.Pause, channel);
    public void Continue(int channel)     => Op(SxCmd.Continue, channel);
    public void Jump(int channel, int toStep) { NeedGuid("jump"); _w.Send((ushort)SxCmd.Jump, SxWrite.Goto(_guid, toStep, (short)channel)); }
    public void Reset(int channel, int stepId = 1, byte action = 0) { NeedGuid("reset"); _w.Send((ushort)SxCmd.ResetStep, SxWrite.ResetStep(_guid, stepId, action, _his, (short)channel)); }   // 重置工艺
    public void MarkComplete(int channel) => Op(SxCmd.MarkComplete, channel);
    public void ClearFault(int channel)   => Op(SxCmd.ClearFault, channel);
}
