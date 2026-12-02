// Dbc.cs — Parser DBC CHUẨN + pack/unpack signal (P2 DBC engine). CLEAN-ROOM Red-Blue.
// Đọc DBC KHÁCH LÚC CHẠY (file ngoài) — TUYỆT ĐỐI KHÔNG nhúng nội dung DBC khách vào source/sản phẩm.
// Engine thuần, test offline bằng DBC TỔNG HỢP (không phải của khách). Bit-order theo chuẩn Vector DBC:
//   @1 = Intel (little-endian, LSB-first)  ·  @0 = Motorola (big-endian, sawtooth, startBit = MSB).
using System.Globalization;
using System.Text.RegularExpressions;

namespace RbCabinetHost;

public sealed class DbcSignal
{
    public string Name = "";
    public int StartBit, Length;
    public bool LittleEndian;     // @1 Intel = true ; @0 Motorola = false
    public bool Signed;
    public double Factor = 1, Offset = 0, Min, Max;
    public string Unit = "";
}

public sealed class DbcMessage
{
    public uint Id;               // đã bỏ cờ 29-bit (bit31)
    public bool Extended;
    public string Name = "";
    public int Dlc = 8;
    public string Transmitter = "";         // nút phát khai trong BO_ (vd VCU / XGW / BMS)
    public int CycleMs;           // từ BA_ GenMsgCycleTime nếu có
    public readonly List<DbcSignal> Signals = new();
    public DbcSignal? Sig(string n) => Signals.FirstOrDefault(s => s.Name == n);
}

public sealed class Dbc
{
    public readonly List<DbcMessage> Messages = new();
    public DbcMessage? ById(uint id) => Messages.FirstOrDefault(m => m.Id == (id & 0x1FFFFFFF));
    public DbcMessage? ByName(string n) => Messages.FirstOrDefault(m => m.Name == n);

    /// <summary>Gộp DBC khác: chỉ thêm message có ID CHƯA có (file nạp trước thắng). Trả số message thêm.</summary>
    public int Merge(Dbc other)
    {
        int n = 0;
        foreach (var m in other.Messages) if (ById(m.Id) == null) { Messages.Add(m); n++; }
        return n;
    }

    /// <summary>Nạp 1 hoặc nhiều file DBC, ngăn bằng ';' (vd ma trận Power + ma trận có khung VCU còn thiếu).</summary>
    public static Dbc LoadFiles(string paths)
    {
        Dbc? d = null;
        foreach (var p in paths.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        { var x = Parse(File.ReadAllText(p)); if (d == null) d = x; else d.Merge(x); }
        return d ?? new Dbc();
    }

    static readonly Regex RxBo = new(@"^BO_\s+(\d+)\s+(\w+)\s*:\s*(\d+)\s*(\w+)?", RegexOptions.Compiled);
    static readonly Regex RxSg = new(
        @"^\s*SG_\s+(\w+)\s*:\s*(\d+)\|(\d+)@([01])([+-])\s*\(([^,]+),([^)]+)\)\s*\[([^|]*)\|([^\]]*)\]\s*""([^""]*)""",
        RegexOptions.Compiled);
    static readonly Regex RxCycle = new(@"^BA_\s+""GenMsgCycleTime""\s+BO_\s+(\d+)\s+(\d+)", RegexOptions.Compiled);

    /// <summary>Parse nội dung DBC (chuỗi). Chỉ lấy BO_/SG_/GenMsgCycleTime — đủ cho bơm BMS.</summary>
    public static Dbc Parse(string text)
    {
        var dbc = new Dbc(); DbcMessage? cur = null;
        var inv = CultureInfo.InvariantCulture;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            var mbo = RxBo.Match(line);
            if (mbo.Success)
            {
                uint rawId = uint.Parse(mbo.Groups[1].Value, inv);
                cur = new DbcMessage { Id = rawId & 0x1FFFFFFF, Extended = (rawId & 0x80000000) != 0,
                                       Name = mbo.Groups[2].Value, Dlc = int.Parse(mbo.Groups[3].Value, inv), Transmitter = mbo.Groups[4].Value };
                dbc.Messages.Add(cur); continue;
            }
            var msg = RxSg.Match(line);
            if (msg.Success && cur != null)
            {
                cur.Signals.Add(new DbcSignal
                {
                    Name = msg.Groups[1].Value,
                    StartBit = int.Parse(msg.Groups[2].Value, inv),
                    Length = int.Parse(msg.Groups[3].Value, inv),
                    LittleEndian = msg.Groups[4].Value == "1",
                    Signed = msg.Groups[5].Value == "-",
                    Factor = double.Parse(msg.Groups[6].Value, inv),
                    Offset = double.Parse(msg.Groups[7].Value, inv),
                    Min = Dbl(msg.Groups[8].Value, inv), Max = Dbl(msg.Groups[9].Value, inv),
                    Unit = msg.Groups[10].Value,
                });
                continue;
            }
            if (line.StartsWith("BA_ \"GenMsgCycleTime\""))
            {
                var mc = RxCycle.Match(line);
                if (mc.Success) { var m = dbc.ById(uint.Parse(mc.Groups[1].Value, inv)); if (m != null) m.CycleMs = int.Parse(mc.Groups[2].Value, inv); }
            }
        }
        return dbc;
    }
    private static double Dbl(string s, IFormatProvider p) => double.TryParse(s.Trim(), NumberStyles.Any, p, out var v) ? v : 0;
}

/// <summary>Pack/unpack 1 signal vào 8 byte theo chuẩn DBC. Thuần — test offline.</summary>
public static class SignalCodec
{
    /// <summary>Ghi giá trị VẬT LÝ (áp dụng factor/offset) vào data. data phải đủ dlc.</summary>
    public static void PackPhys(DbcSignal s, double phys, byte[] data)
    {
        long raw = (long)Math.Round((phys - s.Offset) / s.Factor);
        PackRaw(s, raw, data);
    }

    /// <summary>Đọc giá trị VẬT LÝ từ data.</summary>
    public static double UnpackPhys(DbcSignal s, byte[] data) => UnpackRaw(s, data) * s.Factor + s.Offset;

    public static void PackRaw(DbcSignal s, long raw, byte[] data)
    {
        ulong u = (ulong)raw & (s.Length >= 64 ? ulong.MaxValue : ((1UL << s.Length) - 1));
        int pos = s.StartBit;
        for (int i = 0; i < s.Length; i++)
        {
            int bit = s.LittleEndian ? i : (s.Length - 1 - i);     // Motorola: i=0 là MSB
            if (((u >> bit) & 1) != 0) data[pos >> 3] |= (byte)(1 << (pos & 7));
            else data[pos >> 3] &= (byte)~(1 << (pos & 7));
            pos = Next(pos, s.LittleEndian);
        }
    }

    public static long UnpackRaw(DbcSignal s, byte[] data)
    {
        ulong u = 0; int pos = s.StartBit;
        for (int i = 0; i < s.Length; i++)
        {
            int bit = s.LittleEndian ? i : (s.Length - 1 - i);
            if ((data[pos >> 3] & (1 << (pos & 7))) != 0) u |= 1UL << bit;
            pos = Next(pos, s.LittleEndian);
        }
        if (s.Signed && s.Length < 64 && (u & (1UL << (s.Length - 1))) != 0)
            return (long)(u | ~((1UL << s.Length) - 1));           // sign-extend
        return (long)u;
    }

    // Vị trí bit kế: Intel = +1 (LSB-first). Motorola sawtooth = -1 trong byte, nhảy +15 khi hết byte.
    private static int Next(int pos, bool little)
    {
        if (little) return pos + 1;
        return (pos & 7) == 0 ? pos + 15 : pos - 1;
    }
}
