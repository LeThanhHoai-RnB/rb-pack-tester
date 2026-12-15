# -*- coding: utf-8 -*-
"""Buoc 2 - cac phep tinh tay cho phuong an B, 150 A (so dua vao 02-thong-so-va-tinh-toan.md)."""
import math
f, L = 16e3, 230e-6
print("== Do rong xung va xung hep nhat (Tsw = 62,5 us) ==")
for vb, vp in ((920, 50), (880, 50), (840, 800), (880, 800), (823, 800)):
    d = vp / vb
    print(f"  bus {vb} V, pack {vp} V: d = {d:.3f}; xung hep nhat {min(d, 1-d)/f*1e6:.1f} us")
print("== Cuon cam 230 uH ==")
for vb in (840, 880, 920, 950):
    dI = (vb / 2) / (4 * L * f)
    print(f"  bus {vb} V: gon xau nhat {dI:.1f} A dinh-dinh (d = 0,5; khi do Ipack <= {50e3/(vb/2):.0f} A)")
dI150 = max((vb/2) * d * (1 - d) / (L * f) for vb in (920,) for d in [x / 1000 for x in range(55, 400)] if d * vb <= 50e3 / 150)
print(f"  gon xau nhat khi dang 150 A (pack <= 333 V, bus 920 V): {dI150:.1f} A -> dinh {150 + dI150/2:.1f} A")
print(f"  nang luong o 166 A: {0.5*L*166**2:.2f} J; o 200 A: {0.5*L*200**2:.2f} J")
# uoc tu: B dinh 1,0 T o 200 A, J = 4 A/mm2, he so lap day 0,4
N = 30; Ac = L * 200 / (N * 1.0); Acu = 150 / 4.0
print(f"  uoc so bo: N = {N}, tiet dien loi {Ac*1e4:.1f} cm2, day {Acu:.0f} mm2, cua so {N*Acu/0.4/100:.0f} cm2, tich dien tich {Ac*1e4*N*Acu/0.4/100:.0f} cm4")
Rdc = 0.0175e-6 * (N * 0.25) / (Acu * 1e-6) * 1.3
print(f"  dien tro day (nong) ~{Rdc*1e3:.1f} mOhm -> ton hao dong ~{Rdc*150**2:.0f} W moi cuon o 150 A")
print("== Tu vao rieng (moi nua 300 uF) va nap mem phia bus ==")
Cs = 150e-6
for R in (47, 100, 220):
    tau = R * Cs
    print(f"  R nap {R} Ohm: tau {tau*1e3:.1f} ms; dong dinh {976/R:.1f} A (bus 976 V); toi chenh 20 V sau {tau*math.log(880/20)*1e3:.0f} ms; nang luong tren R {0.5*Cs*880**2:.0f} J (880 V) / {0.5*Cs*976**2:.0f} J (976 V)")
print("== Xa tu ==")
for R in (1e3, 2e3, 4.7e3):
    tau = R * Cs
    print(f"  R xa {R/1e3:.1f} k: tau {tau:.2f} s; duoi 60 V sau {tau*math.log(976/60):.2f} s (tu 976 V); cong suat dinh {976**2/R:.0f} W; nang luong {0.5*Cs*976**2 + 0.5*50e-6*800**2:.0f} J (gom tu ra)")
Rb = 100e3
print(f"  dien tro can bang {Rb/1e3:.0f} k moi nua: {440**2/Rb:.2f} W (488 V: {488**2/Rb:.2f} W); xa thu dong tau {Rb*300e-6:.0f} s -> duoi 60 V sau {Rb*300e-6*math.log(880/60):.0f} s")
print("== Tu ra 100 uF moi nua ==")
print(f"  cong huong LA-Co1: {1/(2*math.pi*math.sqrt(L*100e-6)):.0f} Hz; dong gon tu ra {31.3/(2*math.sqrt(3)):.1f} A rms; dien dung nhin tu coc pack {50} uF; nang luong o 800 V {0.5*50e-6*800**2:.0f} J")
print("== Cong huong tu film rieng <-> gian tu AC/DC qua cap bus ==")
for nm in (1, 4):
    Ceq = 1 / (1 / 150e-6 + 1 / (nm * 1.5e-3))
    for Lc in (0.3e-6, 1e-6, 3e-6, 10e-6, 20e-6):
        f0 = 1 / (2 * math.pi * math.sqrt(Lc * Ceq)); Z0 = math.sqrt(Lc / Ceq)
        print(f"  {nm} mo-dun AC/DC, Lc {Lc*1e6:4.1f} uH: f0 = {f0/1e3:5.1f} kHz, Z0 = {Z0*1e3:5.0f} mOhm; khuech dai tai 16 kHz x{abs(1/(1-(16e3/f0)**2)):.2f}, tai 32 kHz x{abs(1/(1-(32e3/f0)**2)):.2f}")
print("== Cau chi ==")
for name, I in (("pack", 150.0), ("bus", 50e3 / 0.97 / 840)):
    print(f"  phia {name}: dong lam viec {I:.0f} A -> In >= I/(0,85 x 0,8) = {I/0.85/0.8:.0f} A (he so nhiet 0,85 va tai lien tuc 0,8 la GIA DINH thong le, chua tra duong cong hang)")
print("== Toc do tang ap bus khi DC/DC dang xa ma AC/DC ngung nhan ==")
for nm in (1, 4):
    C = nm * 1.5e-3 + 150e-6
    print(f"  {nm} gian tu, xa 50 kW: {50e3/880/C/1e3:.0f} V/ms; tu 920 len 960 V mat {40/(50e3/880/C)*1e3:.2f} ms")
