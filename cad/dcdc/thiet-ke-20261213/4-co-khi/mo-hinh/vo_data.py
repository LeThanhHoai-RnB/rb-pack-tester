"""vo_data.py - du lieu bo tri co khi MO-DUN DC->DC 50 kW / +-150 A (mm). Dung chung cho gen_step.py (FreeCAD), gen_banve.py, lam-mat, ban-ve, dau-noi.
Goc toa do: goc truoc - trai - day cua vo.  x = ngang, y = sau (mat truoc -> mat sau), z = cao.
Moi khoi: (so, ten, nhom, x, y, z, dx, dy, dz, kg) - HOP BAO GIU CHO. Thiet ke moi cua Red-Blue.
BAN 3 (13/12/2026): theo 1-phan-cung/giao-cho-co-khi.md BAN 2 (phuong an B, +-150 A, da co layout 4 bo):
 - 2 mo-dun ban dan dat song song, cach tam 90 mm; truc dai mo-dun doc theo chieu gio (y).
 - bo PD 362 x 146 bat len cuc DC cua 2 mo-dun va vuon 362 mm ve PHIA TRUOC (truc X cua layout = -y cua vo, goc o tam mo-dun QU).
 - vi vay tan nhiet lui ve giua vo (y 380..550), 2 cuon cam dat CANH NHAU sau tan nhiet.
'layout' = so tu file layout cua phien phan cung; 'ds' = ho doc tu datasheet (chua doi chieu); 'uoc' = uoc cua ho; 'gd' = GIA DINH cua phien co khi."""
# ----- THAM SO
W, D, H, T = 440.0, 840.0, 355.0, 1.5          # vo: rong x sau x cao = CUNG BAO NGOAI voi mo-dun AC->DC (8U = 355,6), ton 1,5
NMOD = 2                                       # mo-dun ban dan nua cau 152 x 62,5 x 17 (ds)
MW, MD, MH = 152.0, 62.5, 17.0                 # MW doc theo y, MD theo x
MOD_PITCH = 90.0                               # cach tam 2 mo-dun (layout)
NL = 2                                         # cuon cam LA, LB
PW, PH = 146.0, 362.0                          # bo PD: 146 theo x, 362 theo y (layout)
LX, LY, LZ, L_KG = 150.0, 200.0, 180.0, 12.0   # cuon cam 230 uH / 150 A: uoc 200 x 150 x 180, 10-14 kg (chua thiet ke tu)
HSW, HSL, HS_BASE, HS_FIN = 380.0, 170.0, 15.0, 90.0   # tan nhiet: DUNG CHUNG chi tiet GC-07 cua AC->DC (anh Hoai chon 13/12/2026)
ZR = 129.0                                     # mat tren noc kenh gio, nua truoc (kenh cao 120)
ZR2 = 192.0                                    # mat tren noc kenh gio, nua sau (kenh nang bac de chua cuon cam cao 180)
ZL = ZR + 2.0                                  # mat san tang khi cu nua truoc (noc kenh truoc + 2 mm tam cach dien)
ZK = ZR2 + 2.0                                 # mat san tang khi cu nua sau
ZB = 143.0                                     # mat duoi bo PD (mat tan nhiet 125 + mo-dun 17 + 1)
ZC = 270.0                                     # san tang dieu khien (nua truoc)
ZS = 300.0                                     # san sau do bo do ap SD
ZJ = 270.0                                     # day cac coc luc o mat sau
Y_HS = 380.0                                   # mep truoc tan nhiet
Y_MOD = Y_HS + HSL / 2                         # duong tam mo-dun (y)
MODX = [W / 2 - MOD_PITCH / 2, W / 2 + MOD_PITCH / 2]   # tam mo-dun QU, QL (x)
X0, Y0 = MODX[0] - 35.0, Y_MOD - 57.5 - PH     # goc truoc-trai bo PD (layout: mep bo cach tam mo-dun 57,5; phu Y +35..-111)
Y_BAC = 558.0                                  # vi tri bac noc kenh (sau tan nhiet)
Y_KC = 630.0                                   # mep truoc tam do cau chi (tang khi cu sau)

B = []
def add(no, ten, nhom, x, y, z, dx, dy, dz, kg=0.0): B.append((no, ten, nhom, x, y, z, dx, dy, dz, kg))
# ===== TANG 1: KENH GIO KIN: luoi loc -> 3 quat 120 -> ong rong 340 mm -> canh nhom -> bac nang -> 2 cuon cam canh nhau (kenh cao 187) -> cua sau
for i in range(3):
    add(1, "Quat 120x120x38 (3 cai)", "gio", 40 + 120 * i, T, 5, 120, 38, 120, 0.35)
    add(2, "Luoi loc tho + khung quat 120 (thao tu mat truoc)", "gio", 40 + 120 * i, -8, 5, 120, 8, 120, 0.1)
add(3, "Tan nhiet nhom %dx%d: de %d + canh %d (cung chi tiet voi AC->DC)" % (HSW, HSL, HS_BASE, HS_FIN), "nhiet", (W - HSW) / 2, Y_HS, 20, HSW, HSL, HS_BASE + HS_FIN, 9.1)
for cx in MODX: add(4, "Mo-dun ban dan nua cau %gx%gx%g (%d cai, cach tam %g) - ds" % (MW, MD, MH, NMOD, MOD_PITCH), "luc", cx - MD / 2, Y_MOD - MW / 2, 125, MD, MW, MH, 0.345)
for i in range(NL): add(5, "Cuon cam %d cai canh nhau trong kenh gio (uoc %dx%dx%d, %g kg)" % (NL, LX, LY, LZ, L_KG), "tu", 46 + 190 * i, 575, 5, LX, LY, LZ, L_KG)
NOC = "Noc kenh gio: thep 2 mm, dan gioang (nua truoc z %d, bac dung, nua sau z %d)" % (ZR, ZR2)
add(6, NOC, "vo", 4, 40, ZR - 2, 432, Y_HS - 40, 2, 2.3)
for x in (4, 410): add(6, NOC, "vo", x, Y_HS, ZR - 2, 26, HSL, 2, 0.1)
add(6, NOC, "vo", 4, Y_HS + HSL, ZR - 2, 432, Y_BAC - 2 - (Y_HS + HSL), 2, 0.05)
add(6, NOC, "vo", 4, Y_BAC - 2, ZR - 2, 432, 2, ZR2 - ZR + 2, 0.45)
add(6, NOC, "vo", 4, Y_BAC, ZR2 - 2, 432, D - 2 - Y_BAC, 2, 1.9)
for x in (4, 410): add(7, "Tam dan gio bit khe ben tan nhiet", "vo", x, Y_HS - 4, 5, 26, 2, 120, 0.05)
for (gx, gy) in ((140, 565), (258, 565), (140, 593), (258, 593)): add(8, "Oc siet cap kin M32 qua noc kenh (4 cai: day cuon cam)", "vo", gx, gy, ZR2, 34, 24, 30, 0.04)
# ===== TANG 2, NUA TRUOC (tren noc kenh truoc): bo PD o giua, khi cu phia bus ben trai, dien tro + cam bien dong pack ben phai
add(10, "Bo PD %dx%d (10 tu film + thanh cai), mep sau bat len 4 cuc DC cua 2 mo-dun - layout" % (PW, PH), "luc", X0, Y0, ZB, PW, PH, 2.4, 0.5)
for cx in MODX: add(11, "Bo driver 100x74 (up tren mo-dun, cao linh kien 14,2) - layout", "dk", cx - 33.2, Y_MOD - 50, 146, 74, 100, 17, 0.1)
for r in range(3):
    for c in range(2): add(13, "Tu film dau vao 60x57,5 cao 45 (6 cai) - ds", "luc", X0 + 8 + 70 * c, Y0 + 128.5 + 62 * r, ZB + 2.4, 60, 57.5, 45, 0.2)
for r in range(2):
    for c in range(2): add(14, "Tu film dau ra 60x57,5 cao 45 (4 cai) - ds", "luc", X0 + 8 + 70 * c, Y0 + 4.5 + 62 * r, ZB + 2.4, 60, 57.5, 45, 0.2)
add(15, "Tam cach dien 2 mm phu noc kenh truoc (duoi bo PD va khi cu)", "cachdien", 30, 42, ZR, 380, Y_HS - 44, 2, 0.35)
for x in (100, 262):
    add(16, "Quat 80x80x38 cho khoang dien tu (2 cai, co tam loc)", "gio", x, T, 150, 80, 38, 80, 0.15)
    add(17, "Tam loc G3 + khung cho quat nho (2 x 80, 1 x 60)", "gio", x, -10, 150, 80, 10, 80, 0.03)
# Linh kien mang dien cach vach ben >= 30 mm (soat cheo M-2 cua phien he thong: co so 976-1000 V so voi vo). CHUA tra tieu chuan.
add(32, "Contactor bus KB: TE ECK100B (ds, ho so AC->DC)", "luc", 40, 240, ZL, 55.1, 39.5, 57.8, 0.18)
add(32, "Contactor nap mem KBP: TE ECK100B (ds, ho so AC->DC)", "luc", 40, 290, ZL, 55.1, 39.5, 57.8, 0.18)
add(34, "Dien tro nap mem bus 100 Ohm - gd 60x165x30", "nhiet", 330, 48, ZL, 60, 165, 30, 0.45)
# Dien tro xa 5,6 kOhm co 300 W (phien he thong, 04-soat-cheo muc 2.10): toi 170 W lien tuc khi contactor bus dinh -> bat duoi noc kenh gio, nam TRONG luong gio.
add(37, "Dien tro xa 5,6 kOhm co 300 W vo nhom, bat duoi noc kenh gio truoc (chua co ma - gd 70x220x45)", "nhiet", 330, 60, ZR - 2 - 45, 70, 220, 45, 0.9)
add(35, "Ro-le xa cao ap THUONG DONG (chua co ma, chua co kich thuoc - gd 55x40x58)", "luc", 330, 225, ZL, 55, 40, 58, 0.18)
add(43, "10 de cau chi day do 1 A 10x85 gan ray (gd ca cum 80x180x60)", "luc", 40, 48, ZL, 80, 180, 60, 0.6)
# ===== TANG 3 (nua truoc): DIEU KHIEN, tren san thep ZC
add(20, "San khoang dieu khien: thep 1,5 mm o cao do %d" % ZC, "vo", 4, 30, ZC, 432, 300, 1.5, 1.5)
add(21, "Bo dieu khien C 220x160 (nam ngang tren tru 12 mm)", "dk", 15, 60, ZC + 14, 220, 160, 30, 0.45)
add(22, "Cau dau dieu khien XT1", "dk", 250, 200, ZC + 2, 170, 80, 60, 0.6)
add(23, "Giac mat truoc: CAN x2, 24 V vao, E-STOP, DIP dia chi, den trang thai, DEN BAO CON DIEN AP (lay thang tu tu vao)", "dk", 310, -12, ZC + 10, 110, 12, 55, 0.3)
add(24, "Quat 60x60x25 cho tang dieu khien (1 cai, co tam loc)", "gio", 242, T, ZC + 10, 60, 25, 60, 0.05)
add(17, "Tam loc G3 + khung cho quat nho (2 x 80, 1 x 60)", "gio", 242, -10, ZC + 10, 60, 10, 60, 0.02)
add(36, "Nguon +-15 V cho cam bien dong pack, co ray DIN (chua co ma - gd 40x90x60)", "dk", 250, 60, ZC + 2, 40, 90, 60, 0.3)
# ===== NUA SAU, TANG KHI CU (tren noc kenh nang, z = ZK): Hall | cau chi | contactor pack
add(30, "Tam do 4 cau chi: GPO-3 6 mm", "cachdien", 32, Y_KC, ZK, 262, 162, 6, 0.5)
for i in range(4): add(31, "Cau chi DC: FB+ FB- phia bus (100 A, chua co ma) va FP+ FP- phia pack (250 A, dai 129, lo cach 106 - ds mot phan); hop bao gd 40x150x40", "luc", 38 + 70 * i, Y_KC + 6, ZK + 6, 40, 150, 40, 0.3)
for i in range(2): add(32, "Contactor pack KP+ KP-: TE ECK250B - kich thuoc CHUA CO, gd 90x70x100", "luc", 310, Y_KC + 80 * i, ZK, 90, 70, 100, 0.4)
for x in (68, 298): add(33, "Cam bien Hall LEM LA 205-S (2 cai: dong cuon cam LA, LB)", "luc", x, 562, ZK, 66, 56.5, 56.3, 0.11)
add(33, "Cam bien dong pack LEM IN 200-S 93x49,5x78,8 dat dung, lo xuyen 28,2 (phien phan cung doc datasheet); vo kim loai noi dat, day ve cach >= 30 mm", "luc", 300, 300, ZL, 93, 49.5, 78.8, 0.295)
# ===== NUA SAU, TANG TREN: san nho do bo do ap SD; coc luc o mat sau
add(40, "San sau: thep 2 mm o cao do %d, do bo do ap SD" % ZS, "vo", 160, 684, ZS, 240, 118, 2, 0.45)
add(41, "Bo do ap cach ly SD 230x104 (nam ngang, tru nhua) - layout", "dk", 165, 690, ZS + 14, 230, 104, 14, 0.3)
add(42, "Tam lot cach dien duoi bo SD: FR-4 / polycarbonate 1 mm", "cachdien", 161, 686, ZS + 2, 238, 114, 1, 0.03)
add(50, "Coc bus DC+ DC- (M8) - mat sau", "luc", 20, D - 30, ZJ, 110, 28, 65, 0.5)
add(51, "Coc pack+ pack- (M10) - mat sau", "luc", 310, D - 30, ZJ, 110, 28, 65, 0.6)
add(52, "Coc noi dat PE M8 (mat sau)", "vo", 205, D - 14, ZJ + 10, 30, 12, 30, 0.1)
VENT = (10.0, 8.0, 420.0, 175.0)               # cua thoat kenh gio o mat sau: x, z, rong, cao (duc lo)
VENT2 = [(20.0, 200.0, 400.0, 60.0)]           # cua thoat khoang dien tu o mat sau (luoi min)
KHAC_KG = dict(vo_thep=24.0, day_thanh_cai=6.0, oc_vit_gia_do=3.5)   # vo: bang vo AC->DC (cung bao ngoai)
MAU = dict(gio=(0.35, 0.6, 0.9), nhiet=(0.75, 0.75, 0.78), luc=(0.95, 0.65, 0.3), dk=(0.3, 0.55, 0.35), tu=(0.7, 0.45, 0.2), cachdien=(0.95, 0.95, 0.6), vo=(0.6, 0.6, 0.62))
TEN = "RB DC/DC 50 kW ±150 A - MÔ-ĐUN (8U)"; FILE = "rb-dcdc-50kw-vo"
def khoi_luong():
    seen = {}
    for no, ten, nhom, x, y, z, dx, dy, dz, kg in B: seen.setdefault((no, ten), [0, 0.0]); seen[(no, ten)][0] += 1; seen[(no, ten)][1] += kg
    rows = [(no, ten, n, m) for (no, ten), (n, m) in sorted(seen.items())]
    rows += [(90, "Vo thep (day + 4 vach 1,5; nap 1,2) - uoc", 1, KHAC_KG["vo_thep"]), (91, "Day dan, thanh cai - uoc", 1, KHAC_KG["day_thanh_cai"]), (92, "Oc vit, gia do, tru cach dien - uoc", 1, KHAC_KG["oc_vit_gia_do"])]
    return rows, sum(r[3] for r in rows)
