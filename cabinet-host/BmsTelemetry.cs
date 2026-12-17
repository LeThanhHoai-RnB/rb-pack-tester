// BmsTelemetry.cs — Số đo mở rộng của BMS (từng cell, từng đầu dò nhiệt, Ah/Wh, nội trở DCIR từ bước dòng)
// + ghi telemetry của một lần chạy ra thư mục Lịch sử. CLEAN-ROOM Red-Blue.
// Tên tín hiệu KHÔNG nằm trong mã: lấy trong SignalMap của hồ sơ, thiếu thì dò trong DBC theo hậu tố tên (đọc lúc chạy).
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace RbCabinetHost;

/// <summary>Một lần đo nội trở từ bước dòng: R = ΔV/ΔI, lấy sau bước <see cref="BmsTelemetry.DcirSecs"/> giây.</summary>
public sealed class DcirEvent
{
    public double T { get; set; }            // giây kể từ đầu lần chạy, lúc dòng đổi
    public double I0 { get; set; } public double I1 { get; set; } public double V0 { get; set; } public double V1 { get; set; }
    public double Secs { get; set; }         // khoảng thời gian sau bước dòng lúc lấy V1
    public double PackMohm { get; set; }
    public double?[] CellMohm { get; set; } = Array.Empty<double?>();
}

public sealed class BmsTelemetry
{
    /// <summary>Khoá -> hậu tố tên tín hiệu dùng để dò trong DBC khi hồ sơ không khai (SignalMap).</summary>
    public static readonly (string key, string suffix)[] Keys =
    {
        ("CellVMax", "_MaxCellVol"), ("CellVMin", "_MinCellVol"), ("CellVMaxNo", "CellNumMaxCellVol"), ("CellVMinNo", "CellNumMinCellVol"), ("CellVDiff", "MaxMinDiffCellVol"),
        ("CellTMin", "_MinCellTemp"), ("CellTMax", "_MaxCellTemp"), ("PackTemp", "_PackTemp"), ("ProbeTMax", "ProbeNumMaxCellTemp"), ("ProbeTMin", "ProbeNumMinCellTemp"),
        ("CoolIn", "CoolantInletTemp"), ("CoolOut", "CoolantOutletTemp"), ("Soh", "_SOH"), ("SocDisplay", "Display_SOC"), ("AllowDis", "_AllowDischgCurr"),
    };
    public const double DcirSecs = 10, DcirMinStepA = 3, DcirStableA = 1.5;

    private sealed class Seq { public uint Id; public DbcSignal No = null!; public DbcSignal[] Vals = Array.Empty<DbcSignal>(); public double[] Data = Array.Empty<double>(); }
    private readonly Dictionary<string, string> _byName = new();
    private readonly Seq? _cell, _temp;
    private readonly Regex? _faultMsg; private static readonly Regex NoiseSig = new("roll|count|cnt|check|crc|chk|alive|reserv", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    public static bool IsNoise(string signal) => NoiseSig.IsMatch(signal);
    private readonly Dictionary<string, long> _flags = new();

    public readonly Dictionary<string, double> Val = new();
    /// <summary>MỌI tín hiệu BMS phát (trừ bộ đếm/checksum/ô dự trữ và các ô giá trị của khung đánh số), khoá "TênKhung.TênTínHiệu".
    /// Tên lấy từ DBC lúc chạy; cột được thêm theo thứ tự khung xuất hiện.</summary>
    public readonly Dictionary<string, double> All = new();
    public readonly List<(string key, string unit)> AllKeys = new();
    private readonly Dictionary<uint, (DbcSignal s, string key)[]> _allMap = new();
    /// <summary>Đồng hồ của lần chạy (ms), nơi gọi đặt trước khi Feed; dùng để biết tín hiệu còn phát hay đã ngừng.</summary>
    public long Clock; private readonly Dictionary<string, long> _seen = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Đã bao lâu không nhận tín hiệu này (long.MaxValue = chưa nhận lần nào).</summary>
    public long AgeMs(string signal, long now) => _seen.TryGetValue(signal, out var t) ? now - t : long.MaxValue;
    /// <summary>Tên tín hiệu DBC của một khoá số đo (vd CellVMax); null = DBC không có.</summary>
    public string? NameOf(string key) { foreach (var kv in _byName) if (kv.Value == key) return kv.Key; return null; }
    private void FeedAll(DbcMessage m, byte[] data, Seq? sq)
    {
        foreach (var s in m.Signals) _seen[s.Name] = Clock;
        if (!_allMap.TryGetValue(m.Id, out var map))
        {
            map = m.Signals.Where(s => !NoiseSig.IsMatch(s.Name) && (sq == null || (s != sq.No && !sq.Vals.Contains(s)))).Select(s => (s, m.Name + "." + s.Name)).ToArray();
            _allMap[m.Id] = map; foreach (var (s, k) in map) AllKeys.Add((k, s.Unit));
        }
        foreach (var (s, k) in map) try { All[k] = SignalCodec.UnpackPhys(s, data); } catch (IndexOutOfRangeException) { }
    }
    /// <summary>Số cell thật của pack (0 = lấy hết giá trị BMS gửi). BMS có thể gửi dư vài ô ở khung cuối.</summary>
    public int CellCount;
    public double[] Cells { get { var d = _cell?.Data ?? Array.Empty<double>(); return CellCount > 0 && d.Length > CellCount ? d[..CellCount] : d; } }
    public double[] Temps => _temp?.Data ?? Array.Empty<double>();
    public double AhChg, AhDis, WhChg, WhDis; private long _intAt = -1;
    public double AhNet => AhChg - AhDis;
    /// <summary>Cờ lỗi/cảnh báo của BMS vừa đổi giá trị (tên tín hiệu, giá trị mới). Người gọi lấy ra rồi xoá.</summary>
    public readonly List<(string name, long value)> FlagChanges = new();
    public readonly List<DcirEvent> Dcir = new();

    public BmsTelemetry(RigProfile prof, Dbc dbc)
    {
        foreach (var (k, sfx) in Keys) if (prof.Name(dbc, k, sfx) is { } nm) _byName[nm] = k;
        _cell = FindSeq(prof, dbc, "CellFrameNo", "Voltage_FrameNumber");
        _temp = FindSeq(prof, dbc, "TempFrameNo", "Temp_FrameNumber");
        string pat = prof.Sig.TryGetValue("FaultMsgPattern", out var p) ? p : "Fault|ERROR|Warn";
        try { _faultMsg = pat == "" ? null : new Regex(pat, RegexOptions.IgnoreCase); } catch { _faultMsg = null; }
    }

    /// <summary>Khung "đánh số": một tín hiệu số khung + N tín hiệu giá trị cùng tiền tố tên; giá trị thứ k của khung số n là phần tử (n-1)·N + k.</summary>
    private static Seq? FindSeq(RigProfile prof, Dbc dbc, string key, string suffix)
    {
        string? no = prof.Name(dbc, key, suffix); if (no == null) return null;
        var m = dbc.Messages.FirstOrDefault(x => x.Sig(no) != null); if (m == null) return null;
        int cut = no.LastIndexOf("FrameNumber", StringComparison.OrdinalIgnoreCase); string stem = cut > 0 ? no[..cut] : no;
        static int Tail(string s) { int i = s.Length; while (i > 0 && char.IsDigit(s[i - 1])) i--; return i < s.Length && int.TryParse(s[i..], out int n) ? n : int.MaxValue; }
        var vals = m.Signals.Where(s => s.Name != no && s.Name.StartsWith(stem, StringComparison.OrdinalIgnoreCase)).OrderBy(s => Tail(s.Name)).ToArray();
        return vals.Length == 0 ? null : new Seq { Id = m.Id, No = m.Sig(no)!, Vals = vals };
    }

    /// <summary>Nạp một khung của BMS. Trả true nếu khung có số đo mở rộng.</summary>
    public bool Feed(DbcMessage m, byte[] data)
    {
        bool hit = false;
        FeedAll(m, data, _cell?.Id == m.Id ? _cell : _temp?.Id == m.Id ? _temp : null);
        foreach (var sq in new[] { _cell, _temp })
        {
            if (sq == null || sq.Id != m.Id) continue;
            try
            {
                int no = (int)SignalCodec.UnpackRaw(sq.No, data); if (no < 1 || no > 255) return true;
                for (int k = 0; k < sq.Vals.Length; k++)
                {
                    var s = sq.Vals[k]; double v = SignalCodec.UnpackPhys(s, data); int idx = (no - 1) * sq.Vals.Length + k;
                    bool ok = v > s.Min && (s.Max <= s.Min || v < s.Max);   // ô không dùng mang giá trị biên (0 hoặc đầy thang)
                    if (!ok) { if (idx < sq.Data.Length) sq.Data[idx] = double.NaN; continue; }
                    if (idx >= sq.Data.Length) { int old = sq.Data.Length; Array.Resize(ref sq.Data, idx + 1); for (int j = old; j < idx; j++) sq.Data[j] = double.NaN; }
                    sq.Data[idx] = v;
                }
            }
            catch (IndexOutOfRangeException) { }
            return true;
        }
        bool fault = _faultMsg != null && _faultMsg.IsMatch(m.Name);
        foreach (var s in m.Signals)
        {
            bool want = _byName.TryGetValue(s.Name, out var key);
            if (!want && !fault) continue;
            try
            {
                if (want)
                {
                    if (s.Offset < 0 && SignalCodec.UnpackRaw(s, data) == 0) Val.Remove(key!);   // đáy thang của tín hiệu có độ lệch âm (vd nhiệt độ −40) = không có cảm biến
                    else Val[key!] = SignalCodec.UnpackPhys(s, data);
                    hit = true;
                }
                else if (s.Length <= 8 && !NoiseSig.IsMatch(s.Name))
                {
                    long raw = SignalCodec.UnpackRaw(s, data);
                    if (_flags.TryGetValue(s.Name, out long old) ? old != raw : raw != 0) { if (FlagChanges.Count < 500) FlagChanges.Add((s.Name, raw)); }
                    _flags[s.Name] = raw; hit = true;
                }
            }
            catch (IndexOutOfRangeException) { }
        }
        return hit;
    }

    public double? Get(string key) => Val.TryGetValue(key, out var v) && !double.IsNaN(v) ? v : null;
    /// <summary>Hệ số đổi giá trị cell sang vôn: BMS phát mV (giá trị cỡ nghìn) thì ×0,001.</summary>
    public double CellToV { get { var ok = Cells.Where(x => !double.IsNaN(x)).ToArray(); return ok.Length > 0 && ok.Average() > 100 ? 0.001 : 1; } }
    public (int n, double min, double max, double avg, double sumV, int iMin, int iMax) CellStats()
    {
        var c = Cells; int n = 0, iMin = -1, iMax = -1; double mn = double.MaxValue, mx = double.MinValue, sum = 0;
        for (int i = 0; i < c.Length; i++) { double v = c[i]; if (double.IsNaN(v)) continue; n++; sum += v; if (v < mn) { mn = v; iMin = i; } if (v > mx) { mx = v; iMax = i; } }
        return n == 0 ? (0, double.NaN, double.NaN, double.NaN, double.NaN, -1, -1) : (n, mn, mx, sum / n, sum * CellToV, iMin, iMax);
    }

    /// <summary>Cộng dồn Ah/Wh theo dòng và áp của BMS (dòng dương = sạc).</summary>
    public void Integrate(double amps, double volts, long nowMs)
    {
        if (double.IsNaN(amps)) { _intAt = -1; return; }
        if (_intAt >= 0 && nowMs > _intAt && nowMs - _intAt < 5000)
        {
            double h = (nowMs - _intAt) / 3600000.0, ah = amps * h, wh = volts > 1 ? ah * volts : 0;
            if (ah >= 0) { AhChg += ah; WhChg += wh; } else { AhDis -= ah; WhDis -= wh; }
        }
        _intAt = nowMs;
    }

    // ── DCIR: dòng đang ổn định ở I0 (≥ 3 s) rồi đổi ≥ 3 A sang I1 và giữ ổn định; sau 10 s lấy V1 -> R = (V1−V0)/(I1−I0) ──
    private double _stI = double.NaN, _stV, _pI0, _pV0, _pI1 = double.NaN; private long _stSince, _stAt = -1, _pAt = -1, _dcAt = -1; private double[] _stCells = Array.Empty<double>(), _pCells = Array.Empty<double>();
    public DcirEvent? DcirStep(long nowMs, double amps, double volts)
    {
        if (double.IsNaN(amps) || volts <= 1 || (_dcAt >= 0 && nowMs - _dcAt < 200)) return null;
        _dcAt = nowMs; DcirEvent? ev = null;
        if (_pAt >= 0)
        {
            long dt = nowMs - _pAt;
            if (double.IsNaN(_pI1)) { if (dt >= 2000) { _pI1 = amps; if (Math.Abs(_pI1 - _pI0) < DcirMinStepA) _pAt = -1; } }
            else if (Math.Abs(amps - _pI1) > DcirStableA) _pAt = -1;
            else if (dt >= DcirSecs * 1000)
            {
                double dI = amps - _pI0, k = CellToV; var c = Cells;
                ev = new DcirEvent { T = Math.Round(_pAt / 1000.0, 1), I0 = Math.Round(_pI0, 2), I1 = Math.Round(amps, 2), V0 = Math.Round(_pV0, 2), V1 = Math.Round(volts, 2), Secs = Math.Round(dt / 1000.0, 1),
                    PackMohm = Math.Round((volts - _pV0) / dI * 1000, 2),
                    CellMohm = Enumerable.Range(0, Math.Min(c.Length, _pCells.Length)).Select(i => double.IsNaN(c[i]) || double.IsNaN(_pCells[i]) ? (double?)null : Math.Round((c[i] - _pCells[i]) * k / dI * 1000, 3)).ToArray() };
                if (Dcir.Count < 200) Dcir.Add(ev); _pAt = -1;
            }
        }
        if (double.IsNaN(_stI) || Math.Abs(amps - _stI) > 1)
        {   // dòng rời mức ổn định
            if (!double.IsNaN(_stI) && _pAt < 0 && _stAt - _stSince >= 3000)   // có phải bước dòng đủ lớn hay không thì xét sau 2 s (tủ có thể dốc dòng từ từ)
            { _pAt = nowMs; _pI0 = _stI; _pV0 = _stV; _pCells = _stCells; _pI1 = double.NaN; }
            _stI = amps; _stSince = nowMs;
        }
        _stV = volts; _stAt = nowMs; _stCells = (double[])Cells.Clone();
        return ev;
    }
}

/// <summary>Ghi telemetry của một lần chạy vào thư mục lần chạy trong Lịch sử: tele.csv (2 s/dòng), temps.csv, bms.csv (mọi tín hiệu BMS), cells.csv (10 s/dòng), events.csv, dcir.jsonl, can.csv (tuỳ chọn).</summary>
public sealed class TeleLog : IDisposable
{
    public const string TeleHeader = "t,phase,step,V,I,P_kW,SOC,Ah,Wh,ins_kOhm,cellVmax,cellVmin,cellVdiff,cellNoMax,cellNoMin,Tmax,Tmin,Tpack,coolIn,coolOut,allowChg,allowDis,soh,socDisp,cabV,cabI,cabStatus,dcAlarm,AhChg,AhDis";
    private readonly string _dir; private bool _tele, _temps, _cells, _events; private int _nT, _nC; private double _cellsAt = double.MinValue; private int _lenT = -1, _lenC = -1; private double _lenCAt; private StreamWriter? _can;
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public TeleLog(string runDir, bool canLog = false)
    {
        _dir = runDir; Directory.CreateDirectory(runDir);
        if (canLog) try { _can = new StreamWriter(Path.Combine(runDir, "can.csv"), false, new UTF8Encoding(false), 1 << 16); } catch { }
    }
    private static string N(double? v, string f = "0.###") => v == null || double.IsNaN(v.Value) || double.IsInfinity(v.Value) ? "" : v.Value.ToString(f, Inv);
    private static string Q(string s) => s.Contains(',') || s.Contains('"') || s.Contains('\n') ? "\"" + s.Replace("\"", "\"\"").Replace('\n', ' ') + "\"" : s;
    private void Append(string file, string line) { try { File.AppendAllText(Path.Combine(_dir, file), line + "\n"); } catch { } }

    public void Can(long ms, uint id, byte[] data) { try { _can?.WriteLine($"{ms},{id:X},{Convert.ToHexString(data)}"); } catch { } }

    public void Row(double tS, string phase, string step, double v, double i, double soc, double insKohm, double allowChg, double? cabV, double? cabI, string cabStatus, long dcAlarm, BmsTelemetry t)
    {
        if (!_tele) { _tele = true; Append("tele.csv", TeleHeader); }
        double? p = double.IsNaN(i) || v <= 1 ? null : v * i / 1000.0;
        Append("tele.csv", string.Join(",", N(tS, "0.#"), Q(phase), Q(step), N(v <= 1 ? null : v), N(i), N(p), N(soc < 0 ? null : soc), N(t.AhNet, "0.####"), N(t.WhChg - t.WhDis, "0.#"), N(insKohm < 0 ? null : insKohm, "0"),
            N(t.Get("CellVMax")), N(t.Get("CellVMin")), N(t.Get("CellVDiff")), N(t.Get("CellVMaxNo"), "0"), N(t.Get("CellVMinNo"), "0"), N(t.Get("CellTMax"), "0.#"), N(t.Get("CellTMin"), "0.#"), N(t.Get("PackTemp"), "0.#"),
            N(t.Get("CoolIn"), "0.#"), N(t.Get("CoolOut"), "0.#"), N(allowChg < 0 ? null : allowChg), N(t.Get("AllowDis")), N(t.Get("Soh")), N(t.Get("SocDisplay")), N(cabV), N(cabI), Q(cabStatus), "0x" + dcAlarm.ToString("X"), N(t.AhChg, "0.####"), N(t.AhDis, "0.####")));
        var tp = t.Temps;
        // số đầu dò / số cell chỉ biết sau khi BMS phát đủ một vòng khung đánh số: chờ số phần tử đứng yên rồi mới ghi tiêu đề cột
        bool tStable = tp.Length == _lenT; _lenT = tp.Length;
        if (tp.Length > 0 && (_temps || tStable))
        {
            if (!_temps) { _temps = true; _nT = tp.Length; Append("temps.csv", "t," + string.Join(",", Enumerable.Range(1, _nT).Select(k => "T" + k))); }
            Append("temps.csv", N(tS, "0.#") + "," + string.Join(",", Enumerable.Range(0, _nT).Select(k => k < tp.Length ? N(tp[k], "0.#") : "")));
        }
        if (!_cells || tS - _cellsAt >= 10) CellsRow(tS, t);
        BmsRow(tS, t);
    }
    private int _nB;
    /// <summary>bms.csv: mọi tín hiệu BMS, một dòng mỗi lần ghi. Khung mới xuất hiện sau -> thêm cột ở cuối và viết lại dòng tiêu đề (dòng cũ thiếu cột = ô trống).</summary>
    public void BmsRow(double tS, BmsTelemetry t)
    {
        int n = t.AllKeys.Count; if (n == 0) return;
        string path = Path.Combine(_dir, "bms.csv");
        if (n != _nB)
        {
            string hdr = "t," + string.Join(",", t.AllKeys.Select(k => Q(k.key))) + "\n" + "unit," + string.Join(",", t.AllKeys.Select(k => Q(k.unit)));
            try
            {
                if (_nB == 0) File.WriteAllText(path, hdr + "\n");
                else { var old = File.ReadAllLines(path); File.WriteAllText(path, hdr + "\n" + string.Join("\n", old.Skip(2)) + (old.Length > 2 ? "\n" : "")); }
            }
            catch { return; }
            _nB = n;
        }
        Append("bms.csv", N(tS, "0.#") + "," + string.Join(",", t.AllKeys.Select(k => t.All.TryGetValue(k.key, out var v) ? N(v, "0.####") : "")));
    }
    public void CellsRow(double tS, BmsTelemetry t)
    {
        var c = t.Cells; if (c.Length == 0 || c.All(double.IsNaN)) return;
        if (!_cells) { if (c.Length != _lenC) { _lenC = c.Length; _lenCAt = tS; return; } if (tS - _lenCAt < 3) return; }
        if (!_cells) { _cells = true; _nC = c.Length; Append("cells.csv", "t," + string.Join(",", Enumerable.Range(1, _nC).Select(k => "C" + k))); }
        _cellsAt = tS; Append("cells.csv", N(tS, "0.#") + "," + string.Join(",", Enumerable.Range(0, _nC).Select(k => k < c.Length ? N(c[k]) : "")));
    }
    public void Event(double tS, string kind, string text)
    {
        if (!_events) { _events = true; Append("events.csv", "time,t,kind,text"); }
        Append("events.csv", $"{DateTime.Now:HH:mm:ss.fff},{N(tS, "0.#")},{Q(kind)},{Q(text)}");
    }
    public void Dcir(DcirEvent e) => Append("dcir.jsonl", JsonSerializer.Serialize(e));
    public void Dispose() { try { _can?.Dispose(); } catch { } _can = null; }

    // ── đọc lại cho console ──
    private static List<string[]> ReadCsv(string path, out string[] header)
    {
        header = Array.Empty<string>(); var rows = new List<string[]>(); if (!File.Exists(path)) return rows;
        bool first = true;
        foreach (var line in File.ReadLines(path))
        {
            var f = Split(line); if (first) { header = f; first = false; continue; }
            rows.Add(f);
        }
        return rows;
    }
    private static string[] Split(string line)
    {
        if (!line.Contains('"')) return line.Split(',');
        var o = new List<string>(); var sb = new StringBuilder(); bool q = false;
        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (q) { if (ch == '"') { if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; } else q = false; } else sb.Append(ch); }
            else if (ch == '"') q = true; else if (ch == ',') { o.Add(sb.ToString()); sb.Clear(); } else sb.Append(ch);
        }
        o.Add(sb.ToString()); return o.ToArray();
    }
    private static double? D(string s) => double.TryParse(s, NumberStyles.Float, Inv, out var x) ? x : null;
    private static List<string[]> Thin(List<string[]> rows, int max) { int st = Math.Max(1, (rows.Count + max - 1) / max); return st == 1 ? rows : rows.Where((_, k) => k % st == 0 || k == rows.Count - 1).ToList(); }

    /// <summary>Gom telemetry của một lần chạy cho giao diện (đồ thị ≤ 600 điểm; cell: dòng đầu, dòng cuối, min/max từng cell, ≤ 120 dòng theo thời gian).</summary>
    public static object? Load(string runDir)
    {
        var tele = ReadCsv(Path.Combine(runDir, "tele.csv"), out var th); if (th.Length == 0) return null;
        var text = new HashSet<string> { "phase", "step", "cabStatus", "dcAlarm" };
        var tr = Thin(tele, 600);
        var cols = new Dictionary<string, object>();
        for (int c = 0; c < th.Length; c++)
        {
            int cc = c;
            if (text.Contains(th[c])) cols[th[c]] = tr.Select(r => cc < r.Length ? r[cc] : "").ToArray();
            else cols[th[c]] = tr.Select(r => cc < r.Length ? D(r[cc]) : null).ToArray();
        }
        var temps = Thin(ReadCsv(Path.Combine(runDir, "temps.csv"), out var tph), 600);
        var cells = ReadCsv(Path.Combine(runDir, "cells.csv"), out var ch);
        object? cellObj = null;
        if (cells.Count > 0)
        {
            int n = ch.Length - 1; double?[] Rowv(string[] r) => Enumerable.Range(1, n).Select(k => k < r.Length ? D(r[k]) : null).ToArray();
            var mn = new double?[n]; var mx = new double?[n];
            foreach (var r in cells) { var v = Rowv(r); for (int k = 0; k < n; k++) if (v[k] is { } x) { mn[k] = mn[k] is { } a ? Math.Min(a, x) : x; mx[k] = mx[k] is { } b ? Math.Max(b, x) : x; } }
            var thin = Thin(cells, 120);
            cellObj = new { n, first = Rowv(cells[0]), last = Rowv(cells[^1]), min = mn, max = mx, t = thin.Select(r => D(r[0])).ToArray(), rows = thin.Select(Rowv).ToArray() };
        }
        var ev = ReadCsv(Path.Combine(runDir, "events.csv"), out _).TakeLast(400).Select(r => new { time = r.ElementAtOrDefault(0) ?? "", t = D(r.ElementAtOrDefault(1) ?? ""), kind = r.ElementAtOrDefault(2) ?? "", text = r.ElementAtOrDefault(3) ?? "" }).ToArray();
        var dc = new List<DcirEvent>(); var dp = Path.Combine(runDir, "dcir.jsonl");
        if (File.Exists(dp)) foreach (var l in File.ReadLines(dp)) try { if (JsonSerializer.Deserialize<DcirEvent>(l) is { } e) dc.Add(e); } catch { }
        object? bmsObj = null; var bms = ReadCsv(Path.Combine(runDir, "bms.csv"), out var bh);
        if (bh.Length > 1 && bms.Count > 1)
        {
            var units = bms[0]; bms.RemoveAt(0); int n = bh.Length - 1;
            var last = new double?[n]; var mn = new double?[n]; var mx = new double?[n]; var chg = new int[n];
            foreach (var r in bms) for (int k = 0; k < n; k++)
                if (k + 1 < r.Length && D(r[k + 1]) is { } x) { if (last[k] is { } p && p != x) chg[k]++; last[k] = x; mn[k] = mn[k] is { } a ? Math.Min(a, x) : x; mx[k] = mx[k] is { } b ? Math.Max(b, x) : x; }
            var thin = Thin(bms, 300); var series = new Dictionary<string, double?[]>();
            for (int k = 0; k < n; k++) if (chg[k] > 0) { int kk = k; series[k.ToString(Inv)] = thin.Select(r => kk + 1 < r.Length ? D(r[kk + 1]) : null).ToArray(); }
            bmsObj = new { names = bh.Skip(1).ToArray(), units = Enumerable.Range(1, n).Select(k => k < units.Length ? units[k] : "").ToArray(), last, min = mn, max = mx, chg, t = thin.Select(r => D(r[0])).ToArray(), series };
        }
        return new
        {
            bms = bmsObj,
            rows = tele.Count, cols,
            temps = tph.Length < 2 ? null : new { names = tph.Skip(1).ToArray(), t = temps.Select(r => D(r[0])).ToArray(), series = Enumerable.Range(1, tph.Length - 1).Select(k => temps.Select(r => k < r.Length ? D(r[k]) : null).ToArray()).ToArray() },
            cells = cellObj, events = ev, dcir = dc, canLog = File.Exists(Path.Combine(runDir, "can.csv")),
        };
    }
}
