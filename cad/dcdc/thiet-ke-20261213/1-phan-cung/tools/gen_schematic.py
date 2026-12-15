"""gen_schematic.py - sinh schematic KiCad cho tang DC/DC hai chieu 50 kW, phuong an B (2 bo ha ap 440 V xep chong), 150 A (clean-room Red-Blue).
Chay tu thu muc 1-phan-cung:  <KiCad python> tools/gen_schematic.py schematic
Ra: rb-dcdc.kicad_sch (goc) + 4 trang con + rb.kicad_sym + bom-day-du.csv
Bo mach: PD (tu film + thanh cai), GD-U / GD-L (driver cong, cam len chan phu mo-dun), SD (do ap cach ly), C (bo dieu khien cua AC/DC DUNG LAI NGUYEN - chi ve giac),
KHUNG (linh kien bat khung, dau day truc tiep)."""
import sys, os, csv
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kisch import *

OUT = sys.argv[1]
u = lambda n: round(n * 2.54, 3)
P = lambda x, y: (u(x), u(y))

# ---------------------------------------------------------------- ky hieu bo sung
defsym("DU_V", "D", [([line((-1.27, -1.27), (1.27, -1.27), (0, 1.27), (-1.27, -1.27)), line((-1.27, 1.27), (1.27, 1.27))],
                      [("2", "K", 0, 2.54, 270, 1.27), ("1", "A", 0, -2.54, 90, 1.27)])])
gsw, gcoil = SYMS["SW_H"].units[0][0], SYMS["COIL_V"].units[0][0]
hp = lambda a, b: [(a, a, -3.81, 0, 0, 1.27), (b, b, 3.81, 0, 180, 1.27)]
vp = lambda a, b: [(a, a, 0, 3.81, 270, 1.27), (b, b, 0, -3.81, 90, 1.27)]
defsym("CONT1A", "K", [(gsw, hp("1", "2")), (gcoil, vp("A1", "A2")), (gsw, hp("13", "14"))])
defsym("REL1", "K", [(gsw, hp("1", "2")), (gcoil, vp("A1", "A2"))])
SP = ["", ""]
box("HALL", "U", left=["P+"], right=["P-"], bottom=["V+", "M", "V-"])
box("HBMOD", "Q", left=["9"] + SP + ["7", "8"] + SP + ["1", "2"] + SP + ["6", "5"], right=["4"] + SP + SP + ["10", "11"] + SP + SP + ["3"], w=20.32)   # so chan = so chan datasheet EconoDUAL 3
box("GDRV", "U", left=["VCC1"] + SP + ["IN+"] + SP + ["IN-"] + SP + ["RDY"] + SP + ["FLT#"] + SP + ["RST#"] + SP + ["GND1"],
    right=["DESAT"] + SP + ["VCC2"] + SP + ["OUTH"] + SP + ["OUTL"] + SP + ["CLAMP"] + SP + ["GND2"] + SP + ["VEE2"])
box("ISODCDC3", "PS", left=["VIN"] + SP + [""] + SP + ["GND"], right=["+15"] + SP + ["COM"] + SP + ["-5"], bottom=["DIS", "-10"])
box("PSU3", "PS", left=["VIN"] + SP + ["GND"], right=["+V"] + SP + ["COM"] + SP + ["-V"])
box("ISO5", "PS", left=["VIN"] + SP + ["GND"], right=["+V"] + SP + ["COM"])
box("ISOAMP", "U", left=["VDD1"] + SP + ["IN"] + SP + ["GND1"], right=["VDD2", "", "OUTP", "", "OUTN", "", "GND2"])
box("VREF", "U", left=["VIN", "GND"], right=["VOUT"])
def conn(n, pins=None, tag=""):
    nm = "CONN%d%s" % (n, tag)
    if nm not in SYMS: box(nm, "J", right=pins or [str(i + 1) for i in range(n)], w=7.62)
    return nm
MODPINS = ["1", "2", "5", "6", "7", "8", "9"]

prj = Project("rb-dcdc")
def mk(sh):
    S = lambda name, ref, val, x, y, **k: sh.sym(name, ref, val, u(x), u(y), board=k.pop("bd", None) or sh.board, **k)
    G = lambda p, n, d="R", **k: sh.lab(p, n, d, g=True, **k)
    return S, G

MOD = "Infineon FF450R12ME7_B11"
CL_MOD = "Mo-dun nua cau IGBT7 1200 V / 450 A EconoDUAL 3, de dong, cuc luc vit M6, chan phu ep (PressFIT) - Infineon FF450R12ME7_B11 (anh Hoai duyet 13/12/2026)"
CL_FILM = "Tu film DC-link 100 uF 800 V (700 V o 85 C), 4 chan buoc 52,5 x 20,3, 34,5 A rms - TDK B32778G8107 (anh Hoai duyet 13/12/2026). Dat cap dung sai J (+-5 %); 6 tu dau vao phai DO va GHEP CAP luc lap: tong hai nua lech <= 1 %"
CL_ECK100 = "Contactor DC 1000 VDC / 100 A o 85 C, hai chieu, cuon 24 VDC 6 W, tiep diem phu NO - TE ECK100BH5AAA (kho RB), coc M5"
CL_ECK250 = "Contactor DC 1000 VDC / 250 A, hai chieu, cuon 9-36 V co mach tiet kiem (khoi dong 3,6 A, giu 1,7 W), tiep diem phu NO - TE ECK250B (anh Hoai duyet 13/12/2026; ma dat hang day du CHUA doi chieu datasheet)"
CL_HALL = "Cam bien dong Hall vong kin +-300 A dinh, 1:2000, cap +-15 V - LEM LA 205-S (da duyet o AC/DC), bat khung, day xuyen lo"
CL_COC = "Lo M6 bat dau cot truc tiep len mat dong (pad 14 mm), 100 A. Kieu coc / dem CHUA CHON MA"

# ================================================================ TRANG 1: CONG SUAT
def power():
    sh = Sheet(prj, "dcdc-1-cong-suat.kicad_sch", "1 - Cong suat", "User 900 330")
    sh.board = "KHUNG"
    S, G = mk(sh)
    sh.text(u(8), u(5), "TANG DC/DC HAI CHIEU 50 kW - BUS 880 V <-> PACK 50-800 V, +-150 A - PHUONG AN B: 2 BO HA AP 440 V XEP CHONG, DIEM GIUA RIENG M  |  clean-room Red-Blue, CHUA duoc ky su DTCS duyet", 3.0, True)
    # --- A. phia bus
    sh.frame(u(6), u(12), u(92), u(100), "A. Phia bus: cau chi - contactor KB + nap mem KBP - xa tu")
    sh.group = "BUS"
    j = S(conn(3), "J", "BUS DC CHUNG (M8)", 12, 60, cls="Terminal M8 1000 V, 100 A"); G(j["1"], "BUSP"); G(j["2"], "BUSN"); G(j["3"], "PE")
    p0 = P(20, 24); G(p0, "BUSP", "L", stub=0)
    fb = S("FUSE_H", "F", "aR 100A 1000VDC", 28, 24, cls="Cau chi ban dan aR 100 A / 1000 VDC bat bu-long (cung ho voi cau chi pack). CHUA CHON MA")
    sh.w(p0, fb["1"]); sh.w(fb["2"], P(40, 24)); G(P(36, 24), "BUSF", "U")
    fbn = S("FUSE_H", "F", "aR 100A 1000VDC", 28, 34, cls="Cau chi ban dan aR 100 A / 1000 VDC bat bu-long (cung ho voi cau chi pack). CHUA CHON MA")
    G(fbn["1"], "BUSN", "L"); G(fbn["2"], "DCN2", "R")
    kb = S("CONT1A", "K1", "KB - TE ECK100BH5AAA", 46, 24, unit=1, cls=CL_ECK100); sh.w(P(40, 24), kb["1"]); sh.w(kb["2"], P(62, 24))
    kbp = S("REL1", "K2", "KBP - TE ECK100BH5AAA (nap mem)", 44, 16, unit=1, cls=CL_ECK100)
    rp = S("R_H", "R", "100R xung>=100J", 54, 16, cls="Dien tro nap mem 100 Ohm, chiu xung >= 100 J moi lan (tinh: 71 J), vo nhom bat khung. CHUA CHON MA")
    sh.w(P(40, 24), P(40, 16), kbp["1"]); sh.w(kbp["2"], rp["1"]); sh.w(rp["2"], P(62, 16), P(62, 24))
    G(P(62, 24), "DCP2", "R")
    rdis = S("R_V", "R", "5k6 300W lien tuc", 30, 44, cls="Dien tro xa 5,6 k, vo nhom bat khung co tan nhiet, chiu LIEN TUC 170 W (976 V) + xung 120 J; chon co 300 W. CHUA CHON MA")
    kd = S("REL1", "K6", "KXA - ro-le cao ap THUONG DONG (xa)", 36, 54, unit=1, cls="Ro-le cao ap 1 cuc THUONG DONG >= 1000 VDC, >= 1 A, cuon 24 VDC: cap dien cuon = NGUNG xa, mat 24 V = tu xa (anh Hoai duyet Q2-3 phuong an A, 13/12/2026). CHUA CHON MA", note="ky hieu ve dang thuong mo")
    fd = S("FUSE_H", "F", "gPV 2A 1500VDC 10x85", 46, 54, cls="Cau chi nhanh xa gPV 2 A / 1500 VDC 10x85 (chong ngan mach nhanh xa). CHUA CHON MA")
    G(rdis["1"], "DCP2", "U"); sh.w(rdis["2"], P(30, 54), kd["1"]); sh.w(kd["2"], fd["1"]); G(fd["2"], "DCN2", "R")
    sh.text(u(8), u(70), "Cau chi HAI cuc, contactor KB MOT cuc (cuc duong) - anh Hoai quyet 13/12/2026 (O-11).\nTrinh tu: KBP dong -> tu vao nap qua 100 Ohm (15 ms) -> |BUSF - Vu - Vl| < 20 V -> KB dong -> KBP mo.\n"
            "KXA thuong DONG: mat 24 V la xa qua 5,6 k: tu kenh 250 uF (ca tu ra, xa theo qua diode) xuong 60 V sau ~3,8 s (4,1 s neu tu +10 %). Dien tro chon de CHIU LIEN TUC khi KB dinh ma bus con dien: 138 W o 880 V, 170 W o 976 V (0,16 A) - khong can bao ve nhiet, nhung nong: bat len khung kim loai co gio.\nChua co nhanh dap R-C tren bo: neu can (cap bus > 5 uH) dau 470 uF + 0,3 Ohm vao coc DCP2/DCN2 cua bo PD.", 1.7)
    # --- B. hai nua cau + tu vao
    sh.frame(u(94), u(12), u(220), u(100), "B. Hai mo-dun nua cau (QU: DCP2-M, QL: M-DCN2) + tu film vao 3 x 100 uF moi nua + dien tro can bang (bo PD)")
    for i, (ref, top, bot, sw, tag) in enumerate((("Q1", "DCP2", "M", "SWA", "U"), ("Q2", "M", "DCN2", "SWB", "L"))):
        sh.group = "MOD" + tag; y = 30 + 38 * i
        q = S("HBMOD", ref, MOD + " (Q%s)" % tag, 110, y, cls=CL_MOD)
        G(q["4"], top, "R"); G(q["3"], bot, "R"); G(q["10"], sw, "R"); G(q["11"], sw, "R")
        for pn, nn in (("9", "C1"), ("7", "G1"), ("8", "E1"), ("1", "G2"), ("2", "E2")): G(q[pn], "%s_%s" % (nn, tag), "L")
        G(q["6"], "NTCM_%sA" % tag, "L"); G(q["5"], "NTCM_%sB" % tag, "L")
        sh.board = "PD"; sh.group = "CIN" + tag
        for k in range(3):
            c = S("C_V", "C", "100uF 800V film", 140 + 10 * k, y, cls=CL_FILM); G(c["1"], top, "U"); G(c["2"], bot, "D")
        sh.group = "BAL" + tag
        r1 = S("R_V", "R", "51k 3W", 174, y - 3, cls="Dien tro can bang 51 k 3 W 500 V, truc, chan xuyen lo. CHUA CHON MA"); r2 = S("R_V", "R", "51k 3W", 174, y + 3, cls="Dien tro can bang 51 k 3 W 500 V, truc, chan xuyen lo. CHUA CHON MA")
        G(r1["1"], top, "U"); sh.w(r1["2"], r2["1"]); G(r2["2"], bot, "D"); G(P(174, y), "BAL_" + tag, "R")
        sh.board = "KHUNG"
    sh.text(u(96), u(88), "Chan phu mo-dun (so theo datasheet): 9 = C1, 7 = G1, 8 = E1 (= cuc AC), 1 = G2, 2 = E2 (= DC-), 5/6 = NTC trong mo-dun (KHONG dung: cach dien cua NTC trong mo-dun chi la chuc nang).\n"
            "Cuc luc: 4 = DC+, 3 = DC-, 10/11 = AC. E1_U = SWA, E2_U = M, C1_U = DCP2; E1_L = SWB, E2_L = DCN2, C1_L = M (cung net ve dien, tach ten de di day Kelvin).\n"
            "Nua DUOI: van 'tich cuc' la T2 (noi SWB voi DCN2): Vo2 = d(T2) x Vl. Nua TREN: van tich cuc la T1: Vo1 = d(T1) x Vu.", 1.7)
    # --- C. cuon cam + tu ra + phia pack
    sh.frame(u(222), u(12), u(348), u(100), "C. Cuon cam 2 x 230 uH - tu ra 2 x 100 uF moi nua (bo PD) - cau chi - do dong - contactor pack")
    for i, (sw, vo, tag, pk, kn) in enumerate((("SWA", "VO1", "A", "PKP", "K3"), ("SWB", "VO2", "B", "PKN", "K4"))):
        y = 30 + 38 * i; sh.group = "OUT" + tag
        p0 = P(228, y); G(p0, sw, "L", stub=0)
        h = S("HALL", "U", "LEM LA 205-S 1:2000 (iL%s)" % tag, 236, y, cls=CL_HALL); sh.w(p0, h["P+"])
        G(h["V+"], "+15V_H", "D"); G(h["M"], "IHALL_" + tag, "D", stub=5.08); G(h["V-"], "-15V_H", "D", stub=7.62)
        l = S("L_H", "L", "230uH 150A Isat>=220A", 250, y, cls="Cuon cam 230 uH (>= 160 uH o 200 A), 150 A lien tuc, Isat >= 220 A, cach dien 1000 VDC voi dat - DAT RIENG, xem 02-thong-so-va-tinh-toan.md muc 3")
        sh.w(h["P-"], l["1"]); sh.w(l["2"], P(262, y)); G(P(258, y), vo, "U")
        f = S("FUSE_H", "F", "Mersen D100QS250-4 aR 250A 1000VDC", 268, y, cls="Cau chi aR 250 A / 1000 VDC, cat 100 kA (L/R <= 1 ms), dong cat nho nhat 2430 A, bat bu-long - Mersen D100QS250-4 (anh Hoai duyet 13/12/2026)")
        sh.w(P(262, y), f["1"])
        if i == 0:
            hp_ = S("HALL", "U", "LEM IN 200-S (do dong pack)", 284, y, cls="Cam bien dong fluxgate vong kin +-200 A, cap +-15 V toi 0,32 A - LEM IN 200-S (anh Hoai duyet 13/12/2026); can nguon +-15 V rieng, xem TOM-TAT")
            sh.w(f["2"], hp_["P+"]); G(hp_["V+"], "+15V_P", "D"); G(hp_["M"], "IHALL_DC", "D", stub=5.08); G(hp_["V-"], "-15V_P", "D", stub=7.62); src = hp_["P-"]
        else: src = f["2"]
        k = S("CONT1A", kn, "KP%s - TE ECK250B" % ("+" if i == 0 else "-"), 304, y, unit=1, cls=CL_ECK250)
        sh.w(src, k["1"]); sh.w(k["2"], P(316, y)); G(P(316, y), pk, "R", stub=0)
        sh.board = "PD"; sh.group = "CO" + tag
        for kk in range(2):
            c = S("C_V", "C", "100uF 800V film", 326 + 9 * kk, y + (10 if i == 0 else -10), cls=CL_FILM)
            G(c["1"], "VO1" if i == 0 else "M", "U"); G(c["2"], "M" if i == 0 else "VO2", "D")
        sh.board = "KHUNG"
    sh.group = "PACK"
    jp = S(conn(3), "J", "PACK (M8 / giac pack)", 336, 49, cls="Terminal M8 1000 V, 200 A"); G(jp["1"], "PKP"); G(jp["2"], "PKN"); G(jp["3"], "PE")
    sps = S("PSU3", "PS", "Nguon +-15 V cho IN 200-S", 300, 92, cls="Nguon 24 V -> +-15 V >= 0,5 A moi nhanh cho LEM IN 200-S, ray DIN. CHUA CHON MA (bo C chi cap duoc ~0,33 A)")
    G(sps["VIN"], "+24V", "L"); G(sps["GND"], "GND", "L"); G(sps["+V"], "+15V_P", "R"); G(sps["COM"], "AGND", "R"); G(sps["-V"], "-15V_P", "R")
    sh.text(u(224), u(84), "Tu ra tren bo PD chi mang dong gon (9 A rms): duong 150 A di cap thang cuon cam -> cau chi, nhanh re ngan ve coc VO1/VO2 cua bo PD.\nCA HAI cuc pack deu qua cuon cam, cau chi, contactor. Pack nam doi xung quanh M: 4 pack KHONG chung cuc am.", 1.7)
    # --- D. cau chi day do + cuon hut
    sh.frame(u(6), u(102), u(220), u(126), "D. Cau chi day lay mau cao ap 1 A (gan khung, sat diem lay) -> bo SD")
    sh.group = "FS"
    for i, (src, dst) in enumerate([("DCP2", "S_DCP2"), ("M", "S_M"), ("M", "S_ML"), ("M", "S_MO"), ("DCN2", "S_DCN2"), ("VO1", "S_VO1"), ("VO2", "S_VO2"), ("PKP", "S_PKP"), ("PKN", "S_PKN"), ("BUSF", "S_BUSF")]):
        fs = S("FUSE_H", "FS", "gPV 1A 1500VDC 10x85", 16 + 20 * i, 114, cls="Cau chi day do 1 A 10x85 (gPV 1500 VDC), de cau chi 1 cuc gan ray, dat sat diem lay mau")
        G(fs["1"], src, "L"); G(fs["2"], dst, "R")
    sh.frame(u(222), u(102), u(348), u(126), "E. Cuon hut (nguon +24V_SAFE qua vong dung khan) va tiep diem phu - noi ve bo C")
    sh.group = "COIL"
    for i, (kn, sy, cu, au, coil) in enumerate((("K1", "CONT1A", 2, 3, "COIL_K1H"), ("K2", "REL1", 2, None, "COIL_K2"), ("K3", "CONT1A", 2, 3, "COIL_K3"), ("K4", "CONT1A", 2, 3, "COIL_K4"), ("K6", "REL1", 2, None, "COIL_K6"))):
        c = S(sy, kn, "cuon 24VDC", 230 + 12 * i, 114, unit=cu, bom=False); G(c["A1"], "+24V_SAFE", "U"); G(c["A2"], coil, "D")
        if au:
            a = S(sy, kn, "phu NO", 296 + 16 * [0, 0, 1, 2][i], 106, unit=au, bom=False); G(a["13"], "+24V", "L"); G(a["14"], "%s_AUX" % kn, "R")
    sh.text(u(8), u(82), "GHI CHU AN TOAN\n- Mang noi IT 880 VDC, 4 kenh chung bus: moi diem cao ap co the len 1000 V so voi dat khi co cham dat o cuc kia.\n"
            "- KB noi vao ngo COIL_K1H cua bo C (ngo dong lien tuc; dien tro giu 100 Ohm cua AC/DC nam tren bo ro-le AC nen KHONG co o day). Ngo xung COIL_K1 de trong.\n"
            "- KP+ / KP- (ECK250B) hut 3,6 A luc dong: dong LECH nhau >= 0,3 s; MOSFET lai cuon va cau chi 5 A tren bo C phai kiem lai (DIEM HO).\n"
            "- Khoa cung chong nguoc cuc va watchdog cung CHUA co trong ban nay (bo C dung lai nguyen) - DIEM HO, xem TOM-TAT.", 1.8)
    return sh

# ================================================================ TRANG 2: DRIVER CONG (2 bo GD-U, GD-L giong nhau)
LV14 = lambda ph: ["+24V_DRV", "GND", "+3V3", "GND", "PWM_1" + ph, None, "PWM_3" + ph, None, "DRV_FLT_%s#" % ph, "DRV_RDY", "DRV_RST#", "GND", "+24V_DRV", "GND"]
def gate():
    sh = Sheet(prj, "dcdc-2-gate-driver.kicad_sch", "2 - Driver cong", "User 520 420")
    S, G = mk(sh)
    sh.text(u(8), u(5), "DRIVER CONG: moi mo-dun 1 bo GD up ngang ngay tren mo-dun (ep vao 7 chan phu). Moi van: UCC21750 + nguon cach ly 3 W +15 / -5 V. DESAT, kep Miller, tat mem.", 2.8, True)
    for bi, (tag, ph) in enumerate((("U", "A"), ("L", "B"))):
        sh.board = "GD-" + tag
        em = {1: "E1_" + tag, 2: "E2_" + tag}; col = {1: "C1_" + tag, 2: "E1_" + tag}
        for n in (1, 2):
            cx, cy = 8 + 96 * bi, 14 + 64 * (n - 1); sh.group = "CH%d" % n
            ch = "%d%s" % (n, tag); vdd, vee = "VDD_" + ch, "VEE_" + ch
            sh.frame(u(cx), u(cy), u(cx + 92), u(cy + 60), "Bo GD-%s, kenh T%d - emitter = %s - collector (DESAT) = %s" % (tag, n, em[n], col[n]))
            X, Y = cx + 30, cy + 24
            d = S("GDRV", "U", "UCC21750 (DESAT, clamp, tat mem)", X, Y, cls="IC gate driver cach ly tang cuong, DESAT, Miller clamp, tat mem, UVLO, ra +-10 A - TI UCC21750 (da duyet o AC/DC)")
            G(d["VCC1"], "+3V3", "L"); G(d["IN+"], "PWM_%d%s" % (1 if n == 1 else 3, ph), "L"); G(d["IN-"], "GND", "L"); G(d["RDY"], "DRV_RDY", "L")
            G(d["FLT#"], "DRV_FLT_%s#" % ph, "L"); G(d["RST#"], "DRV_RST#", "L"); G(d["GND1"], "GND", "L")
            rds = S("R_H", "R", "1k", X + 13.5, Y - 9, cls="R 1 k 1% 0805")
            dds = S("D_H", "D", "2x diode nhanh 1kV nt", X + 19, Y - 9, cls="2 diode nhanh 1 kV noi tiep (DESAT), Cj thap")
            sh.w(d["DESAT"], rds["1"]); sh.w(rds["2"], dds["1"]); G(dds["2"], col[n], "R")
            cb = S("C_H", "C", "100pF C0G", X + 13, Y - 13, cls="Tu 100 pF C0G 50 V (thoi gian mu DESAT)")
            sh.w(P(X + 8, Y - 9), P(X + 8, Y - 13), cb["1"]); G(cb["2"], em[n], "R")
            G(d["VCC2"], vdd, "R")
            ron = S("R_H", "R", "Rg_on 2R2 2W", X + 13.5, Y - 3, cls="Dien tro cong mo 2.2 Ohm 2 W chiu xung 2512 (chinh theo do xung kep)")
            rof = S("R_H", "R", "Rg_off 2R2 2W", X + 13.5, Y, cls="Dien tro cong tat 2.2 Ohm 2 W chiu xung 2512 (chinh theo do xung kep)")
            sh.w(d["OUTH"], ron["1"]); sh.w(d["OUTL"], rof["1"])
            sh.w(ron["2"], P(X + 22, Y - 3), P(X + 22, Y)); sh.w(rof["2"], P(X + 36, Y)); G(P(X + 36, Y), "G%d_%s" % (n, tag), "R", stub=0)
            sh.w(d["CLAMP"], P(X + 25, Y + 3), P(X + 25, Y))
            rge = S("R_V", "R", "10k", X + 29, Y + 4, cls="R 10 k 0805"); sh.w(P(X + 29, Y), rge["1"]); G(rge["2"], em[n], "D")
            tv = S("D_V", "D", "TVS 2 chieu +-18V", X + 33, Y + 4, cls="TVS hai chieu 18 V 600 W (bao ve cuc cong)"); sh.w(P(X + 33, Y), tv["1"]); G(tv["2"], em[n], "D")
            G(d["GND2"], em[n], "R"); G(d["VEE2"], vee, "R")
            Xp, Yp = cx + 30, cy + 48
            ps = S("ISODCDC3", "PS", "MGJ3T24150505MC +15/-5V 120mA", Xp, Yp, cls="DC/DC cach ly 3 W vao 18-36 V, ra +15 V / -5 V 120 mA (cau hinh IGBT), 15 pF, duong ro 7 mm - Murata MGJ3T24150505MC. DE XUAT, CHUA DUYET (thay MGJ1 1 W: FF450 can ~2,1 W moi kenh o 16 kHz)")
            G(ps["VIN"], "+24V_DRV", "L"); G(ps["GND"], "GND", "L"); sh.nc(ps["DIS"]); sh.nc(ps["-10"])
            for pn, nn, dy in (("+15", vdd, -3), ("COM", em[n], 0), ("-5", vee, 3)):
                sh.w(ps[pn], P(Xp + 14, Yp + dy)); G(P(Xp + 14, Yp + dy), nn, "R")
            c1 = S("C_V", "C", "10uF 25V", Xp + 10, Yp - 1.5, cls="Tu gom 10 uF 25 V X7R"); sh.w(P(Xp + 10, Yp - 3), c1["1"]); sh.w(c1["2"], P(Xp + 10, Yp))
            c2 = S("C_V", "C", "10uF 25V", Xp + 10, Yp + 1.5, cls="Tu gom 10 uF 25 V X7R"); sh.w(P(Xp + 10, Yp), c2["1"]); sh.w(c2["2"], P(Xp + 10, Yp + 3))
            c3 = S("C_V", "C", "100nF", cx + 8, cy + 12, cls="Tu gom 100 nF 50 V X7R"); G(c3["1"], "+3V3", "U"); G(c3["2"], "GND", "D")
            c4 = S("C_V", "C", "10uF 25V", cx + 8, cy + 46, cls="Tu gom 22 uF 25 V X7R"); G(c4["1"], "+24V_DRV", "U"); G(c4["2"], "GND", "D")
        # giac
        sh.group = "X"; cx = 8 + 96 * bi
        sh.frame(u(cx), u(142), u(cx + 92), u(160), "Bo GD-%s: chan phu mo-dun (ep) va giac ve bo C" % tag)
        xm = S(conn(7, MODPINS, "M"), "X", "7 chan phu mo-dun Q%s (PressFIT)" % tag, cx + 14, 150, cls="7 lo ep chan phu EconoDUAL 3 theo ban ve datasheet FF450R12ME7_B11 (lo theo AN2006-05 cua Infineon - CHUA doc)")
        for pn, nn in (("9", "C1"), ("7", "G1"), ("8", "E1"), ("1", "G2"), ("2", "E2")): G(xm[pn], "%s_%s" % (nn, tag))
        G(xm["6"], "NTCM_%sA" % tag); G(xm["5"], "NTCM_%sB" % tag)
        xl = S(conn(14), "X", "Tin hieu + nguon tu bo C", cx + 56, 151, cls="Giac 2x7 chan 2.54 mm co khoa")
        for i, nm in enumerate(LV14(ph)):
            if nm: G(xl[str(i + 1)], nm)
            else: sh.nc(xl[str(i + 1)])
    sh.text(u(204), u(16), "LUU Y (ky su DTCS phai duyet)\n- Cong suat cong: QG 7,2 uC (+-15 V), Cies 69 nF -> ~6,5 uC cho -5..+15 V -> 104 mA, 2,1 W moi van o 16 kHz.\n  Nguon cong MGJ1 1 W da duyet o AC/DC KHONG du. MGJ3 cho 120 mA (du 13 %) - bien mong.\n"
            "- MGJ3: duong ro 7 mm, UL chi cong nhan cach dien tang cuong toi 250 Vrms; hang ghi chiu duoc 3 kV lien tuc o muc cach dien CHUC NANG.\n  Mach dieu khien SELV vi vay dua vao UCC21750 + khe bo mach; ky su phai quyet co chap nhan khong.\n"
            "- Cau hinh chan MGJ3 cho IGBT: +15 = chan 10, COM = chan 9, -5 = chan 7; chan 8 (-10 V) va chan 3 (Dis/Sync) de ho. SUY RA tu bang chan, chua doi chieu so do ung dung cua hang.\n"
            "- Mo-dun duoc do o +-15 V; lai o +15 / -5 V thi Eoff va chong bat nham phai kiem bang do xung kep.\n- Rg khoi dau 2,2 Ohm (datasheet do o 0,6 Ohm): dinh dong cong ~6,7 A.\n"
            "- DESAT T2 lay collector tai chan 8 (E1 = cuc AC). NTC trong mo-dun khong dung: 2 lo ep de trong, co lap.\n- PWM: T1 = PWM_1x, T2 = PWM_3x cua giac driver bo C = HRTIM CHA1/CHA2 (GD-U) va CHC1/CHC2 (GD-L): cap bu cung timer, dead-time cung (da doi chieu so-do-chan-mcu.csv).\n- Khi loi, bo C tat PWM_1x ngay va PWM_3x sau ~3 us (mach khoa cua NPC): o nua DUOI van tich cuc T2 tat tre 3 us - chap nhan duoc, firmware can biet.", 1.9)
    return sh

# ================================================================ TRANG 3: DO AP CACH LY (bo SD)
def sense():
    sh = Sheet(prj, "dcdc-3-do-ap.kicad_sch", "3 - Do ap cach ly", "User 560 420")
    sh.board = "SD"
    S, G = mk(sh)
    sh.text(u(8), u(5), "BO SD - DO AP CACH LY 6 KENH (chia ap 5 x 402 k -> AMC1411 -> vi sai ve bo C). Tham chieu moi kenh dat o dau AM de ngo vao luon duong.", 2.8, True)
    #        hv,        ref,       mien, rs,     dich,  ten ADC bo C, mo ta
    chans = [("S_DCP2", "S_M", "M", "6k2", None, "VDCP", "Vu = DCP2 - M (3,08 mV/V)"), ("S_VO1", "S_M", "M", "4k02", None, "VGA", "Vo1 = VO1 - M (2,0 mV/V, toi 500 V)"),
             ("S_ML", "S_DCN2", "N", "6k2", None, "VDCN", "Vl = M - DCN2 (3,08 mV/V)"), ("S_BUSF", "S_DCN2", "N", "2k0", None, "VGC", "Vbus truoc KB = BUSF - DCN2 (1,0 mV/V)"),
             ("S_MO", "S_VO2", "O2", "4k02", None, "VGB", "Vo2 = M - VO2 (2,0 mV/V, toi 500 V)"), ("S_PKP", "S_PKN", "PK", "2k87", "6k65", "VOUT", "Vpack CO DAU = PKP - PKN (0,996 mV/V, 0 V -> 0,995 V)")]
    sh.frame(u(6), u(12), u(110), u(134), "A. 6 kenh do ap")
    for i, (hv, ref, dom, rs, rofs, adc, desc) in enumerate(chans):
        cx, cy = 12, 26 + 18 * i; sh.group = "VS%d" % i
        sh.text(u(cx + 36), u(cy - 7), desc, 1.5)
        G(P(cx, cy), hv, "L", stub=0); prev = P(cx, cy)
        for k in range(5):
            r = S("R_H", "R", "402k 0.1% HV", cx + 4 + 5 * k, cy, cls="Dien tro cao ap 402 k 0.1% 25 ppm 2512, >= 500 V lam viec (5 con noi tiep = 2,01 M; than 2512 de du duong ro 12,5 mm ca chuoi)")
            sh.w(prev, r["1"]); prev = r["2"]
        a = S("ISOAMP", "U", "AMC1411", cx + 44, cy, cls="Khuech dai cach ly tang cuong (vao 0-2 V, ra vi sai), CMTI >= 50 V/ns")
        sh.w(prev, a["IN"])
        rsh = S("R_V", "R", rs + " 0.1%", cx + 29, cy + 3, cls="R %s 0.1%% 25 ppm" % rs); sh.w(P(cx + 29, cy), rsh["1"]); G(rsh["2"], ref, "D")
        cf = S("C_V", "C", "1nF C0G", cx + 33, cy + 3, cls="Tu 1 nF C0G"); sh.w(P(cx + 33, cy), cf["1"]); G(cf["2"], ref, "D")
        if rofs:
            ro = S("R_V", "R", rofs + " 0.1%", cx + 37, cy - 3, cls="R %s 0.1%% 25 ppm" % rofs); sh.w(P(cx + 37, cy), ro["2"]); G(ro["1"], "+3V3_ISO_" + dom, "U")
        G(a["VDD1"], "+3V3_ISO_" + dom, "L"); G(a["GND1"], ref, "L"); G(a["VDD2"], "+3V3A", "R"); G(a["GND2"], "AGND", "R")
        G(a["OUTP"], "VS_%s_P" % adc, "R"); G(a["OUTN"], "VS_%s_N" % adc, "R")
        cd = S("C_V", "C", "100nF", cx + 64, cy + 3, cls="Tu gom 100 nF 50 V X7R"); G(cd["1"], "+3V3A", "U"); G(cd["2"], "AGND", "D")
    sh.frame(u(114), u(12), u(180), u(72), "B. Nguon cach ly 4 mien (M, N = DCN2, O2 = VO2, PK = PKN) + on ap 3,3 V")
    for i, (dom, ref) in enumerate([("M", "S_M"), ("N", "S_DCN2"), ("O2", "S_VO2"), ("PK", "S_PKN")]):
        sh.group = "ISO"
        ps = S("ISO5", "PS", "RHV2-0505S/R20", 126, 24 + 12 * i, cls="DC/DC cach ly 1 W 5 V->5 V, cach ly tang cuong >= 5 kVrms")
        G(ps["VIN"], "+5V", "L"); G(ps["GND"], "GND", "L"); G(ps["+V"], "+VRAW_ISO_" + dom, "R"); G(ps["COM"], ref, "R")
        sh.group = "LDO%d" % i
        ld = S("VREF", "U", "LDO 3.3V", 152, 24 + 12 * i, cls="LDO 3.3 V 150 mA, vao toi da >= 16 V, SOT-23")
        G(ld["VIN"], "+VRAW_ISO_" + dom, "L"); G(ld["GND"], ref, "L"); G(ld["VOUT"], "+3V3_ISO_" + dom, "R")
        for k, (x, n) in enumerate(((142, "+VRAW_ISO_" + dom), (166, "+3V3_ISO_" + dom))):
            c = S("C_H", "C", "1uF 25V", x, 29 + 12 * i, cls="Tu gom 1 uF X7R 25 V"); G(c["1"], n, "L"); G(c["2"], ref, "R")
    sh.frame(u(114), u(76), u(180), u(134), "C. Giac")
    sh.group = "X"
    VS = [n for a in ("VGA", "VGB", "VGC", "VDCP", "VDCN", "VOUT") for n in ("VS_%s_P" % a, "VS_%s_N" % a)] + ["+3V3A", "AGND", "+5V", "GND"]
    HVC = "Dau day cao ap han truc tiep (lo 1,3 mm, day 1000 V co cau chi 1 A o dau nguon), moi kenh mot lo theo cot"
    for k, (title, cl, nl) in enumerate([("Mien M: DCP2, VO1, tham chieu M", HVC, ["S_DCP2", "S_VO1", "S_M"]),
                                         ("Mien N: M (day rieng), BUSF, tham chieu DCN2", HVC, ["S_ML", "S_BUSF", "S_DCN2"]),
                                         ("Mien O2: M (day rieng), tham chieu VO2", HVC, ["S_MO", "S_VO2"]),
                                         ("Mien PK: PKP, tham chieu PKN", HVC, ["S_PKP", "S_PKN"])]):
        j = S(conn(len(nl)), "X", title, 124, 84 + 8 * k, cls=cl)
        for i, nm in enumerate(nl): G(j[str(i + 1)], nm)
    j = S(conn(16), "X", "Tin hieu do ap ve bo C", 160, 104, cls="Giac 2x8 chan 2.54 mm co khoa (cap det xoan doi)")
    for i, nm in enumerate(VS): G(j[str(i + 1)], nm)
    sh.text(u(184), u(14), "TI LE (tang vi sai tren bo C: ADC = 1,5 x Vin + Vref; kenh VGx co Vref = 1,65 V nen Vin toi da ~1,1 V)\n"
            "- Vu, Vl (kenh VDCP, VDCN cua bo C): 3,08 mV/V -> 440 V = 1,355 V -> ADC 2,03 V. So sanh qua ap cung cua bo C dung 2 kenh nay.\n"
            "- Vo1, Vo2 (kenh VGA, VGB): 2,0 mV/V -> 440 V = 0,88 V -> ADC 2,97 V; bao hoa tren ~550 V.\n- Vbus truoc KB (kenh VGC): 1,0 mV/V -> 976 V = 0,97 V -> ADC 3,11 V.\n"
            "- Vpack co dau (kenh VOUT): Vin = 0,995 V + 0,996 mV/V -> do duoc -895..+1000 V; ADC = 1,49 V tai 0 V. Muc dich = 3,3 V on ap cach ly qua 6k65 (sai so muc dich theo LDO ~1 %: hieu chuan diem 0).\n\n"
            "MIEN CACH LY: M (Vu, Vo1) | N (Vl, Vbus) | O2 (Vo2) | PK (Vpack). Giua cac mien va voi ha ap: xem layout.\n"
            "Diem giua M di 3 day rieng, moi day 1 cau chi: S_M (tham chieu mien M), S_ML (dinh chuoi Vl), S_MO (dinh chuoi Vo2) - de khong net nao phai chay qua mien khac tren bo.\n"
            "Nguong qua ap cung tren bo C (dien tro 1k15 + 10k tu chuan 2,5 V -> 488 V/nua): muon 480 V/nua (D-02) thi doi 1k15 -> 1k33. Gia tri linh kien bo C, khong doi bo mach.\n"
            "Do chinh xac: xem 02-thong-so-va-tinh-toan.md muc 10 (uoc luong, chua co bang sai so day du).", 1.8)
    return sh

# ================================================================ TRANG 4: GIAC NOI GIUA CAC BO + BO C DUNG LAI
def links():
    sh = Sheet(prj, "dcdc-4-giac-noi-bo.kicad_sch", "4 - Giac noi giua cac bo", "User 700 420")
    S, G = mk(sh)
    sh.text(u(8), u(5), "GIAC NOI: PD tu film + thanh cai | GD-U, GD-L driver | SD do ap | C = BO DIEU KHIEN CUA AC/DC DUNG LAI NGUYEN (rb-acdc-c, chi ve cac giac dang dung) | KHUNG", 2.8, True)
    VS = [n for a in ("VGA", "VGB", "VGC", "VDCP", "VDCN", "VOUT") for n in ("VS_%s_P" % a, "VS_%s_N" % a)] + ["+3V3A", "AGND", "+5V", "GND"]
    cols = [
     ("PD", [("Vao tu bus (sau KB): DCP2, DCN2", CL_COC, ["DCP2", "DCN2"]),
             ("Bat len cuc DC mo-dun QU (vit M6): 4 = DCP2, 3 = M", "Lo bat vit M6 cuc luc EconoDUAL 3, cach nhau 22 mm", ["DCP2", "M"]),
             ("Bat len cuc DC mo-dun QL (vit M6): 4 = M, 3 = DCN2", "Lo bat vit M6 cuc luc EconoDUAL 3, cach nhau 22 mm", ["M", "DCN2"]),
             ("Tu ra: VO1, VO2 (nhanh re tu cuon cam)", CL_COC, ["VO1", "VO2"]),
             ("Lay mau ap sang cau chi day do -> bo SD", "3 lo han day cao ap roi (lo 1,3 mm), moi lo nam trong mat dong cua net do", ["DCP2", "M", "DCN2"]),
             ("Diem do can bang (khong noi)", "2 diem do roi cach xa nhau (chenh 488 V - KHONG dung header)", ["BAL_U", "BAL_L"])]),
     ("C", [("Tin hieu do ap tu bo SD", "Giac 2x8 chan 2.54 mm co khoa", VS),
            ("Ra bo driver GD-U (giac driver pha A cua bo C)", "Giac 2x7 chan 2.54 mm co khoa", LV14("A")),
            ("Ra bo driver GD-L (giac driver pha B cua bo C)", "Giac 2x7 chan 2.54 mm co khoa", LV14("B")),
            ("Cam bien Hall iLA (giac Hall A)", "Giac 3 chan co khoa", ["+15V_H", "IHALL_A", "-15V_H"]),
            ("Cam bien Hall iLB (giac Hall B)", "Giac 3 chan co khoa", ["+15V_H", "IHALL_B", "-15V_H"]),
            ("Do dong pack IN 200-S (giac Hall DC; chi day tin hieu M + AGND)", "Giac 3 chan co khoa", [None, "IHALL_DC", None]),
            ("Cuon hut (giac cuon K1..K6 cua bo C)", "Giac 9 chan co khoa 3 A", ["+24V_SAFE", "+24V_SAFE", None, "COIL_K2", "COIL_K3", "COIL_K4", None, "COIL_K6", "COIL_K1H"]),
            ("Tiep diem phu KB, KP+, KP-", "Giac 4 chan co khoa", ["+24V", "K1_AUX", "K3_AUX", "K4_AUX"]),
            ("Nguon 24 V / AGND ra khung (nguon +-15 V cua IN 200-S)", "Giac nguon 2 chan 5 A", ["+24V", "GND"]),
            ("AGND ra nguon +-15 V cua IN 200-S", "Header 2.54 mm 2 chan", ["AGND", "AGND"])]),
    ]
    for ci, (bd, lst) in enumerate(cols):
        sh.board = bd; sh.group = "X"; x = 20 + 90 * ci; y = 20
        sh.text(u(x - 8), u(y - 6), "BO %s" % bd, 3.0, True)
        for title, cl, nl in lst:
            n = len(nl)
            sh.text(u(x - 8), u(y - 1.2), title, 1.6)
            j = S(conn(n), "X", title, x, y + 2 + (n + 1) / 2.0, cls=cl)
            for i, nm in enumerate(nl):
                if nm: G(j[str(i + 1)], nm)
                else: sh.nc(j[str(i + 1)])
            y += n + 8
    sh.text(u(200), u(16), "BO C (rb-acdc-c) DUNG LAI KHONG SUA BO MACH. Anh xa cho DC/DC:\n"
            "- Giac driver pha A -> GD-U, pha B -> GD-L; giac pha C de trong. PWM_1x = van T1, PWM_3x = van T2 (HRTIM CHA1/CHA2, CHC1/CHC2); PWM_2x, PWM_4x khong dung.\n"
            "- Hall A = iLA, Hall B = iLB (so sanh qua dong cung +-190 A co san), Hall C de trong (ngo vao ve 0 A), Hall DC = dong pack (IN 200-S).\n"
            "- Kenh ap: VDCP = Vu, VDCN = Vl (qua ap cung co san), VGA = Vo1, VGB = Vo2, VGC = Vbus truoc KB, VOUT = Vpack co dau.\n"
            "- Cuon hut: K1 = KB (ngo K1H), K2 = KBP, K3 = KP+, K4 = KP-, K6 = KXA (thuong DONG: K6_CMD = 1 la NGUNG xa); K5 khong dung.\n"
            "- NTC: 3 NTC tan nhiet / cuon cam noi thang ve giac NTC cua bo C (khong ve o day).\n\n"
            "VIEC PHAI DOI GIA TRI / KIEM TREN BO C (khong doi bo mach):\n"
            "1. Dien tro tai Hall DC 10 Ohm giu nguyen: IN 200-S co 1000 vong thu cap (datasheet) -> 10 mV/A tren dien tro tai, 5 mV/A tai ADC, +-200 A = 1,65 +- 1,0 V.\n"
            "2. ADC 12 bit cua MCU khong du cho muc tieu +-0,2 %: can ADC ngoai hoac lay mau du - DIEM HO.\n"
            "3. Nguon +-15 V tren bo C (10 W) khong du cho IN 200-S (toi 0,32 A): cap tu nguon rieng tren khung (+15V_P / -15V_P), chung AGND.\n"
            "4. KB noi vao ngo COIL_K1H (dong lien tuc, khong co dien tro giu vi dien tro do nam tren bo ro-le AC); ngo xung COIL_K1 de trong.\n"
            "5. MOSFET lai cuon (BUK98180-100A) va cau chi 5 A: ECK250B hut 3,6 A trong luc dong - chua kiem.\n"
            "6. Nguong qua ap: 1k15 -> 1k33 de cat o 480 V/nua.\n7. Chua co khoa cung chong nguoc cuc va watchdog cung.", 1.8)
    return sh

sheets = [power(), gate(), sense(), links()]
for sh in sheets: sh.write(OUT, date="2026-12-13")
write_root(prj, OUT, "RB DC/DC 50 kW hai chieu - phuong an B, 150 A - schematic chuc nang",
           "RED-BLUE - TANG DC/DC HAI CHIEU 50 kW (clean-room)\n\nBus DC chung 880 V  <->  pack 50-800 V, +-150 A. Hai bo ha ap/tang ap 440 V xep chong, diem giua rieng M, 16 kHz, hai nua lech pha 180 do.\n\n"
           "Trang 1: Cong suat (bus, KB/KBP, 2 mo-dun nua cau, tu film, cuon cam, phia pack)\nTrang 2: Driver cong (2 bo GD, 4 kenh)\nTrang 3: Do ap cach ly 6 kenh (bo SD)\nTrang 4: Giac noi giua cac bo; bo dieu khien C cua AC/DC dung lai\n\n"
           "CANH BAO: mach cao ap. Day la ban thiet ke de ky su dien tu cong suat duyet, mo phong lai va thu tren phan cung truoc khi che tao.\n"
           "Khong sao chep mach/layout/ma linh kien cua hang khac; ky hieu va gia tri do Red-Blue tu ve va tu tinh.")
write_symlib(OUT)
with open(OUT + "/bom-day-du.csv", "w", newline="", encoding="utf-8-sig") as fcsv:
    wr = csv.writer(fcsv); wr.writerow(["Ref", "Gia tri", "Cap linh kien", "Ghi chu", "Trang", "Bo", "Nhom", "Stt"])
    for row in prj.bom: wr.writerow(row)
print("OK", len(prj.bom), "linh kien")
