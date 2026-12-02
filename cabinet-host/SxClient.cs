// SxClient.cs — Transport Sinexcel: TCP (10001/10004) đọc khung + UDP 10000 lifesync. CLEAN-ROOM.
// CHỈ ĐỌC ở P0: không có phương thức gửi lệnh GHI.
using System.Net;
using System.Net.Sockets;

namespace RbCabinetHost;

/// <summary>Client TCP tới tủ: gửi khung ĐỌC, nhận khung đáp. An toàn (không lệnh ghi).</summary>
public sealed class SxTcp : IDisposable
{
    private readonly TcpClient _tcp = new();
    private NetworkStream? _ns;
    private byte _sn = 1;
    private readonly List<byte> _rx = new();

    public bool Connect(string ip, int port, int timeoutMs = 3000)
    {
        var ar = _tcp.BeginConnect(IPAddress.Parse(ip), port, null, null);
        if (!ar.AsyncWaitHandle.WaitOne(timeoutMs)) return false;
        try { _tcp.EndConnect(ar); } catch { return false; }
        _tcp.ReceiveTimeout = timeoutMs;
        _ns = _tcp.GetStream();
        return true;
    }

    /// <summary>Gửi 1 yêu cầu ĐỌC, chờ 1 khung đáp. Trả body (hoặc null nếu timeout/không khung).</summary>
    public byte[]? Read(SxCmd cmd, int waitMs = 3000)
    {
        if (_ns is null) return null;
        var req = SxFrame.BuildRead((ushort)cmd, _sn++);
        _ns.Write(req, 0, req.Length);
        var deadline = Environment.TickCount64 + waitMs;
        var tmp = new byte[2048];
        while (Environment.TickCount64 < deadline)
        {
            // thử tách khung đã có trong buffer
            int consumed = SxFrame.TryParse(_rx.ToArray(), out var body, out var trlOk);
            if (consumed > 0) { _rx.RemoveRange(0, consumed); return body; }
            if (consumed < 0) { _rx.RemoveAt(0); continue; } // lệch header -> trượt 1 byte
            // cần thêm byte
            try
            {
                int n = _ns.Read(tmp, 0, tmp.Length);
                if (n <= 0) break;
                _rx.AddRange(tmp.AsSpan(0, n).ToArray());
            }
            catch (IOException) { break; } // ReceiveTimeout
        }
        return null;
    }

    /// <summary>Đọc đáp gdb LỚN (0x3101/3102, 70–92KB) PHÂN MẢNH qua TCP: đọc tới khi idle rồi
    /// ghép mảnh bằng SxRealtime.Scan (theo SN/Idx). Trả payload gdb (cmd+ret+len+text) hoặc null.</summary>
    public byte[]? ReadLargeGdb(SxCmd cmd, int waitMs = 6000)
    {
        if (_ns is null) return null;
        var req = SxFrame.BuildRead((ushort)cmd, _sn++);
        _ns.Write(req, 0, req.Length);
        var deadline = Environment.TickCount64 + waitMs;
        var buf = new List<byte>(_rx); _rx.Clear();
        var tmp = new byte[8192];
        int prev = _tcp.ReceiveTimeout; _tcp.ReceiveTimeout = 400;   // phát hiện khoảng idle = xong
        try
        {
            while (Environment.TickCount64 < deadline)
            {
                try
                {
                    int n = _ns.Read(tmp, 0, tmp.Length);
                    if (n <= 0) { if (buf.Count > 0) break; else continue; }
                    buf.AddRange(tmp.AsSpan(0, n).ToArray());
                }
                catch (IOException) { if (buf.Count > 0) break; else continue; }   // idle gap sau burst -> đủ
            }
        }
        finally { _tcp.ReceiveTimeout = prev; }
        var msg = SxRealtime.Scan(buf.ToArray()).FirstOrDefault(m => m.Cmd == (int)cmd);
        return msg?.Data;
    }

    public void Dispose() { _ns?.Dispose(); _tcp.Dispose(); }
}

/// <summary>Transport GHI THẬT tới tủ qua TCP 10001 (A2). Hiện thực ISxWriter cho orchestrator/WMS chạy RIG.
/// NGUY HIỂM: phát lệnh năng lượng/Start. CHỈ dùng trên RIG có E-STOP; mọi phát BỌC qua GuardedWriter.
/// Mỗi Send = SxWrite.BuildWrite(cmd,payload,sn++) → stream (framing [EF×8][len][00 sn 01 01][cmd][payload][EE×2]).</summary>
public sealed class SxTcpWriter : ISxWriter, IDisposable
{
    private readonly TcpClient _tcp = new();
    private NetworkStream? _ns;
    private byte _sn = 1;
    private readonly string _ip; private readonly int _port;
    public string Name { get; }

    public SxTcpWriter(string ip, int port = 10001) { _ip = ip; _port = port; Name = $"SX-WRITE {ip}:{port}"; }

    public bool Connect(int timeoutMs = 3000)
    {
        var ar = _tcp.BeginConnect(IPAddress.Parse(_ip), _port, null, null);
        if (!ar.AsyncWaitHandle.WaitOne(timeoutMs)) return false;
        try { _tcp.EndConnect(ar); } catch { return false; }
        _tcp.ReceiveTimeout = timeoutMs; _ns = _tcp.GetStream();
        return true;
    }

    /// <summary>Phát 1 lệnh GHI. Ném nếu chưa Connect (fail-loud, không âm thầm nuốt lệnh năng lượng).</summary>
    public void Send(ushort cmd, byte[] payload)
    {
        if (_ns is null) throw new InvalidOperationException("SxTcpWriter chưa Connect (TCP 10001)");
        var frame = SxWrite.BuildWrite(cmd, payload, unchecked(_sn++));
        _ns.Write(frame, 0, frame.Length);
    }

    /// <summary>Đọc 1 khung đáp (ACK/return) sau Send nếu tủ trả — tiện log/kiểm; bỏ qua nếu không có.</summary>
    public byte[]? ReadReturn(int waitMs = 1500)
    {
        if (_ns is null) return null;
        var rx = new List<byte>(); var tmp = new byte[2048];
        long deadline = Environment.TickCount64 + waitMs; int prev = _tcp.ReceiveTimeout; _tcp.ReceiveTimeout = waitMs;
        try
        {
            while (Environment.TickCount64 < deadline)
            {
                int consumed = SxFrame.TryParse(rx.ToArray(), out var body, out _);
                if (consumed > 0) return body;
                if (consumed < 0) { if (rx.Count > 0) rx.RemoveAt(0); continue; }
                try { int n = _ns.Read(tmp, 0, tmp.Length); if (n <= 0) break; rx.AddRange(tmp.AsSpan(0, n).ToArray()); }
                catch (IOException) { break; }
            }
        }
        finally { _tcp.ReceiveTimeout = prev; }
        return null;
    }

    public void Dispose() { _ns?.Dispose(); _tcp.Dispose(); }
}

/// <summary>Nghe realtime UDP 10000 tủ đẩy về (sau khi có LifeSync). Chỉ nhận, không gửi lệnh.</summary>
public sealed class SxLifesync : IDisposable
{
    private readonly UdpClient _udp;
    public SxLifesync(int port = 10000) { _udp = new UdpClient(port); }

    /// <summary>Vòng nhận: gọi onFrame(remoteIp, datagram) cho mỗi gói, tới khi ct hủy.</summary>
    public async Task Listen(Action<string, byte[]> onFrame, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            UdpReceiveResult r;
            try { r = await _udp.ReceiveAsync(ct); }
            catch (OperationCanceledException) { break; }
            catch (SocketException) { break; }
            onFrame(r.RemoteEndPoint.Address.ToString(), r.Buffer);
        }
    }
    public void Dispose() => _udp.Dispose();
}

/// <summary>Gửi LifeSync định kỳ trên TCP 10001 để tủ bắt đầu đẩy realtime (0x0000 = read, không phải ghi).</summary>
public sealed class SxLifesyncPinger : IDisposable
{
    private readonly SxTcp _tcp = new();
    private bool _ok;
    public bool Connect(string ip) => _ok = _tcp.Connect(ip, 10001);
    public async Task Ping(TimeSpan period, CancellationToken ct)
    {
        while (_ok && !ct.IsCancellationRequested)
        {
            _tcp.Read(SxCmd.LifeSync, 500);           // gửi nhịp (đọc, bỏ đáp)
            try { await Task.Delay(period, ct); } catch (OperationCanceledException) { break; }
        }
    }
    public void Dispose() => _tcp.Dispose();
}
