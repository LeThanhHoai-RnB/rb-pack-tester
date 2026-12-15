"""gen_dau_noi.py - danh sach cap / thanh cai / dau cot va so do dau noi luc cho tang DC->DC va ca tu (PA-1).
Chay bang Python cua KiCad (co PIL): python gen_dau_noi.py     Ra: danh-sach-cap.csv, danh-sach-dau-cot.csv, tong-hop-day.csv, bang-cap.md, so-do-dau-noi-luc.png, kiem-tra-dau-noi.txt
CHUA co schematic cua phien phan cung nen KHONG kiem cheo duoc voi netlist; chi tu kiem tinh nhat quan (moi dau cap co thiet bi, khong trung ma).
Chieu dai uoc tu mo hinh khoi (quang duong vuong goc giua tam hai khoi + 150 mm du), sai so +-30 %."""
import os, sys, csv
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(here, "..", "mo-hinh"))
import vo_data as m, tu_data as t
from PIL import Image, ImageDraw, ImageFont
# ---- loai day
LOAI = {
 "L50":  ("Cap mem 50 mm2, 1,5 kV DC, 90 C (pack 150 A trong mo-dun, cuon cam)", 50),
 "L70":  ("Cap mem 70 mm2, 1,5 kV DC, 90 C (pack 150 A tu mo-dun ra coc XP)", 70),
 "L16":  ("Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh)", 16),
 "L2.5": ("Day 2,5 mm2, 1,5 kV DC, cach dien kep (nhanh nap mem, xa)", 2.5),
 "HV05": ("Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap)", 0.5),
 "PE16": ("Day PE vang-xanh 16 mm2", 16), "PE4": ("Day PE vang-xanh 4 mm2", 4), "PE35": ("Day PE vang-xanh 35 mm2", 35),
 "AC35": ("Cap 3 x 35 mm2 + PE 16, 0,6/1 kV (thu cap bien ap -> AC->DC)", 35),
 "TC25": ("Thanh dong 25 x 4 mm ma thiec, boc co nhiet >= 2 kV (cau chi - contactor pack - coc J2)", 100),
 "TC30": ("Thanh dong 30 x 5 mm ma thiec, boc co nhiet >= 2 kV (bus chung)", 150),
 "S6P":  ("Cap 6 doi xoan co boc (PWM + nguon driver)", 0), "S8P": ("Cap 8 doi xoan co boc (do ap S -> C)", 0),
 "S3":   ("Cap 3 loi co boc (Hall)", 0), "S2":   ("Doi xoan co boc 0,25 mm2 (NTC, quat)", 0),
 "K075": ("Doi xoan 0,75 mm2 (cuon hut / tiep diem phu)", 0.75), "P1.5": ("2 x 1,5 mm2 (24 V)", 1.5),
 "CAN":  ("Cap CAN 120 Ohm, 1 doi xoan + GND, co boc", 0), "ES":   ("Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh)", 0.75),
}
blk = lambda no, i=0: [b for b in m.B if b[0] == no][i]
ctr = lambda b: (b[3] + b[6] / 2, b[4] + b[7] / 2, b[5] + b[8] / 2)
POS = {"J1": ctr(blk(50)), "J2": ctr(blk(51)), "PE": ctr(blk(52)), "FB+": ctr(blk(31, 0)), "FB-": ctr(blk(31, 1)), "FP+": ctr(blk(31, 2)), "FP-": ctr(blk(31, 3)),
       "KB": ctr(blk(32, 0)), "KBP": ctr(blk(32, 1)), "KP+": ctr(blk(32, 2)), "KP-": ctr(blk(32, 3)), "U1": ctr(blk(33, 0)), "U2": ctr(blk(33, 1)), "U3": ctr(blk(33, 2)),
       "Rnm": ctr(blk(34, 0)), "Rxa": ctr(blk(34, 1)), "Kxa": ctr(blk(35)), "P": (m.X0 + m.PW / 2, m.Y0 + m.PH, m.ZB), "LA": ctr(blk(5, 0)), "LB": ctr(blk(5, m.NL - 1)),
       "S": ctr(blk(41)), "C": ctr(blk(21)), "XT1": ctr(blk(22)), "GA": ctr(blk(11, 0)), "GB": ctr(blk(11, m.NMOD - 1)), "FS": ctr(blk(43)), "MT": ctr(blk(23)), "QUAT": ctr(blk(1, 1)), "NTC": ctr(blk(3)), "VO": (m.W / 2, m.D / 2, 0)}
def dai(a, b):
    pa, pb = POS[a.split(".")[0]], POS[b.split(".")[0]]; return int(round((sum(abs(pa[i] - pb[i]) for i in range(3)) + 150) / 10.0) * 10)
# ---- cap TRONG MOT MO-DUN DC->DC: (ma, tu, toi, loai, so loi, mang, ghi chu)
M = [
 ("W101", "J1.DC+", "FB+.1", "L16", 1, "BUS_P_IN", "coc M8 -> cau chi"), ("W102", "FB+.2", "KB.1", "L16", 1, "BUS_P_F", "dau KB: coc M5, 2 day (W102 + W106)"),
 ("W103", "KB.2", "P.X1", "L16", 1, "DCP", "2 day o coc KB.2 (W103 + W108)"), ("W104", "J1.DC-", "FB-.1", "L16", 1, "BUS_N_IN", ""), ("W105", "FB-.2", "P.X2", "L16", 1, "DCN", ""),
 ("W106", "KB.1", "KBP.1", "L2.5", 1, "BUS_P_F", "nhanh nap mem, doan truoc dien tro: ngan, cach dien kep"), ("W107", "KBP.2", "Rnm.1", "L2.5", 1, "PRE_1", ""), ("W108", "Rnm.2", "KB.2", "L2.5", 1, "DCP", ""),
 ("W111", "P.X3", "LA.1", "L50", 1, "SW_A", "mang xung PWM: ngan, xa day tin hieu; luon qua Hall U1; qua oc siet M32"), ("W112", "LA.2", "P.X5", "L50", 1, "OUT_A_L", "qua oc siet M32"),
 ("W113", "P.X4", "LB.1", "L50", 1, "SW_B", "nhu W111, qua Hall U2"), ("W114", "LB.2", "P.X6", "L50", 1, "OUT_B_L", ""),
 ("W121", "P.X7", "FP+.1", "L50", 1, "OUT_P", "luon qua Hall U3 (dong pack)"), ("TC1", "FP+.2", "KP+.1", "TC25", 1, "OUT_P_F", "thanh dong; kich thuoc coc contactor 250 A chua co"),
 ("TC2", "KP+.2", "J2.PACK+", "TC25", 1, "PACK_P", "dau J2: lo M10"), ("W124", "P.X8", "FP-.1", "L50", 1, "OUT_N", ""), ("TC3", "FP-.2", "KP-.1", "TC25", 1, "OUT_N_F", ""), ("TC4", "KP-.2", "J2.PACK-", "TC25", 1, "PACK_N", ""),
 ("W131", "P.X9", "Rxa.1", "L2.5", 1, "DIS_1", "nhanh xa tu (D-13): mach do phien phan cung chot"), ("W132", "Rxa.2", "Kxa.1", "L2.5", 1, "DIS_2", ""), ("W133", "Kxa.2", "P.X10", "L2.5", 1, "DIS_3", ""),
 ("W141", "J1.DC+", "FS.1", "HV05", 1, "S_BUS_P", "ap bus truoc KB (VBusIn); doan truoc cau chi ngan, di rieng"), ("W142", "J1.DC-", "FS.2", "HV05", 1, "S_BUS_N", ""),
 ("W143", "J2.PACK+", "FS.3", "HV05", 1, "S_PACK_P", "ap tai coc pack, do duoc khi KP mo (D-05)"), ("W144", "J2.PACK-", "FS.4", "HV05", 1, "S_PACK_N", ""),
 ("W145", "FS.1-4", "S.X1", "HV05", 4, "S_*", "sau cau chi 1 A"), ("W146", "P.X11", "S.X2", "HV05", 4, "DCP, M, DCN, OUT", "ap tu vao / diem giua / tu ra (VOut)"),
 ("W151", "PE", "VO.tan nhiet, 2 san, nap", "PE4", 4, "PE", "moi tam kim loai mot day rieng ve coc PE"),
 ("W201", "C.X31", "GA.X1", "S6P", 12, "PWM_A", "noi 1-1"), ("W202", "C.X32", "GB.X1", "S6P", 12, "PWM_B", ""), ("W203", "S.X3", "C.X30", "S8P", 16, "VSENSE", "moi tin hieu vi sai mot doi"),
 ("W204", "U1", "C.X34", "S3", 3, "I_LA", ""), ("W205", "U2", "C.X35", "S3", 3, "I_LB", ""), ("W206", "U3", "C.X36", "S3", 3, "I_PACK", ""), ("W207", "NTC", "C.X33", "S2", 4, "NTC1, NTC2", "2 NTC tren de tan nhiet"),
 ("W208", "C.X37/X38", "XT1", "K075", 12, "+24V_SAFE, cuon, tiep diem phu", "nhu cach lam cua AC->DC"),
 ("W209", "KB", "XT1", "K075", 4, "KB_COIL, KB_AUX", "day lien cua contactor dai 300 mm, noi dai ve XT1"), ("W210", "KBP", "XT1", "K075", 4, "KBP_COIL, KBP_AUX", ""),
 ("W211", "KP+", "XT1", "K075", 4, "KPP_COIL, KPP_AUX", ""), ("W212", "KP-", "XT1", "K075", 4, "KPN_COIL, KPN_AUX", ""), ("W213", "Kxa", "XT1", "K075", 2, "DIS_COIL", ""),
 ("W214", "MT", "C.X20", "CAN", 6, "CAN_H/L/GND x 2", "2 giac CAN (vao, ra) noi thang tren bo; tro 120 Ohm bat bang cau nhay"), ("W215", "MT", "XT1", "P1.5", 2, "+24V, 0V", "24 V tu ngan dieu khien cua tu"),
 ("W216", "MT", "XT1", "ES", 4, "ESTOP_A, ESTOP_B", "2 kenh; cat nguon +24V_SAFE cua cuon hut va khoa xung"), ("W217", "XT1", "QUAT", "P1.5", 2, "+24V_FAN", "6 quat, qua cau chi 8 A"), ("W218", "C.J8", "QUAT", "S2", 4, "FAN_PWM, FAN_TACH", ""),
 ("W219", "VO.cong tac nap mo-dun", "XT1", "K075", 4, "ESTOP_A, ESTOP_B", "cong tac nap 2 tiep diem, mac noi tiep trong vong dung khan cua mo-dun"),
 ("W220", "P.X12", "MT.den bao dien ap", "HV05", 2, "DCP, DCN", "den bao con dien ap o mat truoc: sang truc tiep tu tu vao, khong qua vi dieu khien (F-24); mach den do phien phan cung chot"),
]
# ---- cap CAP TU (PA-1). n = 1..4
T = []
for n in range(1, 5):
    T += [("C10%d" % n, "Bien ap thu cap %d" % n, "AC->DC %d J1" % n, "AC35", 4, "L1 L2 L3 PE", 3000 + 300 * n, "mang kim loai noi dat; <= 3 m theo de xuat cua ho so AC->DC"),
          ("C20%d" % n, "AC->DC %d J2" % n, "Thanh cai DC+ / DC- Tu 1", "L16", 2, "DC+ DC-", 900, "duoc bao ve boi cau chi F5/F6 trong mo-dun AC->DC"),
          ("C21%d" % n, "Thanh cai DC+ / DC- Tu 2", "DC->DC %d J1" % n, "L16", 2, "DC+ DC-", 900, "2 cap song song, tam-tam 30-40 mm bang kep cap cach dien, <= 1 m, moi cap 2 lop cach dien, dau cot co chup (phan xu cua phien he thong, cho phan cung xac nhan dai 0,5-1 uH)"),
          ("C30%d" % n, "DC->DC %d J2" % n, "Ngan ra pack XP%d+ / XP%d-" % (n, n), "L70", 2, "PACK%d+ PACK%d-" % (n, n), 1200 + 320 * n, "di mang rieng ben phai Tu 2, tach day dieu khien"),
          ("C40%d" % n, "AC->DC %d PE" % n, "Thanh PE Tu 1", "PE16", 1, "PE", 1200, ""), ("C41%d" % n, "DC->DC %d PE" % n, "Thanh PE Tu 2", "PE16", 1, "PE", 1200, ""),
          ("C50%d" % n, "Ngan dieu khien 24 V (cau chi rieng 6 A)", "DC->DC %d giac 24 V" % n, "P1.5", 2, "+24V 0V", 1500, "AC->DC co nguon phu rieng trong mo-dun"),
          ("C51%d" % n, "Ro-le an toan E-STOP ngo ra %d" % n, "AC->DC %d giac E-STOP" % n, "ES", 4, "ESTOP_A ESTOP_B", 2500, "hinh sao: moi mo-dun mot cap"),
          ("C52%d" % n, "Ro-le an toan E-STOP ngo ra %d" % (n + 4), "DC->DC %d giac E-STOP" % n, "ES", 4, "ESTOP_A ESTOP_B", 1500, "")]
T += [("TCB1", "Thanh cai dung DC+ Tu 1", "(4 nhanh AC->DC)", "TC30", 1, "DC+", 1600, "2 thanh dung + 2 thanh ngang: GC-D06"), ("TCB2", "Thanh cai dung DC- Tu 1", "", "TC30", 1, "DC-", 1600, ""),
      ("TCB3", "Thanh cai dung DC+ Tu 2", "(4 nhanh DC->DC)", "TC30", 1, "DC+", 1600, ""), ("TCB4", "Thanh cai dung DC- Tu 2", "", "TC30", 1, "DC-", 1600, ""),
      ("TCB5", "Thanh ngang DC+", "noi TCB1 - TCB3", "TC30", 1, "DC+", int(t.XB["p2"] + 30 - t.XB["p1"]), "ganh ca 240 A"), ("TCB6", "Thanh ngang DC-", "noi TCB2 - TCB4", "TC30", 1, "DC-", int(t.XB["n2"] + 30 - t.XB["n1"]), ""),
      ("C420", "Thanh PE Tu 1", "Thanh PE Tu 2", "PE35", 1, "PE", 900, ""), ("C421", "Thanh PE Tu 1", "PE khoang bien ap / PE nha may", "PE35", 1, "PE", 2500, "tiet dien day PE tong lay theo cap nguon tong - CHUA tinh"),
      ("C422", "Thanh PE Tu 2", "Coc dang the do ga / vo pack (4 coc M8)", "PE16", 4, "PE", 1500, "noi dang the vo pack va do ga (F-18)"),
      ("C600", "Bo dieu khien tram CAN", "AC->DC 1 CAN vao", "CAN", 3, "CAN", 2500, "duong truc noi tiep 8 mo-dun, 120 Ohm o hai dau"),
      ("C601", "AC->DC 1..4 CAN ra", "mo-dun ke tiep CAN vao (7 doan)", "CAN", 3, "CAN", 7 * 700, "nhanh re <= 0,3 m; di mang mat truoc"),
      ("C700", "Thanh cai DC+ / DC- (2 cau chi 1000 V dat SAT thanh cai)", "Board giam sat cach dien RB (ngan ra pack)", "HV05", 2, "IMD_P IMD_N", 2000, "board do RB tu thiet ke (0-he-thong/imd/), moi o buoc nguyen ly, chua co kich thuoc"),
      ("C701", "Board giam sat cach dien RB", "Thanh PE Tu 2 (2 diem bat rieng)", "PE4", 2, "IMD_PE1 IMD_PE2", 800, "hai day noi vo DI RIENG, bat hai diem khac nhau"),
      ("C702", "Ngan dieu khien 24 V", "Board giam sat cach dien RB", "P1.5", 2, "+24V 0V", 1800, ""),
      ("C703", "Duong truc CAN", "Board giam sat cach dien RB", "CAN", 3, "CAN", 1800, "them mot nut tren duong truc"),
      ("C704", "Board giam sat cach dien RB (2 cap tiep diem bao)", "Ro-le an toan E-STOP", "ES", 4, "IMD_WARN IMD_TRIP", 1800, ""),
      ("C530", "Nut dung khan mat truoc Tu 1", "Ro-le an toan E-STOP", "ES", 4, "ESTOP_A ESTOP_B", 2500, "2 kenh; cac phan tu mac noi tiep tung kenh"),
      ("C531", "Nut dung khan mat truoc Tu 2", "Ro-le an toan E-STOP", "ES", 4, "ESTOP_A ESTOP_B", 1500, ""),
      ("C532", "Cong tac cua truoc + cua sau Tu 1 (2 cai)", "Ro-le an toan E-STOP", "ES", 4, "ESTOP_A ESTOP_B", 2 * 3000, "moi cua mot cong tac 2 tiep diem"),
      ("C533", "Cong tac cua truoc + cua sau Tu 2 (2 cai)", "Ro-le an toan E-STOP", "ES", 4, "ESTOP_A ESTOP_B", 2 * 2500, ""),
      ("C534", "Cong tac cua khoang bien ap", "Ro-le an toan E-STOP", "ES", 4, "ESTOP_A ESTOP_B", 4000, ""),
      ("C535", "Cong tac nap che coc pack (ngan ra pack)", "Ro-le an toan E-STOP", "ES", 4, "ESTOP_A ESTOP_B", 2000, "F-23: chi bao nap da dong"),
      ("C536", "Nut dung khan / tin hieu tu ban thao tac ngoai tu (neu co)", "Ro-le an toan E-STOP", "ES", 4, "ESTOP_A ESTOP_B", 5000, "cho san dau vao; vi tri ban thao tac chua biet"),
      ("C710", "Coc pack XP1..XP4 (moi cap coc)", "4 den bao con dien ap tren mat truoc ngan ra pack", "HV05", 2, "PACKn+ PACKn-", 4 * 500, "den sang truc tiep tu dien ap, khong qua vi dieu khien (F-24); loai den va cau chi chua chon")]
# ---- dau cot / dau noi
COT = [("Dau cot ep 50 mm2 lo M8", "W111-W114, W121, W124 dau bo luc / cuon cam", 8), ("Dau cot ep 70 mm2 lo M10", "C30x hai dau (J2 va coc pack XP); cap pack ngoai tu", 16 + 8),
       ("Dau cot ep 16 mm2 lo M8", "W101, W104 dau J1; W103, W105 dau bo luc; C20x, C21x; C40x, C41x", 4 + 16 + 16 + 8), ("Dau cot ep 16 mm2 lo M5", "W102, W103 dau contactor KB (coc M5)", 2),
       ("Dau cot ep 16 mm2 lo M10 (cau chi)", "W101/W102/W104/W105 dau cau chi - lo theo de cau chi that", 4), ("Dau cot ep 50 mm2 lo theo cau chi pack", "W121, W124 dau cau chi pack", 2),
       ("Dau cot vong 2,5 mm2 M5", "W106-W108, W131-W133", 12), ("Dau cot vong 4 mm2 M5 / M8", "W151", 8), ("Ong nhan co nhiet in ma cap", "2 cai moi cap", 0),
       ("Oc siet cap M32 IP54", "4 cai / mo-dun (qua noc kenh gio)", 4), ("Kep cap cach dien giu 2 cap 16 mm2 cach tam 30-40 mm", "C21x: 3 kep / nhanh (uoc)", 12), ("Chup dau cot 16 mm2", "C20x, C21x hai dau", 32),
       ("Giac tin hieu co khoa theo bo C / G / S", "theo schematic cua phien phan cung - CHUA co", 0)]
# ---- xuat
loi = []; seen = set()
def them(ma):
    if ma in seen: loi.append("TRUNG MA " + ma)
    seen.add(ma)
rowsM = []
for ma, a, b, lo, n, net, ghi in M:
    them(ma)
    for e in (a, b):
        k = e.split(".")[0].split("/")[0]
        if k not in POS and k not in ("FS",): loi.append("%s: dau '%s' khong co khoi trong mo hinh" % (ma, e))
    if lo not in LOAI: loi.append("%s: loai day %s chua khai" % (ma, lo))
    try: L = dai(a, b)
    except KeyError: L = 400
    rowsM.append((ma, a, b, LOAI[lo][0], n, net, L, ghi))
rowsT = []
for ma, a, b, lo, n, net, L, ghi in T: them(ma); rowsT.append((ma, a, b, LOAI[lo][0], n, net, L, ghi))
with open(os.path.join(here, "danh-sach-cap.csv"), "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Pham vi", "Ma", "Tu", "Toi", "Loai day", "So loi", "Mang", "Dai uoc [mm]", "Ghi chu"])
    for r in rowsM: w.writerow(["Mo-dun DC->DC (x4)"] + list(r))
    for r in rowsT: w.writerow(["Tu"] + list(r))
with open(os.path.join(here, "danh-sach-dau-cot.csv"), "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Loai", "Dung o", "So luong / mo-dun hoac ca tu (uoc)"]); w.writerows(COT)
tong = {}
DON = ("L50", "L70", "L16", "L2.5", "HV05", "PE16", "PE4", "PE35", "TC25", "TC30")      # day don: nhan so loi; cap nhieu loi: dem 1 soi cap (K075: so doi)
def soi(lo, n): return n if lo in DON else (n // 2 if lo == "K075" else 1)
for ma, a_, b_, lo, n, net, ghi in M:
    try: L = dai(a_, b_)
    except KeyError: L = 400
    tong[lo] = tong.get(lo, 0) + 4 * soi(lo, n) * L
for ma, a_, b_, lo, n, net, L, ghi in T: tong[lo] = tong.get(lo, 0) + soi(lo, n) * L
with open(os.path.join(here, "tong-hop-day.csv"), "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Loai day", "Tong dai uoc [m] (4 mo-dun DC->DC + cap tu, da cong 30 % du)"])
    for lo in LOAI:
        if lo in tong: w.writerow([LOAI[lo][0], "%.1f" % (tong[lo] * 1.3 / 1000)])
with open(os.path.join(here, "bang-cap.md"), "w", encoding="utf-8") as f:
    f.write("# Bảng cáp (sinh tự động bằng `gen_dau_noi.py` — không sửa tay)\n\nBản nháp 13/12/2026. Chiều dài ước ±30 % từ mô hình khối. Chưa kiểm chéo với schematic (phiên phần cứng chưa có).\n\n## 1. Trong một mô-đun DC→DC (nhân 4)\n\n| Mã | Từ | Tới | Loại dây | Số lõi | Mạng | Dài ước (mm) | Ghi chú |\n|---|---|---|---|---|---|---|---|\n")
    for r in rowsM: f.write("| " + " | ".join(str(x) for x in r) + " |\n")
    f.write("\n## 2. Cấp tủ (PA-1)\n\n| Mã | Từ | Tới | Loại dây | Số lõi | Mạng | Dài ước (mm) | Ghi chú |\n|---|---|---|---|---|---|---|---|\n")
    for r in rowsT: f.write("| " + " | ".join(str(x) for x in r) + " |\n")
# moi thiet bi luc phai co it nhat 2 dau duoc noi
dem = {}
for ma, a, b, lo, n, net, ghi in M:
    for e in (a, b): dem[e] = dem.get(e, 0) + 1
for dev in ("FB+", "FB-", "FP+", "FP-", "KB", "KBP", "KP+", "KP-", "Rnm", "Rxa", "Kxa", "LA", "LB"):
    for p in ("1", "2"):
        if dev + "." + p not in dem: loi.append("Dau cuc %s.%s khong co cap" % (dev, p))
hai = sorted(e for e, c in dem.items() if c >= 2 and "." in e and e.split(".")[0] in ("KB", "J1", "J2"))
with open(os.path.join(here, "kiem-tra-dau-noi.txt"), "w", encoding="utf-8") as f:
    f.write("Tu kiem danh sach cap (KHONG phai kiem voi netlist - chua co schematic DC->DC)\n")
    f.write("Mo-dun: %d cap / thanh, %d loi. Tu: %d cap / thanh. Ma trung, dau khong co khoi, dau cuc luc bo trong: %d loi\n" % (len(M), sum(r[4] for r in M), len(T), len(loi)))
    for s in loi: f.write("LOI " + s + "\n")
    f.write("Dau cuc bat tu 2 day tro len: %s\n" % ", ".join("%s (%d)" % (e, dem[e]) for e in hai))
# ---- so do dau noi luc (so do khoi)
K = 2; CW, CH = 1900, 1120
im = Image.new("RGB", (CW * K, CH * K), "white"); dr = ImageDraw.Draw(im)
def font(s, b=False): return ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", int(s * K))
def box(x, y, w, h, s, fill="#f6e3c5", sz=10, b=True):
    dr.rectangle([x * K, y * K, (x + w) * K, (y + h) * K], fill=fill, outline="#222", width=K)
    for i, ln in enumerate(s.split("\n")):
        f = font(sz, b and i == 0); tw = dr.textlength(ln, font=f) / K; dr.text(((x + w / 2 - tw / 2) * K, (y + h / 2 - 7 * len(s.split("\n")) + 14 * i) * K), ln, fill="#111", font=f)
def ln(pts, col="#b03030", lw=2.5, lab=None, dy=-14):
    dr.line([(p[0] * K, p[1] * K) for p in pts], fill=col, width=int(lw * K))
    if lab: x = (pts[0][0] + pts[1][0]) / 2; f = font(8.5); tw = dr.textlength(lab, font=f) / K; dr.text(((x - tw / 2) * K, (pts[0][1] + dy) * K), lab, fill="#333", font=f)
def tx(x, y, s, sz=11, b=False, col="#111"): dr.text((x * K, y * K), s, fill=col, font=font(sz, b))
tx(20, 12, "RB — SƠ ĐỒ ĐẤU NỐI LỰC: bus DC chung → mô-đun DC→DC → cầu chì → contactor → cọc pack — bản nháp 13/12/2026, cần kỹ sư điện duyệt", 14, True)
tx(20, 44, "A. CẤP TỦ (PA-1) — một mạng nổi (IT), không cực nào nối đất; chỉ nối DC+ và DC−, không nối điểm giữa", 12, True)
box(20, 80, 150, 300, "Biến áp cách ly\n250 kVA\n4 thứ cấp\n(sơ cấp: áp-tô-mát,\nchống sét)", "#d9d9df")
for n in range(4):
    y = 80 + 78 * n
    box(260, y, 170, 62, "AC→DC %d (50 kW)\nJ1 lưới · J2 DC\ncầu chì F5/F6 80 A trong" % (n + 1), "#f2c38a", 9)
    ln([(170, y + 31), (260, y + 31)], "#444", 2.5, "C10%d 3×35+PE" % (n + 1)); ln([(430, y + 31), (560, y + 31)], lab="C20%d 2×16" % (n + 1))
    box(790, y, 190, 62, "DC→DC %d (50 kW, ±150 A)\nJ1 bus · J2 pack\ncầu chì + contactor trong" % (n + 1), "#9cc7ee", 9)
    ln([(600, y + 31), (790, y + 31)], lab="C21%d 2×16" % (n + 1)); ln([(980, y + 31), (1150, y + 31)], lab="C30%d 2×70" % (n + 1))
    box(1150, y + 6, 190, 50, "XP%d+ / XP%d− cọc M10\nsau nắp có khóa liên động" % (n + 1, n + 1), "#f4e58c", 9)
    ln([(1340, y + 31), (1500, y + 31)], "#b03030", 3.5, "cáp pack ngoài tủ 2×70"); box(1500, y + 6, 150, 50, "Pack %d\n(đồ gá, ngoài tủ)" % (n + 1), "#e8e8e8", 9)
box(560, 70, 40, 320, "T\nC\nB\n \n8\n8\n0\nV", "#e6a0a0", 10)
tx(520, 396, "Thanh cái bus DC chung 30×5 (TCB1–6), ~240 A", 9.5)
box(1150, 400, 190, 40, "Board giám sát cách điện RB\n(mới ở bước nguyên lý)", "#eeeeee", 9); box(1700, 80, 170, 120, "Thanh PE Tủ 1, Tủ 2\n→ PE nhà máy\n+ cọc đẳng thế\nvỏ pack / đồ gá", "#cfe8cf", 9)
tx(20, 470, "B. TRONG MỘT MÔ-ĐUN DC→DC (mã cáp W1xx, thanh đồng TC1–TC4) — phương án B, ±150 A (chốt 13/12/2026); hai cực pack đều qua cuộn cảm; mã linh kiện chưa duyệt", 12, True)
yP, yN = 630, 800
box(20, yP - 25, 90, 50, "J1 DC+\nM8"); box(20, yN - 25, 90, 50, "J1 DC−\nM8")
box(170, yP - 25, 90, 50, "FB+\ncầu chì"); box(170, yN - 25, 90, 50, "FB−\ncầu chì")
box(330, yP - 25, 100, 50, "KB\nECK100B"); box(330, yP - 105, 100, 44, "KBP + Rnm\nnạp mềm", "#f0d0d0", 9)
box(520, yP - 60, 250, yN - yP + 120, "BO LỰC\ntụ film vào · mô-đun bán dẫn\ntụ film ra\n \nX1 DC+   X2 DC−\nX3/X5 nhánh A   X4/X6 nhánh B\nX7 OUT+   X8 OUT−", "#f6e3c5", 9.5)
ln([(110, yP), (170, yP)], lab="W101 16"); ln([(260, yP), (330, yP)], lab="W102 16"); ln([(430, yP), (520, yP)], lab="W103 16")
ln([(110, yN), (170, yN)], lab="W104 16"); ln([(260, yN), (520, yN)], lab="W105 16")
ln([(300, yP), (300, yP - 83), (330, yP - 83)], lw=1.5); ln([(430, yP - 83), (470, yP - 83), (470, yP)], lw=1.5); tx(250, yP - 120, "W106–W108 2,5", 8.5)
box(560, 900, 80, 50, "LA\n(kênh gió)", "#dcb894", 9); box(660, 900, 80, 50, "LB\n(kênh gió)", "#dcb894", 9)
ln([(600, yN + 60), (600, 900)], lab=None); ln([(700, yN + 60), (700, 900)]); tx(760, 905, "W111–W114 50 mm² qua ốc siết M32\nvà qua Hall U1, U2", 9)
box(860, yP - 25, 80, 50, "Hall U3\n(dòng pack)", "#cfe8cf", 9); box(1000, yP - 25, 90, 50, "FP+\ncầu chì"); box(1160, yP - 25, 100, 50, "KP+\nloại 250 A"); box(1330, yP - 25, 100, 50, "J2 PACK+\nM10")
box(1000, yN - 25, 90, 50, "FP−\ncầu chì"); box(1160, yN - 25, 100, 50, "KP−\nloại 250 A"); box(1330, yN - 25, 100, 50, "J2 PACK−\nM10")
ln([(770, yP), (860, yP)], lab="W121 50"); ln([(940, yP), (1000, yP)]); ln([(1090, yP), (1160, yP)], "#a06000", 4, "TC1 25×4"); ln([(1260, yP), (1330, yP)], "#a06000", 4, "TC2 25×4")
ln([(770, yN), (1000, yN)], lab="W124 50"); ln([(1090, yN), (1160, yN)], "#a06000", 4, "TC3 25×4"); ln([(1260, yN), (1330, yN)], "#a06000", 4, "TC4 25×4")
box(1000, 880, 260, 50, "Nhánh xả: Rxả + rơ-le (W131–W133)\nmạch do phiên phần cứng chốt", "#f0d0d0", 9)
box(1500, yP - 60, 370, 300, "Bo đo áp S (qua cầu chì FS1–FS4, dây ≥ 3 kV):\n· áp bus trước KB (W141, W142)\n· áp tại cọc pack, có dấu (W143, W144)\n· áp tụ vào, điểm giữa, tụ ra (W146)\n \nVòng dừng khẩn (2 kênh, dây cứng):\ncắt +24V_SAFE của KB, KBP, KP+, KP−\nvà khóa xung — không qua phần mềm\n \nPE: cọc M8 mặt sau → thanh PE tủ 16 mm²", "#f4f4f4", 9.5, False)
tx(20, 1000, "Đỏ: cáp lực (số = mm²). Nâu: thanh đồng. Tiết diện chọn sơ bộ theo trí nhớ về bảng dòng cho phép, CHƯA tra IEC 60364-5-52 / IEC 61439-1. Cầu chì chưa kiểm khả năng cắt ở mạch có cuộn cảm.", 10.5)
tx(20, 1020, "Tiền nạp phía pack: không có điện trở (O-10: mô-đun tự khớp áp, hoặc pack tự tiền nạp). Phía bus: KBP + điện trở nạp mềm (O-11).", 10.5)
tx(20, 1040, "Dừng khẩn (C-10): gửi Stop rồi mở rơ-le ngay, không chờ dòng về 0. Contactor pack loại 250 A và cầu chì pack 250 A là mã đề xuất, chưa duyệt.", 10.5)
im.save(os.path.join(here, "so-do-dau-noi-luc.png"))
print("mo-dun %d cap, tu %d cap, loi %d" % (len(M), len(T), len(loi))); [print(s.encode("ascii", "replace").decode()) for s in loi]
