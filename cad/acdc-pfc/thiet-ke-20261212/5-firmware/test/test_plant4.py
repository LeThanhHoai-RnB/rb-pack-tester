"""test_plant4.py - kiem plant4.half4: (1) Lc = Rc = 0 phai trung Plant.half tung mo-dun;
(2) 1 mo-dun voi Lc chung phai trung Plant.half co Lg = Ls + Lc (cung mot mach)."""
import math, sys
import numpy as np
from plant import Plant
from plant4 import PlantC, half4

def drive(k, m):
    th = 2 * math.pi * 50 * k / 32000.0 + 0.3 * m
    a = 0.55 + 0.1 * m
    return a * math.cos(th), a * math.cos(th - 2.0943951), a * math.cos(th + 2.0943951)

def main():
    ok = True
    # (1)
    kw = [dict(Lg=480e-6, Rg=0.04), dict(Lg=240e-6, Rg=0.02, h5=0.0), dict(Lg=480e-6, Rg=0.04), dict(Lg=100e-6, Rg=0.01)]
    A = [Plant(**k) for k in kw]; Bp = [PlantC(**k) for k in kw]
    for p in A + Bp: p.start(0.0, 1100.0, th0=0.2)
    for k in range(400):
        args = [drive(k, m) + (20e3 * (m - 1), True, False) for m in range(4)]
        for m in range(4): A[m].half(*args[m][:3], args[m][3], k3=True, k5=False)
        half4(Bp, args, 0.0, 0.0)
    d = max(float(np.abs(a.get_rec() - b.get_rec()).max()) for a, b in zip(A, Bp))
    print("(1) Lc = 0: lech lon nhat giua half4 va Plant.half tren %d mau x 4 mo-dun = %.3g" % (len(A[0].get_rec()), d)); ok &= d < 1e-3
    # (2)
    a = Plant(Lg=480e-6, Rg=0.04); b = PlantC(Lg=300e-6, Rg=0.03)
    for p in (a, b): p.start(0.0, 1100.0, th0=0.2)
    for k in range(400):
        ar = drive(k, 0) + (30e3, True, False)
        a.half(*ar[:3], ar[3], k3=True, k5=False); half4([b], [ar], 180e-6, 0.01)
    ra, rb = a.get_rec(), b.get_rec()
    d = float(np.abs(ra[:, 1:7] - rb[:, 1:7]).max()); dv = float(np.abs(ra[:, 8:10] - rb[:, 8:10]).max())
    print("(2) 1 mo-dun, Ls 300 uH + Lc 180 uH so voi Lg 480 uH: lech dong lon nhat %.3g A (dinh %.0f A), lech ap bus %.3g V" % (d, np.abs(ra[:, 1:4]).max(), dv)); ok &= d < 0.05
    print("== test_plant4: %s" % ("DAT" if ok else "KHONG DAT")); return 0 if ok else 1

if __name__ == "__main__":
    sys.exit(main())
