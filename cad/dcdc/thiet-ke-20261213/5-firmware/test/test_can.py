"""test_can.py - doi chieu ma C (dcd_can.c) voi bang dinh nghia can/gen_dbc.py, va voi bang cua mo-dun AC->DC."""
import importlib.util, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from dcd_host import Sim, dbc
from tkit import Suite

T = Suite("test_can")
ACDC_GEN = os.path.join(HERE, "..", "..", "..", "..", "acdc-pfc", "thiet-ke-20261212", "5-firmware", "can", "gen_dbc.py")


def near(a, b, tol, what): T.check(abs(a - b) <= tol, "%s: %.3f khac %.3f (cho phep %.3f)" % (what, a, b, tol))


def t_ids():
    ids = {}
    for name, base, *_ in dbc.MESSAGES:
        for m in range(1, 16): T.check(ids.setdefault(base + m, name) == name, "trung ID 0x%X" % (base + m))
    spec = importlib.util.spec_from_file_location("acdc_gen", ACDC_GEN); ac = importlib.util.module_from_spec(spec); spec.loader.exec_module(ac)
    n_ac = 0
    for m in ac.MESSAGES:
        for n in range(1, 16):
            T.check((m[1] + n) not in ids, "ID 0x%X cua AC->DC %s trung voi DC/DC %s" % (m[1] + n, m[0], ids.get(m[1] + n))); n_ac += 1
    # ban tin AC->DC ma DC/DC nghe phai khop bang goc cua AC->DC
    k = 0
    for name, base, sigs in dbc.ACDC_RX:
        src = [m for m in ac.MESSAGES if m[0] == name]; T.check(len(src) == 1 and src[0][1] == base, "AC->DC %s: ID goc khac" % name)
        for s in sigs:
            o = [x for x in src[0][5] if x["name"] == s["name"]]; T.check(len(o) == 1, "AC->DC %s.%s khong con" % (name, s["name"]))
            for f in ("start", "length", "signed", "factor", "offset"): T.check(o[0]["len" if f == "length" else f] == s[f], "AC->DC %s.%s.%s lech" % (name, s["name"], f))
            k += 1
    return "%d ID DC/DC, %d ID AC->DC, khong trung; %d tin hieu AC->DC khop bang goc" % (len(ids), n_ac, k)


def t_tx():
    s = Sim(1); s.boot(); T.check(s.connect(0), "khong noi duoc: %s" % s.faults()); s.run_cc(0, 60.0); s.ms(300)
    s.rx_count.clear(); s.ms(2000); r = s.rx[0]
    for name, base, tx, cyc, *_ in dbc.MESSAGES:
        if tx == "STATION": continue
        n = s.rx_count.get((0, name), 0); T.check(abs(n - 2000 / cyc) <= 2, "%s: %d khung / 2 s (chu ky %d ms)" % (name, n, cyc))
    T.check(dbc.STATES[int(r["Status"]["State"])] == "RUN" and r["Status"]["Ready"] == 1 and r["Status"]["PwmOn"] == 1, "Status sai: %r" % r["Status"])
    T.check(r["Status"]["Addr"] == 1 and r["Status"]["ModeAct"] == 1 and r["Status"]["EpoOk"] == 1 and r["Status"]["LimValid"] == 1, "Status sai (2)")
    T.check(r["Status"]["KbCmd"] == 1 and r["Status"]["KpPosCmd"] == 1 and r["Status"]["KpNegAux"] == 1 and r["Status"]["KbpCmd"] == 0, "bit contactor sai")
    near(r["Status"]["PAvail"], 50.0, 0.01, "PAvail")
    near(r["Meas"]["VPack"], s.get(0, "vpack"), 1.0, "VPack"); near(r["Meas"]["IPack"], 60.0, 0.5, "IPack")
    near(r["Meas"]["VBus"], 880.0, 2.0, "VBus"); near(r["Meas"]["PBus"], s.get(0, "pl.p_bus") / 1e3, 0.6, "PBus so voi cong suat that cua mo hinh")
    near(r["Meas2"]["VOut"], s.get(0, "vout"), 1.5, "VOut"); near(r["Meas2"]["IL1"], 60, 3, "IL1"); near(r["Meas2"]["VBusIn"], 880, 1, "VBusIn")
    near(r["MeasAux"]["T1"], 25, 1.5, "T1"); near(r["MeasAux"]["FanRpm"], 3000, 1, "FanRpm")
    T.check(r["Fault"]["FaultBits"] == 0, "FaultBits"); near(r["Diag"]["SlewLimit"], 10.0, 0.01, "SlewLimit"); T.check(r["Diag"]["NReady"] == 4, "NReady")
    T.check(r["Info"]["ProtoVer"] == 1 and r["Info"]["Topo"] == 1 and r["Info"]["NPh"] == 2, "Info"); near(r["Info"]["IRated"], 150, 0.1, "IRated")
    near(r["Info"]["VPackMax"], 800, 1, "VPackMax"); near(r["Info"]["PRated"], 50, 0.1, "PRated")
    ah = 60.0 * 2.3 / 3600
    T.check(0.8 * ah < r["Energy"]["AhChg"] < 1.2 * ah and r["Energy"]["AhDis"] == 0, "AhChg %.3f (mong ~%.3f)" % (r["Energy"]["AhChg"], ah))
    return "chu ky 8 ban tin dung; PBus %.2f kW (mo hinh %.2f); AhChg %.3f Ah" % (r["Meas"]["PBus"], s.get(0, "pl.p_bus") / 1e3, r["Energy"]["AhChg"])


def t_rx():
    s = Sim(1); s.boot(); s.lim[0].update(VMax=612.3, VMin=123.4, IChgMax=77.7, IDisMax=55.5); s.ms(250)
    for k, v in (("lim_vmax", 612.3), ("lim_vmin", 123.4), ("lim_ichg", 77.7), ("lim_idis", 55.5)): near(s.get(0, k), v, 0.06, k)
    s.lim[0].update(VMax=450, VMin=300, IChgMax=100, IDisMax=100); T.check(s.connect(0), "khong noi duoc")
    s.lim[0].update(VMax=500, VMin=250, IChgMax=80, IDisMax=120); s.ms(250)     # dang noi pack: chi nhan gia tri chat hon
    near(s.get(0, "lim_vmax"), 450, 0.06, "VMax khong duoc noi"); near(s.get(0, "lim_vmin"), 300, 0.06, "VMin khong duoc noi")
    near(s.get(0, "lim_ichg"), 80, 0.06, "IChgMax chat hon phai nhan"); near(s.get(0, "lim_idis"), 100, 0.06, "IDisMax khong duoc noi")
    s.cmd[0].update(Mode=1, ISet=-12.34, VSet=0, PSet=0); s.ms(400); near(s.get(0, "ipack_f"), -12.34, 0.15, "ISet am")
    s.cmd[0].update(Mode=3, ISet=0, PSet=20.0); s.ms(400); near(s.get(0, "ipack_f") * s.get(0, "vpack") / 1e3, 20.0, 0.3, "PSet (CP)")
    s.cmd[0].update(Mode=7); s.ms(200); T.check(s.state() == "CONNECTED", "Mode khong hop le phai = nghi, dang %s" % s.state())
    return "Lim, ISet, PSet, Mode giai ma dung; Lim chi siet khi dang noi pack"


def t_addr():
    s = Sim(1); s.set(0, "pl.addr", 0); s.ms(600)
    T.check(s.faults() == ["SELFTEST"], "mong loi SELFTEST, co %s" % s.faults()); T.check(not s.rx[0], "dia chi 0 ma van phat khung")
    s2 = Sim(2); s2.boot(); s2.cmd[1].update(Run=1); s2.ms(700)
    T.check(s2.state(1) == "STANDBY_BUS" and s2.state(0) == "STANDBY", "lenh kenh 2 lot sang kenh 1: %s %s" % (s2.state(0), s2.state(1)))
    return "dia chi 0: loi SELFTEST, khong phat; lenh dung dia chi moi nhan"


def t_alive():
    s = Sim(1); s.boot(); T.check(s.connect(0), "khong noi duoc"); s.run_cc(0, 50); s.ms(200)
    s.alive_freeze = True; t0 = s.t_ms
    T.check(s.until(lambda: s.state() == "FAULT", 1000), "AliveCounter dung yen ma khong loi")
    T.check(s.faults() == ["CAN_TIMEOUT"], "mong CAN_TIMEOUT, co %s" % s.faults())
    return "AliveCounter dung yen -> CAN_TIMEOUT sau %d ms" % (s.t_ms - t0)


T.run("ID khong trung, khop bang AC->DC", t_ids)
T.run("khung phat: noi dung + chu ky", t_tx)
T.run("khung nhan: Cmd, Lim", t_rx)
T.run("dia chi", t_addr)
T.run("AliveCounter dung yen", t_alive)
sys.exit(T.done())
