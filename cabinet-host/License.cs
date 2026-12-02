// License.cs — License phần mềm ký số RSA + feature gating (C1-C3). CLEAN-ROOM Red-Blue.
// RB ký license bằng KHOÁ RIÊNG; app kiểm bằng KHOÁ CÔNG (nhúng). Node-lock theo MachineId + hạn dùng + gói tính năng.
// In-box (System.Security.Cryptography RSA). KHÔNG lưu khoá riêng trong app.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

/// <summary>Thông tin license (ký trên canonical JSON của khối này).</summary>
public sealed class LicenseInfo
{
    public string Licensee { get; set; } = "";
    public string MachineId { get; set; } = "*";     // "*" = mọi máy; hoặc id node-lock
    public string ExpiryIso { get; set; } = "";       // "" = vô hạn
    public List<string> Features { get; set; } = new();
}

public sealed class LicenseFile { public LicenseInfo Info { get; set; } = new(); public string Sig { get; set; } = ""; }

public static class MachineId
{
    /// <summary>Id máy = hash(tên máy + MAC đầu). Ổn định theo máy.</summary>
    public static string Current()
    {
        string s = Environment.MachineName;
        try
        {
            var nic = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(n => n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up
                    && n.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback);
            if (nic != null) s += "|" + nic.GetPhysicalAddress();
        }
        catch { }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)))[..16];
    }
}

public static class License
{
    private static readonly JsonSerializerOptions Plain = new();   // thứ tự field cố định theo class -> canonical
    private static byte[] Canon(LicenseInfo i) => Encoding.UTF8.GetBytes(JsonSerializer.Serialize(i, Plain));

    public static (string privatePem, string publicPem) GenKey()
    {
        using var rsa = RSA.Create(2048);
        return (rsa.ExportPkcs8PrivateKeyPem(), rsa.ExportSubjectPublicKeyInfoPem());
    }

    /// <summary>RB ký license -> JSON {info, sig}. privatePem = khoá riêng RB.</summary>
    public static string Sign(LicenseInfo info, string privatePem)
    {
        using var rsa = RSA.Create(); rsa.ImportFromPem(privatePem);
        var sig = rsa.SignData(Canon(info), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return JsonSerializer.Serialize(new LicenseFile { Info = info, Sig = Convert.ToBase64String(sig) }, new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>App kiểm license bằng publicPem. Trả (ok, lý do, info).</summary>
    public static (bool ok, string reason, LicenseInfo? info) Verify(string licenseJson, string publicPem, string? machine = null)
    {
        LicenseFile? lf;
        try { lf = JsonSerializer.Deserialize<LicenseFile>(licenseJson); } catch { return (false, "license hỏng", null); }
        if (lf?.Info == null || string.IsNullOrEmpty(lf.Sig)) return (false, "thiếu info/sig", null);
        try
        {
            using var rsa = RSA.Create(); rsa.ImportFromPem(publicPem);
            if (!rsa.VerifyData(Canon(lf.Info), Convert.FromBase64String(lf.Sig), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
                return (false, "chữ ký SAI (license giả/sửa)", null);
        }
        catch (Exception e) { return (false, "lỗi kiểm chữ ký: " + e.Message, null); }
        if (!string.IsNullOrEmpty(lf.Info.ExpiryIso) && DateTime.TryParse(lf.Info.ExpiryIso, out var exp) && DateTime.Now > exp)
            return (false, $"HẾT HẠN {lf.Info.ExpiryIso}", lf.Info);
        var mid = machine ?? MachineId.Current();
        if (lf.Info.MachineId != "*" && !string.Equals(lf.Info.MachineId, mid, StringComparison.OrdinalIgnoreCase))
            return (false, $"SAI MÁY (license cho {lf.Info.MachineId}, máy này {mid})", lf.Info);
        return (true, "hợp lệ", lf.Info);
    }

    public static bool HasFeature(LicenseInfo? info, string feature) =>
        info != null && (info.Features.Contains("*") || info.Features.Contains(feature, StringComparer.OrdinalIgnoreCase));
}
