// Recipe.cs — Phiên bản hoá quy trình + luồng duyệt (E4). CLEAN-ROOM Red-Blue.
// Lưu mỗi lần save thành 1 version mới (draft); Approve để duyệt. Chạy thật chỉ dùng bản ĐÃ DUYỆT.
using System.Text.Json;

namespace RbCabinetHost;

public sealed class RecipeMeta
{
    public string Name { get; set; } = "";
    public string Author { get; set; } = "";
    public string TimeIso { get; set; } = "";
    public int Version { get; set; }
    public bool Approved { get; set; }
}
public sealed class RecipeFile { public RecipeMeta Meta { get; set; } = new(); public TestFlow Flow { get; set; } = new(); }

public sealed class RecipeStore
{
    private readonly string _dir;
    private static readonly JsonSerializerOptions J = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    public RecipeStore(string dir) { _dir = dir; Directory.CreateDirectory(dir); }

    private static string Safe(string n) => new(n.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());
    private string Path2(string name, int ver) => System.IO.Path.Combine(_dir, $"{Safe(name)}.v{ver}.json");
    private RecipeFile? Load(string path) => File.Exists(path) ? JsonSerializer.Deserialize<RecipeFile>(File.ReadAllText(path), J) : null;

    /// <summary>Lưu bản nháp mới (version tự tăng). Trả số version.</summary>
    public int Save(string name, TestFlow flow, string author)
    {
        int ver = Versions(name).Count + 1;
        var rf = new RecipeFile { Meta = new RecipeMeta { Name = name, Author = author, TimeIso = DateTime.Now.ToString("o"), Version = ver, Approved = false }, Flow = flow };
        File.WriteAllText(Path2(name, ver), JsonSerializer.Serialize(rf, J));
        return ver;
    }

    public List<RecipeMeta> Versions(string name) =>
        Directory.Exists(_dir)
            ? Directory.GetFiles(_dir, $"{Safe(name)}.v*.json").Select(f => Load(f)?.Meta).Where(m => m != null).Select(m => m!).OrderBy(m => m.Version).ToList()
            : new();

    public bool Approve(string name, int ver)
    {
        var rf = Load(Path2(name, ver)); if (rf == null) return false;
        rf.Meta.Approved = true; File.WriteAllText(Path2(name, ver), JsonSerializer.Serialize(rf, J));
        return true;
    }

    public RecipeFile? Get(string name, int ver) => Load(Path2(name, ver));
    public RecipeFile? LatestApproved(string name)
    {
        var v = Versions(name).Where(m => m.Approved).OrderByDescending(m => m.Version).FirstOrDefault();
        return v == null ? null : Get(name, v.Version);
    }
}
