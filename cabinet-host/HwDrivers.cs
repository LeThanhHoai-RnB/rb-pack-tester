// HwDrivers.cs — Driver THẬT dùng socket/stdlib (P1). CLEAN-ROOM Red-Blue.
// Build MỌI NƠI (System.Net.Sockets in-box). CHỈ chạy/validate trên RIG có E-STOP, KHÔNG tủ vận hành.
// Phần wire-format có ĐÁNH DẤU "ĐỐI CHIẾU RIG" là chỗ phải xác nhận với manual/thiết bị thật (đừng tin mù).
using System.Net.Sockets;
using System.Text;

namespace RbCabinetHost;

// ─────────────────────────────────────────────────────────────────────────
// CANET (ZLG CANET-2E-U) — bơm khung CAN qua TCP (server mode, port 4001..4004).
// XÁC MINH (RE DeepSeek + send_canet.py): 2× CANET 10.227.234.5/.6; khớp ".5:4003 -> 0x1004 kênh 2".
// CAN-FD 500K/2M non-ISO; TỐC ĐỘ do CANET tự cấu hình (PC KHÔNG đặt). VF3 ID 29-bit (extended).
// ─────────────────────────────────────────────────────────────────────────

/// <summary>Mã hoá 1 khung CAN -> gói CANET. Tách interface để đổi 1 chỗ nếu model khác.</summary>
public interface ICanetCodec { byte[] Encode(uint id, byte[] data, bool extended, int channel); }

/// <summary>ZLG CANET-2E-U (TCP) gói 14B: [0]=info(bit7 EFF/29-bit, bit6 RTR, low4 DLC)
/// · [1]=channel(0/1) · [2..5]=ID 32-bit LITTLE-endian · [6..13]=data(8).</summary>
public sealed class ZlgCanet2EU : ICanetCodec
{
    public byte[] Encode(uint id, byte[] data, bool extended, int channel)
    {
        int dlc = Math.Min(data.Length, 8);
        var f = new byte[14];
        f[0] = (byte)((extended ? 0x80 : 0) | (dlc & 0x0F));
        f[1] = (byte)(channel & 0x01);
        f[2] = (byte)id; f[3] = (byte)(id >> 8); f[4] = (byte)(id >> 16); f[5] = (byte)(id >> 24);
        Array.Copy(data, 0, f, 6, dlc);
        return f;
    }
}

/// <summary>ICanPort thật: TCP tới CANET (server mode). Mỗi instance = 1 bus (channel cố định).</summary>
public sealed class CanetTcp : ICanPort, IDisposable
{
    private readonly TcpClient _tcp = new();
    private NetworkStream? _ns;
    private readonly ICanetCodec _codec;
    private readonly string _ip; private readonly int _port, _ch;
    public string Name { get; }

    public CanetTcp(string canetIp, int port, int channel = 0, ICanetCodec? codec = null)
    { _ip = canetIp; _port = port; _ch = channel; _codec = codec ?? new ZlgCanet2EU(); Name = $"CANET {canetIp}:{port} ch{channel}"; }

    public bool Connect(int timeoutMs = 2000)
    { try { if (!_tcp.ConnectAsync(_ip, _port).Wait(timeoutMs)) return false; _ns = _tcp.GetStream(); return true; } catch { return false; } }

    public void Send(uint id, byte[] data, bool extended = true)   // VF3 = ID 29-bit (extended)
    { var pkt = _codec.Encode(id, data, extended, _ch); _ns?.Write(pkt, 0, pkt.Length); }

    /// <summary>Đọc khung CAN tủ/BMS đẩy về (ZLG forward bus -> client) trong maxMs. Trả (id, data) đã bóc.</summary>
    public List<(uint id, byte[] data)> ReadFrames(int maxMs)
    {
        var outp = new List<(uint, byte[])>();
        if (_ns == null) return outp;
        var buf = new List<byte>();
        _tcp.ReceiveTimeout = 200;
        long end = Environment.TickCount64 + maxMs;
        var tmp = new byte[4096];
        while (Environment.TickCount64 < end)
        {
            int n; try { n = _ns.Read(tmp, 0, tmp.Length); } catch { break; }   // timeout
            if (n <= 0) break;
            for (int i = 0; i < n; i++) buf.Add(tmp[i]);
            while (buf.Count >= 14)
            {
                int dlc = buf[0] & 0x0F;
                uint id = (uint)(buf[2] | (buf[3] << 8) | (buf[4] << 16) | (buf[5] << 24));
                var data = new byte[Math.Min(dlc, 8)];
                for (int k = 0; k < data.Length; k++) data[k] = buf[6 + k];
                outp.Add((id, data));
                buf.RemoveRange(0, 14);
            }
        }
        return outp;
    }

    public void Dispose() { _ns?.Dispose(); _tcp.Dispose(); }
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
