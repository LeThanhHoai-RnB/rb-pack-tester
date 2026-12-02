// BmsSim.cs — Giả pack BMS từ DBC khách -> bơm qua CanetPump (P2). CLEAN-ROOM Red-Blue.
// Đánh thức BMS để kênh vào bước (tránh E52). ID/tên tín hiệu LẤY TỪ DBC KHÁCH lúc chạy — KHÔNG nhúng.
// Giá trị mặc định AN TOÀN theo khảo sát sim: HV Off, HVIL 0, dòng 0 ("khoá") trước khi cho chạy.
// Mọi phát khung qua SafetyGuard (CanetPump đã gate).
namespace RbCabinetHost;

public sealed class BmsSim
{
    private readonly Dbc _dbc;
    private readonly CanetPump _pump;
    // giá trị vật lý theo (msgId -> sigName -> phys). Thiếu = 0 (an toàn).
    private readonly Dictionary<uint, Dictionary<string, double>> _vals = new();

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
