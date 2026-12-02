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

    // ─────────────────────────────────────────────────────────────────────
    // Lịch sử/oplog 0x3101/0x3102 — đáp dạng TEXT. XÁC MINH với gdb-hex sẵn (A2-101036).
    //   payload: [cmd u16][ret i32][textLen u32 LE][pad u16][TEXT]. TEXT:
    //     [NEXT]\n<idx kế>\n\n\n[SIZE]\n<số bản ghi>\n\n\n[RECORD]\n<các dòng, trường '/'>
    //   Đáp lớn (70–92KB) PHÂN MẢNH qua TCP — cần ghép như 0x1001 khi đọc LIVE (xem lưu ý README).
    // ─────────────────────────────────────────────────────────────────────

    public sealed class GdbLog<T> { public int Next, Size; public List<T> Records = new(); }

    public sealed class HistoryRecord      // 0x3101 — lịch sử chạy
    { public int Index; public string CodeA = "", CodeB = "", CodeC = "", Start = "", End = ""; public string Flag = "";
      public bool Open => End.Trim().Length == 0 || End.StartsWith("-"); }

    // 0x3102 cột: index/OperateTime/OpearateType/OperateName/ModuleNum/RawValue/ModifiedValue (tên gốc tủ).
    public sealed class OpLogRecord        // nhật ký đổi tham số (OperateName = GB2312, giữ raw — xem lưu ý)
    { public int Index; public string Time = "", OpType = "", OperateName = "", ModuleNum = "", RawValue = "", ModifiedValue = ""; }

    /// <summary>Tách phần TEXT sau header 12B. Trả null nếu cmd/độ dài sai.</summary>
    private static string[]? TextLines(byte[] payload, int wantCmd)
    {
        if (payload.Length < 14 || CmdOf(payload) != wantCmd) return null;
        int o = 12;                                     // cmd2+ret4+textLen4+pad2
        if (payload[o] != (byte)'[')                    // dò '[' phòng pad khác
        { int j = Array.IndexOf(payload, (byte)'[', 6); if (j < 0) return null; o = j; }
        // Latin-1 (1 byte/char, không mất byte) — số/thời gian là ASCII; chữ Hán giữ raw.
        var text = new string(payload.Skip(o).Select(b => (char)b).ToArray());
        return text.Split('\n');
    }

    private static (int next, int size, List<string[]> recs)? ParseLog(string[]? lines)
    {
        if (lines == null) return null;
        int next = -1, size = -1; var recs = new List<string[]>();
        for (int i = 0; i < lines.Length; i++)
        {
            var ln = lines[i];
            if (ln == "[NEXT]" && i + 1 < lines.Length) int.TryParse(lines[i + 1].Trim(), out next);
            else if (ln == "[SIZE]" && i + 1 < lines.Length) int.TryParse(lines[i + 1].Trim(), out size);
            // record = dòng ≥6 dấu '/' (0x3101 sau [RECORD]; 0x3102 sau dòng tiêu đề "[index ..]").
            // GB2312 không chứa byte '/' (0x2F) nên split an toàn.
            else if (ln.Count(c => c == '/') >= 6) recs.Add(ln.Split('/'));
        }
        return (next, size, recs);
    }

    public static GdbLog<HistoryRecord>? DecodeHistory(byte[] payload)
    {
        var p = ParseLog(TextLines(payload, 0x3101)); if (p == null) return null;
        var g = new GdbLog<HistoryRecord> { Next = p.Value.next, Size = p.Value.size };
        foreach (var f in p.Value.recs)
            if (f.Length >= 7)
                g.Records.Add(new HistoryRecord { Index = Int(f[0]), CodeA = f[1], CodeB = f[2], CodeC = f[3],
                    Start = f[4], End = f[5], Flag = f[6].Trim() });
        return g;
    }

    public static GdbLog<OpLogRecord>? DecodeOpLog(byte[] payload)
    {
        var p = ParseLog(TextLines(payload, 0x3102)); if (p == null) return null;
        var g = new GdbLog<OpLogRecord> { Next = p.Value.next, Size = p.Value.size };
        foreach (var f in p.Value.recs)
            if (f.Length >= 7)
                g.Records.Add(new OpLogRecord { Index = Int(f[0]), Time = f[1], OpType = f[2], OperateName = f[3].TrimEnd(),
                    ModuleNum = f[4], RawValue = f[5], ModifiedValue = f[6].Trim() });
        return g;
    }

    private static int Int(string s) => int.TryParse(s.Trim(), out var v) ? v : -1;
}
