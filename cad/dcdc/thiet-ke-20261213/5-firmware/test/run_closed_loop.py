"""run_closed_loop.py - kich ban vong kin tren mo hinh mach chuyen mach: xac lap, buoc tai, dao chieu, doc cong suat / FF_LOST,
CV, CP, bus dao dong, can bang diem giua, quet cap + pack, nhieu ADC.   Chay:  python run_closed_loop.py [STK|PAR]"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from dcd_host import Sim
from tkit import Suite

TOPO = sys.argv[1] if len(sys.argv) > 1 else "STK"
T = Suite("run_closed_loop [%s]" % TOPO)


def up(E=400.0, r=0.1, vwin=60.0, **pl):
    s = Sim(1, TOPO); s.set(0, "pl.pack_e", E); s.set(0, "pl.pack_r", r)
    for k, v in pl.items(): s.set(0, "pl." + k, v)
    s.lim[0].update(VMax=min(E + vwin, 800.0), VMin=max(E - vwin, 50.0)); s.boot()
    T.check(s.connect(0), "khong noi duoc pack %.0f V: %s %s" % (E, s.state(), s.faults())); return s


def mean(s, name, ms=20):
    s.start_trace([name], div=1); s.ms(ms); t = s.stop_trace(); return sum(r[0] for r in t) / len(t)


def rms(s):
    n = s.get(0, "st.io_n"); m = s.get(0, "st.io_s1") / n; return max(s.get(0, "st.io_s2") / n - m * m, 0.0) ** 0.5


def ok(s): T.check(s.state() == "RUN" and not s.faults(), "trang thai %s, loi %s" % (s.state(), s.faults()))


def t_steady():
    rows = []; worst_e = worst_r = 0.0
    for E in (100.0, 200.0, 320.0, 400.0, 600.0, 760.0):
        for I in (150.0, 10.0, -10.0, -150.0):
            s = up(E, vwin=45.0); s.run_cc(0, I); s.ms(400); ok(s)
            tgt = s.get(0, "i_cmd"); s.L.h_stat_reset(0); im = mean(s, "pl.io", 20)
            rip = s.get(0, "st.io_max") - s.get(0, "st.io_min"); err = im - tgt
            pe = s.get(0, "p_bus") - s.get(0, "pl.p_bus")
            rows.append("%3.0f V %+5.0f A: dong %+7.2f A (lech %+.2f), gon %.2f A, dinh cuon cam %.0f A, lech M %.1f V, PBus lech %+.0f W" %
                        (E, I, im, err, rip, s.get(0, "st.il_pk"), s.get(0, "pl.v1") - s.get(0, "pl.v2"), pe))
            worst_e = max(worst_e, abs(err)); worst_r = max(worst_r, rip)
    print("\n".join("      " + r for r in rows))
    T.check(worst_e <= 0.2, "lech dong xac lap lon nhat %.2f A > 0.2 A" % worst_e)
    # pack 60 V: xa bi chan boi duty toi thieu 0.05 + thoi gian chet
    s = up(60.0, vwin=45.0); s.run_cc(0, -150.0); s.ms(400); i60 = s.get(0, "ipack_f")
    s = up(60.0, vwin=45.0); s.run_cc(0, 150.0); s.ms(400); c60 = s.get(0, "ipack_f")
    return "24 diem (100-760 V, +-10 / +-150 A, tran 50 kW): lech dong lon nhat %.2f A, gon dinh-dinh lon nhat %.1f A. Pack 60 V: sac %.0f A duoc, XA chi %.1f A (do rong xung toi thieu + thoi gian chet)" % (worst_e, worst_r, c60, i60)


def t_ripple():
    out = []; worst = 0.0
    for co, ph in ((200e-6, 0.5), (200e-6, 0.0), (100e-6, 0.5), (50e-6, 0.5)):
        w = 0.0
        for E in (200.0, 320.0, 400.0, 600.0):
            if TOPO != "STK" and ph == 0.0: continue
            try: s = up(E, co1=(co if TOPO == "STK" else 2 * co), co2=co, ph_stk=ph)
            except Exception: w = float("nan"); break
            s.run_cc(0, min(150.0, 48e3 / E)); s.ms(400)
            if s.state() != "RUN": w = float("nan"); break
            s.L.h_stat_reset(0); s.ms(20)
            w = max(w, rms(s))
        if TOPO != "STK" and ph == 0.0: continue
        out.append("tu ra %.0f uF%s: %.2f A hieu dung" % (co * 1e6, (", hai bo lech %d do" % (ph * 360)) if TOPO == "STK" else "", w))
        if co == 200e-6 and ph == 0.5: worst = w
    T.check(worst <= 1.5, "O-06 (gon <= 1 %% thang do = 1.5 A hieu dung o 150 A) KHONG dat voi tu ra thiet ke 200 uF, pack 0.1 ohm + cap 5 uH: " + "; ".join(out))
    return "; ".join(out)


def pslew(pb, sm=16, w=64):
    """doc cong suat lon nhat (MW/s): lam tron sm mau (0.5 ms, bo gon chuyen mach) roi lay hieu qua cua so w mau (2 ms).
    Cua so 2 ms: phan vuot trong cua so ngan hon chi la vai J, tu bus (>= 150 J) ganh duoc."""
    c = [0.0]
    for x in pb: c.append(c[-1] + x)
    f = [(c[k + sm] - c[k]) / sm for k in range(len(pb) - sm)]
    return max(abs(f[k + w] - f[k]) for k in range(len(f) - w)) / (w / 32e3) / 1e6


def step(s, i0, i1, ms=40, sm=16):
    s.run_cc(0, i0); s.ms(300); s.L.h_stat_reset(0)
    s.start_trace(["pl.io", "pl.p_bus"], div=1); s.run_cc(0, i1); s.ms(ms); t = s.stop_trace()
    io = [r[0] for r in t]; pb = [r[1] for r in t]; d = i1 - i0
    k0 = next(k for k, x in enumerate(io) if (x - i0) / d >= 0.02)          # bo tre CAN (lenh 20 ms)
    k10 = next(k for k, x in enumerate(io) if (x - i0) / d >= 0.1); k90 = next(k for k, x in enumerate(io) if (x - i0) / d >= 0.9)
    over = max((x - i1) / abs(d) for x in io) if d > 0 else max((i1 - x) / abs(d) for x in io)
    slew = pslew(pb, sm)
    return (k90 - k10) / 32.0, max(over, 0.0) * 100, slew, (k90 - k0) / 32.0


def t_step():
    out = []
    for E in (200.0, 320.0, 400.0, 700.0):
        imax = min(150.0, 48e3 / E)
        s = up(E); tr, ov, sl, _ = step(s, 0.0, imax); ok(s)
        T.check(tr <= 10.0, "%.0f V: 10-90 %% mat %.1f ms > 10 ms" % (E, tr)); T.check(ov <= 5.0, "%.0f V: vot %.1f %%" % (E, ov))
        T.check(sl <= 10.3, "%.0f V: doc cong suat %.1f MW/s > 10" % (E, sl))
        out.append("%.0f V 0->%.0f A: 10-90 %% %.2f ms, vot %.1f %%, doc lon nhat %.1f MW/s" % (E, imax, tr, ov, sl))
    return "; ".join(out)


def t_reverse():
    out = []
    for E, I in ((200.0, 150.0), (320.0, 150.0), (400.0, 120.0), (700.0, 68.0)):
        s = up(E); tr, ov, sl, _ = step(s, I, -I, 60); ok(s)
        T.check(tr <= 20.0 and ov <= 5.0 and sl <= 10.3, "%.0f V: %.1f ms, vot %.1f %%, %.1f MW/s" % (E, tr, ov, sl))
        tr2, ov2, sl2, _ = step(s, -I, I, 60); ok(s)
        T.check(ov2 <= 5.0 and sl2 <= 10.3, "%.0f V nguoc lai: vot %.1f %%, %.1f MW/s" % (E, ov2, sl2))
        out.append("%.0f V +%.0f->-%.0f A: %.2f ms, vot %.1f %%, %.1f MW/s; nguoc lai %.2f ms, vot %.1f %%, %.1f MW/s; lech M lon nhat %.0f V" %
                   (E, I, I, tr, ov, sl, tr2, ov2, sl2, s.get(0, "st.dvm_max")))
    return "; ".join(out)


def t_ff_lost():
    out = []
    # (a) mot mo-dun AC->DC bao FfLost + SlewLimit 1 MW/s: do thoi gian phan ung va doc sau do
    s = up(400.0); s.run_cc(0, 20.0); s.ms(300)
    s.acdc[2].update(SlewLimit=1.0, FfLost=1); s.acdc_diag_now(2); t0 = s.t_ms
    T.check(s.until(lambda: s.get(0, "slew_w") <= 1.0e6 + 1, 50), "khong ha doc"); dt = s.t_ms - t0
    T.check(dt <= 20, "ha doc sau %d ms > 20 ms (C-08)" % dt)
    s.start_trace(["pl.p_bus", "pl.io"], div=1); s.run_cc(0, 100.0); s.ms(80); tt = s.stop_trace(); ok(s)
    sl = pslew([r[0] for r in tt], 64, 160); tr = next(k for k, r in enumerate(tt) if r[1] >= 92.0) / 32.0
    T.check(sl <= 1.05, "doc %.2f MW/s > 1" % sl); T.check("FF_LOST_SEEN" in s.warns(), "thieu canh bao")
    out.append("FfLost: ha doc sau %d ms, buoc 20->100 A chay %.2f MW/s (%.0f ms)" % (dt, sl, tr))
    s.acdc[2].update(SlewLimit=10.0, FfLost=0); s.ms(250); T.check(s.get(0, "slew_w") >= 9.9e6, "khong tra lai 10 MW/s")
    # (b) mat ban tin Diag cua mot mo-dun dang Ready (D-08)
    s.acdc[3]["diag_on"] = False; t0 = s.t_ms; T.check(s.until(lambda: s.get(0, "slew_w") <= 1.0e6 + 1, 600), "mat Diag ma khong ha doc"); dt = s.t_ms - t0
    T.check(250 <= dt <= 420, "mat Diag: ha doc sau %d ms (mong ~300)" % dt); out.append("mat Diag: ha doc sau %d ms" % dt)
    s.acdc[3]["diag_on"] = True; s.ms(250)
    # (c) chi con 2 / 4 mo-dun Ready (phan chua duyet cua D-07)
    s.acdc[1]["Ready"] = 0; s.acdc[4]["Ready"] = 0; s.ms(300); sl2 = s.get(0, "slew_w") / 1e6
    T.check(abs(sl2 - 5.0) < 0.01, "2 / 4 Ready: doc %.2f MW/s (mong 5)" % sl2); out.append("2 / 4 mo-dun Ready: doc %.1f MW/s" % sl2)
    # (d) dung thuong cung theo doc
    s.acdc[1]["Ready"] = 1; s.acdc[4]["Ready"] = 1; s.ms(300); s.run_cc(0, 100.0); s.ms(300)
    s.start_trace(["pl.p_bus"], div=1); s.idle(0); s.ms(40); sl3 = pslew([r[0] for r in s.stop_trace()])
    T.check(sl3 <= 10.3, "dung thuong: doc %.1f MW/s" % sl3); out.append("dung thuong (Mode = 0) tu 40 kW: doc %.1f MW/s" % sl3)
    return "; ".join(out)


def t_cv():
    out = []
    for r in (0.02, 0.1, 0.5):
        s = up(440.0, r, vwin=40.0); s.L.h_stat_reset(0); s.cmd[0].update(Mode=2, ISet=100.0, VSet=445.0); s.ms(600); ok(s)
        s.start_trace(["pl.io", "vpack"], div=1); s.ms(100); t = s.stop_trace()
        io = [x[0] for x in t]; im = sum(io) / len(io); lf = [sum(io[k:k + 8]) / 8 for k in range(len(io) - 8)]; osc = max(lf) - min(lf); vp = sum(x[1] for x in t) / len(t); vmx = s.get(0, "st.vo_max")
        ie = min(100.0, 5.0 / r); ve = min(445.0, 440.0 + 100.0 * r)
        T.check(abs(vp - ve) <= 0.7, "R %.2f: ap %.2f V (mong %.1f)" % (r, vp, ve)); T.check(abs(im - ie) <= 0.05 * ie + 1.0, "R %.2f: dong %.1f A (mong %.1f)" % (r, im, ie))
        T.check(osc <= 3.0, "R %.2f: dong dao dong tan so thap %.1f A" % (r, osc)); T.check(vmx <= 448.5, "R %.2f: ap vot %.1f V" % (r, vmx))
        out.append("R pack %.2f ohm: %.2f V, %.1f A, dao dong %.1f A, ap lon nhat %.1f V, khau = %s" % (r, vp, im, osc, vmx, "CV" if int(s.get(0, "lim")) & 1 else "CC"))
    # xa xuong VSet
    s = up(440.0, 0.1, vwin=40.0); s.cmd[0].update(Mode=2, ISet=-100.0, VSet=435.0); s.ms(600); ok(s); vp = mean(s, "vpack", 40)
    T.check(abs(vp - 435.0) <= 0.7, "xa CV: %.2f V" % vp); out.append("xa CV 435 V: %.2f V, %.1f A" % (vp, s.get(0, "ipack_f")))
    return "; ".join(out)


def t_cp():
    out = []
    for p in (40.0, -30.0, 5.0):
        s = up(400.0); s.run_cp(0, p); s.ms(500); ok(s); pm = mean(s, "pl.io", 20) * s.get(0, "vpack") / 1e3
        T.check(abs(pm - p) <= 0.3, "CP %.0f kW: %.2f kW" % (p, pm)); out.append("dat %+.0f kW -> %+.2f kW" % (p, pm))
    s = up(400.0); s.run_cc(0, 100.0, p=20.0); s.ms(500); pm = mean(s, "pl.io", 20) * s.get(0, "vpack") / 1e3
    T.check(abs(pm - 20.0) <= 0.3 and int(s.get(0, "lim")) & 2, "tran P trong CC: %.2f kW" % pm); out.append("CC 100 A voi tran 20 kW -> %.2f kW" % pm)
    return "; ".join(out)


def t_bus_var():
    s = up(400.0); s.run_cc(0, 100.0); s.ms(300); s.L.h_stat_reset(0)
    for v in (845.0, 915.0, 880.0, 840.0, 920.0, 880.0): s.set(0, "bus.v", v); s.ms(60)
    ok(s); d = max(abs(s.get(0, "st.io_max") - 100), abs(s.get(0, "st.io_min") - 100))
    T.check(d <= 20.0, "dong lech %.1f A khi bus nhay" % d)
    s.run_cc(0, 150.0); s.set(0, "bus.v", 815.0); s.ms(300); ok(s); i1 = s.get(0, "ipack_f"); T.check(60 <= i1 <= 80 and "BUS_DERATE" in s.warns(), "bus 815 V: %.0f A (mong ~0.5 x 150)" % i1)
    s.set(0, "bus.v", 880.0); s.run_cc(0, -150.0); s.ms(300); s.set(0, "bus.v", 935.0); s.ms(300); ok(s); i2 = s.get(0, "ipack_f")
    T.check(-85 <= i2 <= -65, "bus 935 V: %.0f A (mong ~-0.5 x 150)" % i2)
    return "bus nhay bac tuc thi (nhan tao) 840-920 V o 100 A: dong lech toi da %.1f A, khong loi; bus 815 V: sac bop con %.0f A; bus 935 V: xa bop con %.0f A" % (d, i1, i2)


def t_midpoint():
    if TOPO != "STK": return "khong ap dung (nhanh PAR khong dung diem giua)"
    out = []
    for E, I in ((320.0, 150.0), (320.0, -150.0), (400.0, 100.0), (400.0, -100.0), (760.0, 62.0), (760.0, -62.0), (100.0, 150.0), (100.0, -150.0), (400.0, 8.0)):
        s = up(E, vwin=20.0 if E > 700 else 60.0); s.run_cc(0, I); s.ms(300)
        s.set(0, "pl.v1", s.get(0, "pl.v1") + 15); s.set(0, "pl.v2", s.get(0, "pl.v2") - 15); s.L.h_stat_reset(0); t0 = s.t_ms
        T.check(s.until(lambda: abs(s.get(0, "pl.v1") - s.get(0, "pl.v2")) < 5.0, 3000), "%.0f V %+.0f A: lech M khong ve (%.0f V) %s" %
                (E, I, s.get(0, "pl.v1") - s.get(0, "pl.v2"), s.faults()))
        dt = s.t_ms - t0; s.ms(200); ok(s)
        out.append("%.0f V %+.0f A: lech 30 V ve < 5 V sau %d ms (lon nhat %.0f V)" % (E, I, dt, s.get(0, "st.dvm_max")))
    # dong rat nho keo dai: vung khong co luc can bang
    s = up(700.0, vwin=40.0); s.run_cc(0, 0.3); s.ms(300); s.set(0, "pl.v1", s.get(0, "pl.v1") + 5); s.set(0, "pl.v2", s.get(0, "pl.v2") - 5)
    s.L.h_stat_reset(0); s.ms(4000); d = s.get(0, "pl.v1") - s.get(0, "pl.v2")
    out.append("700 V, 0.3 A giu 4 s tu lech 10 V: con %.1f V (lon nhat %.0f V), %s" % (d, s.get(0, "st.dvm_max"), s.state()))
    T.check(s.state() == "RUN", "0.3 A: %s" % s.faults())
    # tu chia doi khong deu 5 %: lech tinh
    s = up(400.0, cu=303e-6, cl=297e-6, co1=210e-6, co2=190e-6); d0 = abs(s.get(0, "pl.v1") - s.get(0, "pl.v2")); tr, ov, sl, _ = step(s, -120.0, 120.0, 60); ok(s)
    out.append("tu vao ghep cap +-1 %% (D-17), tu ra +-5 %%: sau nap mem hai nua bus lech %.0f V; dao chieu -120->+120 A: lech M lon nhat %.0f V, cuoi %.0f V" % (d0, s.get(0, "st.dvm_max"), abs(s.get(0, "pl.v1") - s.get(0, "pl.v2"))))
    return "; ".join(out)


def t_sweep():
    out = []; worst = 0.0
    for L in (1e-6, 5e-6, 20e-6, 50e-6):
        for r in (0.02, 0.5):
            s = up(400.0, r, vwin=80.0, cab_l=L); tr, ov, sl, _ = step(s, 0.0, 120.0, 60); ok(s); s.ms(100); s.L.h_stat_reset(0); s.ms(20); rip = rms(s)
            hw = False
            T.check(ov <= 5.0 and (rip <= 3.0 or hw), "L %.0f uH R %.2f: vot %.1f %%, gon %.2f A hieu dung (dao dong?)" % (L * 1e6, r, ov, rip))
            out.append("%.0f uH / %.2f ohm: %.1f ms, vot %.1f %%, gon %.2f A hd%s" % (L * 1e6, r, tr, ov, rip, " (!)" if rip > 1.0 else ""))
    return "; ".join(out)


def t_noise():
    s = up(400.0, noise=3.0); s.run_cc(0, 50.0); s.ms(400); ok(s); im = mean(s, "pl.io", 40)
    T.check(abs(im - 50.0) <= 0.3, "nhieu +-3 buoc ADC: dong %.2f A" % im)
    return "nhieu +-3 buoc ADC tren moi kenh: dong trung binh %.2f A (dat 50), khong loi" % im


for title, fn in (("xac lap 24 diem", t_steady), ("gon dong pack (O-06; phu thuoc tu ra cua phan cung)", t_ripple), ("buoc tai 0 -> dinh muc", t_step), ("dao chieu sac <-> xa", t_reverse),
                  ("doc cong suat, FF_LOST, mat Diag", t_ff_lost), ("CV", t_cv), ("CP", t_cp), ("bus dao dong + bop theo ap bus", t_bus_var),
                  ("can bang diem giua", t_midpoint), ("quet cap + noi tro pack", t_sweep), ("nhieu ADC", t_noise)):
    T.run(title, fn)
sys.exit(T.done())
