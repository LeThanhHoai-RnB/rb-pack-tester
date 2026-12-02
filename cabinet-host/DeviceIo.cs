// DeviceIo.cs — Interface thiết bị + mock (P1). CLEAN-ROOM Red-Blue.
// Nguyên tắc ARCH: mỗi Device I/O = interface + mock -> test logic OFFLINE (không cần tủ/HW).
// Driver THẬT (DAQNavi/CANET/SCPI/Modbus) hiện thực interface ở lớp riêng, chạy trên Advantech PC.
namespace RbCabinetHost;

/// <summary>32 ngõ ra số (Advantech PCI-1734). Mock cho test; thật = DAQNavi.</summary>
public interface IDigitalOut
{
    int Count { get; }
    void SetBit(int bit, bool on);
    bool GetBit(int bit);         // đọc-lại trạng thái đã ghi
    string Name { get; }
}

/// <summary>Cổng CAN (ZLG CANET). Mock đếm/ghi khung; thật = socket 400x CAN-FD.</summary>
public interface ICanPort
{
    void Send(uint id, byte[] data, bool extended = true);
    string Name { get; }
}

// ---- Mock cho test offline ----

public sealed class MockDigitalOut : IDigitalOut
{
    private readonly bool[] _bits;
    public MockDigitalOut(int count = 32) => _bits = new bool[count];
    public int Count => _bits.Length;
    public void SetBit(int bit, bool on) { if ((uint)bit < (uint)_bits.Length) _bits[bit] = on; }
    public bool GetBit(int bit) => (uint)bit < (uint)_bits.Length && _bits[bit];
    public string Name => "MOCK-DO32";
    public uint Word => BitsToWord();
    private uint BitsToWord() { uint w = 0; for (int i = 0; i < _bits.Length && i < 32; i++) if (_bits[i]) w |= 1u << i; return w; }
}

public sealed class MockCanPort : ICanPort
{
    public readonly List<(uint Id, byte[] Data)> Sent = new();
    public void Send(uint id, byte[] data, bool extended = true) => Sent.Add((id, (byte[])data.Clone()));
    public string Name => "MOCK-CAN";
    public int CountId(uint id) => Sent.Count(x => x.Id == id);
}
