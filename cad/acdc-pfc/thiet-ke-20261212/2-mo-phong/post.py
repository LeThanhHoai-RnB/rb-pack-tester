"""post.py - ve do thi + lap bang ket qua tu ket-qua/*.npz, *.json va ngspice/*.txt.
Chay: <KiCad python> post.py   (sau khi da chay sim_afe.py cac kich ban va cac netlist ngspice)"""
import os, sys, json, math
import numpy as np
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(here, "..", "tools"))
from miniplot import plot, bars
K = here + "/ket-qua/"
def load(n): return np.load(K + n + ".npz")["rec"], json.load(open(K + n + ".json"))
def win(rec, a, b): m = (rec[:, 0] >= a) & (rec[:, 0] < b); return rec[m]
lines = []
P = lambda s="": lines.append(s)

# ---------------- kich ban chinh
rec, js = load("chinh"); t = rec[:, 0]
plot(K + "01-toan-canh.png", [
    dict(ylabel="Ap bus [V]", series=[(t, rec[:, 8] + rec[:, 9], "Vdc"), (t, rec[:, 8] * 2, "2 x V nua tren"), (t, rec[:, 9] * 2, "2 x V nua duoi")]),
    dict(ylabel="Dong luoi pha A [A]", series=[(t, rec[:, 4], "i2a")]),
    dict(ylabel="id [A] (+ = ra luoi)", series=[(t, rec[:, 11], "id do"), (t, rec[:, 13], "id dat")], xlabel="t [s]"),
], "Toan canh: nang bus 566->1100 V, tai +50 kW (0.30 s), dao chieu -50 kW (0.50 s), +12.5 kW (0.70 s) - co bu tai")
for (a, b, name, fn) in [(0.44, 0.48, "Chinh luu 50 kW", "02-chinh-luu-50kW.png"), (0.64, 0.68, "Tra luoi 50 kW", "03-tra-luoi-50kW.png")]:
    w = win(rec, a, b)
    plot(K + fn, [
        dict(ylabel="Ap PCC/4 [V], dong luoi [A]", series=[(w[:, 0], w[:, 7] / 4, "v_pcc,a / 4"), (w[:, 0], w[:, 4], "i2a (luoi)")]),
        dict(ylabel="Dong cuon L1 [A]", series=[(w[:, 0], w[:, 1], "i1a"), (w[:, 0], w[:, 2], "i1b"), (w[:, 0], w[:, 3], "i1c")]),
        dict(ylabel="Ap 2 nua bus [V]", series=[(w[:, 0], w[:, 8], "V nua tren"), (w[:, 0], w[:, 9], "V nua duoi")], xlabel="t [s]"),
    ], name + ": ap/dong luoi, dong cuon cam (co gon 16 kHz), ap hai nua bus")
w = win(rec, 0.4596, 0.4604)
plot(K + "04-gon-dong-zoom.png", [dict(ylabel="[A]", series=[(w[:, 0] * 1e3, w[:, 1], "i1a (phia bo bien doi)"), (w[:, 0] * 1e3, w[:, 4], "i2a (phia luoi)")], xlabel="t [ms]")],
     "Zoom gon dong tai dinh dong (chinh luu 50 kW): L1 chiu gon, sau LCL dong luoi sach", ph=420)
for r in js["results"]:
    h = np.array(r["harm"]) * 100
    bars(K + "05-pho-hai-%s.png" % r["name"].replace(" ", "-").replace(".", "_"), list(range(2, 51)), list(h), "Pho hai dong luoi - %s (THD = %.2f %%)" % (r["name"], r["THD50"]), "bac hai", "% cua thanh phan co ban")
# buoc tai: co / khong bu tai
rn, jn = load("khong-bu-tai")
a = win(rec, 0.28, 0.60); b = win(rn, 0.28, 0.90)
plot(K + "06-buoc-tai.png", [
    dict(ylabel="Vdc [V] - CO bu tai", series=[(a[:, 0], a[:, 8] + a[:, 9], "Vdc (0->+50 kW luc 0.30 s; +50->-50 kW luc 0.50 s)")], ylim=(950, 1250)),
    dict(ylabel="Vdc [V] - KHONG bu tai", series=[(b[:, 0], b[:, 8] + b[:, 9], "Vdc (0->+50 kW 0.30 s; ->0 0.50 s; ->-50 kW 0.60 s; ->+50 kW 0.80 s)")], ylim=(950, 1250)),
    dict(ylabel="i1a [A] - KHONG bu tai", series=[(b[:, 0], b[:, 1], "i1a")], xlabel="t [s]"),
], "Dap ung buoc tai cua ap bus: co bu tai (do dong DC) va khong bu tai")
w = win(rec, 0.0, 0.30)
plot(K + "07-nang-bus.png", [dict(ylabel="[V]", series=[(w[:, 0], w[:, 8] + w[:, 9], "Vdc"), (w[:, 0], w[:, 8], "V nua tren"), (w[:, 0], w[:, 9], "V nua duoi")]),
                             dict(ylabel="i1a [A]", series=[(w[:, 0], w[:, 1], "i1a")], xlabel="t [s]")], "Bat PWM va nang bus theo doc 2.67 kV/s (khong tai)")

def row(r):
    Pl = r["Pcond"] + r["Psw"] + r["Prd"] + r["Pcu"]
    return "| %s | %.1f | %.0f | %.2f | %.4f | %.1f | %.1f | %.1f | %.0f | %.0f | %.0f | %.0f | %.0f | %.2f | %.1f |" % (
        r["name"], r["Irms"], r["I1pk"], r["THD50"], r["PF"], r["vdc_avg"], r["vdc_pp"], r["np_pp"], r["vhalf_max"], r["Pcond"], r["Psw"], r["Prd"], r["Pcu"], 100 * Pl / abs(r["P"]), r["icap_rms"])
P("## Bang 1 - Ket qua xac lap (mo hinh chuyen mach Python)")
P()
P("| Kich ban | I luoi rms [A] | I L1 dinh [A] | THD dong (<=bac 50) [%] | PF | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | V nua bus max [V] | P dan [W] | P chuyen mach [W] | P Rd [W] | P dong day [W] | Tong 4 muc / P [%] | I gon tu bus rms / nua [A] |")
P("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|")
allr = {}
for n in ["chinh", "khong-bu-tai", "khong-bu-deadtime", "luoi-yeu", "luoi-thap-meo", "bien-ap-4", "bien-ap-6", "bien-ap-6-bo-L2", "bien-ap-6-thap-meo", "bien-ap-6-thap-meo-doc"]:
    r_, j_ = load(n); allr[n] = (r_, j_)
    for r in j_["results"]: P(row(r))
P()
P("## Bang 2 - Qua do (ca qua trinh)")
P()
P("| Kich ban | Vdc min sau khi len bus [V] | Vdc max [V] | I L1 dinh lon nhat [A] |")
P("|---|---|---|---|")
for n, (r_, j_) in allr.items():
    v = r_[:, 8] + r_[:, 9]; m = r_[:, 0] > 0.28
    P("| %s | %.0f | %.0f | %.0f |" % (n, v[m].min(), v[m].max(), j_["ipk_all"]))
P()
P("## Bang 3 - Dong qua tung van pha A o 50 kW (trung binh / hieu dung, A)")
P()
P("| Che do | " + " | ".join(js["results"][0]["dev"].keys()) + " |")
P("|---|---|---|---|---|")
for r in js["results"][:2]: P("| %s | " % r["name"] + " | ".join("%.1f / %.1f" % tuple(v) for v in r["dev"].values()) + " |")
P()

# ---------------- doi chieu ngspice vong ho
ro, jo = load("vong-ho")
d = np.loadtxt(here + "/ngspice/npc_vongho.txt"); tn = d[:, 0]; fsn = 1 / (tn[1] - tn[0])
def spec(x, fs):
    n = len(x); X = np.fft.rfft(x) / n * 2; return X, np.fft.rfftfreq(n, 1 / fs)
m = (tn >= 0.16) & (tn < 0.2 - 1e-9); x1n, x2n = -d[m, 1], -d[m, 3]   # ngspice do dong theo chieu nguoc (luoi -> bo bien doi)
wpy = win(ro, 0.16, 0.2); fsp = 1 / (wpy[1, 0] - wpy[0, 0]); L = int(round(0.04 * fsp)); x1p, x2p = wpy[:L, 1].astype(float), wpy[:L, 4].astype(float)
Xn2, fn = spec(x2n, fsn); Xp2, fp = spec(x2p, fsp); Xn1, _ = spec(x1n, fsn); Xp1, _ = spec(x1p, fsp)
def band(X, f, lo, hi): mm = (f >= lo) & (f <= hi); return math.sqrt(np.sum(np.abs(X[mm]) ** 2) / 2)
k = 2  # 50 Hz voi cua so 40 ms
P("## Bang 4 - Doi chieu cheo mo hinh Python voi ngspice (vong ho, M = 0.595, goc 2 do, bus co dinh)")
P()
P("| Dai luong | Python (tu viet) | ngspice | Lech |")
P("|---|---|---|---|")
def cmp(name, a, b, unit): P("| %s | %.3f %s | %.3f %s | %.1f %% |" % (name, a, unit, b, unit, 100 * (a - b) / b))
cmp("Dong luoi co ban (dinh)", abs(Xp2[k]), abs(Xn2[k]), "A")
cmp("Goc pha dong luoi co ban", math.degrees(np.angle(Xp2[k])), math.degrees(np.angle(Xn2[k])), "do")
cmp("Gon dong L1 dai 14-18 kHz (rms)", band(Xp1, fp, 14e3, 18e3), band(Xn1, fn, 14e3, 18e3), "A")
cmp("Gon dong L1 dai 30-34 kHz (rms)", band(Xp1, fp, 30e3, 34e3), band(Xn1, fn, 30e3, 34e3), "A")
cmp("Gon dong luoi dai 14-18 kHz (rms)", band(Xp2, fp, 14e3, 18e3), band(Xn2, fn, 14e3, 18e3), "A")
cmp("Hai bac thap 100 Hz-2.5 kHz (rms)", band(Xp2, fp, 75, 2500), band(Xn2, fn, 75, 2500), "A")
P()
plot(K + "08-doi-chieu-ngspice.png", [
    dict(ylabel="i1a [A]", series=[(tn[m], x1n, "ngspice"), (wpy[:L, 0], x1p, "Python")]),
    dict(ylabel="i2a [A]", series=[(tn[m], x2n, "ngspice"), (wpy[:L, 0], x2p, "Python")], xlabel="t [s]"),
], "Doi chieu cheo vong ho: mo hinh Python va ngspice (cung mach LCL + NPC ly tuong)")

# ---------------- soft start (ngspice)
s = np.loadtxt(here + "/ngspice/softstart_ac.txt")[::8]
plot(K + "09-softstart-ac.png", [
    dict(ylabel="Vbus [V]", series=[(s[:, 0], s[:, 1], "Vbus (K2 dong 0.02 s, K1 dong 1.0 s, K2 mo 1.2 s)")]),
    dict(ylabel="Dong luoi pha A [A]", series=[(s[:, 0], s[:, 3], "i luoi A")], xlabel="t [s]"),
], "Soft start AC (ngspice): nap 2 x 3000 uF qua 3 x 22 Ohm va diode cua cau NPC, roi dong contactor chinh")
s2 = np.loadtxt(here + "/ngspice/softstart_dc.txt")
plot(K + "10-softstart-dc-va-xa.png", [dict(ylabel="[V]", series=[(s2[:, 0], s2[:, 1], "Nap tu bus DC chung 1100 V qua 220 Ohm"), (s2[:, 0], s2[:, 3], "Xa qua 1 kOhm")], xlabel="t [s]")],
     "Soft start DC va xa tu (ngspice), C tuong duong 1500 uF", ph=420)
open(K + "bang-ket-qua.md", "w", encoding="utf-8").write("\n".join(lines))
print("\n".join(lines))
