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

/// <summary>Card DO dùng chung nhiều kênh (mỗi kênh một port 8 bit): thêm dọn theo kênh + dọn cả card. Thật = Pci1734Daq; mô phỏng = SimChannelDo.</summary>
public interface IChannelDo : IDigitalOut, IDisposable
{
    void ZeroChannel(int ch);
    void AllZero();
}

/// <summary>Card DO GIẢ cho mô phỏng nhiều kênh: ghi lại mọi lần đổi bit kèm thời điểm (để kiểm thứ tự "Stop trước, mở rơ-le sau").</summary>
public sealed class SimChannelDo : IChannelDo
{
    private readonly bool[] _bits = new bool[32]; private readonly object _lk = new();
    public readonly List<(long ms, int bit, bool on)> Log = new();
    public int Count => 32; public string Name => "SIM-DO32";
    public void SetBit(int bit, bool on) { lock (_lk) { if ((uint)bit >= 32 || _bits[bit] == on) return; _bits[bit] = on; Log.Add((Environment.TickCount64, bit, on)); } }
    public bool GetBit(int bit) { lock (_lk) return (uint)bit < 32 && _bits[bit]; }
    public void ZeroChannel(int ch) { for (int b = (ch - 1) * 8; b < ch * 8; b++) SetBit(b, false); }
    public void AllZero() { for (int b = 0; b < 32; b++) SetBit(b, false); }
    public bool AnyOn { get { lock (_lk) return _bits.Any(x => x); } }
    public void Dispose() { AllZero(); }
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
