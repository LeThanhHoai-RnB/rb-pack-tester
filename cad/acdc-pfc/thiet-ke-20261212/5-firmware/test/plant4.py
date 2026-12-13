"""plant4.py - NHIEU MACH LUC CHUNG MOT BIEN AP (1 so cap, moi mo-dun 1 thu cap rieng).

So do tuong duong moi pha (quy ve thu cap, thu tu thuan/nghich):
    luoi g --[Lc, Rc: dien khang ro CHUNG (so cap + luoi)]-- nut vp --[Ls_k, Rs_k: ro RIENG cua thu cap k]--[L2]-- loc LCL mo-dun k
Lc mang tong dong cua moi mo-dun -> cac mo-dun anh huong nhau qua vp. Moi thu cap cach ly rieng nen thanh phan thu tu khong
cua tung mo-dun van bi loai rieng (nhu plant.py).

half4() tien 64 buoc cho moi Plant dang chay, CUNG LUC, giai nut vp o tung buoc 0.49 us:
    vp * (1 + Lc * sum(1/Lk)) = g + Rc * sum(i2_k) + Lc * sum((e_k - R_k * i2_k) / Lk)
Phuong trinh tung mo-dun chep nguyen tu Plant.half (nhanh khong tach dao); Ls_k, Rs_k lay tu tham so "Lg", "Rg" cua Plant.
Voi Lc = Rc = 0 ket qua phai trung Plant.half (test_plant4.py kiem)."""
import math
import numpy as np
from plant import Plant, NP_, HALF, DEC


class PlantC(Plant):
    """Plant co ap 'luoi' nhin tu mo-dun = ap nut chung vp (dat boi half4)."""
    vp_now = None

    def grid(self, t):
        if self.vp_now is not None: return self.vp_now
        return Plant.grid(self, t)


def _node(pls, ref, Lc, Rc, t):
    """Ap nut chung tai thoi diem t tu trang thai hien tai (dung cho sample())."""
    g = Plant.grid(ref, t)
    if Lc == 0.0 and Rc == 0.0: return g
    B = 0.0; A = [0.0, 0.0, 0.0]; S = [0.0, 0.0, 0.0]
    for pl in pls:
        p = pl.p; Lk = p["L2"] + p["Lg"]; Rk = p["R2"] + p["Rg"]; Rd = p["Rd"]
        e = [pl.vc[j] + Rd * (pl.i1[j] - pl.i2[j]) for j in range(3)]
        cm = (e[0] + e[1] + e[2]) / 3
        B += 1.0 / Lk
        for j in range(3):
            A[j] += (e[j] - cm - Rk * pl.i2[j]) / Lk; S[j] += pl.i2[j]
    gm = (g[0] + g[1] + g[2]) / 3
    return tuple((g[j] - gm + Rc * S[j] + Lc * A[j]) / (1.0 + Lc * B) for j in range(3))


def half4(pls, args, Lc, Rc, record=True):
    """pls: danh sach PlantC dang chuyen mach; args[k] = (ma, mb, mc, Pl, k3, k5). Tien 64 buoc."""
    M = len(pls)
    if M == 0: return
    ref = pls[0]
    dt = ref.dt; w = ref.w; Vm = ref.Vm; th0 = ref.th0; nref = ref.n
    h5, h7, unb = ref.p["h5"], ref.p["h7"], ref.p["unb"]
    cos = math.cos
    # tham so + trang thai tung mo-dun vao bien cuc bo
    P = [pl.p for pl in pls]
    kL1 = [dt / p["L1"] for p in P]; R1 = [p["R1"] for p in P]
    Lk = [p["L2"] + p["Lg"] for p in P]; kL2 = [dt / l for l in Lk]; R2t = [p["R2"] + p["Rg"] for p in P]
    rr = [p["Lg"] / (p["L2"] + p["Lg"]) for p in P]
    kC = [dt / p["Cf"] for p in P]; Rd = [p["Rd"] for p in P]
    C1 = [p["C1"] for p in P]; C2 = [p["C2"] for p in P]; Rb = [p["Rb"] for p in P]
    oc = [p["hw_oc"] for p in P]; ov = [p["hw_ov"] for p in P]; Cext = [p["C_ext"] for p in P]; Rpre = [p["R_pre"] for p in P]
    ndt = [pl.ndt for pl in pls]; n0 = [pl.n for pl in pls]
    B = sum(1.0 / l for l in Lk); den = 1.0 / (1.0 + Lc * B); invL = [1.0 / l for l in Lk]
    i1 = [list(pl.i1) for pl in pls]; i2 = [list(pl.i2) for pl in pls]; vc = [list(pl.vc) for pl in pls]
    v1 = [pl.v1 for pl in pls]; v2 = [pl.v2 for pl in pls]
    cur = [list(pl.cur) for pl in pls]; dcnt = [list(pl.dcnt) for pl in pls]; lo = [list(pl.lo) for pl in pls]; lev = [list(pl.lev) for pl in pls]
    ipk = [pl.ipk for pl in pls]; trip = [pl.hw_trip for pl in pls]; vout = [pl.vout for pl in pls]
    out = [np.zeros((HALF // DEC, 12), dtype=np.float32) if record else None for _ in pls]
    e = [[0.0, 0.0, 0.0] for _ in pls]; vl = [[0.0, 0.0, 0.0] for _ in pls]
    Il = [0.0] * M; vprec = [0.0] * M
    for k in range(HALF):
        t = (nref + k) * dt
        wt = w * t + th0
        ga = Vm * cos(wt); gb = Vm * cos(wt - 2.0943951); gc = Vm * cos(wt + 2.0943951)
        if h5: ga += h5 * Vm * cos(5 * wt); gb += h5 * Vm * cos(5 * (wt - 2.0943951)); gc += h5 * Vm * cos(5 * (wt + 2.0943951))
        if h7: ga += h7 * Vm * cos(7 * wt); gb += h7 * Vm * cos(7 * (wt - 2.0943951)); gc += h7 * Vm * cos(7 * (wt + 2.0943951))
        if unb: ga *= (1 - unb)
        Aa = Ab = Ac = 0.0; Sa = Sb = Sc = 0.0
        # ---- pha 1: muc dien ap cau, sdd e cua tung mo-dun ----
        for m in range(M):
            ma, mb, mc = args[m][0], args[m][1], args[m][2]
            n = n0[m] + k; j = n & 127
            cu = (j + 0.5) / HALF if j < HALF else (NP_ - j - 0.5) / HALF
            cl = cu - 1.0
            cm_ = cur[m]; dm = dcnt[m]; lm = lo[m]; lv = lev[m]; im = i1[m]
            for ph, mm in ((0, ma), (1, mb), (2, mc)):
                nn = 1 if mm > cu else (0 if mm > cl else -1)
                if nn != cm_[ph]: lm[ph] = min(nn, cm_[ph]); dm[ph] = ndt[m]; cm_[ph] = nn
                if dm[ph]: dm[ph] -= 1; lv[ph] = lm[ph] if im[ph] > 0 else lm[ph] + 1
                else: lv[ph] = cm_[ph]
                vl[m][ph] = v1[m] if lv[ph] == 1 else (-v2[m] if lv[ph] == -1 else 0.0)
            i2m = i2[m]; vcm = vc[m]; rd = Rd[m]
            ea = vcm[0] + rd * (im[0] - i2m[0]); eb = vcm[1] + rd * (im[1] - i2m[1]); ec = vcm[2] + rd * (im[2] - i2m[2])
            e[m][0] = ea; e[m][1] = eb; e[m][2] = ec
            if Lc or Rc:
                cme = (ea + eb + ec) / 3; il = invL[m]; r = R2t[m]
                Aa += (ea - cme - r * i2m[0]) * il; Ab += (eb - cme - r * i2m[1]) * il; Ac += (ec - cme - r * i2m[2]) * il
                Sa += i2m[0]; Sb += i2m[1]; Sc += i2m[2]
        # ---- nut chung ----
        if Lc or Rc:
            gm = (ga + gb + gc) / 3
            vpa = (ga - gm + Rc * Sa + Lc * Aa) * den; vpb = (gb - gm + Rc * Sb + Lc * Ab) * den; vpc = (gc - gm + Rc * Sc + Lc * Ac) * den
        else:
            vpa, vpb, vpc = ga, gb, gc
        # ---- pha 2: tich phan tung mo-dun ----
        for m in range(M):
            im = i1[m]; i2m = i2[m]; vcm = vc[m]; em = e[m]; vm_ = vl[m]; lv = lev[m]
            xa_ = vm_[0] - em[0]; xb_ = vm_[1] - em[1]; xc_ = vm_[2] - em[2]; cm = (xa_ + xb_ + xc_) / 3
            k1 = kL1[m]; r1 = R1[m]
            i1a = im[0] + k1 * (xa_ - cm - r1 * im[0]); i1b = im[1] + k1 * (xb_ - cm - r1 * im[1]); i1c = im[2] + k1 * (xc_ - cm - r1 * im[2])
            ya = em[0] - vpa; yb = em[1] - vpb; yc = em[2] - vpc; cm2 = (ya + yb + yc) / 3
            k2 = kL2[m]; r2 = R2t[m]
            i2a = i2m[0] + k2 * (ya - cm2 - r2 * i2m[0]); i2b = i2m[1] + k2 * (yb - cm2 - r2 * i2m[1]); i2c = i2m[2] + k2 * (yc - cm2 - r2 * i2m[2])
            vprec[m] = vpa + rr[m] * (ya - cm2)
            kc = kC[m]
            vcm[0] += kc * (i1a - i2a); vcm[1] += kc * (i1b - i2b); vcm[2] += kc * (i1c - i2c)
            im[0] = i1a; im[1] = i1b; im[2] = i1c; i2m[0] = i2a; i2m[1] = i2b; i2m[2] = i2c
            iP = (i1a if lv[0] == 1 else 0.0) + (i1b if lv[1] == 1 else 0.0) + (i1c if lv[2] == 1 else 0.0)
            iN = (i1a if lv[0] == -1 else 0.0) + (i1b if lv[1] == -1 else 0.0) + (i1c if lv[2] == -1 else 0.0)
            vdc = v1[m] + v2[m]
            Pl, k3, k5 = args[m][3], args[m][4], args[m][5]
            if k3: il_ = Pl / vdc; vout[m] = vdc
            elif k5 and Cext[m] > 0:
                il_ = (vdc - vout[m]) / Rpre[m]; vout[m] += dt / Cext[m] * il_
            else: il_ = 0.0
            Il[m] = il_
            v1[m] += dt / C1[m] * (-iP - il_ - v1[m] / Rb[m]); v2[m] += dt / C2[m] * (iN - il_ - v2[m] / Rb[m])
            a = i1a if i1a > 0 else -i1a
            b = i1b if i1b > 0 else -i1b
            c = i1c if i1c > 0 else -i1c
            if b > a: a = b
            if c > a: a = c
            if a > ipk[m]: ipk[m] = a
            if a > oc[m] or v1[m] > ov[m] or v2[m] > ov[m]: trip[m] = True
            n = n0[m] + k
            if record and (n % DEC) == 0:
                out[m][k // DEC] = (n * dt, i1a, i1b, i1c, i2a, i2b, i2c, vprec[m], v1[m], v2[m], lv[0], il_)
    for m, pl in enumerate(pls):
        pl.n = n0[m] + HALF
        pl.i1 = i1[m]; pl.i2 = i2[m]; pl.vc = vc[m]; pl.v1 = v1[m]; pl.v2 = v2[m]
        pl.cur = cur[m]; pl.dcnt = dcnt[m]; pl.lo = lo[m]; pl.lev = lev[m]
        pl.ipk = ipk[m]; pl.hw_trip = trip[m]; pl.vout = vout[m]
        if record: pl.rec.append(out[m])
    if Lc or Rc:
        vp = _node(pls, ref, Lc, Rc, ref.n * dt)
        for pl in pls: pl.vp_now = vp
    else:
        for pl in pls: pl.vp_now = None
