"""tinh_emc.py - uoc luong so bo nhieu dan (so lech va dong pha) cua mo-dun AC/DC 50 kW. KHONG thay cho do thuc te.
Chay: <python co numpy> 8-emc/tinh_emc.py   Ra: 8-emc/ket-qua-emc.txt
Mo hinh mach tap trung, pho nguon la duong bao tren cua xung PWM. MOI KY SINH (dien dung cuon cam, ESL, dien dung mo-dun/bien ap/pack toi dat) LA GIA DINH."""
import numpy as np, os
OUT = os.path.dirname(os.path.abspath(__file__)); out = []
def P(s=""): out.append(s); print(s)
FSW, VDC, TR = 16e3, 1100.0, 100e-9
jw = lambda f: 2j * np.pi * f
ZL = lambda f, L, Cp=0.0, Rp=1e9: 1 / (1 / (jw(f) * L) + jw(f) * Cp + 1 / Rp)
ZC = lambda f, C, esl=0.0, esr=0.0: 1 / (jw(f) * C) + jw(f) * esl + esr
par = lambda *z: 1 / sum(1 / x for x in z)
def env(f, vstep):
    """bien do hai (dinh) - duong bao tren cua song vuong buoc vstep, tan so FSW, suon TR"""
    a = 2 * vstep / np.pi * FSW / f
    return a / np.sqrt(1 + (f * np.pi * TR) ** 2)
dbuv = lambda v: 20 * np.log10(max(abs(v), 1e-12) / np.sqrt(2) * 1e6)
def lim_A(f, big=True):   # CISPR 11 lop A nhom 1, QP - THEO TRI NHO, phai tra lai tieu chuan
    if f < 0.5e6: return 100 if big else 79
    if f < 5e6: return 86 if big else 73
    return (90 - 17 * np.log10(f / 5e6) / np.log10(6)) if big else 73
harm = np.arange(1, 1876) * FSW                      # toi 30 MHz
# ------------------------------------------------------------------ SO LECH (1 pha, so voi diem sao)
L1, CP1, RP1 = 300e-6, 200e-12, 5e3                  # cuon 300 uH: dien dung ky sinh, ton hao loi (gia dinh)
CF, RD, ESL_CF = 20e-6, 0.5, 0.6e-6                  # nhanh Cf qua cau chi + day 2,5 mm2 ~0,5 m
CX, ESL_CX = 2.2e-6, 0.6e-6                          # tu X tren P2, qua cau chi + day
LK_CMC = 5e-6                                        # dien cam ro cua cuon chan dong pha
def dm(f, Lt, lisn=50.0, cw=1e-9):
    v = env(f, VDC / 2)
    zA = RD + ZC(f, CF, ESL_CF); zX = ZC(f, CX, ESL_CX)
    zload = lisn if Lt is None else ZL(f, Lt, cw) + lisn
    z3 = par(zX, zload); z2 = par(zX, jw(f) * LK_CMC + z3); z1 = par(zA, jw(f) * 0.3e-6 + z2)
    vA = v * z1 / (ZL(f, L1, CP1, RP1) + z1); vB = vA * z2 / (jw(f) * 0.3e-6 + z2); vC = vB * z3 / (jw(f) * LK_CMC + z3)
    return vC * (lisn / zload)
P("UOC LUONG NHIEU DAN - mo hinh tap trung, ky sinh GIA DINH, gioi han CISPR 11 lop A THEO TRI NHO")
P("\n1) SO LECH tai LISN 50 Ohm [dBuV], duong bao tren. Gioi han: > 20 kVA / <= 20 kVA")
P("   f          khong bien ap   bien ap 320 uH   bien ap 480 uH   gioi han")
for f in (160e3, 304e3, 512e3, 1.008e6, 2e6, 5.008e6, 10e6, 30e6):
    P("   %7.0f kHz   %6.0f          %6.0f           %6.0f          %3.0f / %2.0f" % (f / 1e3, dbuv(dm(f, None)), dbuv(dm(f, 320e-6)), dbuv(dm(f, 480e-6)), lim_A(f), lim_A(f, False)))
for nm, Lt in (("khong bien ap", None), ("bien ap 320 uH", 320e-6)):
    hs = harm[harm >= 150e3]; m = [dbuv(dm(f, Lt)) - lim_A(f) for f in hs]; k = int(np.argmax(m))
    P("   %-15s: bien du nho nhat so voi gioi han > 20 kVA = %.0f dB tai %.0f kHz" % (nm, -m[k], hs[k] / 1e3))
# ------------------------------------------------------------------ DONG PHA
L1CM, CP1CM, RP1CM = 100e-6, 600e-12, 1.7e3          # 3 cuon 300 uH song song
CY, ESL_Y = 3 * 4.7e-9, 0.3e-6
RY = 0.0                                             # dien tro noi tiep tu Y (tinh cho 3 nhanh song song)
LDC, RPDC = 0.0, 2e3                                 # cuon chan dong pha phia DC cua moi mo-dun (0 = khong co)
LCMC, CPCMC, RPCMC = 0.5e-3, 30e-12, 3e3             # cuon chan dong pha nanocrystalline (ton hao gia dinh)
CSW = 3 * 300e-12                                    # nut dong cat -> de mo-dun -> tan nhiet (dat)
CDC = 1e-9                                           # dong DC cua mo-dun + P1 -> dat
def zac(f, cts): return ZL(f, L1CM, CP1CM, RP1CM) + par(ZC(f, CY, ESL_Y, RY), ZL(f, LCMC, CPCMC, RPCMC) + ZC(f, cts))
def zdc(f): return ZL(f, LDC, 20e-12, RPDC) if LDC else 0.0
def cm(f, cpack, cts=3e-9, nmod=1):
    """tra ve (I qua duong bus/pack -> dat [A dinh], V bus so voi dat [V dinh], I vao bien ap) cho 1 nguon Vcm"""
    v = env(f, VDC / 6)
    zb = ZC(f, cpack) if cpack else 1e12
    if nmod > 1: zb = par(zb, *[zdc(f) + par(zac(f, cts), ZC(f, CSW), ZC(f, CDC)) for _ in range(nmod - 1)])
    zb = par(ZC(f, CDC), zdc(f) + zb)
    za = par(zac(f, cts), ZC(f, CSW))
    i = v / (za + zb); vb = i * zb
    va = (v - vb) * 1.0; ia = (v - vb) / zac(f, cts)                       # dong qua nhanh AC
    vnode = ia * par(ZC(f, CY, ESL_Y, RY), ZL(f, LCMC, CPCMC, RPCMC) + ZC(f, cts))
    ig = vnode / (ZL(f, LCMC, CPCMC, RPCMC) + ZC(f, cts))
    return abs(i), abs(vb), abs(ig)
P("\n2) DONG PHA - 1 mo-dun, nguon Vcm buoc Vdc/6 = %.0f V, tai cac hai cua 16 kHz" % (VDC / 6))
P("   C pack+DC/DC toi dat   I dat tong [A rms]   hai lon nhat           V bus-dat [V rms]   I vao thu cap bien ap [mA rms]")
for cp in (0.0, 20e-9, 100e-9, 400e-9):
    r = np.array([cm(f, cp) for f in harm]); k = int(np.argmax(r[:, 0]))
    P("   %5.0f nF               %6.2f               %5.0f kHz: %5.2f A     %6.0f              %6.0f" % (cp * 1e9, np.sqrt((r[:, 0] ** 2).sum() / 2), harm[k] / 1e3, r[k, 0] / np.sqrt(2), np.sqrt((r[:, 1] ** 2).sum() / 2), 1e3 * np.sqrt((r[:, 2] ** 2).sum() / 2)))
P("\n3) Cong huong vong dong pha (quet lien tuc 5 kHz - 2 MHz, tro khang vong nho nhat)")
fs = np.logspace(np.log10(5e3), np.log10(2e6), 4000)
for nm, cp, nmod in (("1 mo-dun, khong pack", 0.0, 1), ("1 mo-dun, pack 100 nF", 100e-9, 1), ("4 mo-dun chung bus, khong pack", 0.0, 4), ("4 mo-dun chung bus, 4 pack 400 nF", 400e-9, 4)):
    i = np.array([cm(f, cp, nmod=nmod)[0] / env(f, VDC / 6) for f in fs]); pk = [k for k in range(1, len(fs) - 1) if i[k] > i[k - 1] and i[k] > i[k + 1]]
    P("   %-36s: " % nm + "; ".join("%.0f kHz (|Z| %.0f Ohm, gan hai bac %.1f)" % (fs[k] / 1e3, 1 / i[k], fs[k] / FSW) for k in pk[:3]))
P("\n4) 4 mo-dun chung bus: dong dong pha do MOT mo-dun gay ra, chay vong qua cac mo-dun khac va pack")
for cp in (0.0, 400e-9):
    r = np.array([cm(f, cp, nmod=4) for f in harm]); k = int(np.argmax(r[:, 0]))
    P("   pack tong %3.0f nF: I tong %.2f A rms, hai lon nhat %.0f kHz = %.2f A rms, V bus-dat %.0f V rms" % (cp * 1e9, np.sqrt((r[:, 0] ** 2).sum() / 2), harm[k] / 1e3, r[k, 0] / np.sqrt(2), np.sqrt((r[:, 1] ** 2).sum() / 2)))
P("\n5) Do nhay: tu Y moi pha (1 mo-dun, pack 100 nF) -> I dat tong / V bus-dat")
for cy in (1e-9, 4.7e-9, 22e-9, 100e-9):
    CY = 3 * cy; r = np.array([cm(f, 100e-9) for f in harm])
    P("   Y = %5.1f nF/pha: %.2f A rms, %.0f V rms" % (cy * 1e9, np.sqrt((r[:, 0] ** 2).sum() / 2), np.sqrt((r[:, 1] ** 2).sum() / 2)))
CY = 3 * 4.7e-9
P("\n6) Thu cach dap cong huong (I dat tong [A rms] / V bus-dat [V rms])")
P("   phuong an                                     1 mo-dun+pack 100 nF    4 mo-dun khong pack    4 mo-dun+400 nF")
def row(nm):
    v = []
    for cp, nm_ in ((100e-9, 1), (0.0, 4), (400e-9, 4)):
        r = np.array([cm(f, cp, nmod=nm_) for f in harm]); v.append("%.2f / %3.0f" % (np.sqrt((r[:, 0] ** 2).sum() / 2), np.sqrt((r[:, 1] ** 2).sum() / 2)))
    P("   %-44s  %-22s  %-21s  %s" % (nm, v[0], v[1], v[2]))
row("hien tai")
RY = 100.0 / 3; row("tu Y noi tiep 100 Ohm moi pha")
RY = 0.0; CY = 0.0 + 1e-15; row("bo tu Y phia bo bien doi")
CY = 3 * 4.7e-9; LDC = 1e-3; row("them cuon chan dong pha DC 1 mH moi mo-dun")
RY = 100.0 / 3; row("ca hai: Y + 100 Ohm va cuon DC 1 mH")
open(OUT + "/ket-qua-emc.txt", "w", encoding="utf-8").write("\n".join(out) + "\n")
