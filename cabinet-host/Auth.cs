// Auth.cs — Đăng nhập + phân quyền cho app (P4). CLEAN-ROOM Red-Blue.
// Mật khẩu HASH PBKDF2-SHA256 (in-box System.Security.Cryptography) — KHÔNG lưu/ in plaintext.
// Session token ngẫu nhiên, hết hạn. Vai trò: Viewer < Operator < Admin. Store = users.json (chỉ hash+salt).
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace RbCabinetHost;

public enum Role { Viewer = 0, Operator = 1, Admin = 2 }

public sealed class AuthUser
{
    public string Name { get; set; } = "";
    public Role Role { get; set; }
    public string Salt { get; set; } = "";   // base64
    public string Hash { get; set; } = "";   // base64 PBKDF2
}

/// <summary>Băm/kiểm mật khẩu — PBKDF2-SHA256, 100k vòng, salt 16B, hash 32B.</summary>
public static class PassHash
{
    private const int Iter = 100_000;
    private static byte[] Derive(string pass, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(pass), salt, Iter, HashAlgorithmName.SHA256, 32);

    public static (string salt, string hash) Create(string pass)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return (Convert.ToBase64String(salt), Convert.ToBase64String(Derive(pass, salt)));
    }
    public static bool Verify(string pass, string saltB64, string hashB64)
    {
        try
        {
            var h = Derive(pass, Convert.FromBase64String(saltB64));
            return CryptographicOperations.FixedTimeEquals(h, Convert.FromBase64String(hashB64));
        }
        catch { return false; }
    }
}

/// <summary>Dịch vụ auth: login -> token; validate token -> user; gate theo vai trò.</summary>
public sealed class AuthService
{
    private readonly Dictionary<string, AuthUser> _users;
    private readonly Dictionary<string, (string user, long exp)> _sess = new();
    private readonly object _lock = new();

    public AuthService(IEnumerable<AuthUser> users) =>
        _users = users.ToDictionary(u => u.Name, StringComparer.OrdinalIgnoreCase);

    private static long Now => Environment.TickCount64;

    /// <summary>Đăng nhập. Trả token (hex) hoặc null nếu sai. ttlMin = thời hạn session.</summary>
    public string? Login(string user, string pass, int ttlMin = 480)
    {
        lock (_lock)
        {
            if (!_users.TryGetValue(user, out var u) || !PassHash.Verify(pass, u.Salt, u.Hash)) return null;
            var tok = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            _sess[tok] = (u.Name, Now + (long)ttlMin * 60_000);
            return tok;
        }
    }

    public AuthUser? Validate(string? token)
    {
        if (string.IsNullOrEmpty(token)) return null;
        lock (_lock)
        {
            if (_sess.TryGetValue(token, out var s) && s.exp > Now) return _users[s.user];
            if (_sess.ContainsKey(token)) _sess.Remove(token);     // hết hạn -> dọn
            return null;
        }
    }
    public bool Require(string? token, Role min) { var u = Validate(token); return u != null && u.Role >= min; }
    public void Logout(string token) { lock (_lock) _sess.Remove(token); }

    // ---- Store file (users.json) ----
    private static readonly JsonSerializerOptions J = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    public static AuthService Load(string path)
    {
        if (!File.Exists(path)) return new AuthService(Array.Empty<AuthUser>());
        var users = JsonSerializer.Deserialize<List<AuthUser>>(File.ReadAllText(path), J) ?? new();
        return new AuthService(users);
    }
    public static void Save(string path, IEnumerable<AuthUser> users) =>
        File.WriteAllText(path, JsonSerializer.Serialize(users, J));
}
