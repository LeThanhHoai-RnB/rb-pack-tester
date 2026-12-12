"""run_island.py - THU CHONG TACH DAO tren mo hinh: mo-dun dang tra luoi, tai RLC song song tai diem dau noi can bang
cong suat (truong hop kho phat hien nhat), roi cat luoi. Do thoi gian tu luc cat luoi toi luc firmware khoa xung.
Tai RLC: P = cong suat dang phat, he so pham chat Qf = 1, cong huong 50 Hz (kieu thu cua IEC 62116; day CHUA phai phep thu chung nhan).
Chay 3 bien the: hoi tiep chu dong ai_k mac dinh, tat (0), va dao dau - de xac nhan dau dung.
Cach dung: python run_island.py [P_kW] [Qf]"""
import math, os, sys, time
import numpy as np
from afe_host import Rig

HERE = os.path.dirname(os.path.abspath(__file__))
T_LOAD, T_OPEN, T_END = 0.05, 0.30, 2.40           # giay ke tu Ready; gioi han cat 2 s theo thong le


def one(p_kw, qf, ai_k, mism_pct=0.0, verbose=False):
    vph = 400.0 / math.sqrt(3.0); w = 2 * math.pi * 50.0
    R = 3 * vph * vph / (p_kw * 1e3 * (1.0 + mism_pct / 100.0))
    Ll = R / (w * qf); Cl = qf / (w * R)
    r = Rig(plant_kw=dict(isl_R=R, isl_L=Ll, isl_C=Cl, C_ext=100e-6))
    if ai_k is not None: r.fw.set("par.ai_k", ai_k)
    r.load = lambda t, ready: (-p_kw * 1e3 if (ready and t >= T_LOAD) else 0.0)
    st = dict(t_open=None, ms_open=None)
    def hook(rig):
        if rig.t_run is not None and st["t_open"] is None and rig.pl.n * rig.pl.dt - rig.t_run >= T_OPEN:
            rig.pl.grid_on = False; st["t_open"] = rig.pl.n * rig.pl.dt; st["ms_open"] = rig.t_ms
            st["ig"] = max(abs(x) for x in rig.pl.ig)
    r.on_sample = hook
    if r.boot() is None: return dict(err="khong ra khoi INIT %s" % r.fw.fault_names())
    r.cmd["Run"] = 1; t0 = time.time()
    r.run(T_END, max_s=10.0, verbose=verbose)
    if st["ms_open"] is None: return dict(err="chua toi luc cat luoi: %s %s" % (r.state(), r.fw.fault_names()))
    log = np.array(r.mslog, dtype=float)
    after = log[log[:, 0] >= st["ms_open"]]
    tf = after[after[:, 5] != 0]
    res = dict(R=R, L=Ll, C=Cl, ai_k=r.fw.get("par.ai_k"), ig_before=st["ig"], faults=r.fw.fault_names(), wall=time.time() - t0,
               f_min=float(after[:, 4].min()), f_max=float(after[:, 4].max()), iq_max=float(np.abs(after[:, 7]).max()))
    if len(tf):
        res["t_trip_ms"] = float(tf[0, 0] - st["ms_open"]); res["f_trip"] = float(tf[0, 4])
        import gen_dbc
        res["first"] = gen_dbc.FAULTS.get(int(r.fw.get("first_fault")), "?")
    else:
        res["t_trip_ms"] = None
    return res


def main():
    a = [x for x in sys.argv[1:] if not x.startswith("-")]
    p_kw = float(a[0]) if a else 50.0; qf = float(a[1]) if len(a) > 1 else 1.0
    L = ["### Thu tach dao: tra luoi %.0f kW, tai RLC Qf = %.1f, cat luoi luc Ready + %.2f s" % (p_kw, qf, T_OPEN), "",
         "| Bien the | Dong luoi con lai truoc khi cat [A dinh] | Thoi gian cat [ms] | Loi dau tien | f luc cat [Hz] | f PLL min..max sau cat (gom ca sau khi khoa xung) [Hz] | |iq| chong dao lon nhat [A] |", "|---|---|---|---|---|---|---|"]
    for lab, k, mm in (("chu dong, mac dinh", None, 0.0), ("chu dong TAT (ai_k = 0)", 0.0, 0.0), ("chu dong DAO DAU", "neg", 0.0),
                       ("chu dong, tai lech +5 % P", None, 5.0)):
        if k == "neg":
            from afe_host import Fw
            k = -Fw().get("par.ai_k")
        r = one(p_kw, qf, k, mm, verbose="-v" in sys.argv)
        if "err" in r: row = "| %s | LOI: %s | | | | | |" % (lab, r["err"])
        else:
            row = "| %s (ai_k = %.1f) | %.1f | %s | %s | %s | %.2f .. %.2f | %.1f |" % (
                lab, r["ai_k"], r["ig_before"], ("%.0f" % r["t_trip_ms"]) if r["t_trip_ms"] is not None else "KHONG CAT trong %.1f s" % (T_END - T_OPEN),
                r.get("first", "-"), ("%.2f" % r["f_trip"]) if r["t_trip_ms"] is not None else "-", r["f_min"], r["f_max"], r["iq_max"])
        print(row, flush=True); L.append(row)
    os.makedirs(os.path.join(HERE, "ket-qua"), exist_ok=True)
    with open(os.path.join(HERE, "ket-qua", "tach-dao-%.0fkW-Qf%.1f.md" % (p_kw, qf)), "w", encoding="utf-8") as f: f.write("\n".join(L) + "\n")
    print("\n".join(L[:2]))
    return 0

if __name__ == "__main__":
    sys.exit(main())
