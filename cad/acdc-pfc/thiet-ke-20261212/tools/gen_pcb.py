"""gen_pcb.py - sinh bo cong suat + DC-link (P1) dang KiCad PCB tu netlist cua schematic.
Chay tu thu muc thiet-ke-20261212:  <KiCad python> tools/gen_pcb.py
Sinh: 3-layout/rb-acdc-p1.kicad_pcb, .kicad_pro (lop net), .kicad_dru (luat khoang cach theo cap dien ap),
      3-layout/p1-vi-tri.csv (toa do linh kien), 3-layout/p1-doi-chieu-net.txt (doi chieu chan <-> netlist).
Footprint deu TU VE theo kich thuoc giu cho (placeholder); phai thay bang kich thuoc datasheet cua linh kien chon mua."""
import re, json, os, sys, math, subprocess
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import driver_d1 as D          # hinh hoc chung voi bo driver up ngang (phuong an D-1)
OUT = "3-layout"; NAME = "rb-acdc-p1"
W, H = 414.0, 400.0          # 13/12: thu hep tu 470 de vua khung rack 19 inch (anh Hoai chon phuong an C)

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
RANGE = dict(DCP=(440, 440), NP=(0, 0), DCN=(-440, -440), MU=(220, 220), ML=(-220, -220),
             DCPF=(440, 440), DCNF=(-440, -440), OUTP=(0, 440), DIS=(-440, 440), LV=None,
             INDU=(0, 440), INDM=(0, 0), INDL=(-440, 0))      # chuoi den bao bus: nua tren, LED (quanh NP), nua duoi                # bus 880 V (+-440 V)
for ph in "ABC":
    RANGE["TM" + ph] = (-440, 440); RANGE["SW" + ph] = (-440, 440); RANGE["AC" + ph] = (-440, 440); RANGE["E1" + ph] = (0, 440); RANGE["E3" + ph] = (-440, 0)
def cls(n):
    if n in ("DCP", "NP", "DCN"): return n
    m = re.match(r'PH([ABC])_SW$', n)
    if m: return "SW" + m.group(1)
    if n.startswith("+24V_SAFE") or n.startswith("COIL_"): return "LV"
    if n.startswith("IND_"): return {"P": "INDU", "N": "INDL"}.get(n[4], "INDM")
    m = re.match(r'DS1([ABC])$', n)
    if m: return "E1" + m.group(1)                # anode diode DESAT kenh 1: thuoc dao E1 cua bo driver
    m = re.match(r'MX1([1245])([ABC])$', n)
    if m: return ("E1" if m.group(1) in "14" else "E3") + m.group(2)     # TM11 = emitter T11, TM14 = nut kep tren (NP..DC+); TM12 = emitter T14, TM15 = nut kep duoi (DC-..NP)
    m = re.match(r'TM([ABC])[12]$', n)
    if m: return "TM" + m.group(1)                # NTC trong mo-dun: chua ro cap cach dien -> coi nhu cao ap
    m = re.match(r'(KE|[GE])([1-4])([ABC])$', n)
    if m:
        k, ph = m.group(2), m.group(3)
        return {"1": "E1" + ph, "2": "SW" + ph, "3": "E3" + ph, "4": "DCN"}[k]
    m = re.match(r'N_C(\d+)_2$', n)
    if m: return "MU" if SCH["C" + m.group(1)]["1"] == "DCP" else "ML"
    m = re.match(r'AC_([ABC])$', n)
    if m: return "AC" + m.group(1)
    return {"N_F4_2": "DCPF", "DCF_P": "DCPF", "DCF_N": "DCNF", "OUT_P": "OUTP", "PRE_DC": "OUTP", "DIS_R": "DIS"}.get(n, "LV")
def creep(v):                   # khoang cach be mat (mm) - gia tri THIET KE, PD2, vat lieu nhom I (phip CTI >= 600): 630 V -> 3,2; 1000 V -> 5,0. CHUA DOI CHIEU ban tieu chuan.
    return 1.0 if v <= 60 else 3.2 if v <= 630 else 5.0          # ly do: chan mo-dun Vincotech chi cach nhau 7,7 mm (nua bus) va 10 mm (ca bus) -> phip thuong (nhom IIIa: 6,3 / 12,5 mm) khong dat duoc
LV_HV = 14.0                    # mach dieu khien (SELV) <-> mach luc: cach dien tang cuong
def pair_clear(a, b):
    if a == b: return None
    if a == "LV" or b == "LV": return LV_HV
    if {a[:2], b[:2]} == {"SW", "AC"} and a[2] == b[2]: return 3.2      # hai dau cam bien Hall cung pha
    if {a[:2], b[:2]} in ({"E1", "SW"}, {"E3", "SW"}) and a[2] == b[2]: return 3.2   # ap dat len van trong Q2 / Q3 bi diode kep o nua bus (550 V), khong phai ca bus - cung quy uoc voi bo driver G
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
        if len(p) > 6 and p[6] == 'smd':
            s.append('(pad "%s" smd rect (at %s %s) (size %s %s) (layers "F.Cu" "F.Paste" "F.Mask")%s)' % (num, f(dx), f(dy), f(d), f(dr), ' (net %d "%s")' % (nid(n), n) if n else ""))
        elif len(p) > 6:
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
def redcube(num, dx, dy, net):      # Wurth REDCUBE press-fit 7461097 (M6) / 7461147 (M5): 16 chan ep, luoi 4 x 4 buoc 2,54 (khung 7,62), khoan 1,6 (hoan thien 1,475)
    return [(num, dx + (i % 4 - 1.5) * 2.54, dy + (i // 4 - 1.5) * 2.54, 2.2, 1.6, net) for i in range(16)]
ALL = ("F.Cu", "In1.Cu", "In2.Cu", "B.Cu")

# ------------------------------------------------------------------ 1) gian tu dien phan + dien tro can bang
COLX = [80 + 46 * i for i in range(6)]; ROWY = [45, 85, 125, 165]
# 13/12 (D-1/T-1): 24 dien tro can bang DOI RA dai mep sau bo (y 3..17), ngoai ham gio cua gian tu (ham phu y 20..193) -> khong toa nhiet vao tu.
# Moi cot 4 dien tro quanh khe xg = x + 23: hang A (y 6) va hang B (y 14); cot le dat doi guong de chan ngoai cua hai cot ke nhau cung net.
RYA, RYB = 6.0, 14.0
for i, x in enumerate(COLX):
    xg = x + 23; sg = 1 if i % 2 == 0 else -1
    for j, y in enumerate(ROWY):
        c = "C%d" % (19 + 4 * i + j); r = "R%d" % (7 + 4 * i + j)
        n1, n2 = net(c, "1"), net(c, "2")
        fp(c, VALS[c], x, y, [("1", 0, -5, 4.0, 2.0, n1), ("2", 0, 5, 4.0, 2.0, n2)], [circ(17.5, "F.SilkS", 0.2), circ(17.5, "F.Fab", 0.1), circ(18.0, "F.CrtYd", 0.05)], "CAP_D35_P10")
        par(c, "1", n1); par(c, "2", n2)
        rn = {net(r, "1"): "1", net(r, "2"): "2"}
        assert set(rn) == {n1, n2}, (c, r)
        mid, rail = (n2, n1) if j % 2 == 0 else (n1, n2)
        assert rail == ("DCP", "NP", "NP", "DCN")[j], (c, rail)
        side = sg * (-1 if j < 2 else 1); xm, xo = xg + side * 3.0, xg + side * 20.5; ry = RYA if j in (0, 3) else RYB; xc = (xm + xo) / 2
        fp(r, VALS[r], xc, ry, [(rn[mid], xm - xc, 0, 2.6, 1.1, mid), (rn[rail], xo - xc, 0, 2.6, 1.1, rail)], body(-7.5, -2.5, 7.5, 2.5), "R_AXIAL_3W_P17.5")
        par(r, rn[n1], n1); par(r, rn[n2], n2)
    for j in (0, 2):                                   # net diem giua cua moi chuoi 2 tu noi tiep
        m = net("C%d" % (19 + 4 * i + j), "2"); y = ROWY[j]
        track([(x, y + 5), (x, y + 35)], 5.0, m, ("F.Cu", "B.Cu"))
        xm = xg + sg * (-1 if j == 0 else 1) * 3.0; ys = y + (20 if j == 0 else 10)
        track([(xm, RYA), (xm, ys), (x, ys)], 1.0, m, ("B.Cu",) if j == 0 else ("F.Cu",))      # diem giua nua tren di lop duoi, nua duoi di lop tren -> khong cat nhau

# ------------------------------------------------------------------ 2) mo-dun NPC Vincotech flow2 (chan that) + tu film + coc AC
# Bang chan datasheet 30-FT12NIA200H7-LG00F18 trang 33 (X, Y [mm], nhin tu phia chan = phia PCB). Dat quay 180 do: hang DC (Y=0) huong ve gian tu, hang Ph (Y=36,9) huong ve coc AC.
PINS = [(1,70.9,3,"DC+1"),(2,70.9,0,"DC+1"),(3,68.4,0,"DC+1"),(4,65.9,0,"DC+1"),(5,58.2,0,"GND1"),(6,55.7,0,"GND1"),(7,53.2,0,"GND1"),(8,50.7,0,"GND1"),(9,43,0,"DC-1"),(10,40.5,0,"DC-1"),(11,38,0,"DC-1"),(12,38,3,"DC-1"),
        (13,32.9,3,"DC-2"),(14,32.9,0,"DC-2"),(15,30.4,0,"DC-2"),(16,27.9,0,"DC-2"),(17,20.35,0,"GND2"),(18,17.85,0,"GND2"),(19,15.35,0,"GND2"),(20,12.85,0,"GND2"),(21,5,0,"DC+2"),(22,2.5,0,"DC+2"),(23,0,0,"DC+2"),(24,0,3,"DC+2"),
        (25,0,16.35,"TM14"),(26,4.6,36.9,"Ph2"),(27,7.1,36.9,"Ph2"),(28,9.6,36.9,"Ph2"),(29,12.1,36.9,"Ph2"),(30,29.9,36.9,"G12"),(31,33,36.8,"S12"),(32,43,36.9,"Ph1"),(33,45.5,36.9,"Ph1"),(34,48,36.9,"Ph1"),(35,50.5,36.9,"Ph1"),
        (36,64.1,36.9,"Therm1"),(37,70.9,36.9,"Therm2"),(38,61.65,25.05,"G11"),(39,60.65,22.05,"S11"),(40,54.35,14.6,"TM11"),(41,46.2,30.9,"S13"),(42,47.2,33.9,"G13"),(43,44.15,17.7,"TM15"),(44,29.2,13.3,"TM12"),(45,18.95,13.7,"S14"),(46,15.95,13.7,"G14")]
assert len(PINS) == 46
MODX = [85, 207, 329]; MODY = 275                                  # buoc mo-dun 122 mm; bo driver 116 mm up ngang ngay tren tung mo-dun (D-1)
STUDY = 380; PLY = MODY - 12.5                                      # canh duoi cua mat phang DC
def keepout(cx, cy, r):
    pts = " ".join("(xy %s %s)" % (f(cx + r * math.cos(a * math.pi / 8)), f(cy + r * math.sin(a * math.pi / 8))) for a in range(16))
    items.append('(zone (net 0) (net_name "") (layers "F.Cu" "In1.Cu" "In2.Cu" "B.Cu") (hatch edge 0.5) (connect_pads (clearance 0)) (min_thickness 0.25) (filled_areas_thickness no) '
                 '(keepout (tracks not_allowed) (vias not_allowed) (pads allowed) (copperpour not_allowed) (footprints allowed)) (fill (thermal_gap 0.5) (thermal_bridge_width 0.5)) (polygon (pts %s)))' % pts)
GW = 0.5
for k, cx in enumerate(MODX):
    ph = "ABC"[k]; q = 1 + 4 * k; sw = "PH%s_SW" % ph
    fn = {"DC+1": "DCP", "DC+2": "DCP", "GND1": "NP", "GND2": "NP", "DC-1": "DCN", "DC-2": "DCN", "Ph1": sw, "Ph2": sw,
          "G11": "G1" + ph, "S11": "E1" + ph, "G13": "G2" + ph, "S13": "KE2" + ph, "G14": "G3" + ph, "S14": "E3" + ph, "G12": "G4" + ph, "S12": "KE4" + ph, "Therm1": "TM%s1" % ph, "Therm2": "TM%s2" % ph,
          "TM11": "MX11" + ph, "TM14": "MX14" + ph, "TM12": "MX12" + ph, "TM15": "MX15" + ph}     # chan do noi bo cua mo-dun (datasheet trang 34): de ho, nhung gan net de DRC kiem khoang cach
    pads = []
    for num, X, Y, fnm in PINS:
        big = fnm[:2] in ("DC", "GN", "Ph")
        pads.append((str(num), 35.45 - X, Y - 18.45, 2.4 if big else 2.2, 1.45, fn.get(fnm)))
    pads += [("", sx * 46.5, 0, 12, 12, None, "np") for sx in (-1, 1)]                  # thap bat vit tan nhiet nho len qua bo: lo thong 12 mm
    pads += [("", sx * 41, sy * 19.5, 2.7, 2.7, None, "np") for sx in (-1, 1) for sy in (-1, 1)]   # 4 tru bat bo cua mo-dun (lo trong tru 2,2)
    g = [rect(-53.6, -23.5, 53.6, 23.5, "Dwgs.User", 0.2), rect(-53.6, -23.5, 53.6, 23.5, "F.Fab", 0.1), rect(-38, -22.3, 38, 22.3, "Cmts.User", 0.15)]
    fp("M%d" % (k + 1), "Vincotech 30-FT12NIA200H7-LG00F18 (Q%d-Q%d, D%d-D%d) - o MAT DUOI" % (q, q + 3, 2 * k + 1, 2 * k + 2), cx, MODY, pads, g, "VINCOTECH_FLOW2_4T13_46P")
    for sx in (-1, 1):
        for sy in (-1, 1): keepout(cx + sx * 41, MODY + sy * 19.5, 3.5)
    for (r_, p_, n_) in [("Q%d" % q, "C", "DCP"), ("Q%d" % q, "E", "E1" + ph), ("Q%d" % q, "G", "G1" + ph), ("Q%d" % (q + 1), "C", "E1" + ph), ("Q%d" % (q + 1), "G", "G2" + ph), ("Q%d" % (q + 1), "E", sw),
                         ("Q%d" % (q + 2), "C", sw), ("Q%d" % (q + 2), "G", "G3" + ph), ("Q%d" % (q + 2), "E", "E3" + ph), ("Q%d" % (q + 3), "C", "E3" + ph), ("Q%d" % (q + 3), "G", "G4" + ph), ("Q%d" % (q + 3), "E", "DCN"),
                         ("D%d" % (2 * k + 1), "1", "NP"), ("D%d" % (2 * k + 1), "2", "E1" + ph), ("D%d" % (2 * k + 2), "1", "E3" + ph), ("D%d" % (2 * k + 2), "2", "NP")]: par(r_, p_, n_)
    ca, cb = "C%d" % (13 + 2 * k), "C%d" % (14 + 2 * k)                     # tu film sat chan DC cua mo-dun
    for c, x0 in ((ca, cx - 23), (cb, cx + 23)):     # TDK B32656A0225K (datasheet B3265*A/G/J/T 6/26): than 30 x 45 x 42, 2 chan cach 37,5 +-0,4, day chan 1,0 -> lo 1,3
        order = ["DCP", "NP", "DCN"]; pp = sorted(SCH[c].items(), key=lambda kv: order.index(kv[1]))
        fp(c, VALS[c], x0, 216, [(pp[0][0], -18.75, 0, 3.2, 1.3, pp[0][1]), (pp[1][0], 18.75, 0, 3.2, 1.3, pp[1][1])], body(-21, -15, 21, 15), "CAP_FILM_B32656_P37.5")
        par(c, pp[0][0], pp[0][1]); par(c, pp[1][0], pp[1][1])
    # --- D-1: cum chan cam bo-bo cua bo driver UP NGANG, dat sat tung cap chan cong (2 chan / cuc). Vi tri chan = tools/driver_d1.py (dung chung voi gen_pcb_g.py)
    ref = "X%d" % (8 + k)
    auxn = ["G1" + ph, "E1" + ph, "G2" + ph, "KE2" + ph, "G3" + ph, "E3" + ph, "G4" + ph, "KE4" + ph, "DS1" + ph]
    sch = [SCH[ref][str(i + 1)] for i in range(9)]
    assert sch == ["G1" + ph, "E1" + ph, "G2" + ph, sw, "G3" + ph, "E3" + ph, "G4" + ph, "DCN", "DS1" + ph], (ref, sch)
    fp(ref, VALS[ref], cx, MODY, [(str(n), u, v, D.PAD, D.DRILL, auxn[n - 1]) for n in sorted(D.PINS) for (u, v) in D.PINS[n]],
       [rect(D.U0, D.V0, D.U0 + D.W, D.V0 + D.H, "Cmts.User", 0.15)], "CUM_CHAN_CAM_BO_BO_9_CUC_D1")
    for i in range(9):
        if i not in (3, 7): par(ref, str(i + 1), auxn[i])
    A = lambda dx, dy: (cx + dx, MODY + dy); IN = ("In1.Cu",)
    # Moi kenh: day CONG tren F.Cu, day PHAT (Kelvin) tren In1 ngay duoi / sat ben -> vong cong nho. Dai <= 9 mm, rieng kenh 4 dai 42 mm (chong khit 2 lop, rong 2 mm)
    track([A(-26.2, 6.6), A(-30.5, 6.37), A(-33.04, 6.37)], 1.2, "G1" + ph)
    track([A(-25.2, 3.6), A(-30.5, 3.83), A(-33.04, 3.83)], 1.2, "E1" + ph, IN)
    track([A(-11.75, 15.45), A(-14.27, 13.0), A(-14.27, 7.27), A(-11.73, 7.27)], 1.2, "G2" + ph)
    track([A(-10.75, 12.45), A(-9.6, 11.3), A(-9.6, 5.6), A(-10.47, 4.73), A(-14.27, 4.73)], 0.8, "KE2" + ph, IN)
    track([A(19.5, -4.75), A(19.5, 1.5), A(19.74, 2.0), A(19.74, 4.54)], 1.2, "G3" + ph)
    track([A(16.5, -4.75), A(16.5, 1.3), A(17.2, 2.0), A(17.2, 4.54)], 1.2, "E3" + ph, IN)
    track([A(5.55, 18.45), A(5.55, 10.2)], 1.2, "G4" + ph); track([A(5.55, 10.2), A(36, 10.2)], 2.0, "G4" + ph); track([A(36, 10.2), A(38.0, 10.2), A(39.73, 8.93), A(42.27, 8.93)], 1.0, "G4" + ph)
    track([A(2.45, 18.35), A(2.45, 10.2)], 1.2, "KE4" + ph, IN); track([A(2.45, 10.2), A(36, 10.2)], 2.0, "KE4" + ph, IN); track([A(36, 10.2), A(38.0, 10.2), A(39.73, 11.47), A(42.27, 11.47)], 1.0, "KE4" + ph, IN)
    # diode DESAT kenh 1 (2 diode 1 kV noi tiep) nam tren P1: catot vao mat phang DCP sat chan DC+1, anot ra cuc 9 cua cum chan cam
    dr = [r_ for r_ in SCH if r_[0] == "D" and SCH[r_].get("1") == "DS1" + ph]; assert len(dr) == 1 and SCH[dr[0]]["2"] == "DCP", dr
    fp(dr[0], VALS[dr[0]], cx - 39.2, MODY - 9.5, [("2", 0, -5.1, 2.0, 1.88, "DCP", "smd"), ("M", 0, 0, 2.0, 5.28, None, "smd"), ("1", 0, 5.1, 2.0, 1.88, "DS1" + ph, "smd")], body(-1.4, -6.4, 1.4, 6.4, cy=False) + [rect(-1.65, -6.65, 1.65, 6.65, "F.CrtYd", 0.05)], "D_2xSMA_NOI_TIEP")   # 2 x BYG23T (SMA) noi tiep, pad theo datasheet Vishay
    par(dr[0], "1", "DS1" + ph); par(dr[0], "2", "DCP"); track([A(-39.2, -4.4), A(-39.2, 2.8), A(-38, 4.0)], 0.8, "DS1" + ph); track([A(-39.2, -14.6), A(-38.35, -15.45), A(-35.45, -15.45)], 0.8, "DCP")
    # NTC trong mo-dun: dua ra giac rieng XT (chi co tren PCB). Datasheet KHONG ghi cap cach dien cua NTC -> coi nhu cao ap, KHONG noi thang ve bo C
    fp("XT%d" % (k + 1), "NTC trong mo-dun pha %s - DU PHONG, coi nhu CAO AP" % ph, cx - 32.06, MODY + 72, [("1", 2.54, 0, 1.9, 1.0, "TM%s1" % ph), ("2", -2.54, 0, 1.9, 1.0, "TM%s2" % ph)], body(-6, -3, 6, 3), "DAU_DAY_2P_P5.08")
    track([A(-28.65, 18.45), A(-28.65, 60), A(-29.52, 61), A(-29.52, 72)], 0.5, "TM%s1" % ph); track([A(-35.45, 18.45), A(-35.45, 60), A(-34.6, 61), A(-34.6, 72)], 0.5, "TM%s2" % ph)
    # 4 tru nhua M3 cao 11 mm do bo driver
    for hi, (u, v, rk) in enumerate(D.HOLES):
        fp("HG%s%d" % (ph, hi + 1), "Lo tru nhua M3 x 11 do bo driver", cx + u, MODY + v, [("", 0, 0, 3.2, 3.2, None, "np")], [circ(3.2, "Cmts.User", 0.15)], "LO_M3"); keepout(cx + u, MODY + v, rk)
    # thanh pha: noi Ph1 + Ph2 va di xuong coc AC, 4 lop (KiCad tu khoet quanh day cong va chan khac the)
    for L in ALL: zone(sw, L, [(cx - 16.4, MODY + 16.9), (cx + 32.4, MODY + 16.9), (cx + 32.4, MODY + 26), (cx + 52, MODY + 30), (cx + 52, STUDY + 10), (cx - 16.4, STUDY + 10)])
    par("X1", str(k + 1), sw); assert SCH["X1"][str(k + 1)] == sw
fp("X1", VALS["X1"], MODX[1] + 8, STUDY, [q for k in range(3) for q in redcube(str(k + 1), MODX[k] - MODX[1], 0, "PH%s_SW" % "ABC"[k])],
   [g for k in range(3) for g in (circ(8, "F.SilkS", 0.2, MODX[k] - MODX[1]), circ(8.5, "F.CrtYd", 0.05, MODX[k] - MODX[1]))], "WE_7461097_M6_X3")

# ------------------------------------------------------------------ 3) mat phang DC xep chong (NP ngoai, DCP/DCN trong)
PL = [(44, 20), (74, 20), (74, 3.5), (358, 3.5), (358, 22), (345, 22), (345, 100), (400, 100), (400, PLY), (44, PLY)]     # dai y 3,5..20: cho chan dien tro can bang vao thang mat phang
zone("NP", "F.Cu", PL); zone("DCP", "In1.Cu", PL); zone("DCN", "In2.Cu", PL); zone("NP", "B.Cu", PL)

# ------------------------------------------------------------------ 4) coc DC ra khung (cau chi F4/F5, cam bien Hall, contactor deu nam tren khung)
x2 = SCH["X2"]; assert (x2["1"], x2["2"], x2["3"]) == ("DCP", "DCN", "OUT_P"), x2
fp("X2", VALS["X2"], 375, 130, redcube("1", 0, 0, "DCP") + redcube("2", 0, 45, "DCN") + redcube("3", 15, -80, "OUT_P"),
   [circ(7, "F.SilkS", 0.2), circ(7.5, "F.CrtYd", 0.05), circ(7, "F.SilkS", 0.2, 0, 45), circ(7.5, "F.CrtYd", 0.05, 0, 45), circ(5.5, "F.SilkS", 0.2, 15, -80), circ(6, "F.CrtYd", 0.05, 15, -80)], "WE_7461097_X2_7461147")
for p_, n_ in (("1", "DCP"), ("2", "DCN"), ("3", "OUT_P")): par("X2", p_, n_)
for L in ALL: zone("OUT_P", L, [(390 - 5.5, 50 - 5.5), (390 + 5.5, 50 - 5.5), (390 + 5.5, 50 + 5.5), (390 - 5.5, 50 + 5.5)])      # noi 16 chan ep cua coc OUT_P

# ------------------------------------------------------------------ 5) dau day dien tro xa (K6 va dien tro nam tren khung)
x3 = SCH["X3"]; assert (x3["1"], x3["2"]) == ("DCP", "DIS_R"), x3
fp("X3", VALS["X3"], 57, 30, [("1", 0, 0, 3.0, 1.5, "DCP"), ("2", -24, 0, 3.0, 1.5, "DIS_R")], body(-28, -4, 4, 4), "DAU_DAY_2P_P24")
par("X3", "1", "DCP"); par("X3", "2", "DIS_R")

# ------------------------------------------------------------------ 5b) giac sang bo S (do ap bus)
x7 = {SCH["X7"][p_]: p_ for p_ in SCH["X7"]}; X7Y = dict(DCP=110, NP=130, DCN=150)
fp("X7", VALS["X7"], 30, 130, [(x7[n_], 0, X7Y[n_] - 130, 3.0, 1.5, n_) for n_ in ("DCP", "NP", "DCN")], body(-5, -25, 5, 25), "DAU_DAY_CAO_AP_3P_P20")
for n_, L_ in (("DCP", "In1.Cu"), ("NP", "F.Cu"), ("DCN", "In2.Cu")): track([(30, X7Y[n_]), (58, X7Y[n_])], 1.5, n_, (L_,)); par("X7", x7[n_], n_)
# ------------------------------------------------------------------ 5c) den bao "bus con dien" (yeu cau 15 phuong an A): 6 x 120 k 2512 + LED + zener, noi thang vao chan X7 (khong qua cau chi)
IX = 13.0; IY = dict(RL1=104, RL2=113, RL3=122, RL4=139, RL5=148, RL6=157)
for r_, y_ in IY.items():
    fp(r_, VALS[r_], IX, y_, [("1", 0, -3.1, 3.2, 1.6, net(r_, "1"), "smd"), ("2", 0, 3.1, 3.2, 1.6, net(r_, "2"), "smd")], body(-1.7, -3.3, 1.7, 3.3), "R_2512")
    par(r_, "1", net(r_, "1")); par(r_, "2", net(r_, "2"))
assert (net("RL1", "1"), net("RL6", "2"), net("DL1", "1"), net("DL1", "2"), net("DZ1", "2"), net("DZ1", "1")) == ("DCP", "DCN", "IND_A", "IND_K", "IND_A", "IND_K")
fp("DL1", VALS["DL1"], IX, 130.5, [("1", 0, -1.0, 1.3, 1.0, "IND_A", "smd"), ("2", 0, 1.0, 1.3, 1.0, "IND_K", "smd")], body(-0.7, -1.0, 0.7, 1.0), "LED_0805")
fp("DZ1", VALS["DZ1"], IX - 6.5, 130.5, [("2", 0, -1.65, 1.2, 0.9, "IND_A", "smd"), ("1", 0, 1.65, 1.2, 0.9, "IND_K", "smd")], body(-0.8, -1.4, 0.8, 1.4), "D_SOD123")
for r_ in ("DL1", "DZ1"): par(r_, "1", "IND_K" if r_ == "DZ1" else "IND_A"); par(r_, "2", "IND_A" if r_ == "DZ1" else "IND_K")
track([(30, 110), (24, 104), (24, 100.9), (IX, 100.9)], 0.8, "DCP"); track([(30, 150), (24, 156), (24, 160.1), (IX, 160.1)], 0.8, "DCN")
for a_, b_ in (("RL1", "RL2"), ("RL2", "RL3"), ("RL4", "RL5"), ("RL5", "RL6")): track([(IX, IY[a_] + 3.1), (IX, IY[b_] - 3.1)], 0.6, net(a_, "2"))
track([(IX, 125.1), (IX, 129.5)], 0.6, "IND_A"); track([(IX, 127.5), (IX - 6.5, 127.5), (IX - 6.5, 128.85)], 0.6, "IND_A")
track([(IX, 131.5), (IX, 135.9)], 0.6, "IND_K"); track([(IX, 133.5), (IX - 6.5, 133.5), (IX - 6.5, 132.15)], 0.6, "IND_K")
BO = []         # con trong netlist cua bo P1 nhung KHONG dat: chi la diem noi day cua K5/K6/mach nap nay da chuyen ra khung -> can bo khoi schematic o lan sua sau

# ------------------------------------------------------------------ 6) lo bat, vien bo, ghi chu
HS = [(103, 150), (195, 150), (287, 150), (38, 70), (352, 60)]       # lo do them: 3 lo giua gian tu (chong rung / tru do noc ham gio) + 2 lo cho vach ham
for (x, y) in HS[:3]: keepout(x, y, 3.5)
for i, (x, y) in enumerate([(6, 6), (W - 6, 6), (6, H - 6), (W - 6, H - 6), (66, 10), (372, 10), (30, 200), (160, H - 6), (285, H - 6)] + HS):
    fp("H%d" % (i + 1), "Lo bat M4 (tru cach dien)", x, y, [("", 0, 0, 4.5, 4.5, None, "np")], [circ(4.5, "Cmts.User", 0.15)], "LO_M4")
grect(0, 0, W, H, "Edge.Cuts", 0.2)
grect(8, 95, 50, 165, "Cmts.User"); gtext("X7: AP BUS SANG BO S", 10, 99, sz=1.8)
grect(24, 245, W - 24, 305, "Cmts.User"); gtext("TAN NHIET + 3 MO-DUN O MAT DUOI (bo han len chan mo-dun, day bo cach mat tan nhiet 12 mm)", 60, 242, sz=1.8)
gtext("GIAN TU DC-LINK: F.Cu = NP | In1 = DCP | In2 = DCN | B.Cu = NP (xep chong, dien cam vong nho)", 60, 15, sz=2.4)
gtext("RA DC (ra cau chi tren khung)", 350, 95, sz=1.8); gtext("XA TU", 12, 22, sz=2.4); gtext("RA BO RO-LE AC / CUON CAM", 180, H - 12, sz=2.2)
gtext("Bo driver G-A/B/C 116x99 UP NGANG tren tung mo-dun (khung net dut), cam bo-bo X8/X9/X10, cach P1 11 mm", 100, 345, sz=1.6)
gtext("24 DIEN TRO CAN BANG: ngoai ham gio gian tu", 150, 19, "F.SilkS", 1.2)
gtext("PHIP CTI >= 600 (nhom vat lieu I), DONG 105 um x 4 LOP, DAY 2,4 mm", 30, H - 4.5, "F.SilkS", 1.5)
gtext("RB AC/DC P1 - BO CONG SUAT + DC-LINK - BAN NHAP 13/12/2026 - CHUA DUOC KY SU DTCS DUYET, KHONG DUA DI SAN XUAT", 30, H - 1.8, "F.SilkS", 1.2)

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
           net_settings=dict(classes=[nc("Default", 0.5, 0.5)] + [nc(c, 0.5, 0.5) for c in classes], meta=dict(version=4), net_colors=None, netclass_assignments=None,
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

# ------------------------------------------------------------------ DRC (do lai vung dong theo luat .kicad_dru) + anh
KICAD = os.path.join(os.environ["LOCALAPPDATA"], "Programs", "KiCad", "10.0", "bin", "kicad-cli.exe")
pcb = "%s/%s.kicad_pcb" % (OUT, NAME); rpt = "%s/%s-drc.rpt" % (OUT, NAME)
subprocess.run([KICAD, "pcb", "drc", "--severity-all", "--refill-zones", "--save-board", "-o", rpt, pcb], capture_output=True, text=True)
tt = open(rpt, encoding="utf-8").read(); kinds = {}
for k_ in re.findall(r'^\[(\w+)\]', tt, re.M): kinds[k_] = kinds.get(k_, 0) + 1
print("rb-acdc-p1: %s x %s mm | DRC %s vi pham, %s chan chua noi %s %s" % (f(W), f(H), re.search(r'Found (\d+) DRC violations', tt).group(1), re.search(r'Found (\d+) unconnected', tt).group(1), kinds or "", ("| khong dat: " + ", ".join(BO)) if BO else ""))
subprocess.run([KICAD, "pcb", "render", "--side", "top", "-w", "1800", "-h", str(int(1800 * H / W)), "--zoom", "0.95", "-o", "%s/%s-render.png" % (OUT, NAME), pcb], capture_output=True, text=True)
