"""gen_pcb.py - sinh bo cong suat + DC-link (P1) dang KiCad PCB tu netlist cua schematic.
Chay tu thu muc thiet-ke-20261212:  <KiCad python> tools/gen_pcb.py
Sinh: 3-layout/rb-acdc-p1.kicad_pcb, .kicad_pro (lop net), .kicad_dru (luat khoang cach theo cap dien ap),
      3-layout/p1-vi-tri.csv (toa do linh kien), 3-layout/p1-doi-chieu-net.txt (doi chieu chan <-> netlist).
Footprint deu TU VE theo kich thuoc giu cho (placeholder); phai thay bang kich thuoc datasheet cua linh kien chon mua."""
import re, json, os, sys, math
OUT = "3-layout"; NAME = "rb-acdc-p1"
W, H = 460.0, 385.0

# ------------------------------------------------------------------ netlist cua schematic
t = open("1-schematic/rb-acdc.net", encoding="utf-8").read()
SCH = {}
for blk in re.split(r'\(net\s*\(code', t)[1:]:
    nm = re.search(r'\(name "([^"]*)"\)', blk).group(1).lstrip("/")
    for r, p in re.findall(r'\(node\s*\(ref "([^"]+)"\)\s*\(pin "([^"]+)"\)', blk): SCH.setdefault(r, {})[p] = nm
VALS = dict(re.findall(r'\(comp\s*\(ref "([^"]+)"\)\s*\(value "([^"]*)"\)', t))
def pn(n):                      # ten net tren PCB: "Net-(C19-Pad2)" -> "N_C19_2"
    m = re.match(r'Net-\((\w+)-Pad(\w+)\)', n)
    return "N_%s_%s" % m.groups() if m else n
def net(ref, pin): return pn(SCH[ref][pin])

# ------------------------------------------------------------------ lop dien ap (dai dien the so voi diem giua NP, V)
RANGE = dict(DCP=(550, 550), NP=(0, 0), DCN=(-550, -550), MU=(275, 275), ML=(-275, -275),
             DCPF=(550, 550), DCNF=(-550, -550), OUTP=(0, 550), DIS=(-550, 550), LV=None)
for ph in "ABC":
    RANGE["SW" + ph] = (-550, 550); RANGE["AC" + ph] = (-550, 550); RANGE["E1" + ph] = (0, 550); RANGE["E3" + ph] = (-550, 0)
def cls(n):
    if n in ("DCP", "NP", "DCN"): return n
    m = re.match(r'PH([ABC])_SW$', n)
    if m: return "SW" + m.group(1)
    if n.startswith("+24V_SAFE") or n.startswith("COIL_"): return "LV"
    m = re.match(r'(KE|[GE])([1-4])([ABC])$', n)
    if m:
        k, ph = m.group(2), m.group(3)
        return {"1": "E1" + ph, "2": "SW" + ph, "3": "E3" + ph, "4": "DCN"}[k]
    m = re.match(r'N_C(\d+)_2$', n)
    if m: return "MU" if SCH["C" + m.group(1)]["1"] == "DCP" else "ML"
    m = re.match(r'AC_([ABC])$', n)
    if m: return "AC" + m.group(1)
    return {"N_F4_2": "DCPF", "DCF_P": "DCPF", "DCF_N": "DCNF", "OUT_P": "OUTP", "PRE_DC": "OUTP", "DIS_R": "DIS"}.get(n, "LV")
def creep(v):                   # khoang cach be mat (mm) - gia tri THIET KE, PD2, vat lieu nhom IIIa, khong phu
    return 1.0 if v <= 60 else 3.2 if v <= 320 else 6.3 if v <= 630 else 12.5
LV_HV = 14.0                    # mach dieu khien (SELV) <-> mach luc: cach dien tang cuong
def pair_clear(a, b):
    if a == b: return None
    if a == "LV" or b == "LV": return LV_HV
    if {a[:2], b[:2]} == {"SW", "AC"} and a[2] == b[2]: return 3.2      # hai dau cam bien Hall cung pha
    if {a[:2], b[:2]} in ({"E1", "SW"}, {"E3", "SW"}) and a[2] == b[2]: return 6.3   # ap dat len van trong Q2 / Q3 bi diode kep o nua bus (550 V), khong phai ca bus - cung quy uoc voi bo driver G
    (l1, h1), (l2, h2) = RANGE[a], RANGE[b]
    return creep(max(abs(h1 - l2), abs(h2 - l1)))

# ------------------------------------------------------------------ doi tuong PCB
nets = [""]; items = []; place = []; parity = []
def nid(n):
    if n not in nets: nets.append(n)
    return nets.index(n)
def f(v): return ("%.4f" % v).rstrip("0").rstrip(".")
def fp(ref, val, x, y, pads, gfx, kind):
    """pads: (so, dx, dy, d_pad, d_khoan, net | None[, 'np'])   gfx: list chuoi s-expr (toa do tuong doi)"""
    s = ['(footprint "rb:%s" (layer "F.Cu") (at %s %s)' % (kind, f(x), f(y)),
         '(property "Reference" "%s" (at 0 0) (layer "F.SilkS") (effects (font (size 1.6 1.6) (thickness 0.25))))' % ref,
         '(property "Value" "%s" (at 0 3) (layer "F.Fab") (effects (font (size 1.2 1.2) (thickness 0.15))))' % val.replace('"', "'"),
         '(attr through_hole)'] + gfx
    for p in pads:
        num, dx, dy, d, dr, n = p[:6]
        if len(p) > 6:
            s.append('(pad "" np_thru_hole circle (at %s %s) (size %s %s) (drill %s) (layers "*.Cu" "*.Mask"))' % (f(dx), f(dy), f(dr), f(dr), f(dr)))
        else:
            s.append('(pad "%s" thru_hole circle (at %s %s) (size %s %s) (drill %s) (layers "*.Cu" "*.Mask")%s)' % (
                num, f(dx), f(dy), f(d), f(d), f(dr), ' (net %d "%s")' % (nid(n), n) if n else ""))
    s.append(")"); items.append("\n".join(s)); place.append((ref, val, kind, x, y))
def rect(x1, y1, x2, y2, layer, w=0.15): return '(fp_rect (start %s %s) (end %s %s) (stroke (width %s) (type solid)) (fill none) (layer "%s"))' % (f(x1), f(y1), f(x2), f(y2), f(w), layer)
def circ(r, layer, w=0.15, cx=0, cy=0): return '(fp_circle (center %s %s) (end %s %s) (stroke (width %s) (type solid)) (fill none) (layer "%s"))' % (f(cx), f(cy), f(cx + r), f(cy), f(w), layer)
def body(x1, y1, x2, y2, cy=True): return [rect(x1, y1, x2, y2, "F.SilkS", 0.2), rect(x1, y1, x2, y2, "F.Fab", 0.1)] + ([rect(x1 - .5, y1 - .5, x2 + .5, y2 + .5, "F.CrtYd", 0.05)] if cy else [])
def track(pts, w, n, layers=("F.Cu",)):
    for L in layers:
        for (a, b) in zip(pts, pts[1:]):
            items.append('(segment (start %s %s) (end %s %s) (width %s) (layer "%s") (net %d))' % (f(a[0]), f(a[1]), f(b[0]), f(b[1]), f(w), L, nid(n)))
def zone(n, layer, pts, prio=0):
    items.append('(zone (net %d) (net_name "%s") (layer "%s") (hatch edge 0.5) (priority %d) (connect_pads yes (clearance 0.5)) (min_thickness 0.5) (filled_areas_thickness no) '
                 '(fill yes (thermal_gap 0.5) (thermal_bridge_width 1.5) (island_removal_mode 0)) (polygon (pts %s)))' % (
                     nid(n), n, layer, prio, " ".join("(xy %s %s)" % (f(x), f(y)) for x, y in pts)))
def gtext(s, x, y, layer="Cmts.User", sz=3):
    items.append('(gr_text "%s" (at %s %s) (layer "%s") (effects (font (size %s %s) (thickness %s)) (justify left)))' % (s, f(x), f(y), layer, f(sz), f(sz), f(sz * 0.12)))
def grect(x1, y1, x2, y2, layer, w=0.15):
    items.append('(gr_rect (start %s %s) (end %s %s) (stroke (width %s) (type solid)) (fill none) (layer "%s"))' % (f(x1), f(y1), f(x2), f(y2), f(w), layer))
def par(ref, pin, n): parity.append((ref, pin, n))
ALL = ("F.Cu", "In1.Cu", "In2.Cu", "B.Cu")

# ------------------------------------------------------------------ 1) gian tu dien phan + dien tro can bang
COLX = [80 + 46 * i for i in range(6)]; ROWY = [45, 85, 125, 165]
for i, x in enumerate(COLX):
    for j, y in enumerate(ROWY):
        c = "C%d" % (19 + 4 * i + j); r = "R%d" % (7 + 4 * i + j)
        n1, n2 = net(c, "1"), net(c, "2")
        fp(c, VALS[c], x, y, [("1", 0, -5, 4.0, 2.0, n1), ("2", 0, 5, 4.0, 2.0, n2)], [circ(17.5, "F.SilkS", 0.2), circ(17.5, "F.Fab", 0.1), circ(18.0, "F.CrtYd", 0.05)], "CAP_D35_P10")
        par(c, "1", n1); par(c, "2", n2)
        rn = {net(r, "1"): "1", net(r, "2"): "2"}
        assert set(rn) == {n1, n2}, (c, r)
        fp(r, VALS[r], x + 23, y, [(rn[n1], 0, -10, 2.6, 1.1, n1), (rn[n2], 0, 10, 2.6, 1.1, n2)], body(-2.5, -7.5, 2.5, 7.5), "R_AXIAL_3W_P20")
        par(r, rn[n1], n1); par(r, rn[n2], n2)
    for j in (0, 2):                                   # net diem giua cua moi chuoi 2 tu noi tiep
        m = net("C%d" % (19 + 4 * i + j), "2"); y = ROWY[j]
        track([(x, y + 5), (x, y + 35)], 5.0, m, ("F.Cu", "B.Cu"))
        track([(x, y + 5), (x + 23, y + 10)], 1.0, m); track([(x, y + 35), (x + 23, y + 30)], 1.0, m)

# ------------------------------------------------------------------ 2) mo-dun NPC + tu film + cam bien Hall AC + coc AC
MODX = [100, 240, 380]; MODY = 275; acn = []
AUXY = [-29.75, -25.75, -11.25, -7.25, 7.25, 11.25, 25.75, 29.75]
for k, cx in enumerate(MODX):
    ph = "ABC"[k]; q = 1 + 4 * k
    sw = "PH%s_SW" % ph
    auxn = ["G1" + ph, "E1" + ph, "G2" + ph, "KE2" + ph, "G3" + ph, "E3" + ph, "G4" + ph, "KE4" + ph]   # KE2x/KE4x: chan emitter Kelvin (noi voi PHx_SW / DCN ben trong mo-dun)
    pads = [("DC+", -40, -22, 14, 6.5, "DCP"), ("N", 0, -22, 14, 6.5, "NP"), ("DC-", 40, -22, 14, 6.5, "DCN"), ("AC", -15, 22, 14, 6.5, sw), ("AC", 15, 22, 14, 6.5, sw)]
    pads += [(nm, -58, y, 1.9, 1.0, n) for nm, y, n in zip(["G1", "E1", "G2", "E2", "G3", "E3", "G4", "E4"], AUXY, auxn)]
    pads += [("T1", 58, 20, 1.9, 1.0, None), ("T2", 58, 24, 1.9, 1.0, None)]
    g = [rect(-61, -31, 61, 31, "Dwgs.User", 0.2), rect(-61, -31, 61, 31, "F.Fab", 0.1), rect(-66, -36, -50, 36, "Cmts.User", 0.15)]
    fp("M%d" % (k + 1), "Mo-dun NPC 1200V 150-200A (Q%d-Q%d, D%d-D%d)" % (q, q + 3, 2 * k + 1, 2 * k + 2), cx, MODY, pads, g, "MODULE_NPC_122x62_GIUCHO")
    for (r_, p_, n_) in [("Q%d" % q, "C", "DCP"), ("Q%d" % q, "E", "E1" + ph), ("Q%d" % q, "G", "G1" + ph), ("Q%d" % (q + 1), "C", "E1" + ph), ("Q%d" % (q + 1), "G", "G2" + ph), ("Q%d" % (q + 1), "E", sw),
                         ("Q%d" % (q + 2), "C", sw), ("Q%d" % (q + 2), "G", "G3" + ph), ("Q%d" % (q + 2), "E", "E3" + ph), ("Q%d" % (q + 3), "C", "E3" + ph), ("Q%d" % (q + 3), "G", "G4" + ph), ("Q%d" % (q + 3), "E", "DCN"),
                         ("D%d" % (2 * k + 1), "1", "NP"), ("D%d" % (2 * k + 1), "2", "E1" + ph), ("D%d" % (2 * k + 2), "1", "E3" + ph), ("D%d" % (2 * k + 2), "2", "NP")]: par(r_, p_, n_)
    ca, cb = "C%d" % (13 + 2 * k), "C%d" % (14 + 2 * k)                     # tu film sat chan DC cua mo-dun
    for c, x0 in ((ca, cx - 20), (cb, cx + 20)):
        order = ["DCP", "NP", "DCN"]; pp = sorted(SCH[c].items(), key=lambda kv: order.index(kv[1]))
        fp(c, VALS[c], x0, 228, [(pp[0][0], -13.75, 0, 3.2, 1.3, pp[0][1]), (pp[1][0], 13.75, 0, 3.2, 1.3, pp[1][1])], body(-16, -7.5, 16, 7.5), "CAP_FILM_P27.5")
        par(c, pp[0][0], pp[0][1]); par(c, pp[1][0], pp[1][1])
    u = "U%d" % (k + 1); ac = net(u, "P+")
    assert net(u, "P-") == sw
    fp(u, VALS[u], cx, 330, [("P-", 0, -12, 10, 5, sw), ("P+", 0, 12, 10, 5, ac)], body(-20, -20, 44, 20) + [rect(30, -8, 42, 8, "Cmts.User", 0.15)], "HALL_KIN_CO_GIAC_CAM")
    par(u, "P-", sw); par(u, "P+", ac)
    lref = "L%d" % (2 * k + 2); acn.append(ac)
    par(lref, "2", ac); par("X1", str(k + 1), ac)
    for L in ALL:
        zone(sw, L, [(cx - 30, 285), (cx + 22, 285), (cx + 22, 325), (cx - 30, 325)])
        zone(ac, L, [(cx - 22, 334), (cx + 22, 334), (cx + 22, 378), (cx - 22, 378)])

fp("X1", VALS["X1"], MODX[1], 367, [(str(k + 1), MODX[k] - MODX[1], 0, 14, 6.5, acn[k]) for k in range(3)],
   [g for k in range(3) for g in (circ(8, "F.SilkS", 0.2, MODX[k] - MODX[1]), circ(8.5, "F.CrtYd", 0.05, MODX[k] - MODX[1]))], "COC_M6_X3")

# ------------------------------------------------------------------ 3) mat phang DC xep chong (NP ngoai, DCP/DCN trong)
PL = [(52, 20), (372, 20), (372, 200), (442, 200), (442, 266), (52, 266)]
zone("NP", "F.Cu", PL); zone("DCP", "In1.Cu", PL); zone("DCN", "In2.Cu", PL); zone("NP", "B.Cu", PL)

# ------------------------------------------------------------------ 4) nhanh ra DC: cau chi, Hall DC, ro-le nap, coc ra contactor
def two(ref, val, x, y, dx, dy, d, dr, kind, bx):
    p1, p2 = sorted(SCH[ref].items())[:2] if ref[0] in "FR" else (None, None)
    fp(ref, val, x, y, [(p1[0], 0, 0, d, dr, pn(p1[1])), (p2[0], dx, dy, d, dr, pn(p2[1]))], bx, kind)
    par(ref, p1[0], pn(p1[1])); par(ref, p2[0], pn(p2[1]))
two("F4", VALS["F4"], 362, 32, 62, 0, 12, 5.2, "CAU_CHI_BAT_VIT_P62", body(8, -9, 54, 9))
two("F5", VALS["F5"], 362, 178, 62, 0, 12, 5.2, "CAU_CHI_BAT_VIT_P62", body(8, -9, 54, 9))
fp("U4", VALS["U4"], 424, 64, [("P+", 0, -10, 10, 5, net("U4", "P+")), ("P-", 0, 10, 10, 5, net("U4", "P-"))], body(-16, -18, 30, 18) + [rect(20, -8, 29, 8, "Cmts.User", 0.15)], "HALL_KIN_CO_GIAC_CAM")
par("U4", "P+", net("U4", "P+")); par("U4", "P-", net("U4", "P-"))
track([(424, 32), (424, 54)], 10, "N_F4_2", ALL)
fp("X2", VALS["X2"], 400, 96, [("1", 0, 0, 12, 6.5, "DCF_P"), ("2", 47, 100, 12, 6.5, "DCF_N"), ("3", -2, 54, 9, 5.3, "OUT_P")],
   [circ(7, "F.SilkS", 0.2), circ(7.5, "F.CrtYd", 0.05), circ(7, "F.SilkS", 0.2, 47, 100), circ(7.5, "F.CrtYd", 0.05, 47, 100), circ(5.5, "F.SilkS", 0.2, -2, 54), circ(6, "F.CrtYd", 0.05, -2, 54)], "COC_M6_M6_M5")
for p_, n_ in (("1", "DCF_P"), ("2", "DCF_N"), ("3", "OUT_P")): par("X2", p_, n_)
par("K3", "1", "DCF_P"); par("K3", "2", "OUT_P"); par("K4", "1", "DCF_N")
fp("K5", VALS["K5"], 424, 96, [("1", 0, 0, 3.0, 1.5, net("K5", "1")), ("2", 0, 20, 3.0, 1.5, net("K5", "2")), ("A1", 25, 5, 2.0, 1.0, net("K5", "A1") + "_K5"), ("A2", 25, 15, 2.0, 1.0, net("K5", "A2"))], body(-7, -5, 30, 25), "RELAY_HV_GIUCHO")
for p in ("1", "2", "A2"): par("K5", p, net("K5", p))
track([(424, 74), (424, 96)], 10, "DCF_P", ALL); track([(424, 86), (400, 96)], 10, "DCF_P", ALL)
fp("X4", VALS["X4"], 424, 134, [("1", 0, 0, 3.0, 1.5, net("R32", "1")), ("2", 0, 16, 3.0, 1.5, net("R32", "2"))], body(-5, -4, 5, 20), "DAU_DAY_2P_P16")
par("X4", "1", net("R32", "1")); par("X4", "2", net("R32", "2"))
track([(424, 116), (424, 134)], 2.0, "PRE_DC", ("F.Cu", "B.Cu"))
track([(424, 150), (398, 150)], 2.0, "OUT_P", ("F.Cu", "B.Cu"))
track([(424, 178), (447, 178), (447, 196)], 10, "DCF_N", ALL)
par("X5", "2", net("K5", "A2")); fp("X5", VALS["X5"], 449, 130, [("1", 0, 0, 2.0, 1.0, net("K5", "A1") + "_K5"), ("2", 0, 4, 2.0, 1.0, net("K5", "A2"))], body(-2.5, -2.5, 2.5, 6.5), "HEADER_2P_P4")
track([(449, 101), (454, 101), (454, 130), (449, 130)], 0.6, net("K5", "A1") + "_K5"); track([(449, 111), (446, 114), (446, 134), (449, 134)], 0.6, net("K5", "A2"))

# ------------------------------------------------------------------ 5) nhanh xa tu (ben trai)
fp("X3", VALS["X3"], 57, 30, [("1", 0, 0, 3.0, 1.5, net("R31", "1")), ("2", -24, 0, 3.0, 1.5, net("R31", "2"))], body(-28, -4, 4, 4), "DAU_DAY_2P_P24")
par("X3", "1", net("R31", "1")); par("X3", "2", net("R31", "2"))
fp("K6", VALS["K6"], 33, 54, [("1", 0, 0, 3.0, 1.5, net("K6", "1")), ("2", 24, 0, 3.0, 1.5, net("K6", "2")), ("A1", -25, -5, 2.0, 1.0, net("K6", "A1") + "_K6"), ("A2", -25, 5, 2.0, 1.0, net("K6", "A2"))], body(-30, -9, 28, 9), "RELAY_HV_GIUCHO")
for p in ("1", "2", "A2"): par("K6", p, net("K6", p))
track([(33, 30), (33, 54)], 2.0, "DIS_R", ("F.Cu", "B.Cu"))
par("X6", "2", net("K6", "A2")); fp("X6", VALS["X6"], 10, 72, [("1", 0, 0, 2.0, 1.0, net("K6", "A1") + "_K6"), ("2", 0, 4, 2.0, 1.0, net("K6", "A2"))], body(-2.5, -2.5, 2.5, 6.5), "HEADER_2P_P4")
track([(8, 49), (5, 49), (5, 72), (10, 72)], 0.6, net("K6", "A1") + "_K6"); track([(8, 59), (14, 62), (14, 76), (10, 76)], 0.6, net("K6", "A2"))

# ------------------------------------------------------------------ 5b) giac sang bo S (do ap bus) va 3 hang chan cam bo driver cong
# X7: 3 dau day cao ap DCP / NP / DCN, moi dau noi vao mat phang cua no bang 1 doan day tren dung lop cua mat phang do.
x7 = {SCH["X7"][p_]: p_ for p_ in SCH["X7"]}; X7Y = dict(DCP=110, NP=130, DCN=150)
fp("X7", VALS["X7"], 30, 130, [(x7[n_], 0, X7Y[n_] - 130, 3.0, 1.5, n_) for n_ in ("DCP", "NP", "DCN")], body(-5, -25, 5, 25), "DAU_DAY_CAO_AP_3P_P20")
for n_, L_ in (("DCP", "In1.Cu"), ("NP", "F.Cu"), ("DCN", "In2.Cu")): track([(30, X7Y[n_]), (58, X7Y[n_])], 1.5, n_, (L_,)); par("X7", x7[n_], n_)
# X8..X10: hang 9 chan khop voi o cam canh duoi bo driver G-A/B/C (bo driver dung thang, song song canh trai mo-dun).
# Chan 1..8 noi thang sang 8 chan G/E phu cua mo-dun; chan emitter lay tu chan Kelvin (KE2x / KE4x) chu khong lay tu thanh cai luc. Chan 9 = DCP cho mach DESAT cua van tren cung.
GOFF = [18, 22, 45, 49, 72, 76, 99, 103]; GY0 = MODY - (GOFF[0] + GOFF[-1]) / 2.0          # canh giua hang chan G/E theo tam mo-dun -> chan DCP o y = GY0
for k, cx in enumerate(MODX):
    ph = "ABC"[k]; ref = "X%d" % (8 + k); hx = cx - 64; sw = "PH%s_SW" % ph
    auxn = ["G1" + ph, "E1" + ph, "G2" + ph, "KE2" + ph, "G3" + ph, "E3" + ph, "G4" + ph, "KE4" + ph]
    sch = [SCH[ref][str(i + 1)] for i in range(9)]
    assert sch == ["G1" + ph, "E1" + ph, "G2" + ph, sw, "G3" + ph, "E3" + ph, "G4" + ph, "DCN", "DCP"], (ref, sch)
    fp(ref, VALS[ref], hx, GY0, [(str(i + 1), 0, GOFF[i], 1.9, 1.0, auxn[i]) for i in range(8)] + [("9", 0, 0, 2.5, 1.3, "DCP")],
       [rect(-2.5, -3, 2.5, 106, "F.SilkS", 0.2), rect(-3, -3.5, 3, 106.5, "F.CrtYd", 0.05), rect(-4, -6, 4, 114, "Cmts.User", 0.15)], "HANG_CHAN_BO_DRIVER_9P")
    for i in range(8):
        yh, ya = GY0 + GOFF[i], MODY + AUXY[i]; up = yh < ya                               # di kieu bac thang, moi day 1 ranh doc rieng (hx+2 / hx+4) de 2 day cua 1 cap khong cat nhau
        xv = hx + (4 if (i % 2 == 0) == up else 2)
        track([(hx, yh), (xv, yh), (xv, ya), (cx - 58, ya)], 0.6, auxn[i])
        if i not in (3, 7): par(ref, str(i + 1), auxn[i])                                  # chan 4 va 8: Kelvin emitter, xem ghi chu trong p1-doi-chieu-net.txt
    par(ref, "9", "DCP")
    if hx < 54: track([(hx, GY0), (58, GY0)], 1.0, "DCP", ("In1.Cu",))                     # pha A: hang chan nam ngoai mat phang DC -> keo 1 doan tren lop In1
# ------------------------------------------------------------------ 6) lo bat, vien bo, ghi chu
for i, (x, y) in enumerate([(6, 6), (454, 6), (6, 379), (454, 379), (230, 8), (30, 200), (170, 379), (310, 379)]):
    fp("H%d" % (i + 1), "Lo bat M4 (tru cach dien)", x, y, [("", 0, 0, 4.5, 4.5, None, "np")], [circ(4.5, "Cmts.User", 0.15)], "LO_M4")
grect(0, 0, W, H, "Edge.Cuts", 0.2)
grect(8, 95, 50, 165, "Cmts.User"); gtext("X7: AP BUS SANG BO S", 10, 99, sz=1.8)
grect(34, 239, 446, 311, "Cmts.User"); gtext("TAN NHIET + 3 MO-DUN O MAT DUOI (bo bat vit len chan mo-dun)", 120, 316, sz=2.4)
gtext("GIAN TU DC-LINK: F.Cu = NP | In1 = DCP | In2 = DCN | B.Cu = NP (xep chong, dien cam vong nho)", 60, 15, sz=2.4)
gtext("RA DC", 380, 15, sz=2.4); gtext("XA TU", 12, 22, sz=2.4); gtext("RA CUON CAM L1 (AC)", 400, 372, sz=2.2)
gtext("Bo driver cong G-A/B/C dung thang, cam len hang 9 chan X8/X9/X10 ben trai moi mo-dun", 60, 322, sz=1.8)
gtext("RB AC/DC P1 - BO CONG SUAT + DC-LINK - BAN THIET KE NHAP 12/12/2026 - CHUA DUOC KY SU DTCS DUYET, KHONG DUA DI SAN XUAT", 20, 383.3, "F.SilkS", 1.6)

# ------------------------------------------------------------------ ghi file
LAYERS = '''(layers (0 "F.Cu" signal) (1 "In1.Cu" power) (2 "In2.Cu" power) (31 "B.Cu" signal)
 (36 "B.SilkS" user "B.Silkscreen") (37 "F.SilkS" user "F.Silkscreen") (38 "B.Mask" user) (39 "F.Mask" user)
 (40 "Dwgs.User" user "User.Drawings") (41 "Cmts.User" user "User.Comments") (44 "Edge.Cuts" user) (45 "Margin" user)
 (46 "B.CrtYd" user "B.Courtyard") (47 "F.CrtYd" user "F.Courtyard") (48 "B.Fab" user) (49 "F.Fab" user))'''
os.makedirs(OUT, exist_ok=True)
with open("%s/%s.kicad_pcb" % (OUT, NAME), "w", encoding="utf-8") as fo:
    fo.write('(kicad_pcb (version 20240108) (generator "rb_gen_pcb") (generator_version "8.0")\n(general (thickness 2.4))\n(paper "A2")\n%s\n(setup (pad_to_mask_clearance 0))\n' % LAYERS)
    for i, n in enumerate(nets): fo.write('(net %d "%s")\n' % (i, n))
    fo.write("\n".join(x for x in items if x)); fo.write("\n)\n")

classes = sorted({cls(n) for n in nets[1:]})
def nc(name, clr, tw): return dict(name=name, clearance=clr, track_width=tw, via_diameter=1.6, via_drill=0.8, bus_width=12, diff_pair_gap=0.25, diff_pair_via_gap=0.25, diff_pair_width=0.2,
                                   line_style=0, microvia_diameter=0.3, microvia_drill=0.1, pcb_color="rgba(0, 0, 0, 0.000)", schematic_color="rgba(0, 0, 0, 0.000)", wire_width=6)
pro = dict(board=dict(design_settings=dict(defaults={}, rules=dict(min_clearance=0.5, min_track_width=0.5, min_copper_edge_clearance=3.0, min_hole_clearance=0.5, min_hole_to_hole=0.5, min_through_hole_diameter=0.8),
                                           rule_severities=dict(lib_footprint_issues="ignore", lib_footprint_mismatch="ignore", silk_over_copper="ignore", silk_overlap="ignore", silk_edge_clearance="ignore",
                                                                text_height="ignore", text_thickness="ignore", missing_courtyard="ignore", solder_mask_bridge="ignore", unconnected_items="error", courtyards_overlap="error"))),
           meta=dict(filename=NAME + ".kicad_pro", version=3),
           net_settings=dict(classes=[nc("Default", 0.5, 0.6)] + [nc(c, 1.0, 1.0) for c in classes], meta=dict(version=4), net_colors=None, netclass_assignments=None,
                             netclass_patterns=[dict(netclass=cls(n), pattern=n) for n in nets[1:]]),
           pcbnew=dict(last_paths={}, page_layout_descr_file=""), schematic={}, sheets=[], text_variables={})
json.dump(pro, open("%s/%s.kicad_pro" % (OUT, NAME), "w", encoding="utf-8"), indent=1)
with open("%s/%s.kicad_dru" % (OUT, NAME), "w", encoding="utf-8") as fo:
    fo.write("(version 1)\n# Luat khoang cach theo cap dien ap - sinh tu dong boi tools/gen_pcb.py (gia tri thiet ke, can ky su doi chieu tieu chuan)\n")
    fo.write('(rule "lop trong: khac lop dien ap" (layer inner) (condition "A.NetClass != B.NetClass") (constraint clearance (min 2.0mm)))\n')
    for i, a in enumerate(classes):
        for b in classes[i + 1:]:
            d = pair_clear(a, b)
            cond = "(A.NetClass == '%s' && B.NetClass == '%s') || (A.NetClass == '%s' && B.NetClass == '%s')" % (a, b, b, a)
            fo.write('(rule "ngoai %s-%s" (layer outer) (condition "%s") (constraint clearance (min %smm)))\n' % (a, b, cond, f(d)))
            if d == LV_HV: fo.write('(rule "trong %s-%s" (layer inner) (condition "%s") (constraint clearance (min %smm)))\n' % (a, b, cond, f(d)))
with open(OUT + "/p1-vi-tri.csv", "w", encoding="utf-8-sig") as fo:
    fo.write("Ky hieu,Gia tri,Footprint giu cho,X [mm],Y [mm]\n")
    for r, v, k, x, y in place: fo.write('%s,"%s",%s,%s,%s\n' % (r, v, k, f(x), f(y)))
bad = [(r, p, n, pn(SCH.get(r, {}).get(p, "?"))) for r, p, n in parity if pn(SCH.get(r, {}).get(p, "?")) != n]
with open(OUT + "/p1-doi-chieu-net.txt", "w", encoding="utf-8") as fo:
    fo.write("Doi chieu %d chan tren bo P1 voi netlist schematic (rb-acdc.net): %d chan lech\n" % (len(parity), len(bad)))
    fo.write("Quy uoc ten: net tu dat 'Net-(X-PadN)' cua schematic -> 'N_X_N' tren PCB. Chan thu cap Hall (V+,V-,M) noi bang giac cam cua cam bien, khong nam tren bo.\n"
             "Net chi co tren PCB: KE2x/KE4x = chan emitter Kelvin cua mo-dun (cung net PHx_SW / DCN trong schematic, chi di len bo driver); +24V_SAFE_K5/_K6 = +24V_SAFE tai tung giac cuon ro-le (noi nhau qua bo day).\n")
    for b in bad: fo.write("LECH %s.%s: PCB=%s schematic=%s\n" % b)
    fo.write("\nLop dien ap cua tung net:\n" + "\n".join("%-12s %s" % (n, cls(n)) for n in nets[1:]))
print("P1: %d footprint, %d net, %d lop dien ap, doi chieu %d chan, lech %d" % (len(place), len(nets) - 1, len(classes), len(parity), len(bad)))
