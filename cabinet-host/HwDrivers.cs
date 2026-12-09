// HwDrivers.cs — Driver THẬT dùng socket/stdlib (P1). CLEAN-ROOM Red-Blue.
// Build MỌI NƠI (System.Net.Sockets in-box). CHỈ chạy/validate trên RIG có E-STOP, KHÔNG tủ vận hành.
// Phần wire-format có ĐÁNH DẤU "ĐỐI CHIẾU RIG" là chỗ phải xác nhận với manual/thiết bị thật (đừng tin mù).
using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace RbCabinetHost;

// ─────────────────────────────────────────────────────────────────────────
// CANET (ZLG CANET-2E-U) — bơm khung CAN qua TCP (server mode, port 4001..4004).
// XÁC MINH (RE DeepSeek + send_canet.py): 2× CANET 10.227.234.5/.6; khớp ".5:4003 -> 0x1004 kênh 2".
// CAN-FD 500K/2M non-ISO; TỐC ĐỘ do CANET tự cấu hình (PC KHÔNG đặt). VF3 ID 29-bit (extended).
// ─────────────────────────────────────────────────────────────────────────

/// <summary>Mã hoá 1 khung CAN -> gói CANET. Tách interface để đổi 1 chỗ nếu model khác.</summary>
public interface ICanetCodec
{
    byte[] Encode(uint id, byte[] data, bool extended, int channel);
    int FrameSize => 14;
    (uint id, byte[] data) Decode(IReadOnlyList<byte> f)
    {
        int dlc = Math.Min(f[0] & 0x0F, 8);
        uint id = (uint)(f[2] | (f[3] << 8) | (f[4] << 16) | (f[5] << 24));
        var d = new byte[dlc]; for (int k = 0; k < dlc; k++) d[k] = f[6 + k];
        return (id, d);
    }
}

/// <summary>ZLG CANET-TCP chuẩn 13B (CANET-4E-U của trạm — khảo sát 14-doi-chieu-haosen-r04):
/// [0]=info(bit7 EFF/29-bit, bit6 RTR, low4 DLC) · [1..4]=ID BIG-endian · [5..12]=data(8). Kênh = cổng TCP.</summary>
public sealed class ZlgCanet13 : ICanetCodec
{
    public int FrameSize => 13;
    public byte[] Encode(uint id, byte[] data, bool extended, int channel)
    {
        int dlc = Math.Min(data.Length, 8);
        var f = new byte[13];
        f[0] = (byte)((extended ? 0x80 : 0) | dlc);
        f[1] = (byte)(id >> 24); f[2] = (byte)(id >> 16); f[3] = (byte)(id >> 8); f[4] = (byte)id;
        Array.Copy(data, 0, f, 5, dlc);
        return f;
    }
    public (uint id, byte[] data) Decode(IReadOnlyList<byte> f)
    {
        int dlc = Math.Min(f[0] & 0x0F, 8);
        uint id = (uint)((f[1] << 24) | (f[2] << 16) | (f[3] << 8) | f[4]);
        var d = new byte[dlc]; for (int k = 0; k < dlc; k++) d[k] = f[5 + k];
        return (id, d);
    }
}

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
    private readonly List<byte> _rxBuf = new();
    private readonly ICanetCodec _codec;
    private readonly string _ip; private readonly int _port, _ch;
    public string Name { get; }

    public CanetTcp(string canetIp, int port, int channel = 0, ICanetCodec? codec = null)
    { _ip = canetIp; _port = port; _ch = channel; _codec = codec ?? new ZlgCanet13(); Name = $"CANET {canetIp}:{port} ch{channel}"; }

    public bool Connect(int timeoutMs = 2000)
    { try { if (!_tcp.ConnectAsync(_ip, _port).Wait(timeoutMs)) return false; _ns = _tcp.GetStream(); return true; } catch { return false; } }

    public void Send(uint id, byte[] data, bool extended = true)   // VF3 = ID 29-bit (extended)
    { var pkt = _codec.Encode(id, data, extended, _ch); _ns?.Write(pkt, 0, pkt.Length); }

    /// <summary>Đọc khung CAN tủ/BMS đẩy về (ZLG forward bus -> client) trong maxMs. Trả (id, data) đã bóc.</summary>
    public List<(uint id, byte[] data)> ReadFrames(int maxMs)
    {
        var outp = new List<(uint, byte[])>();
        if (_ns == null) return outp;
        var buf = _rxBuf;                                   // giữ phần khung dở giữa các lần gọi
        long end = Environment.TickCount64 + maxMs;
        var tmp = new byte[4096];
        while (true)
        {
            // KHÔNG chặn: chỉ đọc khi có dữ liệu (để vòng phát rest-bus giữ đúng chu kỳ 10–20 ms)
            if (!_ns.DataAvailable) { if (Environment.TickCount64 >= end) break; System.Threading.Thread.Yield(); continue; }   // Yield, không Sleep(1) (~15 ms trên Windows)
            int n; try { n = _ns.Read(tmp, 0, tmp.Length); } catch { break; }
            if (n <= 0) break;
            for (int i = 0; i < n; i++) buf.Add(tmp[i]);
            int fs = _codec.FrameSize;
            while (buf.Count >= fs)
            {
                outp.Add(_codec.Decode(buf));
                buf.RemoveRange(0, fs);
            }
        }
        return outp;
    }

    /// <summary>Bỏ mọi dữ liệu còn trong bộ đệm nhận (dùng lại kết nối cho lần chạy mới của cùng kênh).</summary>
    public void Drain() { _rxBuf.Clear(); if (_ns == null) return; try { var t = new byte[4096]; while (_ns.DataAvailable) if (_ns.Read(t, 0, t.Length) <= 0) break; } catch { } }
    /// <summary>Kết nối còn sống? (CANET đã đóng phía nó -> socket "đọc được" mà không có byte nào).</summary>
    public bool Alive { get { try { var sk = _tcp.Client; return _ns != null && sk != null && sk.Connected && !(sk.Poll(0, System.Net.Sockets.SelectMode.SelectRead) && sk.Available == 0); } catch { return false; } } }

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
    // Khoá trên CHÍNH kết nối: hai kênh (SOURce1/2) chung MỘT Victor, mỗi kênh một luồng. Không khoá thì câu hỏi/trả lời xen nhau
    // (09/12/2026: kênh 1 đọc 'NON', kênh 2 đọc 'O' -> báo nhầm "mất crash-PWM"; đọc hết giờ làm hỏng socket -> luồng kênh kia chết).
    private readonly object _io = new();
    public void Send(string scpi) { var b = Encoding.ASCII.GetBytes(scpi + "\n"); lock (_io) _ns!.Write(b, 0, b.Length); }

    /// <summary>Gửi query, đọc 1 dòng đáp. Gửi + đọc là MỘT thao tác nguyên khối (không luồng nào chen vào giữa).</summary>
    public string Query(string scpi, int timeoutMs = 1000)
    {
        lock (_io)
        {
            // bỏ byte trả lời MUỘN của câu hỏi trước (đã hết giờ đọc): không để câu hỏi này (có thể của kênh khác) nhận nhầm trả lời cũ
            try { var junk = new byte[256]; while (_ns!.DataAvailable) _ns.Read(junk, 0, junk.Length); } catch { }
            var b = Encoding.ASCII.GetBytes(scpi + "\n"); _ns!.Write(b, 0, b.Length);
            _ns.ReadTimeout = timeoutMs; var sb = new StringBuilder(); var buf = new byte[1];
            try { while (_ns.Read(buf, 0, 1) == 1) { if (buf[0] == '\n') break; if (buf[0] != '\r') sb.Append((char)buf[0]); } } catch { }
            return sb.ToString();
        }
    }
    public string Idn() => Query("*IDN?");     // kiểm kết nối an toàn (không phát năng lượng)
    public void Dispose() { _ns?.Dispose(); _tcp.Dispose(); }
}

// ─────────────────────────────────────────────────────────────────────────
// Crash-PWM (chống va chạm) — Victor AFG phát xung 4,17 Hz = "No Crash".
// BMS giám sát BMS_HWCrash_Sts; MẤT tín hiệu -> BMS hiểu CRASH -> CẮT HV.
// H19 (lỗi Haosen): "bật máy phát nhưng KHÔNG đọc lại" -> mất tín hiệu mà không ai biết.
//   -> ICrashSignal.On() ĐỌC LẠI xác nhận; orchestrator kiểm IsOn suốt pha HV.
// Tham số và chuỗi SCPI lấy từ CẤU HÌNH trạm (MongoDB TestDB.Scheme "VF3", bước 3 "Crash signal", đọc 03/12/2026):
//   duty 83 %, biên độ 9,99 V, offset 2,5 V, 4,17 Hz, dạng sóng ARB "CMOS"; mỗi kênh 1 ngõ ra:
//   CH1 = Victor A (.3) SOURce1, CH2 = Victor A SOURce2, CH3 = Victor B (.4) SOURce1, CH4 = Victor B SOURce2.
// Dạng sóng thực tại chân pack CHƯA đo bằng máy hiện sóng.
// ─────────────────────────────────────────────────────────────────────────
public interface ICrashSignal
{
    bool On();          // phát crash-PWM (=No Crash); TRẢ true nếu đọc-lại xác nhận đang phát
    void Off();         // tắt -> BMS hiểu crash -> cắt HV (fail-safe)
    bool IsOn { get; }  // đọc-lại trạng thái máy phát (H19)
    string Name { get; }
}

/// <summary>Crash-PWM qua Victor AFG. On() nạp sóng + bật + ĐỌC LẠI (OUTP?) xác nhận (H19).</summary>
public sealed class VictorCrashSignal : ICrashSignal, IDisposable
{
    private readonly VictorScpi _v;
    private readonly object _lk;              // khoá SCPI: hai kênh (SOURce1/2) chung MỘT Victor -> không để Send/Query xen nhau
    private readonly int _src; private readonly double _freq, _ampl, _offs, _duty; private readonly string _wave;
    public string Name { get; }

    /// <summary>Kênh test -> (IP Victor, ngõ ra) theo scheme VF3 của trạm.</summary>
    public static (string ip, int source) ForChannel(int channel) => (channel <= 2 ? "10.227.234.3" : "10.227.234.4", channel % 2 == 1 ? 1 : 2);

    public VictorCrashSignal(VictorScpi v, int source = 1, double freqHz = 4.17, double amplV = 9.99, double offsetV = 2.5, double dutyPct = 83.0, string wave = "CMOS", object? scpiLock = null)
    {
        if (source is not (1 or 2)) throw new ArgumentOutOfRangeException(nameof(source));
        _v = v; _lk = scpiLock ?? new object(); _src = source; _freq = freqHz; _ampl = amplV; _offs = offsetV; _duty = dutyPct; _wave = wave; Name = $"{v.Name} SOURce{source} crash-PWM";
    }

    private static string F(double x) => x.ToString(CultureInfo.InvariantCulture);   // KHÔNG theo locale (tránh dấu phẩy)

    /// <summary>Chuỗi lệnh đặt tham số, đúng thứ tự scheme của trạm (chưa gồm lệnh bật ngõ ra).</summary>
    public string[] SetupCommands() => new[]
    {
        $"SOURce{_src}:FUNCtion:SQUare:DCYCle {F(_duty)}",
        $"SOURce{_src}:VOLTage {F(_ampl)}",
        $"SOURce{_src}:VOLTage:OFFSet {F(_offs)}",
        $"SOURce{_src}:FREQuency {F(_freq)}",
        $"SOURce{_src}:FUNCtion:ARBitrary {_wave}",
    };

    public bool On()
    {
        foreach (var c in SetupCommands()) { _v.Send(c); System.Threading.Thread.Sleep(100); }
        _v.Send($"OUTPut{_src} ON");
        // H19: đọc lại — THỰC ĐO Victor 2015H settle ~1-2s, truy vấn ngay sau lệnh còn OFF -> poll tới khi ON.
        long end = Environment.TickCount64 + 3000;
        while (Environment.TickCount64 < end) { if (IsOn) return true; System.Threading.Thread.Sleep(200); }
        return IsOn;
    }
    public void Off() { try { _v.Send($"OUTPut{_src} OFF"); } catch { } }
    /// <summary>Đọc lại ngõ ra. Trả lời rõ "OFF/0" = mất tín hiệu ngay. Trả lời RỖNG hoặc lạ (hết giờ đọc, lệch nhịp) thì hỏi lại tối đa 3 lần rồi mới coi là mất;
    /// mỗi lần trả lời không rõ đều in ra để có bằng chứng (07/12/2026: nấc hv dừng vì một lần đọc lại không ra ON trong khi máy phát đo riêng vẫn ON suốt 10 s).</summary>
    public bool IsOn
    {
        get
        {
            for (int k = 1; k <= 3; k++)
            {
                var r = _v.Query($"OUTPut{_src}?").Trim();
                var clean = new string(r.Where(ch => ch < 128 && char.IsLetterOrDigit(ch)).ToArray());   // 07/12/2026: Victor có lúc trả 'çON' (dính một byte rác phía trước)
                if (clean is "1" or "ON" or "on") { if (clean != r) Console.WriteLine($"    [victor] OUTPut{_src}? trả lời '{r}' (có byte rác, đọc là ON)"); return true; }
                Console.WriteLine($"    [victor] OUTPut{_src}? lần {k} trả lời '{r}'");
                if (clean is "0" or "OFF" or "off") return false;
                System.Threading.Thread.Sleep(150);
            }
            return false;
        }
    }
    public void Dispose() => _v.Dispose();
}

/// <summary>Crash-PWM giả cho test. canTurnOn=false mô phỏng máy phát không lên (đọc lại=OFF).</summary>
public sealed class MockCrashSignal : ICrashSignal
{
    private bool _on; private readonly bool _canTurnOn;
    public MockCrashSignal(bool canTurnOn = true) => _canTurnOn = canTurnOn;
    public bool On() { _on = _canTurnOn; return _on; }
    public void Off() => _on = false;
    public bool IsOn => _on;
    public string Name => "MOCK-CRASH";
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
