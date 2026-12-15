"""gen_pcb_g.py - bo driver cong G-A / G-B / G-C (3 bo cung layout, khac net theo pha). Chay tu thu muc thiet-ke-20261212.
PHUONG AN D-1 (anh Hoai chon 13/12/2026): bo NAM NGANG, up ngay tren mo-dun, song song bo P1, cach 11 mm, noi bang cum chan cam bo-bo dat sat chan cong.
4 dao cach ly xep hang ngang o giua bo; DC/DC cach ly bac qua khe TREN, IC driver bac qua khe DUOI; hai dai ha ap noi nhau bang dai doc mep trai.
Dao n lay collector (DESAT) tu dao n-1; kenh 1 lay qua cuc 9 (diode DESAT kenh 1 nam tren bo P1 -> bo driver khong con mang DCP)."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
import driver_d1 as D
OUT = "3-layout"; W, H = D.W, D.H
OX, IW = D.OX, D.IW
T1, T2 = 10.0, 18.0          # khe cach ly tren (DC/DC): y 10..18
B1, B2 = 64.0, 72.0          # khe cach ly duoi (IC driver): y 64..72  -> 8 mm = gioi han cua chinh linh kien (UCC21750 8.1 mm, MGJ1 9.9 mm)
SX = 5.0                     # dai ha ap doc mep trai: x 1..5 (cach dao 1 dung 8 mm)
res = []
for ph in os.environ.get("PHA", "ABC"):
    comps = load("G-" + ph); b = Board("rb-acdc-g-" + ph.lower(), W, H, "RB AC/DC BO DRIVER CONG G-%s (D-1: UP NGANG TREN MO-DUN)" % ph)
    em = ["E1" + ph, "PH%s_SW" % ph, "E3" + ph, "DCN"]
    b.regions = dict(LV=[(1, 1, W - 1, T1), (1, B2, W - 1, H - 1), (1, 1, SX, H - 1)], **{"I%d" % (k + 1): [(OX[k] + 0.25, T2 + 0.5, OX[k] + IW - 0.25, B1 - 0.5)] for k in range(4)})
    lvn = {"+3V3", "GND", "+24V_DRV", "DRV_RDY", "DRV_RST#", "DRV_FLT_%s#" % ph} | {"PWM_%d%s" % (n, ph) for n in (1, 2, 3, 4)}
    isl = {}
    for k in range(4):
        isl[em[k]] = "I%d" % (k + 1)
        for r in group(comps, "CH%d" % (k + 1)):
            for pin, net in comps[r]["pins"].items():
                if net not in lvn and net not in isl: isl[net] = "I%d" % (k + 1)
    assert isl["DS1" + ph] == "I1" and "DCP" not in isl
    b.region = lambda n: "LV" if n in lvn else isl[n]
    b.cls = b.region
    chain = ["I1", "I2", "I3", "I4"]
    b.clear = lambda a, c: 8.0 if "LV" in (a, c) else (6.3 if abs(chain.index(a) - chain.index(c)) == 1 else 12.5)
    for (x1, y1, x2, y2) in b.regions["LV"]: b.plane("GND", "In1.Cu", x1 + 0.5, y1 + 0.5, x2 - 0.5 if x2 > SX else x2, y2 - 0.5)
    for k in range(4):
        ox = OX[k]; parts = group(comps, "CH%d" % (k + 1))
        dds = [r for r in parts if "noi tiep" in comps[r]["cls"]]; parts = [r for r in parts if r not in dds]
        assert len(dds) == (0 if k == 0 else 1), (ph, k, dds)
        d, rds, cb, ron, rof, rge, tv, ps, c1, c2, c3 = parts
        b.plane(em[k], "In1.Cu", ox, T2, ox + IW, B1)
        A = lambda r, x, y, rot=0: b.add(r, comps[r], ox + x, y, rot)
        A(ps, 10.5, 14, 90)                                   # DC/DC: chan ha ap y = 6 (dai tren), chan cao ap y = 19.5 / 22
        A(c1, 5.5, 26.5); A(c2, 15.0, 26.5)                    # tu loc +15 V / -5 V sat chan ra DC/DC
        if dds: A(dds[0], -3.25, 31, 180)                      # diode DESAT bac qua khe 6.5 mm sang dao truoc (collector)
        A(rge, 2.5, 54); A(tv, 7.5, 54); A(cb, 12.5, 54); A(rds, 16.5, 54)
        A(ron, 5.5, 58.5); A(rof, 15.5, 58.5)
        A(d, 10.5, 68, 270)                                   # IC driver: chan cao ap y = 63.1, chan ha ap y = 72.9 (dai duoi)
        A(c3, 10.5, 77)                                       # tu loc 3V3 phia ha ap
        b.text("S%d%s" % (k + 1, ph), ox + 6, 50, 1.2)
    xh, xl = group(comps, "X")                                   # xh: cum o cam bo-bo xuong P1; xl: giac 2x6 ve bo C
    want = ["G1" + ph, "E1" + ph, "G2" + ph, "PH%s_SW" % ph, "G3" + ph, "E3" + ph, "G4" + ph, "DCN", "DS1" + ph]
    assert [comps[xh]["pins"][str(i + 1)] for i in range(9)] == want, comps[xh]["pins"]
    b.add(xh, comps[xh], 0, 0, 0, fp=("O_CAM_BO_BO_9_CUC_D1", [P(str(n), u - D.U0, v - D.V0, D.PAD, D.PAD, D.DRILL) for n in sorted(D.PINS) for (u, v) in D.PINS[n]], (0.2, 0.2)))
    b.add(xl, comps[xl], 58, 90, 0)
    for (u, v, r) in D.HOLES: b.hole(u - D.U0, v - D.V0)
    for y1, y2, t in ((T1, T2, "KHE CACH LY 8 mm (DC/DC)"), (B1, B2, "KHE CACH LY 8 mm (IC DRIVER)")):
        b.rect(SX + 0.3, y1 + 0.3, W - 0.5, y2 - 0.3); b.text(t + " - KHONG DAT DONG", 30, (y1 + y2) / 2, 0.9, "Cmts.User")
        for k in range(4): b.rect(OX[k] - 2, y1 + 2.5, min(OX[k] + IW + 2, W - 3), y1 + 5.5, "Edge.Cuts", 0.15)   # ranh phay 3 mm duoi DC/DC va IC driver; cau noi 2.5 mm giua cac ranh
    b.rect(SX + 0.3, T1 + 0.3, OX[0] - 0.3, B2 - 0.3)
    b.text("HA AP (tu bo C)", 30, 84, 1.2); b.text("MAT NAY HUONG LEN - O CAM BO-BO O MAT DUOI, CAM XUONG BO P1", 14, 96.5, 1.0)
    b.text("24V", 1.6, 40, 0.8)
    # day dat tay: nguon 24 V va GND tu dai duoi len dai tren qua dai doc mep trai (lop duoi), roi chay doc dai tren -> Freerouting chi con noi nhanh ngan
    b.wire("+24V_DRV", [(4.0, 82), (4.0, 9.3), (112, 9.3)], "B.Cu"); b.wire("GND", [(2.5, 82), (2.5, 8.3), (112, 8.3)], "B.Cu")
    b.route(skip=lvn); nr = b.write(OUT)                          # cao ap: bo di day theo vung cach ly (tu viet)
    nf = b.freeroute(OUT, keepouts=[(SX + 0.3, T1 + 0.3, W, T2 - 0.3), (SX + 0.3, B1 + 0.3, W, B2), (SX + 0.3, T1 + 0.3, OX[0] - 0.3, B2)])   # ha ap: Freerouting; 3 dai cam (khe tren, khe duoi, khe trai) KHONG chua chan nao - dai cam co chan ben trong thi Freerouting bo qua
    print("   Freerouting them %d doan day, %d via phia ha ap" % nf)
    nw = b.widen(OUT, set(isl), 0.8)                              # day phia cao ap (cong, +15 V, -5 V, DESAT): noi tu 0,3 len 0,8 mm o cho con du khoang cach
    print("   noi rong day cao ap len 0,8 mm: %d / %d doan" % nw)
    res.append(b.finish(OUT, nr)); b.render(OUT)
sys.exit(1 if any(v or u for v, u in res) else 0)
