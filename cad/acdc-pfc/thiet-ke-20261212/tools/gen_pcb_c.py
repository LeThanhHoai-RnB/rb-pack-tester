"""gen_pcb_c.py - bo C: dieu khien (MCU, do luong, bao ve cung, lai ro-le, nguon phu). Chay tu thu muc thiet-ke-20261212.
Toan bo la ha ap (<= 24 V) nen khong co luat cach dien cao ap. 4 lop: In1 = GND toan bo; In2 = AGND (nua trai, mach do) + 3V3 (nua phai, mach so).
Dat linh kien theo nhom chuc nang (xep hang tu dong trong tung o), di day bang Freerouting.
Tham so:  --chi-dat  = chi dat linh kien va kiem chong lan, khong di day."""
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import pcblib
from pcblib import *
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "gen_schematic.py"), encoding="utf-8").read()
env = {}; exec(src[src.index("MCU_L = ["):src.index('box("MCU"')], env); pcblib.MCU_ORDER = ([n for n in env["MCU_L"] if n], [n for n in env["MCU_R"] if n])   # thu tu chan TAM, lay tu schematic
# so do chan THAT: chuc nang -> cong (theo 5-firmware board_config.h, xem 1-schematic/so-do-chan-mcu.csv) -> so chan LQFP100 (datasheet DS12288 Rev 6)
import csv as _csv
FN = {"HRTIM_1A": "PA8", "HRTIM_3A": "PA9", "HRTIM_2A": "PA10", "HRTIM_4A": "PA11", "HRTIM_1B": "PB12", "HRTIM_3B": "PB13", "HRTIM_2B": "PB14", "HRTIM_4B": "PB15",
      "HRTIM_1C": "PC8", "HRTIM_3C": "PC9", "HRTIM_2C": "PC6", "HRTIM_4C": "PC7", "HRTIM_FLT": "PA12",
      "ADC_IA": "PA0", "ADC_VGA": "PA1", "ADC_IB": "PA6", "ADC_VGB": "PA7", "ADC_IC": "PB0", "ADC_VGC": "PB1", "ADC_VDCP": "PE14", "ADC_IDC": "PE15",
      "ADC_VDCN": "PE10", "ADC_VOUT": "PE11", "ADC_T1": "PE12", "ADC_T2": "PE8", "ADC_T3": "PE9", "MON_24V": "PA2", "MON_DRV": "PA3",
      "K1_CMD": "PD8", "K2_CMD": "PD9", "K3_CMD": "PD10", "K4_CMD": "PD11", "K5_CMD": "PD12", "K6_CMD": "PD13", "FLT_RST#": "PD14", "DRV_RST#": "PD15",
      "LED_RUN": "PE0", "LED_FLT": "PE1", "EPO_OK": "PE2", "K1_AUX": "PE3", "K3_AUX": "PE4", "K4_AUX": "PE5", "ADDR0": "PC0", "ADDR1": "PC1", "ADDR2": "PC2", "ADDR3": "PC3",
      "FAN_PWM": "PB4", "FAN_TACH": "PB5", "CAN_RX": "PD0", "CAN_TX": "PD1", "UART_TX": "PC10", "UART_RX": "PC11",
      "SWDIO": "PA13", "SWCLK": "PA14", "SWO": "PB3", "NRST": "PG10-NRST", "OSC_IN": "PF0-OSC_IN", "OSC_OUT": "PF1-OSC_OUT", "VBAT": "VBAT",
      "OC_FLT#": "PD2", "OV_FLT#": "PD3", "DRV_FLT_A#": "PD4", "DRV_FLT_B#": "PD5", "DRV_FLT_C#": "PD6", "FAULT_LATCHED": "PD7"}
_port = {v: k for k, v in FN.items()}; assert len(_port) == len(FN), "hai chuc nang trung mot chan"
_rows = list(_csv.reader(open("1-schematic/stm32g474-lqfp100-chan.csv", encoding="utf-8-sig")))[1:]
pcblib.MCU_PINS = [_port.get(nm, nm) for n, nm in _rows]; assert len(pcblib.MCU_PINS) == 100 and not set(FN.values()) - {nm for n, nm in _rows}
pcblib.TW = 0.25                                         # day tin hieu 0,25 mm: buoc chan MCU 0,5 mm can du khe ho 0,2 mm
OUT = "3-layout"; W, H = 220.0, 160.0; XS = 74.0          # XS: ranh gioi nua tuong tu (trai) / nua so (phai) tren lop In2
comps = load("C"); b = Board("rb-acdc-c", W, H, "RB AC/DC BO C DIEU KHIEN")
b.loose = True; b.region = lambda n: None; b.cls = lambda n: "Default"; b.clear = lambda a, c: 0
used = []
def put(r, x, y, rot=0):
    bw, bh = footprint(comps[r])[2]
    if rot in (90, 270): bw, bh = bh, bw
    b.add(r, comps[r], x, y, rot); used.append((r, x - bw / 2 - 0.25, y - bh / 2 - 0.25, x + bw / 2 + 0.25, y + bh / 2 + 0.25))
def box(refs, x, y, w, gap=2.0, title=None):
    """xep cac linh kien thanh hang tu trai sang phai trong o rong w, tu dong xuong hang; tra ve y day o."""
    if isinstance(refs, str): title = title or refs; refs = group(comps, refs)
    rows, row, cx = [], [], x
    for r in refs:
        bw = footprint(comps[r])[2][0]
        if row and cx + bw > x + w: rows.append(row); row, cx = [], x
        row.append(r); cx += bw + gap
    rows.append(row); cy = y
    if title: b.text(title, x, cy + 0.6, 0.8); cy += 1.8
    for row in rows:
        rh = max(footprint(comps[r])[2][1] for r in row); yc = math.ceil(cy + rh / 2 + 0.9); cx = x      # +0.9: cho chu ky hieu phia tren
        for r in row:
            bw = footprint(comps[r])[2][0]; xc = math.ceil(cx + bw / 2); put(r, xc, yc); cx = xc + bw / 2 + gap
        cy = yc + rh / 2 + gap * 0.6
    return cy
X = dict(zip(["VS", "GA", "GB", "GC", "HA", "HB", "HC", "HDC", "NTC", "COIL", "AUX"], group(comps, "X")))
# ---- nua trai: mach do (tuong tu)
put(X["VS"], 30, 7)
for k in range(6): box("VS%d" % k, 4 + (k % 2) * 35, 13 + (k // 2) * 14, 31)
for k, c in enumerate(("HA", "HB", "HC", "HDC")):
    put(X[c], 5, 66 + k * 17, 90); box("IS%d" % k, 11, 57 + k * 17, 60)
box("THR", 4, 125, 68)
for k in range(3): box("NTC%d" % k, 4 + k * 23, 141, 20)
put(X["NTC"], 30, 155)
box("MON", 46, 150, 30)
# ---- giua: MCU
put(group(comps, "MCU")[0], 108, 52)
box("DEC", 84, 22, 44); box("DBG", 84, 2, 40); box("XTAL", 84, 64, 18); box("RST", 104, 64, 12); box("PU", 118, 64, 22); box("ADDR", 141, 24, 12)
# ---- phai: logic khoa xung + giac ra 3 bo driver, CAN cach ly
box("LOG", 146, 40, 50, gap=2.5)
for k, c in enumerate(("GA", "GB", "GC")): put(X[c], 212, 38 + k * 40, 90)
box("CAN", 150, 2, 66, gap=3.0)
# ---- duoi: lai cuon contactor, tiep diem phu, EPO, quat, nguon phu
for k in range(6): box("DRV%d" % (k + 1), 80 + (k % 3) * 20, 78 + (k // 3) * 19, 19)
for k in range(3): box("AUX%d" % k, 80 + k * 20, 117, 17)
box("EPO", 80, 127, 40); box("FAN", 80, 139, 58); box("K1PICK", 142, 80, 30); box("BUF5", 142, 86, 30)
put(X["COIL"], 96, 155); put(X["AUX"], 124, 155)
box("PSU", 142, 98, 62, gap=1.5)
for x, y in ((4, 4), (W - 4, 4), (4, H - 4), (W - 4, H - 4)): b.hole(x, y)
miss = set(comps) - {u[0] for u in used}; assert not miss, ("chua dat", miss)
bad = [(a[0], c[0]) for i, a in enumerate(used) for c in used[i + 1:] if a[1] < c[3] and c[1] < a[3] and a[2] < c[4] and c[2] < a[4]]
bad += [(a[0], "mep bo") for a in used if a[1] < 0.5 or a[2] < 0.5 or a[3] > W - 0.5 or a[4] > H - 0.5]
bad += [(a[0], "lo vit") for a in used for hx, hy in ((4, 4), (W - 4, 4), (4, H - 4), (W - 4, H - 4)) if a[1] < hx + 3.5 and hx - 3.5 < a[3] and a[2] < hy + 3.5 and hy - 3.5 < a[4]]
print("dat %d linh kien, chong lan: %d" % (len(used), len(bad)), bad[:30])
b.plane("GND", "In1.Cu", 1.5, 1.5, W - 1.5, H - 1.5)
b.plane("AGND", "In2.Cu", 1.5, 1.5, XS, H - 1.5); b.plane("+3V3", "In2.Cu", XS + 1.0, 1.5, W - 1.5, H - 1.5)
b.text("NUA TUONG TU (AGND)", 4, H - 1.5 - 3, 1.0, "Cmts.User"); b.text("NUA SO (GND, 3V3)", XS + 4, H - 1.5 - 3, 1.0, "Cmts.User")
b.route(skip=set(b.nets[1:])); nr = b.write(OUT)
if bad or "--chi-dat" in sys.argv: b.render(OUT); sys.exit(1 if bad else 0)
nf = b.freeroute(OUT, passes=45, timeout=2100, reuse="--dung-lai" in sys.argv)   # --dung-lai: dung ket qua Freerouting da co
print("   Freerouting them %d doan day, %d via" % nf)
v, u = b.finish(OUT, nr)
if v and not u:
    nn = b.neckdown(OUT)            # vai doan day canh pad vi dieu khien thieu 0,03-0,06 mm: thu hep rieng doan do xuong 0,18 mm
    v, u, kinds = b.drc(OUT); print("   thu hep %d doan day xuong 0,18 mm -> DRC %d vi pham, %d chan chua noi %s" % (nn, v, u, kinds or ""))
b.render(OUT)
sys.exit(1 if v or u else 0)
