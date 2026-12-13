"""vo_data.py - du lieu bo tri co khi mo-dun AC/DC 50 kW (mm). Dung chung cho gen_vo_step.py (FreeCAD) va gen_vo_banve.py (ban ve).
Goc toa do: goc truoc - trai - day cua vo.  x = ngang (rong), y = sau (tu mat truoc ra sau), z = cao.
Moi khoi: (so, ten, nhom, x, y, z, dx, dy, dz, kg)  - khoi hop bao; 'tru' = hinh tru dung (x, y la tam, dx = duong kinh)."""
W, D, H, T = 440.0, 840.0, 355.0, 1.5          # 13/12/2026: khung rack 19 inch, cao 8U (anh Hoai chon phuong an C). Ban 680 x 800 x 300 cu: xem lich su git
X0, Y0, ZB = 13.0, 65.0, 137.0                 # goc bo P1 trong vo, cao do mat duoi bo (mo-dun flow2: bo cach mat tan nhiet 12 mm)
PW, PH = 414.0, 400.0                          # bo P1 ban hep 13/12/2026
def p1(bx, by): return X0 + bx, Y0 + (PH - by)   # toa do bo P1 (KiCad) -> toa do vo (canh co coc AC X1 huong ra mat truoc)

B = []   # khoi hop
def add(no, ten, nhom, x, y, z, dx, dy, dz, kg=0.0): B.append((no, ten, nhom, x, y, z, dx, dy, dz, kg))
# --- tang duoi: gio
for i in range(3): add(1, "Quat 120x120x38 (3 cai)", "gio", 40 + 120 * i, T, 15, 120, 38, 120, 0.35)
add(2, "Tan nhiet nhom 380x170: de 15 + canh 90", "nhiet", 30, 105, 20, 380, 170, 105, 9.1)   # 13/12: de dai 170 theo chieu gio (anh Hoai duyet), mo-dun nam giua
MODX = (85, 207, 329)
for cx in MODX: add(3, "Mo-dun NPC Vincotech flow2 107x47 (3 cai)", "luc", X0 + cx - 53.6, 190 - 23.5, 125, 107.2, 47, 12, 0.2)
add(4, "Bo P1 cong suat + DC-link 414x400", "luc", X0, Y0, ZB, PW, PH, 2.4, 1.45)
for cx, hy in zip(MODX, (320, 340, 320)):      # hang chan driver: pha B lui 20 mm
    x, y = p1(cx - 71.25, hy); add(5, "Bo driver cong G 156x82 (3 cai, cam dung len P1)", "dk", x, y - 7, ZB + 2.4 + 5, 156, 14, 82, 0.15)
add(6, "Tam ngan cach dien 2 mm (duoi gian tu, lam tran khoang gio)", "cachdien", X0, 268, 129, PW, 200, 2, 0.35)
for x, y in ((60, 300), (230, 300), (140, 475)): add(7, "Cuon 300 uH phia bo bien doi L2 L4 L6 (2 duoi P1 + 1 o khoang sau)", "tu", x, y, 5, 150, 150, 120, 10.0)
# --- cam bien Hall: 3 cai AC tren gia o mep truoc bo P1, 1 cai DC o khoang sau
for x in (16, 187, 350): add(9, "Cam bien Hall LEM LA 205-S (3 AC + 1 DC)", "luc", x, 46, 165, 66, 56.5, 56.3, 0.11)
add(9, "Cam bien Hall LEM LA 205-S (3 AC + 1 DC)", "luc", 300, 690, 5, 66, 56.5, 56.3, 0.11)
add(40, "Gia do 3 cam bien Hall AC: ton 3 mm bat vach truoc", "vo", 12, 44, 161, 408, 62, 3, 0.6)
for x in (100, 262): add(34, "Quat 80x80x25 cho tang giua (2 cai)", "gio", x, T, 150, 80, 25, 80, 0.1)
# --- tang tren phia truoc: khoang dieu khien tren san thep (san cung la tam chan nhieu)
add(10, "San khoang dieu khien: thep 1,5 mm o cao do 245", "vo", 4, 30, 245, 432, 430, 1.5, 2.2)
add(11, "Bo dieu khien C 220x160 (nam ngang tren tru 12 mm)", "dk", 15, 60, 259, 220, 160, 30, 0.45)
add(12, "Nguon phu 24 V 240 W 125x114x63 (dat nam)", "dk", 290, 60, 247, 125, 114, 63, 1.0)
add(13, "Cau dau dieu khien XT1", "dk", 240, 250, 247, 180, 80, 60, 0.6)
add(14, "Giac mat truoc: CAN x2, 24 V, E-STOP, den", "dk", 300, -12, 255, 120, 12, 90, 0.3)
for i in range(3): add(33, "Cau chi day do FS4-FS8 (5 cai, kieu gan tren day; FS1-3 nam tren bo P2)", "luc", 16, 280, 160 + 24 * i, 22, 80, 22, 0.05)      # FS4-6 canh X7 cua P1
# --- khoang sau, tang duoi: AC ben trai, DC ben phai
add(15, "Bo R ro-le AC K1 250x122 (dung sat vach trai, 3 ro-le G9KA)", "luc", 6, 495, 10, 68, 250, 122, 1.1)
add(41, "Tam cach dien 2 mm giua bo R va vach trai", "cachdien", 2, 490, 5, 2, 260, 132, 0.15)
add(35, "De cau chi mach nap FB10-FB12 10x38 (1 de 3 cuc, sat bo R)", "luc", 78, 500, 5, 58, 54, 80, 0.2)
add(32, "De cau chi nhanh FB1-FB9 10x38 (3 de 3 cuc, thanh DIN)", "luc", 78, 560, 5, 58, 162, 80, 0.6)
add(16, "Cuon loc dong pha FL1", "tu", 146, 640, 5, 110, 110, 70, 3.0)
add(31, "Cau chi luoi F1-F3 aR 125 A (tren gia do, tren cuon loc dong pha)", "luc", 146, 635, 85, 120, 110, 60, 1.2)
add(37, "Gia do cau chi luoi: ton gap 3 mm (mat + 2 chan)", "vo", 142, 633, 80, 128, 114, 3, 0.4)
for x in (142, 267): add(37, "Gia do cau chi luoi: ton gap 3 mm (mat + 2 chan)", "vo", x, 633, 5, 3, 114, 75, 0.2)
for i in range(2): add(8, "Cau chi DC F5, F6 gBat 80 A NH1XL (xep 2 tang tren su do, cach contactor >= 30 mm)", "luc", 300, 480, 30 + 70 * i, 39.5, 192.5, 52.5, 0.45)
for z in (24, 94): add(43, "Tam do cau chi DC: GPO-3 6 mm tren tru cach dien (2 tam)", "cachdien", 292, 470, z, 56, 215, 6, 0.15)
for y in (150, 232): add(44, "Thanh kep 3 cap pha trong khe trai tan nhiet (2 bo)", "cachdien", 6, y, 8, 22, 12, 112, 0.05)
for i in range(4): add(21, "Contactor DC TE ECK100B (4 cai: K3 K4 K5 K6)", "luc", 372, 490 + 46 * i, 5, 55.1, 39.5, 57.8, 0.18)
add(39, "Cau chi nhanh xa F4 10x85 (de gan khung)", "luc", 400, 690, 5, 25, 108, 30, 0.08)
for i in range(3): add(30, "Dien tro dap Rd 0,5 Ohm R2 R4 R6 (xep chong)", "nhiet", 10, 765, T + 36 * i, 100, 50, 30, 0.2)
for i in range(3): add(19, "Dien tro nap AC 22 Ohm R1 R3 R5 (xep chong)", "nhiet", 120, 765, T + 36 * i, 100, 50, 30, 0.2)
for i in range(2): add(20, "Dien tro nap DC 220 Ohm R32 / xa 1 kOhm R31", "nhiet", 230, 760, T + 40 * i, 165, 60, 30, 0.45)
# --- khoang sau, tang tren: san thep do bo P2 va bo S
add(42, "San sau: thep 2 mm o cao do 175, do bo P2 va bo S", "vo", 4, 490, 175, 432, 330, 2, 2.2)
add(17, "Bo P2 325x205 loc luoi + nap mem AC (nam ngang tren san sau, tru 12 mm)", "luc", 60, 500, 190, 325, 205, 47, 2.1)
add(29, "Bo S do ap cach ly 206x104 (nam ngang tren san sau, tru 12 mm)", "dk", 10, 712, 190, 206, 104, 14, 0.3)
add(22, "Cau dau luoi L1 L2 L3 (M8) - mat sau", "luc", 20, D - 30, 250, 130, 28, 70, 0.6)
add(23, "Cau dau DC+ DC- (M8) - mat sau", "luc", 290, D - 30, 250, 110, 28, 70, 0.5)
add(24, "Coc noi dat PE M8 (mat sau)", "vo", 200, D - 14, 250, 30, 12, 30, 0.1)
add(38, "Giac 230 V phu (mat sau)", "dk", 410, D - 14, 255, 20, 12, 40, 0.05)
for i in range(2): add(33, "Cau chi day do FS4-FS8 (5 cai, kieu gan tren day; FS1-3 nam tren bo P2)", "luc", 405, 700, 250 + 24 * i, 22, 80, 22, 0.05)    # FS7-8 canh J2
CAPS = [p1(80 + 46 * i, y) for i in range(6) for y in (45, 85, 125, 165)]   # 24 tu bus D35 x 50
CAP_D, CAP_H, CAP_KG = 35.0, 70.0, 0.11       # TDK B43544 D35 x 70 (so lieu footprint)
VENT = (60.0, 30.0, 320.0, 130.0)             # cua thoat gio mat sau: x, z, rong, cao (ton duc lo, ti le ho ~50 %)
KHAC_KG = dict(vo_thep=24.0, day_thanh_cai=5.0, oc_vit_gia_do=3.0)
MAU = dict(gio=(0.35, 0.6, 0.9), nhiet=(0.75, 0.75, 0.78), luc=(0.95, 0.65, 0.3), dk=(0.3, 0.55, 0.35), tu=(0.7, 0.45, 0.2), cachdien=(0.95, 0.95, 0.6), vo=(0.6, 0.6, 0.62))
def khoi_luong():
    seen = {}; tot = 0.0
    for no, ten, nhom, x, y, z, dx, dy, dz, kg in B: seen.setdefault((no, ten), [0, 0.0]); seen[(no, ten)][0] += 1; seen[(no, ten)][1] += kg
    rows = [(no, ten, n, m) for (no, ten), (n, m) in sorted(seen.items())]
    rows.append((25, "Tu bus D35 x 70", len(CAPS), len(CAPS) * CAP_KG))
    rows.sort()
    rows += [(26, "Vo thep (day 1,5 + vach + nap 1,2)", 1, KHAC_KG["vo_thep"]), (27, "Day dan, thanh cai", 1, KHAC_KG["day_thanh_cai"]), (28, "Oc vit, gia do, tru cach dien", 1, KHAC_KG["oc_vit_gia_do"])]
    return rows, sum(r[3] for r in rows)
