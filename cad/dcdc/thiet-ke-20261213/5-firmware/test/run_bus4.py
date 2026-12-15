"""run_bus4.py - 4 kenh DC/DC tren MOT bus chung. Bus = mo hinh HANH VI cua cum 4 mo-dun AC->DC
(droop 17.6 V / 50 kW moi mo-dun, tre bac 1 0.5 ms, 4 x 1.5 mF) - CHUA doi chieu voi firmware AC->DC, chi de xem tuong tac giua cac kenh.
Chay:  python run_bus4.py [STK|PAR]"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from dcd_host import Sim
from tkit import Suite

TOPO = sys.argv[1] if len(sys.argv) > 1 else "STK"
T = Suite("run_bus4 [%s]" % TOPO)
PACKS = (300.0, 450.0, 600.0, 750.0)


def up(packs=PACKS, mode=1):
    s = Sim(4, TOPO)
    for c, e in enumerate(packs): s.set(c, "pl.pack_e", e); s.lim[c].update(VMax=min(e + 40, 800), VMin=e - 40)
    s.set(0, "bus.mode", mode); s.boot()
    for c in range(4): s.cmd[c].update(Run=1, Connect=1)
    okc = s.until(lambda: all(s.state(c) in ("CONNECTED", "FAULT") for c in range(4)), 8000)
    T.check(okc and all(s.state(c) == "CONNECTED" for c in range(4)), "khong noi du 4 kenh: %s" % [(s.state(c), s.faults(c)) for c in range(4)])
    return s


def stat0(s):
    for c in range(4): s.L.h_stat_reset(c)


def busrange(s): return min(s.get(c, "st.vbus_min") for c in range(4)), max(s.get(c, "st.vbus_max") for c in range(4))


def allrun(s, chs=range(4)):
    T.check(all(s.state(c) == "RUN" and not s.faults(c) for c in chs), "%s" % [(s.state(c), s.faults(c)) for c in range(4)])


def t_all_charge():
    s = up(); stat0(s)
    for c in range(4): s.run_cc(c, 150.0)
    s.ms(400); allrun(s); lo, hi = busrange(s)
    p = [s.get(c, "ipack_f") * s.get(c, "vpack") / 1e3 for c in range(4)]
    T.check(790 < lo and hi < 950, "bus %.0f..%.0f V" % (lo, hi))
    for c in range(4): s.run_cc(c, -150.0)
    stat0(s); s.ms(400); allrun(s); lo2, hi2 = busrange(s)
    T.check(790 < lo2 and hi2 < 950, "bus %.0f..%.0f V khi dao chieu" % (lo2, hi2))
    return "4 kenh cung len +150 A (kep 50 kW) (%.0f + %.0f + %.0f + %.0f = %.0f kW): bus %.0f..%.0f V; cung dao chieu sang -150 A: bus %.0f..%.0f V" % (p[0], p[1], p[2], p[3], sum(p), lo, hi, lo2, hi2)


def t_circulate():
    s = up()
    for c in range(4): s.run_cc(c, 150.0 if c % 2 == 0 else -150.0)
    s.ms(400); allrun(s); stat0(s); s.ms(100); lo, hi = busrange(s)
    pb = sum(s.get(c, "pl.p_bus") for c in range(4)) / 1e3
    stat0(s)
    for c in range(4): s.run_cc(c, -150.0 if c % 2 == 0 else 150.0)
    s.ms(400); allrun(s); lo2, hi2 = busrange(s)
    T.check(790 < lo2 and hi2 < 950, "bus %.0f..%.0f V" % (lo2, hi2))
    return "2 kenh sac + 2 kenh xa (nang luong chay vong qua bus): AC->DC chi cap %.1f kW, bus %.1f..%.1f V; doi vai cung luc: bus %.0f..%.0f V" % (pb, lo, hi, lo2, hi2)


def t_one_trips():
    s = up()
    for c in range(4): s.run_cc(c, 150.0)
    s.ms(400); allrun(s); stat0(s)
    s.set(3, "pl.epo_ok", 0); s.ms(300)                                  # kenh 4 (pack 750 V, ~50 kW) khoa xung tuc thi
    T.check(s.state(3) == "FAULT", "kenh 4 khong loi"); allrun(s, range(3)); lo, hi = busrange(s)
    T.check(hi < 950, "bus vot %.0f V khi 1 kenh khoa xung" % hi)
    d = max(max(abs(s.get(c, "st.io_max") - s.get(c, "i_cmd")), abs(s.get(c, "st.io_min") - s.get(c, "i_cmd"))) for c in range(3))
    # ca 4 kenh EPO cung luc (E-STOP chung) o 4 x ~45 kW
    s2 = up()
    for c in range(4): s2.run_cc(c, 150.0)
    s2.ms(400); stat0(s2)
    for c in range(4): s2.set(c, "pl.epo_ok", 0)
    s2.ms(300); lo2, hi2 = busrange(s2)
    return "1 kenh khoa xung tuc thi o ~50 kW: 3 kenh con lai van RUN (dong lech %.1f A), bus toi %.0f V; ca 4 kenh E-STOP cung luc (~%d kW): bus toi %.0f V theo mo hinh hanh vi (%s)" % (
        d, hi, 170, hi2, "duoi 950 V" if hi2 < 950 else "VUOT 950 V - can firmware AC->DC that de ket luan")


def t_ff_lost_all():
    s = up()
    for c in range(4): s.run_cc(c, 20.0)
    s.ms(300); s.acdc[1].update(SlewLimit=1.0, FfLost=1); s.acdc_diag_now(1); s.ms(25)
    sl = [s.get(c, "slew_w") / 1e6 for c in range(4)]
    T.check(all(abs(x - 1.0) < 0.01 for x in sl), "doc %s" % sl)
    stat0(s)
    for c in range(4): s.run_cc(c, 150.0)
    s.ms(600); allrun(s); lo, hi = busrange(s)
    return "1 mo-dun AC->DC bao FfLost: ca 4 kenh ha ve 1 MW/s trong <= 25 ms; cung len 150 A: bus %.0f..%.0f V" % (lo, hi)


def t_parallel_pack():
    """2 kenh ghep song song vao 1 pack (O-07, H5): mo phong bang 2 pack giong het nhau la KHONG du; o day chi kiem logic chia diem dat:
    kenh chu chay CV, kenh theo chay CC voi ISet = dong do cua kenh chu (tram chep moi 20 ms)."""
    s = Sim(2, TOPO)
    for c in range(2): s.set(c, "pl.pack_e", 440.0); s.set(c, "pl.pack_r", 0.2); s.lim[c].update(VMax=460.0, VMin=380.0)
    s.boot()
    for c in range(2): s.cmd[c].update(Run=1, Connect=1)
    T.check(s.until(lambda: all(s.state(c) == "CONNECTED" for c in range(2)), 8000), "khong noi")
    s.cmd[0].update(Mode=2, ISet=100.0, VSet=450.0)
    def follow(sim): sim.cmd[1].update(Mode=1, ISet=max(sim.rx[0].get("Meas", {}).get("IPack", 0.0), 0.0)) if sim.t_ms % 20 == 0 else None
    s.on_ms = follow; s.ms(800); s.on_ms = None
    i0, i1 = s.get(0, "ipack_f"), s.get(1, "ipack_f")
    T.check(abs(i0 - i1) < 1.5 and all(s.state(c) == "RUN" for c in range(2)), "chu %.1f A, theo %.1f A" % (i0, i1))
    return "kenh chu CV 450 V -> %.1f A; kenh theo (CC, ISet = dong do cua chu, chep moi 20 ms) -> %.1f A. LUU Y: hai pack rieng trong mo hinh, chua mo phong 2 kenh chung 1 pack" % (i0, i1)


for title, fn in (("4 kenh cung sac / cung xa", t_all_charge), ("2 sac + 2 xa, doi vai", t_circulate), ("1 kenh / 4 kenh khoa xung tuc thi", t_one_trips),
                  ("FfLost -> ca 4 kenh ha doc", t_ff_lost_all), ("chia diem dat khi ghep song song (logic)", t_parallel_pack)):
    T.run(title, fn)
sys.exit(T.done())
