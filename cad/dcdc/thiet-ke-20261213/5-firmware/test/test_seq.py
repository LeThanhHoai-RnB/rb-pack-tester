"""test_seq.py - trinh tu (nap mem bus, hai kieu tien nap, dung, xa tu) va TUNG bao ve, tren mo hinh mach chuyen mach.
Chay:  python test_seq.py [STK|PAR]"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from dcd_host import Sim
from tkit import Suite

TOPO = sys.argv[1] if len(sys.argv) > 1 else "STK"
T = Suite("test_seq [%s]" % TOPO)
DO_KP = 3; DO_KALL = 15


def mk(boot=True, **pl):
    s = Sim(1, TOPO)
    for k, v in pl.items(): s.set(0, "pl." + k, v)
    if boot: s.boot()
    return s


def running(i=100.0, **pl):
    """|i| > 125 A: dung pack 320 V (150 A x 320 V = 48 kW, duoi tran 50 kW)"""
    if abs(i) > 125 and "pack_e" not in pl: pl["pack_e"] = 320.0
    s = mk(boot=False, **pl)
    if "pack_e" in pl: s.lim[0].update(VMax=min(pl["pack_e"] + 60, 800), VMin=max(pl["pack_e"] - 60, 50))
    s.boot(); T.check(s.connect(0), "khong noi duoc pack: %s %s" % (s.state(), s.faults()))
    s.run_cc(0, i); s.ms(250); T.check(s.state() == "RUN", "khong vao RUN: %s %s" % (s.state(), s.faults()))
    T.check(abs(s.get(0, "ipack_f") - i) < 2.0, "dong %.1f A, mong %.0f" % (s.get(0, "ipack_f"), i))
    s.L.h_stat_reset(0); return s


def ramp_then_lock(s, want, timeout_ms=6000):
    """loi KHONG khan cap: phai ha dong theo doc truoc. Tra (ms tu luc bat dau ha toi luc khoa xung, |dong| luc khoa xung, doc cong suat bus lon nhat MW/s)"""
    T.check(s.until(lambda: int(s.get(0, "soft_pend")) != 0 or s.state() == "FAULT", timeout_ms), "khong thay loi %s" % want)
    T.check(s.state() == "RUN" and s.get(0, "pwm_on") == 1, "loi %s khoa xung ngay, khong ha doc (%s)" % (want, s.state()))
    t0 = s.t_ms; s.start_trace(["pl.p_bus", "pl.io", "pwm_on"], div=1)
    s.until(lambda: s.state() == "FAULT", 1000); s.ms(3); tr = s.stop_trace()
    k = next((j for j, r in enumerate(tr) if r[2] == 0), len(tr) - 1); i_lock = abs(tr[max(k - 1, 0)][1])
    pb = [r[0] for r in tr]; c = [0.0]
    for x in pb: c.append(c[-1] + x)
    f = [(c[j + 16] - c[j]) / 16 for j in range(len(pb) - 16)]
    sl = max([abs(f[j + 64] - f[j]) for j in range(len(f) - 64)] or [0.0]) / (64 / 32e3) / 1e6
    T.check(want in s.faults(), "mong %s, co %s" % (want, s.faults()))
    T.check(i_lock < 5.0, "%s: khoa xung khi con %.1f A" % (want, i_lock)); T.check(sl <= 10.3, "%s: doc %.1f MW/s" % (want, sl))
    return k / 32.0, i_lock, sl


def trip(s, want, timeout_ms=3000, also=(), all_open=True):
    """cho toi khi loi; tra (ms toi luc khoa xung, ms toi luc lenh mo KP, |dong pack| luc lenh mo KP)"""
    t0 = s.t_ms; t_pwm = t_open = None; i_open = 0.0
    for _ in range(timeout_ms):
        s.ms()
        if t_pwm is None and not s.get(0, "pwm_on") and s.state() == "FAULT": t_pwm = s.t_ms - t0
        if t_open is None and s.state() == "FAULT" and not (int(s.get(0, "dout")) & DO_KP): t_open = s.t_ms - t0; i_open = abs(s.get(0, "pl.io"))
        if t_pwm is not None and t_open is not None: break
    f = s.faults()
    T.check(s.state() == "FAULT", "khong loi sau %d ms (mong %s); trang thai %s" % (timeout_ms, want, s.state()))
    T.check(any(w in f for w in ((want,) + tuple(also))), "mong %s, co %s" % ("/".join((want,) + tuple(also)), f))
    s.ms(40)
    if all_open: T.check(not s.get(0, "pl.kpos") and not s.get(0, "pl.kneg") and not s.get(0, "pl.kb"), "contactor chua mo het sau loi")
    else: T.check(not (int(s.get(0, "dout")) & DO_KALL), "con lenh dong contactor sau loi")
    return t_pwm, t_open, i_open, f


# ------------------------------------------------------------------ trinh tu
def t_start_stop():
    s = mk(); s.cmd[0].update(Run=1); t0 = s.t_ms
    T.check(s.until(lambda: s.get(0, "pl.kb") > 0.5, 3000), "KB khong dong: %s %s" % (s.state(), s.faults()))
    dv_kb = 880.0 - (s.get(0, "pl.v1") + s.get(0, "pl.v2")); ibus_pk = abs(s.get(0, "pl.i_bus"))
    T.check(s.until(lambda: s.state() == "STANDBY_BUS", 500), "khong vao STANDBY_BUS"); t_bus = s.t_ms - t0
    T.check(dv_kb <= 20.5, "chenh ap luc dong KB %.1f V > 20 V" % dv_kb)
    s.L.h_stat_reset(0); s.cmd[0].update(Connect=1); t0 = s.t_ms
    T.check(s.until(lambda: s.get(0, "pl.kpos") > 0.5, 3000), "KP+ khong dong: %s %s" % (s.state(), s.faults()))
    dv = abs(s.get(0, "pl.vo1") + s.get(0, "pl.vo2") - s.get(0, "pl.pack_e"))
    T.check(s.until(lambda: s.state() == "CONNECTED", 500), "khong vao CONNECTED"); t_pack = s.t_ms - t0
    inrush = max(abs(s.get(0, "st.io_max")), abs(s.get(0, "st.io_min")))
    T.check(dv <= 5.0, "chenh ap luc dong KP+ %.1f V > 5 V (D-06)" % dv); T.check(inrush < 20, "dong xung luc dong %.1f A" % inrush)
    s.run_cc(0, 80); s.ms(300); T.check(s.state() == "RUN", "khong RUN")
    s.idle(0); T.check(s.until(lambda: s.state() == "CONNECTED", 500), "Mode = 0 khong ve CONNECTED")
    s.cmd[0].update(Connect=0); t0 = s.t_ms
    T.check(s.until(lambda: s.state() == "STANDBY_BUS", 7000), "khong ve STANDBY_BUS: %s %s" % (s.state(), s.faults())); t_dis = s.t_ms - t0
    vo = s.get(0, "pl.vo1") + s.get(0, "pl.vo2"); T.check(vo < 60, "tu ra con %.0f V" % vo); T.check(t_dis <= 5000, "xa tu ra %d ms > 5 s" % t_dis)
    s.cmd[0].update(Run=0); t0 = s.t_ms
    T.check(s.until(lambda: s.state() == "STANDBY", 7000), "khong ve STANDBY: %s %s" % (s.state(), s.faults())); t_in = s.t_ms - t0
    T.check(t_in <= 5000, "xa tu vao %d ms > 5 s" % t_in); T.check(not s.faults(), "co loi %s" % s.faults())
    return "nap bus %d ms (dong KB luc chenh %.1f V), noi pack %d ms (chenh %.1f V, xung %.1f A), xa tu ra %d ms, xa tu vao %d ms" % (t_bus, dv_kb, t_pack, dv, inrush, t_dis, t_in)


def t_self_prechg():
    s = mk(pack_on=0); s.cmd[0].update(Run=1, Connect=1, PrechgMode=1)
    T.check(s.until(lambda: s.get(0, "pl.kpos") > 0.5 and s.get(0, "pl.kneg") > 0.5, 3000), "KP khong dong o 0 V: %s %s" % (s.state(), s.faults()))
    T.check(not s.get(0, "pwm_on"), "phat xung khi cho pack tu tien nap")
    s.ms(100); s.L.h_stat_reset(0); s.set(0, "pl.pack_r", 100.0); s.set(0, "pl.pack_on", 1)       # BMS dong ro-le tien nap (100 ohm)
    s.until(lambda: s.get(0, "pl.vo1") + s.get(0, "pl.vo2") > 0.97 * 400, 1000); s.set(0, "pl.pack_r", 0.1)   # BMS dong contactor chinh
    T.check(s.until(lambda: s.state() == "CONNECTED", 1500), "khong vao CONNECTED: %s %s" % (s.state(), s.faults()))
    pk = max(abs(s.get(0, "st.io_max")), abs(s.get(0, "st.io_min")))
    s.run_cc(0, 50); s.ms(300); T.check(s.state() == "RUN" and abs(s.get(0, "ipack_f") - 50) < 1, "khong chay duoc sau khi noi")
    # pack khong len ap -> loi PRECHG sau 5 s
    s2 = mk(pack_on=0); s2.cmd[0].update(Run=1, Connect=1, PrechgMode=1); t = trip(s2, "PRECHG", 9000)
    # coc pack da co ap ma chon kieu 1 -> tu choi
    s3 = mk(); s3.cmd[0].update(Run=1, Connect=1, PrechgMode=1); trip(s3, "PACK_WINDOW", 3000); T.check(s3.get(0, "st.io_max") < 1, "da dong vao pack co ap")
    return "dong o 0 V, BMS nap tu ra (dinh %.1f A qua 100 ohm), CONNECTED; pack khong len ap -> PRECHG; coc co ap -> PACK_WINDOW" % pk


def t_inhibit():
    s = mk()
    for a in s.acdc.values(): a["Ready"] = 0
    s.ms(300); s.cmd[0].update(Run=1); s.ms(1500); T.check(s.state() == "STANDBY" and "BUS_NOT_READY" in s.warns(), "khong co AC->DC Ready ma van chay: %s" % s.state())
    for a in s.acdc.values(): a["Ready"] = 1
    s.lim_on[0] = False; s2 = Sim(1, TOPO); s2.lim_on[0] = False; s2.boot(); s2.cmd[0].update(Run=1, Connect=1); s2.ms(2500)
    T.check(s2.state() == "STANDBY_BUS" and "NO_LIMITS" in s2.warns() and "START_INHIBIT" in s2.warns(), "chua co Lim ma van noi pack: %s %s" % (s2.state(), s2.warns()))
    T.check(not s2.get(0, "pl.kneg") and not s2.get(0, "pl.kpos"), "KP da dong khi chua co Lim")
    # D-17: tu vao lech +-5 % (khong ghep cap) -> hai nua bus lech > 15 V -> chua san sang, cho dien tro can bang keo ve
    s = mk(cu=315e-6, cl=285e-6); s.cmd[0].update(Run=1, Connect=1); s.ms(3000); d0 = abs(s.get(0, "pl.v1") - s.get(0, "pl.v2"))
    T.check(s.state() == "STANDBY_BUS" and "START_INHIBIT" in s.warns() and not s.faults(), "lech %.0f V ma %s %s" % (d0, s.state(), s.faults()))
    T.check(s.until(lambda: s.state() == "CONNECTED", 90000), "khong noi sau 90 s: %s %s" % (s.state(), s.faults())); t1 = s.t_ms / 1e3
    return "khong AC->DC Ready -> o STANDBY; chua co Lim -> khong noi pack; tu vao lech +-5 %%: hai nua bus lech %.0f V -> START_INHIBIT, tu noi pack sau %.0f s khi lech con <= 15 V (D-17)" % (d0, t1)


def t_reset():
    s = running(50); s.set(0, "pl.epo_ok", 0); s.ms(100); s.set(0, "pl.epo_ok", 1)
    s.cmd[0]["FaultReset"] = 1; s.ms(200); T.check(s.state() == "FAULT", "xoa loi khi Run = 1"); s.cmd[0]["FaultReset"] = 0
    s.reset_fault(0); T.check(s.state() == "STANDBY" and not s.faults(), "khong xoa duoc loi: %s %s" % (s.state(), s.faults()))
    T.check(s.connect(0, timeout_ms=9000), "khong noi lai duoc sau khi xoa loi: %s %s" % (s.state(), s.faults()))
    return "FaultReset chi nhan khi Run = 0; noi lai duoc sau khi xoa"


# ------------------------------------------------------------------ bao ve
def t_epo():
    out = []
    for i in (150.0, -150.0):
        s = running(i); s.set(0, "pl.epo_ok", 0); tp, to, io, f = trip(s, "EPO", 200)
        T.check(to <= 2, "EPO: lenh mo ro-le sau %d ms (phai ngay)" % to); out.append("%+.0f A: khoa xung %d ms, lenh mo %d ms" % (i, tp, to))
    return "; ".join(out) + " (khong cho dong ve 0)"


def t_reverse():
    s = mk(boot=False, pack_e=-400.0); s.cmd[0].update(Run=1, Connect=1); trip(s, "REVERSE", 4000)
    T.check(s.get(0, "st.io_min") > -1 and s.get(0, "st.io_max") < 1, "da co dong qua pack nguoc cuc")
    return "pack -400 V: loi REVERSE, KP khong dong, dong = 0"


def t_window():
    s = mk(pack_e=200.0); s.cmd[0].update(Run=1, Connect=1); trip(s, "PACK_WINDOW", 4000); T.check(s.get(0, "st.io_max") < 1, "da dong")
    s = mk(pack_on=0); s.cmd[0].update(Run=1, Connect=1); trip(s, "PACK_WINDOW", 4000)
    return "pack 200 V ngoai cua so 300-450 V va khong co pack: PACK_WINDOW, khong dong"


def t_weld():
    out = []
    s = mk(boot=False, weld_kpos=1, kpos=1); s.ms(600); T.check("KPOS_FB" in s.faults(), "KP+ dinh (tiep diem phu bao dung) ma khong loi: %s" % s.faults()); out.append("KP+ dinh, tiep diem phu dung -> KPOS_FB")
    s = mk(weld_kpos=1, kpos=1, aux_lie=1); s.cmd[0].update(Run=1, Connect=1); _, _, _, f = trip(s, "WELD", 6000, also=("OUT_OC",), all_open=False)
    out.append("KP+ dinh VA tiep diem phu bao sai (2 hong cung luc) -> %s luc dong KP-, xung nap tu ra dinh %.0f A (khong tranh duoc bang firmware)" % ("+".join(f), s.get(0, "st.io_max")))
    s = mk(weld_kpos=1, kpos=1, weld_kneg=1, kneg=1, aux_lie=1, v1=200.0, v2=200.0, vo1=(200.0 if TOPO == "STK" else 400.0), vo2=(200.0 if TOPO == "STK" else 0.0))   # tu da nap toi ap pack qua tiep diem dinh + di-ot
    s.cmd[0].update(Run=1, Connect=1); trip(s, "WELD", 8000, all_open=False); out.append("ca hai cuc dinh (tiep diem phu sai) -> WELD")
    s = mk(noclose_kpos=1); s.cmd[0].update(Run=1, Connect=1); trip(s, "KPOS_FB", 5000); out.append("KP+ khong dong -> KPOS_FB")
    s = mk(noclose_kneg=1); s.cmd[0].update(Run=1, Connect=1); trip(s, "KNEG_FB", 5000); out.append("KP- khong dong -> KNEG_FB")
    s = mk(noclose_kb=1); s.cmd[0].update(Run=1); trip(s, "KB_FB", 5000); out.append("KB khong dong -> KB_FB")
    # F-12 / W-3: KB dinh + tiep diem phu sai. Dien tro xa chi duoc ganh bus trong thoi gian thu (weld_probe_ms)
    s = mk(weld_kb=1, aux_lie=1); s.cmd[0].update(Run=1); s.until(lambda: s.state() == "STANDBY_BUS", 3000); s.cmd[0].update(Run=0); t_on = [0]
    def cnt(x):
        if int(x.get(0, "dout")) & 32 and x.get(0, "pl.kb") > 0.5: t_on[0] += 1
    s.on_ms = cnt
    T.check(s.until(lambda: s.state() == "FAULT", 9000) and "WELD" in s.faults(), "KB dinh ma khong bat: %s %s" % (s.state(), s.faults())); s.ms(3000)
    T.check(t_on[0] <= 110, "dien tro xa ganh bus %d ms" % t_on[0]); out.append("KB dinh, tiep diem phu sai -> WELD; dien tro xa chi ganh bus %d ms roi ngat" % t_on[0])
    # KB mo binh thuong: KHONG xa truoc khi tiep diem phu bao mo
    s = mk(); s.cmd[0].update(Run=1); s.until(lambda: s.state() == "STANDBY_BUS", 3000); early = [0]
    def chk(x):
        if int(x.get(0, "dout")) & 32 and (x.get(0, "pl.kb") > 0.5 or x.get(0, "pl.kbp") > 0.5): early[0] += 1
    s.on_ms = chk; s.cmd[0].update(Run=0); T.check(s.until(lambda: s.state() == "STANDBY", 7000), "khong ve STANDBY: %s" % s.faults())
    T.check(early[0] == 0, "xa tu vao khi KB / KBP con dong: %d ms" % early[0]); out.append("dung thuong: chi xa tu vao sau khi KB da mo (0 ms chong lan)")
    # F-10: loi dinh tiep diem KHONG xoa duoc bang FaultReset
    s = mk(weld_kpos=1, kpos=1, weld_kneg=1, kneg=1, aux_lie=1, v1=200.0, v2=200.0, vo1=(200.0 if TOPO == "STK" else 400.0), vo2=(200.0 if TOPO == "STK" else 0.0))
    s.cmd[0].update(Run=1, Connect=1); trip(s, "WELD", 8000, all_open=False); s.reset_fault(0)
    T.check(s.state() == "FAULT" and s.get(0, "lockout") != 0, "loi WELD bi xoa bang FaultReset: %s" % s.state())
    s.ms(100); T.check(s.rx[0]["Status"]["Lockout"] == 1, "Status.Lockout khong bao"); out.append("WELD: FaultReset KHONG xoa duoc (Lockout = 1)")
    return "; ".join(out)


def t_prechg_bus():
    s = mk(r_bp=1e9); s.cmd[0].update(Run=1); trip(s, "PRECHG_BUS", 5000)
    return "dien tro nap mem dut -> PRECHG_BUS"


def t_short():
    out = []
    for hw in (1, 0):
        s = running(150.0)
        if not hw: s.set(0, "pl.hw_oc", 1e9)
        s.set(0, "pl.short_out_r", 0.05); tp, to, io, f = trip(s, "HW_TRIP", 300, also=("SW_OC", "PACK_SHORT", "OUT_OC"))
        out.append("%s: %s, khoa xung %d ms, dinh cuon cam %.0f A" % ("co mach cung" if hw else "KHONG mach cung", "+".join(f), tp, s.get(0, "st.il_pk")))
        T.check(s.get(0, "st.il_pk") < (230 if hw else 400), "dinh dong %.0f A" % s.get(0, "st.il_pk"))
    return "; ".join(out)


def t_out_oc():
    s = running(60.0); s.set(0, "par.out_oc", 50.0); tp, to, io, f = trip(s, "OUT_OC", 200); T.check(tp <= 2, "cham %d ms" % tp)
    s = running(60.0); s.set(0, "par.oc_sw", 50.0 if TOPO == "STK" else 15.0); tp2, _, _, _ = trip(s, "SW_OC", 200)
    # F-15: dong DO vuot Lim cua tram trong khi lenh nam trong Lim (cam bien cuon cam doc thieu 30 %, tat cac doi chieu khac de lop nay phai tu bat)
    s = mk(); s.lim[0].update(IChgMax=80.0, IDisMax=80.0); T.check(s.connect(0), "khong noi"); s.run_cc(0, 150.0); s.ms(300)
    i1 = s.get(0, "ipack_f"); T.check(abs(i1 - 80) < 1.5 and "CMD_RANGE" in s.warns(), "ISet 150 A voi Lim 80 A: chay %.1f A %s" % (i1, s.warns()))
    for k in ("sens_i_thr", "out_oc"): s.set(0, "par." + k, 1e9)
    s.set(0, "par.ki_trim", 0); s.set(0, "par.i_trim_max", 0); s.sensor_fault(0, "IL1", 3, 0.7); s.sensor_fault(0, "IL2", 3, 0.7)
    tp3, _, _, f3 = trip(s, "OUT_OC", 500)
    return "OUT_OC %d ms, SW_OC %d ms (nguong ha xuong de thu); ISet 150 A voi Lim 80 A -> kep 80 A + CMD_RANGE; dong do vuot Lim (114 A) -> OUT_OC %d ms" % (tp, tp2, tp3)


def t_pack_ov():
    out = []
    for E, I in ((320.0, 150.0), (760.0, 62.0)):
        s = running(I, pack_e=E); s.set(0, "pl.pack_on", 0); tp, to, io, f = trip(s, "PACK_OV", 300, also=("HW_TRIP",))     # BMS cat khi dang sac
        out.append("pack %.0f V tu ngat khi sac %.0f A: %s sau %d ms, ap ra dinh %.0f V" % (E, I, "+".join(f), tp, s.get(0, "st.vo_max")))
        T.check(s.get(0, "st.vo_max") < 900, "ap ra dinh %.0f V" % s.get(0, "st.vo_max"))
    # F-27 voi VMax sat ap pack (tram dat dung): bo so sanh trong chip (nguong theo VMax) so voi chi phan mem
    for E, I, vm in ((320.0, 150.0, 340.0), (760.0, 62.0, 780.0)):
        pk = []
        for en in (1, 0):
            s = mk(boot=False, pack_e=E); s.lim[0].update(VMax=vm, VMin=E - 60); s.set(0, "par.cmp_en", en); s.boot(); T.check(s.connect(0), "khong noi")
            s.run_cc(0, I); s.ms(250); T.check(s.state() == "RUN", "khong RUN: %s" % s.faults()); s.L.h_stat_reset(0); s.set(0, "pl.pack_on", 0); trip(s, "PACK_OV", 300, also=("HW_TRIP",)); pk.append(s.get(0, "st.vo_max"))
        out.append("pack %.0f V / %.0f A, VMax %.0f V: ap ra dinh %.0f V co bo so sanh, %.0f V chi phan mem" % (E, I, vm, pk[0], pk[1]))
    s2 = running(20.0); s2.lim[0].update(VMax=450.0); s2.ms(150); s2.set(0, "pl.pack_e", 430.0); s2.ms(30)
    for e in range(432, 460, 2): s2.set(0, "pl.pack_e", float(e)); s2.ms(3)       # pack that khong nhay 28 V tuc thi (nhay tuc thi thi lop F-27 cat trong 1 ms)
    tp2, _, _, f2 = trip(s2, "PACK_OV", 2000)
    s3 = running(-20.0); s3.lim[0].update(VMin=300.0); s3.ms(150)
    for e in (360.0, 320.0, 285.0): s3.set(0, "pl.pack_e", e); s3.ms(30)
    tp3, _, _, f3 = trip(s3, "PACK_UV", 2000)
    return "; ".join(out) + "; pack vuot VMax -> PACK_OV %d ms; duoi VMin -> PACK_UV %d ms" % (tp2, tp3)


def t_bus():
    out = []
    s = running(-100.0); s.set(0, "bus.v", 949.0); s.ms(300); T.check(s.state() == "RUN", "cat o 949 V (D-01 cam): %s" % s.faults())
    out.append("949 V: khong cat, dong xa bop con %.0f A" % s.get(0, "ipack_f"))
    s.set(0, "bus.v", 957.0); tp, _, _, f = trip(s, "BUS_OV", 200); out.append("957 V: BUS_OV %d ms" % tp)
    s = running(100.0); s.set(0, "bus.v", 791.0); s.ms(300); T.check(s.state() == "RUN", "cat o 791 V (D-01 cam): %s" % s.faults())
    out.append("791 V: khong cat, dong sac bop con %.0f A" % s.get(0, "ipack_f"))
    s.set(0, "bus.v", 770.0); tp, _, _, f = trip(s, "BUS_UV", 300); out.append("770 V: BUS_UV %d ms" % tp)
    s = Sim(1, TOPO); s.set(0, "pl.pack_e", 780.0); s.lim[0].update(VMax=800, VMin=700); s.boot(); T.check(s.connect(0), "khong noi pack 780 V: %s" % s.faults())
    s.L.h_stat_reset(0); s.set(0, "bus.v", 795.0); tp, to, io, f = trip(s, "BUS_UV", 300)
    out.append("pack 780 V, bus tut 795 V (D-03): BUS_UV %d ms, dong nguoc dinh %.0f A" % (to, -s.get(0, "st.io_min")))
    # Q2-1: pack cao + bus thap -> giam dong sac theo du tru ap, KHONG de do rong xung cham tran, khong loi
    res = []
    for E, vb in ((760.0, 880.0), (780.0, 880.0), (780.0, 845.0), (795.0, 880.0)):
        s = Sim(1, TOPO); s.set(0, "pl.pack_e", E); s.lim[0].update(VMax=800, VMin=700); s.boot(); T.check(s.connect(0), "khong noi pack %.0f V: %s" % (E, s.faults()))
        s.set(0, "bus.v", vb); s.run_cc(0, 150.0); sat = [0]
        def w(x):
            if x.get(0, "sat_d"): sat[0] += 1
        s.on_ms = w; s.ms(500); T.check(s.state() == "RUN", "pack %.0f / bus %.0f: %s" % (E, vb, s.faults())); T.check(sat[0] <= 5, "pack %.0f / bus %.0f: do rong xung cham tran %d ms" % (E, vb, sat[0]))
        res.append("%.0f V / bus %.0f V: %.1f A (%.0f kW)%s" % (E, vb, s.get(0, "ipack_f"), s.get(0, "ipack_f") * s.get(0, "vpack") / 1e3, " BUS_DERATE" if "BUS_DERATE" in s.warns() else ""))
    out.append("sac pack cao, dat 150 A / tran 50 kW: " + ", ".join(res))
    return "; ".join(out)


def t_can_lost():
    s = running(150.0); s.cmd_on[0] = False; t0 = s.t_ms
    tr, il, sl = ramp_then_lock(s, "CAN_TIMEOUT", 1000); dt = s.t_ms - t0; s.ms(60)
    T.check(s.faults() == ["CAN_TIMEOUT"], "mong CAN_TIMEOUT, co %s" % s.faults())
    T.check(s.get(0, "open_loaded_cnt") == 0, "mo KP khi con dong")
    # doc thap 0.25 MW/s (1 / 4 mo-dun Ready + FfLost) o pack 760 V: ha doc lau nhat, van phai xong truoc soft_ramp_ms
    sx = Sim(1, TOPO); sx.set(0, "pl.pack_e", 760.0); sx.lim[0].update(VMax=800, VMin=700)
    for k in (2, 3, 4): sx.acdc[k]["Ready"] = 0
    sx.acdc[1].update(SlewLimit=1.0, FfLost=1); sx.boot(); T.check(sx.connect(0), "khong noi 760 V"); sx.run_cc(0, 62.0); sx.ms(1500)
    T.check(abs(sx.get(0, "ipack_f") - 62) < 2 and abs(sx.get(0, "slew_w") - 0.25e6) < 1e3, "khong dat 62 A / 0.25 MW/s: %.1f A %.2f" % (sx.get(0, "ipack_f"), sx.get(0, "slew_w") / 1e6))
    sx.cmd_on[0] = False; trx, ilx, slx = ramp_then_lock(sx, "CAN_TIMEOUT", 1000)
    s2 = running(60.0); s2.lim_on[0] = False; s2.ms(2500); T.check(s2.state() == "RUN" and "NO_LIMITS" in s2.warns(), "mat Lim: %s %s" % (s2.state(), s2.warns()))
    s3 = running(60.0)
    for a in s3.acdc.values(): a["Ready"] = 0
    t0 = s3.t_ms; tp, _, _, _ = trip(s3, "BUS_NOT_READY", 600)
    s4 = running(60.0)
    for a in s4.acdc.values(): a["on"] = False
    tp4, _, _, _ = trip(s4, "BUS_NOT_READY", 800)
    return "mat Cmd o 150 A: ha doc %.1f ms roi CAN_TIMEOUT (tong %d ms), khoa xung khi con %.1f A, %.1f MW/s; o doc 0.25 MW/s / 760 V: ha doc %.0f ms, con %.1f A; mat Lim: giu nguong + canh bao; AC->DC het Ready: loi sau %d ms; AC->DC im lang: %d ms" % (tr, dt, il, sl, trx, ilx, tp, tp4)


def t_thermal():
    out = []
    s = running(150.0); s.set(0, "pl.ntc0", 462)                # ~90 degC
    s.until(lambda: "TEMP_DERATE" in s.warns(), 2000); T.check("TEMP_DERATE" in s.warns(), "khong giam theo nhiet")
    tr, il, sl = ramp_then_lock(s, "OVERTEMP"); out.append("NTC 90 degC khi sac 150 A: giam dong roi OVERTEMP - ha doc %.1f ms, khoa xung khi con %.1f A, doc %.1f MW/s" % (tr, il, sl))
    s = running(-150.0); s.set(0, "pl.ntc1", 4095); tr, il, sl = ramp_then_lock(s, "NTC"); out.append("NTC ho khi xa 150 A: ha doc %.1f ms, khoa khi con %.1f A, %.1f MW/s" % (tr, il, sl))
    # Q2-4: quat dung -> canh bao + giam dong theo doc, KHONG loi
    s = running(150.0); s.set(0, "pl.fan_rpm", 0); T.check(s.until(lambda: "FAN_FAIL" in s.warns(), 8000), "quat dung ma khong canh bao")
    s.ms(300); T.check(s.state() == "RUN" and not s.faults(), "quat dung: %s %s" % (s.state(), s.faults())); i_f = s.get(0, "ipack_f")
    T.check(abs(i_f - 75.0) < 2.0, "quat dung: dong %.1f A (mong 75)" % i_f); out.append("quat dung: FAN_FAIL + giam con %.0f A, van chay" % i_f)
    s.set(0, "pl.fan_rpm", 3000); s.ms(400); T.check(abs(s.get(0, "ipack_f") - 150.0) < 2.0, "quat chay lai ma khong tra dong")
    # qua tai keo dai va mat lenh cung ha doc truoc
    s = running(150.0); s.set(0, "par.overload_pct", 90.0); s.set(0, "par.overload_ms", 200); tr, il, sl = ramp_then_lock(s, "OVERLOAD"); out.append("OVERLOAD: ha doc %.1f ms, khoa khi con %.1f A" % (tr, il))
    return "; ".join(out)


def t_sensor():
    cases = [("IL1", 1, 0, "doc 0"), ("IL1", 3, 0.7, "he so 0.7"), ("IL2", 3, 1.3, "he so 1.3"), ("IL1", 2, 0, "ket"), ("IL1", 4, 0, "kich tran"),
             ("IPACK", 1, 0, "doc 0"), ("IPACK", 3, 0.8, "he so 0.8"), ("VO1", 3, 0.8, "he so 0.8"), ("VO1", 1, 0, "doc 0"),
             ("VPACK", 3, 1.1, "he so 1.1"), ("VPACK", 2, 0, "ket"), ("VBP", 3, 0.85, "he so 0.85"), ("VBN", 1, 0, "doc 0")]
    if TOPO == "STK": cases += [("VO2", 3, 1.2, "he so 1.2")]
    out = []; bad = []
    for ch, mode, val, txt in cases:
        s = running(80.0); s.sensor_fault(0, ch, mode, val)
        if ch == "VPACK" and mode == 2: s.set(0, "pl.pack_r", 0.5)       # ap pack that doi ma so do dung yen
        if ch == "IL1" and mode == 2: s.run_cc(0, 30.0)                   # doi lenh thi cam bien ket moi lo ra
        t0 = s.t_ms; ok = s.until(lambda: s.state() == "FAULT", 1500)
        ilpk = s.get(0, "st.il_pk"); iomx = max(abs(s.get(0, "st.io_max")), abs(s.get(0, "st.io_min"))); vomx = s.get(0, "st.vo_max")
        ierr = abs(s.get(0, "ipack_f") - s.get(0, "i_cmd"))
        if not ok and ierr < 3.0 and vomx < 500: out.append("%s %s -> KHONG bao loi, nhung vo hai: dong pack van dung (lech %.1f A, dinh cuon cam %.0f A)" % (ch, txt, ierr, ilpk))
        elif not ok: bad.append("%s %s: KHONG phat hien (dong pack %.0f A)" % (ch, txt, s.get(0, "pl.io")))
        else:
            out.append("%s %s -> %s %d ms (dinh cuon cam %.0f A, pack %.0f A)" % (ch, txt, "+".join(s.faults()), s.t_ms - t0, ilpk, iomx))
            if ilpk > 215 or vomx > 500: bad.append("%s %s: dinh %.0f A / %.0f V" % (ch, txt, ilpk, vomx))
    T.check(not bad, "; ".join(bad) + " || " + "; ".join(out))
    return "; ".join(out)


def t_dead_cell():
    s = running(60.0); s.set(0, "pl.ph_dead", 1); t0 = s.t_ms
    T.check(s.until(lambda: s.state() == "FAULT", 2000), "mot bo / nhanh mat xung ma khong loi (dong pack %.0f A)" % s.get(0, "pl.io"))
    return "mot bo / nhanh mat xung driver -> %s sau %d ms (dinh %.0f A)" % ("+".join(s.faults()), s.t_ms - t0, s.get(0, "st.il_pk"))


def t_not_off():
    """F-03: van noi nguon cua bo A chap. Khoa xung khong co tac dung -> mo contactor ngay, cam chay lai"""
    s = running(100.0); s.set(0, "pl.sw_short", 1); tp, to, io, f = trip(s, "I_NOT_OFF", 100, all_open=True)
    T.check(to <= 6, "lenh mo KP sau %d ms" % to); s.set(0, "pl.sw_short", 0); s.reset_fault(0)
    T.check(s.state() == "FAULT" and s.get(0, "lockout") != 0, "I_NOT_OFF bi xoa bang FaultReset")
    return "van chap khi sac 100 A: %s; lenh mo contactor sau %d ms khi dong pack %.0f A (cat co tai; cau chi la lop sau); dinh cuon cam %.0f A; FaultReset khong xoa duoc" % ("+".join(f), to, io, s.get(0, "st.il_pk"))


def t_interlock():
    """F-23: tiep diem bao truoc cua dau noi pack ho"""
    out = []
    for i in (150.0, -150.0):
        s = running(i); s.set(0, "pl.ilock_ok", 0); tp, to, io, f = trip(s, "INTERLOCK", 100, also=("PACK_OV", "PACK_SHORT", "HW_TRIP"))
        out.append("rut dau noi khi %+.0f A: contactor nha bang phan cung (cat co tai), firmware %s, khoa xung %d ms, ap ra dinh %.0f V" % (i, "+".join(f), tp, s.get(0, "st.vo_max")))
    s = running(0.0) if False else mk(); T.check(s.connect(0), "khong noi"); s.set(0, "pl.ilock_ok", 0); tp, to, io, f = trip(s, "INTERLOCK", 100)
    out.append("rut dau noi khi dang noi, khong dong: INTERLOCK %d ms" % to)
    s2 = mk(ilock_ok=0); s2.cmd[0].update(Run=1, Connect=1); s2.until(lambda: s2.state() == "FAULT", 4000)
    T.check(s2.state() == "FAULT" and "KNEG_FB" in s2.faults() and not s2.get(0, "pl.kneg") and not s2.get(0, "pl.kpos"), "dau noi ho tu truoc: %s %s" % (s2.state(), s2.faults()))
    out.append("dau noi ho tu truoc: contactor khong dong duoc -> KNEG_FB")
    return "; ".join(out)


def t_share():
    """F-25: hai kenh ghep song song, kenh 1 nghe dong kenh 2 (par_peer)"""
    import gen_dbc as dbc
    s = Sim(2, TOPO); s.set(0, "par.par_peer", 2); s.boot()
    def fwd(x):
        if x.t_ms % 20 == 0 and "Meas" in x.rx[1]: x.send(dbc.msg_id("Meas", 2), dbc.encode("Meas", **x.rx[1]["Meas"]))
    s.on_ms = fwd
    T.check(s.connect(0) and s.connect(1), "khong noi"); s.run_cc(0, 100.0); s.run_cc(1, 95.0); s.ms(1800)
    T.check("SHARE_MISMATCH" not in s.warns(0), "lech 5 A ma da canh bao"); s.run_cc(1, 60.0); s.ms(1500)
    T.check("SHARE_MISMATCH" in s.warns(0) and s.state(0) == "RUN", "lech 40 A ma khong canh bao: %s" % s.warns(0))
    return "kenh 1 100 A, kenh ban 95 A: khong canh bao; kenh ban 60 A: SHARE_MISMATCH sau 1 s, van chay"


def t_overrun():
    s = running(60.0); s.set(0, "pl.stall_fast", 1); t0 = s.t_ms
    T.check(s.until(lambda: "TASK_OVERRUN" in s.faults(), 100), "ngat treo ma khong loi"); dt = s.t_ms - t0
    return "ngat 32 kHz treo -> TASK_OVERRUN %d ms, ngung da watchdog (xung chi tat khi watchdog cung khoa - xem rui ro)" % dt


def t_open_loaded():
    s = running(150.0); s.set(0, "par.out_oc", 50.0); tp, to, io, f = trip(s, "OUT_OC", 200)
    T.check(io < 3.0, "loi thuong: mo KP khi con %.1f A" % io)
    return "loi khoa xung ngay o 150 A: khoa xung, dong tat qua di-ot, lenh mo KP sau %d ms khi con %.1f A; dem mo co tai = %d" % (to, io, s.get(0, "open_loaded_cnt"))


TESTS = (("khoi dong / dung binh thuong", t_start_stop), ("kieu pack tu tien nap", t_self_prechg), ("khoa khoi dong", t_inhibit),
                  ("xoa loi", t_reset), ("EPO: Stop roi mo ro-le ngay", t_epo), ("nguoc cuc", t_reverse), ("cua so ap pack", t_window),
                  ("contactor dinh / khong dong", t_weld), ("nap mem bus hong", t_prechg_bus), ("ngan mach phia pack", t_short),
                  ("qua dong phan mem", t_out_oc), ("qua / thap ap pack", t_pack_ov), ("qua / thap ap bus", t_bus), ("mat CAN", t_can_lost),
                  ("qua nhiet, NTC, quat", t_thermal), ("cam bien hong", t_sensor), ("mat xung mot bo", t_dead_cell), ("ngat treo", t_overrun),
                  ("van chap: dong khong tat sau khoa xung (F-03)", t_not_off), ("khoa lien dong dau noi (F-23)", t_interlock), ("lech dong khi ghep song song (F-25)", t_share),
                  ("mo KP sau loi khoa xung ngay", t_open_loaded))
ONLY = sys.argv[2] if len(sys.argv) > 2 else ""
for title, fn in TESTS:
    if ONLY in title: T.run(title, fn)
sys.exit(T.done())
