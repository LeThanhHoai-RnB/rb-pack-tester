// SxGdb.cs — Bóc đáp DevGdb 10004 (0x3014 cửa sổ áp/dòng/công suất kênh). CLEAN-ROOM Red-Blue.
// Offset XÁC MINH với gdb-hex + gdb-info.json sẵn (A9-cabinet-probe) — TÁI DÙNG, không re-derive mù.
//
// Payload gdb (sau [Ver][SN][Num][Idx] của khung): [cmd u16][ret i32][count u16][records].
//   0x3014 record (recSize=(len-8)/count): [Id u16] rồi mảng DOUBLE tại offset 2 + k*8.
//   Values[0..5] = Vcao, Vthap, I+, I-, P+, P- (giới hạn bước mỗi kênh).
// 0x3011 (DC module) / 0x3013 (AC module) = struct KIỂU HỖN HỢP (int/float) + vài trường INFERENCE
//   (gdb-info.json tự ghi chú) -> tham chiếu JSON, KHÔNG re-implement ở đây (tránh làm lại rnbc).
using System.Buffers.Binary;

namespace RbCabinetHost;

public sealed class ChannelWindow
{
    public int Id;
    public double Vhigh, Vlow, Imax, Imin, Pmax, Pmin;
    public override string ToString() =>
        $"CH{Id} V[{Vlow:F0}..{Vhigh:F0}] I[{Imin:F0}..{Imax:F0}] P[{Pmin:F0}..{Pmax:F0}]";
}

public static class SxGdb
{
    /// <summary>Tách payload gdb (bỏ 4 byte [Ver][SN][Num][Idx]) từ body của SxTcp.Read.</summary>
    public static byte[] PayloadFromBody(byte[] body) => body.Length >= 4 ? body[4..] : Array.Empty<byte>();

    public static int CmdOf(byte[] payload) => payload.Length >= 2 ? payload[0] | (payload[1] << 8) : -1;

    /// <summary>0x3014: cửa sổ áp/dòng/công suất từng kênh (payload = sau [Ver..Idx]).</summary>
    public static List<ChannelWindow> DecodeChannelWindow(byte[] payload)
    {
        var o = new List<ChannelWindow>();
        if (payload.Length < 8 || CmdOf(payload) != 0x3014) return o;
        int count = BinaryPrimitives.ReadUInt16LittleEndian(payload.AsSpan(6, 2));
        if (count <= 0) return o;
        int rs = (payload.Length - 8) / count;
        double D(int off) => BinaryPrimitives.ReadDoubleLittleEndian(payload.AsSpan(off, 8));
        for (int r = 0; r < count; r++)
        {
            int b = 8 + r * rs;
            if (b + 2 + 48 > payload.Length) break;
            int d = b + 2;                         // doubles ngay sau Id(u16)
            o.Add(new ChannelWindow
            {
                Id = BinaryPrimitives.ReadUInt16LittleEndian(payload.AsSpan(b, 2)),
                Vhigh = D(d), Vlow = D(d + 8), Imax = D(d + 16),
                Imin = D(d + 24), Pmax = D(d + 32), Pmin = D(d + 40),
            });
        }
        return o;
    }
}
