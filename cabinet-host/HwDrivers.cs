// HwDrivers.cs — Driver THẬT dùng socket/stdlib (P1). CLEAN-ROOM Red-Blue.
// Build MỌI NƠI (System.Net.Sockets in-box). CHỈ chạy/validate trên RIG có E-STOP, KHÔNG tủ vận hành.
// Phần wire-format có ĐÁNH DẤU "ĐỐI CHIẾU RIG" là chỗ phải xác nhận với manual/thiết bị thật (đừng tin mù).
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace RbCabinetHost;

// ─────────────────────────────────────────────────────────────────────────
// CANET (ZLG) — bơm khung CAN qua UDP. Khảo sát: CANET IP riêng :400x, PC UDP-bind 192.168.1.50,
//   frame VF3 ID 11-bit, TỐC ĐỘ CAN do CANET tự cấu hình (PC KHÔNG đặt).
// ─────────────────────────────────────────────────────────────────────────

/// <summary>Mã hoá 1 khung CAN -> gói cho CANET. Tách interface để đổi 1 chỗ nếu model khác.</summary>
public interface ICanetCodec { byte[] Encode(uint id, byte[] data, bool extended); }

/// <summary>ZLG CANET gói cố định 13B (classic CAN). *** ĐỐI CHIẾU RIG *** với model CANET thật.
/// Layout: [0]=info(bit7 EFF, bit6 RTR, low4=DLC) · [1..4]=ID big-endian · [5..12]=data(8).</summary>
public sealed class ZlgCanetCodec : ICanetCodec
{
    public byte[] Encode(uint id, byte[] data, bool extended)
    {
        int dlc = Math.Min(data.Length, 8);
        var f = new byte[13];
        f[0] = (byte)((extended ? 0x80 : 0) | (dlc & 0x0F));
        f[1] = (byte)(id >> 24); f[2] = (byte)(id >> 16); f[3] = (byte)(id >> 8); f[4] = (byte)id;
        Array.Copy(data, 0, f, 5, dlc);
        return f;
    }
}

/// <summary>ICanPort thật: UDP tới CANET. localBind = 192.168.1.50 (khảo sát).</summary>
public sealed class CanetUdp : ICanPort, IDisposable
{
    private readonly UdpClient _udp;
    private readonly IPEndPoint _dst;
    private readonly ICanetCodec _codec;
    public string Name { get; }

    public CanetUdp(string canetIp, int port, string? localBind = "192.168.1.50", ICanetCodec? codec = null)
    {
        _codec = codec ?? new ZlgCanetCodec();
        _udp = localBind is null ? new UdpClient() : new UdpClient(new IPEndPoint(IPAddress.Parse(localBind), 0));
        _dst = new IPEndPoint(IPAddress.Parse(canetIp), port);
        Name = $"CANET {canetIp}:{port}";
    }
    public void Send(uint id, byte[] data, bool extended = false)   // VF3 pack = ID 11-bit
    { var pkt = _codec.Encode(id, data, extended); _udp.Send(pkt, pkt.Length, _dst); }
    public void Dispose() => _udp.Dispose();
}

// ─────────────────────────────────────────────────────────────────────────
// Victor — nguồn/phát xung qua SCPI trên TCP :8010 (khảo sát .3/.4:8010).
// SCPI là text; tập lệnh cụ thể của Victor *** ĐỐI CHIẾU RIG *** (model/manual).
// ─────────────────────────────────────────────────────────────────────────
public sealed class VictorScpi : IDisposable
{
    private readonly TcpClient _tcp = new();
    private NetworkStream? _ns;
    public string Name { get; }
    public VictorScpi(string ip, int port = 8010) { Name = $"Victor {ip}:{port}"; _ip = ip; _port = port; }
    private readonly string _ip; private readonly int _port;

    public bool Connect(int timeoutMs = 2000)
    { try { if (!_tcp.ConnectAsync(_ip, _port).Wait(timeoutMs)) return false; _ns = _tcp.GetStream(); return true; } catch { return false; } }

    /// <summary>Gửi 1 lệnh SCPI (tự thêm '\n').</summary>
    public void Send(string scpi) { var b = Encoding.ASCII.GetBytes(scpi + "\n"); _ns!.Write(b, 0, b.Length); }

    /// <summary>Gửi query, đọc 1 dòng đáp.</summary>
    public string Query(string scpi, int timeoutMs = 1000)
    {
        Send(scpi); _ns!.ReadTimeout = timeoutMs; var sb = new StringBuilder(); var buf = new byte[1];
        try { while (_ns.Read(buf, 0, 1) == 1) { if (buf[0] == '\n') break; if (buf[0] != '\r') sb.Append((char)buf[0]); } } catch { }
        return sb.ToString();
    }
    public string Idn() => Query("*IDN?");     // kiểm kết nối an toàn (không phát năng lượng)
    public void Dispose() { _ns?.Dispose(); _tcp.Dispose(); }
}

// ─────────────────────────────────────────────────────────────────────────
// Modbus RTU codec (THUẦN byte — test offline). Dwst5 (COM6) đọc nhiệt-ẩm = interlock phụ.
// Bản đồ thanh ghi nhiệt-ẩm của DWST5 *** ĐỐI CHIẾU RIG *** (manual DWST5).
// ─────────────────────────────────────────────────────────────────────────
public static class ModbusRtu
{
    /// <summary>CRC16/Modbus (poly 0xA001, init 0xFFFF).</summary>
    public static ushort Crc16(ReadOnlySpan<byte> d)
    {
        ushort crc = 0xFFFF;
        foreach (var b in d) { crc ^= b; for (int i = 0; i < 8; i++) crc = (crc & 1) != 0 ? (ushort)((crc >> 1) ^ 0xA001) : (ushort)(crc >> 1); }
        return crc;
    }
    /// <summary>Dựng khung đọc holding register (func 0x03).</summary>
    public static byte[] ReadHolding(byte slave, ushort start, ushort count)
    {
        var f = new byte[8];
        f[0] = slave; f[1] = 0x03; f[2] = (byte)(start >> 8); f[3] = (byte)start;
        f[4] = (byte)(count >> 8); f[5] = (byte)count;
        ushort c = Crc16(f.AsSpan(0, 6)); f[6] = (byte)c; f[7] = (byte)(c >> 8);
        return f;
    }
    /// <summary>Bóc đáp func 0x03 -> mảng u16. Trả null nếu sai CRC/func/độ dài.</summary>
    public static ushort[]? ParseHolding(byte[] resp)
    {
        if (resp.Length < 5 || resp[1] != 0x03) return null;
        int n = resp[2]; if (resp.Length != 3 + n + 2) return null;
        ushort got = (ushort)(resp[^2] | (resp[^1] << 8));
        if (got != Crc16(resp.AsSpan(0, resp.Length - 2))) return null;
        var o = new ushort[n / 2];
        for (int i = 0; i < o.Length; i++) o[i] = (ushort)((resp[3 + i * 2] << 8) | resp[4 + i * 2]);
        return o;
    }
}
