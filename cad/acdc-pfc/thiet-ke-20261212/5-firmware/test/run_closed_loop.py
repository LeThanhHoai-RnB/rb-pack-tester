"""run_closed_loop.py - KIEM CHUNG VONG KIN: ma C cua firmware (afe_host.dll) dieu khien mo hinh mach luc chuyen mach (plant.py),
tu INIT -> nap mem -> nang bus -> RUN -> buoc tai 50 kW -> dao chieu -50 kW -> 12.5 kW. So voi 2-mo-phong/ket-qua/bang-ket-qua.md.
Cach dung:  python run_closed_loop.py [ten kich ban ...]     (khong ten = chay het, moi kich ban vai phut)
Ket qua: in ra man hinh + ghi test/ket-qua/vong-kin.md"""
import math, os, sys, time
import numpy as np
from afe_host import Rig, Fw, metrics

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "ket-qua")

# moc thoi gian tinh tu luc mo-dun bao Ready
T1, T2, T3, TEND = 0.05, 0.25, 0.45, 0.59
WIN = [(0.17, 0.25, "chinh luu 50 kW"), (0.37, 0.45, "tra luoi 50 kW"), (0.53, 0.59, "chinh luu 12.5 kW")]

def load_std(t, ready):
    if not ready or t < T1: return 0.0
    return 50e3 if t < T2 else (-50e3 if t < T3 else 12.5e3)

TR6 = dict(Lg=480e-6, Rg=0.04)
# Bang tham chieu la MOT mo-dun, khong droop, bu tai khong loc -> cac kich ban so voi bang dat lai nhu vay.
# Kich ban "-chia-tai" chay voi mac dinh cua firmware (droop 17.6 V, loc bu tai 1 ms): bus xac lap lech theo tai la DUNG y do.
BASE = {"par.droop_v": 0.0, "par.ff_tau": 0.0, "par.ff_a": 0.05}       # ff_a 0.05 = gia tri cua sim_afe.py
SHARE = {"par.droop_v": 17.6, "par.ff_tau": 0.001, "par.ff_a": 0.01}   # = mac dinh cua firmware
SCEN = {
    # ten: (tham so mach luc, tuy chon, tham chieu bang-ket-qua.md: [(Irms, THD, PF) x 3], (Vmin, Vmax, Ipk))
    "chinh": (dict(), dict(), [(72.6, 0.64, 0.9998), (71.7, 0.71, 0.9998), (18.2, 3.43, 0.9961)], (1091, 1112, 137)),
    "bien-ap-6": (TR6, dict(), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "bien-ap-6-thap-meo": (dict(TR6, Vll=342.0, h5=0.03, h7=0.02), dict(), [(86.6, 1.41, 0.9988), (82.6, 0.70, 0.9992), (21.4, 3.01, 0.9968)], (1084, 1122, 182)),
    "bien-ap-6-thap-meo-doc": (dict(TR6, Vll=342.0, h5=0.03, h7=0.02), dict(p_slew=10e6), [(86.6, 1.40, 0.9988), (82.6, 0.66, 0.9992), (21.4, 2.91, 0.9969)], (1094, 1105, 127)),
    "luoi-yeu": (dict(Lg=300e-6), dict(), [(72.6, 0.57, 0.9997), (71.8, 0.54, 0.9997), None], (1089, 1117, 158)),
    # bien the cua rieng firmware (khong co trong bang tham chieu)
    "chinh-nhieu-2lsb": (dict(), dict(noise=2.0), [(72.6, 0.64, 0.9998), (71.7, 0.71, 0.9998), (18.2, 3.43, 0.9961)], (1091, 1112, 137)),
    "chinh-goc-2.5": (dict(), dict(set={"par.ang_adv": 2.5}), [(72.6, 0.64, 0.9998), (71.7, 0.71, 0.9998), (18.2, 3.43, 0.9961)], (1091, 1112, 137)),
    "bien-ap-6-thap-meo-ai-14": (dict(TR6, Vll=342.0, h5=0.03, h7=0.02), dict(set={"par.ai_k": 14.0, "par.ai_i_max": 30.0}), [(86.6, 1.41, 0.9988), (82.6, 0.70, 0.9992), (21.4, 3.01, 0.9968)], (1084, 1122, 182)),
    "chinh-chia-tai": (dict(), dict(set=SHARE), [(72.6, 0.64, 0.9998), (71.7, 0.71, 0.9998), (18.2, 3.43, 0.9961)], (1091, 1112, 137)),
    "bien-ap-6-chia-tai": (TR6, dict(set=SHARE), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "bien-ap-6-thap-meo-chia-tai": (dict(TR6, Vll=342.0, h5=0.03, h7=0.02), dict(set=SHARE), [(86.6, 1.41, 0.9988), (82.6, 0.70, 0.9992), (21.4, 3.01, 0.9968)], (1084, 1122, 182)),
    "bien-ap-6-thap-meo-doc-chia-tai": (dict(TR6, Vll=342.0, h5=0.03, h7=0.02), dict(p_slew=10e6, set=SHARE), [(86.6, 1.40, 0.9988), (82.6, 0.66, 0.9992), (21.4, 2.91, 0.9969)], (1094, 1105, 127)),
    # mat bu tai (yeu cau 10c): ff_load = 0, con lai la mac dinh firmware
    "mat-bu-tai": (TR6, dict(set=dict(SHARE, **{"par.ff_load": 0.0})), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "mat-bu-tai-doc-10": (TR6, dict(p_slew=10e6, set=dict(SHARE, **{"par.ff_load": 0.0})), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "mat-bu-tai-doc-2.5": (TR6, dict(p_slew=2.5e6, set=dict(SHARE, **{"par.ff_load": 0.0})), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "mat-bu-tai-doc-1": (TR6, dict(p_slew=1e6, set=dict(SHARE, **{"par.ff_load": 0.0})), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "mat-bu-tai-doc-2.5-khong-droop": (TR6, dict(p_slew=2.5e6, set=dict(SHARE, **{"par.ff_load": 0.0, "par.droop_v": 0.0})), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "mat-bu-tai-doc-1-khong-droop": (TR6, dict(p_slew=1e6, set=dict(SHARE, **{"par.ff_load": 0.0, "par.droop_v": 0.0})), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "mat-bu-tai-doc-2.5-nua-480": (TR6, dict(p_slew=2.5e6, set=dict(SHARE, **{"par.ff_load": 0.0, "par.vhalf_ov": 480.0})), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
    "bien-ap-6-goc-2.5": (TR6, dict(set={"par.ang_adv": 2.5}), [(73.5, 0.46, 0.9997), (71.0, 0.44, 0.9997), (18.2, 2.54, 0.9966)], (1086, 1120, 164)),
}


def run_scen(name, verbose=True):
    pk, opt, ref, ref_tr = SCEN[name]
    t0 = time.time()
    r = Rig(plant_kw=dict(pk, C_ext=100e-6), noise_lsb=opt.get("noise", 0.0))
    for k, v in dict(BASE, **opt.get("set", {})).items(): r.fw.set(k, v)
    r.p_slew = opt.get("p_slew", 0.0); r.load = load_std
    mx = dict(jump=0.0)
    def hook(rig):
        if rig.t_run is not None:
            j = abs(rig.fw.get("pll.jump_rad"))
            if j > mx["jump"]: mx["jump"] = j
    r.on_sample = hook
    if r.boot() is None: return dict(name=name, err="khong ra khoi INIT: %s" % r.fw.fault_names())
    r.cmd["Run"] = 1
    pl = r.run(TEND, max_s=8.0, verbose=verbose)
    res = dict(name=name, events=list(r.events), trace=list(r.trace), faults=r.fw.fault_names(), warn=int(r.fw.get("prot.warn")),
               state=r.state(), wall=time.time() - t0, rows=[], ref=ref, ref_tr=ref_tr)
    if pl is None or r.t_run is None:
        res["err"] = "khong toi RUN/Ready: %s %s" % (r.state(), res["faults"]); return res
    rec = pl.get_rec(); t = rec[:, 0]; tr = r.t_run
    for (a, b, lab), rf in zip(WIN, ref):
        if t[-1] < tr + b - 1e-4: res["rows"].append((lab, None, rf)); continue
        res["rows"].append((lab, metrics(rec, tr + a, tr + b, f=pk.get("f", 50.0)), rf))
    m = t >= tr                                      # qua do: tu luc Ready (bus da len) toi het
    vdc = rec[m, 8] + rec[m, 9]
    res["tr"] = (float(vdc.min()), float(vdc.max()), float(np.abs(rec[m, 1:4]).max()), float(np.abs(rec[:, 1:4]).max()),
                 float(max(rec[:, 8].max(), rec[:, 9].max())), float(np.abs(rec[m, 8] - rec[m, 9]).max()))
    lg = np.array(r.mslog, dtype=float); lg = lg[lg[:, 1] >= tr]
    res["isl"] = (float(np.abs(lg[:, 9]).max()), mx["jump"] * 57.2958, float(lg[:, 4].min()), float(lg[:, 4].max()), float(np.abs(lg[:, 7]).max()))
    # nang bus: thoi gian tu bat xung toi Ready, dinh dong luc bat xung
    m0 = t < tr
    res["ramp"] = (tr - float(t[0]), float(np.abs(rec[m0, 1:4]).max()) if m0.any() else 0.0, float((rec[m0, 8] + rec[m0, 9]).max()) if m0.any() else 0.0)
    return res


def fmt(res):
    L = ["### Kich ban `%s`" % res["name"], ""]
    if "err" in res:
        L += ["**KHONG CHAY DUOC:** %s" % res["err"], ""] + ["- t = %d ms: %s" % e for e in res.get("events", [])]
        return "\n".join(L)
    L += ["Trinh tu (ms): " + " -> ".join("%s@%d" % (s, t) for t, s in res["trace"]), ""]
    L += ["- t = %d ms: %s" % e for e in res["events"]]
    L += ["- ket thuc: trang thai %s, loi %s, canh bao 0x%X, thoi gian chay %.0f s" % (res["state"], res["faults"] or "khong", res["warn"], res["wall"]), ""]
    L += ["| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |", "|---|---|---|---|---|---|---|---|---|"]
    for lab, m, rf in res["rows"]:
        if m is None: L.append("| %s | (khong toi duoc cua so do) | | | | | | | |" % lab); continue
        r = rf or (float("nan"),) * 3
        L.append("| %s | %.1f / %.1f | %.2f / %.2f | %.4f / %.4f | %.0f | %.1f | %.1f | %.1f | %.1f |" % (
            lab, m["Irms"], r[0], m["THD50"], r[1], m["PF"], r[2], m["I1pk"], m["vdc_avg"], m["vdc_pp"], m["np_pp"], m["np_avg"]))
    a = res["tr"]; b = res["ref_tr"]; c = res["ramp"]
    L += ["", "Qua do tu luc co tai: Vdc %.0f .. %.0f V (bang tham chieu bus 1100 V doi xuong 880 V: %d .. %d), dong L1 dinh %.0f A (tham chieu %d); nua bus lon nhat %.0f V; lech diem giua lon nhat %.0f V." % (
        a[0], a[1], b[0] - 220, b[1] - 220, a[2], b[2], a[4], a[5]),
          "Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat %.1f Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat %.1f do (nguong 20 do giu 2 ms), f do duoc %.2f .. %.2f Hz, |iq| chong dao lon nhat %.1f A." % res["isl"],
          "Nang bus: %.0f ms tu luc bat xung toi Ready, dong dinh %.0f A, bus cao nhat %.0f V." % (c[0] * 1e3, c[1], c[2]), ""]
    return "\n".join(L)


def main():
    names = [a for a in sys.argv[1:] if not a.startswith("-")] or list(SCEN)
    os.makedirs(OUT, exist_ok=True)
    out = []
    for n in names:
        print("=== %s ===" % n, flush=True)
        res = run_scen(n, verbose="-q" not in sys.argv)
        s = fmt(res); print(s, flush=True); out.append(s)
        with open(os.path.join(OUT, "vong-kin-%s.md" % n), "w", encoding="utf-8") as f: f.write(s + "\n")
    return 0

if __name__ == "__main__":
    sys.exit(main())
