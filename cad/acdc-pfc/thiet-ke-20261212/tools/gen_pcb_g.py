"""gen_pcb_g.py - bo driver cong G-A / G-B / G-C (3 bo cung layout, khac net theo pha). Chay tu thu muc thiet-ke-20261212.
Bo dung thang tren bo P1, canh duoi cam vao hang chan 9 cuc canh mo-dun. 4 dao cach ly (1 dao / van) xep hang ngang, dao n lay collector (DESAT) tu dao n-1."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
OUT = "3-layout"; W, H = 156.0, 82.0; DY = 6.0; DH = 4.0        # DY: do cao them cho vung ha ap
OX = [16.0, 51.5, 87.0, 122.5]; IW = 29.0            # mep trai va be rong 4 dao
LV_Y2, HV_Y1 = 28.0, 36.0                                      # khe cach ly 8 mm = gioi han cua chinh linh kien (UCC21750 8.1 mm, MGJ1 9.9 mm); co ranh phay duoi linh kien
res = []
for ph in "ABC":
    comps = load("G-" + ph); b = Board("rb-acdc-g-" + ph.lower(), W, H, "RB AC/DC BO DRIVER CONG G-%s" % ph)
    em = ["E1" + ph, "PH%s_SW" % ph, "E3" + ph, "DCN"]
    b.regions = dict(LV=[(1, 1, W - 1, LV_Y2)], R0=[(3, HV_Y1, 9, H - 2)], **{"I%d" % (k + 1): [(OX[k], HV_Y1, OX[k] + IW, H - 2)] for k in range(4)})
    lvn = {"+3V3", "GND", "+24V_DRV", "DRV_RDY", "DRV_RST#", "DRV_FLT_%s#" % ph} | {"PWM_%d%s" % (n, ph) for n in (1, 2, 3, 4)}
    isl = {"DCP": "R0"}
    for k in range(4):
        isl[em[k]] = "I%d" % (k + 1)
        for r in group(comps, "CH%d" % (k + 1)):
            for pin, net in comps[r]["pins"].items():
                if net not in lvn and net not in isl: isl[net] = "I%d" % (k + 1)
    b.region = lambda n: "LV" if n in lvn else isl[n]
    b.cls = b.region
    chain = ["R0", "I1", "I2", "I3", "I4"]
    b.clear = lambda a, c: 8.0 if "LV" in (a, c) else (6.3 if abs(chain.index(a) - chain.index(c)) == 1 else 12.5)
    b.plane("GND", "In1.Cu", 1.5, 1.5, W - 1.5, LV_Y2)
    for k in range(4):
        ox = OX[k]; d, rds, dds, cb, ron, rof, rge, tv, ps, c1, c2, c3 = group(comps, "CH%d" % (k + 1))
        b.plane(em[k], "In1.Cu", ox, HV_Y1, ox + IW, H - 2)
        A = lambda r, x, y, rot=0: b.add(r, comps[r], x, y + DY, rot)
        A(d, ox + 5.5, 26, 90); A(ps, ox + 20, 26, 90)            # 2 linh kien bac qua khe cach ly: hang chan ha ap y=18, cao ap y=34
        A(c3, ox + 12, 14)                                      # tu loc 3V3 phia ha ap
        A(dds, ox - 3.25, 40 + DH, 180)                           # diode DESAT bac qua khe 7 mm sang dao truoc (collector)
        A(rds, ox + 4.5, 40 + DH); A(cb, ox + 4.5, 43.5 + DH)
        A(ron, ox + 5.5, 48 + DH); A(rof, ox + 5.5, 53 + DH)
        A(rge, ox + 14.5, 48 + DH); A(tv, ox + 14.5, 53 + DH)
        A(c1, ox + 14.5, 39.5 + DH); A(c2, ox + 14.5, 43 + DH)
        b.text("S%d%s" % (k + 1, ph), ox + 1, 60 + DY + DH, 1.6)
    xh, xl = group(comps, "X")                                   # xh: o cam 9 cuc len P1; xl: giac 2x6 ve bo C
    names = ["G1", "E1", "G2", "E2", "G3", "E3", "G4", "E4", "DCP"]
    hx = [OX[k // 2] + (8 if k % 2 == 0 else 12) for k in range(8)] + [6.0]
    b.add(xh, comps[xh], 0, 66 + DY + DH, 0, fp=("O_CAM_CAO_AP_9_CUC", [P(str(i + 1), hx[i], 0, 1.9, 1.9, 1.0) for i in range(9)], (0.2, 0.2)))
    b.add(xl, comps[xl], 60, 6, 0)
    b.hole(4, 4); b.hole(W - 4, 4)
    b.rect(0.5, LV_Y2 + 0.3, W - 0.5, HV_Y1 - 0.3); b.text("KHE CACH LY 8 mm - KHONG DAT DONG", 60, 35.0, 0.9, "Cmts.User")
    for k in range(4): b.rect(OX[k] - 2, LV_Y2 + 2.5, OX[k] + IW + 2, LV_Y2 + 5.5, "Edge.Cuts", 0.15)   # ranh phay 3 mm duoi driver va DC/DC cach ly; cau noi 3 mm giua cac ranh
    b.text("HA AP (tu bo C)", 2, 10, 1.2); b.text("CANH NAY CAM XUONG BO P1", 30, 70 + DY + DH, 1.2)
    b.route(skip=lvn); nr = b.write(OUT)                          # cao ap: bo di day theo vung cach ly (tu viet)
    nf = b.freeroute(OUT, keepouts=[(0, LV_Y2 + 0.3, W, HV_Y1 - 0.3)])  # ha ap: Freerouting; dai cam chan ngang khe cach ly nen day ha ap khong sang duoc vung cao ap
    print("   Freerouting them %d doan day, %d via phia ha ap" % nf)
    res.append(b.finish(OUT, nr)); b.render(OUT)
sys.exit(1 if any(v or u for v, u in res) else 0)
