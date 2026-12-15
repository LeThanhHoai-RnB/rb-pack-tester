"""gen_pcb_r.py - bo R: 3 ro-le AC K1 (Omron G9KA-1A1B-E, 1 cai / pha) + 3 dien tro giu cuon + giac dieu khien. Chay tu thu muc thiet-ke-20261212.
Dong chinh 84 A rms / pha di: coc M6 -> mat dong 4 lop -> chan ro-le -> mat dong -> coc M6. Dong 4 lop 105 um (ghi tren ban ve, KiCad khong luu be day dong).
Lo chan ro-le theo K335-E1-13 trang 5 (BOTTOM VIEW, da lat guong sang nhin tu mat linh kien): 2 ranh 3.8x26 cach 31.7; 2 lo cuon 1.8x3.0 cach 31, duoi hang tiep diem 34.3;
2 lo tiep diem phu 1.4x2.0 cach 10.7, duoi hang tiep diem 39.8 (chan 6) va 42.0 (chan 5). Vi tri ngang cua cap lo phu (doi xung qua tam) la DO TREN HINH, chua co kich thuoc ghi.
Schematic: bo "R" gom K1 (mot ky hieu = 3 ro-le), R giu cuon (mot ky hieu = 3 cai), X4, X5 (coc), X6 (giac). Net trung gian AUX_AB / AUX_BC chi co tren bo."""
import sys, os, re
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
OUT = "3-layout"; W, H = 250.0, 122.0
comps = load("R"); kh = comps["K1"]["pins"]; rr = [r for r in comps if r.startswith("R")][0]
assert kh["A1"] == "+24V_SAFE" and kh["A2"] == "COIL_K1" and kh["13"] == "+24V" and kh["14"] == "K1_AUX", kh
assert [comps["X4"]["pins"][str(i)] for i in (1, 2, 3)] == [kh[str(i)] for i in (1, 3, 5)] and [comps["X5"]["pins"][str(i)] for i in (1, 2, 3)] == [kh[str(i)] for i in (2, 4, 6)]
assert set(comps[rr]["pins"].values()) == {"COIL_K1", "COIL_K1H"} and len(comps) == 5, sorted(comps)
x6 = comps["X6"]["pins"]
# Ky hieu tren bo: K1 / R33 cua schematic la "3 x" -> K1A/B/C, R33A/B/C; coc X4 (luoi vao) va X5 (ra cuon cam) moi cai 3 coc -> X4-1..3, X5-1..3.
b = Board("rb-acdc-r", W, H, "RB AC/DC BO R RO-LE AC K1 (3 x G9KA-1A1B-E)", layers=4, thick=2.4)
lvn = {"+24V_SAFE", "COIL_K1", "COIL_K1H", "+24V", "K1_AUX", "AUX_AB", "AUX_BC"}
ph = lambda n: n[-1]
b.cls = lambda n: "LV" if n in lvn else "AC" + ph(n)
b.clear = lambda a, c: 0 if a == c else (14.0 if "LV" in (a, c) else 6.3)
b.ncrule = {"AC" + x: dict(clearance=3.2, track_width=4.0, via_diameter=2.0, via_drill=1.0) for x in "ABC"}      # 3,2 mm: hai dau tiep diem cung pha (chan ro-le cach nhau 3,7 mm dong-dong)
b.ncrule["LV"] = dict(clearance=0.3, track_width=0.8, via_diameter=1.2, via_drill=0.6)
b.regions = dict(LV=[(0, 66, W, H)]); b.region = lambda n: "LV" if n in lvn else None
YC = 45.0; CX = [50.0, 125.0, 200.0]; aux = ["+24V", "AUX_AB", "AUX_BC", "K1_AUX"]
def SL(n, x, y, w, h, sl): p = P(n, x, y, w, h, 1.0); p["slot"] = sl; return p
for k, cx in enumerate(CX):
    vc, lm = kh[str(2 * k + 1)], kh[str(2 * k + 2)]
    pins = {"2": vc, "3": lm, "1": "+24V_SAFE", "4": "COIL_K1", "5": aux[k], "6": aux[k + 1]}
    pads = [SL("3", -15.85, 0, 28.0, 6.8, (26.0, 3.8)), SL("2", 15.85, 0, 28.0, 6.8, (26.0, 3.8)), SL("4", -15.5, 34.3, 5.0, 3.6, (3.0, 1.8)), SL("1", 15.5, 34.3, 5.0, 3.6, (3.0, 1.8)),
            SL("5", -5.35, 42.0, 3.4, 2.6, (2.0, 1.4)), SL("6", 5.35, 39.8, 3.4, 2.6, (2.0, 1.4))]
    c = dict(part="RLY", val="G9KA-1A1B-E", cls="", grp="", idx=0, pins=pins)
    # than ro-le 51 x 56.7: ve khung quanh tam (0, 19) - vi tri than so voi lo la uoc luong tu hinh
    b.add("K1" + "ABC"[k], c, cx, YC, 0, fp=("RELAY_OMRON_G9KA-1A1B-E", pads, (58.0, 4.0)))
    b.rect(cx - 28.4, YC - 8, cx + 28.4, YC + 46, "F.SilkS", 0.2)
    for nm, sx in ((lm, -1), (vc, 1)):
        tx = cx + sx * 15.85
        b.add("X%d-%d" % (5 if sx < 0 else 4, k + 1), dict(part="STUD", val="Coc M6 " + nm, cls="", grp="", idx=0, pins={"1": nm}), tx, 18, 0, fp=("WE_7461097_M6", [P("1", (i % 4 - 1.5) * 2.54, (i // 4 - 1.5) * 2.54, 2.2, 2.2, 1.6) for i in range(16)], (10.5, 10.5)))
        for L in ("F.Cu", "In1.Cu", "In2.Cu", "B.Cu"):
            b.zones.append((nm, L, tx - 12.5, 8, tx + 12.5, YC + 4)); b.wire(nm, [(tx, 18), (tx, YC)], L, 10.0)
    rh = dict(part="RW", val="100R 5W", cls="", grp="", idx=0, pins={"1": "COIL_K1", "2": "COIL_K1H"})
    b.add(rr + "ABC"[k], rh, cx - 15.5, 100, 0, fp=("R_DAY_QUAN_5W_P25", [P("1", -12.5, 0, 2.8, 2.8, 1.2), P("2", 12.5, 0, 2.8, 2.8, 1.2)], (19.0, 8.0)))
xc = dict(part="CONN", val="Giac 5 chan 5.08 ve bo C", cls="", grp="", idx=0, pins=dict(x6))
b.add("X6", xc, 125, 113, 0, fp=("GIAC_5P_P5.08", [P(str(i + 1), (i - 2) * 5.08, 0, 2.6, 2.6, 1.3) for i in range(5)], (27.0, 9.0)))
for x, y in ((5, 5), (W - 5, 5), (5, H - 5), (W - 5, H - 5), (87.5, 5), (162.5, 5)): b.hole(x, y, 4.3)
b.rect(0.5, 52, W - 0.5, 66); b.text("KHOANG CACH LUOI - HA AP >= 14 mm (khong dat dong)", 60, 60, 1.2, "Cmts.User")
b.text("DONG 4 LOP 105 um - 84 A rms / pha", 4, 4, 1.5); b.text("VE BO C: 1 +24V_SAFE 2 COIL_K1 3 COIL_K1H 4 +24V 5 K1_AUX", 60, 119, 1.0)
for k, cx in enumerate(CX): b.text("LM_%s" % "ABC"[k], cx - 22, 30, 1.5); b.text("VC_%s" % "ABC"[k], cx + 10, 30, 1.5)
b.route(skip=set(b.nets[1:])); nr = b.write(OUT)
nf = b.freeroute(OUT, keepouts=[(0, 0, W, 66)], passes=40)
print("   Freerouting them %d doan day, %d via (ha ap)" % nf)
v, u = b.finish(OUT, nr); b.render(OUT)
sys.exit(1 if v or u else 0)
