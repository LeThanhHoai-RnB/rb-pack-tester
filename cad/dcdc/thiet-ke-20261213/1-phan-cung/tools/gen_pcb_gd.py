"""gen_pcb_gd.py - bo driver cong GD-U / GD-L (2 bo cung layout, khac ten net). Chay tu thu muc 1-phan-cung.
Bo NAM NGANG, up ngay tren mo-dun EconoDUAL 3: 7 chan phu ep (PressFIT) vao bo, 4 vit tu ren giu bo. Vong cong ngan: dien tro cong nam sat chan G/E.
Toa do chan lay tu ban ve "PCB hole pattern" trong datasheet FF450R12ME7_B11 (Rev 1.30): goc mo-dun o tam, X sang phai, Y len tren.
Vung cach ly: I1 = mien van T1 (emitter = chan 8), CC = chan 9 (collector T1, chi noi diode DESAT), I2 = mien van T2 (emitter = chan 2), NT = 2 chan NTC (de trong), LV = ha ap."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
OUT = "layout"; W, H = 100.0, 74.0
CX, CY = 50.0, 33.2                                  # tam mo-dun tren bo; hang chan 9/8/7/6/5 o y = 4,0; hang chan 1/2 o y = 62,4; bo nho ra 9,5 mm ve phia chan 1/2
MP = {"9": (-40.0, 29.2), "8": (-17.15, 29.2), "7": (-13.34, 29.2), "6": (36.2, 29.2), "5": (40.0, 29.2), "1": (9.53, -29.2), "2": (13.34, -29.2)}
SCREW = [(-47.25, 28.75), (47.25, 28.75), (-47.25, -28.75), (47.25, -28.75)]
bxy = lambda X, Y: (CX + X, CY - Y)
# Ba dai ngang: I1 (van T1) tren cung | khe 8 mm | HA AP giua | khe 8 mm | I2 (van T2) duoi cung. Dai doc x = 70..76 dua net E1 xuong diode DESAT cua T2.
R_LV = [(1, 32, 62, 51), (1, 26, 11.5, 32)]
R_I1 = [(19.7, 1, 76, 23.5), (70, 23.5, 76, 50.3)]
R_CC = [(8, 1.5, 13.4, 6.5)]
R_I2 = [(18.5, 59.5, W - 1, H - 1)]
R_NT = [(84.5, 2.3, 91.7, 5.7)]
XO, YO = 88.0, 40.0                                  # goc footprint cua cum 7 lo ep dat o vung trong ben phai (chi de dat ky hieu)
res = []
for tag, ph in (("U", "A"), ("L", "B")):
    if tag not in os.environ.get("BO", "UL"): continue
    comps = load("GD-" + tag); b = Board("rb-dcdc-gd-" + tag.lower(), W, H, "RB DC/DC BO DRIVER CONG GD-%s (UP NGANG TREN MO-DUN FF450R12ME7_B11)" % tag)
    b.regions = dict(LV=R_LV, I1=R_I1, CC=R_CC, I2=R_I2, NT=R_NT)
    lvn = {"+3V3", "GND", "+24V_DRV", "DRV_RDY", "DRV_RST#", "DRV_FLT_%s#" % ph, "PWM_1" + ph, "PWM_3" + ph}
    isl = {"E1_" + tag: "I1", "G1_" + tag: "I1", "C1_" + tag: "CC", "E2_" + tag: "I2", "G2_" + tag: "I2", "NTCM_%sA" % tag: "NT", "NTCM_%sB" % tag: "NT"}
    for k in (1, 2):
        for r in group(comps, "CH%d" % k):
            for pin, net in comps[r]["pins"].items():
                if net.startswith("unconnected"): continue
                if net not in lvn and net not in isl: isl[net] = "I%d" % k
            for pin in [q for q, n in comps[r]["pins"].items() if n.startswith("unconnected")]: del comps[r]["pins"][pin]      # chan de ho (-10 V, Dis cua MGJ3): pad khong net, bo di day coi la vat can
    b.region = lambda n: "LV" if n in lvn else isl.get(n)
    b.cls = lambda n: "LV" if n in lvn else isl.get(n, "LV")
    def clear(a, c):
        p = {a, c}
        if "LV" in p or "NT" in p: return 7.9           # gioi han boi chinh linh kien: MGJ3 khe pad 8,0 mm, UCC21750 8,1 mm
        return 6.3                                      # giua cac mien cao ap: toi da nua bus (488 V) - nhu bo G cua AC/DC
    b.clear = clear
    b.plane("GND", "In1.Cu", 1.5, 32.5, 61.5, 50.5); b.plane("E1_" + tag, "In1.Cu", 20.2, 1.5, 75.5, 23.5); b.plane("E2_" + tag, "In1.Cu", 19.0, 59.5, W - 1.5, H - 1.5)
    xm, xl = group(comps, "X")
    b.add(xm, comps[xm], XO, YO, 0, fp=("ECONODUAL3_7_CHAN_PHU", [P(n, CX + X - XO, CY - Y - YO, 2.2, 2.2, 1.1) for n, (X, Y) in MP.items()], (1.0, 1.0)))
    for (X, Y) in SCREW: b.hole(*bxy(X, Y), d=2.7)
    A = lambda r, x, y, rot=0: b.add(r, comps[r], x, y, rot)
    # ---- kenh T1 (mien I1, dai tren): chan 8 = E1 (32,85; 4), chan 7 = G1 (36,66; 4), chan 9 = C1 (10; 4)
    d, rds, dds, cb, ron, rof, rge, tv, ps, c1, c2, c3, c4 = group(comps, "CH1")
    A(ps, 31.5, 29.25, 270)                             # so cap o duoi (y = 33..39), thu cap o tren (y = 20..24)
    A(d, 50.0, 28.0, 270)                               # ha ap y = 32,9; cao ap y = 23,1
    A(dds, 17.3, 4.0, 180)                              # 2 diode DESAT bac tu mien CC (chan 9) sang I1
    A(ron, 45.5, 9.5, 180); A(rof, 45.5, 14.5, 180)
    A(rge, 34.75, 8.2, 180); A(tv, 34.75, 12.0, 180)
    A(c1, 24.0, 15.5); A(c2, 38.5, 15.8)
    A(cb, 57.0, 20.0); A(rds, 57.0, 16.5)
    A(c3, 50.0, 36.5); A(c4, 15.0, 38.0)
    # ---- kenh T2 (mien I2, dai duoi): chan 1 = G2 (59,53; 62,4), chan 2 = E2 (63,34; 62,4); collector T2 = E1, lay qua dai doc x = 70..76
    d, rds, dds, cb, ron, rof, rge, tv, ps, c1, c2, c3, c4 = group(comps, "CH2")
    A(ps, 30.0, 53.73, 90)                              # so cap o tren (y = 44..51), thu cap o duoi (y = 59..64)
    A(d, 52.0, 55.05, 90)                               # ha ap y = 50,2; cao ap y = 59,9
    A(dds, 73.0, 54.4, 270)                             # chan 2 (E1) o tren, chan 1 o duoi trong I2
    A(ron, 54.0, 64.5); A(rof, 54.0, 69.2)
    A(rge, 61.4, 66.5); A(tv, 61.45, 70.0)
    A(c1, 39.5, 67.5); A(c2, 22.0, 67.5)
    A(rds, 46.5, 63.5, 180); A(cb, 46.5, 67.0, 180)
    A(c3, 52.0, 46.5); A(c4, 45.0, 43.0)
    b.add(xl, comps[xl], 6.2, 37.0, 90)
    b.rect(12.0, 24.3, 69.5, 31.7); b.rect(12.0, 51.3, W - 0.5, 58.7)
    b.text("KHE CACH LY 8 mm - KHONG DAT DONG", 58, 30.8, 0.8, "Cmts.User"); b.text("KHE CACH LY 8 mm - KHONG DAT DONG", 76, 55.5, 0.8, "Cmts.User")
    for (x1, y1, x2, y2) in ((56.5, 26.5, 68.5, 29.5), (58.5, 53.5, 68.5, 56.5)): b.rect(x1, y1, x2, y2, "Edge.Cuts", 0.15)   # ranh phay 3 mm trong khe, cho khong co linh kien bac qua
    b.text("HA AP", 13, 47, 1.2); b.text("T1", 62, 4, 1.5); b.text("T2", 80, 66, 1.5); b.text("NTC: DE TRONG", 80, 8.5, 0.8)
    b.text("7 LO EP + 4 VIT TU REN: THEO AN2006-05 (CHUA DOI CHIEU)", 40, 1.2, 0.7, "Cmts.User")
    b.route(skip=lvn); nr = b.write(OUT)
    nf = b.freeroute(OUT, keepouts=[(0, 8, 12, 25.5), (12, 8, 19.5, 31.9), (19.5, 24.1, 69.7, 31.9), (62.3, 31.9, 69.7, 51.1), (0, 54, 12, 58.9), (12, 51.1, 69.7, 58.9)])   # dai cam KHONG duoc chua chan nao (co chan ben trong thi Freerouting bo qua dai cam)
    print("   Freerouting them %d doan day, %d via phia ha ap" % nf)
    nw = b.widen(OUT, set(isl), 0.8)
    print("   noi rong day cao ap len 0,8 mm: %d / %d doan" % nw)
    res.append(b.finish(OUT, nr)); b.render(OUT)
sys.exit(1 if any(v or u for v, u in res) else 0)
