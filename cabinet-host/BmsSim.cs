// BmsSim.cs — Giả pack BMS từ DBC khách -> bơm qua CanetPump (P2). CLEAN-ROOM Red-Blue.
// Đánh thức BMS để kênh vào bước (tránh E52). ID/tên tín hiệu LẤY TỪ DBC KHÁCH lúc chạy — KHÔNG nhúng.
// Giá trị mặc định AN TOÀN theo khảo sát sim: HV Off, HVIL 0, dòng 0 ("khoá") trước khi cho chạy.
// Mọi phát khung qua SafetyGuard (CanetPump đã gate).
namespace RbCabinetHost;

/// <summary>CRC8 khung BMS VF3 = CRC-8/SAE-J1850 (poly 0x1D, init 0xFF, xorout 0xFF, check=0x4B).
/// *** FACT R06 *** — khớp 14/14 frame thật từ trace .asc (D:\test). Byte0 = CRC trên Byte1..7.
/// (Ứng viên cũ "KHÔNG xorout" = 0xB4 SAI, khớp 0/14 — đã loại.)</summary>
public static class Crc8
{
    public static byte J1850(ReadOnlySpan<byte> d) => Crc(d, 0x1D, 0xFF, false);       // 0xB4 — biến thể no-xorout (đã loại cho VF3)
    public static byte J1850Xor(ReadOnlySpan<byte> d) => Crc(d, 0x1D, 0xFF, true);     // FACT: khung VF3 (check 0x4B)
    public static byte Autosar(ReadOnlySpan<byte> d) => Crc(d, 0x2F, 0xFF, true);       // CRC-8/AUTOSAR
    public static byte Sum8(ReadOnlySpan<byte> d) { int s = 0; foreach (var b in d) s += b; return (byte)(~s & 0xFF); }

    private static byte Crc(ReadOnlySpan<byte> d, int poly, int init, bool xorout)
    {
        int crc = init;
        foreach (var b in d) { crc ^= b; for (int i = 0; i < 8; i++) crc = (crc & 0x80) != 0 ? ((crc << 1) ^ poly) & 0xFF : (crc << 1) & 0xFF; }
        return (byte)(xorout ? crc ^ 0xFF : crc);
    }
}

public sealed class BmsSim
{
    private readonly Dbc _dbc;
    private readonly CanetPump _pump;
    // giá trị vật lý theo (msgId -> sigName -> phys). Thiếu = 0 (an toàn).
    private readonly Dictionary<uint, Dictionary<string, double>> _vals = new();
    private readonly Dictionary<uint, byte> _rc = new();          // bộ đếm RC RIÊNG từng ID
    private readonly Dictionary<uint, byte[]> _tpl = new();       // khuôn byte cố định theo ID (từ hồ sơ pack LOCAL)

    /// <summary>Khung VF3: Byte1[3:0] = Rolling Counter, Byte0 = CRC-8/J1850-xorout trên Byte1..7.
    /// *** ĐO TRÊN LOG CAN THẬT (D:\SystemPlatform\CanDebug, 03/12/2026) ***
    ///   · RC đếm 0..15 RIÊNG TỪNG ID (khung kế cùng ID = +1: 100 %; so với khung ID khác: ~3 %).
    ///   · Khung KHÔNG khai tín hiệu checksum + counter trong DBC thì KHÔNG có CRC/RC (byte 0/1 là dữ liệu).
    /// Vì vậy guard chỉ áp cho message mà DBC khai cả hai tín hiệu đó (xem HasGuard).</summary>
    public bool Vf3FrameGuard = true;
    /// <summary>Giá trị RC khởi đầu cho ID chưa phát lần nào (mặc định 0, như log thật).</summary>
    public byte Rolling;

    public BmsSim(Dbc dbc, CanetPump pump) { _dbc = dbc; _pump = pump; }

    /// <summary>Message có khai checksum 8 bit ở byte 0 VÀ counter 4 bit ở nibble thấp byte 1 (theo vị trí, không theo tên/ID).</summary>
    public static bool HasGuard(DbcMessage m)
    {
        if (m.Dlc < 2) return false;
        bool crc = m.Signals.Any(s => s.Length == 8 && ((!s.LittleEndian && s.StartBit == 7) || (s.LittleEndian && s.StartBit == 0)) && IsChk(s.Name));
        bool rc = m.Signals.Any(s => s.Length == 4 && ((!s.LittleEndian && s.StartBit == 11) || (s.LittleEndian && s.StartBit == 8)) && IsCnt(s.Name));
        return crc && rc;
    }
    private static bool IsChk(string n) { n = n.ToLowerInvariant(); return n.Contains("check") || n.Contains("chk") || n.Contains("chsk") || n.Contains("crc"); }
    private static bool IsCnt(string n) { n = n.ToLowerInvariant(); return n.Contains("roll") || n.Contains("count") || n.Contains("aliv") || n.Contains("alv"); }

    /// <summary>Đặt giá trị vật lý 1 tín hiệu (theo tên message + tên signal trong DBC khách).</summary>
    public bool Set(string msgName, string sigName, double phys)
    {
        var m = _dbc.ByName(msgName); if (m?.Sig(sigName) == null) return false;
        if (!_vals.TryGetValue(m.Id, out var d)) _vals[m.Id] = d = new();
        d[sigName] = phys; return true;
    }

    /// <summary>Khuôn byte cố định cho 1 ID (đủ Dlc byte). Khi có khuôn: chỉ tín hiệu đã Set mới ghi đè lên khuôn.</summary>
    public void SetTemplate(uint id, byte[] bytes) => _tpl[id] = (byte[])bytes.Clone();

    /// <summary>Mã hoá 1 message thành payload theo giá trị hiện tại (thiếu=0, hoặc theo khuôn nếu có).</summary>
    public byte[] Encode(DbcMessage m)
    {
        var data = new byte[m.Dlc];
        _vals.TryGetValue(m.Id, out var d);
        bool tpl = _tpl.TryGetValue(m.Id, out var t);
        if (tpl) Array.Copy(t!, data, Math.Min(t!.Length, data.Length));
        foreach (var s in m.Signals)
        {
            if (d != null && d.TryGetValue(s.Name, out var x)) SignalCodec.PackPhys(s, x, data);
            else if (!tpl) SignalCodec.PackPhys(s, 0, data);
        }
        if (Vf3FrameGuard && HasGuard(m))   // RC @Byte1[3:0] rồi CRC @Byte0 (trên Byte1..7)
        {
            byte rc = _rc.TryGetValue(m.Id, out var r) ? r : (byte)((Rolling & 0x0F) % RcModulo);
            data[1] = (byte)((data[1] & 0xF0) | rc);
            data[0] = Crc8.J1850Xor(data.AsSpan(1));
            _rc[m.Id] = (byte)((rc + 1) % RcModulo);     // mỗi ID tự đếm
        }
        return data;
    }

    /// <summary>Đăng ký các message (theo tên + chu kỳ ms) vào CanetPump. cycleMs=0 -> lấy từ DBC.</summary>
    public int Register(IEnumerable<(string name, int cycleMs)> frames)
    {
        int n = 0;
        foreach (var (name, cyc) in frames)
        {
            var m = _dbc.ByName(name); if (m == null) continue;
            int period = cyc > 0 ? cyc : (m.CycleMs > 0 ? m.CycleMs : 100);
            _pump.Add(m.Id, period, () => Encode(m));        // payload sinh LÚC phát (giá trị mới nhất)
            n++;
        }
        return n;
    }

    /// <summary>Số giá trị của bộ đếm RC. Đo trên dữ liệu thật: khung phần mềm trạm phát (rest-bus) đếm 0..15 → 16;
    /// khung do BMS VF3 thật phát đếm 0..14 → đặt 15 khi GIẢ pack.</summary>
    public int RcModulo { get; set; } = 16;

    /// <summary>Đăng ký MỌI message có chu kỳ trong DBC — kể cả ID do chính BMS phát. Chỉ dùng khi GIẢ pack (không có BMS thật trên bus).</summary>
    public int RegisterAllCyclic()
        => Register(_dbc.Messages.Where(m => m.CycleMs > 0).Select(m => (m.Name, m.CycleMs)));

    /// <summary>Rest-bus cho BMS THẬT: mọi message có chu kỳ, TRỪ message do nút <paramref name="rxNode"/> phát
    /// (không được phát đè ID của chính BMS lên bus).</summary>
    public int RegisterRestBus(string rxNode = "BMS")
        => Register(_dbc.Messages.Where(m => m.CycleMs > 0 && !m.Transmitter.Contains(rxNode, StringComparison.OrdinalIgnoreCase)).Select(m => (m.Name, m.CycleMs)));
}
