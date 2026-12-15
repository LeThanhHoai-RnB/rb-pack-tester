"""run_with_acdc.py - GHEP firmware DC/DC (dcd_host.dll + mo hinh mach chuyen mach) voi firmware AC->DC THAT
(afe_host.dll + plant.py cua phien AC->DC, chi doc) tren MOT bus: 1 mo-dun AC->DC 50 kW + 1 kenh DC/DC.
Moi mau 32 kHz: ap bus cua mo hinh AC->DC dua sang DC/DC; cong suat DC/DC rut tu bus dua nguoc lai lam tai cua AC->DC.
Trang thai / Ready / Vbus / SlewLimit / FfLost cua AC->DC di qua dung khung CAN ma firmware DC/DC nghe.
Kich ban: nap mem bus -> noi pack -> sac 50 kW (doc 10 MW/s) -> dao chieu -50 kW -> +50 kW -> E-STOP khoa xung tuc thi (diem ho H2).
Chay:  python run_with_acdc.py [STK|PAR] [giay] [xa]      (~0.5 phut; "xa" = E-STOP khi dang xa 50 kW)"""
import os, sys, time
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
AF = os.path.normpath(os.path.join(HERE, "..", "..", "..", "..", "acdc-pfc", "thiet-ke-20261212", "5-firmware", "test"))
# hai ben deu co mo-dun ten gen_dbc: nap ben AC->DC truoc, roi go ten khoi sys.modules de ben DC/DC nap ban cua minh
sys.path.insert(0, AF)
import afe_host
for _m in ("gen_dbc", "tkit"): sys.modules.pop(_m, None)
sys.path = [x for x in sys.path if os.path.normpath(x) != AF and "acdc-pfc" not in x]
sys.path.insert(0, HERE)
from dcd_host import Sim

TOPO = sys.argv[1] if len(sys.argv) > 1 and sys.argv[1] in ("STK", "PAR") else "STK"
T_END = float(sys.argv[2]) if len(sys.argv) > 2 else 1.75
E_PACK = 480.0
STOP_IN_DISCHARGE = (len(sys.argv) > 3 and sys.argv[3] == "xa")      # E-STOP khi dang XA 50 kW (tra luoi) thay vi dang sac

s = Sim(1, TOPO, n_acdc=1)
s.set(0, "par.acdc_n_nom", 1); s.set(0, "pl.pack_e", E_PACK); s.lim[0].update(VMax=560.0, VMin=400.0)
s.acdc[1].update(Ready=0, vbus=0.0); s.L.h_bus_set(0.0); s.boot()

# C_ext = 100 uF: dien dung bus chung ngoai mo-dun AC->DC (day + mo-dun khac), nhu test vong kin cua phien AC->DC.
# Tu vao cua kenh DC/DC (Cu, Cl) nam trong mo hinh DC/DC, noi vao bus qua KB / KBP.
r = afe_host.Rig(plant_kw=dict(Lg=480e-6, Rg=0.04, C_ext=100e-6))


def vbus():
    """ap bus chung = phia ngoai contactor ra cua mo-dun AC->DC"""
    return r.pl.vout if r.pl is not None else r.vout
st = dict(k=0, phase=0, t_mark=None, log=[], ev=[], vmin=1e9, vmax=-1e9, win={}, t_conn=None)


def mark(name):
    st["win"][name] = [1e9, -1e9, s.t_ms]; st["cur"] = name; st["ev"].append((s.t_ms, name, vbus(), s.state()))


def script():
    """goi moi ms (thoi gian cua DC/DC)"""
    ph = st["phase"]; t = s.t_ms
    if ph == 0 and s.acdc[1]["Ready"]: s.cmd[0].update(Run=1); st["phase"] = 1; mark("nap mem bus DC/DC")
    elif ph == 1 and s.state() == "STANDBY_BUS": s.cmd[0].update(Connect=1); st["phase"] = 2; mark("noi pack")
    elif ph == 2 and s.state() == "CONNECTED": s.run_cc(0, 100.0); st["phase"] = 3; st["t_mark"] = t; mark("0 -> +50 kW")
    elif ph == 3 and t - st["t_mark"] >= 200: s.run_cc(0, -100.0); st["phase"] = 4; st["t_mark"] = t; mark("+50 -> -50 kW")
    elif ph == 4 and t - st["t_mark"] >= 200 and STOP_IN_DISCHARGE: s.set(0, "pl.epo_ok", 0); st["phase"] = 6; st["t_mark"] = t; mark("E-STOP o -50 kW (khoa xung tuc thi)")
    elif ph == 4 and t - st["t_mark"] >= 200: s.run_cc(0, 100.0); st["phase"] = 5; st["t_mark"] = t; mark("-50 -> +50 kW")
    elif ph == 5 and t - st["t_mark"] >= 200: s.set(0, "pl.epo_ok", 0); st["phase"] = 6; st["t_mark"] = t; mark("E-STOP o +50 kW (khoa xung tuc thi)")
    elif ph in (3, 4, 5) and s.state() == "FAULT": st["phase"] = 9; mark("DC/DC LOI %s" % s.faults())


def load(t_rel, ready):
    v = vbus(); s.L.h_bus_set(v)
    if st["k"] == 0:
        rx = r.rx; a = s.acdc[1]
        a["Ready"] = 1 if (ready and rx.get("Status", {}).get("Ready", 0)) else 0; a["vbus"] = v
        a["PAvail"] = rx.get("Status", {}).get("PAvail", 50.0)
        d = rx.get("Diag", {}); a["SlewLimit"] = d.get("SlewLimit", 10.0); a["FfLost"] = int(d.get("FfLost", 0))
        s._tx()
    s.L.h_step(1); st["k"] += 1
    p = s.L.h_bus_pload()
    if st["k"] >= 32:
        st["k"] = 0; s._drain(); s.t_ms += 1; script()
        st["log"].append((s.t_ms, v, p, s.get(0, "pl.io"), s.state(), r.state()))
        w = st["win"].get(st.get("cur"))
        if w: w[0] = min(w[0], v); w[1] = max(w[1], v)
    return p


r.load = load
t0 = time.time()
if r.boot() is None: print("AC->DC khong ra khoi INIT: %s" % r.fw.fault_names()); sys.exit(1)
r.cmd["Run"] = 1
r.run(T_END, max_s=T_END + 9.0)
print("== ghep DC/DC [%s] + AC->DC that, 1 kenh / 1 mo-dun, pack %.0f V (%.0f s may)" % (TOPO, E_PACK, time.time() - t0))
print("AC->DC: trang thai %s, loi %s   |   DC/DC: trang thai %s, loi %s, canh bao %s" % (r.state(), r.fw.fault_names(), s.state(), s.faults(), s.warns()))
for t, e in r.events: print("   AC->DC t=%5d ms: %s" % (t, e))
print("%-44s %9s %9s %9s" % ("giai doan (tu luc bat dau toi giai doan sau)", "bus min", "bus max", "t DC/DC"))
for name, (lo, hi, t) in st["win"].items(): print("%-44s %9.1f %9.1f %7d ms" % (name, lo, hi, t))
lg = st["log"]
if lg:
    print("thoi gian (ms DC/DC) | bus V | P DC/DC rut tu bus kW | dong pack A | DC/DC | AC->DC   (moi 25 ms)")
    for row in lg[::25]: print("  %6d  %7.1f  %7.2f  %7.1f  %-12s %s" % row)
ok = (st["phase"] == 6 and s.faults() == ["EPO"] and r.state() == "RUN" and not r.fw.fault_names())
allv = [x[1] for x in lg if x[4] in ("RUN", "FAULT", "CONNECTED")]
if allv: print("bus trong luc DC/DC chay: %.1f .. %.1f V (khong cat: 790-950; chot cung 960)" % (min(allv), max(allv)))
print("KET LUAN: %s" % ("DAT - AC->DC van RUN, khong loi, sau khi DC/DC khoa xung tuc thi o 50 kW" if ok and allv and 790 < min(allv) and max(allv) < 950
                          else "KHONG DAT / chua toi cuoi kich ban (phase %d)" % st["phase"]))
sys.exit(0 if ok else 1)
