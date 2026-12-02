// SerialDrivers.cs — E-STOP (COM5) + DWST5 nhiệt-ẩm (COM6) qua serial (P1). CLEAN-ROOM Red-Blue.
// CHỈ build khi RB_SERIAL (cần package System.IO.Ports) — clone offline khỏi cần restore.
//   bật: dotnet build -c Release -p:DefineConstants=RB_SERIAL
// Khảo sát rnbc-hwtest: E-STOP = query/response COM5, POLL mỗi 50 ms; đọc lỗi/timeout = COI NHƯ MẤT (fail-safe).
// *** ĐỐI CHIẾU RIG ***: khung query COM5 + baud + bản đồ thanh ghi DWST5 (COM6) phải xác nhận trên thiết bị thật.
#if RB_SERIAL
using System.IO.Ports;

namespace RbCabinetHost;

/// <summary>Đọc E-STOP qua COM5 (query/response), poll nền 50 ms. IEstopSource cho SafetyGuard.</summary>
public sealed class SerialEstop : IEstopSource, IDisposable
{
    private readonly SerialPort _sp;
    private readonly byte[] _query;          // *** ĐỐI CHIẾU RIG *** khung hỏi E-STOP
    private volatile bool _ok;
    private readonly Thread _poll;
    private volatile bool _run = true;
    public string Name { get; }

    public SerialEstop(string com = "COM5", int baud = 9600, byte[]? query = null)
    {
        Name = com;
        _query = query ?? new byte[] { 0x3F };            // '?' tạm — PHẢI đối chiếu khung thật
        _sp = new SerialPort(com, baud) { ReadTimeout = 150, WriteTimeout = 150 };
        _sp.Open();
        _poll = new Thread(Loop) { IsBackground = true }; _poll.Start();
    }

    public bool EstopOk => _ok;

    private void Loop()
    {
        while (_run)
        {
            try { _sp.DiscardInBuffer(); _sp.Write(_query, 0, _query.Length);
                  int b = _sp.ReadByte(); _ok = IsSafe(b); }      // có phản hồi hợp lệ = an toàn
            catch { _ok = false; }                                // timeout/lỗi = MẤT (fail-safe)
            Thread.Sleep(50);
        }
    }
    // *** ĐỐI CHIẾU RIG ***: byte/giá trị phản hồi báo "mạch E-STOP đóng". Tạm: khác 0 = an toàn.
    private static bool IsSafe(int resp) => resp > 0;

    public void Dispose() { _run = false; try { _poll.Join(300); } catch { } _ok = false; _sp.Dispose(); }
}

/// <summary>DWST5 nhiệt-ẩm qua Modbus RTU (COM6). Dùng làm interlock phụ cho SafetyGuard.</summary>
public sealed class Dwst5Modbus : IDisposable
{
    private readonly SerialPort _sp;
    private readonly byte _slave;
    public string Name { get; }
    // *** ĐỐI CHIẾU RIG *** địa chỉ thanh ghi + hệ số (manual DWST5). Tạm: 2 reg từ 0x0000 = nhiệt,ẩm ×0.1.
    private const ushort RegStart = 0x0000; private const ushort RegCount = 2;

    public Dwst5Modbus(string com = "COM6", int baud = 9600, byte slave = 1)
    { Name = com; _slave = slave; _sp = new SerialPort(com, baud) { ReadTimeout = 300, WriteTimeout = 300 }; _sp.Open(); }

    /// <summary>Đọc (nhiệt °C, ẩm %). Trả null nếu lỗi.</summary>
    public (double tempC, double rh)? Read()
    {
        try
        {
            var req = ModbusRtu.ReadHolding(_slave, RegStart, RegCount);
            _sp.DiscardInBuffer(); _sp.Write(req, 0, req.Length);
            Thread.Sleep(60);
            var buf = new byte[3 + RegCount * 2 + 2]; int got = 0;
            while (got < buf.Length) { int r = _sp.Read(buf, got, buf.Length - got); if (r <= 0) break; got += r; }
            var regs = ModbusRtu.ParseHolding(buf);
            if (regs is null || regs.Length < 2) return null;
            return (regs[0] * 0.1, regs[1] * 0.1);
        }
        catch { return null; }
    }
    public void Dispose() => _sp.Dispose();
}
#endif
