# -*- coding: utf-8 -*-
"""Mo hinh mo phong tang DC/DC phuong an B (hai bo ha ap 440 V xep chong, diem giua rieng).

Mo hinh tu viet (Python thuan), van LY TUONG (khong sut ap, khong dead-time, khong ton hao dong cat).
Dung de kiem: gon dong/ap, dong gon tu, dap ung doc cong suat, tuong tac bus, su co.
KHONG dung de tinh ton hao ban dan.

Mach:
  bus AC/DC (Cbus, nguon cong suat co vong ap + bu tai) --Lc,Rc-- DC+/DC- cua kenh
  Cu (DC+..M), Cl (M..DC-);  nhanh tren: S1/S2 -> LA -> pack+ ; nhanh duoi: S4/S3 -> LB -> pack-
  Co1 (pack+..M), Co2 (M..pack-);  pack = E + Rp + Lp (gom cap)
Chieu duong: sac pack.

Chay:  python sim_dcdc.py [xaclap|doc|suco|canbang|tatca]
"""
import math, sys, json, os

DEF = dict(
    fsw=16e3, shift=0.5,            # shift: lech pha song mang nhanh duoi so voi nhanh tren (0.5 = 180 do)
    La=230e-6, Lb=230e-6, Rl=5e-3,
    Cu=300e-6, Cl=300e-6, Resr_in=1.5e-3,
    Co1=float(os.environ.get("CO_UF", "100")) * 1e-6, Co2=float(os.environ.get("CO_UF", "100")) * 1e-6,      # CO_UF=200: chay lai voi tu ra da chot
    Lc=1e-6, Rc=2e-3,               # cap bus chung -> kenh (GIA DINH)
    nmod=1, Cmod=1.5e-3,            # so mo-dun AC/DC tren bus, dien dung moi mo-dun (AC-02)
    Vref=880.0, droop=17.6, ff=1.0, tau_afe=0.3e-3, Pmax_afe=60e3, wv=2 * math.pi * 60.0,
    E=333.0, Rp=0.10, Lp=5e-6,      # pack + cap (GIA DINH tong quat, khong phai so cua pack nao)
    Imax=150.0, Pmax=50e3, slew=10e6,
    kp_i=None, ki_i=None,           # None -> tinh theo bang thong 1 kHz
    bal=True, Kb=1.0, Kd=0.5, dv_max=40.0,
    Ioc=200.0, t_oc=5e-6,
    Cd=0.0, Rd=0.3,                 # nhanh dap R-C song song dau vao kenh (Cd = 0: khong co)
    vff_tau=0.0,                    # loc ap nua bus dung de tinh do rong xung (0 = dung gia tri tuc thoi)
    dt=0.25e-6, tend=0.02, mode="sw",   # "sw" = dong cat, "avg" = trung binh
)


def run(pset, events=None, rec_from=None, rec_dt=None):
    """events: list (t, ten, gia tri). Ten: 'Iset', 'short', 'stuckA', 'block', 'ff', 'slew', 'E'."""
    p = dict(DEF); p.update(pset)
    events = sorted(events or [], key=lambda e: e[0])
    fsw = p["fsw"]; Tsw = 1.0 / fsw
    avg = p["mode"] == "avg"
    dt = 1e-6 if avg else p["dt"]
    wci = 2 * math.pi * 1000.0
    kp_i = p["kp_i"] if p["kp_i"] is not None else wci * p["La"]
    ki_i = p["ki_i"] if p["ki_i"] is not None else kp_i * wci / 5
    Cbus = p["nmod"] * p["Cmod"]
    Ctot = Cbus
    Kp_v = p["wv"] * Ctot * p["Vref"]; Ki_v = Kp_v * p["wv"] / 4
    # trang thai
    vb = p["Vref"]; vu = vl = p["Vref"] / 2 + p.get("dv0", 0.0) / 2; vl = p["Vref"] / 2 - p.get("dv0", 0.0) / 2
    E = p["E"]; vo1 = vo2 = E / 2; iA = iB = ip = 0.0; ic = 0.0
    xv = 0.0; Pafe = 0.0; pdr = 0.0; Pmeas = 0.0
    xa = xb = 0.0; dA = dB = E / p["Vref"]; vd = p["Vref"]; vuf = vu; vlf = vl; vsf = vu + vl
    Iset = 0.0; iref = 0.0; ff = p["ff"]; slew = p["slew"]
    short = False; stuckA = False; blocked = False; t_over = None; t_trip = None
    Rshort = 2e-3
    n = int(round(p["tend"] / dt)); ctrl_div = max(1, int(round(Tsw / 2 / dt)))
    rec_from = p["tend"] - 4 * Tsw if rec_from is None else rec_from
    out = dict(t=[], iA=[], iB=[], ip=[], vo=[], vu=[], vl=[], vb=[], ic=[], icu=[], icl=[], P=[], iref=[])
    st = dict(iA_max=-1e9, iA_min=1e9, iB_max=-1e9, iB_min=1e9, vb_max=0.0, vb_min=1e9, ip_max=-1e9, ip_min=1e9,
              dv_max=0.0, vo_max=0.0, ish_max=0.0)
    ev_i = 0; rec_next = rec_from
    acc = dict(n=0, icu2=0.0, icl2=0.0, ic=0.0, ic2=0.0, ip=0.0, ip2=0.0, iA=0.0, iA2=0.0, vo=0.0, vom=1e9, voM=-1e9,
               vum=1e9, vuM=-1e9, iAm=1e9, iAM=-1e9, ico2=0.0)
    for k in range(n):
        t = k * dt
        while ev_i < len(events) and events[ev_i][0] <= t:
            _, name, val = events[ev_i]; ev_i += 1
            if name == "Iset": Iset = val
            elif name == "short": short = bool(val)
            elif name == "stuckA": stuckA = bool(val)
            elif name == "block": blocked = bool(val)
            elif name == "ff": ff = val
            elif name == "slew": slew = val
            elif name == "E": E = val
        # ---------- dieu khien (2 lan moi chu ky song mang) ----------
        if k % ctrl_div == 0:
            Tc = Tsw / 2
            vpk = max(20.0, vo1 + vo2)
            # gioi han dong, cong suat, doc cong suat
            lim = min(p["Imax"], p["Pmax"] / vpk)
            tgt = max(-lim, min(lim, Iset))
            di = slew / vpk * Tc
            iref += max(-di, min(di, tgt - iref))
            # can bang diem giua: lech ap ra muc tieu ~ lech nua bus, dau theo chieu dong
            dlt = 0.0
            if p["bal"]:
                sgn = 1.0 if iref >= 0 else -1.0
                auth = min(1.0, abs(iref) / 10.0)
                dvo_ref = max(-p["dv_max"], min(p["dv_max"], p["Kb"] * (vu - vl))) * sgn * auth
                dlt = p["Kd"] * (dvo_ref - (vo1 - vo2))
                dlt = max(-10.0, min(10.0, dlt))
            # dong lay mau: mo hinh dong cat lay mau tai dinh/day song mang = gia tri trung binh
            ea = (iref + dlt / 2) - iA; eb = (iref - dlt / 2) - iB
            ua = vo1 + kp_i * ea + xa; ub = vo2 + kp_i * eb + xb
            if p["vff_tau"] > 0:
                kf = min(1.0, Tc / p["vff_tau"])
                if p.get("vff_chung"):      # cach cua firmware: chi loc phan CHUNG (vu + vl), phan lech lay tuc thoi
                    vsf += ((vu + vl) - vsf) * kf; vuf = 0.5 * vsf + 0.5 * (vu - vl); vlf = 0.5 * vsf - 0.5 * (vu - vl)
                else:
                    vuf += (vu - vuf) * kf; vlf += (vl - vlf) * kf
            else: vuf, vlf = vu, vl
            dA = ua / max(50.0, vuf); dB = ub / max(50.0, vlf)
            if 0.02 < dA < 0.97: xa += ki_i * ea * Tc
            if 0.02 < dB < 0.97: xb += ki_i * eb * Tc
            dA = max(0.0, min(0.97, dA)); dB = max(0.0, min(0.97, dB))
            if p.get("d_fix") is not None: dA = dB = p["d_fix"]      # vong ho, de kiem cheo voi ngspice
            # mo hinh AC/DC phia DC: vong ap PI + bu tai (Hall DC cua AC/DC) + droop
            Pmeas += (vb * ic - Pmeas) * min(1.0, Tc / 0.2e-3)
            pdr += (Pafe - pdr) * Tc / 0.01
            ev = p["Vref"] - p["droop"] * pdr / 50e3 / p["nmod"] - vb
            Pr = Kp_v * ev + xv + ff * Pmeas
            pm = p["Pmax_afe"] * p["nmod"]
            if abs(Pr) < pm: xv += Ki_v * ev * Tc
            Pr = max(-pm, min(pm, Pr))
            Pafe_ref = Pr
        Pafe += (Pafe_ref - Pafe) * dt / p["tau_afe"]
        # ---------- trang thai van ----------
        if avg:
            sA, sB = dA, dB
        else:
            ph = (t * fsw) % 1.0
            ca = 1.0 - abs(2.0 * ph - 1.0)                       # tam giac 0..1..0, dinh o giua chu ky
            phb = (ph + p["shift"]) % 1.0
            cb = 1.0 - abs(2.0 * phb - 1.0)
            sA = 1.0 if dA > ca else 0.0
            sB = 1.0 if dB > cb else 0.0
        offA = offB = False
        if blocked:
            # khoa xung: chi con diode. i > 0 -> diode duoi (s = 0); i < 0 -> diode tren (s = 1);
            # i = 0: chi dan lai neu ap ra cao hon nua bus (diode tren phan cuc thuan)
            if iA > 0: sA = 0.0
            elif iA < 0: sA = 1.0
            elif vo1 > vu: sA = 1.0
            else: offA = True
            if iB > 0: sB = 0.0
            elif iB < 0: sB = 1.0
            elif vo2 > vl: sB = 1.0
            else: offB = True
        if stuckA: sA = 1.0; offA = False
        # ---------- tich phan (Euler ban an) ----------
        vA = sA * vu; vB = sB * vl
        diA = 0.0 if offA else (vA - vo1 - p["Rl"] * iA) / p["La"] * dt
        diB = 0.0 if offB else (vB - vo2 - p["Rl"] * iB) / p["Lb"] * dt
        if blocked:
            if not stuckA and ((iA > 0 and iA + diA < 0) or (iA < 0 and iA + diA > 0)): diA = -iA
            if (iB > 0 and iB + diB < 0) or (iB < 0 and iB + diB > 0): diB = -iB
        iA += diA; iB += diB
        ip += ((vo1 + vo2) - E - p["Rp"] * ip) / p["Lp"] * dt if not short else ((0.0) - E - p["Rp"] * ip) / p["Lp"] * dt
        ic += (vb - (vu + vl) - p["Rc"] * ic) / p["Lc"] * dt
        icu = ic - sA * iA; icl = ic - sB * iB
        if p["Cd"] > 0:
            idp = (vu + vl - vd) / p["Rd"]; vd += idp / p["Cd"] * dt; icu -= idp; icl -= idp
        vu += icu / p["Cu"] * dt; vl += icl / p["Cl"] * dt
        if vu < 0.0: vu = 0.0       # diode nguoc cua nua cau kep ap tu khong am
        if vl < 0.0: vl = 0.0
        st["vhalf_max"] = max(st.get("vhalf_max", 0.0), vu, vl)
        if short:
            vo1 = vo2 = 0.0          # ngan mach cung tai coc ra: tu ra xa het ngay (dong xa khong mo phong)
        else:
            vo1 += (iA - ip) / p["Co1"] * dt; vo2 += (iB - ip) / p["Co2"] * dt
        vb += (Pafe / max(100.0, vb) - ic) / Cbus * dt
        # ---------- bao ve qua dong cung ----------
        if not blocked and (abs(iA) > p["Ioc"] or abs(iB) > p["Ioc"]):
            if t_over is None: t_over = t
            if t - t_over >= p["t_oc"]:
                blocked = True; t_trip = t
        # ---------- thong ke ----------
        st["iA_max"] = max(st["iA_max"], iA); st["iA_min"] = min(st["iA_min"], iA)
        st["iB_max"] = max(st["iB_max"], iB); st["iB_min"] = min(st["iB_min"], iB)
        st["vb_max"] = max(st["vb_max"], vb); st["vb_min"] = min(st["vb_min"], vb)
        st["ip_max"] = max(st["ip_max"], ip); st["ip_min"] = min(st["ip_min"], ip)
        st["dv_max"] = max(st["dv_max"], abs(vu - vl)); st["vo_max"] = max(st["vo_max"], vo1 + vo2)
        if t >= rec_from:
            a = acc; a["n"] += 1
            a["icu2"] += icu * icu; a["icl2"] += icl * icl; a["ic"] += ic; a["ic2"] += ic * ic
            a["ip"] += ip; a["ip2"] += ip * ip; a["iA"] += iA; a["iA2"] += iA * iA
            vo = vo1 + vo2; a["vo"] += vo; a["vom"] = min(a["vom"], vo); a["voM"] = max(a["voM"], vo)
            a["vum"] = min(a["vum"], vu); a["vuM"] = max(a["vuM"], vu)
            a["iAm"] = min(a["iAm"], iA); a["iAM"] = max(a["iAM"], iA)
            a["ico2"] += (iA - ip) ** 2
        if rec_dt and t >= rec_next:
            rec_next += rec_dt
            out["t"].append(t); out["iA"].append(iA); out["iB"].append(iB); out["ip"].append(ip)
            out["vo"].append(vo1 + vo2); out["vu"].append(vu); out["vl"].append(vl); out["vb"].append(vb)
            out["ic"].append(ic); out["P"].append((vo1 + vo2) * ip); out["iref"].append(iref)
    a = acc; m = max(1, a["n"])
    res = dict(st)
    res.update(
        iA_avg=a["iA"] / m, iA_pp=a["iAM"] - a["iAm"], iA_pk=a["iAM"] if a["iA"] >= 0 else a["iAm"],
        icu_rms=math.sqrt(a["icu2"] / m), icl_rms=math.sqrt(a["icl2"] / m),
        ic_avg=a["ic"] / m, ic_ac_rms=math.sqrt(max(0.0, a["ic2"] / m - (a["ic"] / m) ** 2)),
        ip_avg=a["ip"] / m, ip_ac_rms=math.sqrt(max(0.0, a["ip2"] / m - (a["ip"] / m) ** 2)),
        vo_avg=a["vo"] / m, vo_pp=a["voM"] - a["vom"], vu_pp=a["vuM"] - a["vum"],
        ico_rms=math.sqrt(a["ico2"] / m), t_trip=t_trip, vu_end=vu, vl_end=vl, vo1_end=vo1, vo2_end=vo2,
        iA_end=iA, iB_end=iB, ip_end=ip, vb_end=vb)
    return res, out


# =====================================================================
def kb_xaclap():
    print("== 1. Xac lap, mo hinh dong cat (gia tri do trong 4 chu ky cuoi) ==")
    print("Vbus Vpack  Iset | iL_tb  gon_pp  dinh | I_tu_vao_rms | gon_Cu_pp | gon_Vpack_pp | gon_Ipack_rms | gon_I_cap_bus_rms")
    rows = []
    for vbus in (840.0, 880.0, 920.0):
        for E in (50.0, 200.0, 333.0, 440.0, 600.0, 800.0):
            for sgn in (1, -1):
                if vbus != 880.0 and (E not in (333.0, 440.0, 800.0) or sgn < 0): continue
                I = sgn * min(150.0, 50e3 / E)
                r, _ = run(dict(Vref=vbus, E=E - 0.0, tend=0.03), [(0.0, "Iset", I)])
                rows.append((vbus, E, I, r))
                print(f"{vbus:4.0f} {E:5.0f} {I:6.1f} | {r['iA_avg']:6.1f} {r['iA_pp']:6.1f} {r['iA_pk']:6.1f} | {r['icu_rms']:6.1f} | {r['vu_pp']:5.2f} | {r['vo_pp']:5.2f} | {r['ip_ac_rms']:5.2f} | {r['ic_ac_rms']:5.2f}")
    print("\n== 1b. Anh huong lech pha hai nua va dien cam cap bus (880 V, pack 333 V, 150 A) ==")
    print("lech_pha  Lc[uH] | gon_Vpack_pp  gon_Ipack_rms  gon_I_cap_bus_rms  gon_Cu_pp")
    for shift in (0.0, 0.5):
        for Lc in (0.3e-6, 1e-6, 2e-6, 5e-6, 10e-6, 20e-6):
            r, _ = run(dict(E=333.0, shift=shift, Lc=Lc, tend=0.03), [(0.0, "Iset", 150.0)])
            print(f"  {shift*360:4.0f}   {Lc*1e6:5.1f} | {r['vo_pp']:6.2f} {r['ip_ac_rms']:8.2f} {r['ic_ac_rms']:10.2f} {r['vu_pp']:10.2f}")
    print("\n== 1c. Gon dong pack theo dien cam/dien tro cap + pack (880 V, 150 A; lech pha 180 do) ==")
    print("Vpack  Lp[uH] Rp[mOhm] | gon_Vpack_pp  gon_Ipack_rms (yeu cau O-06: <= 1,5 A rms; <= 4 V dinh-dinh)")
    for E in (220.0, 333.0, 440.0, 660.0):
        for Lp, Rp in ((1e-6, 0.02), (5e-6, 0.1), (50e-6, 0.5)):
            I = min(150.0, 50e3 / E)
            r, _ = run(dict(E=E, Lp=Lp, Rp=Rp, tend=0.03), [(0.0, "Iset", I)])
            print(f" {E:5.0f} {Lp*1e6:6.1f} {Rp*1e3:7.0f} | {r['vo_pp']:6.2f} {r['ip_ac_rms']:8.2f}")
    print("  -- truong hop cap rat ngan (1 uH, 20 mOhm), pack 220 V: doi tu ra")
    for Co in (100e-6, 150e-6, 200e-6):
        r, _ = run(dict(E=220.0, Lp=1e-6, Rp=0.02, Co1=Co, Co2=Co, tend=0.03), [(0.0, "Iset", 150.0)])
        print(f"     Co = {Co*1e6:.0f} uF moi nua: gon Vpack {r['vo_pp']:.2f} V, gon Ipack {r['ip_ac_rms']:.2f} A rms")


def kb_doc():
    print("\n== 2. Doc cong suat va tuong tac bus (mo hinh trung binh; AC/DC = vong ap PI + bu tai + droop, 1 mo-dun 1500 uF) ==")
    print("kich ban | bus min..max [V] | iL min..max [A] | lech nua bus max [V]")
    E = 500.0; I = 100.0     # 50 kW
    seq = [(0.02, "Iset", I), (0.10, "Iset", -I), (0.20, "Iset", I), (0.30, "Iset", 0.0)]
    for name, ps, extra in (
        ("10 MW/s, co bu tai", dict(), []),
        ("10 MW/s, MAT bu tai", dict(ff=0.0), []),
        ("2,5 MW/s, MAT bu tai", dict(ff=0.0, slew=2.5e6), []),
        ("1 MW/s, MAT bu tai", dict(ff=0.0, slew=1e6), []),
        ("khong gioi han doc (1000 MW/s), co bu tai", dict(slew=1e9), []),
    ):
        tend = 0.5 if ps.get("slew", 10e6) >= 2e6 else 0.9
        s2 = seq if tend == 0.5 else [(0.02, "Iset", I), (0.25, "Iset", -I), (0.50, "Iset", I), (0.75, "Iset", 0.0)]
        d = dict(mode="avg", E=E, tend=tend); d.update(ps)
        r, o = run(d, s2 + extra, rec_from=0.0, rec_dt=1e-4)
        print(f"{name:42s} | {r['vb_min']:6.1f}..{r['vb_max']:6.1f} | {r['iA_min']:7.1f}..{r['iA_max']:6.1f} | {r['dv_max']:5.1f}")
        if name.startswith("10 MW/s, co"):
            json.dump(o, open(os.path.join(os.path.dirname(__file__), "ket-qua-doc-10MWs.json"), "w"))
    print("  (doi chieu mo hinh AC/DC goc, 00-yeu-cau dong 10c: co bu tai 852-895 V; mat bu tai 10 MW/s dinh 951 V; 2,5 MW/s 826-927 V)")
    print("\n== 2b. Khoa xung tuc thi o day tai (dung khan / bao ve cung) -> buoc tai tuc thi voi AC/DC ==")
    for name, I, ps in (("dang sac +50 kW", 100.0, dict()), ("dang xa -50 kW", -100.0, dict()),
                        ("dang xa -50 kW, mat bu tai", -100.0, dict(ff=0.0))):
        d = dict(mode="avg", E=500.0, tend=0.25); d.update(ps)
        r, o = run(d, [(0.0, "Iset", I), (0.15, "block", 1)], rec_from=0.0, rec_dt=1e-4)
        vb_after = [v for t, v in zip(o["t"], o["vb"]) if t >= 0.15]
        print(f"  {name:28s}: bus sau khi khoa {min(vb_after):6.1f}..{max(vb_after):6.1f} V")


def kb_suco():
    print("\n== 3. Su co (mo hinh dong cat) ==")
    # 3a. ngan mach tai coc ra (KP dong, pack con noi): mo-dun
    r, o = run(dict(E=333.0, tend=0.012), [(0.0, "Iset", 150.0), (0.010, "short", 1)], rec_from=0.0099, rec_dt=2e-6)
    print(f"3a. Ngan mach coc ra khi dang sac 150 A / 333 V: dinh dong cuon cam {r['iA_max']:.0f} A; {'KHONG cat qua dong (bo dieu khien van giu dong)' if r['t_trip'] is None else 'khoa xung sau %.0f us' % ((r['t_trip']-0.010)*1e6)};"
          f" dong pack vao diem ngan mach sau 2 ms: {r['ip_end']:.0f} A (pack 0,1 Ohm, 5 uH - gia dinh)")
    for E, Rp in ((800.0, 0.05), (800.0, 0.2), (400.0, 0.05)):
        r, o = run(dict(E=E, Rp=Rp, tend=0.013), [(0.0, "Iset", 50e3 / E), (0.010, "short", 1)])
        tau = 5e-6 / Rp
        print(f"    pack {E:.0f} V, {Rp*1e3:.0f} mOhm: dong ngan mach ky vong {E/Rp/1e3:.1f} kA, hang so thoi gian L/R {tau*1e3:.2f} ms; sau 3 ms: {abs(r['ip_end'])/1e3:.1f} kA; dinh cuon cam {r['iA_max']:.0f} A")
    # 3b. van tren chap (nhanh tren dan lien tuc)
    for E in (100.0, 333.0, 700.0):
        r, o = run(dict(E=E, tend=0.015, Ioc=1e9), [(0.0, "Iset", min(150.0, 50e3 / E)), (0.010, "stuckA", 1)], rec_from=0.010, rec_dt=5e-6)
        t200 = next((t for t, i in zip(o["t"], o["iA"]) if i > 200.0), None)
        t400 = next((t for t, i in zip(o["t"], o["iA"]) if i > 400.0), None)
        f = lambda x: "khong toi" if x is None else f"{(x-0.010)*1e6:.0f} us"
        print(f"3b. Van tren chap, pack {E:.0f} V: dong cuon cam toi 200 A sau {f(t200)}, 400 A sau {f(t400)}; sau 5 ms: iLA {r['iA_end']:.0f} A, ap ra {r['vo1_end']+r['vo2_end']:.0f} V, nua bus tren/duoi {r['vu_end']:.0f}/{r['vl_end']:.0f} V")
        r, o = run(dict(E=E, tend=0.015), [(0.0, "Iset", min(150.0, 50e3 / E)), (0.010, "stuckA", 1)], rec_from=0.010, rec_dt=5e-6)
        print(f"     co cat qua dong 200 A (khoa cac van con lai): sau 5 ms iLA {r['iA_end']:.0f} A, dinh {r['iA_max']:.0f} A, nua bus tren/duoi {r['vu_end']:.0f}/{r['vl_end']:.0f} V, nua bus cao nhat {r['vhalf_max']:.0f} V")
    # 3c. khoa xung o +150 A va -150 A: thoi gian dong ve 0
    for I in (150.0, -150.0):
        r, o = run(dict(E=333.0, tend=0.013), [(0.0, "Iset", I), (0.010, "block", 1)], rec_from=0.010, rec_dt=2e-6)
        t0 = next((t for t, i in zip(o["t"], o["iA"]) if abs(i) < 1.0), None)
        print(f"3c. Khoa xung o {I:+.0f} A / 333 V: dong cuon cam ve 0 sau {((t0 or 0)-0.010)*1e3:.2f} ms; ap ra cuoi {r['vo1_end']+r['vo2_end']:.0f} V; bus cuoi {r['vb_end']:.0f} V")
    for E in (50.0, 800.0):
        I = -min(150.0, 50e3 / E)
        r, o = run(dict(E=E, tend=0.02), [(0.0, "Iset", I), (0.010, "block", 1)], rec_from=0.010, rec_dt=2e-6)
        t0 = next((t for t, i in zip(o["t"], o["iA"]) if abs(i) < 1.0), None)
        print(f"    khoa xung khi xa {I:.0f} A / {E:.0f} V: dong ve 0 sau {((t0 or 0)-0.010)*1e3:.2f} ms")


def kb_canbang():
    print("\n== 4. Can bang diem giua rieng (mo hinh trung binh, 333 V / 150 A) ==")
    for name, ps in (("lech ban dau 30 V, CO vong can bang", dict(dv0=30.0)),
                     ("lech ban dau 30 V, KHONG vong can bang", dict(dv0=30.0, bal=False)),
                     ("LB lon hon LA 10 %, co vong can bang", dict(Lb=253e-6)),
                     ("xa -150 A, lech ban dau 30 V, co vong can bang", dict(dv0=30.0, _I=-150.0))):
        I = ps.pop("_I", 150.0)
        d = dict(mode="avg", E=333.0, tend=0.6); d.update(ps)
        r, o = run(d, [(0.0, "Iset", I)], rec_from=0.0, rec_dt=1e-3)
        dv = [a - b for a, b in zip(o["vu"], o["vl"])]
        def at(tt): return dv[min(len(dv) - 1, int(tt / 1e-3))]
        print(f"  {name:48s}: lech nua bus sau 50 / 200 / 600 ms = {at(0.05):6.1f} / {at(0.2):6.1f} / {dv[-1]:6.1f} V; lech hai nua ap ra cuoi {r['vo1_end']-r['vo2_end']:6.1f} V")


def kb_loc_vao():
    print("\n== 6. On dinh voi dien cam cap bus lon (tai cong suat khong doi + L-C dau vao); 333 V / 150 A, lech pha 180 do ==")
    print("Lc[uH]  bien phap                              | gon_I_cap_bus_rms  gon_Cu_pp  gon_Ipack_rms")
    for Lc in (1e-6, 3e-6, 5e-6, 10e-6, 20e-6):
        for name, ps in (("khong", dict()), ("loc ap nua bus 1 ms (firmware)", dict(vff_tau=1e-3)),
                         ("nhanh dap 470 uF + 0,3 Ohm", dict(Cd=470e-6, Rd=0.3)),
                         ("ca hai", dict(vff_tau=1e-3, Cd=470e-6, Rd=0.3))):
            d = dict(E=333.0, Lc=Lc, tend=0.06); d.update(ps)
            r, _ = run(d, [(0.0, "Iset", 150.0)])
            print(f" {Lc*1e6:5.1f}  {name:38s} | {r['ic_ac_rms']:8.2f} {r['vu_pp']:10.2f} {r['ip_ac_rms']:8.2f}")


def kb_cap_ngan():
    print("\n== 7. Cap bus NGAN (0,3-1,2 uH), lech pha 180 do: dong gon sang tu AC/DC va gon nua bus ==")
    print("Vpack  Iset   Lc[uH]  bien phap            | gon_I_cap_bus_rms  gon_Cu_pp  gon_Ipack_rms")
    for E, I in ((333.0, 150.0), (200.0, 150.0), (600.0, 83.3), (333.0, -150.0)):
        for Lc in (0.3e-6, 0.5e-6, 0.7e-6, 1.0e-6, 1.2e-6):
            for name, ps in (("khong", dict()), ("loc ap nua bus 1 ms", dict(vff_tau=1e-3))):
                d = dict(E=E, Lc=Lc, tend=0.06); d.update(ps)
                r, _ = run(d, [(0.0, "Iset", I)])
                print(f"  {E:4.0f} {I:6.1f}  {Lc*1e6:5.1f}  {name:20s} | {r['ic_ac_rms']:8.2f} {r['vu_pp']:10.2f} {r['ip_ac_rms']:8.2f}")


def kb_loc_chung():
    print("\n== 8. So sanh cach loc ap nua bus: tung nua (mo hinh cu) va chi phan chung (cach firmware dang lam); lech pha 180 do ==")
    print("Vpack   Iset  Lc[uH]  cach loc              | gon_I_cap_bus_rms  gon_Cu_pp  gon_Ipack_rms  lech_nua_bus_cuoi  lech_lon_nhat")
    for E, I in ((333.0, 150.0), (333.0, -150.0), (750.0, 66.7), (750.0, -66.7)):
        for Lc in (1e-6, 5e-6, 10e-6, 20e-6):
            for name, ps in (("khong loc", dict()), ("loc tung nua 1 ms", dict(vff_tau=1e-3)), ("loc phan chung 1 ms", dict(vff_tau=1e-3, vff_chung=True))):
                d = dict(E=E, Lc=Lc, tend=0.08); d.update(ps)
                r, _ = run(d, [(0.0, "Iset", I)])
                print(f"  {E:4.0f} {I:6.1f}  {Lc*1e6:5.1f}  {name:20s} | {r['ic_ac_rms']:8.2f} {r['vu_pp']:10.2f} {r['ip_ac_rms']:8.2f} {r['vu_end'] - r['vl_end']:8.2f} {r['dv_max']:8.2f}")


def kb_kiemcheo():
    print("\n== 5. Kiem cheo voi ngspice (vong ho, d = 0,45, Rl = 0,2 Ohm de dap dao dong vi sai, bus cung 880 V, pack 333 V) ==")
    r, _ = run(dict(E=333.0, d_fix=0.45, Rl=0.2, nmod=1000, ff=0.0, droop=0.0, tend=0.1, bal=False), [(0.0, "Iset", 150.0)])
    print(f"  Python : iL tb {r['iA_avg']:.1f} A, gon {r['iA_pp']:.1f} A, I tu vao {r['icu_rms']:.1f} A rms, gon Cu {r['vu_pp']:.2f} V, gon Vpack {r['vo_pp']:.2f} V, gon Ipack {r['ip_ac_rms']:.3f} A rms, gon I cap bus {r['ic_ac_rms']:.2f} A rms")


if __name__ == "__main__":
    w = sys.argv[1] if len(sys.argv) > 1 else "tatca"
    if w in ("xaclap", "tatca"): kb_xaclap()
    if w in ("doc", "tatca"): kb_doc()
    if w in ("suco", "tatca"): kb_suco()
    if w in ("canbang", "tatca"): kb_canbang()
    if w in ("kiemcheo", "tatca"): kb_kiemcheo()
    if w in ("locvao", "tatca"): kb_loc_vao()
    if w == "capngan": kb_cap_ngan()
    if w == "locchung": kb_loc_chung()
