"""tinh_nhiet.py - tinh so bo tan nhiet + quat cho mo-dun AC/DC 50 kW (mo hinh giai tich, KHONG phai CFD).
Chay: <python co numpy> 7-lam-mat/tinh_nhiet.py     Ra: 7-lam-mat/ket-qua-nhiet.txt, bang-toc-do-quat.csv
Mo hinh: tan nhiet canh phang, gio cuong buc qua khe canh (Teertstra 1999 cho dong dang phat trien giua 2 tam phang),
hieu suat canh, do nong khi doc canh, tro nhiet trai rong cua de (uoc), diem lam viec = giao duong cong quat (GIA DINH) voi tro khang he thong.
MOI THONG SO QUAT / MO-DUN LA GIA DINH DIEN HINH - phai thay bang datasheet khi chon ma."""
import math, csv, os
OUT = os.path.dirname(os.path.abspath(__file__))
# ---- khong khi o ~55 C
RHO, CP, NU, KA, PR = 1.08, 1007.0, 1.85e-5, 0.0284, 0.70
KAL = 200.0                                  # W/mK nhom dun
# ---- tan nhiet (khoi 2 trong vo_data: de 15 + canh 90, 380 x 170 - khung rack 19 inch, 3 quat)
WB, LB, HF, TB = 0.380, 0.170, 0.090, 0.015  # rong, dai theo chieu gio, cao canh, day de
# ---- quat 120x38 loai ap cao: GIA DINH Qmax 0.085 m3/s (180 CFM), Pmax 300 Pa, dac tuyen P = Pmax (1 - (Q/Qmax)^1.5) o 100 % toc do
NFAN, QMAX, PMAX, FEXP = 3, 0.085, 300.0, 1.5
FAN_W_MAX = 28.0                             # W dien moi quat o 100 % (gia dinh; 24 V x ~1.2 A)
# ---- ton hao (tai lieu 05): 3 mo-dun len tan nhiet
P_MOD = {"400 V": 1057.0, "342 V": 1266.0}; P_KHAC = {"400 V": 615.0, "342 V": 775.0}   # cuon cam + tu + khac (toa vao gio / vo)
P_IGBT = {"400 V": 93.0, "342 V": 112.0}; P_DIODE = {"400 V": 45.0, "342 V": 54.0}
RTH_IGBT, RTH_DIODE = 0.05 + 0.20, 0.08 + 0.35  # vo-tan + moi noi-vo (gia dinh)
K_SAU = 9.0                                  # PA-1 (13/12): luoi loc tho dau vao ~3; 3 cuon cam thang hang trong kenh (moi cuon chan 150/437 be rong, v cuc bo ~1,46 v kenh) ~4,3; cua thoat duc lo ~1,5 - GIA DINH
A_DUCT = 0.437 * 0.120                       # tiet dien khoang gio duoi
BYPASS = 0.15                                # phan gio khong qua khe canh du da co tam dan gio - GIA DINH

def heatsink(Q, tf, gap):
    """Q m3/s qua khe canh. Tra ve (Rth de->gio vao, dp, v khe, so canh)."""
    n = int((WB + gap) / (tf + gap)); nch = n - 1
    v = Q / (nch * gap * HF)
    reb = v * gap / NU; res = reb * gap / LB
    nu = ((res * PR / 2) ** -3 + (0.664 * math.sqrt(res) * PR ** (1 / 3.0) * math.sqrt(1 + 3.65 / math.sqrt(res))) ** -3) ** (-1 / 3.0)
    h = nu * KA / gap
    m = math.sqrt(2 * h / (KAL * tf)); eta = math.tanh(m * HF) / (m * HF)
    A = nch * (2 * HF * eta + gap) * LB
    r_conv = 1.0 / (h * A)
    r_air = 1.0 / (2 * RHO * Q * CP)          # do nong khi trung binh doc canh
    r_spread = 0.004                           # trai rong trong de 15 mm duoi 3 mo-dun 122x62 - uoc
    dh = 2 * gap * HF / (gap + HF); re = v * dh / NU
    a = gap / HF; fre = 24.0 * (1 - 1.3553 * a + 1.9467 * a ** 2 - 1.7012 * a ** 3)     # f.Re Fanning, kenh chu nhat, chay tang
    xs = LB / (dh * re)
    fapp = 4 * math.sqrt((3.44 / math.sqrt(xs)) ** 2 + fre ** 2) / re if re < 2300 else 0.316 / re ** 0.25   # he so Darcy bieu kien
    sig = nch * gap / WB; kc, ke = 0.42 * (1 - sig ** 2), (1 - sig ** 2) ** 2
    dp = (fapp * LB / dh + kc + ke) * RHO * v * v / 2
    return r_conv + r_air + r_spread, dp, v, n, eta, h

def fan_dp(Qtot, spd): return PMAX * spd ** 2 * (1 - min(1.0, (Qtot / NFAN) / (QMAX * spd)) ** FEXP)
def sys_dp(Qtot, tf, gap):
    r, dp, v, n, eta, h = heatsink(Qtot * (1 - BYPASS), tf, gap)
    return dp + K_SAU * RHO * (Qtot / A_DUCT) ** 2 / 2
def op_point(spd, tf, gap):
    lo, hi = 1e-4, NFAN * QMAX * spd
    for _ in range(60):
        mid = (lo + hi) / 2
        if fan_dp(mid, spd) > sys_dp(mid, tf, gap): lo = mid
        else: hi = mid
    return lo
out = []
def P(s=""): out.append(s); print(s)
P("TINH NHIET SO BO - mo hinh giai tich, thong so quat va mo-dun la GIA DINH (xem dau file)")
P("\n1) Quet khe canh (canh day 1.5 mm, cao 90, de 380 x 170), quat 100 %:")
P("   khe[mm] so canh  Q tong[m3/s] (CFM)   v khe[m/s]  dp[Pa]  Rth de-gio[K/W]")
best = None
for g in (2.0, 2.5, 3.0, 3.5, 4.0, 5.0, 6.0):
    gap = g / 1000.0; Q = op_point(1.0, 0.0015, gap); r, dp, v, n, eta, h = heatsink(Q * (1 - BYPASS), 0.0015, gap)
    P("   %4.1f    %3d      %.3f (%3.0f)          %4.1f       %4.0f     %.4f" % (g, n, Q, Q * 2119, v, fan_dp(Q, 1.0), r))
    if best is None or r < best[1]: best = (gap, r)
GAP = 0.003; TF = 0.0015
P("   -> chon khe 3,0 mm (gan toi uu, con cho bui): %d canh" % heatsink(0.1, TF, GAP)[3])
P("\n2) Diem lam viec va nhiet do, quat 100 %, moi truong 45 C:")
Q = op_point(1.0, TF, GAP); r, dp, v, n, eta, h = heatsink(Q * (1 - BYPASS), TF, GAP)
P("   Q = %.3f m3/s (%.0f CFM), ap %.0f Pa, v khe %.1f m/s, h = %.0f W/m2K, hieu suat canh %.2f, Rth = %.4f K/W" % (Q, Q * 2119, fan_dp(Q, 1.0), v, h, eta, r))
for k in ("400 V", "342 V"):
    ths = 45 + P_MOD[k] * r; tout = 45 + (P_MOD[k] + P_KHAC[k]) / (RHO * Q * CP); tmid = 45 + P_MOD[k] / (RHO * Q * CP)
    P("   luoi %s: de tan nhiet %.0f C | Tj IGBT %.0f C | Tj diode %.0f C | gio sau tan nhiet %.0f C | gio ra %.0f C" % (k, ths, ths + P_IGBT[k] * RTH_IGBT, ths + P_DIODE[k] * RTH_DIODE, tmid, tout))
P("\n3) Do nhay (luoi 342 V, 45 C): Tj IGBT khi gia dinh thay doi")
for name, kw in (("co so", {}), ("quat yeu 20 %", dict(q=0.8)), ("khong co tam dan gio (bypass 40 %)", dict(bp=0.40)), ("ton that ngoai tan nhiet gap doi (loc ban)", dict(ks=12.0)), ("1 quat hong (con 2 quat)", dict(nf=2)), ("bui bam: khe con 2,5 mm", dict(gap=0.0025))):
    q0, bp0, ks0, nf0 = QMAX, BYPASS, K_SAU, NFAN
    QMAX = q0 * kw.get("q", 1.0); BYPASS = kw.get("bp", bp0); K_SAU = kw.get("ks", ks0); NFAN = kw.get("nf", nf0)
    gg = kw.get("gap", GAP); Qx = op_point(1.0, TF + (GAP - gg), gg); rx = heatsink(Qx * (1 - BYPASS), TF + (GAP - gg), gg)[0]
    P("   %-36s Q %.3f m3/s  Rth %.4f  de %.0f C  Tj %.0f C" % (name, Qx, rx, 45 + 1266 * rx, 45 + 1266 * rx + 112 * RTH_IGBT))
    QMAX, BYPASS, K_SAU, NFAN = q0, bp0, ks0, nf0
P("\n4) Theo toc do quat (luoi 342 V): cong suat toi da giu de <= 85 C o 45 C va 30 C")
rows = []
for spd in (0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0):
    Qs = op_point(spd, TF, GAP); rs = heatsink(Qs * (1 - BYPASS), TF, GAP)[0]
    pm45, pm30 = (85 - 45) / rs, (85 - 30) / rs
    rows.append((int(spd * 100), round(Qs, 3), round(rs, 4), min(100, round(100 * math.sqrt(pm45 / 1266))), min(100, round(100 * math.sqrt(pm30 / 1266))), round(NFAN * FAN_W_MAX * spd ** 3, 1)))
    P("   quat %3d %%: Q %.3f m3/s, Rth %.4f K/W, ton hao mo-dun cho phep %4.0f W (45 C) / %4.0f W (30 C), dien quat ~%.0f W" % (spd * 100, Qs, rs, pm45, pm30, NFAN * FAN_W_MAX * spd ** 3))
with open(OUT + "/bang-toc-do-quat.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Toc do quat [%]", "Luu luong [m3/s]", "Rth de-gio [K/W]", "Dong tai cho phep o 45 C [% dinh muc, ton hao ~ I^2]", "o 30 C [%]", "Cong suat dien 4 quat [W]"]); w.writerows(rows)
open(OUT + "/ket-qua-nhiet.txt", "w", encoding="utf-8").write("\n".join(out) + "\n")
