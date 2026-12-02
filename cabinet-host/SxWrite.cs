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

public static class SxWrite
{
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
    public static byte[] FileStart(string stepGuid, int stepNum, string historyDb, params short[] channels)
    {
        var p = new byte[88 + 2 * channels.Length];
        Ascii(stepGuid, p, 0, 40);
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(40, 4), stepNum);
        Ascii(historyDb, p, 44, 40);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(84, 2), (short)channels.Length);
        for (int i = 0; i < channels.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(86 + i * 2, 2), channels[i]);
        return p;
    }

    // ── 0x0302 FileStop (dừng êm 1+ kênh đang chạy, ĐỐI của FileStart) — framing CHƯA CHỐT.
    //    Tạm theo đuôi FileStart: [channelnumber short@0][channel[] @2]. *** ĐỐI CHIẾU RIG/capture ***
    public static byte[] FileStop(params short[] channels)
    {
        var p = new byte[2 + 2 * channels.Length];
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(0, 2), (short)channels.Length);
        for (int i = 0; i < channels.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(2 + i * 2, 2), channels[i]);
        return p;
    }

    // ── 0x0401 setBatBarcode — gán mã vạch pin cho kênh. Payload tạm: [channel int@0][barcode ascii[32]@4]. *** CHƯA CHỐT ***
    public static byte[] SetBarcode(int channel, string barcode)
    {
        var p = new byte[4 + 32];
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(0, 4), channel);
        Ascii(barcode, p, 4, 32);
        return p;
    }

    // ── Lệnh điều khiển kênh 0x0303..0x0310 (Pause/Continue/Jump/Reset/MarkComplete/ClearFault) ──
    //    Payload tạm: [channel short@0][arg short@2] (arg=bước đích cho Jump; 0 cho lệnh khác). *** framing CHƯA CHỐT ***
    public static byte[] ChannelOp(short channel, short arg = 0)
    {
        var p = new byte[4];
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(0, 2), channel);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(2, 2), arg);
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

    // ── 0x0202 addStep — encode bước từ flow. Cấu trúc R03 + MÃ R04/R05 (ĐÃ XÁC NHẬN FACT):
    //    stepname 1=CC nạp/5=CC xả (btstep001.dat), StepParam.type=8=充电电流, cmp 0=≥/1=≤ (cutoffCondition).
    //    *** CHỜ R06 ***: Cutoff SOC = Cell cutoff 0x00040000|sub (number=dbc/valueType=box/value=index) — sub nào=SOC chưa chốt.
    private static int StepNameCode(TestStep s) => s.Mode switch
    {
        StepMode.CC => s.Current >= 0 ? 1 : 5,   // 1=CC nạp · 5=CC xả (FACT R04)
        StepMode.CV => 2, StepMode.CP => 3, StepMode.CR => 4, StepMode.CCCV => 14, StepMode.Rest => 10,
        // P1 — mã CHƯA CHỐT (chờ R0x/capture): tạm ánh xạ theo base gần nhất.
        StepMode.Pulse => s.Current >= 0 ? 1 : 5, StepMode.Dcir => s.Current >= 0 ? 1 : 5,
        StepMode.PackCccv => 14, StepMode.Cpcv => 2,
        _ => 10,                                  // Loop: tủ lặp qua cyclenum — tạm REST (TODO R05)
    };
    private static (int type, double? val) StepParamOf(TestStep s) => s.Mode switch
    {
        StepMode.CC or StepMode.CCCV or StepMode.Pulse or StepMode.Dcir or StepMode.PackCccv => (8, Math.Abs(s.Current)),  // 8=充电电流 (INF R04)
        StepMode.CV or StepMode.Cpcv => (7, s.Voltage), StepMode.CP => (4, s.Power), _ => (0, null),
    };
    private static int CutoffTypeCode(CutoffType t) => t switch
    {
        CutoffType.Time => 1, CutoffType.Voltage => 2, CutoffType.Current => 3,   // FACT R04
        CutoffType.Capacity => 4, CutoffType.CellVMax or CutoffType.CellVMin => 10,
        CutoffType.Soc => 0x00040001,     // SOC = Cell/DBC cutoff high16=4, sub=1 (XÁC MINH test.flow: BMS_SocActual_EST 0x215). dbc/box/index chờ wire-layout.
        CutoffType.Temp => 12,
        // P1 — mã CHƯA CHỐT (chờ R0x/capture): năng lượng/công suất/−ΔV/nội trở.
        CutoffType.Energy => 5, CutoffType.Power => 6, CutoffType.DeltaVNeg => 7, CutoffType.Dcir => 8,
        _ => 1,
    };
    private static double CutoffWire(Cutoff c) => c.Type == CutoffType.Time ? c.Value * 1000.0 : c.Value;   // Time: s->ms

    public static byte[] AddStep(string flowGuid, int flowNameCode, List<TestStep> steps)
    {
        var p = new List<byte>();
        void I32(int v) { p.Add((byte)v); p.Add((byte)(v >> 8)); p.Add((byte)(v >> 16)); p.Add((byte)(v >> 24)); }
        void F64(double v) => p.AddRange(BitConverter.GetBytes(v));
        void AsciiN(string s, int n) { var b = Encoding.ASCII.GetBytes(s); for (int i = 0; i < n; i++) p.Add(i < b.Length ? b[i] : (byte)0); }
        void Param(int type, double? val) { I32(val.HasValue ? 1 : 0); I32(type); F64(1.0); if (val.HasValue) F64(val.Value); }

        AsciiN(flowGuid, 40); I32(1); I32(flowNameCode); I32(steps.Count);     // header
        int idx = 1;
        foreach (var s in steps)
        {
            I32(idx++); I32(0); p.Add((byte)StepNameCode(s));                   // stepnum, reserved, stepname
            var (ptype, pval) = StepParamOf(s); Param(ptype, pval);            // StepParam1
            for (int k = 0; k < 3; k++) Param(0, null);                        // StepParam2-4 rỗng
            p.Add((byte)s.Cutoffs.Count);
            foreach (var c in s.Cutoffs)
            { I32(CutoffTypeCode(c.Type)); p.Add((byte)(c.Cmp == Cmp.Le ? 1 : 0)); p.Add((byte)c.JumpTo); I32(0); I32(1); I32(0); F64(1.0); F64(CutoffWire(c)); }
            I32(0); p.Add(0); I32(0);                                          // cyclenum, recordcondnum, ext.count
        }
        return p.ToArray();
    }

    // ── 0x050B DrycontactCmd (relay BMS+/KL15) — framing CHƯA CHỐT (DrycontactID chờ Instructions.ins).
    //    Tạm: [channel short@0][id short@2][state byte@4]. *** ĐỐI CHIẾU RIG ***
    public static byte[] Drycontact(short channel, short id, bool on)
    { var p = new byte[5]; BinaryPrimitives.WriteInt16LittleEndian(p, channel); BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(2), id); p[4] = (byte)(on ? 1 : 0); return p; }
}

/// <summary>Transport GHI tới tủ — mọi phát qua SafetyGuard. Mock cho test; thật = SxTcp 10001.</summary>
public interface ISxWriter { void Send(ushort cmd, byte[] payload); string Name { get; } }

public sealed class MockWriter : ISxWriter
{
    public readonly List<(ushort Cmd, byte[] Payload)> Sent = new();
    public void Send(ushort cmd, byte[] payload) => Sent.Add((cmd, (byte[])payload.Clone()));
    public string Name => "MOCK-WRITE";
    public int Count(ushort cmd) => Sent.Count(x => x.Cmd == cmd);
}

/// <summary>Bọc transport GHI bằng SafetyGuard — KHÔNG phát nếu chưa an toàn.</summary>
public sealed class GuardedWriter
{
    private readonly ISxWriter _w; private readonly SafetyGuard _g;
    public GuardedWriter(ISxWriter w, SafetyGuard g) { _w = w; _g = g; }
    public void Send(ushort cmd, byte[] payload) { _g.RequireWrite($"WRITE 0x{cmd:X4}"); _w.Send(cmd, payload); }
}

/// <summary>Lệnh điều khiển kênh (Pause/Continue/Jump/Reset/MarkComplete/ClearFault) — mọi phát qua SafetyGuard.
/// Bổ sung P0 (ngang Haosen action). Byte-layout 0x0303..0x0310 CHƯA CHỐT — đối chiếu capture/rig.</summary>
public sealed class ChannelControl
{
    private readonly GuardedWriter _w;
    public ChannelControl(GuardedWriter w) { _w = w; }
    private void Op(SxCmd cmd, int channel, short arg = 0) => _w.Send((ushort)cmd, SxWrite.ChannelOp((short)channel, arg));

    public void Pause(int channel)        => Op(SxCmd.Pause, channel);
    public void Continue(int channel)     => Op(SxCmd.Continue, channel);
    public void Jump(int channel, int toStep) => Op(SxCmd.Jump, channel, (short)toStep);
    public void Reset(int channel)        => Op(SxCmd.ResetStep, channel);   // 重置工艺
    public void MarkComplete(int channel) => Op(SxCmd.MarkComplete, channel);
    public void ClearFault(int channel)   => Op(SxCmd.ClearFault, channel);
}
