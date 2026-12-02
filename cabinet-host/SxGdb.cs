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

    // ─────────────────────────────────────────────────────────────────────
    // 0x3011 DcModuleInfo (224B) / 0x3013 AcModuleInfo (230B) — byte-map FACT từ DWARF/decomp
    // (SPEC-offset DeepSeek). SỬA gdb-info.json: @8/@16 là versionVol/versionCur, KHÔNG phải VRating/IRating.
    // Payload: [cmd u16][ret i32][count u16][records]. recordSize=(len-8)/count.
    // ─────────────────────────────────────────────────────────────────────

    public sealed class DcModule       // 0x3011 (offset trong record)
    {
        public int Module, CommStatus, WorkState;           // @0 i16 · @2 i32 · @6 i16
        public double VersionVol, VersionCur, Cpld, Dsp;    // @8/@16/@24/@32
        public double TempC, BusVolt, BatSoftVolt, Current, BatteryVolt, MainBusVolt;  // @40/48/56/64/72/80
        public long Alarm;                                  // @144 i64 bitmask (DcModuleAlarm)
        public double PortVolt;                             // @152
        public override string ToString() =>
            $"DC#{Module} st{WorkState} T={TempC:F0}°C Vbus={BusVolt:F0} I={Current:F0} Vbat={BatteryVolt:F0} alarm=0x{Alarm:X}";
    }

    public sealed class AcModule       // 0x3013
    {
        public int Module, CommStatus;                      // @0 i16 · @2 i32 (gộp trạng thái)
        public double[] Analog = Array.Empty<double>();     // @6 double[] (gdb-info thấy ~41 value, NHIỀU hơn 27 trong spec)
        // Alarm: offset CHƯA CHỐT (record thực > 27 analog) -> chưa bóc ở đây.
        public double DcVolt => Analog.Length > 4 ? Analog[4] : 0;   // index 4
        public double DcCurrent => Analog.Length > 5 ? Analog[5] : 0; // index 5
        public override string ToString() => $"AC#{Module} comm{CommStatus} Vdc={DcVolt:F0} Idc={DcCurrent:F0} analog={Analog.Length}";
    }

    private static int RecCount(byte[] p, out int baseOff)
    { baseOff = 8; return p.Length >= 8 ? BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(6, 2)) : 0; }

    public static List<DcModule> DecodeDcModule(byte[] payload)
    {
        var o = new List<DcModule>();
        if (payload.Length < 8 || CmdOf(payload) != 0x3011) return o;
        int count = RecCount(payload, out int b0); if (count <= 0) return o;
        int rs = (payload.Length - 8) / count;
        for (int r = 0; r < count; r++)
        {
            int b = b0 + r * rs; if (b + 160 > payload.Length) break;
            double F(int o2) => BinaryPrimitives.ReadDoubleLittleEndian(payload.AsSpan(b + o2, 8));
            o.Add(new DcModule
            {
                Module = BinaryPrimitives.ReadInt16LittleEndian(payload.AsSpan(b, 2)),
                CommStatus = BinaryPrimitives.ReadInt32LittleEndian(payload.AsSpan(b + 2, 4)),
                WorkState = BinaryPrimitives.ReadInt16LittleEndian(payload.AsSpan(b + 6, 2)),
                VersionVol = F(8), VersionCur = F(16), Cpld = F(24), Dsp = F(32),
                TempC = F(40), BusVolt = F(48), BatSoftVolt = F(56), Current = F(64),
                BatteryVolt = F(72), MainBusVolt = F(80),
                Alarm = BinaryPrimitives.ReadInt64LittleEndian(payload.AsSpan(b + 144, 8)),
                PortVolt = F(152),
            });
        }
        return o;
    }

    public static List<AcModule> DecodeAcModule(byte[] payload)
    {
        var o = new List<AcModule>();
        if (payload.Length < 8 || CmdOf(payload) != 0x3013) return o;
        int count = RecCount(payload, out int b0); if (count <= 0) return o;
        int rs = (payload.Length - 8) / count;
        int nAn = Math.Max(0, (rs - 6) / 8);               // số double analog thực theo record
        for (int r = 0; r < count; r++)
        {
            int b = b0 + r * rs; if (b + 6 + nAn * 8 > payload.Length) break;
            var an = new double[nAn];
            for (int k = 0; k < nAn; k++) an[k] = BinaryPrimitives.ReadDoubleLittleEndian(payload.AsSpan(b + 6 + k * 8, 8));
            o.Add(new AcModule
            {
                Module = BinaryPrimitives.ReadInt16LittleEndian(payload.AsSpan(b, 2)),
                CommStatus = BinaryPrimitives.ReadInt32LittleEndian(payload.AsSpan(b + 2, 4)),
                Analog = an,
            });
        }
        return o;
    }
}

/// <summary>Giải mã bitmask alarm MODULE (khác DcAlarm kênh). Bit từ interface_CAN/485 (SPEC-offset).</summary>
public static class ModuleAlarm
{
    // DC 64-bit (bit b <-> mã D00(b+2) của tủ; bảng đầy đủ, áp dụng khi phiên bản giao thức < 10).
    private static readonly Dictionary<int, string> Dc = new()
    {
        [0] = "bus quá áp", [1] = "bus thiếu áp", [2] = "relay pin hở mạch", [3] = "pin quá áp",
        [4] = "pin thiếu áp", [5] = "pin quá dòng", [6] = "PIN CHƯA NỐI", [7] = "module quá nhiệt",
        [8] = "BUS khởi động mềm lỗi", [9] = "lỗi truyền thông song song", [10] = "lỗi máy kề", [11] = "lỗi nguồn phụ",
        [12] = "lỗi quạt", [13] = "relay BUS chập", [14] = "relay BUS hở", [15] = "relay pin chập",
        [16] = "lỗi truyền thông hệ thống", [17] = "khởi động thất bại", [18] = "khởi tạo module lỗi", [19] = "E-STOP",
        [20] = "cấu hình module sai", [21] = "bus quá dòng", [22] = "dây dòng đấu ngược", [23] = "dây dòng đứt",
        [24] = "dòng 3 pha lệch", [25] = "cấu hình chế độ tuỳ biến lỗi", [26] = "dây áp đấu ngược", [27] = "cổng vào quá áp",
        [28] = "cổng vào thiếu áp", [29] = "kênh bất thường", [30] = "sai ID dialcode", [31] = "biến áp quá nhiệt",
        [32] = "cell quá áp", [33] = "cell thiếu áp", [34] = "bảo vệ quá nhiệt", [35] = "bảo vệ nhiệt thấp",
        [36] = "dây áp đứt", [37] = "chưa nạp bootloader", [38] = "xu hướng áp pin bất thường", [39] = "dòng âm bất thường",
        [40] = "lỗi không rõ", [41] = "chia sẻ kênh lỗi", [42] = "máy làm mát nước offline", [43] = "cảnh báo máy làm mát nước",
        [44] = "cảnh báo buồng nhiệt", [45] = "lỗi không rõ", [46] = "thiết bị ngoại vi offline", [47] = "trạng thái luồng bất thường",
        [48] = "lỗi bộ đồng xử lý", [49] = "đo giãn nở offline", [50] = "áp lực offline", [51] = "QUÁ HẠN KHỞI ĐỘNG BƯỚC",
        [52] = "chạm chéo kênh (串线)", [53] = "cảnh báo tổng dung lượng", [54] = "bảo vệ áp dừng khẩn", [55] = "TIẾP ĐIỂM KHÔ HỞ",
        [56] = "lỗi EPO", [57] = "buồng nhiệt/làm mát offline", [58] = "DBC OFFLINE", [59] = "ripple offline",
        [60] = "hệ thống mất điện", [61] = "bộ đệm máy trung gian đầy", [62] = "mất kết nối tuần kiểm", [63] = "lỗi truyền thông thiết bị",
    };
    // AC 30-bit.
    private static readonly Dictionary<int, string> Ac = new()
    { [0] = "lưới quá áp", [2] = "lưới thiếu áp", [8] = "E-STOP", [9] = "chạm đất DC", [15] = "lỗi relay", [18] = "quá tải ra" };

    public static IEnumerable<string> DecodeDc(long m) => Bits(m, 48, Dc);
    public static IEnumerable<string> DecodeAc(long m) => Bits(m, 30, Ac);
    private static IEnumerable<string> Bits(long m, int n, Dictionary<int, string> names)
    { for (int i = 0; i < n; i++) if ((m & (1L << i)) != 0) yield return names.TryGetValue(i, out var s) ? $"{s}(bit{i})" : $"bit{i}"; }
}
