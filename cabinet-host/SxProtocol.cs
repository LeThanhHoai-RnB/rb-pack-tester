// SxProtocol.cs — Khung + bề mặt lệnh Sinexcel (tủ A9). CLEAN-ROOM Red-Blue.
// Tái hiện giao thức từ đặc tả đã KHẢO SÁT (interoperability) — KHÔNG chép code Sinexcel/Haosen.
// Wire-format khung (đã xác minh bằng khung 0x3020 đọc thật trên tủ):
//   [0xEF ×8][len u16 LE = body+trailer][body...][0xEE ×2]
//   body yêu-cầu-đọc: [0x00][sn][0x01][0x01][cmdLo][cmdHi][0x00][0x00]
namespace RbCabinetHost;

/// <summary>Bề mặt lệnh (từ A9-controller-feature-map). GHI = nguy hiểm, P0 KHÔNG hiện thực.</summary>
public enum SxCmd : ushort
{
    // --- TCP 10001 ---
    LifeSync        = 0x0000, // nhịp 3s -> tủ đẩy realtime UDP 10000
    TimeSync        = 0x0001, // 🚫 ghi (đổi đồng hồ tủ)
    ReadMainChInfo  = 0x0804,
    ReadDeviceInfo  = 0x0801,
    ReadAcLevel     = 0x0806,
    // --- TCP 10004 (DevGdb, ĐỌC) ---
    GdbDcModule     = 0x3011,
    GdbAcModule     = 0x3013,
    GdbChannelWin   = 0x3014, // cửa sổ áp/dòng/công suất từng kênh
    GdbVersion      = 0x3020,
    GdbHistory      = 0x3101,
    GdbOpLog        = 0x3102,
    GdbDeviceCfg  = 0x3019,
    // --- GHI (CẤM ở P0) ---
    SetStepInfo     = 0x0201, // 🚫 ghi (giới hạn bảo vệ 1 bước) — đường cũ, KHÔNG còn trong chuỗi Start
    SetAdvStepInfo  = 0x0211, // 🚫 ghi (ngưỡng bảo vệ quy trình + chu kỳ ghi + MD5 DBC) — gửi trước 0x0202
    AddStep         = 0x0202, // 🚫 ghi (nạp recipe bước xuống tủ)
    FileStart       = 0x0301, // 🚫 ghi
    Stop            = 0x0302, // 🚫 ghi
    Pause           = 0x0303, // 🚫 ghi (tạm dừng kênh)
    Continue        = 0x0304, // 🚫 ghi (tiếp tục)
    Jump            = 0x0305, // 🚫 ghi (nhảy bước)
    ResetStep       = 0x0306, // 🚫 ghi (重置工艺 reset quy trình)
    LoadStep        = 0x0307, // 🚫 ghi (nạp bước; cùng bố cục 0x0301) — CHƯA chạy trên tủ
    QuickStart      = 0x0308, // 🚫 ghi (start nhanh; cùng bố cục 0x0301) — CHƯA chạy trên tủ
    FileStartStep   = 0x0309, // 🚫 ghi (start theo file; cùng bố cục 0x0301) — CHƯA chạy trên tủ
    ClearVoiceLight = 0x030A, // 🚫 ghi (tắt còi/đèn báo)
    JumpByStepId    = 0x030C, // 🚫 ghi (nhảy bước theo stepId hiện tại -> đích)
    MarkComplete    = 0x030D, // 🚫 ghi (đánh dấu hoàn thành)
    ClearFault      = 0x0310, // 🚫 ghi (xoá lỗi)
    SetBarcode      = 0x0401, // 🚫 ghi (gán mã vạch pin cho kênh)
    MapDbcFile      = 0x0105, // 🚫 ghi
    MapDbcToCh      = 0x0106, // 🚫 ghi
    DrycontactCmd   = 0x050B, // 🚫 ghi (relay)
}

/// <summary>Các lệnh chỉ-đọc được phép ở P0.</summary>
public static class SxReadable
{
    public static readonly SxCmd[] Gdb =
    {
        SxCmd.GdbVersion, SxCmd.GdbDcModule, SxCmd.GdbAcModule,
        SxCmd.GdbChannelWin, SxCmd.GdbHistory, SxCmd.GdbOpLog, SxCmd.GdbDeviceCfg,
    };
    /// <summary>Lệnh CẤM gửi từ RB ở mọi lối (giao diện, dòng lệnh, WMS): 0x0306 Reset quy trình (tủ thật từ chối mã 2-15 cả 3 lần thử
    /// 07/12/2026, tham số chưa rõ) và 0x0106 gán CAN/DBC cho kênh (chưa xác minh, có thể xoá gán CAN của kênh).</summary>
    public static bool IsForbidden(ushort cmd) => cmd is 0x0306 or 0x0106;
    public static bool IsWrite(ushort cmd) =>
        cmd is 0x0001 or 0x0002 or 0x0201 or 0x0211 or 0x0202 or 0x0301 or 0x0302 or 0x0303 or 0x0304 or 0x0305 or 0x0306 or 0x0307 or 0x0308 or 0x0309 or 0x030A or 0x030B or 0x030C
            or 0x030D or 0x0310 or 0x0401 or 0x0105 or 0x0106 or 0x0108 or 0x050B
            or >= 0x3001 and <= 0x3002 or >= 0x3030 and <= 0x3033
            or 0x3105 or 0x3501 or 0x3502;
}

/// <summary>Trạng thái kênh (realtime status).</summary>
public enum ChannelStatus
{
    Disconnect = 0, Charge = 1, Discharge = 2, Shelve = 3, Protect = 4,
    Pause = 5, Stop = 6, Complete = 7, ErrRestart = 8, InQueue = 9,
    WaitTempDebug = 67, Other = 255,
}

/// <summary>Khung Sinexcel: dựng yêu cầu ĐỌC + tách khung từ luồng byte.</summary>
public static class SxFrame
{
    public const byte HDR = 0xEF, TRL = 0xEE;
    public const int  HDR_N = 8, TRL_N = 2;

    /// <summary>Dựng khung YÊU CẦU ĐỌC cho 1 lệnh gdb/devinfo (chỉ-đọc).</summary>
    /// <summary>ids: danh sách module/kênh cần đọc (0x3011/0x3013/0x3014). Khung gốc đo được 28/11/2026:
    /// [cmd][count i16][id i16 × count]. Không có danh sách → tủ trả 0 bản ghi (đo 07/12/2026).</summary>
    public static byte[] BuildRead(ushort cmd, byte sn, params short[] ids)
    {
        if (SxReadable.IsWrite(cmd))
            throw new InvalidOperationException($"P0 chỉ-đọc: từ chối dựng khung GHI 0x{cmd:X4}");
        var body = new byte[8 + 2 * ids.Length];
        body[0] = 0x00; body[1] = sn; body[2] = 0x01; body[3] = 0x01;
        body[4] = (byte)(cmd & 0xFF); body[5] = (byte)(cmd >> 8);
        body[6] = (byte)(ids.Length & 0xFF); body[7] = (byte)(ids.Length >> 8);
        for (int k = 0; k < ids.Length; k++) { body[8 + 2 * k] = (byte)(ids[k] & 0xFF); body[9 + 2 * k] = (byte)(ids[k] >> 8); }
        var f = new byte[HDR_N + 2 + body.Length + TRL_N];
        int i = 0;
        for (int k = 0; k < HDR_N; k++) f[i++] = HDR;
        int len = body.Length + TRL_N;              // len = body + trailer
        f[i++] = (byte)(len & 0xFF); f[i++] = (byte)(len >> 8);
        Array.Copy(body, 0, f, i, body.Length); i += body.Length;
        f[i++] = TRL; f[i] = TRL;
        return f;
    }

    /// <summary>Lấy cmd (u16 LE) từ body yêu-cầu/đáp (byte 4-5). -1 nếu body ngắn.</summary>
    public static int CmdOf(byte[] body) => body.Length >= 6 ? body[4] | (body[5] << 8) : -1;

    /// <summary>Tách 1 khung từ buffer tại offset off. Trả độ dài khung đã đọc (0 nếu chưa đủ/không khớp).</summary>
    public static int TryParse(ReadOnlySpan<byte> buf, out byte[] body, out bool trailerOk)
    {
        body = Array.Empty<byte>(); trailerOk = false;
        if (buf.Length < HDR_N + 2 + TRL_N) return 0;
        for (int k = 0; k < HDR_N; k++) if (buf[k] != HDR) return -1; // không phải khung
        int len = buf[HDR_N] | (buf[HDR_N + 1] << 8);
        int total = HDR_N + 2 + len;                 // len gồm body+trailer
        if (buf.Length < total) return 0;            // chưa đủ byte
        int bodyLen = len - TRL_N;
        body = buf.Slice(HDR_N + 2, bodyLen).ToArray();
        trailerOk = buf[total - 2] == TRL && buf[total - 1] == TRL;
        return total;
    }
}

/// <summary>DC alarm bitmask -> tên sự kiện. Kiểm chéo 07/12/2026 với cách phần mềm gốc hiện chữ: bit i ứng với mục thứ i+2 của bảng tên DC
/// (bit 58 = mục 60 "DBC离线" — khớp đo thật không pack). Theo đó bit 4 = pin thấp áp, bit 6 = pin chưa nối, bit 17 = start failed
/// (hai mục sau trước đây ghi nhầm ở bit 8 và bit 19). Bit chưa có tên hiện "bit N"; con số "mã 117+bit" là quy ước riêng của RB, không có trong mã gốc.</summary>
public static class DcAlarm
{
    private static readonly Dictionary<int, string> Names = new()
    {
        [4]  = "电池欠压 (pin thấp áp)",
        [6]  = "电池未接入 (pin chưa nối)",
        [17] = "启动失败 (start failed)",
        [51] = "工步启动超时 (E52 step-start overtime)",
        [55] = "干接点断开 (drycontact open)",
        [56] = "EPO",
        [58] = "DBC离线 (DBC offline)",
        [60] = "系统掉电 (mất nguồn)",
        [63] = "设备通讯故障 (comm fault)",
    };
    private static Dictionary<int, string> _extra = new();
    public const string NamesFile = "cabinet-alarm-names.json";
    /// <summary>Nạp thêm tên bit từ tệp của TRẠM ({"dc":{"0":"tên",...}}, ngoài Git — bảng chữ của nhà sản xuất không nằm trong mã RB).
    /// Tên có sẵn ở trên (đã kiểm chéo bằng đo thật) được giữ; tệp chỉ bổ sung các bit còn lại. Trả số tên đã nạp; tệp thiếu/hỏng -> 0.</summary>
    public static int LoadNames(string? dir)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dir)) return 0; string f = Path.Combine(dir, NamesFile); if (!File.Exists(f)) return 0;
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(f)); var d = new Dictionary<int, string>();
            if (doc.RootElement.TryGetProperty("dc", out var dc) && dc.ValueKind == System.Text.Json.JsonValueKind.Object)
                foreach (var p in dc.EnumerateObject()) if (int.TryParse(p.Name, out int b) && b >= 0 && b < 64 && p.Value.ValueKind == System.Text.Json.JsonValueKind.String && p.Value.GetString() is { Length: > 0 } t) d[b] = t.Length > 80 ? t[..80] : t;
            _extra = d; return d.Count;
        }
        catch { return 0; }
    }
    public static string Name(int bit) => Names.TryGetValue(bit, out var n) ? n : _extra.TryGetValue(bit, out var e) ? $"{e} (bit {bit})" : $"bit{bit} (mã {117 + bit})";

    /// <summary>Liệt kê các bit đang bật trong bitmask 64-bit.</summary>
    public static IEnumerable<string> Decode(long mask)
    {
        for (int b = 0; b < 64; b++) if ((mask & (1L << b)) != 0) yield return Name(b);
    }
}
