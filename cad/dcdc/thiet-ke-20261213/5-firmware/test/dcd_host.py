"""dcd_host.py - boc ctypes quanh build/dcd_host.dll + "tram gia" (phat Cmd / Lim) + "AC->DC gia" (phat Status / MeasDC / Diag).
Moi khung CAN deu di qua bang dinh nghia can/gen_dbc.py (cung bang sinh ra DBC) -> test luon doi chieu ma C voi DBC."""
import ctypes, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "can"))
import gen_dbc as dbc

DLL = os.path.join(HERE, "..", "build", "dcd_host.dll")
ADC = dict(IL1=0, IL2=1, IL3=2, IL4=3, VBP=4, VBN=5, VO1=6, VO2=7, VPACK=8, IPACK=9, VBIN=10)
_BASE = {m[1]: m[0] for m in dbc.MESSAGES}


class Sim:
    def __init__(self, n=1, topo="STK", n_acdc=4):
        L = ctypes.CDLL(DLL)
        L.h_get.restype = ctypes.c_double; L.h_get.argtypes = [ctypes.c_int, ctypes.c_char_p]
        L.h_set.argtypes = [ctypes.c_int, ctypes.c_char_p, ctypes.c_double]
        L.h_bus_set.argtypes = [ctypes.c_double]; L.h_bus_pload.restype = ctypes.c_double
        L.h_sensor_fault.argtypes = [ctypes.c_int, ctypes.c_int, ctypes.c_int, ctypes.c_double]
        L.h_can_rx.argtypes = [ctypes.c_uint, ctypes.c_char_p]
        self.L = L; self.n = n; L.h_init(n); self.t_ms = 0; self.alive = 0
        if topo == "PAR":
            for c in range(n): L.h_topo_par(c, 3)
        self.cmd = [dict(Run=0, FaultReset=0, Connect=0, PrechgMode=0, Mode=0, EnergyClr=0, ISet=0.0, VSet=0.0, PSet=0.0) for _ in range(n)]
        self.lim = [dict(VMax=450.0, VMin=300.0, IChgMax=150.0, IDisMax=150.0) for _ in range(n)]
        self.cmd_on = [True] * n; self.lim_on = [True] * n; self.alive_freeze = False
        self.acdc = {k: dict(Ready=1, PAvail=50.0, SlewLimit=10.0, FfLost=0, on=True, diag_on=True, vbus=None) for k in range(1, n_acdc + 1)}
        self.rx = [dict() for _ in range(n)]; self.rx_count = {}
        self.trace = None; self.trace_names = (); self.trace_ch = 0; self.trace_div = 32
        self.on_ms = None
        self._id = ctypes.c_uint(); self._buf = ctypes.create_string_buffer(8)

    # ---- truy cap bien ----
    def get(self, ch, name):
        v = self.L.h_get(ch, name.encode())
        if v < -9e99: raise KeyError(name)
        return v

    def set(self, ch, name, v):
        if not self.L.h_set(ch, name.encode(), float(v)): raise KeyError(name)

    def setall(self, name, v):
        for c in range(self.n): self.set(c, name, v)

    def state(self, ch=0): return dbc.STATES[int(self.get(ch, "state"))]
    def faults(self, ch=0):
        f = int(self.get(ch, "faults")); return [dbc.FAULTS[k] for k in range(1, 32) if f >> k & 1]
    def warns(self, ch=0):
        w = int(self.get(ch, "warn")); return [dbc.WARNS[k] for k in range(16) if w >> k & 1]
    def sensor_fault(self, ch, adc, mode, val=0.0): self.L.h_sensor_fault(ch, ADC[adc], mode, val)

    # ---- CAN ----
    def send(self, can_id, data): self.L.h_can_rx(can_id, bytes(data))

    def _tx(self):
        t = self.t_ms
        if t % 20 == 0:
            if not self.alive_freeze: self.alive = (self.alive + 1) & 15
            for c in range(self.n):
                if self.cmd_on[c]: self.send(dbc.msg_id("Cmd", c + 1), dbc.encode("Cmd", AliveCounter=self.alive, **self.cmd[c]))
        if t % 100 == 1:
            for c in range(self.n):
                if self.lim_on[c]: self.send(dbc.msg_id("Lim", c + 1), dbc.encode("Lim", **self.lim[c]))
        for k, a in self.acdc.items():
            if not a["on"]: continue
            if t % 50 == (2 + k) % 50:
                self.send(dbc.acdc_id("Status", k), dbc.acdc_encode("Status", Ready=a["Ready"], PAvail=a["PAvail"]))
                vb = a["vbus"] if a["vbus"] is not None else self.get(0, "bus.v")
                self.send(dbc.acdc_id("MeasDC", k), dbc.acdc_encode("MeasDC", Vbus=vb))
            if a["diag_on"] and t % 100 == (7 + k) % 100:
                self.send(dbc.acdc_id("Diag", k), dbc.acdc_encode("Diag", SlewLimit=a["SlewLimit"], FfLost=a["FfLost"]))

    def acdc_diag_now(self, k):
        a = self.acdc[k]; self.send(dbc.acdc_id("Diag", k), dbc.acdc_encode("Diag", SlewLimit=a["SlewLimit"], FfLost=a["FfLost"]))

    def _drain(self):
        while self.L.h_can_tx(ctypes.byref(self._id), self._buf):
            cid = self._id.value; base = cid & 0x7F0; ch = (cid & 0xF) - 1
            name = _BASE.get(base)
            if name is None or not (0 <= ch < self.n): continue
            self.rx[ch][name] = dbc.decode(name, self._buf.raw)
            self.rx_count[(ch, name)] = self.rx_count.get((ch, name), 0) + 1

    def ms(self, n=1):
        for _ in range(int(n)):
            self._tx()
            if self.trace is None: self.L.h_step(32)
            else:
                for _k in range(32 // self.trace_div):
                    self.L.h_step(self.trace_div)
                    self.trace.append(tuple(self.get(self.trace_ch, x) for x in self.trace_names))
            self._drain(); self.t_ms += 1
            if self.on_ms: self.on_ms(self)

    def until(self, cond, timeout_ms=5000):
        for _ in range(int(timeout_ms)):
            if cond(): return True
            self.ms()
        return cond()

    def start_trace(self, names, ch=0, div=1): self.trace = []; self.trace_names = tuple(names); self.trace_ch = ch; self.trace_div = div
    def stop_trace(self): t = self.trace; self.trace = None; return t

    # ---- trinh tu thuong dung ----
    def boot(self, ch=None):
        chs = range(self.n) if ch is None else [ch]
        ok = self.until(lambda: all(self.state(c) == "STANDBY" for c in chs), 1500)
        if not ok: raise RuntimeError("khong vao STANDBY: " + ", ".join("%s %s" % (self.state(c), self.faults(c)) for c in chs))

    def connect(self, ch=0, prechg_mode=0, timeout_ms=6000):
        self.cmd[ch].update(Run=1, Connect=1, PrechgMode=prechg_mode, Mode=0)
        return self.until(lambda: self.state(ch) in ("CONNECTED", "FAULT"), timeout_ms) and self.state(ch) == "CONNECTED"

    def run_cc(self, ch, i, v=0.0, p=0.0): self.cmd[ch].update(Mode=1, ISet=i, VSet=v, PSet=p)
    def run_cp(self, ch, p_kw, i=0.0, v=0.0): self.cmd[ch].update(Mode=3, ISet=i, VSet=v, PSet=p_kw)
    def idle(self, ch): self.cmd[ch].update(Mode=0)

    def reset_fault(self, ch=0):
        self.cmd[ch].update(Run=0, Connect=0, Mode=0, FaultReset=0); self.ms(40)
        self.cmd[ch]["FaultReset"] = 1; self.ms(80); self.cmd[ch]["FaultReset"] = 0; self.ms(40)
