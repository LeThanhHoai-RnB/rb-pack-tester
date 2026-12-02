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

    // ---- Quản lý người dùng (console) ----
    public int Count { get { lock (_lock) return _users.Count; } }
    public List<AuthUser> Users { get { lock (_lock) return _users.Values.OrderBy(u => u.Name, StringComparer.OrdinalIgnoreCase).ToList(); } }
    public AuthUser? Find(string name) { lock (_lock) return _users.TryGetValue(name, out var u) ? u : null; }
    public void Set(AuthUser u) { lock (_lock) _users[u.Name] = u; }
    /// <summary>Xoá user + huỷ mọi session của user đó.</summary>
    public bool Remove(string name)
    {
        lock (_lock)
        {
            if (!_users.Remove(name)) return false;
            foreach (var k in _sess.Where(s => string.Equals(s.Value.user, name, StringComparison.OrdinalIgnoreCase)).Select(s => s.Key).ToList()) _sess.Remove(k);
            return true;
        }
    }
    /// <summary>Huỷ mọi session của 1 user (sau khi đổi mật khẩu/vai trò), trừ token đang dùng.</summary>
    public void DropSessions(string name, string? keep = null)
    {
        lock (_lock)
            foreach (var k in _sess.Where(s => s.Key != keep && string.Equals(s.Value.user, name, StringComparison.OrdinalIgnoreCase)).Select(s => s.Key).ToList()) _sess.Remove(k);
    }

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

/// <summary>Nhật ký kiểm toán (E1): ai làm gì, lúc nào. Ghi CSV nối tiếp (gắn với Auth).</summary>
public sealed class AuditLog
{
    private readonly string _path;
    private readonly object _lock = new();
    public AuditLog(string path)
    {
        _path = path; Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".");
        if (!File.Exists(_path)) File.WriteAllText(_path, "time,user,action,detail\n");
    }
    private static string Q(string s) => s.Contains(',') || s.Contains('"') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    public void Record(string user, string action, string detail = "")
    { lock (_lock) File.AppendAllText(_path, $"{DateTime.Now:o},{Q(user)},{Q(action)},{Q(detail)}\n"); }
    public IEnumerable<string> Tail(int n) => File.Exists(_path) ? File.ReadLines(_path).TakeLast(n) : Enumerable.Empty<string>();
    public int Count() => File.Exists(_path) ? Math.Max(0, File.ReadLines(_path).Count() - 1) : 0;
}
