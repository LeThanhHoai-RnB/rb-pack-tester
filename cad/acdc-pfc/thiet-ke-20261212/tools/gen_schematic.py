"""gen_schematic.py - sinh schematic KiCad cho bo AC/DC 3 muc NPC hai chieu 50 kW (clean-room Red-Blue).
Chay:  <KiCad python> gen_schematic.py <thu_muc_ra>
Ra: rb-acdc.kicad_sch (goc) + 4 trang con + rb.kicad_sym + bom-day-du.csv
Gia tri linh kien lay tu bang VAL (da chinh theo mo phong giai doan 2)."""
import sys, os, csv
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kisch import *

OUT = sys.argv[1]
u = lambda n: round(n * 2.54, 3)
P = lambda x, y: (u(x), u(y))

VAL = dict(
    L1="300uH 100Arms Isat>=200A", L2="50uH 100Arms", CF="20uF 480VAC MKP", RD="0R5 50W",
    RPRE_AC="22R 50W xung>=200J", RPRE_DC="220R xung>=1kJ", RDIS="750R xung>=1kJ",
    CBUS="1000uF 400V 105C", RBAL="150k 3W", CSN="2.2uF 900V film",
)

# ---------------------------------------------------------------- ky hieu bo sung
defsym("DU_V", "D", [([line((-1.27, -1.27), (1.27, -1.27), (0, 1.27), (-1.27, -1.27)), line((-1.27, 1.27), (1.27, 1.27))],
                      [("2", "K", 0, 2.54, 270, 1.27), ("1", "A", 0, -2.54, 90, 1.27)])])
_two = None
gsw, gcoil, gl = SYMS["SW_H"].units[0][0], SYMS["COIL_V"].units[0][0], SYMS["L_H"].units[0][0]
hp = lambda a, b: [(a, a, -3.81, 0, 0, 1.27), (b, b, 3.81, 0, 180, 1.27)]
vp = lambda a, b: [(a, a, 0, 3.81, 270, 1.27), (b, b, 0, -3.81, 90, 1.27)]
defsym("CONT3A", "K", [(gsw, hp("1", "2")), (gsw, hp("3", "4")), (gsw, hp("5", "6")), (gcoil, vp("A1", "A2")), (gsw, hp("13", "14"))])
defsym("REL3", "K", [(gsw, hp("1", "2")), (gsw, hp("3", "4")), (gsw, hp("5", "6")), (gcoil, vp("A1", "A2"))])
defsym("CONT1A", "K", [(gsw, hp("1", "2")), (gcoil, vp("A1", "A2")), (gsw, hp("13", "14"))])
defsym("REL1", "K", [(gsw, hp("1", "2")), (gcoil, vp("A1", "A2"))])
defsym("CMC3", "FL", [(gl, hp("1", "2")), (gl, hp("3", "4")), (gl, hp("5", "6"))])
defsym("XTAL_H", "Y", [([rect(-1.0, -1.6, 1.0, 1.6), line((-1.7, -1.6), (-1.7, 1.6)), line((1.7, -1.6), (1.7, 1.6)), line((-2.54, 0), (-1.7, 0)), line((1.7, 0), (2.54, 0))],
                        [("1", "1", -3.81, 0, 0, 1.27), ("2", "2", 3.81, 0, 180, 1.27)])])

SP = ["", ""]
box("HALL", "U", left=["P+"], right=["P-"], bottom=["V+", "M", "V-"])
box("GDRV", "U", left=["VCC1"] + SP + ["IN+"] + SP + ["IN-"] + SP + ["RDY"] + SP + ["FLT#"] + SP + ["RST#"] + SP + ["GND1"],
    right=["DESAT"] + SP + ["VCC2"] + SP + ["OUTH"] + SP + ["OUTL"] + SP + ["CLAMP"] + SP + ["GND2"] + SP + ["VEE2"])
box("ISODCDC", "PS", left=["VIN"] + SP + ["GND"], right=["+V"] + SP + ["COM"] + SP + ["-V"])
box("ISO5", "PS", left=["VIN"] + SP + ["GND"], right=["+V"] + SP + ["COM"])
box("ISOAMP", "U", left=["VDD1"] + SP + ["IN"] + SP + ["GND1"], right=["VDD2", "", "OUTP", "", "OUTN", "", "GND2"])
box("OPA", "U", left=["IN+", "", "IN-"], right=["", "OUT", ""], top=["V+"], bottom=["V-"])
box("CMP2", "U", left=["1IN+", "1IN-", "", "2IN+", "2IN-"], right=["1OUT", "", "", "2OUT", ""], top=["V+"], bottom=["V-"])
box("AND8", "U", left=["A", "B", "C", "D", "E", "F", "G", "H"], right=["", "", "", "Y"], top=["VCC"], bottom=["GND"])
box("LATCH", "U", left=["S#", "", "R#"], right=["Q", "", "Q#"], top=["VCC"], bottom=["GND"])
box("BUFST", "U", left=["A"], right=["Y"], top=["VCC"], bottom=["GND"])
box("AND4", "U", left=["1A", "1B", "2A", "2B", "3A", "3B", "4A", "4B"], right=["1Y", "", "2Y", "", "3Y", "", "4Y", ""], top=["VCC"], bottom=["GND"])
box("VREF", "U", left=["VIN", "GND"], right=["VOUT"])
box("VREFD", "U", left=["VIN", "GND"], right=["VOUT", "VREF"])      # TI REF2033: VOUT = VBIAS 1,65 V, VREF = 3,3 V
box("AND4X2", "U", left=["1A", "1B", "1C", "1D", "2A", "2B", "2C", "2D"], right=["", "1Y", "", "", "", "2Y", "", ""], top=["VCC"], bottom=["GND"])   # SN74LV21A
box("AND2X2", "U", left=["1A", "1B", "2A", "2B"], right=["1Y", "", "2Y", ""], top=["VCC"], bottom=["GND"])   # SN74LVC2G08
box("BUF8", "U", left=["A%d" % i for i in range(1, 9)], right=["Y%d" % i for i in range(1, 9)], top=["VCC"], bottom=["GND"])   # SN74AHCT541, OE1#/OE2# noi GND
box("DCDC", "PS", left=["VIN", "GND"], right=["VOUT"])
box("DCDC2", "PS", left=["VIN", "GND"], right=["+VO", "COM", "-VO"])
box("ISOCAN", "U", left=["VCC1", "TXD", "RXD", "GND1"], right=["VCC2", "CANH", "CANL", "GND2"])
box("OPTO", "U", left=["A", "K"], right=["C", "E"])
box("DIP4", "SW", left=["1", "2", "3", "4"], right=["8", "7", "6", "5"])
def conn(n):
    nm = "CONN%d" % n
    if nm not in SYMS: box(nm, "J", right=[str(i + 1) for i in range(n)], w=7.62)
    return nm
MCU_L = ["ADC_IA", "ADC_IB", "ADC_IC", "ADC_VGA", "ADC_VGB", "ADC_VGC", "ADC_VDCP", "ADC_VDCN", "ADC_VOUT", "ADC_IDC", "ADC_T1", "ADC_T2", "ADC_T3", "MON_24V", "MON_DRV", "",
         "NRST", "SWDIO", "SWCLK", "SWO", "", "OSC_IN", "OSC_OUT", "", "VDD", "VBAT", "VDDA", "VREF+", "VSS", "VSSA", "", "UART_TX", "UART_RX", "", "ADDR0", "ADDR1", "ADDR2", "ADDR3"]
MCU_R = ["HRTIM_%d%s" % (n, p) for p in "ABC" for n in (1, 2, 3, 4)] + ["", "HRTIM_FLT", "FLT_RST#", "DRV_RST#", "", "CAN_TX", "CAN_RX", ""] + \
        ["K%d_CMD" % k for k in range(1, 7)] + ["FAN_PWM", "FAN_TACH", "", "K1_AUX", "K3_AUX", "K4_AUX", "EPO_OK", "", "LED_RUN", "LED_FLT", "", "OC_FLT#", "OV_FLT#", "DRV_FLT_A#", "DRV_FLT_B#", "DRV_FLT_C#", "FAULT_LATCHED"]
box("MCU", "U", left=MCU_L, right=MCU_R, w=45.72)

prj = Project("rb-acdc")

# linh kien nao thuoc bo nao: theo tien to cua "cap linh kien"; khong khop -> bo mac dinh cua trang (sh.board)
BOARD_RULES = [("2 diode nhanh 1 kV noi tiep (DESAT kenh 1", "P1"), ("Ro-le han bo AC 1 cuc", "R"), ("Dien tro giu cuon K1", "R"), ("Contactor DC K3/K4", "KHUNG"), ("Cau chi nhanh xa gPV", "KHUNG"), ("Cau chi 2 A cham 5x20", "C"), ("LDO 3.3 V 150 mA", "S"), ("Tu gom 1 uF X7R 25 V", "S"), ("Cam bien dong Hall", "KHUNG"), ("Cau chi DC gBat 80 A", "KHUNG"), ("Cau chi day do 1 A 10x38 (690 VAC)", "P2"), ("Terminal M8", "KHUNG"), ("Cau chi ban dan aR", "KHUNG"), ("Cau chi nhanh", "KHUNG"), ("Cau chi day do", "KHUNG"), ("Cuon chan common-mode", "KHUNG"), ("Varistor 510", "P2"), ("Tu X2", "P2"), ("Tu Y2", "P2"), ("Dien tro dap tu Y", "P2"),
               ("Contactor 3P", "KHUNG"), ("Ro-le 3 cuc 16 A", "P2"), ("Dien tro nap day quan", "KHUNG"), ("Cuon cam phia", "KHUNG"), ("Dien tro dap LCL", "KHUNG"), ("Tu loc AC MKP", "P2"),
               ("Ong phong khi", "P2"), ("Dien tro xa", "KHUNG"), ("Contactor nap mem AC", "KHUNG"), ("Contactor DC 1500", "KHUNG"), ("Dien tro nap DC 220", "KHUNG"),
               ("Dien tro cao ap 402 k", "S"), ("Khuech dai cach ly", "S"), ("Tu 1 nF C0G", "S"), ("DC/DC cach ly 1 W 5 V->5 V, cach ly tang cuong", "S"), ("NTC 10 k dau cot", "KHUNG")]
def board_of(sh, cls):
    for pre, b in BOARD_RULES:
        if cls.startswith(pre): return b
    if cls.endswith("25 ppm"): return "S"          # dien tro shunt cua bo chia ap
    return sh.board
def mk(sh):
    S = lambda name, ref, val, x, y, **k: sh.sym(name, ref, val, u(x), u(y), board=board_of(sh, k.get("cls", "")), **k)
    G = lambda p, n, d="R", **k: sh.lab(p, n, d, g=True, **k)
    return S, G

# ================================================================ TRANG 1: CONG SUAT
def power():
    sh = Sheet(prj, "acdc-1-cong-suat.kicad_sch", "1 - Cong suat", "User 1110 350")
    sh.board = "P1"
    S, G = mk(sh)
    sh.text(u(10), u(6), "BO AC/DC HAI CHIEU 50 kW - 3 PHA 380/400 V - NPC 3 MUC - BUS 880 V (+-440 V)  |  ban thiet ke clean-room Red-Blue, CHUA duoc ky su DTCS review", 3.2, True)
    # --- J1 luoi
    sh.frame(u(6), u(14), u(140), u(96), "A. Dau vao luoi: cau chi - chong set - EMI - contactor + soft start AC - loc LCL - do dong")
    j = S(conn(4), "J", "LUOI 3P+PE (M8)", 12, 110, cls="Terminal M8 4 cuc 100A")
    for i, n in enumerate(["GRID_L1", "GRID_L2", "GRID_L3", "PE"]): G(j[str(i + 1)], n)
    ys = {"A": 30, "B": 52, "C": 74}
    for k, (ph, y) in enumerate(ys.items(), 1):
        sh.group = "AC_" + ph
        p0 = P(24, y); G(p0, "GRID_L%d" % k, "L", stub=0)
        F = S("FUSE_H", "F", "aR 160A 690VAC", 30, y, cls="Cau chi ban dan aR 160 A / 690 VAC, I2t < I2t van")
        sh.w(p0, F["1"])
        cm = S("CMC3", "FL1", "CMC 3P 100A ~0.5mH", 50, y, unit=k, cls="Cuon chan common-mode 3 pha 100 A, loi nanocrystalline")
        sh.w(F["2"], cm[str(2 * k - 1)])
        G(P(36, y), "VG_%s" % ph, "U")
        mv = S("MOV_V", "RV", "S20K510 6.5kA", 36, y + 4, cls="Varistor 510 VAC, dia 20 mm, Imax 6.5 kA 8/20 (bao ve tinh; chong set chinh dat o so cap bien ap)"); G(mv["1"], "FVG_%s" % ph, "R", stub=0); G(mv["2"], "MOV_N", "D")
        cx = S("C_V", "C", "X2 2.2uF 310VAC", 42, y + 4, cls="Tu X2 2.2 uF 310 VAC"); G(cx["1"], "FVG_%s" % ph, "R", stub=0); G(cx["2"], "XN_GRID", "D")
        k1 = S("CONT3A", "K1", "3 x Omron G9KA-1A1B-E (ro-le han bo)", 74, y, unit=k, cls="Ro-le han bo AC 1 cuc 1000 VAC / 300 A co tiep diem phu NC kieu mirror (Omron G9KA-1A1B-E), 3 cai = 1 cai moi pha, chi dong/mo khi dong = 0, cuon 24 V 6 W phai ha ap giu 41-55 %")
        sh.w(cm[str(2 * k)], k1[str(2 * k - 1)]); G(P(66, y), "VC_%s" % ph, "U")
        cx2 = S("C_V", "C", "X2 2.2uF 310VAC", 58, y + 4, cls="Tu X2 2.2 uF 310 VAC"); G(cx2["1"], "FVC_%s" % ph, "L", stub=0); G(cx2["2"], "XN_CONV", "D")
        cy = S("C_V", "C", "Y2 4.7nF", 62, y + 4, cls="Tu Y2 4.7 nF 300 VAC"); G(cy["1"], "FVG_%s" % ph, "R", stub=0)   # 13/12/2026: tu Y chuyen sang PHIA LUOI cua cuon chan (EMC, tai lieu 11)
        ry = S("R_V", "RY%d" % k, "68R 2W dap Y", 62, y + 7, cls="Dien tro dap tu Y 68 Ohm 2 W chiu xung, chan xuyen lo"); sh.w(cy["2"], ry["1"]); G(ry["2"], "PE", "D")
        # soft start AC: K2 + R bac cau qua K1
        k2 = S("REL3", "K2", "Contactor nap mem AC 3P (ray DIN)", 70.5, y - 5, unit=k, cls="Contactor nap mem AC 3 cuc 16 A AC-1 / 400 VAC, cuon 24 VDC, gan ray DIN (duyet 13/12, ho so 26 muc 1)")
        rp = S("R_H", "R", VAL["RPRE_AC"], 76, y - 5, cls="Dien tro nap day quan vo nhom, chiu xung")
        G(k2[str(2 * k - 1)], "FVC_%s" % ph, "L"); sh.w(k2[str(2 * k)], rp["1"]); G(rp["2"], "PRF_%s" % ph, "R")
        sh.prj.ref("L")   # L1/L3/L5 (cuon 50 uH phia luoi) DA BO 13/12/2026: dien cam ro bien ap cach ly thay the; giu so de L2/L4/L6 va cac L khac khong doi ten
        l1 = S("L_H", "L", VAL["L1"], 106, y, cls="Cuon cam phia bo bien doi 300 uH, 100 Arms, Isat >= 200 A, loi bot/amorphous")
        sh.w(k1[str(2 * k)], l1["1"])
        rd = S("R_V", "R", VAL["RD"], 96, y + 4, cls="Dien tro dap LCL 0.5 Ohm 50 W khong cam"); G(P(96, y), "LM_%s" % ph, "U"); G(rd["1"], "CFF_%s" % ph, "L", stub=0)
        cf = S("C_V", "C", VAL["CF"], 96, y + 7, cls="Tu loc AC MKP 20 uF 350 VAC (dau sao, chiu ap pha)"); sh.w(rd["2"], cf["1"]); G(rd["2"], "CFT_%s" % ph, "R"); G(cf["2"], "CF_N", "D")
        h = S("HALL", "U", "LEM LA 205-S 1:2000 (bat khung, day xuyen lo)", 118, y, cls="Cam bien dong Hall vong kin, In 100-150 Arms, +-300 A dinh, cap +-15 V, cach ly tang cuong")
        sh.w(l1["2"], h["P+"]); sh.w(h["P-"], P(130, y)); G(P(130, y), "PH%s_SW" % ph, "R", stub=0)
        G(h["V+"], "+15V_H", "D"); G(h["M"], "IHALL_%s" % ph, "D", stub=5.08); G(h["V-"], "-15V_H", "D", stub=7.62)
    # cau chi nhanh re (gan khung, sat diem re): day 2.5 mm2 re tu mach 125 A phai co bao ve rieng
    sh.frame(u(30), u(98.5), u(140), u(114.5), "A2. Cau chi nhanh re 10x38 (gan khung, sat diem re): vao P2 phia luoi / sau cuon chan / nhanh tu loc Cf / day ve dien tro nap")
    for k, ph in enumerate("ABC"):
        sh.group = "FB"
        for x, src, dst, val, cl in ((46, "VG_%s", "FVG_%s", "gG 20A 500VAC 10x38", "Cau chi nhanh gG 20 A / 500 VAC 10x38, de cau chi 3 cuc (nhanh vao bo P2 phia luoi)"),
                                     (82, "VC_%s", "FVC_%s", "gG 20A 500VAC 10x38", "Cau chi nhanh gG 20 A / 500 VAC 10x38, de cau chi 3 cuc (nhanh vao bo P2 sau cuon chan)"),
                                     (110, "LM_%s", "CFF_%s", "gG 25A 500VAC 10x38", "Cau chi nhanh gG 25 A / 500 VAC 10x38, de cau chi 3 cuc (nhanh tu loc Cf)")):
            fb = S("FUSE_H", "FB", val, x, 103.5 + 4 * k, cls=cl); G(fb["1"], src % ph, "L"); G(fb["2"], dst % ph, "R")
    for k, ph in enumerate("ABC"):   # FB10-12: bao ve doan day tu dien tro nap AC ve phia tai cua K1 (cau chi bat sat coc K1)
        sh.group = "FB"
        fb = S("FUSE_H", "FB", "gG 20A 500VAC 10x38", 132, 103.5 + 4 * k, cls="Cau chi nhanh gG 20 A / 500 VAC 10x38, de 3 cuc bat sat coc K1 (day ve cua dien tro nap AC)"); G(fb["1"], "LM_%s" % ph, "L"); G(fb["2"], "PRF_%s" % ph, "R")
    sh.group = "GDT"
    gdt = S("MOV_V", "GDT", "GDT 600V 20kA", 30, 88, cls="Ong phong khi 600 V"); G(gdt["1"], "MOV_N", "U"); G(gdt["2"], "PE", "D")
    sh.text(u(44), u(88), "XN_GRID, XN_CONV, CF_N: diem sao tha noi (khong noi N / NP).\nMOV noi sao -> GDT -> PE. K2+R (soft start AC) bac cau qua K1.\nVG_A/B/C: lay ap luoi TRUOC K1 de PLL dong bo truoc khi dong.", 1.8)
    # --- 3 nhanh NPC
    sh.frame(u(142), u(14), u(248), u(96), "B. Cau NPC 3 muc (moi pha 1 module: 4 IGBT 1200 V + 2 diode kep)  +  tu film sat module")
    for i, ph in enumerate("ABC"):
        x = 152 + 33 * i; sh.group = "NPC_" + ph
        q = [S("IGBT", "Q", "S%d%s 1200V 150-200A" % (n + 1, ph), x, 30 + 12 * n, cls="1/4 module NPC 3 muc 1200 V / 150-200 A (1 module / pha, co NTC)") for n in range(4)]
        sh.w(q[0]["C"], P(x, 20)); sh.w(q[0]["E"], q[1]["C"]); sh.w(q[1]["E"], q[2]["C"]); sh.w(q[2]["E"], q[3]["C"]); sh.w(q[3]["E"], P(x, 76))
        sh.w(P(x - 8, 48), P(x, 48)); G(P(x - 8, 48), "PH%s_SW" % ph, "L", stub=0)
        d5 = S("DU_V", "D", "D5%s kep 1200V" % ph, x + 8, 42, cls="Diode kep trong module NPC")
        d6 = S("DU_V", "D", "D6%s kep 1200V" % ph, x + 8, 54, cls="Diode kep trong module NPC")
        sh.wv(d5["K"], P(x, 36)); sh.w(d5["A"], P(x + 8, 48)); sh.w(d6["K"], P(x + 8, 48)); sh.wv(d6["A"], P(x, 60))
        G(P(x + 8, 48), "NP", "R")
        G(P(x, 36), "E1%s" % ph, "L", stub=5.08); G(P(x, 60), "E3%s" % ph, "L", stub=5.08)
        for n in range(4): G(q[n]["G"], "G%d%s" % (n + 1, ph), "L")
        c1 = S("C_V", "C", VAL["CSN"], x + 19, 30, cls="Tu film DC-link 2.2 uF 900 V, ESL thap, bat thang len cuc module")
        c2 = S("C_V", "C", VAL["CSN"], x + 19, 66, cls="Tu film DC-link 2.2 uF 900 V, ESL thap, bat thang len cuc module")
        sh.w(c1["1"], P(x + 19, 20)); G(c1["2"], "NP", "D"); G(c2["1"], "NP", "U"); sh.w(c2["2"], P(x + 19, 76))
    sh.w(P(152, 20), P(354.5, 20)); sh.w(P(152, 76), P(354.5, 76))
    G(P(152, 20), "DCP", "L", stub=5.08); G(P(152, 76), "DCN", "L", stub=5.08)
    # --- bank tu
    sh.frame(u(250), u(14), u(330), u(96), "C. Tu bus chia doi: moi nua 6 nhanh x (2 tu noi tiep) = 3000 uF / nua, co dien tro can bang")
    sh.group = "BUS"
    for jx in range(6):
        xb = 262 + 11 * jx
        for (ya, yb, top, bot) in ((26, 36, 20, 44), (54, 64, 44, 76)):
            ca = S("CP_V", "C", VAL["CBUS"], xb, ya, cls="Tu hoa snap-in 1000 uF 400 V 105 C, dong gon cao")
            cb = S("CP_V", "C", VAL["CBUS"], xb, yb, cls="Tu hoa snap-in 1000 uF 400 V 105 C, dong gon cao")
            sh.w(P(xb, top), ca["1"]); sh.w(ca["2"], cb["1"]); sh.w(cb["2"], P(xb, bot))
            for yc in (ya, yb):
                r = S("R_V", "R", VAL["RBAL"], xb + 4, yc, cls="Dien tro can bang 150 k 3 W 500 V")
                sh.w(r["1"], P(xb, yc - 1.5)); sh.w(r["2"], P(xb, yc + 1.5))
    sh.w(P(256, 44), P(262 + 55, 44)); G(P(256, 44), "NP", "L", stub=0)
    # den bao "bus con dien" (yeu cau 15, phuong an A, anh Hoai chon 13/12): chuoi 6 x 120 k + LED noi THANG DCP-DCN, khong qua cau chi, khong can nguon phu
    sh.text(u(254), u(84.5), "Den bao BUS CON DIEN: 1,2 mA o 880 V, ~80 uA o 60 V. LED tat KHONG co nghia la an toan - phai do truoc khi cham.", 1.3)
    nodes = ["DCP", "IND_P1", "IND_P2", "IND_A", "IND_K", "IND_N1", "IND_N2", "DCN"]
    for i in range(7):
        if i == 3:
            dl = S("LED_V", "DL1", "LED do hieu suat cao", 258 + 10 * i, 90, cls="LED do 0805 hieu suat cao (den bao bus con dien)"); G(dl["1"], nodes[i], "U"); G(dl["2"], nodes[i + 1], "D")
            dz = S("D_V", "DZ1", "Zener 5V1 (bao ve LED)", 320, 90, cls="Zener 5,1 V 0,5 W SOD-123 (song song LED: giu chuoi kin neu LED ho mach)"); G(dz["1"], nodes[i + 1], "U"); G(dz["2"], nodes[i], "D")      # chan 1 (tren) = anot -> IND_K; chan 2 (duoi) = catot -> IND_A
        else:
            ri = S("R_V", "RL%d" % (i + 1 if i < 3 else i), "120k 1W 2512", 258 + 10 * i, 90, cls="Dien tro den bao bus 120 k 1 % 1 W 2512, ap lam viec >= 200 V"); G(ri["1"], nodes[i], "U"); G(ri["2"], nodes[i + 1], "D")
    # --- cong DC
    sh.frame(u(332), u(8), u(425), u(96), "D. Cong DC: xa tu - cau chi - do dong - contactor + soft start DC")
    sh.group = "DC"
    rdis = S("R_V", "R", VAL["RDIS"], 338, 30, cls="Dien tro xa 750 Ohm, chiu xung >= 1 kJ, co cau chi nhiet")   # cau chi nhiet khong cat duoc DC cao ap -> them cau chi gPV fdis
    k6 = S("REL1", "K6", "TE ECK100BH5AAA 1000V (xa, thuong MO)", 342, 40, unit=1, cls="Contactor DC K3/K4 1000 VDC / 100 A o 85 C, hai chieu, cuon 24 VDC 6 W, tiep diem phu NO - TE ECK100BH5AAA (kho RB), coc M5; chi dung khi bus + nguong qua ap <= 1000 V")   # 13/12: cat duoc 0,88 A o 880 V neu bus bi nuoi khi dang xa; tiep diem phu K6 khong noi
    fdis = S("FUSE_H", "F", "gPV 2A 1500VDC 10x85", 352, 40, cls="Cau chi nhanh xa gPV 2 A / 1500 VDC 10x85, lop du phong thu hai (chong ngan mach nhanh xa; KHONG bao ve qua tai dien tro - viec do la firmware nha K6). CHUA CHON MA")
    sh.w(P(338, 20), rdis["1"]); sh.w(rdis["2"], P(338, 40), k6["1"]); G(P(338, 40), "DIS_R", "L"); sh.w(k6["2"], fdis["1"]); G(fdis["2"], "DCN", "R")
    for (y, fn, kn, net) in ((20, "F", "K3", "OUT_P"), (76, "F", "K4", "OUT_N")):
        f4 = S("FUSE_H", "F", "gBat 80A 1500VDC NH1XL", 356, y, cls="Cau chi DC gBat 80 A / 1500 VDC, NH1XL bat bu-long len thanh cai")
        kk = S("CONT1A", kn, "TE ECK100BH5AAA 1000V", 384, y, unit=1, cls="Contactor DC K3/K4 1000 VDC / 100 A o 85 C, hai chieu, cuon 24 VDC 6 W, tiep diem phu NO - TE ECK100BH5AAA (kho RB), coc M5; chi dung khi bus + nguong qua ap <= 1000 V")
        if y == 20:
            hd = S("HALL", "U", "LEM LA 205-S 1:2000 (bat khung, day xuyen lo)", 366, y, cls="Cam bien dong Hall vong kin +-150 A, cap +-15 V")
            sh.w(f4["2"], hd["P+"]); sh.w(hd["P-"], kk["1"])
            G(hd["V+"], "+15V_H", "D"); G(hd["M"], "IHALL_DC", "D", stub=5.08); G(hd["V-"], "-15V_H", "D", stub=7.62)
            k5 = S("REL1", "K5", "TE ECK100BH5AAA 1000V (nap DC)", 379, 13, unit=1, cls="Contactor DC K3/K4 1000 VDC / 100 A o 85 C, hai chieu, cuon 24 VDC 6 W, tiep diem phu NO - TE ECK100BH5AAA (kho RB), coc M5; chi dung khi bus + nguong qua ap <= 1000 V")   # 13/12: dung chung ma voi K3/K4 (kho RB); tiep diem phu cua K5 khong dung
            r5 = S("R_H", "R", VAL["RPRE_DC"], 386, 13, cls="Dien tro nap DC 220 Ohm, chiu xung >= 1 kJ")
            sh.w(P(374, 20), P(374, 13), k5["1"]); sh.w(k5["2"], r5["1"]); G(P(374, 20), "DCF_P", "D"); G(P(374, 20), "DCF_P", "L"); G(P(382, 13), "PRE_DC", "U"); G(k5["2"], "PRE_DC", "U"); sh.w(r5["2"], P(392, 13), P(392, 20))   # moi nhan dat 2 lan: net chi con tren khung, tranh canh bao nhan don
        else:
            sh.w(f4["2"], kk["1"])
        sh.w(kk["2"], P(400, y)); G(P(400, y), net, "R", stub=0)
    j2 = S(conn(3), "J", "CONG DC (M8)", 410, 48, cls="Terminal M8 1500 V"); G(j2["1"], "OUT_P"); G(j2["2"], "OUT_N"); G(j2["3"], "PE")
    sh.text(u(350), u(84), "K6 thuong MO (tu 13/12): bo dieu khien dong chu dong de xa (ve <60 V trong ~5 s); mat nguon dieu khien -> chi con xa cham qua R can bang (~7 phut).\nLogic cam: K6 dong chi khi K1,K3,K4 da mo va PWM khoa. Neu sau 0,5 s bus khong tut -> firmware nha K6 (ECK100B cat duoc) va khoa xa.\nK5+R: nap tu tu bus DC chung (khi module khac da len ap) truoc khi dong K3/K4.", 1.8)
    # --- cuon day + tiep diem phu
    sh.frame(u(142), u(100), u(330), u(128), "E. Cuon contactor / ro-le (nguon +24V_SAFE da qua vong EPO) va tiep diem phu")
    sh.group = "COIL"
    kinds = {"K1": ("CONT3A", 4, 5), "K2": ("REL3", 4, None), "K3": ("CONT1A", 2, 3), "K4": ("CONT1A", 2, 3), "K5": ("REL1", 2, None), "K6": ("REL1", 2, None)}
    for i, (kn, (sy, cu, au)) in enumerate(kinds.items()):
        c = S(sy, kn, "cuon 24VDC", 152 + 14 * i, 112, unit=cu, bom=False)
        G(c["A1"], "+24V_SAFE", "U"); G(c["A2"], "COIL_%s" % kn, "D")
        if kn == "K1":
            rh = S("R_H", "R", "3 x 100R 5W (giu K1)", 152, 122, cls="Dien tro giu cuon K1 100 Ohm 5 W day quan, 3 cai (1 cai noi tiep moi cuon ro-le, dat tren bo ro-le AC)"); G(rh["1"], "COIL_K1", "L"); G(rh["2"], "COIL_K1H", "R")
        if au:
            a = S(sy, kn, "phu NC x3 noi tiep (mirror)" if kn == "K1" else "phu NO", 250 + 22 * (i if i == 0 else i - 1), 112, unit=au, bom=False)
            G(a["13"], "+24V", "L"); G(a["14"], "%s_AUX" % kn, "R")
    sh.text(u(10), u(118), "GHI CHU AN TOAN\n- Bus 880 VDC (qua ap cung 2 x 488 V), luoi 400 VAC: khoang cach creepage/clearance theo tai lieu layout (IEC 62477-1, OVC III, PD2).\n"
            "- Thu tu khoi dong: K6 mo -> K2 dong (nap qua R) -> Vbus >= 0.9*sqrt(2)*Vll -> K1 dong -> K2 mo -> PLL khoa -> PWM, nang bus theo doc -> K3/K4.\n"
            "- Thu tu dung/loi: khoa PWM (van ngoai truoc, van trong sau ~3 us) -> mo K3/K4 -> mo K1 -> K6 dong (xa).\n"
            "- Gia tri linh kien la ket qua tinh + mo phong (xem 2-mo-phong); ky su DTCS phai chot ma hang, kiem nhiet va thu tren phan cung.", 2.0)
    return sh

# ================================================================ TRANG 2: GATE DRIVER
def gate():
    sh = Sheet(prj, "acdc-2-gate-driver.kicad_sch", "2 - Gate driver", "User 680 760")
    S, G = mk(sh)
    sh.text(u(10), u(6), "GATE DRIVER: moi van 1 driver cach ly tang cuong + nguon cach ly rieng (+15 V / -10 V). DESAT, Miller clamp, UVLO, tat mem.", 3.0, True)
    roles = {1: "ngoai tren", 2: "trong tren", 3: "trong duoi", 4: "ngoai duoi"}
    for ci, ph in enumerate("ABC"):
        sh.board = "G-" + ph
        for n in range(1, 5):
            cx, cy = 8 + 80 * ci, 14 + 62 * (n - 1); sh.group = "CH%d" % n
            em = {1: "E1%s", 2: "PH%s_SW", 3: "E3%s", 4: "DCN"}[n]; em = em % ph if "%" in em else em
            col = {1: "DCP", 2: "E1%s", 3: "PH%s_SW", 4: "E3%s"}[n]; col = col % ph if "%" in col else col
            ch = "%d%s" % (n, ph); vdd, vee = "VDD_" + ch, "VEE_" + ch
            sh.frame(u(cx), u(cy), u(cx + 76), u(cy + 58), "Kenh S%s (%s) - emitter = %s - collector (DESAT) = %s" % (ch, roles[n], em, col))
            X, Y = cx + 30, cy + 22
            d = S("GDRV", "U", "UCC21750 (DESAT, clamp, tat mem)", X, Y, cls="IC gate driver cach ly tang cuong >= 8 kVpk, CMTI >= 100 V/ns, DESAT, Miller clamp, tat mem, UVLO, ra >= 4 A")
            G(d["VCC1"], "+3V3", "L"); G(d["IN+"], "PWM_" + ch, "L"); G(d["IN-"], "GND", "L"); G(d["RDY"], "DRV_RDY", "L")
            G(d["FLT#"], "DRV_FLT_%s#" % ph, "L"); G(d["RST#"], "DRV_RST#", "L"); G(d["GND1"], "GND", "L")
            # DESAT
            rds = S("R_H", "R", "1k", X + 13.5, Y - 9, cls="R 1 k 1% 0805")
            # kenh 1: diode DESAT nam tren bo P1 sat chan DC+ cua mo-dun (bo driver up ngang khong con mang DCP); net DS1x di qua cum chan cam bo-bo
            dds = S("D_H", "D", "2x diode nhanh 1kV nt", X + 19, Y - 9, cls="2 diode nhanh 1 kV noi tiep (DESAT kenh 1: dat tren bo P1 sat chan DC+ mo-dun), Cj thap" if n == 1 else "2 diode nhanh 1 kV noi tiep (DESAT), Cj thap")
            sh.w(d["DESAT"], rds["1"]); sh.w(rds["2"], dds["1"]); G(dds["2"], col, "R")
            if n == 1: G(dds["1"], "DS1" + ph, "U")
            cb = S("C_H", "C", "100pF C0G", X + 13, Y - 13, cls="Tu 100 pF C0G 50 V (thoi gian mu DESAT)")
            sh.w(P(X + 8, Y - 9), P(X + 8, Y - 13), cb["1"]); G(cb["2"], em, "R")
            G(d["VCC2"], vdd, "R")
            ron = S("R_H", "R", "Rg_on 3R3 2W", X + 13.5, Y - 3, cls="Dien tro cong mo 3.3 Ohm 2 W chiu xung (chinh theo module)")
            rof = S("R_H", "R", "Rg_off 2R2 2W", X + 13.5, Y, cls="Dien tro cong tat 2.2 Ohm 2 W chiu xung (chinh theo module)")
            sh.w(d["OUTH"], ron["1"]); sh.w(d["OUTL"], rof["1"])
            sh.w(ron["2"], P(X + 22, Y - 3), P(X + 22, Y)); sh.w(rof["2"], P(X + 36, Y)); G(P(X + 36, Y), "G" + ch, "R", stub=0)
            sh.w(d["CLAMP"], P(X + 25, Y + 3), P(X + 25, Y))
            rge = S("R_V", "R", "10k", X + 29, Y + 4, cls="R 10 k 0805"); sh.w(P(X + 29, Y), rge["1"]); G(rge["2"], em, "D")
            tv = S("D_V", "D", "TVS 2 chieu +-18V", X + 33, Y + 4, cls="TVS hai chieu 18 V 600 W (bao ve cuc cong)"); sh.w(P(X + 33, Y), tv["1"]); G(tv["2"], em, "D")
            G(d["GND2"], em, "R"); G(d["VEE2"], vee, "R")
            # nguon cach ly
            Xp, Yp = cx + 30, cy + 46
            ps = S("ISODCDC", "PS", "MGJ1D241505TMC +15/-5V 1W", Xp, Yp, cls="DC/DC cach ly 1 W vao 24 V ra +15/-5 V, duong ro 14 mm (Murata MGJ1T)")
            G(ps["VIN"], "+24V_DRV", "L"); G(ps["GND"], "GND", "L")
            sh.w(ps["+V"], P(Xp + 12, Yp - 3)); G(P(Xp + 12, Yp - 3), vdd, "R")
            sh.w(ps["COM"], P(Xp + 12, Yp)); G(P(Xp + 12, Yp), em, "R")
            sh.w(ps["-V"], P(Xp + 12, Yp + 3)); G(P(Xp + 12, Yp + 3), vee, "R")
            c1 = S("C_V", "C", "10uF 25V", Xp + 8, Yp - 1.5, cls="Tu gom 10 uF 25 V X7R"); sh.w(P(Xp + 8, Yp - 3), c1["1"]); sh.w(c1["2"], P(Xp + 8, Yp))
            c2 = S("C_V", "C", "10uF 25V", Xp + 8, Yp + 1.5, cls="Tu gom 10 uF 25 V X7R"); sh.w(P(Xp + 8, Yp), c2["1"]); sh.w(c2["2"], P(Xp + 8, Yp + 3))
            c3 = S("C_V", "C", "100nF", cx + 8, cy + 12, cls="Tu gom 100 nF 50 V X7R"); G(c3["1"], "+3V3", "U"); G(c3["2"], "GND", "D")
    sh.board = "C"; sh.group = "PU"
    for i, ph in enumerate("ABC"):
        r = S("R_V", "R", "4k7", 254, 20 + 14 * i, cls="R 4.7 k 0805"); G(r["1"], "+3V3", "U"); G(r["2"], "DRV_FLT_%s#" % ph, "D")
    r = S("R_V", "R", "4k7", 254, 62, cls="R 4.7 k 0805"); G(r["1"], "+3V3", "U"); G(r["2"], "DRV_RDY", "D")
    sh.text(u(10), u(264), "LUU Y NPC (ky su DTCS phai review):\n- Khi loi: van NGOAI (S1,S4) tat truoc, van TRONG (S2,S3) tat sau ~3 us (xem trang 3: PWM_EN_OUTER / PWM_EN_INNER) de van trong khong ganh ca bus.\n"
            "- DESAT cua van trong: nen chi BAO loi (khong tu tat) hoac dung kep chu dong; chon IC/cau hinh cho phu hop.\n"
            "- Rg, tu mu DESAT, dien ap -10 V: gia tri khoi dau, chinh bang do xung kep (double-pulse) tren module that.\n"
            "- Moi kenh la 1 dao cach ly rieng: creepage >= 14 mm giua cac dao va toi mach dieu khien (xem tai lieu layout).", 2.0)
    return sh

# ================================================================ TRANG 3: DO LUONG + BAO VE
def sense():
    sh = Sheet(prj, "acdc-3-do-luong-bao-ve.kicad_sch", "3 - Do luong va bao ve", "User 1190 390")
    sh.board = "C"
    S, G = mk(sh)
    sh.text(u(10), u(6), "DO LUONG + BAO VE PHAN CUNG (khong qua CPU): qua dong pha, qua ap nua bus, loi driver, EPO -> chot -> khoa PWM", 3.0, True)
    sh.frame(u(6), u(12), u(100), u(128), "A. Do ap cach ly x6 (chia ap 2 M -> khuech dai cach ly -> tang vi sai -> ADC)")
    chans = [("S_VG_A", "GN_REF", "G", "4k02", "VREF_1V65", "ADC_VGA"), ("S_VG_B", "GN_REF", "G", "4k02", "VREF_1V65", "ADC_VGB"), ("S_VG_C", "GN_REF", "G", "4k02", "VREF_1V65", "ADC_VGC"),
             ("S_DCP", "S_NP", "P", "6k2", "AGND", "ADC_VDCP"), ("S_NP", "S_DCN", "N", "6k2", "AGND", "ADC_VDCN"), ("S_OUT_P", "S_OUT_N", "O", "3k3", "AGND", "ADC_VOUT")]
    for i, (hv, ref, dom, rs, vr, adc) in enumerate(chans):
        cx, cy = 12, 24 + 18 * i; sh.group = "VS%d" % i
        G(P(cx, cy), hv, "L", stub=0); prev = P(cx, cy)
        for k in range(5):
            r = S("R_H", "R", "402k 0.1% HV", cx + 4 + 5 * k, cy, cls="Dien tro cao ap 402 k 0.1% 25 ppm 2512, >= 500 V lam viec (5 con noi tiep = 2,01 M; than 2512 de du duong ro 12,5 mm ca chuoi)")
            sh.w(prev, r["1"]); prev = r["2"]
        a = S("ISOAMP", "U", "AMC1411", cx + 44, cy, cls="Khuech dai cach ly tang cuong (vao +-1 V / 0-2 V, ra vi sai), CMTI >= 50 V/ns")
        sh.w(prev, a["IN"])
        rsh = S("R_V", "R", rs + " 0.1%", cx + 29, cy + 3, cls="R %s 0.1%% 25 ppm" % rs); sh.w(P(cx + 29, cy), rsh["1"]); G(rsh["2"], ref, "D")
        cf = S("C_V", "C", "1nF C0G", cx + 33, cy + 3, cls="Tu 1 nF C0G"); sh.w(P(cx + 33, cy), cf["1"]); G(cf["2"], ref, "D")
        G(a["VDD1"], "+3V3_ISO_" + dom, "L"); G(a["GND1"], ref, "L"); G(a["VDD2"], "+3V3A", "R"); G(a["GND2"], "AGND", "R")
        r1 = S("R_H", "R", "10k 0.1%", cx + 53, cy - 1, cls="R 10 k 0.1%"); r2 = S("R_H", "R", "10k 0.1%", cx + 53, cy + 1, cls="R 10 k 0.1%")
        sh.w(a["OUTP"], r1["1"]); sh.w(a["OUTN"], r2["1"]); G(a["OUTP"], "VS_%s_P" % adc[4:], "U", stub=1.27); G(a["OUTN"], "VS_%s_N" % adc[4:], "D", stub=1.27)
        o = S("OPA", "U", "Op-amp RRIO", cx + 64, cy, cls="Op-amp RRIO 10 MHz, offset thap")
        sh.w(r1["2"], o["IN+"]); sh.w(r2["2"], o["IN-"])
        r3 = S("R_V", "R", "15k 0.1%", cx + 57, cy - 4, cls="R 15 k 0.1%"); sh.w(r3["2"], P(cx + 57, cy - 1)); G(r3["1"], vr, "U")
        r4 = S("R_H", "R", "15k 0.1%", cx + 64, cy + 8, cls="R 15 k 0.1%")
        sh.w(P(cx + 57, cy + 1), P(cx + 57, cy + 8), r4["1"]); sh.w(r4["2"], P(cx + 70, cy + 8), P(cx + 70, cy)); sh.w(o["OUT"], P(cx + 70, cy))
        r5 = S("R_H", "R", "100R", cx + 74, cy, cls="R 100 Ohm"); sh.w(P(cx + 70, cy), r5["1"]); sh.w(r5["2"], P(cx + 80, cy))
        c5 = S("C_V", "C", "10nF C0G", cx + 78, cy + 3, cls="Tu 10 nF C0G"); sh.w(P(cx + 78, cy), c5["1"]); G(c5["2"], "AGND", "D")
        G(P(cx + 80, cy), adc, "R")
        G(o["V+"], "+3V3A", "U"); G(o["V-"], "AGND", "D")
    sh.frame(u(104), u(12), u(160), u(72), "B. Nguon cach ly phia cao ap (4 dao: G, P, N, O) + on ap 3,3 V")
    sh.group = "ISO"
    for i, (dom, ref) in enumerate([("G", "GN_REF"), ("P", "S_NP"), ("N", "S_DCN"), ("O", "S_OUT_N")]):
        sh.group = "ISO"
        ps = S("ISO5", "PS", "RHV2-0505S/R20", 116, 24 + 12 * i, cls="DC/DC cach ly 1 W 5 V->5 V, cach ly tang cuong >= 5 kVrms")
        G(ps["VIN"], "+5V", "L"); G(ps["GND"], "GND", "L"); G(ps["+V"], "+VRAW_ISO_" + dom, "R"); G(ps["COM"], ref, "R")
        sh.group = "LDO%d" % i     # RHV2 khong on ap, tai nhe (~8 mA) -> them on ap 3,3 V phia cao ap (AMC1411 VDD1 3-5,5 V)
        ld = S("VREF", "U", "LDO 3.3V", 142, 24 + 12 * i, cls="LDO 3.3 V 150 mA, vao toi da >= 16 V, SOT-23")
        G(ld["VIN"], "+VRAW_ISO_" + dom, "L"); G(ld["GND"], ref, "L"); G(ld["VOUT"], "+3V3_ISO_" + dom, "R")
        for k, (x, n) in enumerate(((132, "+VRAW_ISO_" + dom), (154, "+3V3_ISO_" + dom))):
            c = S("C_H", "C", "1uF 25V", x, 29 + 12 * i, cls="Tu gom 1 uF X7R 25 V"); G(c["1"], n, "L"); G(c["2"], ref, "R")
    sh.text(u(106), u(64), "GN_REF = diem sao gia cua 3 bo chia ap luoi (tha noi).\nDao P quy chieu S_NP, dao N quy chieu S_DCN, dao O quy chieu S_OUT_N (= NP, DCN, OUT_N sau cau chi day do).", 1.6)
    sh.frame(u(6), u(132), u(262), u(146), "B2. Cau chi day lay mau cao ap (gan khung, sat diem lay)")
    sh.group = "FS"
    for i, (src, dst, val) in enumerate([("FVG_A", "S_VG_A", "1A 690VAC 10x38"), ("FVG_B", "S_VG_B", "1A 690VAC 10x38"), ("FVG_C", "S_VG_C", "1A 690VAC 10x38"), ("DCP", "S_DCP", "gPV 1A 1500VDC 10x85"),
                                         ("NP", "S_NP", "gPV 1A 1500VDC 10x85"), ("DCN", "S_DCN", "gPV 1A 1500VDC 10x85"), ("OUT_P", "S_OUT_P", "gPV 1A 1500VDC 10x85"), ("OUT_N", "S_OUT_N", "gPV 1A 1500VDC 10x85")]):
        fs = S("FUSE_H", "FS", val, 22 + 31 * i, 139, cls=("Cau chi day do 1 A 10x38 (690 VAC), kep cau chi han tren bo P2" if i < 3 else "Cau chi day do 1 A 10x85 (gPV 1500 VDC), de cau chi 1 cuc gan ray, dat sat diem lay mau"))
        G(fs["1"], src, "L"); G(fs["2"], dst, "R")
    # dong
    sh.frame(u(164), u(12), u(262), u(128), "C. Do dong Hall x4 -> ADC + so sanh cua so qua dong (pha) ")
    for i, (hn, nm) in enumerate([("IHALL_A", "IA"), ("IHALL_B", "IB"), ("IHALL_C", "IC"), ("IHALL_DC", "IDC")]):
        cx, cy = 172, 26 + 20 * i; sh.group = "IS%d" % i
        G(P(cx, cy), hn, "L", stub=0)
        rb = S("R_V", "R", "10R 0.1% 0.5W", cx + 3, cy + 3, cls="Dien tro tai Hall 10 Ohm 0.1% 0.5 W"); sh.w(P(cx + 3, cy), rb["1"]); G(rb["2"], "AGND", "D")
        r1 = S("R_H", "R", "1k", cx + 8, cy, cls="R 1 k 0.1%"); sh.w(P(cx, cy), r1["1"])
        c1 = S("C_V", "C", "4.7nF C0G", cx + 12, cy + 3, cls="Tu 4.7 nF C0G"); sh.w(P(cx + 12, cy), c1["1"]); G(c1["2"], "AGND", "D")
        r2 = S("R_H", "R", "10k 0.1%", cx + 16, cy, cls="R 10 k 0.1%"); sh.w(r1["2"], r2["1"])
        o = S("OPA", "U", "Op-amp RRIO", cx + 26, cy + 1, cls="Op-amp RRIO 10 MHz, offset thap")
        sh.w(r2["2"], o["IN+"])
        r3 = S("R_V", "R", "11k 0.1%", cx + 20, cy - 3, cls="R 11 k 0.1%"); sh.w(r3["2"], P(cx + 20, cy)); G(r3["1"], "+3V3A", "U")   # 11k len 3V3A = (1k + 10k) tu Hall -> 1,65 V + 2,5 mV/A (truoc: 10k len 1,65 V cho 0,864 V + 2,381 mV/A, sai)
        sh.w(o["IN-"], P(cx + 20, cy + 2), P(cx + 20, cy + 7), P(cx + 32, cy + 7), P(cx + 32, cy + 1)); sh.w(o["OUT"], P(cx + 32, cy + 1))
        if nm != "IDC": G(P(cx + 32, cy + 7), "IAMP_" + nm, "D")
        r5 = S("R_H", "R", "100R", cx + 36, cy + 1, cls="R 100 Ohm"); sh.w(P(cx + 32, cy + 1), r5["1"]); sh.w(r5["2"], P(cx + 42, cy + 1))
        c5 = S("C_V", "C", "10nF C0G", cx + 40, cy + 4, cls="Tu 10 nF C0G"); sh.w(P(cx + 40, cy + 1), c5["1"]); G(c5["2"], "AGND", "D")
        G(P(cx + 42, cy + 1), "ADC_" + nm, "R")
        G(o["V+"], "+3V3A", "U"); G(o["V-"], "AGND", "D")
        if nm != "IDC":
            c = S("CMP2", "U", "So sanh kep open-drain", cx + 70, cy + 2, cls="Bo so sanh kep nhanh (<100 ns), ra open-drain")
            G(c["1IN+"], "OC_REFP", "L"); G(c["1IN-"], "IAMP_" + nm, "L"); G(c["2IN+"], "IAMP_" + nm, "L"); G(c["2IN-"], "OC_REFN", "L")
            G(c["1OUT"], "OC_FLT#", "R"); G(c["2OUT"], "OC_FLT#", "R"); G(c["V+"], "+3V3A", "U"); G(c["V-"], "AGND", "D")
    sh.text(u(166), u(108), "Ti le: Hall 1:2000, tai 10 Ohm -> 5 mV/A; ADC = 1.65 V + 2.5 mV/A.\nNguong cat cung: +-190 A (OC_REFP 2.124 V / OC_REFN 1.176 V).\nIAMP_IDC: chi vao ADC (do cong suat / bu tai), khong co so sanh cung.", 1.6)
    # nguong + OV
    sh.frame(u(266), u(12), u(360), u(72), "D. Nguong so sanh, qua ap nua bus, dien ap chuan")
    x, y = 276, 22; sh.group = "THR"
    ra = S("R_V", "R", "12k4 0.1%", x, y + 2, cls="R 12.4 k 0.1%"); rb = S("R_V", "R", "10k 0.1%", x, y + 10, cls="R 10 k 0.1%"); rc = S("R_V", "R", "12k4 0.1%", x, y + 18, cls="R 12.4 k 0.1%")
    G(ra["1"], "+3V3A", "U"); sh.w(ra["2"], rb["1"]); sh.w(rb["2"], rc["1"]); G(rc["2"], "AGND", "D")
    G(P(x, y + 6), "OC_REFP", "R"); G(P(x, y + 14), "OC_REFN", "R")
    x = 296
    ra = S("R_V", "R", "1k15 0.1%", x, y + 2, cls="R 1.15 k 0.1%"); rb = S("R_V", "R", "10k 0.1%", x, y + 10, cls="R 10 k 0.1%")   # bus 880 V: OV_REF = 2.5 V (chuan 0.1 %) x 10/11.1 = 2.2523 V -> 488 V / nua
    G(ra["1"], "VREF_2V5", "U"); sh.w(ra["2"], rb["1"]); G(rb["2"], "AGND", "D"); G(P(x, y + 6), "OV_REF", "R")
    c = S("CMP2", "U", "So sanh kep open-drain", 322, 30, cls="Bo so sanh kep nhanh (<100 ns), ra open-drain")
    G(c["1IN+"], "OV_REF", "L"); G(c["1IN-"], "ADC_VDCP", "L"); G(c["2IN+"], "OV_REF", "L"); G(c["2IN-"], "ADC_VDCN", "L")
    G(c["1OUT"], "OV_FLT#", "R"); G(c["2OUT"], "OV_FLT#", "R"); G(c["V+"], "+3V3A", "U"); G(c["V-"], "AGND", "D")
    for i, n in enumerate(["OC_FLT#", "OV_FLT#"]):
        r = S("R_V", "R", "2k2", 344 + 8 * i, 30, cls="R 2.2 k"); G(r["1"], "+3V3", "U"); G(r["2"], n, "D")
    vr = S("VREFD", "U", "Chuan ap 1.65V", 290, 56, cls="IC dien ap chuan kep 3.3 V + 1.65 V 0.05 % (ngo 1,65 V dung lam diem giua ADC), cap 5 V")
    G(vr["VREF"], "VREF_3V3X", "R"); cvx = S("C_V", "C", "1uF", 316, 60, cls="Tu gom 1 uF X7R"); G(cvx["1"], "VREF_3V3X", "U"); G(cvx["2"], "AGND", "D")
    G(vr["VIN"], "+5V", "L"); G(vr["GND"], "AGND", "L"); G(vr["VOUT"], "VREF_1V65", "R")
    cv = S("C_V", "C", "1uF", 306, 60, cls="Tu gom 1 uF X7R"); G(cv["1"], "VREF_1V65", "U"); G(cv["2"], "AGND", "D")
    vr2 = S("VREF", "U", "Chuan ap 2.5V 0.1%", 336, 56, cls="IC dien ap chuan 2.5 V 0.1 %, 25 ppm/C, SOT-23 (chuan cho nguong qua ap cung)")
    G(vr2["VIN"], "+3V3A", "L"); G(vr2["GND"], "AGND", "L"); G(vr2["VOUT"], "VREF_2V5", "R")
    cv2 = S("C_V", "C", "1uF", 352, 60, cls="Tu gom 1 uF X7R"); G(cv2["1"], "VREF_2V5", "U"); G(cv2["2"], "AGND", "D")
    sh.text(u(268), u(64), "Qua ap nua bus: cat cung o 488 V / nua = 977 V (chia ap 5 x 402 k: ADC_VDC = 4.592 mV/V -> OV_REF 2.242 V = 2.5 V x 10k / 11.15k). Contactor DC chi 1000 V.", 1.6)
    # logic loi
    sh.frame(u(266), u(76), u(460), u(128), "E. Gom loi -> chot -> PWM_EN_OUTER (tuc thi) / PWM_EN_INNER (tre ~3 us) -> cong AND 12 kenh PWM")
    sh.group = "LOG"
    a8 = S("AND4X2", "U", "2x AND 4 ngo vao", 284, 90, cls="IC 2 cong AND 4 ngo vao, 3.3 V (gom 8 tin hieu loi)")
    for pn, net in zip(("1A", "1B", "1C", "1D", "2A", "2B", "2C", "2D"), ["OC_FLT#", "OV_FLT#", "DRV_FLT_A#", "DRV_FLT_B#", "DRV_FLT_C#", "EPO_OK", "DRV_RDY", "+3V3"]): G(a8[pn], net, "L")
    G(a8["VCC"], "+3V3", "U"); G(a8["GND"], "GND", "D"); G(a8["1Y"], "OK_A", "R"); G(a8["2Y"], "OK_B", "R")
    a2 = S("AND2X2", "U", "2x AND 2 ngo vao", 430, 120, cls="IC 2 cong AND 2 ngo vao, 3.3 V (ALL_OK va khoa PWM_EN_OUTER)")
    G(a2["1A"], "OK_A", "L"); G(a2["1B"], "OK_B", "L"); G(a2["1Y"], "ALL_OK", "R"); G(a2["2A"], "LATCH_QN", "L"); G(a2["2B"], "ALL_OK", "L"); G(a2["2Y"], "PWM_EN_OUTER", "R")
    G(a2["VCC"], "+3V3", "U"); G(a2["GND"], "GND", "D")
    lt = S("LATCH", "U", "Chot SR (uu tien Set)", 306, 90, cls="Chot SR / D flip-flop co set-reset khong dong bo, 3.3 V")
    G(lt["S#"], "ALL_OK", "L"); G(lt["R#"], "FLT_RST#", "L"); G(lt["VCC"], "+3V3", "U"); G(lt["GND"], "GND", "D")
    G(lt["Q"], "FAULT_LATCHED", "R"); G(lt["Q#"], "LATCH_QN", "R"); G(P(322, 91), "PWM_EN_OUTER", "U")
    rdly = S("R_H", "R", "1k", 326, 91, cls="R 1 k 1%"); sh.w(P(322, 91), rdly["1"])
    cdly = S("C_V", "C", "3.3nF C0G", 332, 94, cls="Tu 3.3 nF C0G (tre ~3 us)"); sh.w(rdly["2"], P(336, 91)); sh.w(P(332, 91), cdly["1"]); G(cdly["2"], "GND", "D")
    bf = S("BUFST", "U", "Dem Schmitt", 344, 91, cls="Cong dem Schmitt-trigger 3.3 V")
    sh.w(P(336, 91), bf["A"]); G(bf["Y"], "PWM_EN_INNER", "R"); G(bf["VCC"], "+3V3", "U"); G(bf["GND"], "GND", "D")
    led = S("R_V", "R", "10k", 318, 100, cls="R 10 k"); G(led["1"], "FAULT_LATCHED", "U"); G(led["2"], "GND", "D")
    for i, ph in enumerate("ABC"):
        g = S("AND4", "U", "4x AND 2 ngo vao", 386 + 28 * i, 96, cls="IC 4 cong AND 2 ngo vao, 3.3 V, tre < 10 ns")
        for n in range(1, 5):
            G(g["%dA" % n], "MCU_PWM_%d%s" % (n, ph), "L"); G(g["%dB" % n], "PWM_EN_OUTER" if n in (1, 4) else "PWM_EN_INNER", "L"); G(g["%dY" % n], "PWM_%d%s" % (n, ph), "R")
        G(g["VCC"], "+3V3", "U"); G(g["GND"], "GND", "D")
    sh.text(u(268), u(112), "Bat ky loi nao (muc thap) -> chot -> PWM_EN_OUTER = 0 ngay (S1,S4 tat), PWM_EN_INNER = 0 sau ~3 us (S2,S3 tat).\n"
            "PWM_EN_OUTER cung dua ve ngo FAULT cua HRTIM (MCU). Xoa chot bang FLT_RST# tu MCU sau khi het loi.", 1.6)
    # NTC
    sh.frame(u(104), u(76), u(160), u(128), "F. Nhiet do tan nhiet (3 NTC cach dien gan tung module)")
    for i in range(3):
        y = 86 + 13 * i; sh.group = "NTC%d" % i
        rp = S("R_V", "R", "10k 0.1%", 112, y, cls="R 10 k 0.1%"); G(rp["1"], "+3V3A", "U")
        nt = S("NTC_V", "RT", "NTC 10k B3435 (ngoai board)", 124, y + 4, cls="NTC 10 k dau cot cach dien, bat len tan nhiet", note="ngoai board, qua jack")
        G(rp["2"], "NTC%d" % (i + 1), "D"); G(nt["1"], "NTC%d" % (i + 1), "U"); G(nt["2"], "AGND", "D")
        r = S("R_H", "R", "1k", 138, y + 2, cls="R 1 k"); G(r["1"], "NTC%d" % (i + 1), "L"); sh.w(r["2"], P(146, y + 2))
        c = S("C_V", "C", "100nF", 144, y + 5, cls="Tu gom 100 nF X7R"); sh.w(P(144, y + 2), c["1"]); G(c["2"], "AGND", "D")
        G(P(146, y + 2), "ADC_T%d" % (i + 1), "R")
    return sh

# ================================================================ TRANG 4: DIEU KHIEN
def ctrl():
    sh = Sheet(prj, "acdc-4-dieu-khien.kicad_sch", "4 - Dieu khien", "User 860 570")
    sh.board = "C"
    S, G = mk(sh)
    sh.text(u(10), u(6), "DIEU KHIEN: MCU (HRTIM 12 kenh + ADC dong bo), CAN cach ly ve controller, lai ro-le, vong EPO cung, nguon phu tu 24 V tu", 3.0, True)
    sh.group = "MCU"
    m = S("MCU", "U", "STM32G474VET6 (chan: 1-schematic/so-do-chan-mcu.csv)", 60, 60, cls="MCU STM32G474 LQFP100 (HRTIM 12 ngo ra, 5 ADC)")
    net = {n: n for n in MCU_L + MCU_R if n}
    net.update({"VDD": "+3V3", "VBAT": "+3V3", "VDDA": "+3V3A", "VREF+": "+3V3A", "VSS": "GND", "VSSA": "AGND", "HRTIM_FLT": "PWM_EN_OUTER",
                "K1_AUX": "K1_AUX_M", "K3_AUX": "K3_AUX_M", "K4_AUX": "K4_AUX_M"})
    for p in "ABC":
        for n in (1, 2, 3, 4): net["HRTIM_%d%s" % (n, p)] = "MCU_PWM_%d%s" % (n, p)
    for n in MCU_L:
        if n: G(m[n], net[n], "L")
    for n in MCU_R:
        if n: G(m[n], net[n], "R")
    # thach anh, SWD, decoupling
    sh.frame(u(100), u(12), u(200), u(60), "Thach anh, nap/debug, tu loc nguon MCU, dia chi module")
    sh.group = "XTAL"
    yx = S("XTAL_H", "Y", "8MHz", 116, 22, cls="Thach anh 8 MHz 10 ppm"); G(yx["1"], "OSC_IN", "L"); G(yx["2"], "OSC_OUT", "R")
    for i, n in enumerate(["OSC_IN", "OSC_OUT"]):
        c = S("C_V", "C", "12pF C0G", 110 + 12 * i, 30, cls="Tu 12 pF C0G"); G(c["1"], n, "U"); G(c["2"], "GND", "D")
    sh.group = "DBG"
    sw = S(conn(6), "J", "SWD 6 chan", 140, 28, cls="Header 1.27 mm 6 chan")
    for i, n in enumerate(["+3V3", "SWDIO", "SWCLK", "SWO", "NRST", "GND"]): G(sw[str(i + 1)], n)
    ua = S(conn(3), "J", "UART debug", 140, 46, cls="Header 2.54 mm 3 chan")
    for i, n in enumerate(["UART_TX", "UART_RX", "GND"]): G(ua[str(i + 1)], n)
    sh.group = "DEC"
    for i in range(6):
        c = S("C_V", "C", "100nF", 160 + 6 * i, 22, cls="Tu gom 100 nF 50 V X7R"); G(c["1"], "+3V3", "U"); G(c["2"], "GND", "D")
    for i in range(2):
        c = S("C_V", "C", "1uF", 160 + 6 * i, 36, cls="Tu gom 1 uF X7R"); G(c["1"], "+3V3A", "U"); G(c["2"], "AGND", "D")
    fb = S("L_H", "L", "Ferrite 600R", 180, 36, cls="Ferrite bead 600 Ohm 0805"); G(fb["1"], "+3V3", "L"); G(fb["2"], "+3V3A", "R")
    r0 = S("R_H", "R", "0R (noi AGND-GND 1 diem)", 180, 44, cls="R 0 Ohm 0805"); G(r0["1"], "AGND", "L"); G(r0["2"], "GND", "R")
    sh.group = "RST"
    rr = S("R_V", "R", "10k", 110, 46, cls="R 10 k"); G(rr["1"], "+3V3", "U"); G(rr["2"], "NRST", "D")
    cr = S("C_V", "C", "100nF", 118, 46, cls="Tu gom 100 nF 50 V X7R"); G(cr["1"], "NRST", "U"); G(cr["2"], "GND", "D")
    sh.group = "ADDR"
    dp = S("DIP4", "SW", "DIP 4 bit dia chi", 126, 52, cls="DIP switch 4 bit")
    for i in range(4): G(dp[str(i + 1)], "ADDR%d" % i, "L"); G(dp[str(8 - i)], "GND", "R")
    # CAN
    sh.frame(u(100), u(64), u(200), u(100), "CAN cach ly ve controller (B1)")
    sh.group = "CAN"
    ic = S("ISOCAN", "U", "Transceiver CAN-FD cach ly", 124, 78, cls="Transceiver CAN-FD cach ly tang cuong 5 kVrms")
    for pn, n in [("VCC1", "+3V3"), ("TXD", "CAN_TX"), ("RXD", "CAN_RX"), ("GND1", "GND")]: G(ic[pn], n, "L")
    for pn, n in [("VCC2", "+5V_CAN"), ("CANH", "CAN_H"), ("CANL", "CAN_L"), ("GND2", "GND_CAN")]: G(ic[pn], n, "R")
    ps = S("ISO5", "PS", "DC/DC cach ly 1W 5V", 124, 92, cls="DC/DC cach ly 1 W 5 V->5 V"); G(ps["VIN"], "+5V", "L"); G(ps["GND"], "GND", "L"); G(ps["+V"], "+5V_CAN", "R"); G(ps["COM"], "GND_CAN", "R")
    rt = S("R_V", "R", "120R", 150, 76, cls="R 120 Ohm 0.25 W"); G(rt["1"], "CAN_H", "U"); G(rt["2"], "CAN_TERM", "D")
    jp = S(conn(2), "JP", "Jumper dau cuoi", 160, 86, cls="Jumper 2.54 mm"); G(jp["1"], "CAN_TERM"); G(jp["2"], "CAN_L")
    jc = S(conn(4), "J", "CAN (vao/ra noi chuoi)", 180, 78, cls="Jack 4 chan co khoa")
    for i, n in enumerate(["CAN_H", "CAN_L", "GND_CAN", "+5V_CAN"]): G(jc[str(i + 1)], n)
    # lai ro-le
    sh.frame(u(206), u(12), u(330), u(60), "Lai cuon contactor/ro-le (MOSFET ha ap, diode dap) - nguon cuon lay tu +24V_SAFE")
    for i in range(6):
        cx, cy = 212 + 20 * i, 36; sh.group = "DRV%d" % (i + 1)
        kn = "K%d" % (i + 1)
        G(P(cx, cy), kn + "_DRV5", "L", stub=0)
        r = S("R_H", "R", "220R", cx + 4, cy, cls="R 220 Ohm"); sh.w(P(cx, cy), r["1"])
        q = S("NMOS", "Q", "NMOS 100V 3A logic", cx + 12, cy, cls="MOSFET N 100 V 3 A muc logic SOT-223 (lai cuon hut, kep TVS)")
        sh.w(r["2"], q["G"])
        rp = S("R_V", "R", "100k", cx + 8, cy + 3, cls="R 100 k"); sh.w(P(cx + 8, cy), rp["1"]); G(rp["2"], "GND", "D")
        G(q["S"], "GND", "D")
        d = S("DU_V", "D", "TVS 2 chieu 36V 600W", cx + 12, cy - 5, cls="TVS hai chieu 36 V 600 W SMB, mac song song cuon hut (nha nhanh; TE canh bao khong dung diode don cho ECK100B)"); sh.w(q["D"], d["A"]); G(d["K"], "+24V_SAFE", "U")
        G(P(cx + 12, cy - 2), "COIL_" + kn + ("H" if kn == "K1" else ""), "R")      # K1: kenh nay la kenh GIU (qua dien tro 100 Ohm o tung ro-le)
        if kn == "K1":      # kenh HUT cua K1: xung mot lan ~0,3-1 s tu suon len cua K1_CMD (tu 10 uF + 100 k), noi thang COIL_K1 -> cuon nhan du 24 V luc dong (Omron: 100 % trong 0,1-3 s roi giu 41-55 %)
            sh.group = "K1PICK"
            cp_ = S("C_V", "C", "10uF 16V", cx + 2, cy + 12, cls="Tu gom 10 uF 16 V X7R"); G(cp_["1"], "K1_DRV5", "U")
            rg_ = S("R_V", "R", "100k", cx + 8, cy + 16, cls="R 100 k"); G(rg_["2"], "GND", "D")
            qp_ = S("NMOS", "Q", "NMOS 100V 3A logic", cx + 12, cy + 14, cls="MOSFET N 100 V 3 A muc logic SOT-223 (lai cuon hut, kep TVS)")
            sh.w(cp_["2"], P(cx + 2, cy + 14)); sh.w(P(cx + 2, cy + 14), qp_["G"]); sh.w(P(cx + 8, cy + 14), rg_["1"]); G(qp_["S"], "GND", "D"); G(qp_["D"], "COIL_K1", "R")
    # tang dem 3,3 V -> 5 V: MOSFET cuon hut (BUK98180: Rds bao dam o 4,5-5 V) va MOSFET quat khong lai thang tu chan MCU
    sh.frame(u(206), u(194), u(330), u(218), "Dem 3,3 V -> 5 V cho cuc cong MOSFET cuon hut va quat (SN74AHCT541, ngo vao keo xuong: MCU reset = tat het)")
    sh.group = "BUF5"
    bu = S("BUF8", "U", "Dem 8 kenh 5V vao TTL", 300, 206, cls="IC dem 8 kenh 5 V ngo vao muc TTL (nhan 3,3 V), TSSOP-20")
    G(bu["VCC"], "+5V", "U"); G(bu["GND"], "GND", "D")
    cbu = S("C_V", "C", "100nF", 318, 206, cls="Tu gom 100 nF X7R"); G(cbu["1"], "+5V", "U"); G(cbu["2"], "GND", "D")
    for i, (a_, y_) in enumerate([("K%d_CMD" % k, "K%d_DRV5" % k) for k in range(1, 7)] + [("FAN_PWM", "FAN_DRV5")]):
        G(bu["A%d" % (i + 1)], a_, "L"); G(bu["Y%d" % (i + 1)], y_, "R")
        rpd_ = S("R_V", "R", "100k", 214 + 9 * i, 206, cls="R 100 k"); G(rpd_["1"], a_, "U"); G(rpd_["2"], "GND", "D")
    G(bu["A8"], "GND", "L"); sh.nc(bu["Y8"])
    # EPO + aux
    sh.frame(u(206), u(64), u(330), u(100), "Vong EPO cung (cat nguon cuon + khoa PWM) va doc tiep diem phu")
    sh.group = "EPO"
    je = S(conn(2), "J", "EPO (tiep diem NC ngoai)", 214, 74, cls="Jack 2 chan co khoa"); G(je["1"], "+24V"); G(je["2"], "+24V_SAFE")
    re = S("R_V", "R", "4k7 0.5W", 236, 74, cls="R 4.7 k 0.5 W"); G(re["1"], "+24V_SAFE", "U")
    op = S("OPTO", "U", "Opto transistor", 248, 80, cls="Optocoupler transistor CTR >= 100%")
    sh.w(re["2"], P(236, 79), op["A"]); G(op["K"], "GND", "L"); G(op["C"], "+3V3", "R"); G(op["E"], "EPO_OK", "R")
    rpd = S("R_V", "R", "10k", 262, 88, cls="R 10 k"); G(rpd["1"], "EPO_OK", "U"); G(rpd["2"], "GND", "D")
    for i, kn in enumerate(["K1", "K3", "K4"]):
        cx, cy = 276, 72 + 9 * i; sh.group = "AUX%d" % i
        G(P(cx, cy), kn + "_AUX", "L", stub=0)
        r = S("R_H", "R", "22k", cx + 4, cy, cls="R 22 k"); sh.w(P(cx, cy), r["1"]); sh.w(r["2"], P(cx + 14, cy))
        r2 = S("R_V", "R", "3k3", cx + 9, cy + 3, cls="R 3.3 k"); sh.w(P(cx + 9, cy), r2["1"]); G(r2["2"], "GND", "D")
        c = S("C_V", "C", "100nF", cx + 12, cy + 3, cls="Tu gom 100 nF 50 V X7R"); sh.w(P(cx + 12, cy), c["1"]); G(c["2"], "GND", "D")
        G(P(cx + 14, cy), kn + "_AUX_M", "R")
    # nguon
    sh.frame(u(100), u(104), u(330), u(150), "Nguon phu: 24 V tu (SELV, tu B10) -> 5 V, 3.3 V, 15 V driver, +-15 V Hall")
    sh.group = "PSU"
    jpw = S(conn(2), "J", "24V vao", 108, 116, cls="Jack nguon 2 chan 5 A"); G(jpw["1"], "+24V_IN"); G(jpw["2"], "GND")
    fu = S("FUSE_H", "F", "T5A", 126, 114, cls="Cau chi 5 A cham"); G(fu["1"], "+24V_IN", "L")
    dr = S("D_H", "D", "Schottky 5A 60V", 134, 114, cls="Diode Schottky 5 A 60 V (chong nguoc cuc)"); sh.w(fu["2"], dr["1"]); sh.w(dr["2"], P(142, 114)); G(P(142, 114), "+24V", "R")
    tv = S("D_V", "D", "TVS 33V 1.5kW", 140, 122, cls="TVS 33 V 1.5 kW")
    G(tv["1"], "GND", "U"); G(tv["2"], "+24V", "D")
    cb = S("CP_V", "C", "470uF 50V", 150, 122, cls="Tu hoa 470 uF 50 V"); G(cb["1"], "+24V", "U"); G(cb["2"], "GND", "D")
    for i, (vin, vo, val, cl) in enumerate([("+24V", "+5V", "Buck 24->5V 3A", "Module/IC buck 24 V->5 V 3 A"), ("+5V", "+3V3", "LDO/buck 5->3.3V 1A", "On ap 3.3 V 1 A nhieu thap")]):
        p = S("DCDC", "PS", val, 172 + 34 * i, 116, cls=cl); G(p["VIN"], vin, "L"); G(p["GND"], "GND", "L"); G(p["VOUT"], vo, "R")
        c = S("C_V", "C", "22uF", 188 + 34 * i, 124, cls="Tu gom 22 uF 25 V X7R"); G(c["1"], vo, "U"); G(c["2"], "GND", "D")
    fdr = S("FUSE_H", "F", "T2A 5x20", 246, 116, cls="Cau chi 2 A cham 5x20 (nhanh 24 V cap 12 nguon cong)"); G(fdr["1"], "+24V", "L"); G(fdr["2"], "+24V_DRV", "R")
    c = S("C_V", "C", "22uF", 256, 124, cls="Tu gom 22 uF 25 V X7R"); G(c["1"], "+24V_DRV", "U"); G(c["2"], "GND", "D")
    p = S("DCDC2", "PS", "DC/DC 24->+-15V 10W", 282, 116, cls="DC/DC 24 V->+-15 V 10 W (cap 4 Hall)"); G(p["VIN"], "+24V", "L"); G(p["GND"], "GND", "L")
    G(p["+VO"], "+15V_H", "R"); G(p["COM"], "AGND", "R"); G(p["-VO"], "-15V_H", "R")
    for i, n in enumerate(["+15V_H", "-15V_H"]):
        c = S("C_V", "C", "22uF", 304 + 8 * i, 124, cls="Tu gom 22 uF 25 V X7R"); G(c["1"], n, "U"); G(c["2"], "AGND", "D")
    # quat, LED
    sh.frame(u(100), u(154), u(330), u(190), "Quat, LED")
    sh.group = "FAN"
    jf = S(conn(3), "J", "Quat 24V PWM", 108, 166, cls="Jack 3 chan"); G(jf["1"], "+24V"); G(jf["2"], "FAN_SW"); G(jf["3"], "FAN_TACH")
    rf = S("R_H", "R", "220R", 132, 166, cls="R 220 Ohm"); G(rf["1"], "FAN_DRV5", "L")
    qf = S("NMOS", "Q", "NMOS 60V 3A logic", 140, 166, cls="MOSFET N 60 V 3 A muc logic"); sh.w(rf["2"], qf["G"]); G(qf["S"], "GND", "D"); G(qf["D"], "FAN_SW", "U")
    rt2 = S("R_V", "R", "10k", 154, 166, cls="R 10 k"); G(rt2["1"], "+3V3", "U"); G(rt2["2"], "FAN_TACH", "D")
    for i, n in enumerate(["LED_RUN", "LED_FLT"]):
        r = S("R_V", "R", "1k", 170 + 12 * i, 164, cls="R 1 k"); G(r["1"], "+3V3", "U")
        l = S("LED_V", "D", "LED " + ("xanh" if i == 0 else "do"), 170 + 12 * i, 171, cls="LED 0805"); sh.w(r["2"], l["1"]); G(l["2"], n, "D")
    sh.text(u(10), u(150), "GHI CHU\n- So do chan MCU la TAM (theo chuc nang); chot bang CubeMX\n  cung firmware power-module/acdc-fw.\n- HRTIM: 12 ngo ra, dead-time phan cung; ADC lay mau dong bo\n  dinh/day song mang.\n- PWM_EN_OUTER -> ngo FAULT HRTIM: MCU cung dung PWM.\n- +24V_SAFE = +24V qua tiep diem NC cua vong E-STOP/EPO:\n  nha E-STOP la mat nguon cuon K1..K5 va khoa PWM bang phan cung.\n- GND (24 V tu) noi PE tai 1 diem o tu.", 1.8)
    sh.frame(u(100), u(194), u(200), u(218), "Giam sat nguon 24 V va nhanh 24 V driver (sau cau chi) -> ADC (100k/10k: 24 V = 2,18 V)")
    for i, (rail, net, rt) in enumerate((("+24V", "MON_24V", "100k"), ("+24V_DRV", "MON_DRV", "100k"))):
        x = 110 + 46 * i; sh.group = "MON"
        rp = S("R_V", "R", rt, x, 202, cls="R %s 1%%" % rt.replace("k", " k")); G(rp["1"], rail, "U"); G(rp["2"], net, "D")
        rb = S("R_V", "R", "10k", x + 12, 206, cls="R 10 k"); G(rb["1"], net, "U"); G(rb["2"], "AGND", "D")
        c = S("C_V", "C", "100nF", x + 24, 206, cls="Tu gom 100 nF X7R"); G(c["1"], net, "U"); G(c["2"], "AGND", "D")
    return sh

# ================================================================ TRANG 5: GIAC NOI GIUA CAC BO
# Moi giac la 1 linh kien thuoc 1 bo; chan cua no gan nhan net => day/cap noi hai bo la cung 1 net.
def links():
    sh = Sheet(prj, "acdc-5-giac-noi-bo.kicad_sch", "5 - Giac noi giua cac bo", "User 1120 520")
    S, G = mk(sh)
    sh.text(u(10), u(6), "GIAC NOI GIUA CAC BO: P1 cong suat + DC-link | P2 loc luoi + nap mem AC | S do ap cach ly | G-A/G-B/G-C driver cong | R ro-le AC K1 | C dieu khien | KHUNG = linh kien bat len khung, dau day truc tiep", 3.0, True)
    HV9 = lambda ph: ["G1" + ph, "E1" + ph, "G2" + ph, "PH%s_SW" % ph, "G3" + ph, "E3" + ph, "G4" + ph, "DCN", "DS1" + ph]
    LV12 = lambda ph: ["+24V_DRV", "GND", "+3V3", "GND"] + ["PWM_%d%s" % (n, ph) for n in (1, 2, 3, 4)] + ["DRV_FLT_%s#" % ph, "DRV_RDY", "DRV_RST#", "GND", "+24V_DRV", "GND"]
    VS = [n for a in ("VGA", "VGB", "VGC", "VDCP", "VDCN", "VOUT") for n in ("VS_%s_P" % a, "VS_%s_N" % a)] + ["+3V3A", "AGND", "+5V", "GND"]
    cols = [
     ("P1", [("Coc AC ra cuon L1 (3 x M6)", "Coc dong M6 han len PCB, 100 A", ["PHA_SW", "PHB_SW", "PHC_SW"]),
             ("Coc DC ra cau chi F4, F5 (M6) va OUT_P (M5)", "Coc dong M6/M5 han len PCB", ["DCP", "DCN", "OUT_P"]),
             ("Dau day dien tro xa (gan khung)", "Dau day 2 cuc cao ap, buoc >= 12.5 mm", ["DCP", "DIS_R"]),
             # 3 giac duoi day thuoc BO R (ro-le AC K1); dat o day de giu nguyen so X4..X6 (truoc la 3 diem noi day cu cua P1, da bo vi K5/K6/mach nap chuyen ra khung)
             ("BO R: coc luoi vao K1 (3 x M6, tu cuon chan CM)", "Coc dong M6 han len PCB, 100 A", ["VC_A", "VC_B", "VC_C"], "R"),
             ("BO R: coc ra cuon cam L (3 x M6)", "Coc dong M6 han len PCB, 100 A", ["LM_A", "LM_B", "LM_C"], "R"),
             ("BO R: cuon + tiep diem phu K1 (ve bo C)", "Giac 5 chan 5.08 mm co khoa", ["+24V_SAFE", "COIL_K1", "COIL_K1H", "+24V", "K1_AUX"], "R"),
             ("Lay mau ap bus sang bo S", "Giac cao ap 3 cuc, buoc >= 12.5 mm", ["DCP", "NP", "DCN"])] +
            [("Giac bo driver G-%s" % ph, "Cum chan cam bo-bo 9 cuc, 2 chan moi cuc, dat sat chan cong mo-dun (bo driver up ngang; cuc 9 = anode diode DESAT kenh 1)", HV9(ph)) for ph in "ABC"]),
     ("P2", [("Luoi sau cau chi nhanh (3 day)", "Dau day 3 cuc 400 VAC 16 A", ["FVG_A", "FVG_B", "FVG_C"]),
             ("Sau cuon chan CM / truoc K1, qua cau chi nhanh (3 day)", "Dau day 3 cuc 400 VAC 16 A", ["FVC_A", "FVC_B", "FVC_C"]),
             (None, None, []),      # X13 (ra dien tro nap) BO 13/12: K2 ra ray DIN, giu so de cac X khac khong doi ten
             ("Tu 3 dien tro dap Rd ve tu loc Cf", "Dau day 3 cuc 400 VAC 16 A", ["CFT_A", "CFT_B", "CFT_C"]),
             ("PE", "Coc M4 noi dat", ["PE"]),
             (None, None, []),      # X16 (cuon K2) BO 13/12
             ("Lay mau ap luoi sang bo S (sau cau chi 1 A tren bo)", "Giac cao ap 3 cuc, buoc >= 6.3 mm", ["S_VG_A", "S_VG_B", "S_VG_C"])]),
     ("S", [("Ap luoi tu bo P2", "Giac cao ap 3 cuc, buoc >= 6.3 mm", ["S_VG_A", "S_VG_B", "S_VG_C"]),
            ("Ap bus tu bo P1", "Giac cao ap 3 cuc, buoc >= 12.5 mm", ["S_DCP", "S_NP", "S_DCN"]),
            ("Ap cong DC (sau K3/K4)", "Giac cao ap 2 cuc, buoc >= 12.5 mm", ["S_OUT_P", "S_OUT_N"]),
            ("Tin hieu do ap ve bo C", "Giac 2x8 chan 2.54 mm co khoa (cap det xoan doi)", VS)]),
    ] + [("G-" + ph, [("Cam len bo P1 (chan phu mo-dun)", "O cam bo-bo 9 cuc, 2 chan moi cuc, cao 11 mm (bo driver up ngang tren mo-dun)", HV9(ph)),
                      ("Tin hieu + nguon tu bo C", "Giac 2x7 chan 2.54 mm co khoa", LV12(ph))]) for ph in "ABC"] + [
     ("C", [("Tin hieu do ap tu bo S", "Giac 2x8 chan 2.54 mm co khoa", VS)] +
           [("Ra bo driver G-%s" % ph, "Giac 2x7 chan 2.54 mm co khoa", LV12(ph)) for ph in "ABC"] +
           [("Cam bien Hall %s" % nm, "Giac 3 chan co khoa", ["+15V_H", "IHALL_" + nm, "-15V_H"]) for nm in ("A", "B", "C", "DC")] +
           [("3 NTC tan nhiet", "Giac 6 chan co khoa", ["NTC1", "AGND", "NTC2", "AGND", "NTC3", "AGND"]),
            ("Cuon contactor / ro-le K1..K6", "Giac 9 chan co khoa 3 A", ["+24V_SAFE", "+24V_SAFE"] + ["COIL_K%d" % k for k in range(1, 7)] + ["COIL_K1H"]),
            ("Tiep diem phu K1, K3, K4", "Giac 4 chan co khoa", ["+24V", "K1_AUX", "K3_AUX", "K4_AUX"])]),
    ]
    for ci, (bd, lst) in enumerate(cols):
        sh.board = bd; sh.group = "X"; x = 20 + 60 * ci; y = 20
        sh.text(u(x - 8), u(y - 6), "BO %s" % bd, 3.0, True)
        for title, cl, nl, *ov in lst:
            if title is None: sh.prj.ref("X"); continue
            n = len(nl); sh.board = ov[0] if ov else bd
            sh.text(u(x - 8), u(y - 1.2), title, 1.6)
            j = S(conn(n), "X", title, x, y + 2 + (n + 1) / 2.0, cls=cl)
            for i, nm in enumerate(nl): G(j[str(i + 1)], nm)
            y += n + 8
    return sh

sheets = [power(), gate(), sense(), ctrl(), links()]
for sh in sheets: sh.write(OUT)
write_root(prj, OUT, "RB AC/DC 50 kW NPC 3 muc hai chieu - schematic chuc nang",
           "RED-BLUE - BO AC/DC HAI CHIEU 50 kW (clean-room)\n\nLuoi 3 pha 380/400 V 50 Hz  <->  bus DC 880 V (+-440 V), NPC 3 muc, fsw 16 kHz\n\n"
           "Trang 1: Cong suat (luoi, LCL, soft start AC/DC, cau NPC, tu bus, cong DC)\nTrang 2: Gate driver cach ly 12 kenh\nTrang 3: Do luong cach ly + bao ve phan cung + cong PWM\nTrang 4: MCU, CAN, lai ro-le, EPO, nguon phu\nTrang 5: Giac noi giua cac bo (P1, P2, S, G-A/B/C, C) - moi linh kien co truong Bo\n\n"
           "CANH BAO: mach cao ap. Day la ban thiet ke de ky su dien tu cong suat review, mo phong lai va thu tren phan cung truoc khi che tao.\n"
           "Khong sao chep mach/layout/ma linh kien cua hang khac; ky hieu va gia tri do Red-Blue tu ve va tu tinh.")
write_symlib(OUT)
with open(OUT + "/bom-day-du.csv", "w", newline="", encoding="utf-8-sig") as fcsv:
    wr = csv.writer(fcsv); wr.writerow(["Ref", "Gia tri", "Cap linh kien", "Ghi chu", "Trang", "Bo", "Nhom", "Stt"])
    for row in prj.bom: wr.writerow(row)
print("OK", len(prj.bom), "linh kien")
