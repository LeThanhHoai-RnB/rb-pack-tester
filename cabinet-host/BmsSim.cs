// BmsSim.cs — Giả pack BMS từ DBC khách -> bơm qua CanetPump (P2). CLEAN-ROOM Red-Blue.
// Đánh thức BMS để kênh vào bước (tránh E52). ID/tên tín hiệu LẤY TỪ DBC KHÁCH lúc chạy — KHÔNG nhúng.
// Giá trị mặc định AN TOÀN theo khảo sát sim: HV Off, HVIL 0, dòng 0 ("khoá") trước khi cho chạy.
// Mọi phát khung qua SafetyGuard (CanetPump đã gate).
namespace RbCabinetHost;

/// <summary>CRC8 cho khung BMS VF3. SAE J1850 (poly 0x1D, init 0xFF, KHÔNG xorout).
/// *** ỨNG VIÊN — CHƯA CHỐT *** (DBC không có); chốt bằng gb.bms/pt.bms hoặc trace CAN-FD thật.</summary>
public static class Crc8
{
    public static byte J1850(ReadOnlySpan<byte> d) => Crc(d, 0x1D, 0xFF, false);
    // B2: biến thể để thử khi chốt checksum model khác (BA/PT…).
    public static byte J1850Xor(ReadOnlySpan<byte> d) => Crc(d, 0x1D, 0xFF, true);     // SAE-J1850 đủ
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

    /// <summary>Khung VF3: Byte1[3:0]=Rolling Counter (0–14, nibble THẤP — theo DBC gốc), Byte0=CRC8 trên Byte1..7.</summary>
    public bool Vf3FrameGuard = true;
    public byte Rolling;                    // tăng mỗi chu kỳ bơm (0..15)
    public void AdvanceRolling() => Rolling = (byte)((Rolling + 1) & 0x0F);

    public BmsSim(Dbc dbc, CanetPump pump) { _dbc = dbc; _pump = pump; }

    /// <summary>Đặt giá trị vật lý 1 tín hiệu (theo tên message + tên signal trong DBC khách).</summary>
    public bool Set(string msgName, string sigName, double phys)
    {
        var m = _dbc.ByName(msgName); if (m?.Sig(sigName) == null) return false;
        if (!_vals.TryGetValue(m.Id, out var d)) _vals[m.Id] = d = new();
        d[sigName] = phys; return true;
    }

    /// <summary>Mã hoá 1 message thành payload theo giá trị hiện tại (thiếu=0).</summary>
    public byte[] Encode(DbcMessage m)
    {
        var data = new byte[m.Dlc];
        _vals.TryGetValue(m.Id, out var d);
        foreach (var s in m.Signals)
        {
            double v = (d != null && d.TryGetValue(s.Name, out var x)) ? x : 0;
            SignalCodec.PackPhys(s, v, data);
        }
        if (Vf3FrameGuard && data.Length >= 2)   // RC @Byte1[3:0] (nibble THẤP) rồi CRC @Byte0 (trên Byte1..7)
        {
            data[1] = (byte)((data[1] & 0xF0) | (Rolling & 0x0F));
            data[0] = Crc8.J1850(data.AsSpan(1));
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

    /// <summary>Đăng ký mọi message có chu kỳ (GenMsgCycleTime) trong DBC.</summary>
    public int RegisterAllCyclic()
        => Register(_dbc.Messages.Where(m => m.CycleMs > 0).Select(m => (m.Name, m.CycleMs)));
}
