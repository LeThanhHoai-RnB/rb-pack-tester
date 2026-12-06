// SxRealtime.cs — Ghép mảnh + bóc gói realtime Sinexcel. CLEAN-ROOM Red-Blue.
// PORT từ parse-rt.ps1 (A9-cabinet-probe, đã kiểm trên capture thật 27-28/11) — KHÔNG derive lại.
// Khung UDP/TCP: [0xEF×8][len u16 @8][Ver @10][SN @11][Num @12][Idx @13][payload @14 .. +(len-6)].
//   Gói dài (0x1001 ~1992B) PHÂN MẢNH: ghép payload theo SN, Idx 1..Num -> message.
//   message.Data[0..1]=cmd; với 0x1001: Data[2..3]=recordCount; mỗi record recSize=(len-4)/n.
using System.Buffers.Binary;

namespace RbCabinetHost;

public enum RtKind { Unknown = 0, PerChannel = 0x1001, Aux = 0x1002, Bms = 0x1004, Value = 0x1005 }

/// <summary>Trạng thái 1 kênh bóc từ 0x1001 (offset theo parse-rt.ps1).</summary>
public sealed class ChannelRt
{
    public int Ch, Status, StepId, StepNum, StepType, AlarmFlag;
    public double StepRtMs, RunMs, V, I, T;
    public long AcAlarm, DcAlarm, EventValue;
    public int EventLog;                          // mã sự kiện gần nhất của kênh (+142) và giá trị kèm (+146)
    public string StatusName => Enum.IsDefined(typeof(ChannelStatus), Status)
        ? ((ChannelStatus)Status).ToString() : $"st{Status}";
}

/// <summary>1 message đã ghép mảnh.</summary>
public sealed class SxMessage { public byte Ver, SN, Num; public byte[] Data = Array.Empty<byte>();
    public int Cmd => Data.Length >= 2 ? Data[0] | (Data[1] << 8) : -1; }

public static class SxRealtime
{
    // ---- Tách 1 khung tại offset i trong stream. Trả độ dài khung (0 nếu không khớp/thiếu). ----
    private static int FrameAt(byte[] b, int i, out byte ver, out byte sn, out byte num, out byte idx,
                              out int payOff, out int payLen)
    {
        ver = sn = num = idx = 0; payOff = payLen = 0;
        if (i + 16 > b.Length) return 0;
        for (int k = 0; k < 8; k++) if (b[i + k] != 0xEF) return 0;
        int len = BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(i + 8, 2));
        int pl = len - 6; int ps = i + 14;
        if (pl < 1 || ps + pl > b.Length) return 0;
        ver = b[i + 10]; sn = b[i + 11]; num = b[i + 12]; idx = b[i + 13];
        payOff = ps; payLen = pl;
        return ps + pl - i;
    }

    /// <summary>Quét 1 buffer (vd udp-raw.bin hoặc 1 datagram) -> các message đã ghép mảnh.</summary>
    public static IEnumerable<SxMessage> Scan(byte[] b)
    {
        var buf = new List<byte>(); byte curSn = 0, curVer = 0, curNum = 0; int got = 0; bool open = false;
        int i = 0;
        while (i <= b.Length - 16)
        {
            int consumed = FrameAt(b, i, out var ver, out var sn, out var num, out var idx, out var po, out var pl);
            if (consumed == 0) { i++; continue; }
            if (idx <= 1)
            {
                if (open) yield return new SxMessage { Ver = curVer, SN = curSn, Num = curNum, Data = buf.ToArray() };
                buf = new List<byte>(); curSn = sn; curVer = ver; curNum = num; got = 0; open = true;
            }
            if (open && sn == curSn) { buf.AddRange(b.AsSpan(po, pl).ToArray()); got++; }
            i += consumed;
        }
        if (open) yield return new SxMessage { Ver = curVer, SN = curSn, Num = curNum, Data = buf.ToArray() };
    }

    public static RtKind KindOf(SxMessage m) =>
        Enum.IsDefined(typeof(RtKind), m.Cmd) ? (RtKind)m.Cmd : RtKind.Unknown;

    /// <summary>Bóc 0x1001 -> danh sách kênh (offset PORT từ parse-rt.ps1).</summary>
    public static List<ChannelRt> Decode1001(SxMessage m)
    {
        var outp = new List<ChannelRt>();
        var d = m.Data;
        if (m.Cmd != 0x1001 || d.Length < 6) return outp;
        int n = BinaryPrimitives.ReadUInt16LittleEndian(d.AsSpan(2, 2));
        if (n <= 0) return outp;
        int rs = (d.Length - 4) / n;
        int I16(int o) => BinaryPrimitives.ReadInt16LittleEndian(d.AsSpan(o, 2));
        int I32(int o) => BinaryPrimitives.ReadInt32LittleEndian(d.AsSpan(o, 4));
        long I64(int o) => BinaryPrimitives.ReadInt64LittleEndian(d.AsSpan(o, 8));
        double F64(int o) => BinaryPrimitives.ReadDoubleLittleEndian(d.AsSpan(o, 8));
        for (int r = 0; r < n; r++)
        {
            int o = 4 + r * rs;
            if (o + 250 > d.Length) break;
            outp.Add(new ChannelRt
            {
                Ch = I16(o), Status = I32(o + 2),
                StepRtMs = F64(o + 14), RunMs = F64(o + 22),
                StepId = I32(o + 34), StepNum = I32(o + 38), StepType = I32(o + 42),
                V = F64(o + 46), I = F64(o + 54), T = F64(o + 62),
                AcAlarm = I64(o + 94), DcAlarm = I64(o + 102), EventLog = I32(o + 142), EventValue = I64(o + 146), AlarmFlag = I32(o + 242),
            });
        }
        return outp;
    }

    /// <summary>0x1004: "không pack" nếu CÓ cell -1.0 và KHÔNG có cell dương hợp lệ.</summary>
    public static bool BmsNoPack(SxMessage m)
    {
        var d = m.Data; bool minus = false, real = false;
        for (int i = 0; i + 8 <= d.Length; i++)
        {
            double v = BinaryPrimitives.ReadDoubleLittleEndian(d.AsSpan(i, 8));
            if (v == -1.0) { minus = true; i += 7; }
            else if (v > 0.5 && v < 1e6) real = true;
        }
        return minus && !real;
    }
}
