import math
"""test_prot.py - test don vi tung bao ve phan mem (ma C that + tin hieu tong hop). Moi test in thoi gian cat do duoc."""
import sys
from afe_host import Bench, FAULT, DO_FLT_RST
import gen_dbc
from tkit import Suite

W_DERATE, W_SLEW, W_CMD, W_ILIM, W_G_OC, W_G_OV = 1, 8, 16, 64, 128, 256


def running(**kw):
    b = Bench(**kw); b.boot(); b.start()
    if b.state() != "RUN": raise AssertionError("khong toi RUN: %s %s" % (b.state(), b.fw.fault_names()))
    b.step_ms(300)
    return b

def trip(b, code, timeout):
    return b.run_until(lambda: code in b.fw.fault_names(), timeout)

def main():
    S = Suite("test_prot")

    def must_trip(b, code, timeout, lo=None, hi=None, first=True):
        t = trip(b, code, timeout)
        S.check(t is not None, "khong cat %s trong %d ms (loi hien co: %s)" % (code, timeout, b.fw.fault_names()))
        if first: S.check(int(b.fw.get("first_fault")) == FAULT[code], "loi dau tien = %s, mong doi %s" % (gen_dbc.FAULTS.get(int(b.fw.get("first_fault"))), code))
        if lo is not None: S.check(lo <= t <= hi, "%s cat sau %d ms, ngoai khoang %d..%d" % (code, t, lo, hi))
        b.step_ms(2)
        S.check(b.state() == "FAULT" and not b.pwm and (b.dout & 0x1E) == 0 and not ((b.dout & 0x20) and ((b.dout & 1) or b.aux[3] or b.aux[4])), "sau loi: %s pwm=%d dout=0x%X" % (b.state(), b.pwm, b.dout))
        return t

    def no_trip(b, ms, what):
        b.step_ms(ms)
        S.check(b.fw.faults() == 0 and b.state() == "RUN", "%s: cat nham %s" % (what, b.fw.fault_names()))

    # ---------- dong ----------
    def sw_oc():
        b = running(); b.i_pk = 180.0; no_trip(b, 500, "180 A dinh")
        b.i_pk = 187.0; t = must_trip(b, "SW_OC", 50, 1, 2)
        return "180 A dinh / 500 ms: khong cat; 187 A: cat trong %d ms (nguong %.0f A, %d mau)" % (t, b.fw.get("par.oc_sw"), b.fw.get("par.oc_sw_n"))

    def overload():
        b = running(); b.i_pk = 127.0; no_trip(b, 12000, "90 A hieu dung")
        b.i_pk = 141.4; t = must_trip(b, "AC_OVERLOAD", 15000, 9900, 10200)
        return "90 A rms / 12 s: khong cat; 100 A rms: cat sau %d ms (nguong %.1f A, %d ms)" % (t, 0.85 * 110, b.fw.get("par.overload_ms"))

    def dc_oc():
        b = running(); b.idc = 72.0; no_trip(b, 500, "72 A DC")
        b.idc = 82.0; t = must_trip(b, "DC_OC", 1000, 95, 130)
        return "72 A: khong cat; 82 A: cat sau %d ms (nguong %.0f A, %d ms)" % (t, b.fw.get("par.idc_oc"), b.fw.get("par.idc_oc_ms"))

    def hw_trip():
        b = running(); b.i_pk = 170.0; b.step_ms(5)
        # dong 3 pha bien do 170 A: max |i| dao dong 147..170 A theo goc pha. Cho toi luc mot pha gan dinh roi moi cho chot cat
        # (ngoai thuc te chot cat dung luc dong vuot 190 A); neu khong, ket qua test phu thuoc thoi diem bat dau.
        b.run_until(lambda: abs(((math.degrees(b.ang) + 30.0) % 60.0) - 30.0) < 9.5, 10)
        b.hw_latch = True; b.fail["latch_stuck"] = True
        t = must_trip(b, "HW_TRIP", 20, 1, 1)
        g = int(b.fw.get("prot.hw_guess"))
        S.check(g & W_G_OC, "khong suy doan duoc nguyen nhan qua dong (hw_guess=0x%X)" % g)
        b.i_pk = 0.0; b.fail["latch_stuck"] = False
        saw = [False]
        b.cmd["Run"] = 0; b.step_ms(250); b.cmd["FaultReset"] = 1
        r = b.run_until(lambda: (saw.__setitem__(0, saw[0] or bool(b.dout & DO_FLT_RST)) or b.state() == "STANDBY"), 6000)
        b.cmd["FaultReset"] = 0
        S.check(r is not None and saw[0], "xoa loi: khong thay xung FLT_RST# hoac khong ve STANDBY (%s)" % b.state())
        return "chot cung: khoa xung trong %d ms, doan nguyen nhan = qua dong; xoa loi co phat xung FLT_RST#, ve STANDBY" % t

    def ff_monitor():
        b = running(); b.step_ms(300)
        d = b.rx["Diag"]; S.check(d["FfLost"] == 0 and abs(d["SlewLimit"] - 10.0) < 0.01, "binh thuong: %s" % d)
        b.idc = 30.0; b.step_ms(30)                       # Hall DC bao 26 kW ma luoi khong co cong suat
        S.check(int(b.fw.get("prot.ff_lost")) == 0, "bao som hon ff_chk_ms")
        b.step_ms(170); d = b.rx["Diag"]
        S.check(d["FfLost"] == 1 and abs(d["SlewLimit"] - 1.0) < 0.01 and (d["WarnBits32"] & (1 << 16)) and b.state() == "RUN", "Hall DC lech 26 kW: %s %s" % (d, b.state()))
        b.idc = 0.0; b.step_ms(500); S.check(b.rx["Diag"]["FfLost"] == 1, "phai chot toi khi tat xung")
        b.cmd["Run"] = 0; b.run_until(lambda: b.state() == "STANDBY", 15000); b.step_ms(200)
        S.check(b.rx["Diag"]["FfLost"] == 0, "dung roi ma van bao mat bu tai")
        b2 = Bench(); b2.boot(); b2.fw.set("par.ff_load", 0.0); b2.start(); b2.step_ms(300)
        S.check(b2.rx["Diag"]["FfLost"] == 1 and abs(b2.rx["Diag"]["SlewLimit"] - 1.0) < 0.01, "bu tai bi tat bang tham so: %s" % b2.rx["Diag"])
        return "Hall DC lech 26 kW so voi luoi: trong 200 ms bao FfLost + SlewLimit 1 MW/s, van RUN, chot toi khi dung; ff_load = 0 -> bao ngay"

    # ---------- bus ----------
    def bus_ov():
        b = running(); b.v_force = 940.0; no_trip(b, 300, "bus 940 V")
        b.v_force = 958.0; t = must_trip(b, "BUS_OV", 20, 1, 1)
        b2 = running(); b2.v_force = 910.0; b2.dv = 30.0; no_trip(b2, 60, "nua bus 470 V")
        b2.dv = 50.0; t2 = must_trip(b2, "BUS_OV", 20, 1, 1)
        return "bus 940 V: khong cat; 958 V: cat %d ms. Nua bus 470 V: khong; 480 V: cat %d ms" % (t, t2)

    def bus_uv():
        b = running(); b.v_force = 715.0; no_trip(b, 300, "bus 715 V")
        b.v_force = 690.0; t = must_trip(b, "BUS_UV", 100, 9, 13)
        return "bus 715 V: khong cat; 690 V: cat sau %d ms (nguong %.0f V, %d ms)" % (t, b.fw.get("par.vbus_uv_run"), b.fw.get("par.vbus_uv_ms"))

    def np_imbal():
        b = running(); b.dv = 30.0; no_trip(b, 500, "lech 30 V")
        b.dv = 50.0; t = must_trip(b, "NP_IMBAL", 500, 98, 105)
        return "lech diem giua 40 V: khong cat; 60 V: cat sau %d ms" % t

    # ---------- luoi ----------
    def grid_ov():
        b = running(); b.set_grid(vll=440.0); no_trip(b, 2500, "luoi 440 V")
        b.set_grid(vll=458.0); t = must_trip(b, "GRID_OV", 3000, 990, 1060)
        b2 = running(); b2.set_grid(vll=530.0); t2 = must_trip(b2, "GRID_OV", 500, 95, 150)
        return "440 V / 2.5 s: khong cat; 458 V: cat %d ms (cap 1); 530 V: cat %d ms (cap 2)" % (t, t2)

    def grid_uv():
        b = running(); b.set_grid(vll=342.0); no_trip(b, 2500, "luoi 342 V")
        b.set_grid(vll=325.0); t = must_trip(b, "GRID_UV", 3000, 990, 1060)
        b2 = running(); b2.set_grid(vll=255.0); t2 = must_trip(b2, "GRID_UV", 500, 95, 150)
        return "342 V / 2.5 s: khong cat; 325 V: cat %d ms (cap 1); 255 V: cat %d ms (cap 2)" % (t, t2)

    def grid_ov_fast():
        b = running(); b.set_grid(vll=560.0); t = must_trip(b, "GRID_OV_FAST", 50, 1, 4)
        return "bien do 140 %%: cat sau %d ms (nguong 135 %%, 2 ms)" % t

    def ramp_f(b, f_end, rate_hz_s):
        f = b.syn.f_hz; step = rate_hz_s * 1e-3 * (1 if f_end > f else -1)
        while abs(f_end - f) > abs(step):
            f += step; b.syn.f_hz = f; b.step_ms(1)
            if b.fw.faults(): return
        b.syn.f_hz = f_end

    def grid_f():
        b = running(); ramp_f(b, 51.7, 2.0); no_trip(b, 1500, "51.7 Hz")
        ramp_f(b, 52.4, 2.0); t = must_trip(b, "GRID_OF", 1000, 1, 400)
        b2 = running(); ramp_f(b2, 48.3, 2.0); no_trip(b2, 1500, "48.3 Hz")
        ramp_f(b2, 47.6, 2.0); t2 = must_trip(b2, "GRID_UF", 1000, 1, 400)
        return "51.7 / 48.3 Hz: khong cat; 52.4 Hz: cat %d ms sau khi dung doc; 47.6 Hz: %d ms (nguong +-2 Hz, 200 ms; doc 2 Hz/s khong kich ROCOF)" % (t, t2)

    def rocof():
        b = running(); t0 = b.t_ms; ramp_f(b, 51.8, 10.0); t = must_trip(b, "ISLAND", 500)
        return "tan so doi 10 Hz/s: bao ISLAND sau %d ms tu luc bat dau doi, f luc cat %.2f Hz (nguong %.0f Hz/s, %d ms)" % (
            b.t_ms - t0, b.syn.f_hz, b.fw.get("par.rocof_hz_s"), b.fw.get("par.rocof_ms"))

    def vec_jump():
        b = running(); b.syn.phase_jump = 10.0 * 3.14159 / 180; no_trip(b, 300, "nhay goc 10 do")
        b.syn.phase_jump = 40.0 * 3.14159 / 180; t = must_trip(b, "ISLAND", 100, 1, 10)
        return "nhay goc 10 do: khong cat; 40 do: cat sau %d ms (nguong %.0f do, 2 ms)" % (t, b.fw.get("par.island_jump_deg"))

    def unbal():
        b = Bench(); b.fw.set("par.grid_v_pct", 30.0); b.boot(); b.start(); b.step_ms(300)
        b.set_grid(vph=[231, 231, 200]); no_trip(b, 2500, "lech 4.7 %")
        b.set_grid(vph=[231, 231, 160]); t = must_trip(b, "GRID_UNBAL", 3000, 950, 1150)
        return "(muc dat ap 30 %%) lech 4.7 %%: khong cat; 1 pha 160 V (do duoc %.1f %%): cat sau %d ms" % (b.fw.get("prot.unbal_pct"), t)

    def phase_loss():
        b = running(); b.set_grid(vph=[231, 231, 0]); t = b.run_until(lambda: b.state() == "FAULT", 500)
        S.check(t is not None and t <= 100, "mat 1 pha khi chay: %s sau %s ms" % (b.state(), t))
        first = gen_dbc.FAULTS[int(b.fw.get("first_fault"))]
        # o STANDBY (khong co bao ve nhay goc) phai chi dung ten PHASE_LOSS va cam khoi dong
        b2 = Bench(); b2.boot(); b2.set_grid(vph=[231, 231, 0]); b2.cmd["Run"] = 1; b2.step_ms(1500)
        v = int(b2.fw.get("prot.grid_viol"))
        S.check(v & (1 << FAULT["PHASE_LOSS"]) and b2.state() == "STANDBY", "STANDBY mat pha: grid_viol=0x%X %s" % (v, b2.state()))
        return "mat pha C khi dang chay: cat sau %d ms, ma bao = %s (bao ve nhay goc tac dong truoc bo dem mat pha 60 ms); o STANDBY: nhan dung PHASE_LOSS, cam khoi dong" % (t, first)

    def grid_gone():
        b = running(); b.set_grid(vph=[0, 0, 0]); t = b.run_until(lambda: b.state() == "FAULT", 500)
        S.check(t is not None and t <= 110, "mat luoi: %s sau %s ms" % (b.state(), t))
        b.step_ms(150)
        return "mat ca 3 pha: vao FAULT sau %d ms; loi dau tien = %s; tat ca: %s" % (t, gen_dbc.FAULTS[int(b.fw.get("first_fault"))], b.fw.fault_names())

    def phase_seq():
        b = Bench(); b.syn.seq = -1.0; b.step_ms(3000); b.cmd["Run"] = 1; b.step_ms(2000)
        v = int(b.fw.get("prot.grid_viol"))
        S.check(v & (1 << FAULT["PHASE_SEQ"]), "khong phat hien nguoc thu tu pha (grid_viol=0x%X)" % v)
        S.check(b.state() == "STANDBY" and not (b.dout & 0x1F), "nguoc pha ma van khoi dong: %s" % b.state())
        return "nguoc thu tu pha: phat hien (grid_viol = 0x%X), khong cho khoi dong, khong dong contactor nao" % v

    # ---------- nhiet, quat ----------
    def temp():
        b = running(); b.temps = [85.0, 40.0, 40.0]; b.step_ms(1500)
        d = b.fw.get("prot.derate"); lim = b.fw.get("ctrl.id_lim_rect")
        S.check(b.fw.faults() == 0 and int(b.fw.get("prot.warn")) & W_DERATE and 0.70 < d < 0.80, "85 do C: derate %.2f, loi %s" % (d, b.fw.fault_names()))
        t0 = b.t_ms; b.temps = [95.0, 40.0, 40.0]; t = must_trip(b, "OVERTEMP", 6000, 2000, 2500)
        return "85 do C: giam con %.0f %% (gioi han id %.0f A), khong cat; 95 do C: cat sau %d ms (gom bo loc 100 ms + %d ms)" % (
            d * 100, lim, t, b.fw.get("par.t_trip_ms"))

    def ntc():
        b = running(); b.ntc_raw = [4095, 2048, 2048]; t = must_trip(b, "NTC", 3000, 990, 1010)
        b2 = running(); b2.ntc_raw = [0, 2048, 2048]; t2 = must_trip(b2, "NTC", 3000, 990, 1010)
        S.check(abs(b.fw.L.h_ntc(2048) - 25.0) < 0.5, "NTC giua thang = %.1f do C" % b.fw.L.h_ntc(2048))
        return "NTC ho mach: cat %d ms; ngan mach: %d ms; ADC 2048 -> %.1f do C" % (t, t2, b.fw.L.h_ntc(2048))

    def fan():
        b = running(); b.fan_rpm = 0.0; t = must_trip(b, "FAN", 8000, 4990, 5010)
        return "quat dung khi dang chay: cat sau %d ms" % t

    # ---------- he thong ----------
    def can_timeout():
        b = running(); b.can_on = False; t = must_trip(b, "CAN_TIMEOUT", 1500, 400, 610)
        b2 = running(); b2.can_on = False
        frame = gen_dbc.encode("Cmd", Run=1, FaultReset=0, Mode=0, AliveCounter=5, VbusSet=0.0, PLimRect=6553.5, PLimRegen=6553.5)
        def frozen():
            if b2.t_ms % 100 == 0: b2.fw.can_rx(gen_dbc.msg_id("Cmd", 1), frame)
            return "CAN_TIMEOUT" in b2.fw.fault_names()
        t2 = b2.run_until(frozen, 1500)
        S.check(t2 is not None, "bo dem song dung ma khong bao loi")
        return "mat lenh: cat sau %d ms; van co ban tin nhung AliveCounter dung yen: cat sau %d ms" % (t, t2)

    def overrun():
        b = running(); k = 0
        while "TASK_OVERRUN" not in b.fw.fault_names() and k < 2000: b.fw.fast_synth(b.syn, 1, 0); k += 1
        S.check(k < 2000 and k >= 320, "tac vu cham treo: phat hien sau %d mau" % k)
        b2 = running(); n = 0
        while "TASK_OVERRUN" not in b2.fw.fault_names() and n < 50: b2.step_ms(1, fast=False); n += 1
        S.check(n < 50, "ngat nhanh dung ma khong bao loi")
        return "tac vu 1 ms treo: ngat tu khoa xung sau %d mau (%.1f ms); ngat 32 kHz dung: tac vu cham bao sau %d ms" % (k, k / 32.0, n)

    def slew_warn():
        b = running()
        b.fw.set("par.ff_chk_w", 0.0)     # ban thu nay chi dat dong DC, khong co cong suat luoi tuong ung: tat giam sat bu tai
        for k in range(50): b.idc = 9.09 * 0.9 * (k + 1) / 10.0 if k < 50 else b.idc; b.step_ms(1)       # ~0.9 MW/s .. kiem khong canh bao
        w9 = int(b.fw.get("prot.warn")) & W_SLEW
        S.check(not w9, "doc 0.9 MW/s ma da canh bao")
        for k in range(50): b.idc = 40.9 * (49 - k) / 50.0; b.step_ms(1)
        b.step_ms(300)
        for k in range(5): b.idc = 9.09 * (k + 1); b.step_ms(1)                                            # 10 MW/s toi 50 kW
        b.step_ms(20); w1 = int(b.fw.get("prot.warn")) & W_SLEW
        b.idc = 0.0; b.step_ms(1500); w0 = int(b.fw.get("prot.warn")) & W_SLEW
        b.idc = 45.5; b.step_ms(20); w2 = int(b.fw.get("prot.warn")) & W_SLEW
        S.check(not w1, "doc 10 MW/s ma da canh bao"); S.check(not w0, "canh bao khong tu xoa"); S.check(w2, "buoc 50 kW tuc thi ma khong canh bao")
        S.check(b.fw.faults() == 0, "canh bao doc tai khong duoc cat may: %s" % b.fw.fault_names())
        return "tai len 50 kW voi doc 10 MW/s: khong canh bao; buoc 50 kW tuc thi: co canh bao LOAD_SLEW, khong cat"

    def selftest():
        b = Bench(); b.syn.i_dc_ofs = 40.0; b.run_until(lambda: b.state() == "FAULT", 5000)
        S.check("SELFTEST" in b.fw.fault_names(), "offset 40 A khong bi bat: %s %s" % (b.state(), b.fw.fault_names()))
        b2 = Bench(); b2.syn.i_dc_ofs = 10.0; t = b2.boot(); S.check(t is not None, "offset 10 A bi tu choi")
        o = b2.fw.get("scale.offset[0]")
        return "offset cam bien dong 40 A (124 buoc ADC): loi SELFTEST; 10 A: chap nhan, offset hoc duoc %.1f buoc (mong doi %.1f)" % (o, 2048 + 10 / 0.32227)

    def modes():
        b = running(); r0 = b.fw.get("ctrl.id_lim_rect"); g0 = b.fw.get("ctrl.id_lim_regen")
        b.cmd["PLimRect"] = 25.0; b.cmd["PLimRegen"] = 10.0; b.step_ms(300)
        r1 = b.fw.get("ctrl.id_lim_rect"); g1 = b.fw.get("ctrl.id_lim_regen")
        S.check(0.45 < r1 / r0 < 0.55 and 0.17 < g1 / g0 < 0.23, "gioi han cong suat: %.1f/%.1f A -> %.1f/%.1f A" % (r0, g0, r1, g1))
        b.cmd["Mode"] = 1; b.step_ms(300); g2 = b.fw.get("ctrl.id_lim_regen"); r2 = b.fw.get("ctrl.id_lim_rect")
        b.cmd["Mode"] = 2; b.step_ms(300); g3 = b.fw.get("ctrl.id_lim_regen"); r3 = b.fw.get("ctrl.id_lim_rect")
        S.check(g2 < 3.0 and r2 > 10.0, "che do chi chinh luu: gioi han %.1f / %.1f A" % (r2, g2))
        S.check(r3 < 3.0 and g3 > 10.0, "che do chi tra luoi: gioi han %.1f / %.1f A" % (r3, g3))
        b.cmd["VbusSet"] = 1300.0; b.step_ms(300)
        S.check(abs(b.fw.get("ctrl.vref_target") - b.fw.get("par.vdc_set_max")) < 0.5 and int(b.fw.get("prot.warn")) & W_CMD, "VbusSet 1300 V khong bi kep")
        S.check(b.fw.faults() == 0, "loi %s" % b.fw.fault_names())
        return "mac dinh %.0f / %.0f A; PLim 25 / 10 kW -> %.0f / %.0f A; chi chinh luu -> tra luoi %.1f A; chi tra luoi -> chinh luu %.1f A; VbusSet 1300 V kep ve %.0f V + canh bao" % (
            r0, g0, r1, g1, g2, r3, b.fw.get("ctrl.vref_target"))

    def fault_log():
        b = running(); b.v_force = 1210.0; b.step_ms(5); b.v_force = None
        n = int(b.fw.get("fault_count")); e = b.fw.log((int(b.fw.get("log_idx")) - 1) % 16)
        S.check(n >= 1 and e["code"] == FAULT["BUS_OV"] and e["state"] == 7 and e["vdc"] > 950, "nhat ky loi: %s" % e)
        S.check(b.rx["Fault"], "khong co ban tin Fault")
        return "nhat ky: ma %d (BUS_OV) luc t = %d ms, trang thai RUN, bus %.0f V; ban tin Fault: %s" % (e["code"], e["t_ms"], e["vdc"], b.rx["Fault"])

    def hw_cause():
        # chan bao loi (1 = dang bao loi): OV 0x20, DRV_B 0x80, LATCHED 0x200
        b = running(); b.di_flt = 0x80; b.step_ms(20)
        S.check(b.state() == "RUN" and int(b.fw.get("prot.hw_cause")) == 0, "chan bao loi don le (chot chua cat) ma da ghi nguyen nhan / dung may")
        b.di_flt = 0x20 | 0x80 | 0x200; b.hw_latch = True; b.fail["latch_stuck"] = True
        must_trip(b, "HW_TRIP", 20, 1, 1)
        b.di_flt = 0x200; b.step_ms(300)                       # chan nguyen nhan nha, chot con giu
        w = b.rx["Fault"]["WarnBits"]
        S.check((w & (1 << 8)) and (w & (1 << 14)) and not (w & ((1 << 13) | (1 << 15))), "WarnBits 0x%X: mong doi OV (bit 8) + DRV_B (bit 14)" % w)
        b.di_flt = 0; b.fail["latch_stuck"] = False; b.hw_latch = False
        b.cmd["Run"] = 0; b.step_ms(250); b.cmd["FaultReset"] = 1
        r = b.run_until(lambda: b.state() == "STANDBY", 6000); b.cmd["FaultReset"] = 0; b.step_ms(250)
        S.check(r is not None and int(b.fw.get("prot.hw_cause")) == 0 and not (b.rx["Fault"]["WarnBits"] & 0xE100), "xoa loi khong xoa nguyen nhan")
        return "chot cat khi OV_FLT# + DRV_FLT_B# bao loi -> canh bao bit 8 + 14 giu toi khi xoa loi; chan bao loi don le khong dung may"

    for title, fn in (("qua dong tuc thoi phan mem", sw_oc), ("qua tai AC 110 % / 10 s", overload), ("qua dong DC", dc_oc), ("chot bao ve cung + xoa", hw_trip), ("nguyen nhan chot cung tu chan bao loi", hw_cause),
                      ("giam sat bu tai (10c)", ff_monitor), ("qua ap bus / nua bus", bus_ov), ("thap ap bus khi chay", bus_uv), ("lech diem giua", np_imbal),
                      ("qua ap luoi 2 cap", grid_ov), ("thap ap luoi 2 cap", grid_uv), ("qua ap luoi tuc thoi", grid_ov_fast),
                      ("qua / thap tan", grid_f), ("tach dao: toc do doi tan", rocof), ("tach dao: nhay goc pha", vec_jump),
                      ("mat can bang ap", unbal), ("mat 1 pha", phase_loss), ("mat luoi hoan toan", grid_gone), ("nguoc thu tu pha", phase_seq),
                      ("qua nhiet + giam cong suat", temp), ("hong cam bien nhiet", ntc), ("quat dung", fan),
                      ("mat lenh CAN / bo dem song", can_timeout), ("watchdog phan mem 2 chieu", overrun), ("canh bao doc tai 10 MW/s", slew_warn),
                      ("tu kiem offset cam bien dong", selftest), ("che do + gioi han cong suat + kep lenh", modes), ("nhat ky loi", fault_log)):
        S.run(title, fn)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
