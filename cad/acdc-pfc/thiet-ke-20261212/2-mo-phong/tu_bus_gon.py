"""tu_bus_gon.py - trich dong gon qua tu bus o bus 880 V tu mo hinh sim_afe.py (bien ap uk 6 %, bo L2), tach theo tan so.
ic1 = dong vao nua bus tren (cot 14 cua rec, lay mau 512 kHz = 32 mau / chu ky dong cat, ti so nguyen nen hai dong cat khong gap vao vung tan so thap).
Moi nua bus co 6 chuoi tu song song -> dong moi tu = dong nua bus / 6."""
import sys, os, json, math, numpy as np
from multiprocessing import Pool
import sim_afe as S
def one(vll):
    p = dict(S.P0); p.update(S.SCEN["bien-ap-6-thap-meo-doc" if vll < 380 else "bien-ap-6"])
    p.update(Vdc_ref=880.0, L2=1e-9, R2=0.0, Vll=vll, p_slew=10e6, tend=0.70, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3)],
             marks=[(0.42, 0.50, "nap pack 50 kW"), (0.62, 0.70, "tra luoi 50 kW")])
    rec, snaps, extra = S.run(p, verbose=False)
    t = rec[:, 0].astype(float); ic = rec[:, 14].astype(float); fs = 1.0 / (t[1] - t[0]); out = []
    for (a, b, nm) in p["marks"]:
        m = (t >= a) & (t < b); x = ic[m]; n = len(x); x = x - x.mean()
        X = np.fft.rfft(x) / n * math.sqrt(2.0); X[0] = 0; f = np.fft.rfftfreq(n, 1 / fs); P = np.abs(X) ** 2
        band = lambda lo, hi: float(math.sqrt(P[(f >= lo) & (f < hi)].sum()))
        tot_exact = math.sqrt((snaps[b][4] - snaps[a][4]) / (b - a))
        lines = {int(k): band(k - 6, k + 7) for k in (50, 100, 150, 300, 450)}
        out.append(dict(vll=vll, che_do=nm, tong_lay_mau=band(1, fs), tong_tich_phan=tot_exact, lf=band(1, 2000), mf=band(2000, 12000),
                        f16k=band(12000, 24000), f32k=band(24000, 40000), tren40k=band(40000, fs), vach=lines))
    return out
if __name__ == "__main__":
    with Pool(2) as pool: res = sum(pool.map(one, [400.0, 342.0]), [])
    here = os.path.dirname(os.path.abspath(__file__)); json.dump(res, open(here + "/ket-qua/tu-bus-gon-880.json", "w"), indent=1)
    for r in res:
        print("%3.0f V %-16s nua bus: tong %.1f A (tich phan %.1f) | <2 kHz %.1f | 2-12 kHz %.1f | ~16 kHz %.1f | ~32 kHz %.1f | >40 kHz %.1f | vach 50/100/150/300/450 Hz: %s"
              % (r["vll"], r["che_do"], r["tong_lay_mau"], r["tong_tich_phan"], r["lf"], r["mf"], r["f16k"], r["f32k"], r["tren40k"], " ".join("%.1f" % r["vach"][k] for k in (50, 100, 150, 300, 450))))
