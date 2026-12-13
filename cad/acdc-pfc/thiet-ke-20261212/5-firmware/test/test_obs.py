"""test_obs.py - nguon doi chieu thu hai cho cam bien Hall DC (bo uoc luong cong suat ra cong DC trong afe_ctrl.c).
Chay ma C that voi mach luc chuyen mach (Rig + plant.py), mot mo-dun, tham so mac dinh cua firmware.
Uoc luong = cong suat luoi dua vao - toc do tang nang luong tu bus; so voi Hall DC, lech > ff_chk_w lien tuc obs_chk_n mau -> hall_bad."""
import sys
from afe_host import Rig, K_I, OFS
from tkit import Suite

T_LOAD = 0.05                      # s sau Ready: dong tai

class HRig(Rig):
    """Rig co mo hinh hong Hall DC: mode none / zero / freeze / gain (he so g) / rail, bat dau tai t_bad (s ke tu Ready)."""
    mode = "none"; t_bad = 9.0; g = 1.0; frozen = None
    def _adc(self):
        x = Rig._adc(self)
        t = (self.pl.n * self.pl.dt - self.t_run) if self.t_run is not None else -1.0
        if self.mode != "none" and (t >= self.t_bad or self.t_bad < 0.0):
            if self.mode == "zero": x[8] = int(OFS + 0.5)
            elif self.mode == "freeze":
                if self.frozen is None: self.frozen = x[8]
                x[8] = self.frozen
            elif self.mode == "gain": x[8] = int(OFS + (x[8] - OFS) * self.g + 0.5)
            elif self.mode == "rail": x[8] = 4095
        return x

def run(load, t_end, mode="none", t_bad=9.0, g=1.0, p_slew=0.0, sets=None):
    r = HRig(plant_kw=dict(C_ext=100e-6)); r.mode = mode; r.t_bad = t_bad; r.g = g; r.p_slew = p_slew
    for k, v in (sets or {}).items(): r.fw.set(k, v)
    r.load = lambda t, ready: load(t) if ready else 0.0
    log = dict(t_bad=None, t_ff=None, rows=[], vmin=1e9, vmax=0.0, vh=0.0)
    def hook(rig):
        if rig.t_run is None: return
        t = rig.pl.n * rig.pl.dt - rig.t_run; fw = rig.fw
        if log["t_bad"] is None and int(fw.get("ctrl.hall_bad")): log["t_bad"] = t
        if log["t_ff"] is None and (int(fw.get("prot.warn")) & 0x10000): log["t_ff"] = t
        v = rig.pl.v1 + rig.pl.v2
        log["vmin"] = min(log["vmin"], v); log["vmax"] = max(log["vmax"], v); log["vh"] = max(log["vh"], rig.pl.v1, rig.pl.v2)
        log["rows"].append((t, rig.Pl, fw.get("ctrl.pl_obs"), fw.get("ctrl.obs_hall"), fw.get("ctrl.pl_lp")))
    r.on_sample = hook
    assert r.boot() is not None, "khong ra khoi INIT"
    r.cmd["Run"] = 1
    r.run(t_end, max_s=8.0)
    assert r.t_run is not None, "khong toi RUN/Ready: %s %s" % (r.state(), r.fw.fault_names())
    return r, log

def avg(log, a, b, col): 
    v = [x[col] for x in log["rows"] if a <= x[0] < b]; return sum(v) / max(len(v), 1)
def dev(log, a=0.0, b=9.0): return max(abs(x[2] - x[3]) for x in log["rows"] if a <= x[0] < b)

def main():
    S = Suite("test_obs")
    step = lambda p: (lambda t: p if t >= T_LOAD else 0.0)
    rev = lambda t: 0.0 if t < T_LOAD else (50e3 if t < 0.15 else -50e3)
    def ok_run(r): S.check(r.state() == "RUN" and not r.fw.fault_names(), "khong con RUN: %s %s" % (r.state(), r.fw.fault_names()))

    def accuracy():
        out = []
        for p in (50e3, -50e3, 12.5e3):
            r, lg = run(step(p), 0.17); ok_run(r)
            e = avg(lg, 0.13, 0.17, 2) - p
            S.check(abs(e) < 2500.0, "tai %.1f kW: uoc luong lech %.0f W" % (p / 1e3, e))
            S.check(lg["t_bad"] is None, "bao nham hall_bad luc %.4f s" % (lg["t_bad"] or 0))
            out.append("%+.1f kW -> lech %+.0f W" % (p / 1e3, e))
        return "xac lap: " + "; ".join(out) + " (gioi han 2500 W)"

    def no_false_step():
        r, lg = run(rev, 0.27); ok_run(r)
        d = dev(lg, 0.02)
        S.check(lg["t_bad"] is None and lg["t_ff"] is None, "bao nham: hall_bad %s, FF_LOST %s" % (lg["t_bad"], lg["t_ff"]))
        S.check(d < 10000.0, "do lech lon nhat %.0f W vuot nguong 10 kW" % d)
        return "nhay 0 -> +50 -> -50 kW tuc thi: khong bao; lech lon nhat Hall - uoc luong %.0f W (nguong 10000 W, phai keo dai 3 ms)" % d

    def no_false_noise():
        r = None
        rr = HRig(plant_kw=dict(C_ext=100e-6, Lg=480e-6, Rg=0.04, Vll=360.0, h5=0.03, h7=0.02), noise_lsb=2.0)
        rr.load = lambda t, ready: rev(t) if ready else 0.0
        bad = []
        rr.on_sample = lambda rig: bad.append(1) if (rig.t_run is not None and int(rig.fw.get("ctrl.hall_bad")) and not bad) else None
        assert rr.boot() is not None; rr.cmd["Run"] = 1; rr.run(0.27, max_s=8.0)
        S.check(rr.t_run is not None, "khong toi RUN: %s" % rr.fw.fault_names())
        S.check(not bad and not (int(rr.fw.get("prot.warn")) & 0x10000), "bao nham voi luoi thap + meo + nhieu ADC")
        S.check(rr.state() == "RUN", "khong con RUN: %s" % rr.fw.fault_names())
        return "luoi 360 V qua bien ap 6 %, meo bac 5 / 7, nhieu ADC 2 LSB, nhay +50 -> -50 kW: khong bao"

    def zero():
        r, lg = run(rev, 0.27, mode="zero", t_bad=-1.0); ok_run(r)
        S.check(lg["t_bad"] is not None, "Hall doc 0 ma khong phat hien")
        dt = (lg["t_bad"] - T_LOAD) * 1e3
        S.check(0.0 <= dt < 15.0, "phat hien sau %.1f ms ke tu luc co tai" % dt)
        S.check(lg["t_ff"] is not None and lg["t_ff"] - lg["t_bad"] < 0.003, "FF_LOST khong len theo hall_bad")
        S.check(abs(avg(lg, 0.23, 0.27, 4) + 50e3) < 2500.0, "sau khi thay the, cong suat tai dung cho dieu khien = %.0f W" % avg(lg, 0.23, 0.27, 4))
        S.check(lg["vmax"] < 950.0 and lg["vh"] < 475.0, "bus %.0f V, nua bus %.0f V" % (lg["vmax"], lg["vh"]))
        return "Hall doc 0 A tu dau: phat hien %.1f ms sau khi co tai 50 kW, FF_LOST len, dao tai sau do bus %.0f .. %.0f V, van RUN" % (dt, lg["vmin"], lg["vmax"])

    def freeze():
        r, lg = run(rev, 0.27, mode="freeze", t_bad=0.10, p_slew=10e6); ok_run(r)
        S.check(lg["t_bad"] is not None, "Hall ket gia tri ma khong phat hien")
        dt = (lg["t_bad"] - 0.15) * 1e3
        S.check(0.0 <= dt < 15.0, "phat hien luc %.4f s (tai doi luc 0.15 s)" % lg["t_bad"])
        S.check(lg["vmax"] < 950.0 and lg["vh"] < 475.0, "bus %.0f V, nua bus %.0f V" % (lg["vmax"], lg["vh"]))
        return "Hall ket o +50 kW tu 0.10 s, tai dao 10 MW/s tu 0.15 s: phat hien sau %.1f ms, bus %.0f .. %.0f V, van RUN" % (dt, lg["vmin"], lg["vmax"])

    def freeze_off():
        r, lg = run(rev, 0.27, mode="freeze", t_bad=0.10, p_slew=10e6, sets={"par.obs_en": 0})
        S.check(lg["t_bad"] is None, "obs_en = 0 ma van bao hall_bad")
        return "doi chung obs_en = 0: khong phat hien; ket thuc %s %s, bus toi %.0f V" % (r.state(), r.fw.fault_names() or "", lg["vmax"])

    def gain():
        r, lg = run(step(50e3), 0.17, mode="gain", t_bad=-1.0, g=0.5); ok_run(r)
        S.check(lg["t_bad"] is not None and (lg["t_bad"] - T_LOAD) < 0.015, "Hall doc 50 %% ma khong phat hien nhanh: %s" % lg["t_bad"])
        a = "50 %% o 50 kW (lech 25 kW): phat hien sau %.1f ms" % ((lg["t_bad"] - T_LOAD) * 1e3)
        r, lg = run(step(50e3), 0.17, mode="gain", t_bad=-1.0, g=0.9); ok_run(r)
        S.check(lg["t_bad"] is None, "Hall doc 90 %% (lech 5 kW < nguong) ma bao hong")
        return a + "; 90 % (lech 5 kW, duoi nguong 10 kW): khong bao - dung thiet ke"

    def rail():
        r, lg = run(step(50e3), 0.30, mode="gain", t_bad=-1.0, g=1.8, p_slew=10e6)
        S.check(lg["t_bad"] is not None, "Hall doc 180 % ma khong phat hien")
        S.check(r.fw.fault_names() == ["DC_OC"], "Hall bao 102 A (> 77 A) ma khong cat DC_OC: %s %s" % (r.state(), r.fw.fault_names()))
        return "Hall doc 180 %% (bao 102 A): hall_bad len sau %.1f ms, dieu khien dung uoc luong, bao ve VAN cat DC_OC theo Hall tho; bus toi %.0f V" % ((lg["t_bad"] - T_LOAD) * 1e3, lg["vmax"])

    def latch():
        r, lg = run(rev, 0.20, mode="freeze", t_bad=0.10, p_slew=10e6); ok_run(r)
        S.check(int(r.fw.get("ctrl.hall_bad")) == 1, "hall_bad khong len")
        r.mode = "none"; r.load = lambda t, ready: -50e3 if ready else 0.0
        r.t_run2 = r.t_run; r.run(0.30, max_s=8.0)
        S.check(int(r.fw.get("ctrl.hall_bad")) == 1 and (int(r.fw.get("prot.warn")) & 0x10000), "Hall tot lai khi dang chay ma co tu xoa")
        return "Hall tot lai khi dang chay: hall_bad va FF_LOST van giu (chi xoa khi tat xung)"

    def instant():
        out = []
        for n in (96, 32):
            r, lg = run(rev, 0.27, mode="freeze", t_bad=0.10, sets={"par.obs_chk_n": n})
            out.append("obs_chk_n %d (%.0f ms): %s%s, bus toi %.0f V" % (n, n / 32.0, r.state(), (" " + ",".join(r.fw.fault_names())) if r.fw.fault_names() else "", lg["vmax"]))
        return "GHI NHAN, khong xet dat: " + "; ".join(out)

    S.run("uoc luong: do chinh xac xac lap", accuracy)
    S.run("khong bao nham khi tai nhay tuc thi", no_false_step)
    S.run("khong bao nham: luoi thap, meo, nhieu ADC", no_false_noise)
    S.run("Hall doc 0 A", zero)
    S.run("Hall ket gia tri cuoi", freeze)
    S.run("doi chung: tat uoc luong", freeze_off)
    S.run("Hall lech he so", gain)
    S.run("Hall doc cao: bao ve qua dong DC van dung Hall", rail)
    S.run("chot toi khi tat xung", latch)
    S.run("ngoai yeu cau: Hall ket + tai dao TUC THI 100 kW", instant)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
