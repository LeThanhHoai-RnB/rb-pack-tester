"""vo_data.py - du lieu bo tri co khi mo-dun AC/DC 50 kW (mm). Dung chung cho gen_vo_step.py (FreeCAD) va gen_vo_banve.py (ban ve).
Goc toa do: goc truoc - trai - day cua vo.  x = ngang (rong), y = sau (tu mat truoc ra sau), z = cao.
Moi khoi: (so, ten, nhom, x, y, z, dx, dy, dz, kg)  - khoi hop bao; 'tru' = hinh tru dung (x, y la tam, dx = duong kinh)."""
W, D, H, T = 440.0, 840.0, 355.0, 1.5          # 13/12/2026: khung rack 19 inch, cao 8U (anh Hoai chon phuong an C). Ban 680 x 800 x 300 cu: xem lich su git
X0, Y0, ZB = 13.0, 65.0, 137.0                 # goc bo P1 trong vo, cao do mat duoi bo (mo-dun flow2: bo cach mat tan nhiet 12 mm)
PW, PH = 414.0, 400.0                          # bo P1 ban hep 13/12/2026
def p1(bx, by): return X0 + bx, Y0 + (PH - by)   # toa do bo P1 (KiCad) -> toa do vo (canh co coc AC X1 huong ra mat truoc)

B = []   # khoi hop
def add(no, ten, nhom, x, y, z, dx, dy, dz, kg=0.0): B.append((no, ten, nhom, x, y, z, dx, dy, dz, kg))
# ===== PA-1 (anh Hoai chon 13/12/2026): KENH GIO KIN o tang duoi (quat 120 -> canh nhom -> 3 cuon cam -> cua sau);
# moi bo mach va khi cu nam NGOAI kenh, trong khoang dien tu ap duong co quat nho + tam loc. ZR = mat tren noc kenh.
ZR = 129.0
ZK = 131.0                                     # mat san tang khi cu phia sau (noc kenh thep 2 mm)
# --- kenh gio
for i in range(3): add(1, "Quat 120x120x38 (3 cai)", "gio", 40 + 120 * i, T, 5, 120, 38, 120, 0.35)
for i in range(3): add(45, "Luoi loc tho + khung quat 120 (3 cai, thao tu mat truoc)", "gio", 40 + 120 * i, -8, 5, 120, 8, 120, 0.1)
add(2, "Tan nhiet nhom 380x170: de 15 + canh 90", "nhiet", 30, 105, 20, 380, 170, 105, 9.1)
MODX = (85, 207, 329)
for cx in MODX: add(3, "Mo-dun NPC Vincotech flow2 107x47 (3 cai)", "luc", X0 + cx - 53.6, 190 - 23.5, 125, 107.2, 47, 12, 0.2)
for i in range(3): add(7, "Cuon 300 uH L2 L4 L6: 3 cuon thang hang trong kenh gio (tam chan khong, cap H)", "tu", 145, 290 + 165 * i, 5, 150, 150, 120, 10.0)
add(46, "Noc kenh gio: thep 2 mm, dan gioang (truoc tan nhiet / 2 ben / sau tan nhiet toi mat sau)", "vo", 4, 40, ZR - 2, 432, 65, 2, 0.4)
for x in (4, 410): add(46, "Noc kenh gio: thep 2 mm, dan gioang (truoc tan nhiet / 2 ben / sau tan nhiet toi mat sau)", "vo", x, 105, ZR - 2, 26, 170, 2, 0.1)
add(46, "Noc kenh gio: thep 2 mm, dan gioang (truoc tan nhiet / 2 ben / sau tan nhiet toi mat sau)", "vo", 4, 275, ZR - 2, 432, 563, 2, 3.8)
for x in (4, 410): add(47, "Tam dan gio bit khe ben tan nhiet (ben trai co khe choi cho 3 cap pha)", "vo", x, 101, 5, 26, 2, 120, 0.05)
for y in (150, 232): add(44, "Thanh kep 3 cap pha trong khe trai tan nhiet (2 bo)", "cachdien", 6, y, 8, 22, 12, 112, 0.05)
for x in (34, 205, 368): add(48, "Oc siet cap kin M25 qua noc kenh (6 cai: 3 truoc ve Hall, 3 sau ve bo R)", "vo", x, 42, ZR, 30, 20, 28, 0.03)
for x in (82, 116, 150): add(48, "Oc siet cap kin M25 qua noc kenh (6 cai: 3 truoc ve Hall, 3 sau ve bo R)", "vo", x, 470, ZK, 30, 24, 28, 0.03)
# --- tang luc (nua truoc)
add(4, "Bo P1 cong suat + DC-link 414x400", "luc", X0, Y0, ZB, PW, PH, 2.4, 1.45)
# coc bat cap Wurth REDCUBE ep tren P1 (than ~12 x 12, cao ~10 + dau bu-long va dau cot ~14: kich thuoc UOC, chua co ban ve hang)
for _bx, _by in [(215 + m - MODX[1], 380) for m in MODX] + [(375, 130), (375, 175), (390, 50)]:
    _x, _y = p1(_bx, _by); add(56, "Coc bat cap REDCUBE M6/M5 tren P1 + dau cot (6 cai, kich thuoc uoc)", "luc", _x - 8, _y - 8, ZB + 2.4, 16, 16, 24, 0.03)
for cx in MODX:      # D-1 (13/12): bo driver 116x99 UP NGANG ngay tren mo-dun, cach mat P1 11 mm (cam bo-bo); canh sau dung truoc tu film
    x, y = p1(cx - 58, 275 + 62)
    add(5, "Bo driver cong G 116x99 (3 cai, up ngang tren mo-dun, cam bo-bo len P1)", "dk", x, y, ZB + 2.4 + 11, 116, 99, 12, 0.12)
    add(49, "Tam cach dien giua bo driver va bo P1: polycarbonate 0,5 mm (3 tam)", "cachdien", x, y, ZB + 2.4 + 7, 116, 99, 0.5, 0.01)
for cx in MODX:      # 6 tu film DC-link TDK B32656A0225K: than 42 (doc hang chan) x 30 x cao 45 (datasheet), tam tai (cx +-23, 216) tren P1
    for dx in (-23, 23):
        _x, _y = p1(cx + dx, 216); add(57, "Tu film DC-link 2,2 uF 1000 V 42x30x45 tren P1 (6 cai)", "tu", _x - 21, _y - 15, ZB + 2.4, 42, 30, 45, 0.06)
add(6, "Tam cach dien 2 mm tren noc kenh, duoi bo P1", "cachdien", X0, 62, ZR, PW, 43, 2, 0.08)
add(6, "Tam cach dien 2 mm tren noc kenh, duoi bo P1", "cachdien", X0, 275, ZR, PW, 193, 2, 0.35)
for x in (16, 187, 350): add(9, "Cam bien Hall LEM LA 205-S (3 AC + 1 DC)", "luc", x, 46, 183, 66, 56.5, 56.3, 0.11)
add(40, "Gia do 3 cam bien Hall AC: ton 3 mm bat vach truoc", "vo", 12, 44, 179, 408, 62, 3, 0.6)      # 13/12: nang 18 mm (161 -> 179) de cach dinh coc AC X1 + dau cot (uoc 163) >= 14 mm
for x in (100, 262): add(34, "Quat 80x80x25 Sanyo 9GA0824P4J001 cho tang luc va tang khi cu (2 cai, co tam loc)", "gio", x, T, 150, 80, 25, 80, 0.11)
for x in (100, 262): add(50, "Tam loc G3 + khung cho quat nho (2 x 80, 1 x 60)", "gio", x, -10, 150, 80, 10, 80, 0.03)
for i in range(3): add(33, "Cau chi day do FS4-FS8 (5 cai, kieu gan tren day; FS1-3 nam tren bo P2)", "luc", 16, 346, 160 + 24 * i, 22, 80, 22, 0.05)      # FS4-6 canh X7 cua P1; 13/12 doi 280 -> 346 de khong che den bao bus DL1 (x 26, y 334,5)
# tam huong gio gian tu bus (anh Hoai quyet 13/12): vach chan toan be rong o y 270 co cua so, + ham chu U up tren 24 tu
TN = "Tam huong gio gian tu bus: polycarbonate V-0 2 mm (vach chan co cua so + ham chu U, treo duoi san dieu khien)"
add(52, TN, "cachdien", 4, 270, 213, 432, 2, 31, 0.03)          # vach chan: phan tren cua so, toi sat san dieu khien
add(52, TN, "cachdien", 4, 270, 144, 56, 2, 69, 0.01)           # vach chan: ben trai cua so (khoet ranh cho cap pha khi lap)
add(52, TN, "cachdien", 356, 270, 144, 80, 2, 69, 0.015)        # vach chan: ben phai cua so
add(52, TN, "cachdien", 60, 272, 213, 296, 173, 2, 0.12)        # noc ham, cach dinh tu 3,6 mm
add(52, TN, "cachdien", 60, 272, 144, 2, 173, 69, 0.03)         # vach ben ham (cach than tu 13,5 mm)
add(52, TN, "cachdien", 354, 272, 144, 2, 173, 69, 0.03)
# --- tang dieu khien (nua truoc, tren san thep)
add(10, "San khoang dieu khien: thep 1,5 mm o cao do 245", "vo", 4, 30, 245, 432, 430, 1.5, 2.2)
add(11, "Bo dieu khien C 220x160 (nam ngang tren tru 12 mm)", "dk", 15, 60, 259, 220, 160, 30, 0.45)
add(12, "Nguon phu 24 V 480 W Mean Well SDR-480-24, 85,5x125,2x128,5 (dat nam)", "dk", 290, 60, 247, 128.5, 125.2, 85.5, 1.6)
add(13, "Cau dau dieu khien XT1", "dk", 240, 250, 247, 180, 80, 60, 0.6)
add(14, "Giac mat truoc: CAN x2, 24 V, E-STOP, den", "dk", 310, -12, 255, 110, 12, 90, 0.3)
add(51, "Quat 60x60x25 cho tang dieu khien va tang bo P2/S (1 cai, co tam loc)", "gio", 242, T, 265, 60, 25, 60, 0.05)
add(50, "Tam loc G3 + khung cho quat nho (2 x 80, 1 x 60)", "gio", 242, -10, 265, 60, 10, 60, 0.02)
# --- nua sau, tang khi cu (tren noc kenh, z = ZK): AC ben trai, DC ben phai
add(15, "Bo R ro-le AC K1 250x122 (dung sat vach trai, 3 ro-le G9KA)", "luc", 6, 495, ZK + 5, 68, 250, 122, 1.1)
add(41, "Tam cach dien 2 mm giua bo R va vach trai", "cachdien", 2, 490, ZK, 2, 260, 132, 0.15)
add(35, "De cau chi mach nap FB10-FB12 10x38 (1 de 3 cuc, sat bo R)", "luc", 80, 500, ZK, 58, 54, 80, 0.2)
add(32, "De cau chi nhanh FB1-FB9 10x38 (3 de 3 cuc, thanh DIN)", "luc", 80, 560, ZK, 58, 162, 80, 0.6)
add(16, "Cuon loc dong pha FL1", "tu", 145, 500, ZK, 110, 110, 70, 3.0)
add(31, "Cau chi luoi F1-F3 aR 125 A (de bat san, canh cuon loc dong pha)", "luc", 145, 620, ZK, 110, 110, 60, 1.2)
add(43, "Tam do cau chi DC: GPO-3 6 mm (1 tam, 2 cau chi canh nhau)", "cachdien", 258, 474, ZK, 92, 206, 6, 0.2)
for i in range(2): add(8, "Cau chi DC F5, F6 gBat 80 A NH1XL (canh nhau, cach contactor >= 30 mm)", "luc", 262 + 44 * i, 480, ZK + 6, 39.5, 192.5, 52.5, 0.45)
add(54, "Ray DIN 35 x 7,5 dai 70 (cho K2)", "luc", 286, 762, ZK, 70, 35, 7.5, 0.05)
add(55, "Contactor nap mem AC K2 Siemens 3RT2018-1BB41 45x58x73 (gan ray DIN)", "luc", 300, 750, ZK + 7.5, 45, 58, 73, 0.3)
for i in range(4): add(21, "Contactor DC TE ECK100B (4 cai: K3 K4 K5 K6)", "luc", 380, 480 + 46 * i, ZK, 55.1, 39.5, 57.8, 0.18)
add(9, "Cam bien Hall LEM LA 205-S (3 AC + 1 DC)", "luc", 290, 684, ZK, 66, 56.5, 56.3, 0.11)
add(39, "Cau chi nhanh xa F4 10x85 + de Eaton CHPV15L85 22x129x69 (ray DIN doc)", "luc", 258, 702, ZK, 22, 129, 69, 0.15)
for i in range(2): add(20, "Dien tro nap DC 220 Ohm R32 / xa 750 Ohm R31, Arcol HS300 73x146x42 (xep 2)", "nhiet", 362, 676, ZK + 46 * i, 73, 150, 42, 0.5)
# dien tro: loai toa nhiet LIEN TUC (Rd dap loc) bat truc tiep len noc kenh thep co keo tan nhiet; loai lam viec ngan han (nap AC) dat tang tren, tren gia
for x in (85, 150, 205):
    y = 728 if x == 85 else 735
    add(30, "Dien tro dap Rd 0,5 Ohm R2 R4 R6 (bat truc tiep len noc kenh thep, co keo tan nhiet)", "nhiet", x, y, ZK, 50, 100, 30, 0.2)
    add(19, "Dien tro nap AC 22 Ohm R1 R3 R5 (tang tren, tren gia)", "nhiet", x, y, ZK + 36, 50, 100, 30, 0.2)
# --- nua sau, tang tren: san thep do bo P2 va bo S (khong phu len bo R)
add(42, "San sau: thep 2 mm o cao do 245, do bo P2 va bo S", "vo", 80, 490, 245, 356, 330, 2, 1.8)
add(17, "Bo P2 325x205 loc luoi + nap mem AC (nam ngang tren san sau, tru 12 mm)", "luc", 95, 495, 259, 325, 205, 47, 2.1)
add(29, "Bo S do ap cach ly 206x104 (nam ngang tren san sau, tru 12 mm)", "dk", 160, 704, 259, 206, 104, 14, 0.3)
add(53, "Tam lot cach dien duoi bo P2 va bo S: FR-4 / polycarbonate 1 mm, gap mep", "cachdien", 91, 491, 247, 333, 211, 1, 0.1)
add(53, "Tam lot cach dien duoi bo P2 va bo S: FR-4 / polycarbonate 1 mm, gap mep", "cachdien", 156, 703, 247, 214, 108, 1, 0.03)
add(22, "Cau dau luoi L1 L2 L3 (M8) - mat sau", "luc", 20, D - 30, 250, 130, 28, 70, 0.6)
add(23, "Cong DC+ DC-: 2 dau noi Harting Han S 200 (kich thuoc CHUA co ban ve, giu khoi cu) - mat sau", "luc", 290, D - 30, 250, 110, 28, 70, 0.5)
add(24, "Coc noi dat PE M8 (mat sau)", "vo", 200, D - 14, 250, 30, 12, 30, 0.1)
add(38, "Giac 230 V phu (mat sau)", "dk", 410, D - 14, 255, 20, 12, 40, 0.05)
for i in range(2): add(33, "Cau chi day do FS4-FS8 (5 cai, kieu gan tren day; FS1-3 nam tren bo P2)", "luc", 405, 716, 262 + 24 * i, 22, 80, 22, 0.05)    # FS7-8 canh J2
CAPS = [p1(80 + 46 * i, y) for i in range(6) for y in (45, 85, 125, 165)]   # 24 tu bus D35 x 50
CAP_D, CAP_H, CAP_KG = 35.0, 70.0, 0.11       # TDK B43544 D35 x 70 (so lieu footprint)
VENT = (40.0, 8.0, 360.0, 115.0)             # cua thoat gio mat sau: x, z, rong, cao (ton duc lo, ti le ho ~50 %)
KHAC_KG = dict(vo_thep=24.0, day_thanh_cai=5.0, oc_vit_gia_do=3.0)
VENT2 = [(150.0, 140.0, 220.0, 90.0), (160.0, 325.0, 120.0, 22.0)]   # cua thoat khoang dien tu o mat sau (luoi min): tang khi cu, tang tren
MAU = dict(gio=(0.35, 0.6, 0.9), nhiet=(0.75, 0.75, 0.78), luc=(0.95, 0.65, 0.3), dk=(0.3, 0.55, 0.35), tu=(0.7, 0.45, 0.2), cachdien=(0.95, 0.95, 0.6), vo=(0.6, 0.6, 0.62))
def khoi_luong():
    seen = {}; tot = 0.0
    for no, ten, nhom, x, y, z, dx, dy, dz, kg in B: seen.setdefault((no, ten), [0, 0.0]); seen[(no, ten)][0] += 1; seen[(no, ten)][1] += kg
    rows = [(no, ten, n, m) for (no, ten), (n, m) in sorted(seen.items())]
    rows.append((25, "Tu bus D35 x 70", len(CAPS), len(CAPS) * CAP_KG))
    rows.sort()
    rows += [(26, "Vo thep (day 1,5 + vach + nap 1,2)", 1, KHAC_KG["vo_thep"]), (27, "Day dan, thanh cai", 1, KHAC_KG["day_thanh_cai"]), (28, "Oc vit, gia do, tru cach dien", 1, KHAC_KG["oc_vit_gia_do"])]
    return rows, sum(r[3] for r in rows)
