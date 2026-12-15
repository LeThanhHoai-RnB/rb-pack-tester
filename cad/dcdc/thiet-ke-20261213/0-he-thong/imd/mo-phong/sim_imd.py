# -*- coding: utf-8 -*-
"""Mo phong nguyen ly do cua board giam sat cach dien Red-Blue (ban y tuong, 13/12/2026).

Mang noi: cuc P va N (Vp - Vn = Vb, bus cung), dien tro ro Rp, Rn va dien dung Cp, Cn xuong vo (PE).
Board: hai chuoi dien tro Rc tu P va tu N ve nut M; nut M duoc nguon do ep +Vm / -Vm so voi PE
(doi dau moi nua chu ky Th). Do dong tung chuoi ip, in (shunt o chan chuoi) va Vm.
  Vp = Vm + ip*Rc ; Vn = Vm + in*Rc ; Vb = Vp - Vn
  Can bang dong xuong vo o xac lap:  Vp*Gp + Vn*Gn = -(ip + in)
Hai nua chu ky cho hai phuong trinh -> giai Gp, Gn (khi Vb != 0). Khi Vb = 0 chi co tong Gp + Gn.
Chua xac lap thi ngoai suy ham mu 3 diem (Aitken) tren ba cua so trung binh.
Mo hinh nhieu la GIA DINH (khong do): gon dong pha dong pha 150 Hz + nhieu trang tren dong do.
Chi dung thu vien chuan cua Python.
"""
import math, random, sys

RC = 2.0e6      # moi chuoi ghep (ohm)
VM = 24.0       # bien do nguon do (V)
TH = 2.0        # nua chu ky (s)
DT = 1e-3       # buoc mo phong = chu ky lay mau (s)
INF = 50e6      # "khong ro" (ohm)

def aitken(a, b, c):
    d1, d2 = b - a, c - b
    den = d2 - d1
    if abs(den) < 1e-12 or abs(d2) < 1e-9 * max(1.0, abs(c)):
        return c, True
    est = c - d2 * d2 / den
    ratio = d2 / d1 if abs(d1) > 1e-12 else 0.0
    ok = 0.0 < ratio < 0.95          # ham mu tat dan hop le
    return (est if ok else c), ok

def run(rp, rn, ce, vb, rc_err=0.0, noise=True, bms=None, cycles=3, seed=1, vm=VM, th=TH, extrap=True):
    """Tra ve (Rp_do, Rn_do, Rtong_do, da_xac_lap) cua chu ky cuoi."""
    rnd = random.Random(seed)
    gp0, gn0 = 1.0 / rp, 1.0 / rn
    rcp, rcn = RC * (1 + rc_err), RC * (1 - rc_err)     # sai so thuc cua hai chuoi
    x = 0.0                                             # dien the diem giua mang so voi PE
    n = int(th / DT)
    w = n // 4                                          # 3 cua so trung binh, bo 1/4 dau
    res = None
    t = 0.0
    half = []
    for k in range(2 * cycles):
        v = vm if k % 2 == 0 else -vm
        acc = [[0.0, 0.0, 0.0] for _ in range(3)]       # [sum ip, sum in, dem]
        for i in range(n):
            gp, gn = gp0, gn0
            if bms:                                     # mach do cua BMS: dien tro rb dong luan phien P / N
                rb, tb = bms
                ph = int(t / tb) % 2
                if ph == 0: gp += 1.0 / rb
                else:       gn += 1.0 / rb
            vp, vn = x + vb / 2, x - vb / 2
            itot = vp * gp + vn * gn + (vp - v) / rcp + (vn - v) / rcn
            x -= itot / ce * DT
            ip, in_ = (vp - v) / rcp, (vn - v) / rcn
            if noise:
                rip = 20e-6 * math.sin(2 * math.pi * 150 * t)       # gon dong pha (gia dinh)
                ip += rip / 2 + rnd.gauss(0, 0.05e-6)
                in_ += rip / 2 + rnd.gauss(0, 0.05e-6)
            j = i // w - 1
            if 0 <= j < 3:
                acc[j][0] += ip; acc[j][1] += in_; acc[j][2] += 1
            t += DT
        m = [(a[0] / a[2], a[1] / a[2]) for a in acc]
        if extrap:
            ipf, ok1 = aitken(m[0][0], m[1][0], m[2][0])
            inf_, ok2 = aitken(m[0][1], m[1][1], m[2][1])
        else:                                           # khong ngoai suy: trung binh nua sau cua nua chu ky
            ipf, inf_, ok1, ok2 = (m[1][0] + m[2][0]) / 2, (m[1][1] + m[2][1]) / 2, True, True
        half.append((v, ipf, inf_, ok1 and ok2))
        if k % 2 == 1:
            (v1, ip1, in1, o1), (v2, ip2, in2, o2) = half[-2], half[-1]
            vp1, vn1 = v1 + ip1 * RC, v1 + in1 * RC     # board dung Rc danh dinh
            vp2, vn2 = v2 + ip2 * RC, v2 + in2 * RC
            s1, s2 = -(ip1 + in1), -(ip2 + in2)
            det = vp1 * vn2 - vp2 * vn1
            vbm = 0.5 * ((vp1 - vn1) + (vp2 - vn2))
            if abs(vbm) > 50.0 and abs(det) > 1e-6:
                gpm = (s1 * vn2 - s2 * vn1) / det
                gnm = (vp1 * s2 - vp2 * s1) / det
            else:                                       # bus khong dien: chi co tong
                gsum = (s1 - s2) / ((vp1 + vn1) / 2 - (vp2 + vn2) / 2)
                gpm = gnm = gsum / 2
            res = (gpm, gnm, o1 and o2)
    gpm, gnm, ok = res
    f = lambda g: (1.0 / g if g > 1.0 / 99e6 else 99e6)
    gs = gpm + gnm
    return f(gpm), f(gnm), f(gs), ok

def fmt(r):
    return ">20M" if r > 20e6 else ("%.0fk" % (r / 1e3) if r < 1e6 else "%.2fM" % (r / 1e6))

def par(a, b): return a * b / (a + b)

def table(title, cases, **kw):
    print("\n== " + title)
    print("%-22s %-7s %-5s | %-8s %-8s %-8s | %-8s %-7s" % ("Rp / Rn that", "Ce", "Vb", "Rp do", "Rn do", "R// do", "R// that", "sai %"))
    worst = 0.0
    for rp, rn, ce, vb in cases:
        a, b, c, ok = run(rp, rn, ce, vb, **kw)
        true = par(rp, rn)
        err = (c - true) / true * 100
        if true <= 1.0e6: worst = max(worst, abs(err))
        print("%-22s %-7s %-5.0f | %-8s %-8s %-8s | %-8s %+6.1f" % (fmt(rp) + " / " + fmt(rn), "%.1fu" % (ce * 1e6), vb, fmt(a), fmt(b), fmt(c), fmt(true), err))
    print("sai so lon nhat cua R// (cac dong co R// that <= 1 M): %.1f %%" % worst)

if __name__ == "__main__":
    faults = [(INF, INF), (1e6, 1e6), (200e3, 200e3), (100e3, INF), (INF, 100e3), (500e3, INF), (INF, 500e3), (50e3, INF), (10e3, INF), (2e6, INF)]
    for ce in (0.1e-6, 1e-6, 5e-6):
        table("Bus 880 V, Ce = %.1f uF, co nhieu, Rc lech 0" % (ce * 1e6), [(a, b, ce, 880.0) for a, b in faults])
    table("Bus 880 V, Ce = 5 uF, hai chuoi Rc lech +-0,1 %", [(a, b, 5e-6, 880.0) for a, b in faults], rc_err=1e-3)
    table("Bus 880 V, Ce = 5 uF, hai chuoi Rc lech +-1 %", [(a, b, 5e-6, 880.0) for a, b in faults], rc_err=1e-2)
    table("Bus KHONG dien (0 V), Ce = 1 uF", [(a, b, 1e-6, 0.0) for a, b in faults])
    print("\n#### Co mach do cua BMS chay song song (1 M dong luan phien P / N). R// that trong bang CHUA tinh 1 M cua BMS;")
    print("#### neu board do dung thi R// do = R// that song song 1 M (vd 100k -> 91k, 500k -> 333k, >20M -> ~1M).")
    for tb in (1.3, 0.5, 3.0):
        table("BMS doi moi %.1f s, Ce 1 uF, nua chu ky 2 s, CO ngoai suy" % tb, [(a, b, 1e-6, 880.0) for a, b in faults], bms=(1e6, tb))
        table("BMS doi moi %.1f s, Ce 1 uF, nua chu ky 2 s, KHONG ngoai suy" % tb, [(a, b, 1e-6, 880.0) for a, b in faults], bms=(1e6, tb), extrap=False)
        table("BMS doi moi %.1f s, Ce 1 uF, nua chu ky 10 s, KHONG ngoai suy" % tb, [(a, b, 1e-6, 880.0) for a, b in faults], bms=(1e6, tb), extrap=False, th=10.0)
    table("Bus 880 V, Ce = 5 uF, nguon do +-50 V", [(a, b, 5e-6, 880.0) for a, b in faults], vm=50.0)
    table("Bus 880 V, Ce = 5 uF, nua chu ky 5 s", [(a, b, 5e-6, 880.0) for a, b in faults], th=5.0)
