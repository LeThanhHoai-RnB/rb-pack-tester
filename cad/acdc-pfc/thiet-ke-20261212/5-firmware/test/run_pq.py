"""run_pq.py - KIEM CHUNG VONG KIN ung dung P/Q (PCS): ma C cua firmware dieu khien mo hinh mach luc chuyen mach (plant.py).
Phia DC: nguon giu bus (tang DC/DC hoac pin) = nguon ap V_SRC noi tiep R_SRC, co gioi han dong; noi vao luc mo-dun bao Ready.
Lenh P, Q gui bang ban tin PQCmd moi 100 ms nhu bo dieu khien tram.
Cach dung:  python run_pq.py [ten kich ban ...] [-q]      Ket qua: test/ket-qua/pq-<ten>.md"""
import math, os, sys, time
import numpy as np
from afe_host import Rig, metrics

HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "ket-qua")
V_SRC, R_SRC = 1100.0, 0.5
# (thoi diem [s] ke tu Ready, P [kW] duong = sac, Q [kvar] duong = phat ra luoi)
STEPS = [(0.0, 0.0, 0.0), (0.1, 50.0, 0.0), (0.4, -50.0, 0.0), (0.8, -40.0, 30.0), (1.1, 0.0, -30.0), (1.4, 50.0, 30.0)]
WIN = [(0.32, 0.40), (0.72, 0.80), (1.02, 1.10), (1.32, 1.40), (1.62, 1.70)]
TEND = 1.70
TR4 = dict(Lg=370e-6, Rg=0.04)          # bien ap uk 4 % tren 63 kVA + luoi 50 uH
SCEN = {
    # ten: (tham so mach luc, gioi han dong nguon DC [A], thoi diem mat nguon DC [s] hoac None, tham so firmware them)
    "luoi-cung": (dict(), 60.0, None, {}),
    "bien-ap-4": (TR4, 60.0, None, {}),
    "bien-ap-4-thap-meo": (dict(TR4, Vll=342.0, h5=0.03, h7=0.02), 60.0, None, {}),
    "bien-ap-4-uu-tien-q": (dict(TR4, Vll=342.0, h5=0.03, h7=0.02), 60.0, None, {"par.q_prio": 1}),
    "nguon-yeu": (TR4, 20.0, None, {}),                 # nguon DC chi nhan / cap duoc 22 kW
    "mat-nguon": (TR4, 60.0, 0.25, {}),                 # nguon DC ngat khi dang sac 50 kW
}

def pq_at(t):
    cur = STEPS[0]
    for s in STEPS:
        if t >= s[0]: cur = s
    return cur[1], cur[2]

def pq_meas(rec, ta, tb, f=50.0):
    """P, Q co ban tai diem do ap luoi cua mo hinh (duong = phat ra luoi), tu pha A (he doi xung)."""
    t = rec[:, 0].astype(float); m = (t >= ta) & (t < tb)
    v = rec[m, 7].astype(float); i = rec[m, 4].astype(float); tt = t[m]
    e = np.exp(-2j * math.pi * f * tt)
    V = 2 * np.mean(v * e); I = 2 * np.mean(i * e)
    S = 1.5 * V * np.conj(I)
    return float(S.real), float(S.imag)

def run_scen(name, verbose=False):
    pk, ilim, t_loss, extra = SCEN[name]
    t0 = time.time()
    r = Rig(plant_kw=dict(pk, C_ext=100e-6))
    r.fw.set("par.app_mode", 1)
    for k, v in extra.items(): r.fw.set(k, v)
    st = dict(warn=0, lim=0, n=0)
    def load(t, ready):
        if not ready: return 0.0
        r.pq = pq_at(t)
        lim = 0.0 if (t_loss is not None and t >= t_loss) else ilim
        return max(-lim, min(lim, (r.v - V_SRC) / R_SRC)) * r.v
    def hook(rig):
        st["n"] += 1
        if st["n"] % 32 == 0 and rig.t_run is not None:
            st["warn"] |= int(rig.fw.get("prot.warn")); st["lim"] += int(rig.fw.get("ctrl.pq_lim"))
    r.load = load; r.on_sample = hook; r.pq = (0.0, 0.0)
    if r.boot() is None: return dict(name=name, err="khong ra khoi INIT: %s" % r.fw.fault_names())
    r.cmd["Run"] = 1
    pl = r.run(TEND, max_s=9.0, verbose=verbose)
    res = dict(name=name, events=list(r.events), faults=r.fw.fault_names(), state=r.state(), wall=time.time() - t0, rows=[],
               warn=st["warn"], lim_ms=st["lim"], ilim=ilim, t_loss=t_loss, pk=pk, extra=extra)
    if pl is None or r.t_run is None:
        res["err"] = "khong toi RUN/Ready: %s %s" % (r.state(), res["faults"]); return res
    rec = pl.get_rec(); t = rec[:, 0]; tr = r.t_run
    lg = np.array(r.mslog, dtype=float)
    for (a, b) in WIN:
        ps, qs = pq_at(a)
        if t[-1] < tr + b - 1e-4: res["rows"].append((ps, qs, None)); continue
        m = metrics(rec, tr + a, tr + b, f=pk.get("f", 50.0)); P, Q = pq_meas(rec, tr + a, tr + b)
        w = (lg[:, 1] >= tr + a) & (lg[:, 1] < tr + b)
        res["rows"].append((ps, qs, dict(P=-P / 1e3, Q=Q / 1e3, Pdc=float(lg[w, 8].mean()) / 1e3, Irms=m["Irms"], THD=m["THD50"], Ipk=m["I1pk"], vdc=m["vdc_avg"])))
    m = t >= tr; vdc = rec[m, 8] + rec[m, 9]
    res["tr"] = (float(vdc.min()), float(vdc.max()), float(np.abs(rec[m, 1:4]).max()), float(max(rec[m, 8].max(), rec[m, 9].max())))
    return res

def fmt(res):
    L = ["### Ung dung P/Q, kich ban `%s`" % res["name"], ""]
    if "err" in res: return "\n".join(L + ["**KHONG CHAY DUOC:** %s" % res["err"], ""] + ["- t = %d ms: %s" % e for e in res.get("events", [])])
    pk = res["pk"]
    L += ["Luoi %.0f V%s, dien khang phia luoi %.0f uH; nguon DC %.0f V + %.1f Ohm, gioi han %.0f A%s%s." % (
        pk.get("Vll", 400.0), " co meo 3 % bac 5 + 2 % bac 7" if pk.get("h5") else "", pk.get("Lg", 50e-6) * 1e6, V_SRC, R_SRC, res["ilim"],
        ("; NGAT nguon DC tai t = %.2f s" % res["t_loss"]) if res["t_loss"] is not None else "",
        ("; tham so them: %s" % res["extra"]) if res["extra"] else ""), ""]
    L += ["- t = %d ms: %s" % e for e in res["events"]]
    L += ["- ket thuc: trang thai %s, loi %s, cac canh bao da thay 0x%X, lenh P bi bop boi cua so ap bus trong %d ms" % (res["state"], res["faults"] or "khong", res["warn"], res["lim_ms"]), ""]
    L += ["| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |", "|---|---|---|---|---|---|---|---|---|"]
    for ps, qs, m in res["rows"]:
        if m is None: L.append("| %+.0f | %+.0f | (khong toi duoc cua so do) | | | | | | |" % (ps, qs)); continue
        L.append("| %+.0f | %+.0f | %+.2f | %+.2f | %+.2f | %.1f | %.2f | %.0f | %.1f |" % (ps, qs, m["P"], m["Q"], m["Pdc"], m["Irms"], m["THD"], m["Ipk"], m["vdc"]))
    v = res["tr"]
    L += ["", "Tu luc Ready: bus %.0f .. %.0f V, dong L1 dinh %.0f A, nua bus lon nhat %.0f V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)" % v, ""]
    return "\n".join(L)

def main():
    names = [a for a in sys.argv[1:] if not a.startswith("-")] or list(SCEN)
    os.makedirs(OUT, exist_ok=True)
    for n in names:
        res = run_scen(n, verbose="-q" not in sys.argv)
        s = fmt(res); print(s, flush=True)
        with open(os.path.join(OUT, "pq-%s.md" % n), "w", encoding="utf-8") as f: f.write(s + "\n")
    return 0

if __name__ == "__main__":
    sys.exit(main())
