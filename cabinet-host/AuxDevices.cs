// AuxDevices.cs — Thiết bị phụ (P1): đo cách điện, buồng nhiệt, đồng hồ vạn năng, đo áp suất. CLEAN-ROOM Red-Blue.
// Chỉ ĐỌC/ghi tới thiết bị phụ (không phải tủ công suất). Driver thật = Modbus/SCPI; mock cho test.
// Đo cách điện nuôi cổng Insulation của orchestrator (VinFast ≥50kΩ).
namespace RbCabinetHost;

/// <summary>Máy đo cách điện: trả điện trở cách điện (kΩ). <0 = chưa có số đo.</summary>
public interface IInsulationMeter { double ReadKohm(); string Name { get; } }

/// <summary>Buồng nhiệt/chiller: đọc + đặt nhiệt độ (°C).</summary>
public interface IThermalChamber { double ReadTempC(); void SetTempC(double c); string Name { get; } }

/// <summary>Đồng hồ vạn năng / đo áp suất (đọc 1 giá trị).</summary>
public interface IAnalogReader { double Read(); string Name { get; } }

// ── Mock (test/dev) ────────────────────────────────────────────────
public sealed class MockInsulationMeter : IInsulationMeter
{
    public double Kohm;                       // đặt tay cho test
    public MockInsulationMeter(double kohm = 100) => Kohm = kohm;
    public double ReadKohm() => Kohm;
    public string Name => "MOCK-INSUL";
}

public sealed class MockThermalChamber : IThermalChamber
{
    public double TempC;
    public MockThermalChamber(double c = 25) => TempC = c;
    public double ReadTempC() => TempC;
    public void SetTempC(double c) => TempC = c;
    public string Name => "MOCK-CHAMBER";
}

/// <summary>Đọc cách điện qua Modbus-RTU (thanh ghi holding). Transceive = gửi khung → nhận đáp (serial trên rig).
/// *** framing/scale CHƯA CHỐT *** — reg/đơn vị theo datasheet máy đo thật; đối chiếu rig.</summary>
public sealed class InsulationMeterModbus : IInsulationMeter
{
    private readonly Func<byte[], byte[]> _xfer;
    private readonly byte _slave; private readonly ushort _reg; private readonly double _scale;
    public InsulationMeterModbus(Func<byte[], byte[]> transceive, byte slave = 1, ushort reg = 0, double scaleKohmPerLsb = 1.0)
    { _xfer = transceive; _slave = slave; _reg = reg; _scale = scaleKohmPerLsb; }

    public double ReadKohm()
    {
        var req = ModbusRtu.ReadHolding(_slave, _reg, 1);
        var resp = _xfer(req);
        var regs = ModbusRtu.ParseHolding(resp);
        return regs is { Length: >= 1 } ? regs[0] * _scale : -1;   // <0 = lỗi/không đáp
    }
    public string Name => $"INSUL-MODBUS(slave{_slave},reg{_reg})";
}

/// <summary>Phản hồi tủ THẬT: ghép đo realtime (0x1001/0x1004) + đo cách điện từ máy đo phụ.
/// Thay MockFeedback khi chạy rig. Các giá trị realtime do lớp monitor cập nhật.</summary>
public sealed class LiveFeedback : ICabinetFeedback
{
    private readonly IInsulationMeter _insul;
    public LiveFeedback(IInsulationMeter insul) => _insul = insul;

    public bool BmsOnline { get; set; }
    public bool HvilOk { get; set; }
    public int SysSts { get; set; }
    public int HvSts { get; set; }
    public double PackVolt { get; set; }
    public double InsulationKohm => _insul.ReadKohm();   // đọc trực tiếp từ máy đo
}
