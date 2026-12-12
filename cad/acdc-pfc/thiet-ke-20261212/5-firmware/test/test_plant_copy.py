"""test_plant_copy.py - kiem ban sao mach luc (plant.py) cho ket qua TRUNG voi mo hinh goc 2-mo-phong/sim_afe.py.
Cach kiem: chay kich ban vong ho "vong-ho" cua ban goc (dieu che sin co dinh), roi cap dung chuoi he so dieu che do
cho plant.py va so tung mau dong dien. Khong can ma C."""
import math, os, sys
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "..", "2-mo-phong"))
import sim_afe
from plant import Plant

def main():
    p = dict(sim_afe.P0); p.update(sim_afe.SCEN["vong-ho"]); p["tend"] = 0.06
    rec, snaps, extra = sim_afe.run(p, verbose=False)
    OL = p["openloop"]; Tc = 1.0 / p["fsw"] / 2; w = 2 * math.pi * p["f"]
    pl = Plant(tdead=0.0, C1=1e3, C2=1e3, Rb=1e12)
    pl.v1 = pl.v2 = 550.0
    pa = pb = pc = 0.0
    nev = int(p["tend"] / pl.dt) // 64
    for e in range(nev):
        t = e * 64 * pl.dt
        ma, mb, mc = pa, pb, pc
        tt = w * (t + 1.5 * Tc) + OL[1]; A = OL[0] * 550.0
        xa = A * math.cos(tt); xb = A * math.cos(tt - 2.0943951); xc = A * math.cos(tt + 2.0943951)
        z = -0.5 * (max(xa, xb, xc) + min(xa, xb, xc))
        pa = (xa + z) / 550.0; pb = (xb + z) / 550.0; pc = (xc + z) / 550.0
        pl.half(ma, mb, mc, 0.0)
    mine = pl.get_rec(); n = min(len(mine), len(rec))
    worst = 0.0
    for col, name in ((1, "i1a"), (2, "i1b"), (3, "i1c"), (4, "i2a"), (5, "i2b"), (6, "i2c"), (7, "vpcc_a")):
        d = float(np.max(np.abs(mine[:n, col] - rec[:n, col]))); worst = max(worst, d)
        print("  %-7s lech lon nhat %.6f   (bien do %.1f)" % (name, d, float(np.max(np.abs(rec[:n, col])))))
    print("so mau so sanh: %d ; dinh dong ban goc %.3f A, ban sao %.3f A" % (n, extra["ipk"], pl.ipk))
    ok = worst < 1e-3
    print("KET QUA test_plant_copy:", "DAT" if ok else "KHONG DAT", "(lech lon nhat %.2e)" % worst)
    return 0 if ok else 1

if __name__ == "__main__":
    sys.exit(main())
