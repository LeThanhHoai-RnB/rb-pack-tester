// PackProfile.cs — Hồ sơ pack runtime (ID bơm + giá trị online + frame-guard). CLEAN-ROOM Red-Blue.
// Engine NẠP LÚC CHẠY từ file JSON — KHÔNG nhúng DBC/giá trị model khách vào source.
//   Hồ sơ model thật (VF3/PT/BA…) là FILE DỮ LIỆU người dùng giữ, không commit (như DBC khách).
// Áp vào BmsSim: đặt tín hiệu "online hợp lệ" + đăng ký ID bơm theo nhịp -> đánh thức pack (vượt E52).
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RbCabinetHost;

public sealed class PumpEntry
{
    public string? Msg { get; set; }        // tên message trong DBC (ưu tiên)
    public int? Id { get; set; }            // hoặc CAN id (nếu không có tên)
    public int CycleMs { get; set; }
    public string? Raw { get; set; }        // khuôn byte cố định, hex cách nhau bằng dấu cách (vd "00 00 8C A0 00 00 00 00"); RC/CRC do guard tự ghi
}

public sealed class SignalEntry
{
    public string Msg { get; set; } = "";
    public string Sig { get; set; } = "";
    public double Value { get; set; }       // giá trị VẬT LÝ
}

public sealed class ProfileResult
{
    public int PumpOk, SignalOk; public List<string> Misses = new();
    public override string ToString() => $"bơm {PumpOk} ID · đặt {SignalOk} tín hiệu" + (Misses.Count > 0 ? $" · {Misses.Count} thiếu" : "");
}

/// <summary>Khoảng [min,max] (có thể khuyết 1 đầu).</summary>
public sealed class NumRange { public double? Min { get; set; } public double? Max { get; set; }
    public bool Has => Min.HasValue || Max.HasValue; public override string ToString() => $"{Min?.ToString() ?? "?"}–{Max?.ToString() ?? "?"}"; }

/// <summary>Giới hạn/ngưỡng vận hành 1 model pack (từ SOR/VinFast). Status: confirmed|pending.</summary>
public sealed class PackLimits
{
    public string? Structure { get; set; }     // "122S3P LFP 52Ah"
    public string? Dbc { get; set; }           // "V2.0.0 (2025-07-28)"
    public string Status { get; set; } = "pending";
    public NumRange? OcvBefore { get; set; }      // cửa sổ OCV trước sạc
    public NumRange? OcvAfter { get; set; }
    public NumRange? Soc { get; set; }            // %
    public NumRange? CellV { get; set; }
    public NumRange? CellVBefore { get; set; }    // điện áp cell trước sạc — giới hạn khai trong hồ sơ model (ngoài Git)
    public NumRange? CellVAfter { get; set; }     // điện áp cell sau sạc
    public NumRange? TempC { get; set; }
    public NumRange? PackV { get; set; }
    public double? ChargeCurrentA { get; set; }
    public string? ChargeMode { get; set; }        // "CC" (cắt theo SOC) | "CCCV"
    public double? CvVolt { get; set; }            // chỉ dùng khi CCCV
    public double? SocTargetPct { get; set; }      // SOC dừng sạc
    public NumRange? SocAfter { get; set; }           // SOC sau sạc (cửa sổ control)
    public double? MaxSeconds { get; set; }
    public double? InsulationMinKohm { get; set; }
    public NumRange? Hvil { get; set; }
    public double? NomCapAh { get; set; }
    public NumRange? CellVdiff { get; set; }          // chênh áp cell max (mV)
    public NumRange? TempDiff { get; set; }           // chênh nhiệt max (°C)
    public NumRange? ErrorLevel { get; set; }         // Pack ERROR Level (0-1)
    public NumRange? ShuntTemp { get; set; }          // nhiệt độ shunt (°C)
    // Ngưỡng bảo vệ của QUY TRÌNH gửi xuống tủ (0x0211). Khuyết -> ProtV lấy PackV, ProtCurrentA lấy ChargeCurrentA, công suất không gửi.
    public NumRange? ProtV { get; set; }
    public double? ProtCurrentA { get; set; }      // ± A
    public double? ProtPowerW { get; set; }        // ± W
    public int? ProtectAction { get; set; }        // 0 = bảo vệ · 1 = cắt (mặc định) · 2 = không bo bảo vệ
    // Xả EOL (option)
    public bool? DischargeEnable { get; set; }
    public double? DischargeCurrentA { get; set; }
    public double? DischargeSocStop { get; set; }
}

public sealed class PackProfile
{
    public string Model { get; set; } = "";
    public string? Note { get; set; }
    public string FrameGuard { get; set; } = "vf3";   // "vf3" (RC+CRC8) | "none"
    public PackLimits? Limits { get; set; }
    public string? DbcMd5 { get; set; }               // MD5 (32 hex) của file DBC trạm đã nạp vào tủ — đi kèm 0x0211. Khuyết -> không gửi mục DBC.
    public List<PumpEntry> Pump { get; set; } = new();
    public List<SignalEntry> Signals { get; set; } = new();
    /// <summary>"restbus" = khung PC phát thay VCU/XGW tới BMS THẬT · "bms-sim" = giả pack (phát ID của BMS, chỉ khi KHÔNG có BMS thật).</summary>
    public string Role { get; set; } = "bms-sim";
    public List<SignalEntry> HvReq { get; set; } = new();            // tín hiệu yêu cầu HV On (giá trị On); Off = 0
    public List<SignalEntry> InsulationReq { get; set; } = new();    // tín hiệu yêu cầu đo cách điện

    /// <summary>Nạp tín hiệu điều khiển (HV, cách điện) của hồ sơ vào StartConfig.</summary>
    public void ApplyControl(StartConfig c)
    {
        foreach (var s in HvReq) c.HvReqSignals.Add((s.Msg, s.Sig, s.Value));
        foreach (var s in InsulationReq) c.InsulationReqSignals.Add((s.Msg, s.Sig, s.Value));
    }

    /// <summary>Nạp giới hạn OCV vào StartConfig (dùng OcvBefore). Trả về có áp được không.</summary>
    public bool ApplyLimits(StartConfig c)
    {
        c.Limits = Limits; if (!string.IsNullOrWhiteSpace(DbcMd5)) c.DbcMd5 = DbcMd5!.Trim();
        var b = Limits?.OcvBefore;
        if (b?.Min is double lo && b.Max is double hi) { c.OcvLow = lo; c.OcvHigh = hi; return true; }
        return false;
    }

    private static readonly JsonSerializerOptions Opt = new()
    { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public static PackProfile Parse(string json) => JsonSerializer.Deserialize<PackProfile>(json, Opt) ?? new();
    public static PackProfile Load(string path) => Parse(File.ReadAllText(path));

    /// <summary>Áp hồ sơ: bật frame-guard, đặt tín hiệu online, đăng ký ID bơm vào pump qua BmsSim.</summary>
    public ProfileResult Apply(Dbc dbc, BmsSim sim)
    {
        var r = new ProfileResult();
        sim.Vf3FrameGuard = !string.Equals(FrameGuard, "none", StringComparison.OrdinalIgnoreCase);

        foreach (var s in Signals)
        {
            if (sim.Set(s.Msg, s.Sig, s.Value)) r.SignalOk++;
            else r.Misses.Add($"signal {s.Msg}.{s.Sig}");
        }
        var frames = new List<(string name, int cyc)>();
        foreach (var p in Pump)
        {
            var m = p.Msg != null ? dbc.ByName(p.Msg) : (p.Id.HasValue ? dbc.ById((uint)p.Id.Value) : null);
            if (m == null) { r.Misses.Add($"pump {p.Msg ?? ("0x" + p.Id?.ToString("X"))}"); continue; }
            if (!string.IsNullOrWhiteSpace(p.Raw))
            {
                try { sim.SetTemplate(m.Id, p.Raw.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(h => Convert.ToByte(h, 16)).ToArray()); }
                catch { r.Misses.Add($"raw {m.Name}"); }
            }
            frames.Add((m.Name, p.CycleMs)); r.PumpOk++;
        }
        sim.Register(frames);
        return r;
    }
}
