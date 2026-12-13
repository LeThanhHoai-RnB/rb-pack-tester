"""test_can.py - kiem afe_can.c doi chieu voi bang dinh nghia trong can/gen_dbc.py (cung nguon sinh ra file DBC)."""
import math, sys
from afe_host import Bench, ST
import gen_dbc
from tkit import Suite

def main():
    S = Suite("test_can")
    def periodic():
        b = Bench(); b.boot(); b.rx_count = {}; b.step_ms(2000)
        exp = {m[0]: 2000 // m[3] for m in gen_dbc.MESSAGES if m[2] == "RB_ACDC" and m[3] > 0}
        for k, v in exp.items():
            S.check(abs(b.rx_count.get(k, 0) - v) <= 1, "%s: %d ban tin / 2 s, mong doi %d" % (k, b.rx_count.get(k, 0), v))
        return ", ".join("%s %d" % (k, b.rx_count[k]) for k in exp)
    def status_meas():
        b = Bench(vll=400.0, f=50.0); b.boot(); b.step_ms(1500)
        st = b.rx["Status"]; ac = b.rx["MeasAC"]; info = b.rx["Info"]; vph = b.rx["Vph"]
        S.check(st["State"] == ST["STANDBY"] and st["Addr"] == 1 and st["EpoOk"] == 1 and st["GridOk"] == 1 and st["PllLock"] == 1, "Status sai: %s" % st)
        S.check(abs(ac["Vll"] - 400.0) < 2.0 and abs(ac["Freq"] - 50.0) < 0.05, "MeasAC sai: %s" % ac)
        S.check(abs(vph["Va"] - 230.9) < 1.5, "Vph sai: %s" % vph)
        S.check(info["PRated"] == 50.0 and info["VbusNom"] == 1100.0 and info["AddrEcho"] == 1, "Info sai: %s" % info)
        S.check(abs(st["PAvail"] - 50.0) < 0.05, "PAvail %s" % st["PAvail"])
        return "Vll %.1f V, f %.2f Hz, Va %.1f V, PAvail %.1f kW" % (ac["Vll"], ac["Freq"], vph["Va"], st["PAvail"])
    def run_meas_dc():
        b = Bench(); b.boot(); b.start(); b.step_ms(300)
        dc = b.rx["MeasDC"]; st = b.rx["Status"]
        S.check(st["State"] == ST["RUN"] and st["Ready"] == 1 and st["PwmOn"] == 1, "Status khi chay: %s" % st)
        S.check(st["K1Cmd"] == 1 and st["K3Cmd"] == 1 and st["K4Cmd"] == 1 and st["K6Cmd"] == 0 and st["K2Cmd"] == 0 and st["K5Cmd"] == 0, "contactor: %s" % st)
        S.check(st["K1Aux"] == 1 and st["K3Aux"] == 1 and st["K4Aux"] == 1, "tiep diem phu: %s" % st)
        S.check(abs(dc["Vbus"] - 1100.0) < 3.0 and abs(dc["Vout"] - 1100.0) < 3.0, "MeasDC: %s" % dc)
        return "Vbus %.1f V, Vout %.1f V, Vnp %.1f V" % (dc["Vbus"], dc["Vout"], dc["Vnp"])
    def cmd_range():
        b = Bench(); b.boot(); b.cmd["VbusSet"] = 1300.0; b.step_ms(300)
        v = b.fw.get("can.vset"); w = int(b.fw.get("prot.warn"))
        S.check(abs(v - 1120.0) < 0.01 and (w & 16), "VbusSet 1300 -> %.1f, warn 0x%X" % (v, w))
        b.cmd["VbusSet"] = 1080.0; b.cmd["PLimRect"] = 30.0; b.cmd["Mode"] = 1; b.step_ms(300)
        S.check(abs(b.fw.get("can.vset") - 1080.0) < 0.01 and abs(b.fw.get("can.p_lim_rect") - 30000.0) < 1 and int(b.fw.get("can.mode")) == 1, "lenh hop le khong duoc nhan")
        S.check(not (int(b.fw.get("prot.warn")) & 16), "canh bao CMD_RANGE khong tu xoa")
        b.cmd["Mode"] = 3; b.cmd["VbusSet"] = 1100.0; b.step_ms(300)
        S.check(abs(b.fw.get("can.vset") - 1080.0) < 0.01, "ban tin Mode = 3 (khong hop le) phai bi bo ca ban tin")
        return "1300 V -> kep 1120 V + canh bao; Mode 3 -> bo ca ban tin"
    def wrong_id():
        b = Bench(addr=2); b.boot(); b.can_on = False
        c = dict(b.cmd); c["Run"] = 1; c["AliveCounter"] = 5
        b.fw.can_rx(gen_dbc.msg_id("Cmd", 3), gen_dbc.encode("Cmd", **c)); b.step_ms(50)
        S.check(int(b.fw.get("can.run_cmd")) == 0, "nhan lenh cua mo-dun khac")
        b.fw.can_rx(gen_dbc.msg_id("Cmd", 2), gen_dbc.encode("Cmd", **c)); b.step_ms(5)
        S.check(int(b.fw.get("can.run_cmd")) == 1, "khong nhan lenh cua chinh no")
        return "dia chi 2: bo ID 0x103, nhan ID 0x102"
    def dbc_file():
        txt = open(__import__("os").path.join(__import__("os").path.dirname(gen_dbc.__file__), "rb_acdc.dbc"), encoding="utf-8").read()
        S.check(txt == gen_dbc.gen_dbc(4), "rb_acdc.dbc khong khop gen_dbc.py - chay lai gen_dbc.py")
        n_bo = txt.count("\nBO_ "); n_sg = txt.count("\n SG_ ")
        return "rb_acdc.dbc: %d ban tin, %d tin hieu (4 mo-dun)" % (n_bo, n_sg)
    S.run("chu ky phat cac ban tin", periodic)
    S.run("Status / MeasAC / Vph / Info o STANDBY", status_meas)
    S.run("Status / MeasDC khi RUN", run_meas_dc)
    S.run("kep lenh ngoai dai, bo lenh sai", cmd_range)
    S.run("loc theo dia chi mo-dun", wrong_id)
    S.run("file DBC khop bang dinh nghia", dbc_file)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
