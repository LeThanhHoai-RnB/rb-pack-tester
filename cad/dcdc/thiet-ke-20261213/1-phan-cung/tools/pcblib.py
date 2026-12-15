"""pcblib.py - thu vien sinh PCB KiCad cho cac bo nho (G, S, P2, C) tu netlist schematic + truong Bo/Nhom.
- Footprint deu la hinh GIU CHO tu ve (kich thuoc uoc luong, chan nam tren luoi 0.5 mm); phai thay bang footprint theo datasheet khi chot ma hang.
- Di day tu dong bang thuat toan lan song tren luoi 0.5 mm, 2 lop tin hieu (F.Cu, B.Cu), duong 0.3 mm, khe 0.2 mm, via 0.7/0.3.
- Cach dien cao ap dam bao bang VUNG: moi net chi duoc di trong hinh chu nhat cua dao cach ly cua no; khoang cach giua cac dao do hinh hoc cua vung quyet dinh,
  sau do KiCad DRC kiem lai bang luat khoang cach theo cap lop dien ap (.kicad_dru)."""
import re, csv, json, os, heapq, subprocess, sys
import numpy as np
G = 0.5; TW = 0.3; CLR = 0.2; VIA_D = 0.7; VIA_DR = 0.3; LANE = 4
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
JAVA = os.environ.get("RB_JAVA", "java")      # java khong nam tren PATH thi dat bien moi truong RB_JAVA = duong dan java.exe (khong ghi duong dan may vao repo)
FRJAR = os.path.join(ROOT, "tools", "freerouting", "freerouting-2.6.0.jar")          # tai tu github.com/freerouting/freerouting v2.6.0 (12/12/2026)
KICAD = os.path.join(os.environ.get("LOCALAPPDATA", ""), "Programs", "KiCad", "10.0", "bin", "kicad-cli.exe")
def f(v): return ("%.4f" % v).rstrip("0").rstrip(".")
def pn(n):
    m = re.match(r'Net-\(([^)]*)\)$', n)
    return ("N_" + re.sub(r'[^A-Za-z0-9]+', "_", m.group(1).replace("-Pad", "_"))).rstrip("_") if m else n

def load(board):
    """-> {ref: dict(part, val, cls, grp, idx, pins{pin: net})} cua mot bo."""
    t = open(ROOT + "/schematic/rb-dcdc.net", encoding="utf-8").read()
    info = {r["Ref"]: r for r in csv.DictReader(open(ROOT + "/schematic/bom-day-du.csv", encoding="utf-8-sig"))}
    part = dict(re.findall(r'\(comp\s*\(ref "([^"]+)"\).*?\(libsource\s*\(lib "[^"]*"\)\s*\(part "([^"]+)"\)', t, re.S))
    comps = {}
    for blk in re.split(r'\(net\s*\(code', t)[1:]:
        nm = pn(re.search(r'\(name "([^"]*)"\)', blk).group(1).lstrip("/"))
        for r, p in re.findall(r'\(node\s*\(ref "([^"]+)"\)\s*\(pin "([^"]+)"\)', blk):
            if info[r]["Bo"] != board: continue
            i = info[r]
            comps.setdefault(r, dict(part=part[r], val=i["Gia tri"], cls=i["Cap linh kien"], grp=i["Nhom"], idx=int(i["Stt"]), pins={}))["pins"][p] = nm
    return comps
def group(comps, g):
    return [r for r, c in sorted(comps.items(), key=lambda kv: kv[1]["idx"]) if c["grp"] == g]

# ------------------------------------------------------------------ footprint giu cho
def P(name, x, y, w, h, th=0): return dict(n=name, x=x, y=y, w=w, h=h, th=th)
def two(pins, half, w, h, th=0):
    a, b = sorted(pins); return [P(a, -half, 0, w, h, th), P(b, half, 0, w, h, th)]
def dual(left, right, row, pl=1.0, pr=None, w=1.6, h=0.55, th=0):
    pr = pr or pl; o = []
    for names, x, p in ((left, -row, pl), (right, row, pr)):
        for i, nm in enumerate(names):
            if nm: o.append(P(nm, x, (i - (len(names) - 1) / 2.0) * p, w, h, th))
    return o
def footprint(c):
    """-> (kieu, pads, (bw, bh)) theo ky hieu + cap linh kien."""
    part, cls, pins = c["part"], c["cls"], c["pins"]
    if part.startswith("CONN"):
        n = int(part[4:]); names = [str(i + 1) for i in range(n)]
        if "2x" in cls:
            nc = n // 2; sh = 1.25 if nc % 2 == 0 else 0
            # Wurth WR-BHD 612 0xx 228 21 (can gat dai): 2 hang buoc 2,54, lo 1,02; dai tong 16 cuc = 39,82 -> nc * 2,54 + 19,5. Be rong 10,8 la so lon nhat tren ban ve (chua gan duoc chieu)
            return "WR_BHD_2x%d_P2.54" % nc, [P(names[i], (i // 2 - (nc - 1) / 2.0) * 2.54, (i % 2) * 2.54 - 1.27, 1.7, 1.7, 1.0) for i in range(n)], (nc * 2.54 + 19.5, 10.8)
        m = re.search(r'buoc >= ([\d.]+)', cls)
        if m:      # Phoenix MKDS 5 HV/x-9,52 (1000 V o III/2): buoc 9,52, chan 0,9 vuong, lo 1,3, than sau 16. 2 cuc "buoc >= 12.5": vo 3 cuc, bo trong cuc giua -> 19,04
            wide = float(m.group(1)) > 7 and n == 2; k_ = 2 if wide else 1
            return "MKDS5HV_%dP%s" % (3 if wide else n, "_BO_GIUA" if wide else ""), [P(names[i], (i - (n - 1) / 2.0) * 9.52 * k_, 0, 2.6, 2.6, 1.3) for i in range(n)], ((3 if wide else n) * 9.52, 16.0)
        elif "400 VAC" in cls: return "MKDS5HV_%dP" % n, [P(names[i], (i - (n - 1) / 2.0) * 9.52, 0, 2.6, 2.6, 1.3) for i in range(n)], (n * 9.52, 16.0)   # Phoenix MKDS 5 HV/3-9,52 (GMKDS 7,62 chi con khe 5 mm giua pad, thieu so voi luat 6,3 mm cua bo)
        elif "M4" in cls: return "WE_7461096_M4", [P(names[0], (i % 3 - 1) * 2.54, (i // 3 - 1) * 2.54, 2.1, 2.1, 1.5) for i in range(9)], (7.0, 7.0)   # Wurth 7461096: than 7 x 7, khung chan 5,08 x 5,08 buoc 2,54; 3 x 3 chan la SUY RA
        elif "1.27 mm 6" in cls: return "FTSH_2x3_P1.27_SMD", [P(names[i], (i // 2 - 1) * 1.27, 1.95 if i % 2 == 0 else -1.95, 0.74, 2.4) for i in range(6)], (5.8, 6.4)   # Samtec FTSH-103-01-L-DV: land THEO TRI NHO, chua doi chieu
        elif ("co khoa" in cls or cls.startswith("Jack")) and "5.08" not in cls:   # Wurth WR-MPC3 662 0xx 111 22: buoc 3,0, lo 1,02, dai 3(n-1)+6,65; be rong 6 va chot dinh vi CHUA doi chieu
            return "WR_MPC3_1x%d_P3" % n, [P(names[i], (i - (n - 1) / 2.0) * 3.0, 0, 1.8, 1.8, 1.0) for i in range(n)], (3.0 * (n - 1) + 6.65, 6.0)
        else: p, d, dr, kind = 2.5, 1.6, 0.9, "HDR"
        sh = 1.25 if (p == 2.5 and n % 2 == 0) else 0
        return "%s_1x%d_P%s" % (kind, n, f(p)), [P(names[i], (i - (n - 1) / 2.0) * p + sh, 0, d, d, dr) for i in range(n)], ((n - 1) * p + d + 3, d + 4)
    if part in ("R_H", "R_V", "C_H", "C_V", "L_H", "LED_V", "NTC_V"):
        if cls.startswith(("Dien tro cao ap", "Dien tro cong")): return "R_2512", two(pins, 3.0, 1.2, 3.0), (7.6, 3.6)
        if "0.5 W" in cls: return "R_1210", two(pins, 1.5, 1.0, 2.4), (4.6, 3.0)
        if cls.startswith(("Tu gom 10 uF", "Tu gom 22 uF")): return "C_1206", two(pins, 1.5, 1.0, 1.6), (4.6, 2.2)
        if cls.startswith("Tu X2"): return "CAP_X2_BOX_32x18_P28", two(pins, 14.0, 2.4, 2.4, 1.2), (32, 18)
        if cls.startswith("Tu Y2"): return "CAP_Y2_P10", two(pins, 5.0, 2.2, 2.2, 1.0), (13, 6)
        if cls.startswith("Dien tro dap tu Y"): return "R_TRUC_2W_P15", two(pins, 7.5, 2.2, 2.2, 1.0), (18, 5)
        if cls.startswith("Tu loc AC MKP"):   # Vishay MKP1847H62035..5 (doc 26067, 10/2024): ban 4 chan, P1 = 52.5, P2 = 20.3, lo 1.7, chan 1.2; than 57.5 x 35 x 50
            a, b2 = sorted(pins); return "MKP1847H_4PIN_P52", [P(a, -26.25, -10.15, 3.2, 3.2, 1.7), P(a, -26.25, 10.15, 3.2, 3.2, 1.7), P(b2, 26.25, -10.15, 3.2, 3.2, 1.7), P(b2, 26.25, 10.15, 3.2, 3.2, 1.7)], (59.3, 37.0)
        return "RC_0805", two(pins, 1.0, 0.9, 1.2), (3.2, 1.6)
    if part == "MOV_V":
        return ("GDT_P10" if cls.startswith("Ong phong") else "MOV_D20_P10"), two(pins, 5.0, 2.4, 2.4, 1.3), (22, 8)   # TDK S20K510: buoc chan 10, chan 1.0, rong 21.5, day 7.1 (khop). GDT: chua doi chieu
    if part == "CP_V": return "CAP_RADIAL_D12.5_P5", [P(sorted(pins)[0], 0, -2.5, 1.8, 1.8, 0.9), P(sorted(pins)[1], 0, 2.5, 1.8, 1.8, 0.9)], (13.0, 13.0)   # Panasonic EEU-FR 470 uF 50 V: D12,5 x 20, buoc 5 (so tra web)
    if part in ("D_H", "D_V", "DU_V"):
        if "noi tiep" in cls:   # 2 than SMA noi tiep (Vishay BYG23T, Mounting Pad Layout: pad 1,88 x >= 1,88, khe 1,52, tong 5,28); pad giua khong net noi 2 diode
            a, b2 = sorted(pins); return "D_2xSMA_NOI_TIEP", [P(a, -5.1, 0, 1.88, 2.0), P("M", 0, 0, 5.28, 2.0), P(b2, 5.1, 0, 1.88, 2.0)], (12.6, 3.0)
        if "1.5 kW" in cls or "5 A" in cls: return "D_SMC", two(pins, 3.5, 2.0, 3.0), (9.5, 6.4)
        return "D_SMA", two(pins, 1.70, 1.88, 2.0), (5.8, 3.0)   # theo Mounting Pad Layout SMA cua Vishay (datasheet BYG23T)
    if part == "FUSE_H" and "10x38" in cls:   # 2 kep Schurter CSO 0751.050x (1500 V, 32 A): moi kep 2 chan lo 2.35 cach 15, lo giua 3.4; hai kep cach tam 30. Lo giua noi cung net voi kep
        a, b2 = sorted(pins); return "FUSE_10x38_2xCSO", [P(a, -22.5, 0, 4.0, 4.0, 2.35), P(a, -15.0, 0, 4.6, 4.6, 3.4), P(a, -7.5, 0, 4.0, 4.0, 2.35), P(b2, 7.5, 0, 4.0, 4.0, 2.35), P(b2, 15.0, 0, 4.6, 4.6, 3.4), P(b2, 22.5, 0, 4.0, 4.0, 2.35)], (52, 14)
    if part == "FUSE_H": return "FUSE_5x20_OGN_P22.5", two(pins, 11.25, 2.4, 2.4, 1.3), (25, 9)   # Schurter OGN: buoc 22,5 (so tra web, datasheet chua tai duoc)
    if part == "XTAL_H":      # Abracon ABM3B 5,0 x 3,2, 4 pad: 1 va 3 la thach anh, 2 va 4 noi dat. Kich thuoc pad THEO TRI NHO
        a, b2 = sorted(pins); return "XTAL_5032_4PAD", [P(a, -1.85, 1.15, 1.5, 1.3), P("@GND", 1.85, 1.15, 1.5, 1.3), P(b2, 1.85, -1.15, 1.5, 1.3), P("@GND", -1.85, -1.15, 1.5, 1.3)], (5.4, 3.8)
    if part == "NMOS" and "SOT-223" in cls:   # Nexperia BUK98180-100A SOT-223: 1 G, 2 D, 3 S, canh tan nhiet = D. Land theo chuan SOT-223 (datasheet hang chua tai duoc)
        return "SOT223", [P("G", -2.3, 3.15, 1.2, 2.2), P("D", 0, 3.15, 1.2, 2.2), P("S", 2.3, 3.15, 1.2, 2.2), P("D", 0, -3.15, 3.3, 2.2)], (6.9, 8.6)
    if part == "NMOS":        # Toshiba SSM3K341R SOT-23F: 1 G, 2 S, 3 D. Land theo chuan SOT-23 (datasheet hang chua tai duoc)
        return "SOT23", [P("G", -0.95, 1.1, 0.8, 0.9), P("S", 0.95, 1.1, 0.8, 0.9), P("D", 0, -1.1, 0.8, 0.9)], (3.4, 3.6)
    SOT5 = dict(row=1.3, pl=0.95, w=1.1, h=0.6)       # SOT-23-5/6 (TI DBV/DDC): buoc 0,95, hai hang cach 2,6
    if part == "VREF" and cls.startswith("LDO 3.3 V"):   # TI TPS70933DBV: 1 IN, 2 GND, 3 EN (noi IN), 4 NC, 5 OUT
        return "SOT23-5_TPS709", dual(["VIN", "GND", "VIN"], ["VOUT", "", "NC"], **SOT5), (3.4, 3.2)
    if part == "VREF":        # TI REF3425IDBV (SOT-23-6): 1 GND_F, 2 GND_S, 3 EN (noi IN), 4 IN, 5 OUT_S, 6 OUT_F
        return "SOT23-6_REF34", dual(["GND", "GND", "VIN"], ["VOUT", "VOUT", "VIN"], **SOT5), (3.4, 3.2)
    if part == "VREFD":       # TI REF2033 DDC (SOT-23-5): 1 VBIAS 1,65 V, 2 GND, 3 EN (noi VIN), 4 VIN, 5 VREF 3,3 V
        return "SOT23-5_REF2033", dual(["VOUT", "GND", "VIN"], ["VREF", "", "VIN"], **SOT5), (3.4, 3.2)
    if part == "OPA":         # TI OPA320 DBV: 1 OUT, 2 V-, 3 +IN, 4 -IN, 5 V+
        return "SOT23-5_OPA320", dual(["OUT", "V-", "IN+"], ["V+", "", "IN-"], **SOT5), (3.4, 3.2)
    if part == "BUFST":       # TI SN74LVC1G17 DBV: 1 NC, 2 A, 3 GND, 4 Y, 5 VCC
        return "SOT23-5_LVC1G17", dual(["NC", "A", "GND"], ["VCC", "", "Y"], **SOT5), (3.4, 3.2)
    if part == "CMP2":        # Microchip MCP6567 SOIC-8: 1 OUTA, 2 -INA, 3 +INA, 4 VSS, 5 +INB, 6 -INB, 7 OUTB, 8 VDD
        return "SOIC8_MCP6567", dual(["1OUT", "1IN-", "1IN+", "V-"], ["V+", "2OUT", "2IN-", "2IN+"], 2.7, pl=1.27, w=1.55, h=0.6), (7.4, 5.2)
    VS8 = dict(row=1.55, pl=0.5, w=0.9, h=0.3)        # VSSOP-8 (TI DCU): buoc 0,5
    if part == "LATCH":       # TI SN74LVC1G74 DCU: 1 CLK, 2 D (ca hai noi GND), 3 Q#, 4 GND, 5 Q, 6 CLR#, 7 PRE#, 8 VCC
        return "VSSOP8_LVC1G74", dual(["@GND", "@GND", "Q#", "GND"], ["VCC", "S#", "R#", "Q"], **VS8), (4.2, 2.4)
    if part == "AND2X2":      # TI SN74LVC2G08 DCU: 1 1A, 2 1B, 3 2Y, 4 GND, 5 2A, 6 2B, 7 1Y, 8 VCC
        return "VSSOP8_LVC2G08", dual(["1A", "1B", "2Y", "GND"], ["VCC", "1Y", "2B", "2A"], **VS8), (4.2, 2.4)
    TS = dict(row=2.85, pl=0.65, w=1.5, h=0.4)        # TSSOP (TI PW): buoc 0,65, hai hang cach 5,7
    if part == "AND4":        # TI SN74LVC08A PW
        return "TSSOP14_LVC08A", dual(["1A", "1B", "1Y", "2A", "2B", "2Y", "GND"], ["VCC", "4B", "4A", "4Y", "3B", "3A", "3Y"], **TS), (7.6, 5.2)
    if part == "AND4X2":      # TI SN74LV21A PW: 1 1A, 2 1B, 3 NC, 4 1C, 5 1D, 6 1Y, 7 GND, 8 2Y, 9 2A, 10 2B, 11 NC, 12 2C, 13 2D, 14 VCC
        return "TSSOP14_LV21A", dual(["1A", "1B", "NC", "1C", "1D", "1Y", "GND"], ["VCC", "2D", "2C", "NC", "2B", "2A", "2Y"], **TS), (7.6, 5.2)
    if part == "BUF8":        # TI SN74AHCT541 PW: 1 OE1#, 2-9 A1-A8, 10 GND, 11-18 Y8-Y1, 19 OE2#, 20 VCC
        return "TSSOP20_AHCT541", dual(["@GND"] + ["A%d" % k for k in range(1, 9)] + ["GND"], ["VCC", "@GND"] + ["Y%d" % k for k in range(1, 9)], **TS), (7.6, 6.8)
    if part == "OPTO": return "OPTO_SMD4_P2.54", dual(["A", "K"], ["C", "E"], 4.6, pl=2.54, w=1.8, h=1.3), (11.2, 5.0)   # Lite-On LTV-817S (SMD-4): buoc 2,54; khoang cach hang CHUA doi chieu (datasheet chua tai duoc)
    if part == "ISOCAN":      # TI ISO1042 DW-16 (SLLSF09F): pad 2.0x0.6, buoc 1.27, tam hang 9.3
        return "SOIC16W_ISO1042", dual(["VCC1", "GND1", "TXD", "NC", "RXD", "NC", "NC", "GND1"], ["VCC2", "GND2", "NC", "CANH", "CANL", "VCC2", "GND2", "GND2"], 4.65, pl=1.27, w=2.0, h=0.6), (11.4, 10.3)
    if part == "ISOCAN_CU": return "SO8W_CACH_LY_GIUCHO", dual(["VCC1", "TXD", "RXD", "GND1"], ["VCC2", "CANH", "CANL", "GND2"], 5.0), (12.4, 5.0)
    if part == "GDRV":        # TI UCC21750 DW-16 (SLUSD78C): kieu pad "HV / isolation option" 1.65x0.6, buoc 1.27, tam hang 9.75 -> duong ro 8.1 mm. Ve quay 180 do: so cap (chan 9-16) ben trai
        # chan 1 AIN noi COM (khong dung), chan 16 APWM de ho
        return "SOIC16W_UCC21750_HV", dual(["GND1", "IN+", "IN-", "RDY", "FLT#", "RST#", "VCC1", "NC"], ["VEE2", "CLAMP", "OUTL", "VCC2", "OUTH", "GND2", "DESAT", "GND2"], 4.875, pl=1.27, w=1.65, h=0.6), (11.8, 10.5)
    if part == "ISOAMP":      # TI AMC1411 DWL (SBASAA7A): pad 1.875x0.6, buoc 1.27, tam hang 16.475 (kieu toi uu duong ro). Chan 3 SHTDN noi GND1
        return "SOIC8_DWL_AMC1411", dual(["VDD1", "IN", "GND1", "GND1"], ["VDD2", "OUTP", "OUTN", "GND2"], 8.2375, pl=1.27, w=1.875, h=0.6), (17.4, 6.5)
    if part == "ISOAMP_CU": return "SO8_CACH_LY_SIEU_RONG_GIUCHO", dual(["VDD1", "IN", "GND1"], ["VDD2", "OUTP", "OUTN", "GND2"], 8.0, pl=1.5, pr=1.0), (14.0, 5.0)
    if part == "ISODCDC3":    # Murata MGJ3T24150505MC (KDC_MGJ3C.E04 trang 11, "Recommended footprint details"): 7 pad 2,16 x 3,38; hai hang cach 19,05; x = 0 / 5,08 | 15,24 / 17,78
        # hang duoi (nhin tu tren): 1 -Vin, 3 Dis/Sync, 7 5VA RTN (= -5 V), 8 5VB RTN (= -10 V); hang tren: 16 +Vin, 10 15 Vout, 9 15V RTN / 5VA (= COM). Vach cach ly giua x = 5,08 va 15,24 (khe pad 8,0 mm)
        return "MGJ3_SMD7", [P("GND", -8.89, 9.525, 2.16, 3.38), P("DIS", -3.81, 9.525, 2.16, 3.38), P("-5", 6.35, 9.525, 2.16, 3.38), P("-10", 8.89, 9.525, 2.16, 3.38),
                             P("VIN", -8.89, -9.525, 2.16, 3.38), P("+15", 6.35, -9.525, 2.16, 3.38), P("COM", 8.89, -9.525, 2.16, 3.38)], (23.11, 22.61)
    if part == "ISODCDC":     # Murata MGJ1D241505MPC (KDC_MGJ1_C01 trang 17): 8 chan SMD 2 hang, pad 1.00x2.30, buoc 2.54, chan 2 -> chan 3 cach 10.92 (qua vach cach ly), hai hang cach 13.97
        # (13.97 la khoang cach hang: SUY RA tu bo cuc van ban cua ban ve, chua xem duoc hinh). Chan 1 -Vin, 2 NA, 3/4 -Vout, 5 +Vout, 6 0V, 7 NC, 8 +Vin
        return "MGJ1_SMD8", [P("GND", -8.0, -6.985, 1.0, 2.3), P("NC", -5.46, -6.985, 1.0, 2.3), P("-V", 5.46, -6.985, 1.0, 2.3), P("-V", 8.0, -6.985, 1.0, 2.3),
                             P("+V", 8.0, 6.985, 1.0, 2.3), P("COM", 5.46, 6.985, 1.0, 2.3), P("NC", -5.46, 6.985, 1.0, 2.3), P("VIN", -8.0, 6.985, 1.0, 2.3)], (20.4, 16.6)
    if part == "ISO5" and "tang cuong" not in cls:   # RECOM R1SX-0505/H (REV 7/2023): pad 1.27x2.54, buoc 2.54, tam hang 9.53; chan 1 -Vin, 2 +Vin, 4 -Vout, 5 +Vout, 8 NC
        return "R1SX_SMD", [P("GND", -3.81, 4.765, 1.27, 2.54), P("VIN", -1.27, 4.765, 1.27, 2.54), P("COM", 3.81, 4.765, 1.27, 2.54), P("+V", 3.81, -4.765, 1.27, 2.54), P("NC", -3.81, -4.765, 1.27, 2.54)], (12.75, 11.1)
    if part == "ISO5":        # RECOM RHV2-0505S/R20 (REV 1/2022): SIP16 45x15x17, chan 1 +Vin, 2 -Vin, 14 -Vout, 16 +Vout; hang chan cach mep dai 1.5. Lo 0.8 mm la GIA DINH (chan 0.5x0.25)
        return "RHV2_SIP16", [P("VIN", -19.05, 6.0, 1.6, 1.6, 0.8), P("GND", -16.51, 6.0, 1.6, 1.6, 0.8), P("COM", 13.97, 6.0, 1.6, 1.6, 0.8), P("+V", 19.05, 6.0, 1.6, 1.6, 0.8)], (45.0, 15.0)
    if part == "ISO5_CU": return "DCDC_CACH_LY_SIP_GIUCHO", [P("VIN", -8, -1.5, 1.6, 1.6, 0.9), P("GND", -8, 1.5, 1.6, 1.6, 0.9), P("+V", 8, -1.5, 1.6, 1.6, 0.9), P("COM", 8, 1.5, 1.6, 1.6, 0.9)], (20, 8)
    if part == "DCDC" and cls.startswith("Module/IC buck"):   # RECOM RPMB-3.0 (REV 1/2020): LGA 25 pad 1.06, luoi 5x5 buoc 2.29; hang A-E, cot 1-5
        fn = {"A1": "VIN", "A2": "VIN", "A5": "VOUT", "B5": "VOUT", "C5": "VOUT", "C1": "NC", "D1": "NC", "E1": "NC", "E2": "NC", "E5": "NC"}   # C5 = Sense noi Vout; C1 CTRL de ho = bat; E5 Trim de ho
        return "RPMB_LGA25", [P(fn.get("ABCDE"[r] + str(c + 1), "GND"), (c - 2) * 2.29, (r - 2) * 2.29, 1.06, 1.06) for r in range(5) for c in range(5)], (12.19, 12.19)
    if part == "DCDC":        # ST LD39100PU33R DFN6 3x3: 1 EN (noi VIN), 2 GND, 3 PG (ho), 4 VOUT, 5 NC, 6 VIN, de tan nhiet 1,6 x 2,4 noi GND; buoc 0,95
        return "DFN6_3x3_LD39100", dual(["VIN", "GND", "NC"], ["VIN", "NC", "VOUT"], 1.4, pl=0.95, w=0.85, h=0.4) + [P("GND", 0, 0, 1.5, 2.4)], (3.4, 3.4)   # de 1,5 (hang ghi 1,6) de giu khe 0,2 mm voi pad chan
    if part == "DCDC2":       # Traco THD 10-2423N (Rev 10/2026): DIP-24 31.8x20.3, buoc 2.54, hang cach 15.22. Lo khoan 1.1 mm la GIA DINH
        fn = {1: "NC", 2: "GND", 3: "GND", 9: "COM", 11: "-VO", 14: "+VO", 16: "COM", 22: "VIN", 23: "VIN"}
        return "THD10_DIP24", [P(nm, ((n - 1) if n <= 12 else (24 - n)) * 2.54 - 13.97, 7.61 if n <= 12 else -7.61, 2.0, 2.0, 1.1) for n, nm in fn.items()], (31.8, 20.3)
    if part == "DCDC2_CU": return "DCDC_SIP5_GIUCHO", [P("VIN", -7.5, 0, 1.6, 1.6, 0.9), P("GND", -5, 0, 1.6, 1.6, 0.9), P("+VO", 2.5, 0, 1.6, 1.6, 0.9), P("COM", 5, 0, 1.6, 1.6, 0.9), P("-VO", 7.5, 0, 1.6, 1.6, 0.9)], (22, 10)
    if part == "DIP4": return "DIP8_THT_SW4", dual(["1", "2", "3", "4"], ["8", "7", "6", "5"], 3.81, pl=2.54, w=1.6, h=1.6, th=0.8), (10, 11.5)   # cong tac DIP 4 xuyen lo, chan chuan DIP-8 (hang cach 7,62, buoc 2,54)
    if part == "REL3":   # ro-le 3 cuc: tiep diem 1-2, 3-4, 5-6 (2 hang, ra day len tren / xuong duoi); cuon A1, A2 o canh ben, cach tiep diem >= 14 mm
        return "RELAY_3P_GIUCHO", [P(str(2 * k + 1), (k - 1) * 10.0 + 8, -7.5, 3.0, 3.0, 1.6) for k in range(3)] + [P(str(2 * k + 2), (k - 1) * 10.0 + 8, 7.5, 3.0, 3.0, 1.6) for k in range(3)] + \
               [P("A1", -22, -5, 2.0, 2.0, 1.0), P("A2", -22, 5, 2.0, 2.0, 1.0)], (54, 30)
    if part == "MCU" and MCU_PINS:                    # so chan THAT theo datasheet: MCU_PINS[i] = ten chan (chuc nang hoac ten cong) cua chan so i + 1
        o = []
        for i, nm in enumerate(MCU_PINS):
            s, k = divmod(i, 25); t = (k - 12) * 0.5
            x, y, w, h = [(-7.75, t, 1.2, 0.3), (t, 7.75, 0.3, 1.2), (7.75, -t, 1.2, 0.3), (-t, -7.75, 0.3, 1.2)][s]
            o.append(P(nm, x, y, w, h))
        return "LQFP100_P0.5_STM32G474V", o, (14, 14)
    if part == "MCU":
        from_l = [n for n in MCU_ORDER[0] if n in pins]; from_r = [n for n in MCU_ORDER[1] if n in pins]
        sides = [from_l[:25], from_l[25:] + from_r[25:], from_r[:25], []]
        o = []
        for s, names in enumerate(sides):
            for i in range(25):
                nm = names[i] if i < len(names) else "NC%d" % (s * 25 + i + 1); t = (i - 12) * 0.5
                x, y, w, h = [(-7.75, t, 1.2, 0.3), (t, 7.75, 0.3, 1.2), (7.75, -t, 1.2, 0.3), (-t, -7.75, 0.3, 1.2)][s]
                o.append(P(nm, x, y, w, h))
        return "LQFP100_P0.5_CHAN_TAM", o, (14, 14)
    raise KeyError("chua co footprint cho %s (%s)" % (part, cls))
MCU_ORDER = ([], [])
MCU_PINS = []

# ------------------------------------------------------------------ bo mach
class Board:
    def __init__(s, name, W, H, title, layers=4, thick=1.6):
        s.name, s.W, s.H, s.title, s.layers, s.thick = name, W, H, title, layers, thick
        s.nx = int(round(W / G)) + 1; s.ny = int(round(H / G)) + 1
        s.nets = [""]; s.items = []; s.place = []; s.pads = []; s.fps = {}
        s.occ = np.zeros((2, s.ny, s.nx), np.int32); s.novia = np.zeros((s.ny, s.nx), bool)
        s.soft = []; s.hard = []; s.region = {}; s.regions = {}; s.planes = {}; s.zones = []
        s.base = np.zeros((s.ny, s.nx), bool); s.base[3:-3, 3:-3] = True      # cach mep 1.5 mm
        s.fail = []; s.ntrk = 0; s.nvia = 0; s.cls = lambda n: "LV"; s.clear = lambda a, b: None
    def nid(s, n):
        if n not in s.nets: s.nets.append(n)
        return s.nets.index(n)
    def cells(s, x1, y1, x2, y2):
        return (max(0, int(np.ceil(y1 / G - 1e-6))), min(s.ny, int(np.floor(y2 / G + 1e-6)) + 1), max(0, int(np.ceil(x1 / G - 1e-6))), min(s.nx, int(np.floor(x2 / G + 1e-6)) + 1))
    def add(s, ref, c, x, y, rot=0, fp=None):
        kind, pads, (bw, bh) = fp or footprint(c)
        R = {0: lambda a, b: (a, b), 90: lambda a, b: (-b, a), 180: lambda a, b: (-a, -b), 270: lambda a, b: (b, -a)}[rot]
        if rot in (90, 270): bw, bh = bh, bw
        o = ['(footprint "rb:%s" (layer "F.Cu") (at %s %s)' % (kind, f(x), f(y)),
             '(property "Reference" "%s" (at 0 %s) (layer "F.SilkS") (effects (font (size 0.8 0.8) (thickness 0.12))))' % (ref, f(-bh / 2 - 0.9)),
             '(property "Value" "%s" (at 0 0) (layer "F.Fab") (effects (font (size 0.6 0.6) (thickness 0.09))))' % c["val"].replace('"', "'")[:40],
             '(attr %s)' % ("through_hole" if any(p["th"] for p in pads) else "smd")]
        for L, wd, e in (("F.SilkS", 0.12, 0), ("F.Fab", 0.1, 0), ("F.CrtYd", 0.05, 0.25)):
            o.append('(fp_rect (start %s %s) (end %s %s) (stroke (width %s) (type solid)) (fill none) (layer "%s"))' % (f(-bw / 2 - e), f(-bh / 2 - e), f(bw / 2 + e), f(bh / 2 + e), wd, L))
        for p in pads:
            dx, dy = R(p["x"], p["y"]); w, h = (p["h"], p["w"]) if rot in (90, 270) else (p["w"], p["h"])
            net = p["n"][1:] if p["n"].startswith("@") else c["pins"].get(p["n"]); ns = ' (net %d "%s")' % (s.nid(net), net) if net else ""
            if p.get("slot"):      # lo ranh ma (chan det cua ro-le cong suat): slot = (dai theo x, rong theo y) truoc khi quay
                sw, sh_ = (p["slot"][1], p["slot"][0]) if rot in (90, 270) else p["slot"]
                o.append('(pad "%s" thru_hole oval (at %s %s) (size %s %s) (drill oval %s %s) (layers "*.Cu" "*.Mask")%s)' % (p["n"], f(dx), f(dy), f(w), f(h), f(sw), f(sh_), ns))
            elif p["th"]: o.append('(pad "%s" thru_hole circle (at %s %s) (size %s %s) (drill %s) (layers "*.Cu" "*.Mask")%s)' % (p["n"], f(dx), f(dy), f(w), f(h), f(p["th"]), ns))
            else: o.append('(pad "%s" smd rect (at %s %s) (size %s %s) (layers "F.Cu" "F.Paste" "F.Mask")%s)' % (p["n"], f(dx), f(dy), f(w), f(h), ns))
            ax, ay = x + dx, y + dy
            gx, gy = round(ax / G) * G, round(ay / G) * G      # chan lech luoi: file KiCad giu vi tri that, bo di day dung diem luoi gan nhat (phai nam trong pad)
            ok_ = abs(gx - ax) <= w / 2 - 0.02 and abs(gy - ay) <= h / 2 - 0.02
            assert ok_ or getattr(s, "loose", False), ("diem luoi gan nhat nam ngoai pad", ref, p["n"], ax, ay, w, h)
            if ok_: ax, ay = gx, gy
            s.pads.append(dict(ref=ref, pin=p["n"], net=net, x=ax, y=ay, w=w, h=h, th=p["th"]))
        missing = set(c["pins"]) - {p["n"] for p in pads}
        assert not missing, ("footprint thieu chan", ref, c["part"], missing)
        o.append(")"); s.items.append("\n".join(o)); s.place.append((ref, c["val"], kind, x, y, rot)); s.fps[ref] = (x, y, bw, bh)
    def hole(s, x, y, d=3.2):
        s.items.append('(footprint "rb:LO_M3" (layer "F.Cu") (at %s %s) (property "Reference" "H" (at 0 0) (layer "F.Fab") (effects (font (size 0.8 0.8) (thickness 0.1)) (hide yes))) (attr exclude_from_pos_files exclude_from_bom)'
                       ' (pad "" np_thru_hole circle (at 0 0) (size %s %s) (drill %s) (layers "*.Cu" "*.Mask")))' % (f(x), f(y), f(d), f(d), f(d)))
        s.hard.append(((0, 1), x - d / 2 - 1.5, y - d / 2 - 1.5, x + d / 2 + 1.5, y + d / 2 + 1.5, -1))
    def text(s, t, x, y, sz=1.5, layer="F.SilkS"):
        s.items.append('(gr_text "%s" (at %s %s) (layer "%s") (effects (font (size %s %s) (thickness %s)) (justify left)))' % (t, f(x), f(y), layer, f(sz), f(sz), f(sz * 0.13)))
    def rect(s, x1, y1, x2, y2, layer="Cmts.User", w=0.15):
        s.items.append('(gr_rect (start %s %s) (end %s %s) (stroke (width %s) (type solid)) (fill none) (layer "%s"))' % (f(x1), f(y1), f(x2), f(y2), f(w), layer))
    def wire(s, net, pts, layer="B.Cu", w=TW):
        """day dat tay (co dinh): Freerouting giu nguyen va noi tiep vao."""
        for a, c in zip(pts, pts[1:]):
            s.items.append('(segment (start %s %s) (end %s %s) (width %s) (layer "%s") (net %d))' % (f(a[0]), f(a[1]), f(c[0]), f(c[1]), f(w), layer, s.nid(net)))
    def plane(s, net, layer, x1, y1, x2, y2):
        """mat dong lop trong; cac chan SMD cua net nay se duoc tha via xuong mat dong."""
        s.planes.setdefault(net, []).append((x1, y1, x2, y2)); s.zones.append((net, layer, x1, y1, x2, y2))
    # -------------------------------------------------------------- di day
    def _prep(s):
        e = CLR + TW / 2
        for p in s.pads:
            L = (0, 1) if p["th"] else (0,); n = s.nid(p["net"]) if p["net"] else -1
            s.soft.append((L, p["x"] - p["w"] / 2 - e, p["y"] - p["h"] / 2 - e, p["x"] + p["w"] / 2 + e, p["y"] + p["h"] / 2 + e, n))
            s.hard.append((L, p["x"] - p["w"] / 2, p["y"] - p["h"] / 2, p["x"] + p["w"] / 2, p["y"] + p["h"] / 2, n))
        for L, x1, y1, x2, y2, n in s.soft:
            a, b, c, d = s.cells(x1, y1, x2, y2)
            for l in L:
                v = s.occ[l, a:b, c:d]; v[(v != 0) & (v != n)] = -1; v[v == 0] = n
        for L, x1, y1, x2, y2, n in s.hard:
            a, b, c, d = s.cells(x1, y1, x2, y2)
            for l in L: s.occ[l, a:b, c:d] = n
            if n != -1: s.novia[a:b, c:d] = True
        for p in s.pads:      # lan thoat cho chan IC: giu truoc 4 o (2 mm) phia ngoai dau chan de net khac khong chan loi ra
            if p["th"] or not p["net"]: continue
            fx, fy = s.fps[p["ref"]][:2]; n = s.nid(p["net"]); ix, iy = int(round(p["x"] / G)), int(round(p["y"] / G))
            if p["h"] > 1.5 * p["w"] and abs(p["y"] - fy) > 0.1: ax, d, ln = 0, (1 if p["y"] > fy else -1), p["h"]
            elif p["w"] > 1.5 * p["h"] and abs(p["x"] - fx) > 0.1: ax, d, ln = 1, (1 if p["x"] > fx else -1), p["w"]
            else: continue
            o0 = int(np.floor((ln / 2 + e) / G + 1e-6)) + 1
            for k in range(LANE):
                jy, jx = (iy + d * (o0 + k), ix) if ax == 0 else (iy, ix + d * (o0 + k))
                if not (0 <= jy < s.ny and 0 <= jx < s.nx) or s.occ[0, jy, jx] != 0: break
                s.occ[0, jy, jx] = n
        for p in s.pads:      # lan thoat cho chan giac cam (xuyen lo): moi huong khong co chan ke ben, giu 4 o tren ca 2 lop
            if not p["th"] or not p["net"] or p["ref"][0] not in "XJ": continue
            n = s.nid(p["net"]); ix, iy = int(round(p["x"] / G)), int(round(p["y"] / G)); o0 = int(np.floor((p["w"] / 2 + e) / G + 1e-6)) + 1
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                if any(q is not p and q["ref"] == p["ref"] and abs((q["x"] - p["x"]) * dy - (q["y"] - p["y"]) * dx) < 0.1 and 0 < (q["x"] - p["x"]) * dx + (q["y"] - p["y"]) * dy < 4.0 for q in s.pads): continue
                for k in range(LANE):
                    jy, jx = iy + dy * (o0 + k), ix + dx * (o0 + k)
                    if not (0 <= jy < s.ny and 0 <= jx < s.nx) or s.occ[0, jy, jx] != 0 or s.occ[1, jy, jx] != 0: break
                    s.occ[:, jy, jx] = n
        for p in s.pads:      # o tam chan luon thuoc net cua chan
            if p["net"]:
                for l in ((0, 1) if p["th"] else (0,)): s.occ[l, int(round(p["y"] / G)), int(round(p["x"] / G))] = s.nid(p["net"])
    def _mask(s, net):
        key = s.region.get(net) if not callable(s.region) else s.region(net)
        if key is None: return s.base
        if key not in s._mc:
            m = np.zeros((s.ny, s.nx), bool)
            for (x1, y1, x2, y2) in s.regions[key]:
                a, b, c, d = s.cells(x1, y1, x2, y2); m[a:b, c:d] = True
            s._mc[key] = m & s.base
        return s._mc[key]
    def route(s, order=None, rounds=3, maxrip=12, skip=()):
        """Di day lan luot; net nao bi chan thi tim duong xuyen qua day cua net khac (gia cao), go cac net do ra va di lai chung (rip-up & reroute)."""
        s._prep(); s._mc = {}; s.static = s.occ.copy(); s.hist = np.zeros(s.occ.shape, np.int32); s.rt = {}
        bynet = {}
        for p in s.pads:
            if p["net"]: bynet.setdefault(p["net"], []).append(p)
        span = lambda ps: (max(p["x"] for p in ps) - min(p["x"] for p in ps)) + (max(p["y"] for p in ps) - min(p["y"] for p in ps))
        nets = sorted((n for n in bynet if (len(bynet[n]) > 1 or n in s.planes) and n not in skip), key=lambda n: (n not in s.planes, span(bynet[n])))
        queue = list(order or []) + [x for x in nets if x not in (order or [])]; tries = {}; s.fail = []; s.nrip = 0
        while queue:
            net = queue.pop(0)
            bad = s._net(net, bynet[net], False)
            if bad:
                s._rip(net); tries[net] = tries.get(net, 0) + 1
                if tries[net] > maxrip: s.fail.append((net, bad[0])); s._net(net, bynet[net], False); continue
                ripped = set(); bad = s._net(net, bynet[net], True, ripped)
                for m in ripped:
                    if m not in queue: queue.append(m)
                if bad: s.fail.append((net, bad[0]))
        s.fail = [(n, p) for n, p in s.fail if n not in queue]
        s.trk = [t for n in s.rt for t in s.rt[n][0]]; s.vias = [v for n in s.rt for v in s.rt[n][1]]
        for (x1, y1, x2, y2, l, n) in s.trk:
            s.items.append('(segment (start %s %s) (end %s %s) (width %s) (layer "%s") (net %d))' % (f(x1), f(y1), f(x2), f(y2), f(TW), ("F.Cu", "B.Cu")[l], s.nid(n)))
        for (x, y, n) in s.vias:
            s.items.append('(via (at %s %s) (size %s) (drill %s) (layers "F.Cu" "B.Cu") (net %d))' % (f(x), f(y), f(VIA_D), f(VIA_DR), s.nid(n)))
        s.ntrk, s.nvia = len(s.trk), len(s.vias)
    def _rip(s, net):
        n = s.nid(net); m = (s.occ == n) & (s.static == 0); s.occ[m] = 0; s.rt.pop(net, None)
    def _net(s, net, pads, rip, ripped=None):
        n = s.nid(net); nx, ny = s.nx, s.ny; L = nx * ny; s.rt[net] = ([], []); bad = []
        mask = s._mask(net)
        pm = None
        if net in s.planes:
            pm = np.zeros((ny, nx), bool)
            for (x1, y1, x2, y2) in s.planes[net]:
                a, b, c, d = s.cells(x1 + 0.6, y1 + 0.6, x2 - 0.6, y2 - 0.6); pm[a:b, c:d] = True
        def arrays():
            base = s.static if rip else s.occ
            free = ((base == 0) | (base == n)) & mask[None]
            both = free[0] & free[1]; v = both.copy()
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1): v &= np.roll(np.roll(both, dy, 0), dx, 1)
            v &= ~s.novia
            pen = vpen = None
            if rip:
                fo = (s.occ != 0) & (s.occ != n) & free                      # o dang bi day cua net khac chiem
                pen = (fo * (300 + 60 * s.hist)).astype(np.int32).ravel().tolist()
                fv = fo[0] | fo[1]; dv = fv.copy()
                for dy in (-1, 0, 1):
                    for dx in (-1, 0, 1): dv |= np.roll(np.roll(fv, dy, 0), dx, 1)
                vpen = (dv * 400).astype(np.int32).ravel().tolist()
            return free.tobytes(), v.tobytes(), ((pm & v).tobytes() if pm is not None else None), pen, vpen
        cell = lambda p: int(round(p["y"] / G)) * nx + int(round(p["x"] / G))
        cx = sum(p["x"] for p in pads) / len(pads); cy = sum(p["y"] for p in pads) / len(pads)
        pads = sorted(pads, key=lambda p: abs(p["x"] - cx) + abs(p["y"] - cy))
        tree = set(); done = []
        src = lambda p: [cell(p) + l * L for l in ((0, 1) if p["th"] else (0,))]
        if pm is None: tree.update(src(pads[0])); done.append(pads[0]); todo = pads[1:]
        else: todo = [p for p in pads if not (p["th"] and pm[int(round(p["y"] / G)), int(round(p["x"] / G))])]
        fb, vb, plb, pen, vpen = arrays()
        while todo:
            if pm is None: todo.sort(key=lambda p: min(abs(p["x"] - q["x"]) + abs(p["y"] - q["y"]) for q in done))
            p = todo.pop(0); done.append(p)
            path = s._search(src(p), tree, fb, vb, plb, L, nx, pen, vpen)
            if path is None:
                bad.append("%s.%s" % (p["ref"], p["pin"]))
                if not rip: return bad
                continue
            if pm is not None: e = path[-1]; path.append(e + L if e < L else e - L)      # ket thuc bang 1 via xuong mat dong
            if rip:      # go cac net co day nam tren duong di / trong vung via
                hit = set()
                for k, i in enumerate(path):
                    l, r = divmod(i, L); y, x = divmod(r, nx)
                    isvia = (k > 0 and path[k - 1] // L != l) or (k + 1 < len(path) and path[k + 1] // L != l)
                    blk = s.occ[:, y - 1:y + 2, x - 1:x + 2] if isvia else s.occ[l:l + 1, y:y + 1, x:x + 1]
                    for o in np.unique(blk):
                        if o > 0 and o != n: hit.add(int(o))
                    if isvia: s.hist[:, y - 1:y + 2, x - 1:x + 2] += 1
                    else: s.hist[l, y, x] += 1
                for o in hit: s._rip(s.nets[o]); ripped.add(s.nets[o]); s.nrip += 1
            s._commit(path, net, n, L, nx); tree.update(path)
            if rip: fb, vb, plb, pen, vpen = arrays()
        return bad
    def _search(s, src, tree, fb, vb, plb, L, nx, pen=None, vpen=None):
        dist = {i: 0 for i in src}; prev = {}; pq = [(0, i) for i in src]
        cnt = 0
        while pq:
            d, i = heapq.heappop(pq)
            if d > dist[i]: continue
            r = i % L
            if (plb[r] if plb is not None else (i in tree)):
                path = [i]
                while i in prev: i = prev[i]; path.append(i)
                return path[::-1]
            cnt += 1
            if cnt > 1500000: return None
            l = i // L; ch, cv = (10, 14) if l == 0 else (14, 10)
            for j, c in ((i + 1, ch), (i - 1, ch), (i + nx, cv), (i - nx, cv)):
                if fb[j]:
                    nd = d + c + (pen[j] if pen else 0)
                    if nd < dist.get(j, 1 << 30): dist[j] = nd; prev[j] = i; heapq.heappush(pq, (nd, j))
            if vb[r]:
                j = i + L if l == 0 else i - L; nd = d + 80 + (vpen[r] + pen[j] if pen else 0)
                if nd < dist.get(j, 1 << 30): dist[j] = nd; prev[j] = i; heapq.heappush(pq, (nd, j))
        return None
    def _commit(s, path, net, n, L, nx):
        xy = lambda i: ((i % L) % nx * G, (i % L) // nx * G)
        trk, vias = s.rt[net]
        i = 0
        while i < len(path) - 1:
            a, b = path[i], path[i + 1]
            if a // L != b // L:
                x, y = xy(b); iy, ix = (b % L) // nx, (b % L) % nx
                if (x, y, net) not in vias: vias.append((x, y, net))
                s.occ[:, iy - 1:iy + 2, ix - 1:ix + 2] = n; i += 1; continue
            st = b - a; j = i + 1
            while j + 1 < len(path) and path[j + 1] - path[j] == st: j += 1
            x1, y1 = xy(a); x2, y2 = xy(path[j]); trk.append((x1, y1, x2, y2, a // L, net)); i = j
        for i in path: s.occ[i // L, (i % L) // nx, (i % L) % nx] = n
    # -------------------------------------------------------------- ghi file + DRC
    def write(s, out, classes_pat=None):
        os.makedirs(out, exist_ok=True); nm = s.name
        s.rect(0, 0, s.W, s.H, "Edge.Cuts", 0.15)
        s.text("%s - BAN NHAP 13/12/2026 - CHUA DUOC KY SU DUYET, KHONG DUA DI SAN XUAT" % s.title, 2, s.H - 1.2, 0.9)
        for zi, (net, layer, x1, y1, x2, y2) in enumerate(s.zones):
            s.items.append('(zone (net %d) (net_name "%s") (layer "%s") (hatch edge 0.5) (priority %d) (connect_pads yes (clearance 0.25)) (min_thickness 0.25) (filled_areas_thickness no) '
                           '(fill yes (thermal_gap 0.3) (thermal_bridge_width 0.5) (island_removal_mode 0)) (polygon (pts (xy %s %s) (xy %s %s) (xy %s %s) (xy %s %s))))' % (
                               s.nid(net), net, layer, zi, f(x1), f(y1), f(x2), f(y1), f(x2), f(y2), f(x1), f(y2)))
        LAY = '(layers (0 "F.Cu" signal) %s(31 "B.Cu" signal) (36 "B.SilkS" user) (37 "F.SilkS" user) (38 "B.Mask" user) (39 "F.Mask" user) (34 "B.Paste" user) (35 "F.Paste" user) ' \
              '(40 "Dwgs.User" user) (41 "Cmts.User" user) (44 "Edge.Cuts" user) (46 "B.CrtYd" user) (47 "F.CrtYd" user) (48 "B.Fab" user) (49 "F.Fab" user))' % ('(1 "In1.Cu" power) (2 "In2.Cu" power) ' if s.layers == 4 else "")
        with open("%s/%s.kicad_pcb" % (out, nm), "w", encoding="utf-8") as fo:
            fo.write('(kicad_pcb (version 20240108) (generator "rb_pcblib") (generator_version "8.0")\n(general (thickness %s))\n(paper "A3")\n%s\n(setup (pad_to_mask_clearance 0))\n' % (f(s.thick), LAY))
            for i, n in enumerate(s.nets): fo.write('(net %d "%s")\n' % (i, n))
            fo.write("\n".join(s.items)); fo.write("\n)\n")
        classes = sorted({s.cls(n) for n in s.nets[1:]})
        nc = lambda name: dict(name=name, clearance=CLR, track_width=TW, via_diameter=VIA_D, via_drill=VIA_DR, bus_width=12, diff_pair_gap=0.25, diff_pair_via_gap=0.25, diff_pair_width=0.2, line_style=0,
                               microvia_diameter=0.3, microvia_drill=0.1, pcb_color="rgba(0, 0, 0, 0.000)", schematic_color="rgba(0, 0, 0, 0.000)", wire_width=6)
        sev = dict(lib_footprint_issues="ignore", lib_footprint_mismatch="ignore", silk_over_copper="ignore", silk_overlap="ignore", silk_edge_clearance="ignore", text_height="ignore", text_thickness="ignore",
                   missing_courtyard="ignore", solder_mask_bridge="ignore", unconnected_items="error", courtyards_overlap="error", track_dangling="ignore", via_dangling="ignore", isolated_copper="ignore")
        pro = dict(board=dict(design_settings=dict(defaults={}, rules=dict(min_clearance=CLR, min_track_width=TW, min_copper_edge_clearance=0.5, min_hole_clearance=0.25, min_hole_to_hole=0.25, min_through_hole_diameter=0.3,
                                                                              min_via_diameter=0.6, min_via_annular_width=0.15), rule_severities=sev)),
                   meta=dict(filename=nm + ".kicad_pro", version=3),
                   net_settings=dict(classes=[nc("Default")] + [dict(nc(c), **getattr(s, "ncrule", {}).get(c, {})) for c in classes],      # ncrule: {lop: dict(clearance=, track_width=, via_diameter=, via_drill=)} meta=dict(version=4), net_colors=None, netclass_assignments=None,
                                     netclass_patterns=[dict(netclass=s.cls(n), pattern=n) for n in s.nets[1:]]),
                   pcbnew=dict(last_paths={}, page_layout_descr_file=""), schematic={}, sheets=[], text_variables={})
        json.dump(pro, open("%s/%s.kicad_pro" % (out, nm), "w", encoding="utf-8"), indent=1)
        nrule = 0
        with open("%s/%s.kicad_dru" % (out, nm), "w", encoding="utf-8") as fo:
            fo.write("(version 1)\n# Luat khoang cach theo cap lop dien ap - sinh tu dong (gia tri thiet ke, can ky su doi chieu tieu chuan)\n")
            for i, a in enumerate(classes):
                for b in classes[i + 1:]:
                    d = s.clear(a, b)
                    if d:
                        fo.write('(rule "%s-%s" (condition "(A.NetClass == \'%s\' && B.NetClass == \'%s\') || (A.NetClass == \'%s\' && B.NetClass == \'%s\')") (constraint clearance (min %smm)))\n' % (a, b, a, b, b, a, f(d))); nrule += 1
        with open("%s/%s-vi-tri.csv" % (out, nm), "w", encoding="utf-8-sig") as fo:
            fo.write("Ky hieu,Gia tri,Footprint giu cho,X [mm],Y [mm],Goc\n")
            for r, v, k, x, y, rot in s.place: fo.write('%s,"%s",%s,%s,%s,%d\n' % (r, v, k, f(x), f(y), rot))
        return nrule
    def drc(s, out):
        pcb = "%s/%s.kicad_pcb" % (out, s.name); rpt = "%s/%s-drc.rpt" % (out, s.name)
        subprocess.run([KICAD, "pcb", "drc", "--severity-all", "--refill-zones", "--save-board", "-o", rpt, pcb], capture_output=True, text=True)
        t = open(rpt, encoding="utf-8").read()
        nv = int(re.search(r'Found (\d+) DRC violations', t).group(1)); nu = int(re.search(r'Found (\d+) unconnected', t).group(1))
        kinds = {}
        for k in re.findall(r'^\[(\w+)\]', t, re.M): kinds[k] = kinds.get(k, 0) + 1
        return nv, nu, kinds
    def freeroute(s, out, keepouts=(), passes=30, timeout=1800, reuse=False):
        """Di day phan con lai bang Freerouting: xuat DSN (kem vung cam tam thoi), chay Freerouting khong giao dien, nhap SES vao bo goc."""
        import pcbnew
        pcb = os.path.abspath("%s/%s.kicad_pcb" % (out, s.name)); tmp = os.path.join(ROOT, "tools", "freerouting", "tam"); os.makedirs(tmp, exist_ok=True)
        dsn = os.path.join(tmp, s.name + ".dsn"); ses = os.path.join(tmp, s.name + ".ses")
        for q in ((dsn,) if reuse else (dsn, ses)):
            if os.path.exists(q): os.remove(q)
        bd = pcbnew.LoadBoard(pcb); mm = pcbnew.FromMM
        for (x1, y1, x2, y2) in keepouts:
            z = pcbnew.ZONE(bd); z.SetIsRuleArea(True); z.SetDoNotAllowTracks(True); z.SetDoNotAllowVias(True); z.SetDoNotAllowPads(False); z.SetDoNotAllowFootprints(False)
            ls = pcbnew.LSET(); [ls.AddLayer(q) for q in ((pcbnew.F_Cu, pcbnew.In1_Cu, pcbnew.In2_Cu, pcbnew.B_Cu) if s.layers == 4 else (pcbnew.F_Cu, pcbnew.B_Cu))]; z.SetLayerSet(ls)
            z.AddPolygon(pcbnew.VECTOR_VECTOR2I([pcbnew.VECTOR2I(mm(x1), mm(y1)), pcbnew.VECTOR2I(mm(x2), mm(y1)), pcbnew.VECTOR2I(mm(x2), mm(y2)), pcbnew.VECTOR2I(mm(x1), mm(y2))])); bd.Add(z)
        if not pcbnew.ExportSpecctraDSN(bd, dsn): raise RuntimeError("khong xuat duoc DSN")
        cmd = [JAVA, "-Djava.awt.headless=true", "-jar", os.path.basename(FRJAR),      # duong dan tuong doi: Java khong mo duoc duong dan co dau tieng Viet truyen qua tham so
               "--gui.enabled=false", "--api_server.enabled=false", "--usage_and_diagnostic_data.disable_analytics=true",
               "--router.max_passes=%d" % passes, "-mt", "1", "-de", "tam/%s.dsn" % s.name, "-do", "tam/%s.ses" % s.name]
        log = os.path.join(tmp, s.name + ".log")
        if not (reuse and os.path.exists(ses)):          # reuse=True: dung lai file SES da co (bo lon di day lau), chi can dat lai linh kien y nhu cu
            with open(log, "w", encoding="utf-8") as lf: subprocess.run(cmd, stdout=lf, stderr=subprocess.STDOUT, timeout=timeout, cwd=os.path.dirname(FRJAR))
        class r: stdout = open(log, encoding="utf-8", errors="replace").read()
        if not os.path.exists(ses): raise RuntimeError("Freerouting khong tao file SES - xem tools/freerouting/tam/%s.log" % s.name)
        # Doc file SES (S-expression) va ghi day/via vao file PCB. SES chua CA day co san (co dinh) lan day moi -> thay toan bo segment/via trong file.
        tok = re.findall(r'"[^"]*"|[()]|[^\s()]+', open(ses, encoding="utf-8").read()); pos = [0]
        def parse():
            t = tok[pos[0]]; pos[0] += 1
            if t != "(": return t.strip('"')
            L = []
            while tok[pos[0]] != ")": L.append(parse())
            pos[0] += 1; return L
        tree = parse(); find = lambda L, k: [x for x in L if isinstance(x, list) and x and x[0] == k]
        routes = find(tree, "routes")[0]; res = find(routes, "resolution")[0]; k = {"um": 1e-3, "mm": 1.0, "mil": 0.0254}[res[1]] / float(res[2])
        seg, via = [], []
        for net in find(find(routes, "network_out")[0], "net"):
            nid = s.nid(net[1])
            for w in find(net, "wire"):
                for pth in find(w, "path"):
                    c = [float(v) * k for v in pth[3:]]; pts = [(c[i], -c[i + 1]) for i in range(0, len(c), 2)]
                    for a, b in zip(pts, pts[1:]):
                        if a != b: seg.append('(segment (start %s %s) (end %s %s) (width %s) (layer "%s") (net %d))' % (f(a[0]), f(a[1]), f(b[0]), f(b[1]), f(max(TW, float(pth[2]) * k)), pth[1], nid))      # Freerouting doi khi bop day o chan IC -> giu be rong toi thieu TW, DRC se kiem lai
            for v in find(net, "via"):
                m = re.search(r"_(\d+):(\d+)_um", v[1]); vd, vr = (int(m.group(1)) / 1000.0, int(m.group(2)) / 1000.0) if m else (VIA_D, VIA_DR)
                via.append('(via (at %s %s) (size %s) (drill %s) (layers "F.Cu" "B.Cu") (net %d))' % (f(float(v[2]) * k), f(-float(v[3]) * k), f(vd), f(vr), nid))
        lines = [x for x in open(pcb, encoding="utf-8").read().split("\n") if not x.startswith("(segment ") and not x.startswith("(via ")]
        while lines and lines[-1].strip() in ("", ")"): lines.pop()
        open(pcb, "w", encoding="utf-8").write("\n".join(lines + seg + via) + "\n)\n")
        s.nfr = (len(seg) - s.ntrk, len(via) - s.nvia); s.ntrk, s.nvia = len(seg), len(via)
        m = re.search(r"\((\d+) unrouted and", r.stdout or ""); s.fr_unrouted = re.findall(r"\((\d+) unrouted and", r.stdout or "")[-1:] or ["?"]
        return s.nfr
    def render(s, out):
        subprocess.run([KICAD, "pcb", "render", "--side", "top", "-w", "1800", "-h", str(int(1800 * s.H / s.W)), "--zoom", "0.95", "-o", "%s/%s-render.png" % (out, s.name), "%s/%s.kicad_pcb" % (out, s.name)], capture_output=True, text=True)
    def neckdown(s, out, w=0.18, loops=6):
        """Thu hep cuc bo cac doan day bi DRC bao thieu khoang cach (Freerouting dat day lech luoi vai chuc um canh pad IC chan day).
        Chi dong toi doan day duoc neu trong bao cao; be rong day nho nhat cua bo thanh w (ghi vao .kicad_pro). Tra ve so doan da thu hep."""
        import pcbnew
        pcb = "%s/%s.kicad_pcb" % (out, s.name); pro = "%s/%s.kicad_pro" % (out, s.name); done = 0
        for _ in range(loops):
            t = open("%s/%s-drc.rpt" % (out, s.name), encoding="utf-8").read()
            hits = re.findall(r'@\(([\d.]+) mm, ([\d.]+) mm\): Track \[([^\]]+)\] on (\S+?),', "\n".join(b for b in re.split(r'(?m)^(?=\[)', t) if b.startswith("[clearance]")))
            if not hits: break
            bd = pcbnew.LoadBoard(pcb); n = 0
            for x, y, net, lay in hits:
                x, y = float(x), float(y)
                for tr in bd.GetTracks():
                    if tr.GetClass() != "PCB_TRACK" or tr.GetNetname() != net or tr.GetLayerName() != lay: continue
                    if any(abs(pcbnew.ToMM(q.x) - x) < 0.003 and abs(pcbnew.ToMM(q.y) - y) < 0.003 for q in (tr.GetStart(), tr.GetEnd())) and pcbnew.ToMM(tr.GetWidth()) > w + 1e-6:
                        tr.SetWidth(pcbnew.FromMM(w)); n += 1
            if not n:                       # da hep het co roi ma van thieu: day cac dau mut cua doan day ra xa pad 0,05 mm (keo theo cac doan cung net chung dau mut)
                for blk in re.split(r'(?m)^(?=\[)', t):
                    m = re.search(r'@\(([\d.]+) mm, ([\d.]+) mm\): Track \[([^\]]+)\] on (\S+?),', blk); mp = re.search(r'@\(([\d.]+) mm, ([\d.]+) mm\): Pad ', blk)
                    if not (blk.startswith("[clearance]") and m and mp): continue
                    x, y, px, py = float(m.group(1)), float(m.group(2)), float(mp.group(1)), float(mp.group(2)); net, lay = m.group(3), m.group(4)
                    trs = [tr for tr in bd.GetTracks() if tr.GetClass() == "PCB_TRACK" and tr.GetNetname() == net and tr.GetLayerName() == lay]
                    seg = [tr for tr in trs if any(abs(pcbnew.ToMM(q.x) - x) < 0.003 and abs(pcbnew.ToMM(q.y) - y) < 0.003 for q in (tr.GetStart(), tr.GetEnd()))]
                    for q in ({(tr.GetStart().x, tr.GetStart().y) for tr in seg} | {(tr.GetEnd().x, tr.GetEnd().y) for tr in seg}):
                        dx, dy = pcbnew.ToMM(q[0]) - px, pcbnew.ToMM(q[1]) - py; d = (dx * dx + dy * dy) ** 0.5 or 1.0
                        nq = pcbnew.VECTOR2I(q[0] + pcbnew.FromMM(0.05 * dx / d), q[1] + pcbnew.FromMM(0.05 * dy / d))
                        for tr in trs:
                            if (tr.GetStart().x, tr.GetStart().y) == q: tr.SetStart(nq); n += 1
                            if (tr.GetEnd().x, tr.GetEnd().y) == q: tr.SetEnd(nq); n += 1
                if not n: break
            pcbnew.SaveBoard(pcb, bd); done += n
            j = json.load(open(pro, encoding="utf-8")); j["board"]["design_settings"]["rules"]["min_track_width"] = w; json.dump(j, open(pro, "w", encoding="utf-8"), indent=1)
            s.drc(out)
        return done
    def widen(s, out, nets, w, loops=10):
        """Noi rong day cua cac net da cho len w; doan nao lam DRC bao loi thi tra ve be rong cu. Tra ve (so doan da noi rong, tong so doan cua cac net do)."""
        import pcbnew
        pcb = "%s/%s.kicad_pcb" % (out, s.name)
        key = lambda tr: (tr.GetNetname(), tr.GetLayerName(), tr.GetStart().x, tr.GetStart().y, tr.GetEnd().x, tr.GetEnd().y)
        segs = lambda bd: [tr for tr in bd.GetTracks() if tr.GetClass() == "PCB_TRACK"]
        bd = pcbnew.LoadBoard(pcb); old = {}
        for tr in segs(bd):
            if tr.GetNetname() in nets and pcbnew.ToMM(tr.GetWidth()) < w - 1e-6: old[key(tr)] = tr.GetWidth(); tr.SetWidth(pcbnew.FromMM(w))
        pcbnew.SaveBoard(pcb, bd); back = set()
        def dist(tr, x, y):
            ax, ay, bx, by = (pcbnew.ToMM(v) for v in (tr.GetStart().x, tr.GetStart().y, tr.GetEnd().x, tr.GetEnd().y))
            dx, dy = bx - ax, by - ay; L = dx * dx + dy * dy
            t = 0 if L == 0 else max(0, min(1, ((x - ax) * dx + (y - ay) * dy) / L))
            return ((ax + t * dx - x) ** 2 + (ay + t * dy - y) ** 2) ** 0.5
        for it in range(loops):
            nv, nu, kinds = s.drc(out)
            if os.environ.get("WIDEN_DEBUG"): print("   widen:", nv, nu, kinds, len(old) - len(back))
            if not nv and not nu: break
            t = open("%s/%s-drc.rpt" % (out, s.name), encoding="utf-8").read()
            pts = [(float(x), float(y)) for x, y in re.findall(r'@\(([\d.]+) mm, ([\d.]+) mm\)', t)]
            bd = pcbnew.LoadBoard(pcb); n = 0
            for tr in segs(bd):
                k = key(tr)
                if k in old and k not in back and (it == loops - 1 or any(dist(tr, x, y) < w / 2 + 0.6 for x, y in pts)):
                    tr.SetWidth(old[k]); back.add(k); n += 1
            if not n:
                for tr in segs(bd):
                    k = key(tr)
                    if k in old and k not in back: tr.SetWidth(old[k]); back.add(k)
            pcbnew.SaveBoard(pcb, bd)
        s.drc(out)
        return len(old) - len(back), len(old)
    def finish(s, out, nrule):
        nv, nu, kinds = s.drc(out)
        print("%s: %s x %s mm, %d footprint, %d net, %d doan day, %d via, %d luat cach dien | di day hong %d | DRC %d vi pham, %d chan chua noi %s" % (
            s.name, f(s.W), f(s.H), len(s.place), len(s.nets) - 1, s.ntrk, s.nvia, nrule, len(s.fail), nv, nu, kinds or "") + " | go-di-lai %d lan" % s.nrip)
        for x in s.fail[:12]: print("   hong:", x)
        return nv, nu
