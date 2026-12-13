"""sim_afe.py - mo phong CHUYEN MACH bo AC/DC NPC 3 muc hai chieu (clean-room Red-Blue).
Mo hinh: luoi 3 pha + Lg -> L2 -> (Cf + Rd sao) -> L1 -> cau NPC 3 muc (van ly tuong, co dead-time) -> 2 nua tu bus.
Dieu khien ROI RAC nhu firmware: lay mau 2 lan/chu ky song mang (dinh + day), tre tinh toan 1/2 chu ky,
SRF-PLL, PI dong dq + khu ghep + feed-forward ap luoi, PI ap bus, can bang diem giua bang thanh phan thu tu khong,
PWM song mang 2 tang cung pha (PD) + bom thanh phan thu tu khong min-max.
Chay:  <KiCad python> sim_afe.py [ten_kich_ban]     -> ket-qua/<ten>.npz + in bang so
GIOI HAN: van ly tuong (khong co qua ap do Ls, khong co duoi dong), ton hao tinh tu tham so GIA DINH, loi tu tuyen tinh
(khong bao hoa), luoi sin ly tuong can bang (co kich ban meo/yeu rieng). Xem 03-ket-qua-mo-phong.md."""
import math, sys, os, time
import numpy as np

P0 = dict(
    Vll=400.0, f=50.0, Lg=50e-6, Rg=5e-3,
    L1=300e-6, R1=8e-3, L2=50e-6, R2=3e-3, Cf=20e-6, Rd=0.5,
    C1=3000e-6, C2=3000e-6, Rb=50e3,            # moi nua bus; Rb = dien tro can bang tuong duong / nua
    fsw=16000.0, tdead=1.5e-6, Vdc_ref=1100.0, Vdc0=566.0,
    Kp_i=1.54, Ki_i=677.0, wv=2 * math.pi * 60.0, k_np=2.0, ff_load=1.0, I_max=135.0, dtc=1.0, Kr6=600.0,
    ff_a=0.05, vn_tau=0.02, p_slew=0.0, droop=0.0,   # ff_a: he so loc bu ap luoi (0.05 = ~260 Hz; ban dau 0.25); vn_tau: hang so thoi gian loc ap dung de doi cong suat -> dong (0 = dung chung ap bu)
    # tham so ton hao GIA DINH (lop IGBT 1200 V / 200 A toc do cao) - ky su thay bang datasheet module chon
    Vce0=0.9, rce=4.5e-3, Vf0=0.9, rf=4.0e-3, Eon=14e-3, Eoff=16e-3, Erec=10e-3, Iref=200.0, Vref=600.0,
    # kich ban tai: (thoi diem, cong suat DC [W]; + = chinh luu, - = tra luoi)
    load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3), (0.70, 12.5e3)], tend=0.84, ramp=2670.0,
    marks=[(0.42, 0.50, "chinh luu 50 kW"), (0.62, 0.70, "tra luoi 50 kW"), (0.78, 0.84, "chinh luu 12.5 kW")],
    h5=0.0, h7=0.0, unb=0.0, openloop=None,
)

def run(p, verbose=True):
    fsw = p["fsw"]; NP_ = 128; HALF = 64; dt = 1.0 / fsw / NP_; Tc = 1.0 / fsw / 2
    ndt = int(round(p["tdead"] / dt)); OL = p["openloop"]
    w = 2 * math.pi * p["f"]; Vm = p["Vll"] * math.sqrt(2.0 / 3.0)
    L1, R1, Cf, Rd = p["L1"], p["R1"], p["Cf"], p["Rd"]
    L2t, R2t, Lg = p["L2"] + p["Lg"], p["R2"] + p["Rg"], p["Lg"]
    C1, C2, Rb = p["C1"], p["C2"], p["Rb"]
    kL1, kL2, kC = dt / L1, dt / L2t, dt / Cf
    Vce0, rce, Vf0, rf = p["Vce0"], p["rce"], p["Vf0"], p["rf"]
    ke_on = (p["Eon"] + p["Erec"]) / p["Iref"] / p["Vref"]; ke_off = p["Eoff"] / p["Iref"] / p["Vref"]
    h5, h7, unb = p["h5"], p["h7"], p["unb"]
    # trang thai
    i1a = i1b = i1c = i2a = i2b = i2c = 0.0
    vca, vcb, vcc = Vm, -Vm / 2, -Vm / 2
    v1 = v2 = p["Vdc0"] / 2
    ma = mb = mc = 0.0; pa = pb = pc = 0.0            # dang dung / cho ap dung
    la = lb = lc = 0; ca = cb = cc = 0; da = db = dc_ = 0; loa = lob = loc = 0
    # dieu khien
    th = 0.0; wpll = w; xpll = 0.0; kp_pll, ki_pll = 178.0, 15791.0
    xid = xiq = 0.0; xv = 0.0; vdf = Vm; vqf = 0.0; vdn = Vm
    rd1 = rd2 = rq1 = rq2 = 0.0; w6 = 6 * w; Kr6 = p["Kr6"]
    Kp_i, Ki_i = p["Kp_i"], p["Ki_i"]
    Ctot = C1 * C2 / (C1 + C2); Kp_v = p["wv"] * Ctot * p["Vdc_ref"]; Ki_v = Kp_v * p["wv"] / 4
    vref = p["Vdc0"]; idref = 0.0; Lc = L1 + p["L2"]
    load = list(p["load"]); Pl = 0.0; Pt = 0.0; li = 0
    N = int(p["tend"] / dt); DEC = 4; nrec = N // DEC + 1
    rec = np.zeros((nrec, 16), dtype=np.float32); ri = 0
    Econd = Esw = Erd = Ecu = 0.0; marks = sorted([m[0] for m in p["marks"]] + [m[1] for m in p["marks"]]); mi = 0; snaps = {}
    ipk = 0.0; s3 = math.sqrt(3.0); t0 = time.time()
    cos, sin = math.cos, math.sin
    icap_sq = 0.0
    for n in range(N):
        t = n * dt; j = n & 127
        if j == 0 or j == HALF:
            # ---- ap dung lenh cu, lay mau, tinh lenh moi (tre 1/2 chu ky song mang)
            ma, mb, mc = pa, pb, pc
            if li < len(load) and t >= load[li][0]: Pt = load[li][1]; li += 1
            if p["p_slew"] > 0: Pl += max(-p["p_slew"] * Tc, min(p["p_slew"] * Tc, Pt - Pl))     # gioi han doc cong suat tai (lenh cho tang DC/DC)
            else: Pl = Pt
            if OL:   # vong ho (de doi chieu voi ngspice): dien ap dat sin co dinh, bus co dinh
                tt = w * (t + 1.5 * Tc) + OL[1]; A = OL[0] * 550.0
                xa = A * cos(tt); xb = A * cos(tt - 2.0943951); xc = A * cos(tt + 2.0943951)
                z = -0.5 * (max(xa, xb, xc) + min(xa, xb, xc))
                pa = (xa + z) / 550.0; pb = (xb + z) / 550.0; pc = (xc + z) / 550.0
                id_ = iq_ = 0.0
                continue_ctrl = False
            else: continue_ctrl = True
        if (j == 0 or j == HALF) and continue_ctrl:
            if False: pass
            vdc = v1 + v2
            # do ap luoi tai PCC (truoc L2): vpcc = vg + Lg*di2/dt  ~ noi suy theo ti le cam
            ea = vca + Rd * (i1a - i2a); eb = vcb + Rd * (i1b - i2b); ec = vcc + Rd * (i1c - i2c)
            ga = Vm * cos(w * t); gb = Vm * cos(w * t - 2.0943951); gc = Vm * cos(w * t + 2.0943951)
            if h5: ga += h5 * Vm * cos(5 * w * t); gb += h5 * Vm * cos(5 * (w * t - 2.0943951)); gc += h5 * Vm * cos(5 * (w * t + 2.0943951))
            if h7: ga += h7 * Vm * cos(7 * w * t); gb += h7 * Vm * cos(7 * (w * t - 2.0943951)); gc += h7 * Vm * cos(7 * (w * t + 2.0943951))
            if unb: ga *= (1 - unb)
            r = Lg / L2t
            ua = ga + r * (ea - ga); ub = gb + r * (eb - gb); uc = gc + r * (ec - gc)
            ual = (2 * ua - ub - uc) / 3; ube = (ub - uc) / s3
            c_, s_ = cos(th), sin(th)
            vd = ual * c_ + ube * s_; vq = -ual * s_ + ube * c_
            # PLL
            e = vq / Vm; xpll += ki_pll * e * Tc; wpll = w + kp_pll * e + xpll; th += wpll * Tc
            if th > 6.283185307: th -= 6.283185307
            vdf += (vd - vdf) * p["ff_a"]; vqf += (vq - vqf) * p["ff_a"]
            vdn = vdn + (vd - vdn) * Tc / p["vn_tau"] if p["vn_tau"] > 0 else vdf
            ial = (2 * i1a - i1b - i1c) / 3; ibe = (i1b - i1c) / s3
            id_ = ial * c_ + ibe * s_; iq_ = -ial * s_ + ibe * c_
            # vong ap bus -> cong suat -> id*  (id > 0: bom ra luoi)
            if vref < p["Vdc_ref"]: vref = min(p["Vdc_ref"], vref + p["ramp"] * Tc)
            pdr = pdr + (Pref - pdr) * Tc / 0.01 if 'pdr' in dir() else 0.0      # droop: V o 50 kW, loc 10 ms; chinh luu ha diem dat, tra luoi nang len
            ev = vref - p["droop"] * pdr / 50e3 - vdc
            Pref = Kp_v * ev + xv + p["ff_load"] * Pl
            idref = -Pref / (1.5 * max(vdn, 100.0))
            if idref > p["I_max"]: idref = p["I_max"]
            elif idref < -p["I_max"]: idref = -p["I_max"]
            else: xv += Ki_v * ev * Tc
            iqref = 0.0
            ed = idref - id_; eq = iqref - iq_
            # bo cong huong bac 6 trong he dq (khu hai bac 5, 7 cua luoi)
            rd1 += Tc * (Kr6 * ed - w6 * rd2); rd2 += Tc * w6 * rd1
            rq1 += Tc * (Kr6 * eq - w6 * rq2); rq2 += Tc * w6 * rq1
            ud = vdf + Kp_i * ed + xid + rd1 - wpll * Lc * iq_
            uq = vqf + Kp_i * eq + xiq + rq1 + wpll * Lc * id_
            vlim = vdc / s3
            mag = math.hypot(ud, uq)
            if mag > vlim: ud *= vlim / mag; uq *= vlim / mag
            else: xid += Ki_i * ed * Tc; xiq += Ki_i * eq * Tc
            tc_ = th + 1.5 * wpll * Tc; c2, s2 = cos(tc_), sin(tc_)
            al = ud * c2 - uq * s2; be = ud * s2 + uq * c2
            xa = al; xb = -0.5 * al + 0.8660254 * be; xc = -0.5 * al - 0.8660254 * be
            z = -0.5 * (max(xa, xb, xc) + min(xa, xb, xc))
            g = max(-1.0, min(1.0, id_ / 10.0))
            z += p["k_np"] * (v1 - v2) * g
            xa += z; xb += z; xc += z
            # bu dead-time: khi dong ra (i>0) dien ap trung binh bi hut mot luong td*fsw*Vnua
            kd = p["dtc"] * p["tdead"] * fsw
            xa += kd * v1 * max(-1.0, min(1.0, i1a / 4.0)); xb += kd * v1 * max(-1.0, min(1.0, i1b / 4.0)); xc += kd * v1 * max(-1.0, min(1.0, i1c / 4.0))
            pa = xa / v1 if xa >= 0 else xa / v2
            pb = xb / v1 if xb >= 0 else xb / v2
            pc = xc / v1 if xc >= 0 else xc / v2
        # ---- PWM 3 muc (PD) + dead-time
        cu = (j + 0.5) / HALF if j < HALF else (NP_ - j - 0.5) / HALF
        cl = cu - 1.0
        na = 1 if ma > cu else (0 if ma > cl else -1)
        nb = 1 if mb > cu else (0 if mb > cl else -1)
        nc = 1 if mc > cu else (0 if mc > cl else -1)
        if na != ca:
            vv = v1 if (na == 1 or ca == 1) else v2; ai = abs(i1a)
            Esw += (ke_on if (na > ca) == (i1a > 0) else ke_off) * ai * vv
            loa = min(na, ca); da = ndt; ca = na
        if nb != cb:
            vv = v1 if (nb == 1 or cb == 1) else v2; ai = abs(i1b)
            Esw += (ke_on if (nb > cb) == (i1b > 0) else ke_off) * ai * vv
            lob = min(nb, cb); db = ndt; cb = nb
        if nc != cc:
            vv = v1 if (nc == 1 or cc == 1) else v2; ai = abs(i1c)
            Esw += (ke_on if (nc > cc) == (i1c > 0) else ke_off) * ai * vv
            loc = min(nc, cc); dc_ = ndt; cc = nc
        if da: da -= 1; la = loa if i1a > 0 else loa + 1
        else: la = ca
        if db: db -= 1; lb = lob if i1b > 0 else lob + 1
        else: lb = cb
        if dc_: dc_ -= 1; lc = loc if i1c > 0 else loc + 1
        else: lc = cc
        va = v1 if la == 1 else (-v2 if la == -1 else 0.0)
        vb = v1 if lb == 1 else (-v2 if lb == -1 else 0.0)
        vc = v1 if lc == 1 else (-v2 if lc == -1 else 0.0)
        # ---- mach luc
        wt = w * t
        ga = Vm * cos(wt); gb = Vm * cos(wt - 2.0943951); gc = Vm * cos(wt + 2.0943951)
        if h5: ga += h5 * Vm * cos(5 * wt); gb += h5 * Vm * cos(5 * (wt - 2.0943951)); gc += h5 * Vm * cos(5 * (wt + 2.0943951))
        if h7: ga += h7 * Vm * cos(7 * wt); gb += h7 * Vm * cos(7 * (wt - 2.0943951)); gc += h7 * Vm * cos(7 * (wt + 2.0943951))
        if unb: ga *= (1 - unb)
        ira = i1a - i2a; irb = i1b - i2b; irc = i1c - i2c
        ea = vca + Rd * ira; eb = vcb + Rd * irb; ec = vcc + Rd * irc
        xa_ = va - ea; xb_ = vb - eb; xc_ = vc - ec; cm = (xa_ + xb_ + xc_) / 3
        i1a += kL1 * (xa_ - cm - R1 * i1a); i1b += kL1 * (xb_ - cm - R1 * i1b); i1c += kL1 * (xc_ - cm - R1 * i1c)
        ya = ea - ga; yb = eb - gb; yc = ec - gc; cm2 = (ya + yb + yc) / 3
        dya = ya - cm2 - R2t * i2a
        i2a += kL2 * dya; i2b += kL2 * (yb - cm2 - R2t * i2b); i2c += kL2 * (yc - cm2 - R2t * i2c)
        vca += kC * (i1a - i2a); vcb += kC * (i1b - i2b); vcc += kC * (i1c - i2c)
        iP = (i1a if la == 1 else 0.0) + (i1b if lb == 1 else 0.0) + (i1c if lc == 1 else 0.0)
        iN = (i1a if la == -1 else 0.0) + (i1b if lb == -1 else 0.0) + (i1c if lc == -1 else 0.0)
        Il = Pl / (v1 + v2)
        ic1 = -iP - Il - v1 / Rb
        v1 += dt / C1 * ic1; v2 += dt / C2 * (iN - Il - v2 / Rb)
        # ---- ton hao (pha A x3)
        ai = abs(i1a)
        if la == 0: Econd += dt * ((Vce0 + rce * ai) + (Vf0 + rf * ai)) * ai
        elif (la == 1) == (i1a > 0): Econd += dt * 2 * (Vce0 + rce * ai) * ai
        else: Econd += dt * 2 * (Vf0 + rf * ai) * ai
        Erd += dt * Rd * (ira * ira + irb * irb + irc * irc)
        Ecu += dt * (R1 * (i1a * i1a + i1b * i1b + i1c * i1c) + p["R2"] * (i2a * i2a + i2b * i2b + i2c * i2c))
        icap_sq += dt * ic1 * ic1
        if ai > ipk: ipk = ai
        if mi < len(marks) and t >= marks[mi]:
            snaps[marks[mi]] = (3 * Econd, Esw, Erd, Ecu, icap_sq); mi += 1
        if n % DEC == 0:
            rec[ri] = (t, i1a, i1b, i1c, i2a, i2b, i2c, ga + r * dya if False else ga + (Lg / L2t) * (ya - cm2), v1, v2, la, id_ if n else 0, iq_ if n else 0, idref, ic1, va - cm - ea + ea)
            ri += 1
        if verbose and n % 400000 == 0 and n: print("  t=%.3f s  vdc=%.1f  (%.0f s)" % (t, v1 + v2, time.time() - t0), flush=True)
    for mk in marks[mi:]: snaps[mk] = (3 * Econd, Esw, Erd, Ecu, icap_sq)
    return rec[:ri], snaps, dict(ipk=ipk, dt=dt)

def thd(x, fs, f0=50.0, hmax=50):
    n = len(x); X = np.fft.rfft(x * 1.0) / n * 2; fr = np.fft.rfftfreq(n, 1 / fs)
    k0 = int(round(f0 * n / fs)); A1 = abs(X[k0])
    harm = np.array([abs(X[k0 * h]) for h in range(2, hmax + 1)])
    tot = np.sqrt(max(np.sum(np.abs(X[1:]) ** 2) - A1 ** 2, 0.0))
    return A1, np.sqrt(np.sum(harm ** 2)) / A1, tot / A1, harm / A1, X, fr

def analyse(rec, snaps, p, extra):
    t = rec[:, 0]; fs = 1.0 / (t[1] - t[0]); out = []
    for (ta, tb, name) in p["marks"]:
        m = (t >= ta) & (t < tb); n = int(round((tb - ta) * p["f"])) ; L = int(round(n / p["f"] * fs)); idx = np.where(m)[0][:L]
        i2 = rec[idx, 4].astype(float); i1 = rec[idx, 1].astype(float); vp = rec[idx, 7].astype(float)
        A1, thd50, thdall, harm, X, fr = thd(i2, fs)
        P = 3 * np.mean(vp * i2); S = 3 * np.sqrt(np.mean(vp ** 2)) * np.sqrt(np.mean(i2 ** 2))
        V1 = thd(vp, fs)[4]; k0 = int(round(50 * len(idx) / fs)); ph = np.angle(X[k0]) - np.angle(V1[k0])
        dpf = math.cos(ph)
        v1, v2 = rec[idx, 8].astype(float), rec[idx, 9].astype(float); vdc = v1 + v2
        e0, e1 = snaps[ta], snaps[tb]; T = tb - ta
        Pc, Psw, Prd, Pcu = [(e1[k] - e0[k]) / T for k in range(4)]; icap = math.sqrt((e1[4] - e0[4]) / T)
        # dong tung van pha A (tu muc + chieu dong)
        lev = rec[idx, 10]; ai = np.abs(i1); pos = i1 > 0
        cond = {"S1 (IGBT ngoai)": (lev == 1) & pos, "S2 (IGBT trong)": (lev >= 0) & pos, "D1/D2 (diode nguoc)": (lev == 1) & ~pos, "D5 (diode kep)": (lev == 0) & pos}
        dev = {k: (float(np.mean(ai * c)), float(np.sqrt(np.mean(ai ** 2 * c)))) for k, c in cond.items()}
        out.append(dict(name=name, Irms=float(np.sqrt(np.mean(i2 ** 2))), I1pk=float(np.max(np.abs(i1))), THD50=thd50 * 100, THDall=thdall * 100, harm=harm,
                        P=P, PF=abs(P) / S, DPF=abs(dpf), vdc_avg=float(vdc.mean()), vdc_pp=float(vdc.max() - vdc.min()), np_pp=float((v1 - v2).max() - (v1 - v2).min()),
                        np_avg=float((v1 - v2).mean()), vhalf_max=float(max(v1.max(), v2.max())), Pcond=Pc, Psw=Psw, Prd=Prd, Pcu=Pcu, icap_rms=icap, dev=dev,
                        ripple_pp=float(np.max(i1 - np.convolve(i1, np.ones(int(fs / p["fsw"])) / int(fs / p["fsw"]), "same")[...]) * 2)))
    return out

SCEN = {
    "chinh": {},
    "luoi-yeu": dict(Lg=300e-6, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3)], tend=0.70, marks=[(0.42, 0.50, "chinh luu 50 kW, Lg=300uH"), (0.62, 0.70, "tra luoi 50 kW, Lg=300uH")]),
    "luoi-thap-meo": dict(Vll=342.0, h5=0.03, h7=0.02, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3)], tend=0.70, marks=[(0.42, 0.50, "chinh luu 50 kW, 342 V + meo 5th 3%/7th 2%"), (0.62, 0.70, "tra luoi 50 kW, 342 V + meo")]),
    "vong-ho": dict(openloop=(0.595, math.radians(2.0)), tdead=0.0, C1=1e3, C2=1e3, Vdc0=1100.0, Rb=1e12, load=[(0.0, 0.0)], tend=0.2, marks=[(0.16, 0.2, "vong ho M=0.595 delta=2do (doi chieu ngspice)")]),
    "khong-bu-tai": dict(ff_load=0.0, load=[(0.0, 0.0), (0.30, 50e3), (0.50, 0.0), (0.60, -50e3), (0.80, 50e3)], tend=1.0, marks=[(0.42, 0.50, "chinh luu 50 kW, KHONG bu tai"), (0.72, 0.80, "tra luoi 50 kW, KHONG bu tai")]),
    # bien ap cach ly 50 Hz 63 kVA phia luoi: dien cam ro uk 4 % = 320 uH, uk 6 % = 480 uH, dien tro ~40 mOhm / pha (uoc luong)
    "bien-ap-4": dict(Lg=320e-6, Rg=0.04, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3), (0.70, 12.5e3)], tend=0.84, marks=[(0.42, 0.50, "chinh luu 50 kW, bien ap uk 4%"), (0.62, 0.70, "tra luoi 50 kW, bien ap uk 4%"), (0.78, 0.84, "chinh luu 12.5 kW, bien ap uk 4%")]),
    "bien-ap-6": dict(Lg=480e-6, Rg=0.04, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3), (0.70, 12.5e3)], tend=0.84, marks=[(0.42, 0.50, "chinh luu 50 kW, bien ap uk 6%"), (0.62, 0.70, "tra luoi 50 kW, bien ap uk 6%"), (0.78, 0.84, "chinh luu 12.5 kW, bien ap uk 6%")]),
    "bien-ap-6-bo-L2": dict(Lg=480e-6, L2=1e-9, R2=0.0, Rg=0.04, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3), (0.70, 12.5e3)], tend=0.84, marks=[(0.42, 0.50, "chinh luu 50 kW, bien ap uk 6%, bo L2"), (0.62, 0.70, "tra luoi 50 kW, bien ap uk 6%, bo L2"), (0.78, 0.84, "chinh luu 12.5 kW, bien ap uk 6%, bo L2")]),
    "bien-ap-6-thap-meo": dict(Lg=480e-6, Vll=342.0, h5=0.03, h7=0.02, Rg=0.04, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3), (0.70, 12.5e3)], tend=0.84, marks=[(0.42, 0.50, "chinh luu 50 kW, bien ap uk 6%, 342 V + meo"), (0.62, 0.70, "tra luoi 50 kW, bien ap uk 6%, 342 V + meo"), (0.78, 0.84, "chinh luu 12.5 kW, bien ap uk 6%, 342 V + meo")]),
    "bien-ap-6-thap-meo-doc": dict(Lg=480e-6, Vll=342.0, h5=0.03, h7=0.02, Rg=0.04, p_slew=10e6, load=[(0.0, 0.0), (0.30, 50e3), (0.50, -50e3), (0.70, 12.5e3)], tend=0.84, marks=[(0.42, 0.50, "chinh luu 50 kW, uk 6% + 342 V + meo, doc 10 MW/s"), (0.62, 0.70, "tra luoi 50 kW, uk 6% + 342 V + meo, doc 10 MW/s"), (0.78, 0.84, "chinh luu 12.5 kW, uk 6% + 342 V + meo, doc 10 MW/s")]),
    "khong-bu-deadtime": dict(dtc=0.0, load=[(0.0, 0.0), (0.30, 50e3), (0.50, 12.5e3)], tend=0.64, marks=[(0.42, 0.50, "chinh luu 50 kW, khong bu dead-time"), (0.58, 0.64, "chinh luu 12.5 kW, khong bu dead-time")]),
}
if __name__ == "__main__":
    name = sys.argv[1] if len(sys.argv) > 1 else "chinh"
    p = dict(P0); p.update(SCEN[name])
    for a in sys.argv[2:]:
        k, v = a.split("="); p[k] = float(v)
    rec, snaps, extra = run(p)
    res = analyse(rec, snaps, p, extra)
    here = os.path.dirname(os.path.abspath(__file__)); os.makedirs(here + "/ket-qua", exist_ok=True)
    np.savez_compressed(here + "/ket-qua/%s.npz" % name, rec=rec[::2])
    import json
    js = [{k: (v.tolist() if isinstance(v, np.ndarray) else v) for k, v in r.items()} for r in res]
    json.dump(dict(params={k: v for k, v in p.items()}, results=js, ipk_all=extra["ipk"]), open(here + "/ket-qua/%s.json" % name, "w"), indent=1)
    for r in res:
        Pl = r["Pcond"] + r["Psw"] + r["Prd"] + r["Pcu"]
        print("%-44s Irms=%.1fA I1pk=%.0fA THD(<=50)=%.2f%% THD(all)=%.2f%% PF=%.4f Vdc=%.1f pp=%.1f NPpp=%.1f NPavg=%.1f Vnua_max=%.0f | cond=%.0f sw=%.0f Rd=%.0f Cu=%.0f W -> %.2f%% | Icap=%.1fA" % (
            r["name"], r["Irms"], r["I1pk"], r["THD50"], r["THDall"], r["PF"], r["vdc_avg"], r["vdc_pp"], r["np_pp"], r["np_avg"], r["vhalf_max"],
            r["Pcond"], r["Psw"], r["Prd"], r["Pcu"], 100 * Pl / max(abs(r["P"]), 1), r["icap_rms"]))
    v = rec[:, 8] + rec[:, 9]
    print("toan bo: Vdc min=%.0f max=%.0f  |i1|max=%.0f A" % (v.min(), v.max(), extra["ipk"]))
