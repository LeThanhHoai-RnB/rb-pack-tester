"""vo_data.py - du lieu bo tri co khi mo-dun AC/DC 50 kW (mm). Dung chung cho gen_vo_step.py (FreeCAD) va gen_vo_banve.py (ban ve).
Goc toa do: goc truoc - trai - day cua vo.  x = ngang (rong), y = sau (tu mat truoc ra sau), z = cao.
Moi khoi: (so, ten, nhom, x, y, z, dx, dy, dz, kg)  - khoi hop bao; 'tru' = hinh tru dung (x, y la tam, dx = duong kinh)."""
W, D, H, T = 680.0, 800.0, 300.0, 1.5          # kich thuoc bao ngoai va do day ton day/vach (nap 1.2)
X0, Y0, ZB = 30.0, 80.0, 145.0                 # goc bo P1 trong vo, cao do mat duoi bo
PW, PH = 460.0, 385.0
def p1(bx, by): return X0 + bx, Y0 + (PH - by)   # toa do bo P1 (KiCad) -> toa do vo (bo xoay: canh AC huong ra mat truoc)

B = []   # khoi hop
def add(no, ten, nhom, x, y, z, dx, dy, dz, kg=0.0): B.append((no, ten, nhom, x, y, z, dx, dy, dz, kg))
# --- khoang gio duoi
for i in range(4): add(1, "Quat 120x120x38 (4 cai)", "gio", 30 + 120 * i, T, 15, 120, 38, 120, 0.35)
add(2, "Tan nhiet nhom: de 15 + canh 90", "nhiet", 40, 120, 20, 440, 140, 105, 8.7)
for cx in (100, 240, 380): add(3, "Mo-dun NPC 122x62 (3 cai)", "luc", X0 + cx - 61, 190 - 31, 125, 122, 62, 17, 0.35)
add(4, "Bo P1 cong suat + DC-link 460x385", "luc", X0, Y0, ZB, PW, PH, 2.4, 1.3)
for cx in (100, 240, 380): add(5, "Bo driver cong G 120x82 (3 cai, cam dung len P1)", "dk", X0 + cx - 65, 140, ZB + 5, 2, 120, 82, 0.12)
add(6, "Tam ngan cach dien 2 mm (duoi gian tu, lam tran khoang gio)", "cachdien", X0, 268, 133, PW, 200, 2, 0.4)
for i, x in enumerate((35, 190, 345)): add(7, "Cuon 300 uH phia bo bien doi L2 L4 L6", "tu", x, 300, 5, 150, 150, 120, 10.0)
# --- linh kien tren P1 (tru tu bus ve rieng)
for ref, bx, by, dx, dy, dz in (("F4", 362, 23, 62, 18, 22), ("F5", 362, 169, 62, 18, 22)):
    x, y = p1(bx, by + dy); add(8, "Cau chi DC (2 cai)", "luc", x, y, ZB + 2.4, dx, dy, dz, 0.15)
for bx, by, dx, dy in ((80, 310, 64, 40), (220, 310, 64, 40), (360, 310, 64, 40), (408, 46, 46, 36)):
    x, y = p1(bx, by + dy); add(9, "Cam bien Hall (3 AC + 1 DC)", "luc", x, y, ZB + 2.4, dx, dy, 30, 0.1)
# --- khoang dieu khien (ben phai vach ngan)
add(10, "Vach ngan thep (luc | dieu khien)", "vo", 515, T, T, 1.5, 478.5, H - 2 * T, 2.6)
add(11, "Bo dieu khien C 220x160 (dung, tren vach)", "dk", 522, 60, 100, 12, 220, 160, 0.45)
add(12, "Nguon phu 24 V 240 W kieu ray DIN 63x125x114 (ray bat day vo)", "dk", 610, 60, 10, 63, 125, 114, 1.0)
add(13, "Cau dau dieu khien + ro-le an toan", "dk", 540, 260, 20, 80, 180, 60, 0.6)
add(14, "Giac mat truoc: CAN x2, 24 V, E-STOP, den", "dk", 535, -12, 60, 120, 12, 100, 0.3)
# --- khoang sau: AC ben trai, DC ben phai
add(15, "Contactor K1 3P 115 A", "luc", 30, 500, 5, 120, 140, 150, 2.5)
add(16, "Cuon loc dong pha", "tu", 30, 660, 5, 110, 110, 70, 3.0)
add(17, "Bo P2 325x170 loc luoi + nap mem AC (nam ngang tren 4 tru M5 xuong day)", "luc", 165, 505, 150, 325, 170, 47, 1.9)
for x in (169, 474):
    for y in (509, 659): add(36, "Tru do bo P2 M5 x 145 (4 cai, cach dien)", "vo", x, y, 5, 12, 12, 145, 0.03)
# khoi 18 (3 cuon 50 uH phia luoi) DA BO 13/12/2026: dien cam ro bien ap cach ly thay the. Neu uk bien ap < 4 %: them cuon khang noi tiep canh bien ap, ngoai vo.
for i in range(3): add(19, "Dien tro nap AC 22 Ohm R1 R3 R5 (xep chong, canh K1)", "nhiet", 178, 672, T + 36 * i, 50, 100, 30, 0.2)
for i in range(2): add(20, "Dien tro nap DC 220 Ohm / xa 1 kOhm", "nhiet", 330, 690, T + 40 * i, 165, 60, 30, 0.45)
for i in range(2): add(21, "Contactor DC K3, K4", "luc", 530, 500 + 110 * i, 5, 80, 100, 95, 1.2)
add(22, "Cau dau luoi L1 L2 L3 (M8) - mat sau", "luc", 30, 770, 180, 130, 28, 70, 0.6)
add(23, "Cau dau DC+ DC- (M8) - mat sau", "luc", 540, 770, 180, 110, 28, 70, 0.5)
add(24, "Coc noi dat PE M8 (giua J1 va cua thoat gio)", "vo", 165, 786, 15, 30, 12, 30, 0.1)
# --- bo sung 13/12/2026: bo S, dien tro dap, cau chi luoi, cau chi nhanh, cau chi day do
add(29, "Bo S do ap cach ly 170x104 (dung, mat luc cua vach)", "dk", 501, 292, 150, 12, 170, 104, 0.25)
for i in range(3): add(30, "Dien tro dap Rd 0,5 Ohm R2 R4 R6 (bat day vo)", "nhiet", 330, 500 + 60 * i, T, 100, 50, 30, 0.2)
add(31, "Cau chi luoi F1-F3 aR 125 A (tren gia do, tren cuon loc dong pha)", "luc", 30, 655, 85, 120, 110, 60, 1.2)
add(37, "Gia do cau chi luoi: ton gap 3 mm (mat + 2 chan)", "vo", 26, 653, 80, 128, 114, 3, 0.4)
for x in (26, 151): add(37, "Gia do cau chi luoi: ton gap 3 mm (mat + 2 chan)", "vo", x, 653, 5, 3, 114, 75, 0.2)
add(38, "Giac 230 V phu (mat sau, khoang phai)", "dk", 655, 786, 110, 20, 12, 40, 0.05)
add(32, "De cau chi nhanh FB1-FB9 10x38 (3 de 3 cuc, thanh DIN)", "luc", 228, 500, 5, 58, 162, 80, 0.6)
add(35, "De cau chi mach nap FB10-FB12 10x38 (1 de 3 cuc, sat K1)", "luc", 155, 525, 5, 58, 54, 80, 0.2)
for i in range(3): add(33, "Cau chi day do FS (8 cai, kieu gan tren day)", "luc", 4, 295, 150 + 24 * i, 22, 80, 22, 0.05)      # FS4-6 canh X7 cua P1
for i in range(3): add(33, "Cau chi day do FS (8 cai, kieu gan tren day)", "luc", 492, 505, 205 + 24 * i, 22, 80, 22, 0.05)    # FS1-3 canh X17 cua P2
for i in range(2): add(33, "Cau chi day do FS (8 cai, kieu gan tren day)", "luc", 655, 690, 180 + 24 * i, 22, 80, 22, 0.05)    # FS7-8 canh J2
for x in (150, 300): add(34, "Quat 80x80x25 cho tang tren (2 cai, de xuat 13/12)", "gio", x, T, 185, 80, 25, 80, 0.1)
CAPS = [p1(80 + 46 * i, y) for i in range(6) for y in (45, 85, 125, 165)]   # 24 tu bus D35 x 50
CAP_D, CAP_H, CAP_KG = 35.0, 50.0, 0.085
VENT = (200.0, 30.0, 300.0, 230.0)             # cua thoat gio mat sau: x, z, rong, cao (ton duc lo, ti le ho ~50 %)
KHAC_KG = dict(vo_thep=26.0, day_thanh_cai=5.0, oc_vit_gia_do=3.0)
MAU = dict(gio=(0.35, 0.6, 0.9), nhiet=(0.75, 0.75, 0.78), luc=(0.95, 0.65, 0.3), dk=(0.3, 0.55, 0.35), tu=(0.7, 0.45, 0.2), cachdien=(0.95, 0.95, 0.6), vo=(0.6, 0.6, 0.62))
def khoi_luong():
    seen = {}; tot = 0.0
    for no, ten, nhom, x, y, z, dx, dy, dz, kg in B: seen.setdefault((no, ten), [0, 0.0]); seen[(no, ten)][0] += 1; seen[(no, ten)][1] += kg
    rows = [(no, ten, n, m) for (no, ten), (n, m) in sorted(seen.items())]
    rows.append((25, "Tu bus D35 x 50", len(CAPS), len(CAPS) * CAP_KG))
    rows.sort()
    rows += [(26, "Vo thep (day 1,5 + vach + nap 1,2)", 1, KHAC_KG["vo_thep"]), (27, "Day dan, thanh cai", 1, KHAC_KG["day_thanh_cai"]), (28, "Oc vit, gia do, tru cach dien", 1, KHAC_KG["oc_vit_gia_do"])]
    return rows, sum(r[3] for r in rows)
