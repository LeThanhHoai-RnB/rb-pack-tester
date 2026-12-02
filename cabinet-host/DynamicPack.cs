// DynamicPack.cs — Mô phỏng pack ĐỘNG (B5): SOC/áp đổi theo dòng (coulomb). CLEAN-ROOM Red-Blue.
// Dùng để test KHÔNG cần pack thật: dòng sạc → SOC tăng → áp tăng; nạp giá trị vào BmsSim mỗi nhịp.
namespace RbCabinetHost;

public sealed class DynamicPack
{
    public double Soc;                 // %
    public double CapAh;               // dung lượng danh định
    public int Cells;                  // số serie (tính áp cell)
    public double VLow, VHigh;         // áp pack ở SOC 0% / 100% (tuyến tính hoá LFP)
    public double TempC = 25;

    public DynamicPack(double soc = 20, double capAh = 52, int cells = 112, double vLow = 300, double vHigh = 400)
    { Soc = soc; CapAh = capAh; Cells = cells; VLow = vLow; VHigh = vHigh; }

    /// <summary>Tiến mô phỏng: dòng A (dương=sạc), dt ms. coulomb: ΔSOC = I·dt(h)/Cap·100. scale để demo nhanh.</summary>
    public void Tick(double currentA, long dtMs, double timeScale = 1.0)
    {
        double dtH = dtMs / 3_600_000.0 * timeScale;
        Soc = Math.Clamp(Soc + currentA * dtH / CapAh * 100.0, 0, 100);
        TempC = 25 + Math.Abs(currentA) * 0.05;   // nóng nhẹ theo dòng
    }

    public double PackV => VLow + (VHigh - VLow) * Soc / 100.0;
    public double CellV => Cells > 0 ? PackV / Cells : 0;

    /// <summary>Nạp đo lường pack động vào BmsSim (các tín hiệu then chốt).</summary>
    public void Apply(BmsSim sim, string vMsg = "BMS_HVMeas1_0x176", string vSig = "BMS_HVPackVol_MEAS",
        string socMsg = "BMS_Sts_0x215", string socSig = "BMS_SocActual_EST")
    {
        sim.Set(vMsg, vSig, PackV);
        sim.Set(socMsg, socSig, Soc);
    }
}
