"""afe_host.py - nap thu vien C cua firmware (build/afe_host.dll) va ghep voi mo hinh:
   Fw    : goi cac ham C (ngat nhanh, tac vu cham, CAN, doc/ghi bien theo ten)
   Bench : mo hinh HANH VI o buoc 1 ms (contactor, tiep diem phu, nap/xa bus, luoi tong hop) - dung cho test trinh tu va bao ve
   Rig   : Bench + mach luc chuyen mach (plant.py) khi firmware bat xung - dung cho kiem chung vong kin
He so doi don vi -> buoc ADC o day tinh DOC LAP tu tri so linh kien trong schematic (khong dung header cua firmware)."""
import ctypes, math, os, sys
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "can"))
sys.path.insert(0, os.path.join(HERE, "..", "..", "2-mo-phong"))
import gen_dbc
from plant import Plant

# ---- thang do ADC (12 bit, 3.3 V), tu schematic bo S + bo C ----
LSB = 3.3 / 4096
K_I = LSB / (10.0 / 2000.0 * 0.5)                      # Hall 1:2000, 10 Ohm, tang 0.5 (y dinh thiet ke) -> A / buoc
K_VG = LSB / (1.5 * 4.02e3 / 2014.02e3)                # V / buoc; 5 x 402k tu 13/12/2026
K_VH = LSB / (1.5 * 6.2e3 / 2016.2e3)
K_VO = LSB / (1.5 * 3.3e3 / 2013.3e3)
OFS = 2048.0

ST = {v: k for k, v in gen_dbc.STATES.items()}          # ten -> so
FAULT = {v: k for k, v in gen_dbc.FAULTS.items()}

DI_EPO, DI_K1, DI_K3, DI_K4 = 1, 2, 4, 8
DO_K1, DO_K2, DO_K3, DO_K4, DO_K5, DO_K6, DO_FLT_RST, DO_DRV_RST = 1, 2, 4, 8, 16, 32, 64, 128


def ntc_adc(temp_c):
    r = 10000.0 * math.exp(3435.0 * (1.0 / (temp_c + 273.15) - 1.0 / 298.15))
    return int(round(4096.0 * r / (r + 10000.0)))


class Synth(ctypes.Structure):
    _fields_ = [("vph_rms", ctypes.c_float * 3), ("f_hz", ctypes.c_float), ("seq", ctypes.c_float), ("i_pk", ctypes.c_float),
                ("v1", ctypes.c_float), ("v2", ctypes.c_float), ("idc", ctypes.c_float), ("vout", ctypes.c_float),
                ("i_dc_ofs", ctypes.c_float), ("phase_jump", ctypes.c_float), ("hw_trip", ctypes.c_uint32)]


class Fw:
    def __init__(self, dll=None):
        dll = dll or os.path.join(HERE, "..", "build", "afe_host.dll")
        if not os.path.exists(dll):
            raise FileNotFoundError("chua co %s - chay build_host (can trinh bien dich C)" % dll)
        L = self.L = ctypes.CDLL(os.path.abspath(dll))
        L.h_get.argtypes = [ctypes.c_char_p, ctypes.POINTER(ctypes.c_double)]; L.h_get.restype = ctypes.c_int
        L.h_set.argtypes = [ctypes.c_char_p, ctypes.c_double]; L.h_set.restype = ctypes.c_int
        L.h_fast.argtypes = [ctypes.POINTER(ctypes.c_uint16), ctypes.c_uint32, ctypes.POINTER(ctypes.c_float), ctypes.POINTER(ctypes.c_uint32)]
        L.h_slow.argtypes = [ctypes.POINTER(ctypes.c_uint16), ctypes.c_uint32, ctypes.c_uint32, ctypes.c_float,
                             ctypes.POINTER(ctypes.c_uint32), ctypes.POINTER(ctypes.c_float), ctypes.POINTER(ctypes.c_uint32)]
        L.h_can_rx.argtypes = [ctypes.c_uint32, ctypes.POINTER(ctypes.c_uint8), ctypes.c_uint32]
        L.h_can_tx.argtypes = [ctypes.POINTER(ctypes.c_uint32), ctypes.POINTER(ctypes.c_uint8), ctypes.c_uint32]; L.h_can_tx.restype = ctypes.c_uint32
        L.h_fast_synth.argtypes = [ctypes.POINTER(Synth), ctypes.c_uint32, ctypes.c_uint32, ctypes.POINTER(ctypes.c_float),
                                   ctypes.POINTER(ctypes.c_uint32), ctypes.POINTER(ctypes.c_double)]
        L.h_fast_synth.restype = ctypes.c_uint32
        L.h_synth_angle.argtypes = [ctypes.c_double]
        L.h_pwm_phase.argtypes = [ctypes.c_float, ctypes.c_uint32, ctypes.c_uint32, ctypes.c_uint32, ctypes.POINTER(ctypes.c_uint16)]
        L.h_ntc.argtypes = [ctypes.c_uint16]; L.h_ntc.restype = ctypes.c_float
        L.h_log.argtypes = [ctypes.c_uint32] + [ctypes.POINTER(ctypes.c_uint32)] * 3 + [ctypes.POINTER(ctypes.c_float)] * 2
        self._adc = (ctypes.c_uint16 * 10)(); self._duty = (ctypes.c_float * 3)(); self._pwm = ctypes.c_uint32(0)
        self._ntc = (ctypes.c_uint16 * 3)(); self._dout = ctypes.c_uint32(0); self._fan = ctypes.c_float(0); self._wdg = ctypes.c_uint32(0)
        self._ids = (ctypes.c_uint32 * 8)(); self._data = (ctypes.c_uint8 * 64)(); self._d8 = (ctypes.c_uint8 * 8)()
        self._dv = ctypes.c_double(0); self._ang = ctypes.c_double(0)
        L.h_init()

    def init(self): self.L.h_init(); self.L.h_synth_angle(0.0)

    def get(self, name):
        if self.L.h_get(name.encode(), ctypes.byref(self._dv)) != 0: raise KeyError(name)
        return self._dv.value

    def set(self, name, v):
        if self.L.h_set(name.encode(), float(v)) != 0: raise KeyError(name)

    def fast(self, adc, hw_trip=0):
        a = self._adc
        for i in range(10):
            x = adc[i]
            a[i] = 0 if x < 0 else (4095 if x > 4095 else int(x))
        self.L.h_fast(a, hw_trip, self._duty, ctypes.byref(self._pwm))
        return self._duty[0], self._duty[1], self._duty[2], self._pwm.value

    def fast_synth(self, syn, n=32, stop_on_pwm=0):
        k = self.L.h_fast_synth(ctypes.byref(syn), n, stop_on_pwm, self._duty, ctypes.byref(self._pwm), ctypes.byref(self._ang))
        return k, self._pwm.value, self._ang.value

    def slow(self, ntc, din, addr, fan_rpm):
        for i in range(3): self._ntc[i] = ntc[i]
        self.L.h_slow(self._ntc, din, addr, fan_rpm, ctypes.byref(self._dout), ctypes.byref(self._fan), ctypes.byref(self._wdg))
        return self._dout.value, self._fan.value, self._wdg.value

    def can_rx(self, can_id, data):
        for i in range(8): self._d8[i] = data[i]
        self.L.h_can_rx(can_id, self._d8, 8)

    def can_tx(self):
        n = self.L.h_can_tx(self._ids, self._data, 8)
        return [(self._ids[k], [self._data[8 * k + i] for i in range(8)]) for k in range(n)]

    def pwm_phase(self, m, per=42500, cmin=24, never=0xFFF0):
        o = (ctypes.c_uint16 * 4)(); self.L.h_pwm_phase(m, per, cmin, never, o); return list(o)

    def log(self, idx):
        t = ctypes.c_uint32(); c = ctypes.c_uint32(); s = ctypes.c_uint32(); v = ctypes.c_float(); i = ctypes.c_float()
        self.L.h_log(idx, ctypes.byref(t), ctypes.byref(c), ctypes.byref(s), ctypes.byref(v), ctypes.byref(i))
        return dict(t_ms=t.value, code=c.value, state=s.value, vdc=v.value, ipk=i.value)

    def faults(self): return int(self.get("fault_fast")) | int(self.get("fault_slow"))
    def fault_names(self):
        f = self.faults(); return [gen_dbc.FAULTS[b] for b in range(32) if f & (1 << b)]
    def state(self): return gen_dbc.STATES[int(self.get("seq.state"))]


class Bench:
    """Mo hinh hanh vi buoc 1 ms. Cac co 'hong' de tao tinh huong loi."""
    def __init__(self, fw=None, addr=1, vll=400.0, f=50.0, c_ext_tau=0.02):
        self.fw = fw or Fw(); self.fw.init()
        if not getattr(self, "HAS_PLANT", False): self.fw.set("par.obs_en", 0)   # ban thu tong hop khong co cong suat luoi khop dong DC
        self.addr = addr
        self.syn = Synth(); self.set_grid(vll, f)
        self.syn.seq = 1.0
        self.v = 0.0; self.dv = 0.0; self.vout = 0.0; self.i_pk = 0.0; self.idc = 0.0
        self.temps = [30.0, 30.0, 30.0]; self.ntc_raw = None
        self.epo_ok = True; self.fan_rpm = 3000.0
        self.dout = 0; self.aux = {1: False, 3: False, 4: False}; self._aux_t = {1: 0, 3: 0, 4: 0}
        self.aux_delay_ms = 30
        self.fail = dict(k2=False, k1_aux=False, k3_aux=False, k4_aux=False, k1_weld=False, k3_weld=False, k5=False, k6_stuck=False,
                         bus_short=False, no_boost=False, latch_stuck=False)
        self.hw_latch = False
        self.c_ext_tau = c_ext_tau; self.ext_bus_v = None; self.v_force = None; self.pre_ac_factor = 0.985
        self.t_ms = 0; self.can_on = True; self.cmd = dict(Run=0, FaultReset=0, Mode=0, VbusSet=0.0, PLimRect=6553.5, PLimRegen=6553.5)
        self.alive = 0; self.rx = {}; self.rx_count = {}
        self.pwm = 0; self.ang = 0.0; self.fan_duty = 0.0; self.wdg = 1
        self.trace = []                 # (t_ms, state) moi lan doi trang thai
        self._last_state = None

    # ---- tien ich ----
    def set_grid(self, vll=None, f=None, vph=None):
        if vph is not None:
            for i in range(3): self.syn.vph_rms[i] = vph[i]
        elif vll is not None:
            for i in range(3): self.syn.vph_rms[i] = vll / math.sqrt(3.0)
        if f is not None: self.syn.f_hz = f

    def vpk(self): return math.sqrt(2.0) * math.sqrt(3.0) * sum(self.syn.vph_rms) / 3.0

    def send_cmd(self):
        c = dict(self.cmd); c["AliveCounter"] = self.alive & 15; self.alive += 1
        self.fw.can_rx(gen_dbc.msg_id("Cmd", self.addr), gen_dbc.encode("Cmd", **c))
        pq = getattr(self, "pq", None)                  # (P kW, Q kvar) hoac None = khong gui PQCmd
        if pq is not None: self.fw.can_rx(gen_dbc.msg_id("PQCmd", self.addr), gen_dbc.encode("PQCmd", PSet=pq[0], QSet=pq[1]))

    def _din(self):
        return (DI_EPO if self.epo_ok else 0) | (DI_K1 if (self.aux[1] and getattr(self, "k1_has_aux", True)) else 0) | (DI_K3 if self.aux[3] else 0) | (DI_K4 if self.aux[4] else 0) | getattr(self, "di_flt", 0)

    def _contactors(self):
        for k, bit, fa, weld in ((1, DO_K1, "k1_aux", "k1_weld"), (3, DO_K3, "k3_aux", "k3_weld"), (4, DO_K4, "k4_aux", None)):
            want = bool(self.dout & bit)
            if weld and self.fail[weld] and self.aux[k]: want = True          # dinh tiep diem: khong nha
            if self.fail[fa]: want = False                                     # khong dong / mat tin hieu phu
            if want != self.aux[k]:
                self._aux_t[k] += 1
                if self._aux_t[k] >= self.aux_delay_ms: self.aux[k] = want; self._aux_t[k] = 0
            else: self._aux_t[k] = 0
        if self.dout & DO_FLT_RST and not self.fail["latch_stuck"]: self.hw_latch = False

    def _bus_model(self):
        """Nap / xa bus va cong DC theo trang thai contactor, buoc 1 ms."""
        dt = 1e-3; vpk = self.vpk()
        k2c = bool(self.dout & DO_K2) and not self.fail["k2"]
        self._k2_t = (getattr(self, "_k2_t", 0) + 1) if k2c else 0
        k1 = self.aux[1]; k2 = k2c and self._k2_t > getattr(self, "k2_close_ms", 0)     # k2_close_ms: thoi gian dong cua contactor K2
        if self.fail["bus_short"]: self.v = min(self.v, 5.0)
        elif self.pwm and k1 and not self.fail["no_boost"]:
            self.v += (self.fw.get("ctrl.vref") - self.v) * (dt / 0.003)       # bo dieu khien giu bus bam gia tri dat
        elif k1:
            if self.v < vpk: self.v += (vpk - self.v) * (dt / 0.01)
        elif k2:
            tgt = self.pre_ac_factor * vpk
            if self.v < tgt: self.v += (tgt - self.v) * (dt / 0.13)             # ngspice: 547 V sau 0.5 s
        if (self.dout & DO_K6) and not self.fail["k6_stuck"]:                  # K6 thuong mo: hut = xa
            self.v -= self.v * (dt / 1.125)                                     # 750 Ohm x 1500 uF
        self.v -= self.v * (dt / 150.0)
        if self.v_force is not None: self.v = self.v_force
        k3 = self.aux[3]; k4 = self.aux[4]; k5 = bool(self.dout & DO_K5) and not self.fail["k5"]
        if self.ext_bus_v is not None: self.vout = self.ext_bus_v if not k3 else self.v
        elif k3 and k4: self.vout = self.v
        elif k4 and k5: self.vout += (self.v - self.vout) * (dt / self.c_ext_tau)
        self.syn.v1 = self.v / 2 + self.dv / 2; self.syn.v2 = self.v / 2 - self.dv / 2
        self.syn.vout = self.vout; self.syn.i_pk = self.i_pk if (self.pwm or getattr(self, "i_free", False)) else 0.0;   # khoa xung thi dong ve 0, tru khi test ep (i_free)
        self.syn.idc = self.idc
        self.syn.hw_trip = 1 if self.hw_latch else 0

    def _slow(self):
        ntc = self.ntc_raw if self.ntc_raw is not None else [ntc_adc(t) for t in self.temps]
        self.dout, self.fan_duty, self.wdg = self.fw.slow(ntc, self._din(), self.addr, self.fan_rpm)
        for cid, data in self.fw.can_tx():
            for (name, base, tx, cyc, note, sigs) in gen_dbc.MESSAGES:
                if tx == "RB_ACDC" and cid == base + self.addr:
                    self.rx[name] = gen_dbc.decode(name, data); self.rx_count[name] = self.rx_count.get(name, 0) + 1
        st = int(self.fw.get("seq.state"))
        if st != self._last_state:
            self.trace.append((self.t_ms, gen_dbc.STATES[st])); self._last_state = st

    def step_ms(self, n=1, fast=True):
        for _ in range(n):
            self._contactors(); self._bus_model()
            if fast: _, self.pwm, self.ang = self.fw.fast_synth(self.syn, 32, 0)
            if self.can_on and self.t_ms % 100 == 0: self.send_cmd()
            self._slow(); self.t_ms += 1

    def run_until(self, cond, timeout_ms):
        t0 = self.t_ms
        while self.t_ms - t0 < timeout_ms:
            self.step_ms()
            if cond(): return self.t_ms - t0
        return None

    def state(self): return self.fw.state()
    def boot(self, timeout=4000):
        return self.run_until(lambda: self.state() == "STANDBY", timeout)
    def start(self, timeout=20000):
        self.cmd["Run"] = 1
        return self.run_until(lambda: self.state() in ("RUN", "FAULT"), timeout)
    def reset_fault(self, timeout=6000):
        self.cmd["Run"] = 0; self.cmd["FaultReset"] = 0; self.step_ms(250)
        self.cmd["FaultReset"] = 1; self.step_ms(250); self.cmd["FaultReset"] = 0
        return self.run_until(lambda: self.state() == "STANDBY", timeout)


class Rig(Bench):
    HAS_PLANT = True
    """Bench + mach luc chuyen mach. Trinh tu khoi dong chay tren mo hinh hanh vi; tu mau firmware bat xung tro di,
    dong / ap lay tu plant.py (buoc 0.49 us), firmware duoc goi moi 31.25 us voi so ADC da luong tu hoa 12 bit."""
    def __init__(self, fw=None, plant_kw=None, noise_lsb=0.0, seed=1, **kw):
        self.pk = dict(plant_kw or {})
        super().__init__(fw, vll=self.pk.get("Vll", 400.0), f=self.pk.get("f", 50.0), **kw)
        self.pl = None; self.noise = noise_lsb; self.rng = np.random.default_rng(seed)
        self.duty = (0.0, 0.0, 0.0); self.Pl = 0.0; self.Pt = 0.0; self.p_slew = 0.0
        self.k_in_ms = 0; self.t_run = None; self.mslog = []; self.events = []
        self.load = lambda t_rel, ready: 0.0          # ham tra cong suat tai muc tieu [W] theo thoi gian ke tu luc RUN
        self.on_sample = None

    def _adc(self):
        i1a, i1b, i1c, ua, ub, uc, v1, v2, t = self.pl.sample()
        idc = self.Pl / (v1 + v2) if self.aux[3] else ((v1 + v2 - self.pl.vout) / self.pl.p["R_pre"] if (self.aux[4] and self.dout & DO_K5) else 0.0)
        x = [i1a / K_I + OFS, i1b / K_I + OFS, i1c / K_I + OFS, ua / K_VG + OFS, ub / K_VG + OFS, uc / K_VG + OFS,
             v1 / K_VH, v2 / K_VH, idc / K_I + OFS, self.pl.vout / K_VO]
        if self.noise: x = [xi + self.noise * z for xi, z in zip(x, self.rng.standard_normal(10))]
        return [int(xi + 0.5) if xi > 0 else 0 for xi in x]

    def run(self, t_end_after_run, max_s=6.0, verbose=False):
        """Chay toi khi het t_end_after_run giay ke tu luc vao RUN (hoac loi / het max_s). Phai goi sau boot() va cmd Run = 1."""
        Tc = 1.0 / 32000.0; t_stop = None; n_fast = 0; n_max = int(max_s * 32000)
        while n_fast < n_max:
            if self.pl is None:
                # ---- che do hanh vi, dung ngay tai mau bat xung ----
                if self.k_in_ms == 0: self._contactors(); self._bus_model()
                k, self.pwm, self.ang = self.fw.fast_synth(self.syn, 32 - self.k_in_ms, 1)
                self.k_in_ms += k; n_fast += k
                if self.pwm:
                    self.pl = Plant(**self.pk); self.pl.start(0.0, self.v, th0=self.ang)
                    self.pl.vout = self.vout; self.duty = (0.0, 0.0, 0.0); self.t_pwm_ms = self.t_ms
                    self.events.append((self.t_ms, "bat xung, chuyen sang mach luc chuyen mach, bus %.0f V" % self.v))
            else:
                # ---- che do chuyen mach: 1 mau ----
                adc = self._adc()
                if self.on_sample: self.on_sample(self)
                da, db, dc_, pwm = self.fw.fast(adc, 1 if (self.pl.hw_trip or self.hw_latch) else 0)
                if self.pl.hw_trip and not self.hw_latch:
                    self.hw_latch = True; self.events.append((self.t_ms, "CHOT CUNG cat (|i| dinh %.0f A, nua bus %.0f / %.0f V)" % (self.pl.ipk, self.pl.v1, self.pl.v2)))
                if not pwm:
                    self.v = self.pl.v1 + self.pl.v2; self.vout = self.pl.vout; self.pwm = 0
                    self.events.append((self.t_ms, "khoa xung, quay ve mo hinh hanh vi, bus %.0f V" % self.v))
                    self.fw.L.h_synth_angle((self.pl.w * self.pl.n * self.pl.dt + self.pl.th0) % (2 * math.pi))
                    self.pl_last = self.pl; self.pl = None; self.Pl = 0.0
                else:
                    # tai: chi khi K3 dong va mo-dun bao Ready
                    ready = bool(self.rx.get("Status", {}).get("Ready", 0)) and self.aux[3]
                    if ready and self.t_run is None: self.t_run = self.pl.n * self.pl.dt; self.events.append((self.t_ms, "RUN + Ready"))
                    self.Pt = self.load(self.pl.n * self.pl.dt - self.t_run, ready) if self.t_run is not None else 0.0
                    if self.p_slew > 0: self.Pl += max(-self.p_slew * Tc, min(self.p_slew * Tc, self.Pt - self.Pl))
                    else: self.Pl = self.Pt
                    self.pl.half(self.duty[0], self.duty[1], self.duty[2], self.Pl, k3=self.aux[3], k5=bool(self.dout & DO_K5) and self.aux[4])
                    self.duty = (da, db, dc_); self.pwm = 1
                    self.v = self.pl.v1 + self.pl.v2; self.vout = self.pl.vout
                self.k_in_ms += 1; n_fast += 1
                if self.k_in_ms == 32 and self.pl is not None: self._contactors()
            if self.k_in_ms >= 32:
                self.k_in_ms = 0
                if self.can_on and self.t_ms % 100 == 0: self.send_cmd()
                self._slow(); self.t_ms += 1
                fw = self.fw
                self.mslog.append((self.t_ms, self.pl.n * self.pl.dt if self.pl else -1.0, int(fw.get("seq.state")), self.v,
                                   fw.get("pll.f_hz"), fw.faults(), fw.get("ctrl.idref"), fw.get("ctrl.iqref"), self.Pl, fw.get("prot.rocof")))
                if verbose and self.t_ms % 200 == 0:
                    print("   t=%5d ms  %-10s bus=%7.1f V  f=%.2f Hz  P=%6.1f kW  loi=%s" % (self.t_ms, fw.state(), self.v, fw.get("pll.f_hz"), self.Pl / 1e3, fw.fault_names()), flush=True)
                if self.t_run is not None and self.pl is not None and self.pl.n * self.pl.dt - self.t_run >= t_end_after_run: break
                if fw.state() == "FAULT":
                    if t_stop is None: t_stop = self.t_ms
                    elif self.t_ms - t_stop > 50: break
        return self.pl if self.pl is not None else getattr(self, "pl_last", None)


# ---------------- phan tich (cong thuc giong sim_afe.analyse) ----------------
def metrics(rec, ta, tb, f=50.0):
    import sim_afe
    t = rec[:, 0].astype(float); fs = 1.0 / (t[1] - t[0])
    m = (t >= ta) & (t < tb); n = int(round((tb - ta) * f)); L = int(round(n / f * fs)); idx = np.where(m)[0][:L]
    i2 = rec[idx, 4].astype(float); i1 = rec[idx, 1].astype(float); vp = rec[idx, 7].astype(float)
    A1, thd50, thdall, harm, X, fr = sim_afe.thd(i2, fs, f0=f)
    P = 3 * np.mean(vp * i2); S = 3 * np.sqrt(np.mean(vp ** 2)) * np.sqrt(np.mean(i2 ** 2))
    v1 = rec[idx, 8].astype(float); v2 = rec[idx, 9].astype(float); vdc = v1 + v2
    return dict(Irms=float(np.sqrt(np.mean(i2 ** 2))), I1pk=float(np.max(np.abs(i1))), THD50=thd50 * 100, P=float(P), PF=float(abs(P) / S),
                vdc_avg=float(vdc.mean()), vdc_pp=float(vdc.max() - vdc.min()), np_pp=float((v1 - v2).max() - (v1 - v2).min()),
                np_avg=float((v1 - v2).mean()), vhalf_max=float(max(v1.max(), v2.max())))
