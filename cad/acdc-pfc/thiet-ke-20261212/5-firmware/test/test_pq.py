"""test_pq.py - lenh P, Q qua CAN va ung dung P/Q (PCS) o muc logic: mo hinh hanh vi, KHONG co mach luc
(dong do = 0, chi kiem gia tri dat dong ma firmware tinh ra). Vong kin voi mach luc: run_pq.py."""
import math, sys
from afe_host import Bench
from tkit import Suite

def run_bench(app, vll=400.0):
    b = Bench(vll=vll); b.fw.set("par.app_mode", app); b.boot(); b.start()
    assert b.state() == "RUN", "khong vao RUN: %s %s" % (b.state(), b.fw.fault_names())
    return b

def main():
    S = Suite("test_pq")
    VD = 400.0 * math.sqrt(2.0 / 3.0)
    g = lambda b, n: b.fw.get(n)

    def q_in_bus_mode():
        b = run_bench(0); b.pq = (40.0, 30.0); b.step_ms(400)
        st = b.rx["Status"]
        S.check(int(g(b, "ctrl.pq_on")) == 0 and st["PqActive"] == 0, "ung dung giu bus ma pq_on = 1")
        S.check(abs(g(b, "ctrl.p_cmd")) < 1e-3, "PSet phai bi bo qua o ung dung giu bus: %.0f" % g(b, "ctrl.p_cmd"))
        iq = g(b, "ctrl.iqref"); exp = -30000.0 / (1.5 * VD)
        S.check(abs(iq - exp) < 1.0, "iq dat %.1f A, mong doi %.1f A" % (iq, exp))
        b.pq = (0.0, -30.0); b.step_ms(400)
        S.check(abs(g(b, "ctrl.iqref") + exp) < 1.0, "Q am: iq %.1f A" % g(b, "ctrl.iqref"))
        return "ung dung giu bus: PSet bi bo qua, QSet +30 kvar -> iq dat %.1f A (ly thuyet %.1f A)" % (iq, exp)

    def p_follow():
        b = run_bench(1); b.pq = (0.0, 0.0); b.step_ms(500)      # lenh 0 truoc: P bat dau tu cong suat dang co, khong giat
        S.check(abs(g(b, "ctrl.p_r")) < 500.0, "lenh 0 ma P = %.0f W" % g(b, "ctrl.p_r"))
        b.pq = (50.0, 0.0)
        t0 = b.t_ms; t90 = b.run_until(lambda: g(b, "ctrl.p_r") > 45000.0, 1000)
        b.step_ms(300); st = b.rx["Status"]
        idr = g(b, "ctrl.idref"); exp = -50000.0 / (1.5 * VD)
        S.check(int(g(b, "ctrl.pq_on")) == 1 and st["PqActive"] == 1, "pq_on / PqActive khong bat")
        S.check(abs(idr - exp) < 1.5, "id dat %.1f A, mong doi %.1f A" % (idr, exp))
        S.check(t90 is not None and 60 <= t90 <= 200, "doc lenh: 90 %% sau %s ms (mong doi ~90 ms + tre CAN)" % t90)
        b.pq = (-50.0, 0.0); b.step_ms(600)
        S.check(abs(g(b, "ctrl.idref") + exp) < 1.5, "xa 50 kW: id dat %.1f A" % g(b, "ctrl.idref"))
        return "PSet +50 kW -> id dat %.1f A (ly thuyet %.1f A), 90 %% sau %d ms; -50 kW -> %+.1f A" % (idr, exp, t90, g(b, "ctrl.idref"))

    def station_limits():
        b = run_bench(1); b.cmd["PLimRegen"] = 20.0; b.pq = (-50.0, 0.0); b.step_ms(600)
        lim = 1.15 * 20000.0 / (1.5 * VD); idr = g(b, "ctrl.idref")
        S.check(abs(idr - lim) < 1.5 and int(g(b, "ctrl.sat_i")) == 1, "PLimRegen 20 kW: id dat %.1f A, mong doi %.1f A" % (idr, lim))
        b.cmd["PLimRegen"] = 6553.5; b.cmd["Mode"] = 1; b.step_ms(600)
        S.check(abs(g(b, "ctrl.idref")) < 0.5, "Mode chi chinh luu ma van tra luoi: %.1f A" % g(b, "ctrl.idref"))
        return "PLimRegen 20 kW kep lenh xa 50 kW ve %.1f A; Mode = chi chinh luu -> 0 A" % idr

    def cmd_lost():
        b = run_bench(1); b.pq = (50.0, 20.0); b.step_ms(500)
        S.check(g(b, "ctrl.p_r") > 49000.0, "chua dat lenh")
        b.pq = None; b.step_ms(520)
        w = int(g(b, "prot.warn"))
        S.check(abs(g(b, "ctrl.p_cmd")) < 1e-3 and abs(g(b, "ctrl.q_cmd")) < 1e-3 and (w & (1 << 12)), "mat PQCmd: p_cmd %.0f, warn 0x%X" % (g(b, "ctrl.p_cmd"), w))
        b.step_ms(300)
        S.check(abs(g(b, "ctrl.p_r")) < 500.0 and b.state() == "RUN", "P khong ve 0 / may dung: %.0f W, %s" % (g(b, "ctrl.p_r"), b.state()))
        b.pq = (50.0, 20.0); b.step_ms(500)
        S.check(g(b, "ctrl.p_r") > 49000.0 and not (int(g(b, "prot.warn")) & (1 << 12)), "co lenh lai ma khong chay tiep")
        return "mat PQCmd > 500 ms: P, Q ve 0 theo doc + canh bao PQ_CMD_LOST, van RUN; co lenh lai thi chay tiep"

    def cmd_range():
        b = run_bench(1); b.pq = (80.0, 45.0); b.step_ms(300)
        S.check(abs(g(b, "can.p_set") - 50000.0) < 1 and abs(g(b, "can.q_set") - 30000.0) < 1 and (int(g(b, "prot.warn")) & 16), "kep lenh: P %.0f Q %.0f" % (g(b, "can.p_set"), g(b, "can.q_set")))
        return "PSet 80 kW, QSet 45 kvar -> kep 50 kW / 30 kvar + canh bao CMD_RANGE"

    def bus_window():
        b = run_bench(1); b.pq = (50.0, 0.0); b.step_ms(500)
        b.v_force = 1150.0; b.step_ms(100); p1 = g(b, "ctrl.idref") * -1.5 * VD
        S.check(abs(p1 - 25000.0) < 1500.0 and (int(g(b, "prot.warn")) & (1 << 11)), "bus 1150 V: P thuc %.0f W (mong doi 25 kW), warn 0x%X" % (p1, int(g(b, "prot.warn"))))
        b.v_force = 1170.0; b.step_ms(100); p2 = g(b, "ctrl.idref") * -1.5 * VD
        S.check(abs(p2 + 25000.0) < 1500.0 and b.state() == "RUN", "bus 1170 V: P thuc %.0f W (mong doi -25 kW)" % p2)
        b.v_force = 1100.0; b.pq = (-50.0, 0.0); b.step_ms(600)
        b.v_force = 1030.0; b.step_ms(100); p3 = g(b, "ctrl.idref") * -1.5 * VD
        S.check(abs(p3 - 25000.0) < 1500.0 and b.state() == "RUN", "bus 1030 V khi dang xa: P thuc %.0f W (mong doi +25 kW)" % p3)
        b.v_force = 1100.0; b.step_ms(100)
        S.check(not (int(g(b, "prot.warn")) & (1 << 11)), "canh bao PQ_BUS_LIMIT khong tu xoa")
        return "lenh sac 50 kW: bus 1150 V -> bop con %.0f kW, 1170 V -> dao thanh %.0f kW; lenh xa: bus 1030 V -> dao thanh %+.0f kW" % (p1 / 1e3, p2 / 1e3, p3 / 1e3)

    def current_share():
        vd = 342.0 * math.sqrt(2.0 / 3.0); idx = 50000.0 / (1.5 * vd); iqx = 30000.0 / (1.5 * vd)
        b = run_bench(1, vll=342.0); b.pq = (50.0, 30.0); b.step_ms(600)
        idr, iqr = g(b, "ctrl.idref"), g(b, "ctrl.iqref")
        S.check(abs(idr + idx) < 2.0 and abs(abs(iqr) - math.sqrt(135.0 ** 2 - idr ** 2)) < 1.5, "uu tien P: id %.1f iq %.1f" % (idr, iqr))
        b2 = Bench(vll=342.0); b2.fw.set("par.app_mode", 1); b2.fw.set("par.q_prio", 1); b2.boot(); b2.start(); b2.pq = (50.0, 30.0); b2.step_ms(600)
        id2, iq2 = g(b2, "ctrl.idref"), g(b2, "ctrl.iqref")
        S.check(abs(iq2 + iqx) < 2.0 and abs(abs(id2) - math.sqrt(135.0 ** 2 - iq2 ** 2)) < 1.5, "uu tien Q: id %.1f iq %.1f" % (id2, iq2))
        for a_, c_ in ((idr, iqr), (id2, iq2)):
            S.check(math.hypot(a_, c_) <= 135.5, "tong dong dat %.1f A vuot 135 A" % math.hypot(a_, c_))
        return "luoi 342 V, 50 kW + 30 kvar can %.0f A > 135 A: uu tien P -> id %.0f / iq %.0f A; uu tien Q -> id %.0f / iq %.0f A" % (math.hypot(idx, iqx), idr, iqr, id2, iq2)

    def stop_ramp():
        b = run_bench(1); b.pq = (50.0, 0.0); b.step_ms(500)
        b.cmd["Run"] = 0; b.step_ms(120)
        S.check(b.state() in ("STOPPING", "DISCHARGE", "STANDBY"), "khong dung: %s" % b.state())
        t = b.run_until(lambda: b.state() == "STANDBY", 15000)
        S.check(t is not None and not b.fw.faults(), "dung khong sach: %s %s" % (b.state(), b.fw.fault_names()))
        return "lenh dung khi dang sac 50 kW: lenh P ve 0, khoa xung, ve STANDBY sau %d ms, khong loi" % (t + 120)

    S.run("QSet o ung dung giu bus", q_in_bus_mode)
    S.run("PSet o ung dung P/Q", p_follow)
    S.run("gioi han cua tram van co hieu luc", station_limits)
    S.run("mat ban tin PQCmd", cmd_lost)
    S.run("kep lenh ngoai dai", cmd_range)
    S.run("cua so ap bus", bus_window)
    S.run("chia gioi han dong giua P va Q", current_share)
    S.run("dung may khi dang mang tai", stop_ramp)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
