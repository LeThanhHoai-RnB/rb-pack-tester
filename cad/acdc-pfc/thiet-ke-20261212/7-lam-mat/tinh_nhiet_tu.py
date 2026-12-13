"""tinh_nhiet_tu.py - ton hao, nhiet do loi va tuoi tho uoc cua tu bus: 24 x TDK B43544E9108M0 (1000 uF 400 V, D35 x 70) trong ham huong gio (khoi 52).
SO LIEU DATASHEET (tai-lieu-hang/tdk-b43544/B43544.pdf, ban 23 trang):
  trang 12, bang VR = 400 V: ESRtyp 65 mOhm (100 Hz, 20 C); ESRtyp 20 mOhm (300 Hz, 60 C); Zmax 100 mOhm (10 kHz, 20 C);
            IAC,max 10,6 A (100 Hz, 60 C); IAC,max 7,91 A (100 Hz, 85 C); IAC,R 4,33 A (100 Hz, 105 C).
  trang 3: tuoi tho > 3000 h o 105 C, VR, IAC,R.
  trang 16: do thi ESR_f / ESR_100Hz theo tan so cho 20/40/60/105 C (DOC BANG MAT, sai so ~+-10 %); KHONG co bang he so dong gon theo tan so,
            KHONG co cong thuc tuoi tho - hang chi toi cong cu web AlCap (chua dung).
Dong gon: 2-mo-phong/ket-qua/tu-bus-gon-880.json (tu_bus_gon.py), moi nua bus 6 chuoi -> chia 6.
Nhiet: gian ong trong dong ngang (Zukauskas rut gon) + buc xa nho. Tuoi tho: quy tac 10 K gap doi theo nhiet do loi (KHONG phai AlCap)."""
import math, os, json
HERE = os.path.dirname(os.path.abspath(__file__))
RATIO = {  # ESR_f / ESR_100Hz doc tu do thi trang 16: {nhiet do: {tan so: ti so}}
    20: {150: 0.93, 300: 0.82, 1000: 0.76, 16000: 0.67}, 40: {150: 0.88, 300: 0.70, 1000: 0.60, 16000: 0.51},
    60: {150: 0.85, 300: 0.62, 1000: 0.47, 16000: 0.38}, 105: {150: 0.80, 300: 0.52, 1000: 0.33, 16000: 0.23}}
ESR100 = {20: 0.065, 60: 0.020 / RATIO[60][300]}          # 60 C: suy tu ESR(300 Hz, 60 C) = 20 mOhm
ESR100[40] = math.sqrt(ESR100[20] * ESR100[60])            # noi suy hinh hoc - GIA DINH
def esr(f, T):
    """noi suy log theo nhiet do giua cac moc 20/40/60 C; KHONG ngoai suy tren 60 C (bao thu: ESR that con giam tiep)."""
    T = min(max(T, 20.0), 60.0); lo = 20 if T < 40 else 40; hi = lo + 20; w = (T - lo) / 20.0
    e = lambda Tk: math.log(ESR100[Tk] * RATIO[Tk][f])
    return math.exp(e(lo) * (1 - w) + e(hi) * w)
D, Hc, N = 0.035, 0.070, 24; A = math.pi * D * Hc
nu, k, Pr, rho, cp = 1.80e-5, 0.028, 0.70, 1.08, 1007.0
A_MIN = (0.292 - 6 * D) * 0.069
RTH_CC = 2.5                                               # K/W loi -> vo: GIA DINH (datasheet khong cho)
T_DM = 105.0                                               # nhiet do loi o diem dinh muc: lay bang 105 C (bao thu, bo qua tu nong 4,33 A)
cases = json.load(open(os.path.join(HERE, "..", "2-mo-phong", "ket-qua", "tu-bus-gon-880.json")))
out = ["TU BUS B43544E9108M0 - bus 880 V, 50 kW, co tam huong gio. ESR 100 Hz: 20 C %.0f / 40 C %.0f / 60 C %.0f mOhm; ESR 16 kHz: %.0f / %.0f / %.0f mOhm" %
       (ESR100[20] * 1e3, ESR100[40] * 1e3, ESR100[60] * 1e3, esr(16000, 20) * 1e3, esr(16000, 40) * 1e3, esr(16000, 60) * 1e3), "",
       "1) Dong gon moi tu (A rms) tu mo phong 880 V:"]
worst = None
for c in cases:
    lf = c["lf"] / 6; hf = math.sqrt(max(c["tong_tich_phan"] ** 2 - c["lf"] ** 2, 0)) / 6; tot = c["tong_tich_phan"] / 6
    c["i"] = (lf, hf, tot)
    out.append("   luoi %3.0f V, %-15s: tong %.2f | tan so thap (< 2 kHz, chu yeu 150 Hz) %.2f | dong cat (16/32 kHz va cao hon) %.2f" % (c["vll"], c["che_do"], tot, lf, hf))
    if worst is None or tot > worst["i"][2]: worst = c
lf, hf, tot = worst["i"]
nom = [c for c in cases if c["vll"] > 380 and c["i"][2] == max(x["i"][2] for x in cases if x["vll"] > 380)][0]
def point(Tamb, Qham, kI=1.0, kE=1.0):
    v = Qham / A_MIN; Re = v * D / nu; h = 0.27 * Re ** 0.63 * Pr ** 0.36 * k / D * 0.90 + 3.0
    Tl = Tamb + 15.0
    for _ in range(30):                                    # lap vi ESR phu thuoc nhiet do
        P = kE * kI ** 2 * (lf ** 2 * esr(150, Tl) + hf ** 2 * esr(16000, Tl))
        Tair = Tamb + 2.0 * 0.018 / Qham + 0.6 * N * P / (rho * cp * Qham)     # D-1 (13/12): bo driver nam ngang, khong chan gio; gio chi nhan ~30 W cua Hall + driver truoc khi vao ham (~1,5 K, lay 2 K o luu luong chuan) + nua nhiet gian tu
        Tc = Tair + P / (h * A); Tn = Tc + RTH_CC * P
        if abs(Tn - Tl) < 0.05: break
        Tl = 0.5 * (Tl + Tn)
    Ieq = kI * math.sqrt(lf ** 2 * RATIO[60][150] + hf ** 2 * RATIO[60][16000])    # quy ve 100 Hz theo cong suat bang nhau
    Imax = 10.6 if Tair <= 60 else 10.6 + (7.91 - 10.6) * (Tair - 60) / 25
    L = 3000 * 2 ** ((T_DM - Tl) / 10)
    return P, Tair, Tc, Tl, Ieq, Imax, L
out += ["", "2) Truong hop xau nhat ve dong (luoi %.0f V, %s): nhiet do va tuoi tho" % (worst["vll"], worst["che_do"]),
        "%-46s %-7s %-8s %-7s %-7s %-17s %-12s %-6s" % ("truong hop", "P (W)", "gio (C)", "vo (C)", "loi (C)", "I quy 100Hz / cho phep", "tuoi tho (h)", "nam")]
rows = []
KN = nom["i"][2] / tot
for nm, Ta, Q, kI, kE in (("luoi 400 V danh dinh, TB nam 40 C", 40, 0.018, KN, 1), ("TB nam 40 C, quat binh thuong", 40, 0.018, 1, 1), ("TB nam 40 C, 1 quat 80 hong", 40, 0.009, 1, 1),
                          ("TB nam 40 C, dong +15 %, ESR +30 %", 40, 0.018, 1.15, 1.3), ("TB nam 40 C, +15 %/+30 %, 1 quat hong", 40, 0.009, 1.15, 1.3),
                          ("cuc dai 45 C, quat binh thuong", 45, 0.018, 1, 1), ("cuc dai 45 C, 1 quat 80 hong", 45, 0.009, 1, 1),
                          ("cuc dai 45 C, +15 %/+30 %, 1 quat hong", 45, 0.009, 1.15, 1.3)):
    P, Tair, Tc, Tl, Ieq, Imax, L = point(Ta, Q, kI, kE); rows.append((nm, L, Ieq, Imax))
    out.append("%-46s %-7.2f %-8.0f %-7.0f %-7.0f %-17s %-12d %-6.1f" % (nm, P, Tair, Tc, Tl, "%.1f / %.1f A" % (Ieq, Imax), round(L, -3), L / 8760))
P0 = point(40, 0.018)[0]
out += ["", "Ton hao ca gian 24 tu (binh thuong): %.0f W." % (24 * P0),
        "Tieu chi: tuoi tho >= 10 nam (87 600 h, chay 24/7 day tai) o moi truong trung binh nam 40 C; dong quy doi <= dong cho phep.",
        "KET QUA: " + ("DAT" if rows[1][1] >= 87600 and rows[1][2] <= rows[1][3] else "KHONG DAT") + " o dieu kien chuan; "
        + ("DAT" if rows[4][1] >= 87600 else "KHONG DAT") + " o truong hop xau chong (dong +15 %, ESR +30 %, 1 quat hong keo dai ca doi)."]
print("\n".join(out)); open(os.path.join(HERE, "ket-qua-nhiet-tu.txt"), "w", encoding="utf-8").write("\n".join(out) + "\n")
