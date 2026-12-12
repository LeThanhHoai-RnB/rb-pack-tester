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
    S.check(b.dout & 0x3F == 0 and not b.pwm, "o FAULT phai nha het cuon day va khoa xung (dout=0x%X)" % b.dout)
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
        want_d = [DO_K6, DO_K6 | DO_K2, DO_K6 | DO_K2 | DO_K1, DO_K6 | DO_K1, DO_K6 | DO_K1 | DO_K4 | DO_K5,
                  DO_K6 | DO_K1 | DO_K4 | DO_K5 | DO_K3, DO_K6 | DO_K1 | DO_K4 | DO_K3]
        S.check(seq == want_d, "thu tu contactor %s" % [hex(x) for x in seq])
        S.check(all(p == 0 for _, d, p in edges if d & DO_K2), "co xung khi K2 con dong")
        S.check(abs(b.v - 1100.0) < 5 and int(b.fw.get("seq.ready")) == 1, "bus %.0f V" % b.v)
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

    def ss_ac_timeout():
        b = Bench(); b.boot(); b.pre_ac_factor = 0.85; b.start()
        expect_fault(S, b, "SS_AC")
        return "bus chi len %.0f V (< 90 %% dinh): loi sau %d ms" % (b.v, b.trace[-1][0] - t_of(b, "PRECHG_AC"))

    def k1_fb():
        b = Bench(); b.boot(); b.fail["k1_aux"] = True; b.start()
        expect_fault(S, b, "K1_FB")
        return "K1 khong bao dong: loi sau %d ms tu lenh dong K1" % (b.trace[-1][0] - t_of(b, "CLOSE_K1"))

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

    def discharge_fail():
        b = Bench(); b.boot(); b.start(); b.fail["k6_stuck"] = True; b.cmd["Run"] = 0
        b.run_until(lambda: b.state() in ("FAULT", "STANDBY"), 20000)
        expect_fault(S, b, "DISCHARGE")
        return "ro-le xa khong nha: bus con %.0f V sau %d ms -> loi" % (b.v, int(b.fw.get("par.discharge_timeout_ms")))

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
        S.check(b.dout & 0x3F == 0 and int(b.fw.get("pwm_req")) == 0, "sau 1 ms mat EPO: dout=0x%X pwm_req=%d" % (b.dout, int(b.fw.get("pwm_req"))))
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
        b = Bench(); b.ext_bus_v = 1095.0; b.boot(); b.start()
        S.check(b.state() == "RUN", "bus chung co dien san: %s %s" % (b.state(), b.fw.fault_names()))
        return "bus DC chung da co 1095 V: nap DC %d ms roi dong K3" % (t_of(b, "CLOSE_DC") - t_of(b, "PRECHG_DC"))

    def hw_latch_boot():
        b = Bench(); b.hw_latch = True; b.fail["latch_stuck"] = True
        b.run_until(lambda: b.state() == "FAULT", 5000)
        S.check("HW_TRIP" in b.fw.fault_names(), "chot cung khong xoa duoc luc khoi dong: %s" % b.fw.fault_names())
        b2 = Bench(); b2.hw_latch = True; t = b2.boot()
        S.check(t is not None, "chot cung xoa duoc ma khong ra khoi INIT")
        return "chot ket: loi HW_TRIP sau %d ms; chot xoa duoc bang FLT_RST#: vao STANDBY sau %d ms" % (b.trace[-1][0], t)

    for title, fn in (("khoi dong binh thuong INIT -> RUN", normal), ("dung co xa", stop_discharge), ("khoa khoi dong lai", restart_lock),
                      ("nap AC: K2 khong dong", ss_ac_dead), ("nap AC: qua thoi gian", ss_ac_timeout), ("K1 khong co tiep diem phu", k1_fb),
                      ("nang bus that bai", bus_ramp), ("nap DC: K5 khong dong", ss_dc), ("K4 khong co tiep diem phu", k4_fb),
                      ("K3 khong co tiep diem phu", k3_fb), ("K3 dinh tiep diem khi dung", k3_weld), ("xa bus that bai", discharge_fail),
                      ("huy khoi dong giua chung", abort_precharge), ("quy tac xoa loi", reset_rules), ("EPO khi dang chay", epo_run),
                      ("luoi xau: cam khoi dong", grid_inhibit), ("dia chi DIP = 0", addr0), ("bus DC chung co dien san", live_bus),
                      ("chot cung luc khoi dong", hw_latch_boot)):
        S.run(title, fn)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
