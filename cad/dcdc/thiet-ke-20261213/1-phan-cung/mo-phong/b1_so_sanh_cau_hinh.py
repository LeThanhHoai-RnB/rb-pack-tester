# -*- coding: utf-8 -*-
"""Buoc 1 - so sanh so bo 3 cau hinh DC/DC (bus 880 V <-> pack).
Chi la cong thuc xac lap ly tuong + thong so ban dan GIA DINH (ghi ro ben duoi).
Chay: python b1_so_sanh_cau_hinh.py
"""
import math

VBUS = 880.0
P = 50e3          # gia dinh tam: 50 kW / kenh
IMAX = 150.0      # gia dinh tam: +-150 A / kenh
VPACKS = [50, 100, 200, 333, 440, 600, 700, 800]

def ipack(v):
    return min(IMAX, P / v)

# ---------- gon dong ----------
def ripple_2l(v, L, f, n=1):
    """Buck 2 muc, n pha xen ke, L moi pha. Tra (gon 1 pha, gon tong) dinh-dinh."""
    d = v / VBUS
    per = VBUS * d * (1 - d) / (L * f)
    k = math.floor(d * n + 1e-12)
    tot = VBUS / (L * f) * (d - k / n) * ((k + 1) / n - d) * n   # cong thuc xen ke n pha
    return per, tot

def ripple_3l(v, L, f):
    """3 muc (tu bay): buoc ap Vbus/2, tan so hieu dung 2f, mot cuon L."""
    d = v / VBUS
    dd = d if d <= 0.5 else d - 0.5
    return VBUS * dd * (0.5 - dd) / (L * f)

def ripple_stack(v, Lh, f):
    """Hai bo buck 440 V xep chong, moi nua mot cuon Lh, tu ra tach doi ve diem giua."""
    d = v / VBUS            # dA = dB = Vpack/880
    return (VBUS / 2) * d * (1 - d) / (Lh * f)

# ---------- dong gon tu vao (rms) ----------
def icin_2l(v, i, n):
    d = v / VBUS
    k = math.floor(d * n + 1e-12)
    return i * math.sqrt(max(0.0, (d - k / n) * ((k + 1) / n - d)))

def worst(fn):
    best = (0, None)
    for vv in range(50, 801, 5):
        x = fn(vv)
        if x > best[0]:
            best = (x, vv)
    return best

print("== Gia dinh tam: P = 50 kW, |I| <= 150 A, pack 50-800 V, bus 880 V ==")
print("\nA. 2 muc, 3 pha xen ke, van 1700 V, 20 kHz/pha, L = 550 uH/pha")
LA, FA = 550e-6, 20e3
print("  Vpack  Ipack  gon1pha  gon_tong  I_tu_vao_rms")
for v in VPACKS:
    i = ipack(v); per, tot = ripple_2l(v, LA, FA, 3)
    print(f"  {v:5.0f} {i:6.1f} {per:8.1f} {tot:9.2f} {icin_2l(v, i, 3):10.1f}")
w = worst(lambda v: ripple_2l(v, LA, FA, 3)[0]); print(f"  gon 1 pha xau nhat {w[0]:.1f} A tai {w[1]} V")
w = worst(lambda v: ripple_2l(v, LA, FA, 3)[1]); print(f"  gon tong xau nhat {w[0]:.2f} A tai {w[1]} V")
w = worst(lambda v: icin_2l(v, ipack(v), 3)); print(f"  dong gon tu vao xau nhat {w[0]:.1f} A rms tai {w[1]} V")
ipk = IMAX / 3 + 880 / (4 * LA * FA) / 2
print(f"  dong dinh 1 pha {ipk:.1f} A; nang luong tu 3 cuon {3*0.5*LA*ipk**2:.2f} J")

print("\nB. Hai bo buck 440 V xep chong (dung diem giua RIENG cua DC/DC), 16 kHz")
for nph, Lh in ((1, 230e-6), (2, 460e-6)):
    FB = 16e3
    print(f"  -- {nph} pha moi nua, L = {Lh*1e6:.0f} uH moi cuon ({2*nph} cuon)")
    print("  Vpack  Ipack  gon1cuon  I_tu_moi_nua_rms")
    for v in VPACKS:
        i = ipack(v)
        d = v / VBUS
        per = (VBUS / 2) * d * (1 - d) / (Lh * FB)
        print(f"  {v:5.0f} {i:6.1f} {per:8.1f} {icin_2l(v, i, nph):12.1f}")
    w = worst(lambda v: icin_2l(v, ipack(v), nph)); print(f"  dong gon tu moi nua xau nhat {w[0]:.1f} A rms tai {w[1]} V")
    ipk = IMAX / nph + 440 / (4 * Lh * FB) / 2
    print(f"  dong dinh 1 cuon {ipk:.1f} A; nang luong tu {2*nph} cuon {2*nph*0.5*Lh*ipk**2:.2f} J")

print("\nC. 3 muc tu bay, van 1200 V SiC, 32 kHz/van (hieu dung 64 kHz), 1 cuon L = 150 uH")
LC, FC = 150e-6, 32e3
print("  Vpack  Ipack  gon   I_tu_vao_rms  I_tu_bay_rms")
for v in VPACKS:
    i = ipack(v); d = v / VBUS
    ifc = i * math.sqrt(2 * min(d, 1 - d))
    print(f"  {v:5.0f} {i:6.1f} {ripple_3l(v, LC, FC):6.1f} {icin_2l(v, i, 1):10.1f} {ifc:12.1f}")
w = worst(lambda v: ripple_3l(v, LC, FC)); print(f"  gon xau nhat {w[0]:.1f} A tai {w[1]} V")
ipk = IMAX + 880 / (16 * LC * FC) / 2
print(f"  dong dinh {ipk:.1f} A; nang luong tu {0.5*LC*ipk**2:.2f} J")

# ---------- ton hao ban dan (GIA DINH) ----------
print("\n== Ton hao ban dan uoc tinh (thong so GIA DINH, xem chu thich trong file) ==")
# Mo-dun Vincotech flowNPC 200 A (so tu BOM AC/DC, da doi chieu mot phan):
#   Vce(sat) 1,78 V o 200 A; Eon 7,3 + Eoff 8,2 mJ o 600 V / 200 A / 125 C; Rth(j-s) 0,35 K/W.
#   Mo hinh: Vce = 0,9 + 4,4 mOhm*I (GIA DINH: tach nguong/doc theo kinh nghiem), diode Vf = 1,0 + 4 mOhm*I (GIA DINH),
#   Err = 30 % (Eon+Eoff) (GIA DINH).
def igbt_v(i): return 0.9 + 4.4e-3 * i
def dio_v(i): return 1.0 + 4.0e-3 * i
def esw_npc(i, v): return (7.3e-3 + 8.2e-3) * 1.3 * (i / 200) * (v / 600)

def loss_B1(v, nph, f=16e3):
    """B1: mo-dun NPC cua AC/DC lam mot nhanh (2 linh kien noi tiep luon dan)."""
    i = ipack(v) / nph; d = v / VBUS
    # nhanh tren, chieu sac: P = T11+T13, O = D11+T13
    cond = d * 2 * igbt_v(i) * i + (1 - d) * (igbt_v(i) + dio_v(i)) * i
    sw = esw_npc(i, 440) * f
    hot = igbt_v(i) * i            # T13 dan 100 %
    return 2 * nph * (cond + sw), hot

# B2: mo-dun nua cau 1200 V thuong (IGBT ~300 A): GIA DINH Vce = 0,9 + 3,0 mOhm*I, Vf = 1,0 + 2,7 mOhm*I,
#     Eon+Eoff+Err = 60 mJ o 600 V / 300 A (GIA DINH, cap IGBT7 dien hinh, CHUA tra datasheet).
def loss_B2(v, f=16e3):
    i = ipack(v); d = v / VBUS
    cond = d * (0.9 + 3.0e-3 * i) * i + (1 - d) * (1.0 + 2.7e-3 * i) * i
    sw = 60e-3 * (i / 300) * (440 / 600) * f
    return 2 * (cond + sw)

# A: mo-dun SiC 1700 V nua cau cap 300 A: GIA DINH Rds(on) nong 13 mOhm, Eon+Eoff = 12 mJ o 900 V / 100 A (rat tho, CHUA tra).
def loss_A(v, f=20e3):
    i = ipack(v) / 3
    return 3 * (13e-3 * i * i + 12e-3 * (i / 100) * (VBUS / 900) * f)

# C: SiC 1200 V cap 300-400 A: GIA DINH Rds(on) nong 7 mOhm moi van (2 van noi tiep dan), Eon+Eoff = 6 mJ o 600 V / 150 A.
def loss_C(v, f=32e3):
    i = ipack(v)
    return 2 * 7e-3 * i * i + 2 * 6e-3 * (i / 150) * (440 / 600) * f

print("  Vpack  Ipack |  A(SiC1700)  B1(NPC x2)  B1(NPC x4)  B2(HB1200 IGBT)  C(SiC1200 FC)   [W]")
for v in VPACKS:
    i = ipack(v)
    b1a, h1 = loss_B1(v, 1); b1b, h2 = loss_B1(v, 2)
    print(f"  {v:5.0f} {i:6.1f} | {loss_A(v):9.0f} {b1a:11.0f} {b1b:11.0f} {loss_B2(v):13.0f} {loss_C(v):14.0f}")
for nph in (1, 2):
    _, hot = loss_B1(333, nph)
    print(f"  B1 voi {2*nph} mo-dun: van trong (dan 100 %) toa {hot:.0f} W -> chenh nhiet moi noi-tan nhiet {hot*0.35:.0f} K (Rth 0,35 K/W)")
