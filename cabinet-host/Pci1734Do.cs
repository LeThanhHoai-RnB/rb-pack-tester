// Pci1734Do.cs — Lớp relay/contactor qua Advantech PCI-1734 (P1). CLEAN-ROOM Red-Blue.
// MAP DO theo khảo sát (HAOSEN-REPLACEMENT-ARCH §2.2):
//   Mỗi kênh base=(ch-1)*8: +0 C1(contactor), +1 R1(relay), +2 BMS+ (cấp nguồn BMS), +3 KL15 (đánh thức).
//   CH1 DO0-3 · CH2 DO8-11 · CH3 DO16-19 · CH4 DO24-27.
//   Đèn/còi: DO4 đỏ · DO5 vàng · DO6 xanh · DO7 còi. (DO12-15/20-23/28-31 không dùng.)
// MỌI set đi qua SafetyGuard.RequireWrite -> FAIL-SAFE. Trên clone (guard chặn) = no-op an toàn.
namespace RbCabinetHost;

public enum ChLine { Contactor = 0, Relay = 1, BmsPower = 2, Kl15 = 3 }
public enum Signal { Red = 4, Yellow = 5, Green = 6, Buzzer = 7 }

public sealed class Pci1734Do
{
    private readonly IDigitalOut _do;
    private readonly SafetyGuard _guard;
    public Pci1734Do(IDigitalOut dout, SafetyGuard guard) { _do = dout; _guard = guard; }

    /// <summary>Bit DO của 1 đường trên 1 kênh (ch 1..4). Thuần tính — dùng được cả khi test.</summary>
    public static int BitOf(int ch, ChLine line)
    {
        if (ch < 1 || ch > 4) throw new ArgumentOutOfRangeException(nameof(ch));
        return (ch - 1) * 8 + (int)line;
    }

    /// <summary>Nhãn KỲ VỌNG của 1 bit DO (0..31) để đối chiếu khi chạy DO-walk trên rig (R23 mục 1).
    /// Nguồn: MongoDB TestDB.Instruction (tên IDO&lt;n&gt;.CH..) — kỳ vọng, CHỜ CONFIRM vật lý.
    /// Mỗi kênh base (ch−1)×8: +0 C1 · +1 R1 · +2 BMS+ · +3 KL15. DO4-7 đèn/còi. DO12-15 = B1-B4 (relay B). DO20-23/28-31 chưa thấy.</summary>
    public static string DescribeBit(int bit)
    {
        if ((uint)bit > 31) return $"DO{bit} (ngoài 0..31)";
        int ch = bit / 8 + 1, r = bit % 8;
        if (r <= 3)
            return $"{r switch { 0 => "C1 contactor", 1 => "R1 relay", 2 => "BMS+", 3 => "KL15", _ => "?" }} ch{ch}";
        if (bit <= 7)
            return (Signal)bit switch { Signal.Red => "đèn ĐỎ", Signal.Yellow => "đèn VÀNG", Signal.Green => "đèn XANH", Signal.Buzzer => "CÒI", _ => "?" };
        if (bit is >= 12 and <= 15) return $"B{bit - 11} (relay B)";   // DO12-15 = B1-B4 (R23: MongoDB Instruction)
        return "(chưa thấy trong code — kỳ vọng KHÔNG dùng)";
    }

    /// <summary>Đặt 1 đường (C1/R1/BMS+/KL15) của kênh. QUA guard.</summary>
    public void SetLine(int ch, ChLine line, bool on)
    {
        _guard.RequireWrite($"DO ch{ch} {line}={(on ? 1 : 0)}");
        _do.SetBit(BitOf(ch, line), on);
    }

    /// <summary>Đặt đèn/còi (đỏ/vàng/xanh/còi). QUA guard.</summary>
    public void SetSignal(Signal s, bool on)
    {
        _guard.RequireWrite($"DO signal {s}={(on ? 1 : 0)}");
        _do.SetBit((int)s, on);
    }

    /// <summary>Đặt cả tháp đèn + còi cùng lúc (vận hành: xanh=chạy, vàng=tạm dừng, đỏ+còi=lỗi). QUA guard.</summary>
    public void SetTower(bool red, bool yellow, bool green, bool buzzer)
    {
        _guard.RequireWrite($"Tower R={(red?1:0)} Y={(yellow?1:0)} G={(green?1:0)} B={(buzzer?1:0)}");
        _do.SetBit((int)Signal.Red, red); _do.SetBit((int)Signal.Yellow, yellow);
        _do.SetBit((int)Signal.Green, green); _do.SetBit((int)Signal.Buzzer, buzzer);
    }

    /// <summary>Đánh thức BMS 1 kênh = cấp BMS+ rồi KL15 (thứ tự an toàn). QUA guard.</summary>
    public void WakeBms(int ch)
    {
        _guard.RequireWrite($"WakeBms ch{ch}");
        _do.SetBit(BitOf(ch, ChLine.BmsPower), true);
        _do.SetBit(BitOf(ch, ChLine.Kl15), true);
    }

    /// <summary>HẠ TẤT CẢ ngõ ra của 1 kênh (dừng an toàn). QUA guard.</summary>
    public void DropChannel(int ch)
    {
        _guard.RequireWrite($"DropChannel ch{ch}");
        foreach (ChLine l in Enum.GetValues<ChLine>()) _do.SetBit(BitOf(ch, l), false);
    }

    public bool GetLine(int ch, ChLine line) => _do.GetBit(BitOf(ch, line));
}
