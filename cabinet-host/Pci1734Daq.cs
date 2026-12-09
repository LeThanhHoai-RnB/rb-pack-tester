// Pci1734Daq.cs — Driver THẬT PCI-1734 qua Advantech DAQNavi (P1). CLEAN-ROOM Red-Blue.
// CHỈ build khi định nghĩa RB_DAQNAVI (cần Automation.BDaq.dll trên Advantech PC) — clone KHÔNG build phần này.
//   bật: dotnet build -c Release -p:DefineConstants=RB_DAQNAVI  (và tham chiếu Automation.BDaq)
// Hành vi (khớp khảo sát rnbc-hwtest): MỞ cổng -> ghi 0 cho CẢ 32 DO (an toàn) trước khi dùng.
// CHỈ chạy trên RIG có E-STOP. Lệnh set vẫn phải qua SafetyGuard ở lớp Pci1734Do.
#if RB_DAQNAVI
using Automation.BDaq;

namespace RbCabinetHost;

/// <summary>IDigitalOut thật trên PCI-1734 (InstantDoCtrl). device: vd "PCI-1734,BID#0".</summary>
public sealed class Pci1734Daq : IDigitalOut, IDisposable
{
    private readonly InstantDoCtrl _do = new();
    private readonly byte[] _ports;          // ảnh trạng thái từng port 8-bit
    private readonly object _lk = new();     // ghi an toàn đa luồng: nhiều kênh chung 1 card (mỗi kênh 1 port) chạy song song
    public string Name { get; }

    public Pci1734Daq(string device = "PCI-1734,BID#0")
    {
        Name = device;
        _do.SelectedDevice = new DeviceInformation(device);
        int nport = _do.Features.PortCount;      // PCI-1734 = 4 port × 8 = 32 DO
        _ports = new byte[nport];
        AllZero();                                // MỞ -> 32 DO về 0 (fail-safe mặc định)
    }

    public int Count => _ports.Length * 8;

    public void SetBit(int bit, bool on)
    {
        int p = bit / 8, b = bit % 8;
        if ((uint)p >= (uint)_ports.Length) return;
        lock (_lk)
        {
            byte v = _ports[p];
            v = (byte)(on ? (v | (1 << b)) : (v & ~(1 << b)));
            if (_do.Write(p, v) != ErrorCode.Success) throw new IOException($"PCI-1734 Write port{p} lỗi");
            _ports[p] = v;
        }
    }

    /// <summary>Ghi 0 cho RIÊNG port của 1 kênh (kênh n = port n−1) — dọn an toàn khi chạy song song, KHÔNG đụng port kênh khác.</summary>
    public void ZeroChannel(int ch)
    {
        int p = ch - 1;
        if ((uint)p >= (uint)_ports.Length) return;
        lock (_lk) { _do.Write(p, (byte)0); _ports[p] = 0; }
    }

    public bool GetBit(int bit)
    {
        int p = bit / 8, b = bit % 8;
        return (uint)p < (uint)_ports.Length && (_ports[p] & (1 << b)) != 0;
    }

    /// <summary>Ghi 0 cho tất cả port (dừng an toàn).</summary>
    public void AllZero() { lock (_lk) for (int p = 0; p < _ports.Length; p++) { _do.Write(p, (byte)0); _ports[p] = 0; } }

    public void Dispose() { try { AllZero(); } catch { } _do.Dispose(); }
}
#endif
