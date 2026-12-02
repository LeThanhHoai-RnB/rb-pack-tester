// SxRealtime.cs — Phân loại + bóc gói realtime UDP 10000 (0x1001/1002/1004/1005). CLEAN-ROOM.
// Cấu trúc xác minh từ CAPTURE THẬT (tủ A9, 02/12/2026):
//   body = [0x08][sn][a][b][cmdLo][cmdHi=0x10][04][00][...records...]
//   0x1001 per-channel · 0x1002 aux · 0x1004 BMS cell (double) · 0x1005 value.
//   Idle/không pack: cell BMS = -1.0 (0xBFF0000000000000).
using System.Buffers.Binary;

namespace RbCabinetHost;

public enum RtKind { Unknown = 0, PerChannel = 0x1001, Aux = 0x1002, Bms = 0x1004, Value = 0x1005 }

public static class SxRealtime
{
    /// <summary>Phân loại gói realtime theo cmd ở body[4..5] (LE, họ 0x10xx).</summary>
    public static RtKind Classify(byte[] body)
    {
        if (body.Length < 6 || body[5] != 0x10) return RtKind.Unknown;
        return body[4] switch
        {
            0x01 => RtKind.PerChannel, 0x02 => RtKind.Aux,
            0x04 => RtKind.Bms,        0x05 => RtKind.Value,
            _    => RtKind.Unknown,
        };
    }

    /// <summary>Đếm số cell BMS = -1.0 (dấu hiệu KHÔNG pack). Quét double LE 8-byte.</summary>
    public static int CountMinusOne(byte[] body)
    {
        int n = 0;
        for (int i = 0; i + 8 <= body.Length; i++)
        {
            double d = BinaryPrimitives.ReadDoubleLittleEndian(body.AsSpan(i, 8));
            if (d == -1.0) { n++; i += 7; }
        }
        return n;
    }

    /// <summary>0x1004: coi là "không pack" nếu CÓ cell -1.0 và KHÔNG có cell dương hợp lệ.</summary>
    public static bool BmsNoPack(byte[] body)
    {
        bool anyMinus = false, anyReal = false;
        for (int i = 0; i + 8 <= body.Length; i++)
        {
            double d = BinaryPrimitives.ReadDoubleLittleEndian(body.AsSpan(i, 8));
            if (d == -1.0) { anyMinus = true; i += 7; }
            else if (d > 0.5 && d < 1e6) { anyReal = true; } // áp/nhiệt cell hợp lệ
        }
        return anyMinus && !anyReal;
    }

    /// <summary>Lấy cmd thô (u16 LE) tại body[4..5], -1 nếu ngắn.</summary>
    public static int RawCmd(byte[] body) => body.Length >= 6 ? body[4] | (body[5] << 8) : -1;
}
