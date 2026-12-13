"""test_obs_c.py - bo uoc luong Hall DC (afe_ctrl.c) khi tu bus THAT lech so voi gia tri firmware biet (c_bus = 1500 uF).
Mach luc: C1 = C2 = 3000 uF x he so; firmware giu nguyen mac dinh. Ma C that + plant.py, mot mo-dun."""
import sys
from test_obs import HRig, T_LOAD
from tkit import Suite

def run(kc, load, t_end, mode="none", t_bad=9.0, p_slew=0.0, sets=None, extra=None):
    pk = dict(C_ext=100e-6, C1=3000e-6 * kc, C2=3000e-6 * kc); pk.update(extra or {})
    r = HRig(plant_kw=pk); r.mode = mode; r.t_bad = t_bad; r.p_slew = p_slew
    for k, v in (sets or {}).items(): r.fw.set(k, v)
    r.load = lambda t, ready: load(t) if ready else 0.0
    thr = r.fw.get("par.ff_chk_w")
    lg = dict(t_bad=None, dmax=0.0, run=0, runmax=0, vmin=1e9, vmax=0.0, vh=0.0, dv=0.0)
    def hook(rig):
        if rig.t_run is None: return
        t = rig.pl.n * rig.pl.dt - rig.t_run; fw = rig.fw
        if lg["t_bad"] is None and int(fw.get("ctrl.hall_bad")): lg["t_bad"] = t
        if t > 0.02 and lg["t_bad"] is None:
            d = abs(fw.get("ctrl.obs_hall") - fw.get("ctrl.pl_obs")); lg["dmax"] = max(lg["dmax"], d)
            lg["run"] = lg["run"] + 1 if d > thr else 0; lg["runmax"] = max(lg["runmax"], lg["run"])
        v = rig.pl.v1 + rig.pl.v2
        lg["vmin"] = min(lg["vmin"], v); lg["vmax"] = max(lg["vmax"], v); lg["vh"] = max(lg["vh"], rig.pl.v1, rig.pl.v2); lg["dv"] = max(lg["dv"], abs(rig.pl.v1 - rig.pl.v2))
    r.on_sample = hook
    assert r.boot() is not None, "khong ra khoi INIT"
    r.cmd["Run"] = 1; r.run(t_end, max_s=8.0)
    assert r.t_run is not None, "khong toi RUN/Ready: %s %s" % (r.state(), r.fw.fault_names())
    return r, lg

def main():
    S = Suite("test_obs_c")
    rev = lambda t: 0.0 if t < T_LOAD else (50e3 if t < 0.15 else -50e3)
    KC = (0.8, 1.2)
    def st(r): return r.state() + ((" " + ",".join(r.fw.fault_names())) if r.fw.fault_names() else "")

    def healthy(p_slew, extra=None):
        def f():
            out = []; bad = []
            for kc in KC:
                r, lg = run(kc, rev, 0.27, p_slew=p_slew, extra=extra)
                out.append("tu %+d %%: lech lon nhat %.1f kW, vuot nguong lien tuc dai nhat %.2f ms (cho phep 3 ms), bus %.0f .. %.0f V, %s"
                           % (round((kc - 1) * 100), lg["dmax"] / 1e3, lg["runmax"] / 32.0, lg["vmin"], lg["vmax"], st(r)))
                if lg["t_bad"] is not None: bad.append("tu %+d %%: BAO NHAM luc %.4f s" % (round((kc - 1) * 100), lg["t_bad"]))
            S.check(not bad, "; ".join(bad) + " | " + "; ".join(out))
            return "; ".join(out)
        return f

    def fault(mode, t_bad, p_slew, t_ev):
        def f():
            out = []
            for kc in KC:
                r, lg = run(kc, rev, 0.27, mode=mode, t_bad=t_bad, p_slew=p_slew)
                S.check(lg["t_bad"] is not None, "tu %+d %%: khong phat hien" % round((kc - 1) * 100))
                S.check(r.state() == "RUN", "tu %+d %%: %s, bus toi %.0f V" % (round((kc - 1) * 100), st(r), lg["vmax"]))
                out.append("tu %+d %%: phat hien sau %.1f ms, bus %.0f .. %.0f V, nua bus %.0f V" % (round((kc - 1) * 100), (lg["t_bad"] - t_ev) * 1e3, lg["vmin"], lg["vmax"], lg["vh"]))
            return "; ".join(out)
        return f

    def halves(p_slew, mode="none", t_bad=9.0, t_ev=0.15, sets=None):
        def f():
            out = []
            for k1, k2 in ((0.8, 1.2), (1.2, 0.8)):
                r, lg = run(1.0, rev, 0.27, mode=mode, t_bad=t_bad, p_slew=p_slew, sets=sets, extra=dict(C1=3000e-6 * k1, C2=3000e-6 * k2))
                tag = "C1 %+d %% / C2 %+d %%" % (round((k1 - 1) * 100), round((k2 - 1) * 100))
                if mode == "none": S.check(lg["t_bad"] is None, "%s: BAO NHAM luc %s" % (tag, lg["t_bad"]))
                else: S.check(lg["t_bad"] is not None, "%s: khong phat hien" % tag)
                S.check(r.state() == "RUN", "%s: %s, bus toi %.0f V, nua bus %.0f V, lech %.0f V" % (tag, st(r), lg["vmax"], lg["vh"], lg["dv"]))
                out.append("%s: %s, bus %.0f .. %.0f V, nua bus cao nhat %.0f V, lech hai nua lon nhat %.0f V%s"
                           % (tag, ("khong bao, lech uoc luong %.1f kW" % (lg["dmax"] / 1e3)) if mode == "none" else ("phat hien sau %.1f ms" % ((lg["t_bad"] - t_ev) * 1e3)), lg["vmin"], lg["vmax"], lg["vh"], lg["dv"], ""))
            return "; ".join(out)
        return f

    S.run("Hall tot, tai dao 10 MW/s", healthy(10e6))
    S.run("Hall tot, tai nhay TUC THI 0 -> +50 -> -50 kW", healthy(0.0))
    S.run("Hall tot, tuc thi, luoi 360 V + bien ap 6 % + meo", healthy(0.0, dict(Lg=480e-6, Rg=0.04, Vll=360.0, h5=0.03, h7=0.02)))
    S.run("Hall ket gia tri, tai dao 10 MW/s", fault("freeze", 0.10, 10e6, 0.15))
    S.run("Hall doc 0 A tu dau, tai dao 10 MW/s", fault("zero", -1.0, 10e6, T_LOAD))
    S.run("hai nua lech: Hall tot, tai dao 10 MW/s", halves(10e6))
    S.run("hai nua lech: Hall tot, tai nhay TUC THI", halves(0.0))
    S.run("hai nua lech: Hall ket, tai dao 10 MW/s", halves(10e6, mode="freeze", t_bad=0.10))
    S.run("hai nua lech: mat bu tai, doc 1 MW/s", halves(1e6, sets={"par.ff_load": 0.0}))
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
