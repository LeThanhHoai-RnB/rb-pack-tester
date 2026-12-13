"""run_parallel.py - 4 MO-DUN AC->DC CHUNG BUS DC: 4 ban firmware (4 ban sao afe_host.dll, moi ban mot trang thai rieng)
dieu khien 4 mach luc chuyen mach (plant.py), moi mo-dun mot thu cap bien ap rieng (phia AC doc lap), dau ra DC noi chung.

Mo hinh noi DC: moi mo-dun noi vao nut bus chung qua dien tro R_LINK (cap + cau chi). Tai (tang DC/DC) la nguon cong suat
tai nut chung. Buoc ghep = 1 chu ky dieu khien (31.25 us), giai an (backward Euler) nen dien tro hieu dung la
R_LINK + T/C = R_LINK + 0.021 Ohm. Khong mo hinh tu ngo vao cua tang DC/DC va dien cam day noi.

Sai so do ap bus cua tung mo-dun (GV, %) dua vao de xem chia tai lech bao nhieu.

Cach dung:  python run_parallel.py [ten kich ban ...]     Ket qua: test/ket-qua/song-song-<ten>.md"""
import math, os, shutil, sys, time
import numpy as np
from afe_host import Rig, Fw, metrics, DO_K5
from plant4 import PlantC, half4

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "ket-qua")
BUILD = os.path.join(HERE, "..", "build")
TC = 1.0 / 32000.0
N = 4
R_LINK = 0.010
C_MOD = 1500e-6
TR6 = dict(Lg=480e-6, Rg=0.04)


import afe_host as _ah
HALL_OFS = int(_ah.OFS + 0.5)

class Mod(Rig):
    def __init__(self, idx, plant_kw, gv_pct):
        dll = os.path.join(BUILD, "afe_host_p%d_m%d.dll" % (os.getpid(), idx))
        shutil.copyfile(os.path.join(BUILD, "afe_host.dll"), dll)
        super().__init__(fw=Fw(dll), plant_kw=dict(plant_kw, C_ext=100e-6), addr=idx)
        self.idx = idx; self.gv = 1.0 + gv_pct / 100.0; self.t_off = 0.0; self.hot_bus = None; self.recs = []; self.pending = None

    def _adc(self):
        x = super()._adc()
        for k in (6, 7, 9): x[k] = int(x[k] * self.gv + 0.5)
        h = getattr(self, "hall", None)                 # (kieu hong, thoi diem ke tu luc Ready [s]) cua cam bien Hall DC
        if h and getattr(self, "tr", -1.0) >= h[1]:
            ofs = getattr(self, "hall_ofs", None)
            if ofs is None: ofs = self.hall_ofs = self.hall_last if h[0] == "freeze" else 0
            if h[0] == "zero": x[8] = HALL_OFS           # dut tin hieu: doc 0 A
            elif h[0] == "freeze": x[8] = ofs            # ket o gia tri cuoi
            elif h[0] == "gain05": x[8] = int(HALL_OFS + 0.5 * (x[8] - HALL_OFS) + 0.5)   # lech he so: doc mot nua
            elif h[0] == "rail": x[8] = 4095             # chap len nguon: kich tran
        else: self.hall_last = x[8]
        return x

    def joined(self):
        return self.pl is not None and self.aux[3]

    def vdc(self):
        return self.pl.v1 + self.pl.v2

    def tick(self, p_ext, t_glob):
        """1 mau 32 kHz. p_ext = cong suat mo-dun nay dua ra nut bus chung [W] (chi dung khi K3 dong)."""
        if self.pl is None:
            if self.k_in_ms == 0:
                self._contactors()
                if self.hot_bus is not None: self.ext_bus_v = self.hot_bus
                self._bus_model()
            k, self.pwm, self.ang = self.fw.fast_synth(self.syn, 1, 1)
            self.k_in_ms += k
            if self.pwm:
                self.pl = PlantC(**self.pk); self.pl.start(0.0, self.v, th0=self.ang)
                self.pl.vout = self.vout; self.duty = (0.0, 0.0, 0.0); self.t_off = t_glob
                self.events.append((self.t_ms, "bat xung, bus %.0f V" % self.v))
        else:
            if self.hot_bus is not None and not self.aux[3]:
                self.pl.p["C_ext"] = 1.0e3; self.pl.vout = self.hot_bus      # bus chung da co dien: nguon cung phia sau K5
            adc = self._adc()
            da, db, dc_, pwm = self.fw.fast(adc, 1 if (self.pl.hw_trip or self.hw_latch) else 0)
            if self.pl.hw_trip and not self.hw_latch:
                self.hw_latch = True; self.events.append((self.t_ms, "CHOT CUNG cat (|i| dinh %.0f A)" % self.pl.ipk))
            if not pwm:
                self.v = self.vdc(); self.vout = self.pl.vout; self.pwm = 0
                self.events.append((self.t_ms, "khoa xung, bus %.0f V" % self.v))
                self.fw.L.h_synth_angle((self.pl.w * self.pl.n * self.pl.dt + self.pl.th0) % (2 * math.pi))
                self.recs.append((self.t_off, self.pl.get_rec())); self.pl = None; self.Pl = 0.0
            else:
                self.Pl = p_ext if self.aux[3] else 0.0
                # mach luc cua moi mo-dun duoc tien CUNG LUC trong run_scen (half4) vi chung bien ap
                self.pending = (self.duty[0], self.duty[1], self.duty[2], self.Pl, self.aux[3], bool(self.dout & DO_K5) and self.aux[4])
                self.duty = (da, db, dc_); self.pwm = 1
            self.k_in_ms += 1
            if self.k_in_ms == 32 and self.pl is not None: self._contactors()
        if self.k_in_ms >= 32:
            self.k_in_ms = 0
            if self.can_on and self.t_ms % 100 == 0: self.send_cmd()
            self._slow(); self.t_ms += 1
            return True
        return False

    def ready(self):
        return bool(self.rx.get("Status", {}).get("Ready", 0)) and self.joined()

    def rec_all(self):
        r = list(self.recs)
        if self.pl is not None: r.append((self.t_off, self.pl.get_rec()))
        out = []
        for off, a in r:
            a = a.astype(np.float64).copy(); a[:, 0] += off; out.append(a)
        return np.concatenate(out) if out else np.zeros((0, 12))


# ---- kich ban ----
# moc thoi gian tinh tu luc CA 4 (hoac so mo-dun khoi dong dau) bao Ready
def load_std(t):
    if t < 0.05: return 0.0
    return 200e3 if t < 0.30 else (-200e3 if t < 0.55 else 50e3)
WIN_STD = [(0.22, 0.30, "chinh luu 200 kW"), (0.47, 0.55, "tra luoi 200 kW"), (0.67, 0.75, "chinh luu 50 kW")]

def load_n1(t):
    return 0.0 if t < 0.05 else 150e3
WIN_N1 = [(0.17, 0.25, "150 kW, 4 mo-dun"), (0.42, 0.50, "150 kW, con 3 mo-dun")]

def load_hot(t):
    return 0.0 if t < 0.05 else 150e3
WIN_HOT = [(0.17, 0.25, "150 kW, 3 mo-dun"), (2.20, 2.28, "150 kW, 4 mo-dun")]

GV_CAL = (0.3, -0.3, 0.1, 0.0)       # % sai so do ap bus sau khi hieu chuan
GV_RAW = (1.0, -1.0, 0.5, 0.0)       # % chua hieu chuan
SCEN = {
    # ten: (droop_v, sai so do ap, tai, cua so, t_end, tuy chon)
    "droop-2pct":      (17.6, GV_CAL, load_std, WIN_STD, 0.75, {}),
    "droop-2pct-doc":  (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6)),
    "droop-2pct-luoi-thap": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(plant=dict(Vll=342.0, h5=0.03, h7=0.02))),
    "droop-2pct-sai-so-1pct": (17.6, GV_RAW, load_std, WIN_STD, 0.75, {}),
    "droop-1pct":      (8.8, GV_CAL, load_std, WIN_STD, 0.75, {}),
    "khong-droop":   (0.0,  GV_CAL, load_std, WIN_STD, 0.75, {}),
    "bu-tai-khong-loc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(set={"par.ff_tau": 0.0})),
    "mat-bu-tai-doc-1": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=4e6, set={"par.ff_load": 0.0})),
    "mat-bu-tai-doc-2.5": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=10e6, set={"par.ff_load": 0.0})),
    # chi mo-dun 2 mat bu tai (Hall DC hong), 3 mo-dun kia binh thuong
    "mot-mat-bu-tai-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(set_one=(1, {"par.ff_load": 0.0}))),
    "mot-mat-bu-tai-doc-10": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, set_one=(1, {"par.ff_load": 0.0}))),
    "mot-mat-bu-tai-doc-1": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=4e6, set_one=(1, {"par.ff_load": 0.0}))),
    # (nguong CU ff_chk_ms = 300, giu de so sanh) cam bien Hall DC cua mo-dun 2 hong that; tai doi 10 MW/s, tang DC/DC ha con 1 MW/s 100 ms sau khi co FfLost
    "hall-zero-tu-dau": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, set={"par.obs_en": 0, "par.ff_chk_ms": 300}, hall=(2, "zero", -1.0))),
    "hall-zero-0.15": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, set={"par.obs_en": 0, "par.ff_chk_ms": 300}, hall=(2, "zero", 0.15))),
    "hall-freeze-0.15": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, set={"par.obs_en": 0, "par.ff_chk_ms": 300}, hall=(2, "freeze", 0.15))),
    "hall-gain05-tu-dau": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, set={"par.obs_en": 0, "par.ff_chk_ms": 300}, hall=(2, "gain05", -1.0))),
    "hall-rail-0.15": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, set={"par.obs_en": 0, "par.ff_chk_ms": 300}, hall=(2, "rail", 0.15))),
    # nhu tren nhung phat hien nhanh: ff_chk_ms = 50, tang DC/DC ha doc sau 20 ms
    "hall-zero-tu-dau-nhanh": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.02, set={"par.obs_en": 0, "par.ff_chk_ms": 50}, hall=(2, "zero", -1.0))),
    "hall-zero-0.15-nhanh": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.02, set={"par.obs_en": 0, "par.ff_chk_ms": 50}, hall=(2, "zero", 0.15))),
    "hall-freeze-0.15-nhanh": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.02, set={"par.obs_en": 0, "par.ff_chk_ms": 50}, hall=(2, "freeze", 0.15))),
    "hall-gain05-tu-dau-nhanh": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.02, set={"par.obs_en": 0, "par.ff_chk_ms": 50}, hall=(2, "gain05", -1.0))),
    "khong-hong-nhanh": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(follow=4e6, set={"par.ff_chk_ms": 50}, hall=(2, "none", 9.0))),
    "khong-hong-nhanh-doc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, set={"par.ff_chk_ms": 50}, hall=(2, "none", 9.0))),
    # nguong mac dinh 50 ms, tang DC/DC ha doc cham hon: 50 ms va 100 ms sau FfLost
    "hall-zero-tu-dau-tre-50": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.05, set={"par.obs_en": 0}, hall=(2, "zero", -1.0))),
    "hall-zero-0.15-tre-50": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.05, set={"par.obs_en": 0}, hall=(2, "zero", 0.15))),
    "hall-gain05-tu-dau-tre-50": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.05, set={"par.obs_en": 0}, hall=(2, "gain05", -1.0))),
    "hall-zero-tu-dau-tre-100": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.1, set={"par.obs_en": 0}, hall=(2, "zero", -1.0))),
    "hall-zero-0.15-tre-100": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.1, set={"par.obs_en": 0}, hall=(2, "zero", 0.15))),
    "hall-gain05-tu-dau-tre-100": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, follow=4e6, follow_dly=0.1, set={"par.obs_en": 0}, hall=(2, "gain05", -1.0))),
    # nguon doi chieu thu hai (uoc luong, mac dinh BAT). Cac kich ban hall-* o tren ghim obs_en = 0 de giu so lieu cu.
    "obs-zero-tu-dau": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, hall=(2, "zero", -1.0))),
    "obs-zero-tu-dau-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(hall=(2, "zero", -1.0))),
    "obs-zero-0.15": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, hall=(2, "zero", 0.15))),
    "obs-zero-0.15-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(hall=(2, "zero", 0.15))),
    "obs-freeze-0.15": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, hall=(2, "freeze", 0.15))),
    "obs-freeze-0.15-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(hall=(2, "freeze", 0.15))),
    "obs-gain05-tu-dau": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, hall=(2, "gain05", -1.0))),
    "obs-gain05-tu-dau-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(hall=(2, "gain05", -1.0))),
    "obs-rail-0.15": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(p_slew=40e6, hall=(2, "rail", 0.15))),
    "obs-rail-0.15-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(hall=(2, "rail", 0.15))),
    # dung sai tu bus: tu that lech so voi c_bus firmware biet. 'lech' = mo-dun 1, 3 +20 %; mo-dun 2, 4 -20 %
    "tu-m20-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), hall=(2, "none", 9.0))),
    "tu-p20-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(1.2, 1.2, 1.2, 1.2), hall=(2, "none", 9.0))),
    "tu-lech-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(1.2, 0.8, 1.2, 0.8), hall=(2, "none", 9.0))),
    "tu-m20-doc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), p_slew=40e6, hall=(2, "none", 9.0))),
    "tu-m20-freeze": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), p_slew=40e6, hall=(2, "freeze", 0.15))),
    "tu-lech-doc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(1.2, 0.8, 1.2, 0.8), p_slew=40e6, hall=(2, "none", 9.0))),
    "tu-lech-freeze": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(1.2, 0.8, 1.2, 0.8), p_slew=40e6, hall=(2, "freeze", 0.15))),
    "tu-m20-zero": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), p_slew=40e6, hall=(2, "zero", 0.15))),
    # mat bu tai (ff_load = 0, khong co uoc luong thay the) ket hop tu bus thieu
    "tu-m20-mat-bu-tai-doc-1": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), p_slew=4e6, set={"par.ff_load": 0.0})),
    "tu-m20-mat-bu-tai-doc-0.5": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), p_slew=2e6, set={"par.ff_load": 0.0})),
    "tu-lech-mat-bu-tai-doc-1": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(1.2, 0.8, 1.2, 0.8), p_slew=4e6, set={"par.ff_load": 0.0})),
    "tu-m20-mot-mat-bu-tai-doc-1": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), p_slew=4e6, set_one=(1, {"par.ff_load": 0.0}))),
    "tu-m20-mot-mat-bu-tai-doc-10": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), p_slew=40e6, set_one=(1, {"par.ff_load": 0.0}))),
    # hai nua bus lech nhau: 'nua' = ca 4 mo-dun C1 -20 %, C2 +20 %; 'nua-xen' = mo-dun 1, 3 nua tren nho, mo-dun 2, 4 nua duoi nho
    "tu-nua-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), ckc2=(1.2, 1.2, 1.2, 1.2), hall=(2, "none", 9.0))),
    "tu-nua-doc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), ckc2=(1.2, 1.2, 1.2, 1.2), p_slew=40e6, hall=(2, "none", 9.0))),
    "tu-nua-xen-buoc": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 1.2, 0.8, 1.2), ckc2=(1.2, 0.8, 1.2, 0.8), hall=(2, "none", 9.0))),
    "tu-nua-freeze": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), ckc2=(1.2, 1.2, 1.2, 1.2), p_slew=40e6, hall=(2, "freeze", 0.15))),
    "tu-nua-mat-bu-tai-doc-1": (17.6, GV_CAL, load_std, WIN_STD, 0.75, dict(ckc=(0.8, 0.8, 0.8, 0.8), ckc2=(1.2, 1.2, 1.2, 1.2), p_slew=4e6, set={"par.ff_load": 0.0})),
    "droop-2pct-mat-1": (17.6, GV_CAL, load_n1, WIN_N1, 0.50, dict(trip=(3, 0.27))),
    "droop-2pct-vao-nong": (17.6, GV_CAL, load_hot, WIN_HOT, 2.28, dict(late=(4, 0.30))),
}


def cli_set():
    """--set par.x=1.0,par.y=2 : ghi de tham so (de do tim); --tag ten : hau to ten file ket qua"""
    d = {}
    for i, a in enumerate(sys.argv):
        if a == "--set":
            for kv in sys.argv[i + 1].split(","):
                k, v = kv.split("="); d[k] = float(v)
    return d

def cli_tag():
    return ("-" + sys.argv[sys.argv.index("--tag") + 1]) if "--tag" in sys.argv else ""

def run_scen(name, verbose=True):
    droop, gv, load, wins, t_end, opt = SCEN[name]
    opt = dict(opt); opt["set"] = dict(opt.get("set", {}), **cli_set())
    mods_done = []
    t0w = time.time()
    pk = dict(TR6); pk.update(opt.get("plant", {}))
    lc, rc = 0.0, 0.0
    if "--xf" in sys.argv:                           # --xf Lc_uH,Rc_mOhm,Ls_uH,Rs_mOhm : mot bien ap, phan ro chung + phan ro rieng
        x = [float(v) for v in sys.argv[sys.argv.index("--xf") + 1].split(",")]
        lc, rc = x[0] * 1e-6, x[1] * 1e-3; pk["Lg"] = x[2] * 1e-6; pk["Rg"] = x[3] * 1e-3
    xf = (lc, rc, pk["Lg"], pk["Rg"])
    ckc = opt.get("ckc", (1.0,) * N)                 # he so tu bus THAT cua tung mo-dun so voi danh dinh (firmware van tin c_bus = 1500 uF)
    ckc2 = opt.get("ckc2", ckc)                      # he so rieng cho nua duoi (C2); mac dinh = nua tren -> hai nua bang nhau
    mods = [Mod(i + 1, dict(pk, C1=3000e-6 * ckc[i], C2=3000e-6 * ckc2[i]), gv[i]) for i in range(N)]
    for i, m in enumerate(mods): m.g_link = 1.0 / (R_LINK + TC / (C_MOD * 2.0 * ckc[i] * ckc2[i] / (ckc[i] + ckc2[i])))
    for m in mods:
        if m.boot() is None: return dict(name=name, err="mo-dun %d khong ra khoi INIT: %s" % (m.idx, m.fw.fault_names()))
    for m in mods:                                   # sau boot(): Bench khoi tao lai firmware trong __init__
        m.fw.set("par.droop_v", droop)
        for k, v in opt.get("set", {}).items(): m.fw.set(k, v)
        if len(mods_done) == opt.get("set_one", (None,))[0]:               # ghi de rieng cho MOT mo-dun (chi so tu 0)
            for k, v in opt["set_one"][1].items(): m.fw.set(k, v)
        mods_done.append(1)
    late = opt.get("late"); trip = opt.get("trip"); p_slew = opt.get("p_slew", 0.0)
    hall = opt.get("hall"); t_ffl = {}; t_follow = None      # hall = (mo-dun, kieu, t); follow = tang DC/DC ha doc khi thay FfLost
    if hall: mods[hall[0] - 1].hall = (hall[1], hall[2])
    first = [m for m in mods if not (late and m.idx == late[0])]
    for m in first: m.cmd["Run"] = 1
    reff = R_LINK + TC / C_MOD
    vb = 0.0; pload = 0.0; t_glob = 0.0; t_run = None; n = 0; ms = []; done_trip = False; done_late = False
    vb_min = 1e9; vb_max = 0.0
    n_max = int(8.0 / TC)
    while n < n_max:
        J = [m for m in mods if m.joined()]
        if t_run is None and all(m.ready() for m in first):
            t_run = t_glob
            for m in mods: m.events.append((m.t_ms, "ca %d mo-dun Ready, bus chung %.0f V" % (len(first), vb)))
        tr = t_glob - t_run if t_run is not None else -1.0
        pt = load(tr) if t_run is not None else 0.0
        if p_slew > 0: pload += max(-p_slew * TC, min(p_slew * TC, pt - pload))
        else: pload = pt
        pext = {}
        if J:
            il = pload / vb if vb > 100.0 else 0.0
            vs = [m.vdc() for m in J]
            gs = [m.g_link for m in J]
            vb = (sum(g * v for g, v in zip(gs, vs)) - il) / sum(gs)
            for m, v, g in zip(J, vs, gs): pext[m.idx] = (v - vb) * g * v
            if t_run is not None:
                vb_min = min(vb_min, vb); vb_max = max(vb_max, vb)
        if trip and not done_trip and tr >= trip[1]:
            mods[trip[0] - 1].epo_ok = False; done_trip = True
            mods[trip[0] - 1].events.append((mods[trip[0] - 1].t_ms, "MO PHONG: EPO mo-dun nay (mat 1 mo-dun khi dang mang tai)"))
        if late and not done_late and tr >= late[1]:
            mods[late[0] - 1].cmd["Run"] = 1; done_late = True
            mods[late[0] - 1].events.append((mods[late[0] - 1].t_ms, "lenh chay (vao bus chung dang mang tai)"))
        if late:
            lm = mods[late[0] - 1]
            lm.hot_bus = vb if (J and not lm.joined()) else (None if lm.joined() else lm.hot_bus)
        for m in mods: m.tr = tr
        tick_ms = False
        for m in mods: tick_ms = m.tick(pext.get(m.idx, 0.0), t_glob) or tick_ms
        if tick_ms and t_run is not None:
            for m in mods:
                if m.idx not in t_ffl and int(m.fw.get("prot.ff_lost")): t_ffl[m.idx] = tr
            if opt.get("follow") and t_ffl and t_follow is None and tr >= min(t_ffl.values()) + opt.get("follow_dly", 0.1):   # tre phan ung cua tang DC/DC
                t_follow = tr; p_slew = opt["follow"]
        act = [m for m in mods if m.pending is not None and m.pl is not None]
        if act:
            half4([m.pl for m in act], [m.pending for m in act], lc, rc)
            for m in act: m.v = m.vdc(); m.vout = m.pl.vout; m.pending = None
        n += 1; t_glob = n * TC
        if tick_ms:
            ms.append([tr, vb, pload] + [m.fw.get("ctrl.pl_lp") for m in mods] + [m.fw.get("ctrl.vref_eff") for m in mods]
                      + [m.fw.get("seq.state") for m in mods])
            if verbose and mods[0].t_ms % 200 == 0:
                print("   t=%5d ms  %s  bus=%7.1f V  tai=%6.1f kW  P=%s kW" % (
                    mods[0].t_ms, "/".join(m.fw.state()[:4] for m in mods), vb, pload / 1e3,
                    " ".join("%6.1f" % (m.fw.get("ctrl.pl_lp") / 1e3) for m in mods)), flush=True)
            if t_run is not None and tr >= t_end: break
            if t_run is None and any(m.fw.state() == "FAULT" for m in first): break
    res = dict(t_ffl=t_ffl, t_follow=t_follow, xf=xf, name=name, droop=droop, gv=gv, wall=time.time() - t0w, mods=[], t_run=t_run, opt=opt, wins=[],
               vb=(vb_min, vb_max))
    if t_run is None:
        res["err"] = "khong toi Ready: " + ", ".join("%d:%s %s" % (m.idx, m.state(), m.fw.fault_names()) for m in mods); return res
    msa = np.array(ms, dtype=float)
    recs = [m.rec_all() for m in mods]
    for m, rec in zip(mods, recs):
        mm = rec[:, 0] >= t_run
        res["mods"].append(dict(idx=m.idx, state=m.state(), faults=m.fw.fault_names(), warn=int(m.fw.get("prot.warn")),
                                events=list(m.events), trace=list(m.trace),
                                ipk=float(np.abs(rec[mm, 1:4]).max()) if mm.any() else 0.0,
                                vh=float(max(rec[mm, 8].max(), rec[mm, 9].max())) if mm.any() else 0.0))
    for a, b, lab in wins:
        row = dict(lab=lab, p=[], irms=[], thd=[], pf=[])
        sel = (msa[:, 0] >= a) & (msa[:, 0] < b)
        row["vb"] = float(msa[sel, 1].mean()) if sel.any() else float("nan")
        for m, rec in zip(mods, recs):
            t = rec[:, 0]; w = (t >= t_run + a) & (t < t_run + b)
            if w.sum() < 100 or t[w][-1] - t[w][0] < (b - a) * 0.95:
                row["p"].append(None); row["irms"].append(None); row["thd"].append(None); row["pf"].append(None); continue
            row["p"].append(float(np.mean(rec[w, 11] * (rec[w, 8] + rec[w, 9]))))
            try:
                mt = metrics(rec.astype(np.float32) if False else rec, t_run + a, t_run + b)
                row["irms"].append(mt["Irms"]); row["thd"].append(mt["THD50"]); row["pf"].append(mt["PF"])
            except Exception:
                row["irms"].append(None); row["thd"].append(None); row["pf"].append(None)
        res["wins"].append(row)
    res["ms"] = msa
    if "--dump" in sys.argv:
        for m, rec in zip(mods, recs):
            np.save(os.path.join(BUILD, "song-song-%s-m%d.npy" % (name, m.idx)), np.column_stack([rec[::16, 0] - t_run, rec[::16, 8] + rec[::16, 9], rec[::16, 11], rec[::16, 1], rec[::16, 4]]).astype(np.float32))
    return res


def fmt(res):
    L = ["### 4 mo-dun chung bus DC - kich ban `%s`" % res["name"], ""]
    if "err" in res: return "\n".join(L + ["**KHONG CHAY DUOC:** %s" % res["err"], ""])
    L += ["droop_v = %.1f V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: %s %%; dien tro noi hieu dung %.0f mOhm."
          % (res["droop"], ", ".join("%+.1f" % g for g in res["gv"]), (R_LINK + TC / C_MOD) * 1e3),
          "Bien ap: phan ro CHUNG %.0f uH + %.0f mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap %.0f uH + %.0f mOhm."
          % (res["xf"][0] * 1e6, res["xf"][1] * 1e3, res["xf"][2] * 1e6, res["xf"][3] * 1e3), ""]
    if res["opt"].get("hall"):
        h = res["opt"]["hall"]
        L += ["Cam bien Hall DC cua mo-dun %d hong kieu `%s` tu t = %.2f s ke tu luc Ready. FfLost: %s. Tang DC/DC ha doc: %s." % (
            h[0], h[1], h[2], ", ".join("mo-dun %d luc %.3f s" % kv for kv in sorted(res["t_ffl"].items())) or "KHONG mo-dun nao bao",
            ("luc %.3f s" % res["t_follow"]) if res["t_follow"] is not None else "khong"), ""]
    if res["opt"].get("set"): L += ["Tham so ghi de: " + ", ".join("%s = %g" % kv for kv in sorted(res["opt"]["set"].items())), ""]
    L += ["| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |", "|---|---|---|---|---|---|---|"]
    def f(v, fm): return "-" if v is None else fm % v
    for r in res["wins"]:
        ps = [p for p in r["p"] if p is not None]
        act = [p for p in ps if abs(p) > 500.0] or ps
        avg = sum(act) / len(act) if act else float("nan")
        dev = max(abs(p - avg) for p in act) if act else float("nan")
        L.append("| %s | %.1f | %s | %.1f | %s | %s | %s |" % (
            r["lab"], r["vb"], " / ".join(f(p / 1e3 if p is not None else None, "%.1f") for p in r["p"]), dev / 1e3,
            " / ".join(f(v, "%.1f") for v in r["irms"]), " / ".join(f(v, "%.2f") for v in r["thd"]), " / ".join(f(v, "%.4f") for v in r["pf"])))
    L += ["", "Bus chung tu luc Ready: %.0f .. %.0f V." % res["vb"], ""]
    L += ["| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |", "|---|---|---|---|---|---|"]
    for m in res["mods"]:
        L.append("| %d | %s | %s | 0x%X | %.0f | %.0f |" % (m["idx"], m["state"], ", ".join(m["faults"]) or "khong", m["warn"], m["ipk"], m["vh"]))
    L.append("")
    for m in res["mods"]:
        ev = [e for e in m["events"] if "Ready" not in e[1] or m["idx"] == 1]
        L += ["- mo-dun %d: " % m["idx"] + "; ".join("t = %d ms: %s" % e for e in ev)]
    L += ["", "Thoi gian chay: %.0f s." % res["wall"], ""]
    return "\n".join(L)


def main():
    names = [a for a in sys.argv[1:] if a in SCEN] or list(SCEN)
    os.makedirs(OUT, exist_ok=True)
    for n in names:
        print("=== %s ===" % n, flush=True)
        res = run_scen(n, verbose="-q" not in sys.argv)
        s = fmt(res); print(s, flush=True)
        with open(os.path.join(OUT, "song-song-%s%s.md" % (n, cli_tag())), "w", encoding="utf-8") as f: f.write(s + "\n")
        if "ms" in res: np.save(os.path.join(BUILD, "song-song-%s.npy" % n), res["ms"])
    return 0

if __name__ == "__main__":
    sys.exit(main())
