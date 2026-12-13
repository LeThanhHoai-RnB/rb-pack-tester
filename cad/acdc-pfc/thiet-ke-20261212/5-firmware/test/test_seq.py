"""test_seq.py - test don vi may trang thai va trinh tu (ma C that, mo hinh hanh vi 1 ms cho contactor / bus)."""
import sys
from afe_host import Bench, FAULT, DO_K1, DO_K2, DO_K3, DO_K4, DO_K5, DO_K6
from tkit import Suite

def names(b): return [s for _, s in b.trace]
def t_of(b, st): return next(t for t, s in b.trace if s == st)

def expect_fault(S, b, code, where=None):
    b.step_ms(1)                                   # tac vu 1 ms bao loi -> ngat ke tiep (31 us) khoa xung
    f = b.fw.fault_names()
    S.check(b.state() == "FAULT", "khong vao FAULT (dang %s)" % b.state())
    S.check(code in f, "mong doi %s, co %s" % (code, f))
    S.check(int(b.fw.get("first_fault")) == FAULT[code], "FirstFault = %d, mong doi %s" % (int(b.fw.get("first_fault")), code))
    S.check((b.dout & 0x1E) == 0 and not ((b.dout & 0x20) and ((b.dout & 1) or b.aux[3] or b.aux[4])) and not b.pwm, "o FAULT phai nha K2..K5 va khoa xung; K6 chi duoc dong khi K1, K3, K4 da mo (dout=0x%X)" % b.dout)
    if where: S.check(int(b.fw.get("seq.state_at_fault")) == where, "StateAtFault sai")

def main():
    S = Suite("test_seq")

    def normal():
        b = Bench(); t_boot = b.boot()
        S.check(t_boot is not None, "khong ra khoi INIT")
        # ghi lai thu tu dong cat
        edges = []; last = [0]
        def watch():
            d = b.dout & 0x3F
            if d != last[0]: edges.append((b.t_ms, d, b.pwm)); last[0] = d
            return b.state() in ("RUN", "FAULT")
        b.cmd["Run"] = 1; b.run_until(watch, 20000)
        for _ in range(3): b.step_ms(1); watch()
        S.check(b.state() == "RUN", "khong toi RUN: %s %s" % (b.state(), b.fw.fault_names()))
        want = ["INIT", "STANDBY", "PRECHG_AC", "CLOSE_K1", "BUS_RAMP", "PRECHG_DC", "CLOSE_DC", "RUN"]
        S.check(names(b) == want, "chuoi trang thai %s" % names(b))
        seq = [d for _, d, _ in edges]
        want_d = [DO_K2, DO_K2 | DO_K1, DO_K1, DO_K1 | DO_K4 | DO_K5,
                  DO_K1 | DO_K4 | DO_K5 | DO_K3, DO_K1 | DO_K4 | DO_K3]
        S.check(seq == want_d, "thu tu contactor %s" % [hex(x) for x in seq])
        S.check(all(p == 0 for _, d, p in edges if d & DO_K2), "co xung khi K2 con dong")
        S.check(abs(b.v - 880.0) < 5 and int(b.fw.get("seq.ready")) == 1, "bus %.0f V" % b.v)
        tt = {s: t_of(b, s) - t_of(b, "PRECHG_AC") for s in want[2:]}
        return "INIT %d ms; tu lenh chay: K1 %d, bat xung %d, nap DC %d, K3 %d, RUN %d ms; bus %.0f V" % (
            t_boot, tt["CLOSE_K1"], tt["BUS_RAMP"], tt["PRECHG_DC"], tt["CLOSE_DC"], tt["RUN"], b.v)

    def stop_discharge():
        b = Bench(); b.boot(); b.start(); b.step_ms(200)
        t0 = b.t_ms; b.cmd["Run"] = 0
        t = b.run_until(lambda: b.state() == "STANDBY", 15000)
        S.check(t is not None, "khong ve STANDBY: %s %s" % (b.state(), b.fw.fault_names()))
        S.check(names(b)[-3:] == ["STOPPING", "DISCHARGE", "STANDBY"], "chuoi dung %s" % names(b)[-4:])
        S.check(b.v < 60.0, "bus con %.0f V" % b.v)
        td = b.trace[-1][0] - b.trace[-2][0]
        S.check(td <= 5000, "xa mat %d ms > 5 s" % td)
        return "dung mat %d ms, rieng xa bus %d ms (yeu cau <= 5000), bus cuoi %.0f V" % (t, td, b.v)

    def restart_lock():
        b = Bench(); b.boot(); b.start(); b.cmd["Run"] = 0
        b.run_until(lambda: b.state() == "STANDBY", 15000)
        b.cmd["Run"] = 1; b.step_ms(500)
        S.check(b.state() == "STANDBY" and int(b.fw.get("prot.warn")) & 32, "phai cho nguoi dien tro (warn 0x%X, %s)" % (int(b.fw.get("prot.warn")), b.state()))
        t = b.run_until(lambda: b.state() != "STANDBY", 12000)
        S.check(t is not None and b.state() == "PRECHG_AC", "khong khoi dong lai sau khi het thoi gian cho")
        tl = int(b.fw.get("par.restart_lock_ms"))
        return "khoi dong lai bi giu toi khi du %d ms tu luc ngat luoi" % tl

    def ss_ac_dead():
        b = Bench(); b.boot(); b.fail["k2"] = True; b.start()
        expect_fault(S, b, "SS_AC")
        return "K2 khong dong: loi sau %d ms tu lenh chay" % (b.trace[-1][0] - t_of(b, "PRECHG_AC"))

    def k2_slow():
        out = []
        for ms in (30, 100, 150):
            b = Bench(); b.boot(); b.k2_close_ms = ms; b.start()
            S.check(b.state() == "RUN", "K2 dong %d ms: %s %s" % (ms, b.state(), b.fw.fault_names()))
            out.append("%d ms -> RUN" % ms)
        b = Bench(); b.boot(); b.k2_close_ms = 100; b.fw.set("par.ss_ac_dead_ms", 100); b.start()
        S.check("SS_AC" in b.fw.fault_names(), "doi chung nguong 100 ms ma khong bao SS_AC")
        return "K2 (3RT2018) dong cham: " + ", ".join(out) + " voi nguong %d ms; doi chung nguong 100 ms + K2 100 ms -> SS_AC" % 300

    def ss_ac_timeout():
        b = Bench(); b.boot(); b.pre_ac_factor = 0.85; b.start()
        expect_fault(S, b, "SS_AC")
        return "bus chi len %.0f V (< 90 %% dinh): loi sau %d ms" % (b.v, b.trace[-1][0] - t_of(b, "PRECHG_AC"))

    def k1_fb():
        # K1 co tiep diem phu (mac dinh): khong dong / dut day -> K1_FB
        b = Bench(); b.boot(); b.fail["k1_aux"] = True; b.start()
        expect_fault(S, b, "K1_FB")
        # tuy chon khong tiep diem phu (k1_aux_en = 0): K1 khong dong thi sau khi K2 mo bus khong nang len duoc
        b = Bench(); b.fw.set("par.k1_aux_en", 0); b.k1_has_aux = False; b.boot(); b.fail["k1_aux"] = True; b.start()
        S.check(b.state() == "FAULT" and ("BUS_RAMP" in b.fw.fault_names() or "BUS_UV" in b.fw.fault_names()), "K1 khong dong ma khong bao loi: %s %s" % (b.state(), b.fw.fault_names()))
        return "K1 khong dong: K1_FB; voi k1_aux_en = 0: %s sau %d ms tu lenh dong K1" % (b.fw.fault_names(), b.trace[-1][0] - t_of(b, "CLOSE_K1"))

    def k1_weld_aux():
        # K1 dinh: sau lenh mo, tiep diem phu van bao dong -> K1_FB, khong dong K6
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        b.fail["k1_weld"] = True; b.cmd["Run"] = 0
        k6 = 0
        for _ in range(3000):
            b.step_ms(1); k6 += 1 if (b.dout & 0x20) else 0
        S.check("K1_FB" in b.fw.fault_names() and b.state() == "FAULT", "K1 dinh: %s %s" % (b.state(), b.fw.fault_names()))
        S.check(k6 == 0, "K1 dinh ma K6 van dong %d ms (dien tro xa noi vao luoi chinh luu)" % k6)
        return "K1 dinh khi dung: K1_FB, K6 khong dong (0 ms)"

    def k1_reclose():
        b = Bench(); b.fw.set("par.restart_lock_ms", 0); b.boot(); b.start(); b.step_ms(300)
        b.cmd["Run"] = 0; b.run_until(lambda: not (b.dout & 1), 5000); t0 = b.t_ms if hasattr(b, "t_ms") else None
        n = 0; b.cmd["Run"] = 1
        while not (b.dout & 1) and n < 20000: b.step_ms(1); n += 1
        S.check(5000 <= n < 20000, "K1 duoc lenh dong lai sau %d ms (yeu cau >= 5000)" % n)
        return "lenh K1 ha roi nang lai: cach nhau %d ms (>= 5000)" % n


    def bus_ramp():
        b = Bench(); b.boot(); b.fail["no_boost"] = True; b.start()
        expect_fault(S, b, "BUS_RAMP")
        return "bus dung o %.0f V: loi sau %d ms" % (b.v, b.trace[-1][0] - t_of(b, "BUS_RAMP"))

    def ss_dc():
        b = Bench(); b.boot(); b.fail["k5"] = True; b.start()
        expect_fault(S, b, "SS_DC")
        return "K5 khong dong: loi sau %d ms" % (b.trace[-1][0] - t_of(b, "PRECHG_DC"))

    def k4_fb():
        b = Bench(); b.boot(); b.fail["k4_aux"] = True; b.start()
        expect_fault(S, b, "KDC_FB")
        return "K4 khong bao dong: loi sau %d ms" % (b.trace[-1][0] - t_of(b, "PRECHG_DC"))

    def k3_fb():
        b = Bench(); b.boot(); b.fail["k3_aux"] = True; b.start()
        expect_fault(S, b, "KDC_FB")
        return "K3 khong bao dong: loi sau %d ms" % (b.trace[-1][0] - t_of(b, "CLOSE_DC"))

    def k3_weld():
        b = Bench(); b.boot(); b.start(); b.step_ms(100); b.fail["k3_weld"] = True; b.cmd["Run"] = 0
        b.run_until(lambda: b.state() in ("FAULT", "STANDBY"), 5000)
        expect_fault(S, b, "KDC_FB")
        return "K3 dinh khi dung: bao loi KDC_FB, K1 da duoc nha (dout=0x%X)" % (b.dout & 0x3F)

    def dump_ms(b, n, vmin=700.0):
        """Chay n ms, dem so ms dien tro xa noi vao bus (K6 hut) khi bus > vmin."""
        k = 0
        for _ in range(n):
            b.step_ms(1)
            if (b.dout & 0x20) and b.v > vmin: k += 1
        return k

    def fault_weld_shared_bus():
        # mo-dun vao FAULT khi K3 dinh va bus DC chung van duoc mo-dun khac giu 880 V
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        b.fail["k3_weld"] = True; b.v_force = 880.0; b.epo_ok = False
        k = dump_ms(b, 3000)
        expect_fault(S, b, "EPO")
        S.check(k == 0, "dien tro xa nam tren bus chung %d ms (K3 con bao dong)" % k)
        S.check("KDC_FB" in b.fw.fault_names(), "khong bao dinh tiep diem: %s" % b.fw.fault_names())
        b.fail["k3_weld"] = False; b.v_force = None; b.epo_ok = True; b.step_ms(300)     # K3 nha that: duoc xa
        r = b.run_until(lambda: b.v < 60.0, 12000)
        S.check(r is not None, "K3 da mo ma khong xa bus (con %.0f V)" % b.v)
        return "FAULT khi K3 dinh + bus chung 880 V: dien tro xa noi vao bus 0 ms, bao KDC_FB; K3 mo thi xa binh thuong"

    def fault_fed_bus_no_aux():
        # tiep diem chinh dinh nhung tiep diem phu van bao mo (khong phai loai guong): bus khong tut khi xa
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        b.v_force = 880.0; b.epo_ok = False
        k = dump_ms(b, 5000)
        S.check(int(b.fw.get("seq.dis_hold")) == 1 and "DISCHARGE" in b.fw.fault_names(), "khong phat hien bus bi nuoi: %s" % b.fw.fault_names())
        S.check(k <= 600, "dien tro xa nam tren bus dang bi nuoi %d ms (cho phep <= 600)" % k)
        # xoa loi khi bus van bi nuoi: thu xa lai dung 1 cua so roi ngat tiep
        b.epo_ok = True; b.cmd["Run"] = 0; b.step_ms(250); b.cmd["FaultReset"] = 1
        k2 = dump_ms(b, 4000); b.cmd["FaultReset"] = 0
        S.check(b.state() == "FAULT" and k2 <= 600, "sau khi xoa loi: %s, xa %d ms" % (b.state(), k2))
        return "bus bi nuoi ma tiep diem phu bao mo: ngat dien tro xa sau %d ms + loi DISCHARGE; xoa loi thi thu lai %d ms roi ngat" % (k, k2)

    def discharge_try_limit():
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        nmax = int(b.fw.get("par.discharge_try_max"))
        b.v_force = 880.0; b.epo_ok = False
        ks = [dump_ms(b, 3000)]
        b.epo_ok = True; b.cmd["Run"] = 0
        def reset(n=3000):
            b.cmd["FaultReset"] = 0; b.step_ms(250); b.cmd["FaultReset"] = 1; k = dump_ms(b, n); b.cmd["FaultReset"] = 0; return k
        for _ in range(nmax + 2): ks.append(reset())
        tried = [k for k in ks if k > 0]
        S.check(len(tried) == nmax and all(k <= 600 for k in tried), "so lan thu %s (cho phep %d lan, moi lan <= 600 ms)" % (ks, nmax))
        S.check(int(b.fw.get("seq.dis_fail_n")) == nmax and "DISCHARGE" in b.fw.fault_names() and b.state() == "FAULT", "het luot ma khong giu khoa: %s" % b.fw.fault_names())
        # het thoi gian nguoi -> duoc thu lai dung 1 lan nua
        b.fw.set("par.discharge_cool_ms", 2000); b.step_ms(2100)
        S.check(int(b.fw.get("seq.dis_fail_n")) == 0, "het thoi gian nguoi ma bo dem khong ve 0")
        k = reset()
        S.check(0 < k <= 600, "sau thoi gian nguoi: xa %d ms" % k)
        # bus het bi nuoi: xoa loi, xa binh thuong, bo dem ve 0
        b.fw.set("par.discharge_cool_ms", 600000); b.v_force = None
        reset(6000)
        S.check(b.v < 60.0 and int(b.fw.get("seq.dis_fail_n")) == 0, "bus het bi nuoi ma khong xa duoc: %.0f V, dem %d" % (b.v, int(b.fw.get("seq.dis_fail_n"))))
        return "bus bi nuoi: thu %d lan (%s ms) roi khoa du co xoa loi; het thoi gian nguoi thi thu lai 1 lan; bus het bi nuoi -> xa binh thuong, dem ve 0" % (nmax, "/".join(str(k) for k in tried))

    def fault_k1_weld_guess():
        # K1 dinh (khong co tiep diem phu): bus bi luoi giu o muc chinh luu ~565 V -> DISCHARGE + K1_FB
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        b.v_force = 560.0; b.epo_ok = False
        k = dump_ms(b, 5000, vmin=400.0)
        S.check("DISCHARGE" in b.fw.fault_names() and "K1_FB" in b.fw.fault_names(), "bus giu 560 V: %s" % b.fw.fault_names())
        S.check(k <= 600, "dien tro xa tren bus bi luoi nuoi %d ms" % k)
        # bus bi giu o 880 V (bus DC chung): khong do cho K1
        b2 = Bench(); b2.boot(); b2.start(); b2.step_ms(300)
        b2.v_force = 880.0; b2.epo_ok = False; dump_ms(b2, 5000)
        S.check("DISCHARGE" in b2.fw.fault_names() and "K1_FB" not in b2.fw.fault_names(), "bus giu 880 V: %s" % b2.fw.fault_names())
        return "bus bi giu 560 V (muc chinh luu): DISCHARGE + K1_FB, dien tro xa noi %d ms; bus giu 880 V: chi DISCHARGE" % k

    def fault_normal_discharge():
        b = Bench(); b.boot(); b.start(); b.step_ms(300); b.epo_ok = False
        r = b.run_until(lambda: b.v < 60.0, 12000)
        S.check(r is not None and int(b.fw.get("seq.dis_hold")) == 0 and "DISCHARGE" not in b.fw.fault_names(), "xa binh thuong bi chan: %.0f V, %s" % (b.v, b.fw.fault_names()))
        return "FAULT binh thuong (K3/K4 mo duoc): bus xa xuong < 60 V sau %d ms, khong bao nham" % r

    def k1_zero_current():
        # loi khi dang chay, dong con chay 80 ms sau khi khoa xung (i_free): K1 phai giu toi khi dong ve 0
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        b.i_free = True; b.i_pk = 60.0; b.epo_ok = False; b.step_ms(2)
        held = 0; k6_bad = 0
        for _ in range(80):
            b.step_ms(1); held += 1 if (b.dout & DO_K1) else 0; k6_bad += 1 if (b.dout & DO_K6) else 0
        S.check(held == 80 and not b.pwm, "K1 bi mo khi dong con 60 A (giu %d / 80 ms)" % held)
        S.check((b.dout & 0x1E) == 0, "K2..K5 chua nha: 0x%X" % b.dout)
        b.i_pk = 0.0
        t = b.run_until(lambda: not (b.dout & DO_K1), 100)
        S.check(t is not None and t <= 12 and "K1_FB" not in b.fw.fault_names(), "dong ve 0 ma K1 khong mo dung luc: %s ms, %s" % (t, b.fw.fault_names()))
        t6 = b.run_until(lambda: bool(b.dout & DO_K6), 500)
        S.check(k6_bad == 0 and t6 is not None and t6 >= 25,   # K6 chi dong sau khi tiep diem phu K1 bao mo (mo hinh: 30 ms)
                 "K6 dong khi K1 chua mo han (som %s ms, sai %d ms)" % (t6, k6_bad))
        return "loi khi dang chay: K1 giu 80 ms khi dong con 60 A, mo %d ms sau khi dong ve 0; K6 chi dong %d ms sau lenh mo K1" % (t, t6)

    def k1_open_timeout():
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        b.i_free = True; b.i_pk = 60.0; b.epo_ok = False
        t = b.run_until(lambda: not (b.dout & DO_K1), 1000)
        S.check(t is not None and 195 <= t <= 215, "het thoi gian cho: K1 mo sau %s ms (mong doi ~200)" % t)
        b.step_ms(2); S.check("K1_FB" in b.fw.fault_names(), "mo K1 khi con dong ma khong bao loi: %s" % b.fw.fault_names())
        return "dong khong ve 0: K1 van mo sau %d ms va bao K1_FB (mo duoi dong)" % t

    def k1_stop_order():
        b = Bench(); b.boot(); b.start(); b.step_ms(300); b.cmd["Run"] = 0
        ev = {}
        def w():
            for name, cond in (("pwm_off", not b.pwm), ("k3_cmd_off", not (b.dout & DO_K3)), ("k3_open", not b.aux[3]), ("k1_cmd_off", not (b.dout & DO_K1)), ("k6_on", bool(b.dout & DO_K6))):
                if cond and name not in ev: ev[name] = b.t_ms
            return b.state() == "STANDBY" and not (b.dout & DO_K6)
        r = b.run_until(w, 12000)
        S.check(r is not None and b.v < 41.0, "khong ve STANDBY / K6 nha khi bus con %.1f V (cho phep < 40 V + sai so do 1 V)" % b.v)
        S.check(ev["pwm_off"] <= ev["k3_open"] <= ev["k1_cmd_off"] < ev["k6_on"], "thu tu sai: %s" % ev)
        S.check(ev["k6_on"] - ev["k1_cmd_off"] >= 25, "K6 dong qua som sau lenh mo K1: %d ms" % (ev["k6_on"] - ev["k1_cmd_off"]))
        b.cmd["Run"] = 1; b.step_ms(5)
        return "dung binh thuong: khoa xung -> K3/K4 mo -> K1 mo (+%d ms) -> K6 dong (+%d ms) -> K6 nha khi bus %.0f V" % (ev["k1_cmd_off"] - ev["k3_open"], ev["k6_on"] - ev["k1_cmd_off"], b.v)

    def no_start_while_discharging():
        b = Bench(); b.boot(); b.start(); b.step_ms(300); b.cmd["Run"] = 0
        b.run_until(lambda: b.state() == "STANDBY", 12000)
        S.check(bool(b.dout & DO_K6) and b.v > 40.0, "ve STANDBY ma khong con xa (bus %.0f V)" % b.v)
        b.fw.set("seq.t_restart", 10 ** 6); b.cmd["Run"] = 1; b.step_ms(250)          # lenh CAN gui moi 100 ms
        S.check(b.state() == "STANDBY" and (int(b.fw.get("prot.warn")) & 4), "khoi dong khi K6 con dong: %s" % b.state())
        b.run_until(lambda: b.state() != "STANDBY", 5000)
        S.check(b.state() == "PRECHG_AC" and not (b.dout & DO_K6) and b.v < 41.0, "roi STANDBY khi bus %.0f V, dout 0x%X" % (b.v, b.dout))
        return "lenh chay khi dang xa not (60 -> 40 V): cho K6 nha (bus %.0f V) roi moi nap" % b.v

    def discharge_fail():
        b = Bench(); b.boot(); b.start(); b.fail["k6_stuck"] = True; b.cmd["Run"] = 0
        b.run_until(lambda: b.state() in ("FAULT", "STANDBY"), 20000)
        expect_fault(S, b, "DISCHARGE")
        return "ro-le xa khong dong: bus con %.0f V sau %d ms -> loi" % (b.v, int(b.fw.get("par.discharge_timeout_ms")))

    def abort_precharge():
        b = Bench(); b.boot(); b.cmd["Run"] = 1
        b.run_until(lambda: b.state() == "PRECHG_AC", 3000); b.step_ms(200); b.cmd["Run"] = 0
        t = b.run_until(lambda: b.state() == "STANDBY", 15000)
        S.check(t is not None and b.fw.faults() == 0, "huy khoi dong khong ve STANDBY sach: %s %s" % (b.state(), b.fw.fault_names()))
        return "bo lenh chay giua luc nap AC: ve STANDBY sau %d ms, khong loi" % t

    def reset_rules():
        b = Bench(); b.boot(); b.start(); b.epo_ok = False; b.step_ms(5)
        expect_fault(S, b, "EPO")
        b.epo_ok = True
        b.cmd["FaultReset"] = 1; b.step_ms(400)                      # Run van = 1 -> khong duoc xoa
        S.check(b.state() == "FAULT", "xoa loi khi Run = 1")
        b.cmd["FaultReset"] = 0; t = b.reset_fault()
        S.check(t is not None and b.fw.faults() == 0, "khong xoa duoc loi: %s" % b.fw.fault_names())
        b.step_ms(1000)
        S.check(b.state() == "STANDBY", "tu khoi dong lai sau khi xoa loi")
        return "Run = 1: khong xoa; Run = 0 + suon len FaultReset: ve STANDBY, khong tu chay lai"

    def epo_run():
        b = Bench(); b.boot(); b.start(); b.step_ms(100); b.epo_ok = False; b.step_ms(1)
        S.check((b.dout & 0x1E) == 0 and not ((b.dout & 0x20) and ((b.dout & 1) or b.aux[3] or b.aux[4])) and int(b.fw.get("pwm_req")) == 0, "sau 1 ms mat EPO: dout=0x%X pwm_req=%d" % (b.dout, int(b.fw.get("pwm_req"))))
        k, pwm, _ = b.fw.fast_synth(b.syn, 2, 0)
        S.check(not pwm, "ngat ke tiep chua khoa xung")
        expect_fault(S, b, "EPO", 7)
        return "mat EPO khi RUN: tac vu 1 ms nha moi cuon day + bo yeu cau xung; xung tat trong 2 ngat ke tiep (62 us)"

    def grid_inhibit():
        b = Bench(vll=300.0); b.boot(); b.cmd["Run"] = 1; b.step_ms(3000)
        S.check(b.state() == "STANDBY" and b.fw.faults() == 0, "luoi 300 V: %s %s" % (b.state(), b.fw.fault_names()))
        S.check(int(b.fw.get("prot.warn")) & 4, "thieu canh bao START_INHIBIT")
        b.set_grid(vll=400.0); t = b.run_until(lambda: b.state() == "RUN", 20000)
        S.check(t is not None, "luoi tot lai ma khong khoi dong")
        return "luoi 300 V: khong khoi dong, khong loi; luoi ve 400 V: tu khoi dong (lenh chay van giu)"

    def addr0():
        b = Bench(addr=0); b.run_until(lambda: b.state() == "FAULT", 4000)
        S.check("ADDR" in b.fw.fault_names(), "dia chi 0: %s" % b.fw.fault_names())
        S.check(not b.rx, "dia chi 0 ma van phat CAN")
        return "DIP = 0: loi ADDR, khong phat ban tin nao"

    def live_bus():
        b = Bench(); b.ext_bus_v = 876.0; b.boot(); b.start()
        S.check(b.state() == "RUN", "bus chung co dien san: %s %s" % (b.state(), b.fw.fault_names()))
        return "bus DC chung da co 876 V: nap DC %d ms roi dong K3" % (t_of(b, "CLOSE_DC") - t_of(b, "PRECHG_DC"))

    def hw_latch_boot():
        b = Bench(); b.hw_latch = True; b.fail["latch_stuck"] = True
        b.run_until(lambda: b.state() == "FAULT", 5000)
        S.check("HW_TRIP" in b.fw.fault_names(), "chot cung khong xoa duoc luc khoi dong: %s" % b.fw.fault_names())
        b2 = Bench(); b2.hw_latch = True; t = b2.boot()
        S.check(t is not None, "chot cung xoa duoc ma khong ra khoi INIT")
        return "chot ket: loi HW_TRIP sau %d ms; chot xoa duoc bang FLT_RST#: vao STANDBY sau %d ms" % (b.trace[-1][0], t)

    for title, fn in (("khoi dong binh thuong INIT -> RUN", normal), ("dung co xa", stop_discharge), ("khoa khoi dong lai", restart_lock),
                      ("nap AC: K2 khong dong", ss_ac_dead), ("nap AC: K2 dong cham (contactor)", k2_slow), ("nap AC: qua thoi gian", ss_ac_timeout), ("K1 khong co tiep diem phu", k1_fb),
                      ("nang bus that bai", bus_ramp), ("nap DC: K5 khong dong", ss_dc), ("K4 khong co tiep diem phu", k4_fb),
                      ("K3 khong co tiep diem phu", k3_fb), ("K3 dinh tiep diem khi dung", k3_weld), ("xa bus that bai", discharge_fail), ("gioi han so lan thu xa", discharge_try_limit),
                      ("K1 chi mo khi dong ve 0 (loi)", k1_zero_current), ("K1: het thoi gian cho dong ve 0", k1_open_timeout), ("thu tu dung: xung -> K3/K4 -> K1 -> K6", k1_stop_order), ("khong khoi dong khi dang xa", no_start_while_discharging),
                      ("FAULT: K3 dinh tren bus chung -> khong xa", fault_weld_shared_bus), ("FAULT: bus bi nuoi, tiep diem phu bao mo", fault_fed_bus_no_aux), ("FAULT: bus giu muc chinh luu -> nghi K1 dinh", fault_k1_weld_guess), ("K1 dinh: tiep diem phu", k1_weld_aux), ("K1: cho 5 s truoc khi dong lai", k1_reclose), ("FAULT: xa binh thuong", fault_normal_discharge),
                      ("huy khoi dong giua chung", abort_precharge), ("quy tac xoa loi", reset_rules), ("EPO khi dang chay", epo_run),
                      ("luoi xau: cam khoi dong", grid_inhibit), ("dia chi DIP = 0", addr0), ("bus DC chung co dien san", live_bus),
                      ("chot cung luc khoi dong", hw_latch_boot)):
        S.run(title, fn)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
