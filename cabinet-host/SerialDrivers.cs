// SerialDrivers.cs — E-STOP (COM5) + DWST5 nhiệt-ẩm (COM6) qua serial (P1). CLEAN-ROOM Red-Blue.
// CHỈ build khi RB_SERIAL (cần package System.IO.Ports) — clone offline khỏi cần restore.
//   bật: dotnet build -c Release -p:DefineConstants=RB_SERIAL
// Khảo sát rnbc-hwtest: E-STOP = query/response COM5, POLL mỗi 50 ms; đọc lỗi/timeout = COI NHƯ MẤT (fail-safe).
// *** ĐỐI CHIẾU RIG ***: khung query COM5 + baud + bản đồ thanh ghi DWST5 (COM6) phải xác nhận trên thiết bị thật.
#if RB_SERIAL
using System.IO.Ports;

namespace RbCabinetHost;

/// <summary>Đọc E-STOP đấu TRỰC TIẾP qua TX-RX của COM, poll nền 50 ms. IEstopSource cho SafetyGuard.
/// Cơ chế (xác minh thực tế): phát 1 byte nonce; echo lại = tiếp điểm NC đóng = E-STOP NHẢ = an toàn;
/// không echo = tiếp điểm hở = E-STOP NHẤN / đứt dây = KHÔNG an toàn (fail-safe).</summary>
public sealed class SerialEstop : IEstopSource, IDisposable
{
    private readonly SerialPort _sp;
    private volatile bool _ok;
    private readonly Thread _poll;
    private volatile bool _run = true;
    private readonly Random _rng = new();
    public string Name { get; }

    public SerialEstop(string com = "COM5", int baud = 9600)
    {
        Name = com;
        _sp = new SerialPort(com, baud) { ReadTimeout = 150, WriteTimeout = 150 };
        _sp.DtrEnable = true; _sp.RtsEnable = true;       // giữ line sẵn
        _sp.Open();
        _poll = new Thread(Loop) { IsBackground = true }; _poll.Start();
    }

    public bool EstopOk => _ok;

    private void Loop()
    {
        while (_run)
        {
            try
            {
                byte nonce = (byte)_rng.Next(1, 256);     // nonce ngẫu nhiên: echo đúng = TX-RX thông
                _sp.DiscardInBuffer(); _sp.Write(new[] { nonce }, 0, 1);
                int echo; try { echo = _sp.ReadByte(); } catch { echo = -1; }
                _ok = EstopLogic.IsSafe(nonce, echo);     // echo==nonce -> E-STOP nhả (an toàn); khác/mất -> nhấn/đứt (fail-safe)
            }
            catch { _ok = false; }                        // lỗi cổng = MẤT (fail-safe)
            Thread.Sleep(50);
        }
    }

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
