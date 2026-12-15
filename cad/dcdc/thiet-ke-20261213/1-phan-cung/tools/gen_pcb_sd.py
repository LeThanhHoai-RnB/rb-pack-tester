"""gen_pcb_sd.py - bo SD: do ap cach ly 6 kenh cua tang DC/DC. Chay tu thu muc 1-phan-cung.
Bo cuc (cung cach voi bo S cua AC/DC, do Red-Blue tu ve): canh tren = ha ap (giac 2x8 ve bo C), khe cach ly 14 mm, phia duoi = 4 mien cao ap M / N / O2 / PK.
Moi kenh la 1 cot thang dung: lo han day cao ap (duoi cung) -> chuoi 5 dien tro 2512 -> khuech dai cach ly (bac qua khe).
Cao ap: bo di day theo vung - moi net chi duoc di trong vung cua no; KiCad DRC kiem lai. Ha ap: Freerouting."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
OUT = "layout"; W, H = 230.0, 104.0
LV_Y2, HV_Y1, YC = 25.0, 39.5, 32.0                 # vung ha ap y <= 25; vung cao ap y >= 39,5; linh kien bac khe dat tam y = 32
BY2 = 49.0                                          # day "dai chan" (muc tham chieu cua tung mien)
RY = [87.5, 78.5, 69.5, 60.5, 51.5]                 # tam 5 dien tro cua chuoi, tu lo han day (duoi) len khuech dai (tren)
YT, YX = 90.5, 98.0
HW = 2.3
comps = load("SD"); b = Board("rb-dcdc-sd", W, H, "RB DC/DC BO SD DO AP CACH LY 6 KENH")
#      nhom, mien, x cot, ap dinh so voi tham chieu cua mien (V)
CH = [("VS0", "M", 12.5, 488), ("VS1", "M", 24.5, 488), ("VS2", "N", 74.7, 488), ("VS3", "N", 86.7, 976), ("VS4", "O", 139.2, 488), ("VS5", "K", 187.2, 1000)]
BAND = dict(M=(8, 57.7), N=(70.2, 122.2), O=(134.7, 170.2), K=(182.7, 223.7))
REFC = dict(M=(37.0, 42.0), N=(101.7, 106.7), O=(149.7, 154.7), K=(203.2, 208.2))     # hanh lang dua day tham chieu tu lo han len dai chan
PSX = dict(M=50.0, N=114.5, O=162.5, K=216.0); LDX = dict(M=18.5, N=80.7, O=148.2, K=197.6); PSY = 29.0
lvn = {"+3V3A", "AGND", "+5V", "GND"} | {n for c in comps.values() for n in c["pins"].values() if n.startswith("VS_")}
cls, reg, big = {n: "LV" for n in lvn}, {n: "LV" for n in lvn}, set()
b.regions = dict(LV=[(1, 1, W - 1, LV_Y2)])
for d, (x1, x2) in BAND.items(): b.regions["R" + d] = [(x1, HV_Y1, x2, BY2), (REFC[d][0], HV_Y1, REFC[d][1], H - 3)]
tops = {}
for i, (g, d, x, vmax) in enumerate(CH):
    rs = group(comps, g); chain, amp, rb, cb = rs[:5], rs[5], rs[6], rs[7]; ro = rs[8] if len(rs) == 10 else None; cd = rs[-1]
    top = comps[chain[0]]["pins"]["1"]; mids = [comps[r]["pins"]["2"] for r in chain[:4]]; vin = comps[chain[4]]["pins"]["2"]; ref = comps[amp]["pins"]["GND1"]
    assert comps[amp]["pins"]["IN"] == vin and all(comps[chain[k + 1]]["pins"]["1"] == mids[k] for k in range(4)), g
    ct, cm = "%s%dT" % (d, i), "%s%dM" % (d, i)
    if vmax > 600: big.add(ct)
    cls.update({top: ct, mids[0]: ct, mids[1]: ct, mids[2]: cm, mids[3]: cm}); cls[vin] = d + "0"; cls[ref] = d + "0"; cls[comps[amp]["pins"]["VDD1"]] = d + "0"
    b.regions["c" + g] = [(x - HW, RY[4] + 3.0, x + HW, RY[0] - 3.0)]
    b.regions["t" + g] = [(x - HW, YT, x + HW, H - 3)]
    for m in mids: reg[m] = "c" + g
    reg[top] = "t" + g; reg[vin] = "R" + d; reg[comps[amp]["pins"]["VDD1"]] = "R" + d; reg[ref] = "R" + d; tops[top] = x
    for k, r in enumerate(chain): b.add(r, comps[r], x, RY[k], 270)            # chan 1 (phia day cao ap) o duoi, chan 2 (phia khuech dai) o tren
    b.add(amp, comps[amp], x, YC, 270)                                         # hang chan cao ap y = 40,2; ha ap y = 23,8
    b.add(rb, comps[rb], x + 1, 43.5); b.add(cb, comps[cb], x + 1, 46.0)
    if ro: b.add(ro, comps[ro], x + 5.2, 43.5, 180)                            # dien tro dich muc kenh Vpack: chan 2 (IN) ben trai... chan 1 = +3V3_ISO
    b.add(cd, comps[cd], x + 1, 19.5)
    b.text("K%d %s" % (i, top), x - 3, H - 2.2 - 3, 1.0)
refnet = {}
for i, (r, d) in enumerate(zip(group(comps, "ISO"), "MNOK")):
    b.add(r, comps[r], PSX[d], PSY, 90)             # chan vao y = 9,95 / 12,49 (ha ap), chan ra y = 42,97 / 48,05 (mien cao ap), x = PSX - 6
    ld, c1, c2 = group(comps, "LDO%d" % i); raw = comps[ld]["pins"]["VIN"]; cls[raw] = d + "0"; reg[raw] = "R" + d; refnet[d] = comps[r]["pins"]["COM"]
    b.add(ld, comps[ld], LDX[d] - 0.3, 41.5); b.add(c1, comps[c1], LDX[d], 45.0); b.add(c2, comps[c2], LDX[d], 47.5)
b.region = lambda n: reg[n]; b.cls = lambda n: cls[n]
def clear(a, c):
    if a == c: return 0
    if "LV" in (a, c): return 14.0
    if a[0] != c[0]: return 12.5                                               # khac mien: coi nhu 1000 V
    p = (a, c) if a.endswith("0") else (c, a)
    if p[0].endswith("0"):
        if p[1].endswith("M"): return 4.0                                      # 2 nut cuoi chuoi (<= 40 % ap dinh), cach nhau 1 than dien tro 2512
        return 12.5 if p[1] in big else 6.3                                    # 3 nut dau chuoi: 1000 V -> 12,5; 488 V -> 6,3
    if a[:2] == c[:2]: return 0                                                # cung mot chuoi: da cach nhau boi than dien tro
    return 6.3                                                                 # hai chuoi cung mien: chenh toi da nua bus
b.clear = clear
b.plane("AGND", "In1.Cu", 1.5, 1.5, W - 1.5, LV_Y2); b.plane("GND", "In2.Cu", 1.5, 1.5, W - 1.5, LV_Y2)
xs = group(comps, "X"); xhv, xlv = xs[:4], xs[4]
for ref, d in zip(xhv, "MNOK"):                    # lo han day cao ap dat roi theo cot cua tung kenh
    pins = [(pin, tops[net] if net in tops else (REFC[d][0] + REFC[d][1]) / 2) for pin, net in sorted(comps[ref]["pins"].items())]
    assert all(net in tops or net == refnet[d] for net in comps[ref]["pins"].values()), ref
    x0 = pins[0][1]; b.add(ref, comps[ref], x0, YX, 0, fp=("DAU_DAY_CAO_AP_ROI", [P(n, x - x0, 0, 2.5, 2.5, 1.3) for n, x in pins], (3.0, 3.0)))
    b.text("THAM CHIEU " + refnet[d], REFC[d][0] - 4, H - 2.2 - 3, 1.0)
b.add(xlv, comps[xlv], 21.5, 9.5, 0)
for hx, hy in ((4, 21), (W - 4, 4), (64, H - 5), (128.5, H - 5), (176.5, H - 5)): b.hole(hx, hy)
b.rect(0.5, LV_Y2 + 0.3, W - 0.5, HV_Y1 - 0.3); b.text("KHE CACH LY 14 mm - KHONG DAT DONG", 60, LV_Y2 + 2.5, 1.2, "Cmts.User")
_ym = (LV_Y2 + HV_Y1) / 2
for _x1, _x2 in ((6, 62), (66, 126), (130, 174), (178, W - 6)): b.rect(_x1, _ym - 1.5, _x2, _ym + 1.5, "Edge.Cuts", 0.15)   # ranh phay 3 mm duoi khuech dai / DC/DC cach ly; cau noi 4 mm
b.text("HA AP (ve bo C)", 60, 8, 1.2)
for d, t in (("M", "MIEN M: Vu, Vo1"), ("N", "MIEN N: Vl, Vbus truoc KB"), ("O", "MIEN O2: Vo2"), ("K", "MIEN PK: Vpack +-1000 V")): b.text(t, BAND[d][0], 36.5, 1.0, "Cmts.User")
b.route(skip=lvn); nr = b.write(OUT)
nf = b.freeroute(OUT, keepouts=[(0, LV_Y2 + 0.3, W, HV_Y1 - 0.3)])
print("   Freerouting them %d doan day, %d via phia ha ap" % nf)
v, u = b.finish(OUT, nr); b.render(OUT)
sys.exit(1 if v or u else 0)
