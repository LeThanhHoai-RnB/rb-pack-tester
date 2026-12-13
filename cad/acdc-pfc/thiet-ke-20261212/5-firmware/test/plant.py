"""plant.py - MO HINH MACH LUC chuyen mach, tach tu 2-mo-phong/sim_afe.py (ham run) de bo dieu khien nam NGOAI
(ma C cua firmware goi qua ctypes). Phuong trinh mach, PWM 3 muc cung pha, dead-time: giu nguyen nhu ban goc.
Khong sua file goc; test_plant_copy.py kiem ban sao nay cho ket qua trung voi sim_afe.py o vong ho.

Them so voi ban goc (chi kich hoat khi duoc yeu cau):
  - che do tach dao: tai RLC song song tai diem dau noi + may cat luoi (kiem chong tach dao)
  - nhanh nap mem DC: tu ngoai C_ext noi qua 220 Ohm (K5) hoac truc tiep (K3)
  - bo so sanh bao ve cung (qua dong +-190 A, qua ap 488.3 V/nua bus) de mo phong chot cung
Buoc tinh: 1/128 chu ky song mang (0.49 us); half() tien 64 buoc = 1 chu ky dieu khien 32 kHz."""
import math
import numpy as np

P0 = dict(Vll=400.0, f=50.0, Lg=50e-6, Rg=5e-3, L1=300e-6, R1=8e-3, L2=50e-6, R2=3e-3, Cf=20e-6, Rd=0.5,
          C1=3000e-6, C2=3000e-6, Rb=50e3, fsw=16000.0, tdead=1.5e-6, h5=0.0, h7=0.0, unb=0.0,
          hw_oc=190.0, hw_ov=488.3,
          isl_R=0.0, isl_L=0.0, isl_C=0.0,          # tai RLC (moi pha, dau sao) cho che do tach dao; isl_R = 0 -> tat
          C_ext=0.0, R_pre=220.0)                    # tu ngoai phia cong DC

NP_ = 128
HALF = 64
DEC = 4


class Plant:
    def __init__(self, **kw):
        p = dict(P0); p.update(kw); self.p = p
        self.dt = 1.0 / p["fsw"] / NP_
        self.ndt = int(round(p["tdead"] / self.dt))
        self.w = 2 * math.pi * p["f"]
        self.Vm = p["Vll"] * math.sqrt(2.0 / 3.0)
        self.n = 0                                   # chi so buoc toan cuc: t = n * dt, pha song mang = n & 127
        self.i1 = [0.0, 0.0, 0.0]; self.i2 = [0.0, 0.0, 0.0]
        self.vc = [self.Vm, -self.Vm / 2, -self.Vm / 2]
        self.v1 = self.v2 = 283.0
        self.cur = [0, 0, 0]; self.dcnt = [0, 0, 0]; self.lo = [0, 0, 0]; self.lev = [0, 0, 0]
        self.ipk = 0.0
        self.hw_trip = False
        self.grid_on = True
        self.vp = [0.0, 0.0, 0.0]; self.iL = [0.0, 0.0, 0.0]; self.ig = [0.0, 0.0, 0.0]
        self.vout = 0.0
        self.rec = []                                # danh sach khoi numpy (moi half 16 hang)
        self.vpcc = [0.0, 0.0, 0.0]
        self.th0 = 0.0                               # goc luoi tai t = 0
        self.island = p["isl_R"] > 0

    # ---- ap nguon luoi tai thoi diem t ----
    def grid(self, t):
        p = self.p; Vm = self.Vm; wt = self.w * t + self.th0
        ga = Vm * math.cos(wt); gb = Vm * math.cos(wt - 2.0943951); gc = Vm * math.cos(wt + 2.0943951)
        if p["h5"]:
            h = p["h5"] * Vm
            ga += h * math.cos(5 * wt); gb += h * math.cos(5 * (wt - 2.0943951)); gc += h * math.cos(5 * (wt + 2.0943951))
        if p["h7"]:
            h = p["h7"] * Vm
            ga += h * math.cos(7 * wt); gb += h * math.cos(7 * (wt - 2.0943951)); gc += h * math.cos(7 * (wt + 2.0943951))
        if p["unb"]: ga *= (1 - p["unb"])
        return ga, gb, gc

    def start(self, t, vdc, th0=None):
        """Dat trang thai dau luc firmware bat xung: dong = 0, tu loc bam ap luoi, bus = vdc."""
        self.n = int(round(t / self.dt)) & ~127      # bat dau tai dau chu ky song mang
        if th0 is not None: self.th0 = th0 - self.w * self.n * self.dt
        g = self.grid(self.n * self.dt)
        self.i1 = [0.0, 0.0, 0.0]; self.i2 = [0.0, 0.0, 0.0]; self.vc = list(g)
        self.vp = list(g); self.iL = [0.0, 0.0, 0.0]; self.ig = [0.0, 0.0, 0.0]
        self.v1 = self.v2 = vdc / 2
        self.cur = [0, 0, 0]; self.dcnt = [0, 0, 0]; self.lo = [0, 0, 0]; self.lev = [0, 0, 0]
        if self.island: self.island_init()

    def island_init(self):
        """Khoi tao dong cuon cam tai RLC o xac lap (dien ap PCC ~ ap luoi)."""
        p = self.p; t = self.n * self.dt; wt = self.w * t + self.th0
        X = self.w * p["isl_L"]
        for k, sh in enumerate((0.0, -2.0943951, 2.0943951)):
            self.vp[k] = self.Vm * math.cos(wt + sh)
            self.iL[k] = self.Vm / X * math.sin(wt + sh)
            self.ig[k] = self.i2[k] - self.vp[k] / p["isl_R"] - self.iL[k] + self.Vm * self.w * p["isl_C"] * math.sin(wt + sh)

    def sample(self):
        """Gia tri tai thoi diem lay mau (dau moi nua chu ky): (i1a,i1b,i1c, ua,ub,uc, v1, v2, t)."""
        p = self.p; t = self.n * self.dt
        if self.island:
            ua, ub, uc = self.vp
        else:
            Rd = p["Rd"]; L2t = p["L2"] + p["Lg"]; r = p["Lg"] / L2t
            ga, gb, gc = self.grid(t)
            ea = self.vc[0] + Rd * (self.i1[0] - self.i2[0]); eb = self.vc[1] + Rd * (self.i1[1] - self.i2[1]); ec = self.vc[2] + Rd * (self.i1[2] - self.i2[2])
            ua = ga + r * (ea - ga); ub = gb + r * (eb - gb); uc = gc + r * (ec - gc)
        return self.i1[0], self.i1[1], self.i1[2], ua, ub, uc, self.v1, self.v2, t

    def half(self, ma, mb, mc, Pl, k3=True, k5=False, record=True):
        """Tien 64 buoc voi he so dieu che (ma, mb, mc) giu nguyen. Pl = cong suat tai DC [W] (chi khi k3 dong)."""
        p = self.p; dt = self.dt; ndt = self.ndt; w = self.w; Vm = self.Vm; th0 = self.th0
        L1, R1, Cf, Rd = p["L1"], p["R1"], p["Cf"], p["Rd"]
        island = self.island; grid_on = self.grid_on
        if island:
            L2t, R2t = p["L2"], p["R2"]; Lg = p["Lg"]; Rg = p["Rg"]
            Rl, Ll, Cl = p["isl_R"], p["isl_L"], p["isl_C"]; kLl = dt / Ll; kCl = dt / Cl; kLg = dt / Lg
            vpa, vpb, vpc = self.vp; iLa, iLb, iLc = self.iL; iga, igb, igc = self.ig
        else:
            L2t, R2t, Lg = p["L2"] + p["Lg"], p["R2"] + p["Rg"], p["Lg"]
        C1, C2, Rb = p["C1"], p["C2"], p["Rb"]
        kL1, kL2, kC = dt / L1, dt / L2t, dt / Cf
        h5, h7, unb = p["h5"], p["h7"], p["unb"]
        i1a, i1b, i1c = self.i1; i2a, i2b, i2c = self.i2; vca, vcb, vcc = self.vc
        v1, v2 = self.v1, self.v2
        ca, cb, cc = self.cur; da, db, dc_ = self.dcnt; loa, lob, loc = self.lo; la, lb, lc = self.lev
        ipk = self.ipk; oc = p["hw_oc"]; ov = p["hw_ov"]; trip = self.hw_trip
        vout = self.vout; Cext = p["C_ext"]; Rpre = p["R_pre"]
        cos = math.cos; n0 = self.n; r_ = Lg / L2t if not island else 0.0
        out = np.zeros((HALF // DEC, 12), dtype=np.float32) if record else None
        vpa_rec = 0.0
        for k in range(HALF):
            n = n0 + k; j = n & 127; t = n * dt
            cu = (j + 0.5) / HALF if j < HALF else (NP_ - j - 0.5) / HALF
            cl = cu - 1.0
            na = 1 if ma > cu else (0 if ma > cl else -1)
            nb = 1 if mb > cu else (0 if mb > cl else -1)
            nc = 1 if mc > cu else (0 if mc > cl else -1)
            if na != ca: loa = min(na, ca); da = ndt; ca = na
            if nb != cb: lob = min(nb, cb); db = ndt; cb = nb
            if nc != cc: loc = min(nc, cc); dc_ = ndt; cc = nc
            if da: da -= 1; la = loa if i1a > 0 else loa + 1
            else: la = ca
            if db: db -= 1; lb = lob if i1b > 0 else lob + 1
            else: lb = cb
            if dc_: dc_ -= 1; lc = loc if i1c > 0 else loc + 1
            else: lc = cc
            va = v1 if la == 1 else (-v2 if la == -1 else 0.0)
            vb = v1 if lb == 1 else (-v2 if lb == -1 else 0.0)
            vc = v1 if lc == 1 else (-v2 if lc == -1 else 0.0)
            wt = w * t + th0
            ga = Vm * cos(wt); gb = Vm * cos(wt - 2.0943951); gc = Vm * cos(wt + 2.0943951)
            if h5: ga += h5 * Vm * cos(5 * wt); gb += h5 * Vm * cos(5 * (wt - 2.0943951)); gc += h5 * Vm * cos(5 * (wt + 2.0943951))
            if h7: ga += h7 * Vm * cos(7 * wt); gb += h7 * Vm * cos(7 * (wt - 2.0943951)); gc += h7 * Vm * cos(7 * (wt + 2.0943951))
            if unb: ga *= (1 - unb)
            ira = i1a - i2a; irb = i1b - i2b; irc = i1c - i2c
            ea = vca + Rd * ira; eb = vcb + Rd * irb; ec = vcc + Rd * irc
            xa_ = va - ea; xb_ = vb - eb; xc_ = vc - ec; cm = (xa_ + xb_ + xc_) / 3
            i1a += kL1 * (xa_ - cm - R1 * i1a); i1b += kL1 * (xb_ - cm - R1 * i1b); i1c += kL1 * (xc_ - cm - R1 * i1c)
            if island:
                ya = ea - vpa; yb = eb - vpb; yc = ec - vpc; cm2 = (ya + yb + yc) / 3
                i2a += kL2 * (ya - cm2 - R2t * i2a); i2b += kL2 * (yb - cm2 - R2t * i2b); i2c += kL2 * (yc - cm2 - R2t * i2c)
                if grid_on:
                    za = vpa - ga; zb = vpb - gb; zc = vpc - gc; cm3 = (za + zb + zc) / 3
                    iga += kLg * (za - cm3 - Rg * iga); igb += kLg * (zb - cm3 - Rg * igb); igc += kLg * (zc - cm3 - Rg * igc)
                else:
                    iga = igb = igc = 0.0
                iLa += kLl * vpa; iLb += kLl * vpb; iLc += kLl * vpc
                vpa += kCl * (i2a - vpa / Rl - iLa - iga); vpb += kCl * (i2b - vpb / Rl - iLb - igb); vpc += kCl * (i2c - vpc / Rl - iLc - igc)
                vpa_rec = vpa
            else:
                ya = ea - ga; yb = eb - gb; yc = ec - gc; cm2 = (ya + yb + yc) / 3
                i2a += kL2 * (ya - cm2 - R2t * i2a); i2b += kL2 * (yb - cm2 - R2t * i2b); i2c += kL2 * (yc - cm2 - R2t * i2c)
                vpa_rec = ga + r_ * (ya - cm2)
            vca += kC * (i1a - i2a); vcb += kC * (i1b - i2b); vcc += kC * (i1c - i2c)
            iP = (i1a if la == 1 else 0.0) + (i1b if lb == 1 else 0.0) + (i1c if lc == 1 else 0.0)
            iN = (i1a if la == -1 else 0.0) + (i1b if lb == -1 else 0.0) + (i1c if lc == -1 else 0.0)
            vdc = v1 + v2
            if k3: Il = Pl / vdc; vout = vdc
            elif k5 and Cext > 0:
                Il = (vdc - vout) / Rpre; vout += dt / Cext * Il
            else: Il = 0.0
            v1 += dt / C1 * (-iP - Il - v1 / Rb); v2 += dt / C2 * (iN - Il - v2 / Rb)
            a = i1a if i1a > 0 else -i1a
            b = i1b if i1b > 0 else -i1b
            c = i1c if i1c > 0 else -i1c
            if b > a: a = b
            if c > a: a = c
            if a > ipk: ipk = a
            if a > oc or v1 > ov or v2 > ov: trip = True
            if record and (n % DEC) == 0:
                out[k // DEC] = (t, i1a, i1b, i1c, i2a, i2b, i2c, vpa_rec, v1, v2, la, Il)
        self.n = n0 + HALF
        self.i1 = [i1a, i1b, i1c]; self.i2 = [i2a, i2b, i2c]; self.vc = [vca, vcb, vcc]
        self.v1, self.v2 = v1, v2
        self.cur = [ca, cb, cc]; self.dcnt = [da, db, dc_]; self.lo = [loa, lob, loc]; self.lev = [la, lb, lc]
        self.ipk = ipk; self.hw_trip = trip; self.vout = vout
        if island: self.vp = [vpa, vpb, vpc]; self.iL = [iLa, iLb, iLc]; self.ig = [iga, igb, igc]
        if record: self.rec.append(out)

    def get_rec(self):
        return np.concatenate(self.rec) if self.rec else np.zeros((0, 12), dtype=np.float32)
