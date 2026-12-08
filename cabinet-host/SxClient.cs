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
    /// <summary>Đọc bảng theo danh sách id 1..count (module DC/AC, cửa sổ kênh).</summary>
    public byte[]? ReadIds(SxCmd cmd, int count = 4, int waitMs = 3000)
        => Read(cmd, waitMs, Enumerable.Range(1, count).Select(i => (short)i).ToArray());

    public byte[]? Read(SxCmd cmd, int waitMs = 3000, params short[] ids)
    {
        if (_ns is null) return null;
        byte sn = _sn++;
        var req = SxFrame.BuildRead((ushort)cmd, sn, ids);
        _ns.Write(req, 0, req.Length);
        var deadline = Environment.TickCount64 + waitMs;
        var tmp = new byte[8192];
        List<byte>? whole = null;                      // đáp nhiều khung: [ver][sn][tổng số khung][thứ tự] — ghép phần dữ liệu
        while (Environment.TickCount64 < deadline)
        {
            // thử tách khung đã có trong buffer
            int consumed = SxFrame.TryParse(_rx.ToArray(), out var body, out var trlOk);
            if (consumed > 0)
            {
                _rx.RemoveRange(0, consumed);
                if (body.Length < 4 || body[1] != sn) continue;          // khung lạc của lần đọc trước -> bỏ
                if (whole == null) { if (body[2] <= 1) return body; whole = new List<byte>(body); }
                else whole.AddRange(body.AsSpan(4).ToArray());           // khung tiếp: chỉ có dữ liệu, không lặp cmd
                if (body[3] >= body[2]) return whole.ToArray();
                continue;
            }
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

    /// <summary>Phát 1 lệnh GHI, trả sn đã dùng. Ném nếu chưa Connect (fail-loud, không âm thầm nuốt lệnh năng lượng).</summary>
    public byte Send(ushort cmd, byte[] payload)
    {
        if (_ns is null) throw new InvalidOperationException("SxTcpWriter chưa Connect (TCP 10001)");
        byte sn = _sn; _sn = unchecked((byte)(_sn + 1));
        var frame = SxWrite.BuildWrite(cmd, payload, sn);
        Expect(cmd, sn);
        _ns.Write(frame, 0, frame.Length);
        return sn;
    }

    /// <summary>Nhịp LifeSync (lệnh ĐỌC 0x0000) trên CHÍNH kết nối này — để tủ đẩy realtime, như phần mềm gốc dùng một kết nối.</summary>
    public void LifeSync()
    {
        if (_ns is null) return;
        byte sn = _sn; _sn = unchecked((byte)(_sn + 1));
        var f = SxFrame.BuildRead((ushort)SxCmd.LifeSync, sn); _ns.Write(f, 0, f.Length);
    }

    private readonly List<byte> _rx = new();
    private readonly Dictionary<(ushort, byte), SxAck> _acks = new();
    internal int AckCount => _acks.Count;
    private readonly HashSet<(ushort, byte)> _pending = new();
    /// <summary>Đánh dấu lệnh đang chờ trả lời: trả lời của nó không bị dọn khi bảng đầy (sự cố 08/12/2026 15:04).</summary>
    internal void Expect(ushort cmd, byte sn) { if (_pending.Count > 64) _pending.Clear(); _pending.Add((cmd, sn)); }

    /// <summary>KHÔNG chặn: hút byte đang có trên socket, tách khung, trả trả lời của (cmd, sn) nếu đã về.</summary>
    public SxAck? Poll(ushort cmd, byte sn)
    {
        if (_ns != null)
        {
            var tmp = new byte[4096];
            try { while (_ns.DataAvailable) { int n = _ns.Read(tmp, 0, tmp.Length); if (n <= 0) break; _rx.AddRange(tmp.AsSpan(0, n).ToArray()); } }
            catch (IOException) { }
        }
        Feed();
        if (!_acks.Remove((cmd, sn), out var a)) return null;
        _pending.Remove((cmd, sn)); return a;
    }

    /// <summary>Tách các khung đã đủ trong bộ đệm vào bảng trả lời. Tách riêng để test không cần socket.</summary>
    internal void Feed(byte[]? more = null)
    {
        if (more != null) _rx.AddRange(more);
        while (_rx.Count > 0)
        {
            int consumed = SxFrame.TryParse(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_rx), out var body, out _);
            if (consumed == 0) break;
            if (consumed < 0) { _rx.RemoveAt(0); continue; }
            _rx.RemoveRange(0, consumed);
            if (SxAck.TryParse(body, out var c, out var s, out var ack)) 
            {   // bảng đầy (trả lời nhịp sống không ai lấy): dọn mọi thứ TRỪ trả lời của lệnh đang chờ
                if (_acks.Count > 256) foreach (var k in _acks.Keys.Where(k => !_pending.Contains(k)).ToList()) _acks.Remove(k);
                _acks[(c, s)] = ack;
            }
        }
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
