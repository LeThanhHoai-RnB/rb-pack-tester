// Parallel.cs — Song song kênh (P1): gộp N kênh test 1 pack dòng cao. CLEAN-ROOM Red-Blue.
// Nhiều kênh DC/DC đấu song song -> dòng tổng = tổng dòng từng kênh. 1 flow chạy cho cả nhóm.
// Logic gộp/chia dòng/validate = FACT (của RB). Lệnh tủ bật/tắt parallel = framing CHƯA CHỐT.
using System.Buffers.Binary;

namespace RbCabinetHost;

/// <summary>1 nhóm kênh song song: master + các slave. Dòng tổng chia đều các kênh.</summary>
public sealed class ParallelGroup
{
    public int Master { get; }
    public IReadOnlyList<int> Slaves { get; }
    public IEnumerable<int> All => new[] { Master }.Concat(Slaves);
    public int Count => 1 + Slaves.Count;

    public ParallelGroup(int master, params int[] slaves)
    {
        if (master < 1 || master > 4) throw new ArgumentOutOfRangeException(nameof(master));
        var sl = slaves.Distinct().ToArray();
        if (sl.Any(c => c < 1 || c > 4)) throw new ArgumentOutOfRangeException(nameof(slaves), "kênh 1..4");
        if (sl.Contains(master)) throw new ArgumentException("master không được nằm trong slave");
        if (sl.Length == 0) throw new ArgumentException("cần ≥1 slave để song song");
        Master = master; Slaves = sl;
    }

    /// <summary>Dòng mỗi kênh cần đặt để đạt dòng tổng (chia đều). Dấu giữ nguyên (sạc/xả).</summary>
    public double PerChannelCurrent(double totalCurrent) => totalCurrent / Count;
}

/// <summary>Quản lý các nhóm song song: 1 kênh chỉ thuộc tối đa 1 nhóm. Parallel/UnParallel.</summary>
public sealed class ParallelManager
{
    private readonly List<ParallelGroup> _groups = new();
    public IReadOnlyList<ParallelGroup> Groups => _groups;

    public bool InUse(int ch) => _groups.Any(g => g.All.Contains(ch));

    /// <summary>Tạo nhóm song song. Trả nhóm; ném nếu kênh đã thuộc nhóm khác.</summary>
    public ParallelGroup Parallel(int master, params int[] slaves)
    {
        var g = new ParallelGroup(master, slaves);
        foreach (var c in g.All) if (InUse(c)) throw new InvalidOperationException($"kênh {c} đã thuộc nhóm khác");
        _groups.Add(g); return g;
    }

    /// <summary>Gỡ nhóm theo master. Trả true nếu có gỡ.</summary>
    public bool UnParallel(int master) => _groups.RemoveAll(g => g.Master == master) > 0;

    public ParallelGroup? GroupOf(int ch) => _groups.FirstOrDefault(g => g.All.Contains(ch));
}

public static class ParallelWire
{
    /// <summary>Payload lệnh bật/tắt song song: [master short][count short][slave short...][on byte]. *** framing CHƯA CHỐT *** (đối chiếu capture Haosen Parallel/UnParallel).</summary>
    public static byte[] Cmd(ParallelGroup g, bool on)
    {
        var p = new byte[4 + 2 * g.Slaves.Count + 1];
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(0, 2), (short)g.Master);
        BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(2, 2), (short)g.Slaves.Count);
        for (int i = 0; i < g.Slaves.Count; i++) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(4 + i * 2, 2), (short)g.Slaves[i]);
        p[^1] = (byte)(on ? 1 : 0);
        return p;
    }
}
