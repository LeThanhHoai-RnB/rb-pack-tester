# -*- coding: utf-8 -*-
"""Buoc 2: thuat toan do cach dien chiu duoc mach do cua BMS chay song song (13/12/2026).

Khac sim_imd.py:
  - Tong do dan G = Gp + Gn lay tu HIEU hai nua chu ky:  G = -(s1 - s2) / (c1 - c2),
    s = ip + in, c = (Vp + Vn) / 2. Khong can ap bus, khong phu thuoc do lech hai cuc.
  - Tach cuc tu can bang mot chieu ca chu ky:  c*G + (Vb/2)*(Gp - Gn) = -s.
  - Che do NHANH (nua chu ky 2,0 / 2,6 s xen ke, ngoai suy ham mu) va che do CHAM
    (9,0 / 11,5 s xen ke, trung binh cua so Hann 80 % cuoi). Chu ky xen ke de khong co
    nhieu ngoai nao dong bo mai voi board.
  - Phat hien nhieu: cac trung binh khoi 100 ms trong mot nua chu ky khong don dieu -> chuyen CHAM.
  - Ket qua chi "TIN" khi hai chu ky lien tiep khop nhau (10 % nhanh, 15 % cham); khong thi "KHONG TIN".
  - Duong NHANH THO: min(|Vp|, |Vn|) / Vb < 8 % lien tuc 2 s -> bao loi mot cuc ngay.
Mo hinh BMS la GIA DINH: dien tro rb dong luan phien vao P / N ("alt") hoac P / ho / N / ho ("gap").
Nhieu la gia dinh nhu sim_imd.py. Chi dung thu vien chuan.
"""
import math, random, sys

RC, VM, DT, INF = 2.0e6, 24.0, 2e-3, 50e6
FAST = (2.0, 2.6); SLOW = (12.0, 15.0)
MIN_STEPS = 8          # che do CHAM: moi nua chu ky phai chua >= 8 buoc nhay ngoai (>= 2 chu ky BMS day du)
STALE = 45.0           # qua 45 s khong co ket qua tin duoc -> KHONG TIN
BLK = int(0.1 / DT)

def aitken(a, b, c):
    d1, d2 = b - a, c - b
    den = d2 - d1
    if abs(den) < 1e-15 or abs(d2) < 2e-9: return c
    r = d2 / d1 if abs(d1) > 1e-15 else 0.0
    return c - d2 * d2 / den if 0.0 < r < 0.95 else c

def steps(blocks, sgn, floor=0.3e-6):
    """Dem so buoc nhay NGOAI trong day trung binh khoi 100 ms (cho khong giong ham mu tat dan)."""
    e = [blocks[i + 1] - blocks[i] for i in range(len(blocks) - 1)]
    if not e or max(abs(x) for x in e) < floor: return 0
    n, last = 0, -9
    for i in range(len(e)):
        bad = (e[i] * sgn < -floor) or (i > 0 and abs(e[i]) > 1.5 * abs(e[i - 1]) + floor)   # sai chieu, hoac lon dan
        if bad and i - last > 2: n += 1; last = i
    return n

class Net:
    def __init__(s, rp, rn, ce, vb, bms, seed=1, rc_err=0.0):
        s.gp0, s.gn0, s.ce, s.vb, s.bms = 1.0 / rp, 1.0 / rn, ce, vb, bms
        s.rcp, s.rcn = RC * (1 + rc_err), RC * (1 - rc_err)
        s.x, s.t, s.rnd = 0.0, 0.0, random.Random(seed)
    def step(s, v):
        gp, gn = s.gp0, s.gn0
        if s.bms:
            kind, rb, tb = s.bms
            ph = int(s.t / tb) % (2 if kind == "alt" else 4)
            if ph == 0: gp += 1.0 / rb
            elif (kind == "alt" and ph == 1) or (kind == "gap" and ph == 2): gn += 1.0 / rb
        vp, vn = s.x + s.vb / 2, s.x - s.vb / 2
        s.x -= (vp * gp + vn * gn + (vp - v) / s.rcp + (vn - v) / s.rcn) / s.ce * DT
        rip = 20e-6 * math.sin(2 * math.pi * 150 * s.t)
        ip = (vp - v) / s.rcp + rip / 2 + s.rnd.gauss(0, 0.05e-6)
        in_ = (vn - v) / s.rcn + rip / 2 + s.rnd.gauss(0, 0.05e-6)
        s.t += DT
        return ip, in_

def half(net, v, th, slow, fast_path):
    """Chay mot nua chu ky. Tra ve (s, c, d, co_nhieu)."""
    n = int(th / DT)
    S, C, D = [], [], []
    for i in range(n):
        ip, in_ = net.step(v)
        vp, vn = v + ip * RC, v + in_ * RC                    # board dung Rc danh dinh
        S.append(ip + in_); C.append((vp + vn) / 2); D.append(vp - vn)
        fast_path(net.t, vp, vn)
    k0 = int(0.1 / DT)
    blocks = [sum(S[k:k + BLK]) / BLK for k in range(k0, n - BLK + 1, BLK)]
    dis = steps(blocks, 1.0 if v > 0 else -1.0)
    if slow:
        a = n // 5; m = n - a
        w = [0.5 - 0.5 * math.cos(2 * math.pi * (k + 0.5) / m) for k in range(m)]
        sw = sum(w)
        f = lambda X: sum(X[a + k] * w[k] for k in range(m)) / sw
        return f(S), f(C), f(D), dis
    q = n // 4
    g = lambda X, j: sum(X[q * (j + 1):q * (j + 2)]) / q
    return (aitken(g(S, 0), g(S, 1), g(S, 2)), aitken(g(C, 0), g(C, 1), g(C, 2)), sum(D[q:]) / (n - q), dis)

def run(rp, rn, ce, vb, bms, t_end=240.0, seed=1):
    net = Net(rp, rn, ce, vb, bms, seed)
    st = {"low_since": None, "fast_trip": None}
    def fast_path(t, vp, vn):
        d = abs(vp - vn)
        if d < 200.0: return
        r = min(abs(vp), abs(vn)) / d
        if r < 0.08:
            if st["low_since"] is None: st["low_since"] = t
            elif t - st["low_since"] >= 2.0 and st["fast_trip"] is None: st["fast_trip"] = t
        else: st["low_since"] = None
    slow, k, prev, sparse = False, 0, None, 0
    out = {"status": "CHUA CO", "r": None, "rp": None, "rn": None, "t_valid": None, "mode": "NHANH"}
    t_last, hist, cleans = 0.0, [], []
    while net.t < t_end:
        ths = SLOW if slow else FAST
        th = ths[k % 2]; k += 1
        s1, c1, d1, n1 = half(net, +VM, th, slow, fast_path)
        s2, c2, d2, n2 = half(net, -VM, th, slow, fast_path)
        dc = c1 - c2
        g = -(s1 - s2) / dc if abs(dc) > 1e-3 else 1.0 / 100.0
        plaus = (g > -5e-8) and (0.0 < dc <= 2.1 * VM)        # do dan khong am; buoc dien ap dung co cua nguon do
        g = max(g, 1e-9)
        vbm = (d1 + d2) / 2
        gp = gn = None
        if vbm > 50.0 and not slow:
            gd = (-(s1 + s2) / 2 - (c1 + c2) / 2 * g) / (vbm / 2)
            gp, gn = max((g + gd) / 2, 1e-9), max((g - gd) / 2, 1e-9)
        hist.append((n1 + n2, 2 * th)); hist = hist[-3:]
        nst = sum(h[0] for h in hist); interval = (sum(h[1] for h in hist) / nst) if nst else 1e9
        ok = False
        if not slow:
            if n1 + n2 == 0 and plaus:                        # chu ky sach: mang dung yen
                tol = 0.5 + 0.08 * abs(dc)                    # V: lap lai cua dien the tung nua chu ky
                cleans = [q for q in cleans if net.t - q[0] <= STALE]
                for (tq, q1, q2, gq) in cleans:
                    if abs(c1 - q1) <= tol and abs(c2 - q2) <= tol and abs(g - gq) <= 0.10 * max(g, gq): ok = True
                cleans.append((net.t, c1, c2, g)); cleans = cleans[-6:]
            elif interval < 2.5 and sum(1 for h in hist if h[0] >= 2) >= 2:   # nhieu day o >= 2 trong 3 chu ky gan nhat: sang che do CHAM
                slow, prev, k, sparse, cleans = True, None, 0, 0, []; out["mode"] = "CHAM"
        else:
            if n1 >= MIN_STEPS and n2 >= MIN_STEPS and plaus:
                if prev is not None and abs(g - prev) <= 0.15 * max(g, prev): ok = True
                prev, sparse = g, 0
            else:
                prev = None; sparse += 1
                if sparse >= 2: slow, k = False, 0; out["mode"] = "NHANH"
        if ok:
            out.update(status="TIN", r=1.0 / g, rp=(1.0 / gp if gp else None), rn=(1.0 / gn if gn else None))
            if out["t_valid"] is None: out["t_valid"] = net.t
            t_last = net.t
        elif net.t - t_last > STALE:
            out.update(status="KHONG TIN")
    out["fast_trip"] = st["fast_trip"]
    return out

def par(a, b): return a * b / (a + b)
def fmt(r):
    if r is None: return "-"
    return ">20M" if r > 20e6 else ("%.0fk" % (r / 1e3) if r < 1e6 else "%.2fM" % (r / 1e6))

FAULTS = [(INF, INF), (1e6, 1e6), (200e3, 200e3), (100e3, INF), (INF, 100e3), (500e3, INF), (50e3, INF), (INF, 50e3), (10e3, INF), (300e3, INF)]

def table(title, ce, vb, bms):
    print("\n== " + title)
    print("%-16s | %-9s %-7s %-7s %-7s %-6s %-7s | %-8s %-8s %s" % ("Rp / Rn that", "trang thai", "R// do", "Rp do", "Rn do", "che do", "t tin s", "R// that", "do/that", "nhanh tho s"))
    worst, untrust, unsafe = 0.0, 0, 0
    for rp, rn in FAULTS:
        o = run(rp, rn, ce, vb, bms)
        true = par(rp, rn)
        ratio = (o["r"] / true) if (o["status"] == "TIN" and o["r"]) else None
        if o["status"] != "TIN": untrust += 1
        if ratio is not None and true <= 1.0e6:
            worst = max(worst, ratio)
            if ratio > 1.15: unsafe += 1
        print("%-16s | %-9s %-7s %-7s %-7s %-6s %-7s | %-8s %-8s %s" % (
            fmt(rp) + " / " + fmt(rn), o["status"], fmt(o["r"]), fmt(o["rp"]), fmt(o["rn"]), o["mode"],
            ("%.0f" % o["t_valid"]) if o["t_valid"] else "-", fmt(true),
            ("%.2f" % ratio) if ratio is not None else "-",
            ("%.1f" % o["fast_trip"]) if o["fast_trip"] else "-"))
    print("-> do/that lon nhat (R// that <= 1 M, trang thai TIN): %.2f ; so truong hop BAO TOT HON THAT > 15 %%: %d ; so truong hop KHONG TIN: %d / %d" % (worst, unsafe, untrust, len(FAULTS)))
    return unsafe, untrust

if __name__ == "__main__":
    tot_u, tot_n, ncase = 0, 0, 0
    def acc(r):
        global tot_u, tot_n, ncase
        tot_u += r[0]; tot_n += r[1]; ncase += len(FAULTS)
    acc(table("KHONG co BMS, bus 880 V, Ce 1 uF", 1e-6, 880.0, None))
    acc(table("KHONG co BMS, bus 880 V, Ce 5 uF", 5e-6, 880.0, None))
    acc(table("KHONG co BMS, bus 0 V, Ce 1 uF", 1e-6, 0.0, None))
    for kind in ("alt", "gap"):
        for tb in (0.3, 0.5, 1.3, 2.0, 3.0, 5.0, 10.0):
            for ce in (1e-6, 5e-6):
                acc(table("BMS '%s' 1 M, doi moi %.1f s, bus 880 V, Ce %.0f uF" % (kind, tb, ce * 1e6), ce, 880.0, (kind, 1e6, tb)))
    print("\n#### TONG: %d truong hop; BAO TOT HON THAT > 15 %%: %d; KHONG TIN: %d" % (ncase, tot_u, tot_n))
