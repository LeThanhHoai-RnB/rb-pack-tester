# -*- coding: utf-8 -*-
"""Uoc ton hao ban dan cho cac ung vien mo-dun (phuong an B, 1 nua cau moi nua bus, 16 kHz).
So datasheet do tac tu tra cuu doc ngay 13/12/2026 (xem 03-ho-so-chon-ma.md). Noi suy TUYEN TINH theo dong va ap
tu diem do 600 V / Inom -> sai so co the +-30 %. Vce/Vf o 150 A la GIA DINH (datasheet chi co do thi, chua doc)."""
F = 16e3; VH = 440.0
def igbt(name, inom, vce_nom, vf_nom, eon, eoff, erec, rjc_i, rch_i, rjc_d, rch_d, vce0=0.75, vf0=0.9):
    print(f"-- {name}")
    for vp, i in ((333, 150.0), (500, 100.0), (800, 62.5), (100, 150.0)):
        d = vp / 880.0
        rce = (vce_nom - vce0) / inom; rf = (vf_nom - vf0) / inom
        pc_i = d * (vce0 + rce * i) * i; pc_d = (1 - d) * (vf0 + rf * i) * i
        k = (i / inom) * (VH / 600.0)
        ps_i = (eon + eoff) * k * F; ps_d = erec * k * F
        pi, pd = pc_i + ps_i, pc_d + ps_d
        tot = 2 * (pi + pd)
        print(f"   {vp:3d} V / {i:5.1f} A: IGBT {pi:4.0f} W (dT j-h {pi*(rjc_i+rch_i):3.0f} K), diode {pd:4.0f} W (dT {pd*(rjc_d+rch_d):3.0f} K); ca kenh {tot:5.0f} W = {tot/(vp*i)*100:.2f} %")
def sic(name, inom, rhot, eon, eoff, err, rjc, rch):
    print(f"-- {name}")
    for vp, i in ((333, 150.0), (500, 100.0), (800, 62.5), (100, 150.0)):
        k = (i / inom) * (VH / 600.0)
        for f in (16e3, 32e3):
            pc = rhot * i * i; ps = (eon + eoff + err) * k * f
            tot = 2 * (pc + ps)
            print(f"   {vp:3d} V / {i:5.1f} A, {f/1e3:.0f} kHz: dan {pc:4.0f} W + dong cat {ps:4.0f} W moi nua cau (dT j-h <= {(pc+ps)*(rjc+rch):3.0f} K neu don vao 1 van); ca kenh {tot:5.0f} W = {tot/(vp*i)*100:.2f} %")
igbt("Infineon FF300R12ME7_B11 (IGBT7, 125 C)", 300, 1.65, 1.70, 21e-3, 35e-3, 20.5e-3, 0.119, 0.0225, 0.21, 0.0257)
igbt("Infineon FF450R12ME7_B11 (IGBT7, 125 C)", 450, 1.65, 1.70, 43e-3, 57e-3, 27.5e-3, 0.0875, 0.0186, 0.164, 0.0214)
igbt("Infineon FF300R12KE4 (62 mm, 125 C)", 300, 2.00, 1.65, 25e-3, 35e-3, 26e-3, 0.093, 0.032, 0.15, 0.052)
sic("Infineon FF2MR12KM1H (SiC 62 mm, cong +15 V: Rds nong ~3,8 mOhm = 3,17 x 1,2)", 420, 3.8e-3, 16.8e-3, 8e-3, 0.0, 0.113, 0.032)
sic("Wolfspeed CAB450M12XM3 (SiC, Rds ~4,2 mOhm o 150 C - noi suy)", 450, 4.2e-3, 24.0e-3, 8.1e-3, 0.9e-3, 0.094, 0.03)
