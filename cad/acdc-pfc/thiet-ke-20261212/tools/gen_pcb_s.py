"""gen_pcb_s.py - bo S: do ap cach ly 6 kenh (VG_A/B/C, V(DCP-NP), V(NP-DCN), V(OUT)). Chay tu thu muc thiet-ke-20261212.
Bo cuc: canh tren = ha ap (giac 2x8 ve bo C), khe cach ly 14 mm, phia duoi = 4 mien cao ap G / P / N / O.
Moi kenh la 1 cot thang dung: giac cao ap (duoi cung) -> chuoi 5 dien tro 2512 -> khuech dai cach ly (bac qua khe).
Cao ap: bo di day theo vung (tu viet) - moi net chi duoc di trong vung cua no nen khoang cach dien do hinh hoc bao dam, KiCad DRC kiem lai.
Ha ap: Freerouting."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
OUT = "3-layout"; W, H = 206.0, 104.0
LV_Y2, HV_Y1, YC = 25.0, 39.5, 32.0                 # vung ha ap y <= 25; vung cao ap y >= 39.5; linh kien bac khe dat tam y = 32
BY2 = 49.0                                          # day "dai chan" (muc tham chieu cua tung mien)
RY = [87.5, 78.5, 69.5, 60.5, 51.5]                 # tam 5 dien tro cua chuoi, tu giac (duoi) len khuech dai (tren)
YT, YX = 90.5, 98.0                                 # chan tren cung cua chuoi (noi giac) va hang giac cao ap
HW = 2.3                                            # nua be rong hanh lang cua chuoi
comps = load("S"); b = Board("rb-acdc-s", W, H, "RB AC/DC BO S DO AP CACH LY")
#        kenh: (nhom, mien, x cot, ten lop)
CH = [("VS0", "G", 14.0, "GA"), ("VS1", "G", 26.0, "GB"), ("VS2", "G", 38.0, "GC"), ("VS3", "P", 74.0, "P"), ("VS4", "N", 122.0, "N"), ("VS5", "O", 170.0, "O")]
BAND = dict(G=(8, 58), P=(69.5, 105), N=(117.5, 153), O=(165.5, 201))           # pham vi x cua dai chan tung mien
PSX = dict(G=50.0, P=97.0, N=145.0, O=193.0); LDX = dict(G=20.5, P=83.0, N=131.0, O=179.0); PSY = 29.0   # nguon RHV2 45x15 bac qua khe; LDX: cot on ap 3,3 V + 2 tu
REFC = dict(NP=(84.5, 89.5), DCN=(132.5, 137.5), OUT_N=(186.0, 191.0))      # hanh lang dua day tham chieu tu giac len dai chan
lvn = {"+3V3A", "AGND", "+5V", "GND"} | {n for c in comps.values() for n in c["pins"].values() if n.startswith("VS_")}
cls, reg = {n: "LV" for n in lvn}, {n: "LV" for n in lvn}
b.regions = dict(LV=[(1, 1, W - 1, LV_Y2)])
for d, (x1, x2) in BAND.items(): b.regions[d + "0"] = [(x1, HV_Y1, x2, BY2)]
for (g, d, x, cn) in CH:
    rs = group(comps, g); chain, amp, rb, cb = rs[:5], rs[5], rs[6], rs[7]
    top = comps[chain[0]]["pins"]["1"]; mids = [comps[r]["pins"]["2"] for r in chain[:4]]; vin = comps[chain[4]]["pins"]["2"]; ref = comps[amp]["pins"]["GND1"]
    assert comps[amp]["pins"]["IN"] == vin and all(comps[chain[i + 1]]["pins"]["1"] == mids[i] for i in range(4)), g
    if d == "G": names = {top: cn, **{m: cn for m in mids}}
    else: names = {top: d + "T", mids[0]: d + "T", mids[1]: d + "T", mids[2]: d + "M", mids[3]: d + "M"}
    if d == "N": assert top == "S_NP"; names.pop(top)                           # dinh chuoi N chinh la NP (thuoc mien P)
    cls.update(names); cls[vin] = d + "0"; cls[ref] = d + "0"; cls[comps[amp]["pins"]["VDD1"]] = d + "0"
    b.regions["c" + g] = [(x - HW, RY[4] + 3.0, x + HW, RY[0] - 3.0)]         # hanh lang cac nut giua: tu tam chan duoi cua R cuoi den tam chan tren cua R dau
    b.regions["t" + g] = [(x - HW, YT, x + HW, H - 3)]                        # dinh chuoi: tu chan duoi cua R dau xuong giac
    for m in mids: reg[m] = "c" + g
    reg[top] = "t" + g; reg[vin] = d + "0"; reg[comps[amp]["pins"]["VDD1"]] = d + "0"; reg.setdefault(ref, d + "0")
    for i, r in enumerate(chain): b.add(r, comps[r], x, RY[i], 270)            # chan 1 (phia giac) o duoi, chan 2 (phia khuech dai) o tren
    b.add(amp, comps[amp], x, YC, 270)                                         # hang chan cao ap y = 40, ha ap y = 24
    b.add(rb, comps[rb], x + 1, 43.5); b.add(cb, comps[cb], x + 1, 46.0)
    b.text(g.replace("VS", "K") + " " + top, x - 3, YT + 3.5 if d == "G" else H - 2.2 - 3, 1.0)
cls["S_NP"] = "P0"; reg["S_NP"] = "NP"; reg["S_DCN"] = "DCN"; reg["S_OUT_N"] = "OUT_N"   # ten net phia bo S = net goc sau cau chi day do
xn = CH[4][2]
b.regions["NP"] = [(BAND["P"][0], HV_Y1, BAND["P"][1], BY2), (REFC["NP"][0], HV_Y1, REFC["NP"][1], H - 3), (REFC["NP"][0], 94.0, xn + HW, H - 3), (xn - HW, YT, xn + HW, H - 3)]
b.regions["DCN"] = [(BAND["N"][0], HV_Y1, BAND["N"][1], BY2), (REFC["DCN"][0], HV_Y1, REFC["DCN"][1], H - 3)]
b.regions["OUT_N"] = [(BAND["O"][0], HV_Y1, BAND["O"][1], BY2), (REFC["OUT_N"][0], HV_Y1, REFC["OUT_N"][1], H - 3)]
for i, (r, d) in enumerate(zip(group(comps, "ISO"), "GPNO")):
    b.add(r, comps[r], PSX[d], PSY, 90)             # chan vao y = 9.95 / 12.49 (ha ap), chan ra y = 42.97 / 48.05 (mien cao ap), x = PSX - 6
    ld, c1, c2 = group(comps, "LDO%d" % i); raw = comps[ld]["pins"]["VIN"]; cls[raw] = d + "0"; reg[raw] = d + "0"
    b.add(ld, comps[ld], LDX[d] - 0.3, 41.5); b.add(c1, comps[c1], LDX[d], 45.0); b.add(c2, comps[c2], LDX[d], 47.5)   # nguon cach ly 5 V cua tung mien, bac qua khe
b.region = lambda n: reg[n]; b.cls = lambda n: cls[n]
def clear(a, c):
    if a == c: return 0
    if "LV" in (a, c): return 14.0
    da, dc = a[0], c[0]; p = {a, c}
    if da != dc:
        if {da, dc} == {"P", "N"}:
            if p == {"P0", "N0"}: return 6.3
            if p == {"P0", "NT"}: return 4.0                                   # NP la dinh chuoi N: nut ke tiep chi thap hon 110 V, cach nhau 1 than dien tro
            if p == {"P0", "NM"}: return 6.3
        return 12.5
    if da == "G": return 4.0 if "G0" in p else 6.3                             # pha-pha 565 V dinh; pha-GN_REF 325 V dinh
    if p == {"OT", "O0"}: return 12.5                                          # 1100 V
    if p in ({"PT", "P0"}, {"NT", "N0"}): return 6.3                           # 550 V
    if p in ({"PM", "P0"}, {"NM", "N0"}, {"OM", "O0"}): return 4.0             # 2 nut cuoi chuoi (<= 220 V / 440 V), cach nhau 1 than dien tro 2512
    return 0
b.clear = clear
b.plane("AGND", "In1.Cu", 1.5, 1.5, W - 1.5, LV_Y2); b.plane("GND", "In2.Cu", 1.5, 1.5, W - 1.5, LV_Y2)
x18, x19, x20, x21 = group(comps, "X")
def hv(ref, pins):                                 # dau day cao ap dat roi theo cot cua tung kenh; goc footprint = chan 1
    x0 = pins[0][1]; b.add(ref, comps[ref], x0, YX, 0, fp=("DAU_DAY_CAO_AP_ROI", [P(n, x - x0, 0, 2.5, 2.5, 1.3) for n, x in pins], (3.0, 3.0)))
hv(x18, [("1", 14.0), ("2", 26.0), ("3", 38.0)]); hv(x19, [("1", 74.0), ("2", 87.0), ("3", 135.0)]); hv(x20, [("1", 170.0), ("2", 188.5)])
b.add(x21, comps[x21], 21.5, 13, 0)
b.hole(4, 4); b.hole(W - 4, 4); b.hole(63, H - 5); b.hole(152, H - 5)
b.text("TRU NHUA", 58, H - 9.5, 0.9); b.text("TRU NHUA", 147, H - 9.5, 0.9)
b.rect(0.5, LV_Y2 + 0.3, W - 0.5, HV_Y1 - 0.3); b.text("KHE CACH LY 14 mm - KHONG DAT DONG", 55, LV_Y2 + 2.5, 1.2, "Cmts.User")
_ym = (LV_Y2 + HV_Y1) / 2
for _x1, _x2 in ((6, 62), (66, 128), (132, W - 6)): b.rect(_x1, _ym - 1.5, _x2, _ym + 1.5, "Edge.Cuts", 0.15)   # ranh phay 3 mm duoi khuech dai / DC/DC cach ly; cau noi 4 mm
b.text("HA AP (ve bo C)", 2, 10, 1.2)
for d, t in (("G", "MIEN G: LUOI 400 VAC"), ("P", "MIEN P: DCP-NP"), ("N", "MIEN N: NP-DCN"), ("O", "MIEN O: CONG DC 1100 V")): b.text(t, BAND[d][0], 52.5 if d == "G" else 36.5, 1.0, "F.SilkS" if d == "G" else "Cmts.User")
b.route(skip=lvn); nr = b.write(OUT)
nf = b.freeroute(OUT, keepouts=[(0, LV_Y2 + 0.3, W, HV_Y1 - 0.3)])
print("   Freerouting them %d doan day, %d via phia ha ap" % nf)
v, u = b.finish(OUT, nr); b.render(OUT)
sys.exit(1 if v or u else 0)
