// SxWrite.cs — Encoder lệnh GHI Sinexcel + transport gate SafetyGuard (P2 lớp GHI). CLEAN-ROOM Red-Blue.
// NGUY HIỂM: phát lệnh năng lượng/Start tới tủ. CHỈ chạy trên RIG có E-STOP; mọi phát qua SafetyGuard.
// Byte-map từ SPEC-offset DeepSeek (DWARF/decomp) — FACT đánh dấu; framing UNKNOWN đánh dấu "CHƯA CHỐT".
// Khung GHI: [EF×8][len u16][00][sn][01][01][cmdLo][cmdHi][payload][EE×2].
using System.Buffers.Binary;
using System.Text;

namespace RbCabinetHost;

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

    // ── 0x0106 bindCanToChannel — FACT: channelNumber int@0 · can.number uchar@4 · can[64]@5 (payload 69B) ──
    public static byte[] BindCanToChannel(int channelNumber, byte[] can)
    {
        var p = new byte[69];
        BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(0, 4), channelNumber);
        p[4] = (byte)Math.Min(can.Length, 64);
        Array.Copy(can, 0, p, 5, Math.Min(can.Length, 64));
        return p;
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
