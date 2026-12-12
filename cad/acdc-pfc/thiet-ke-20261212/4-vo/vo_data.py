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
for cx in (100, 240, 380): add(5, "Bo driver cong (3 cai, cam dung)", "dk", X0 + cx - 60, 150, ZB + 5, 2, 80, 70, 0.1)
add(6, "Tam ngan cach dien 2 mm (duoi gian tu, lam tran khoang gio)", "cachdien", X0, 268, 133, PW, 200, 2, 0.4)
for i, x in enumerate((35, 190, 345)): add(7, "Cuon L1 300 uH (3 cuon)", "tu", x, 300, 5, 150, 150, 120, 10.0)
# --- linh kien tren P1 (tru tu bus ve rieng)
for ref, bx, by, dx, dy, dz in (("F4", 362, 23, 62, 18, 22), ("F5", 362, 169, 62, 18, 22)):
    x, y = p1(bx, by + dy); add(8, "Cau chi DC (2 cai)", "luc", x, y, ZB + 2.4, dx, dy, dz, 0.15)
for bx, by, dx, dy in ((80, 310, 64, 40), (220, 310, 64, 40), (360, 310, 64, 40), (408, 46, 46, 36)):
    x, y = p1(bx, by + dy); add(9, "Cam bien Hall (3 AC + 1 DC)", "luc", x, y, ZB + 2.4, dx, dy, 30, 0.1)
# --- khoang dieu khien (ben phai vach ngan)
add(10, "Vach ngan thep (luc | dieu khien)", "vo", 515, T, T, 1.5, 478.5, H - 2 * T, 2.6)
add(11, "Bo dieu khien C 160x120 (dung, tren vach)", "dk", 522, 60, 100, 12, 160, 120, 0.3)
add(12, "Nguon phu 24 V 150 W", "dk", 630, 60, 20, 40, 160, 100, 0.9)
add(13, "Cau dau dieu khien + ro-le an toan", "dk", 540, 260, 20, 80, 180, 60, 0.6)
add(14, "Giac mat truoc: CAN x2, 24 V, E-STOP, den", "dk", 535, -12, 60, 120, 12, 100, 0.3)
# --- khoang sau: AC ben trai, DC ben phai
add(15, "Contactor K1 3P 115 A", "luc", 30, 500, 5, 120, 140, 150, 2.5)
add(16, "Cuon loc dong pha", "tu", 30, 660, 5, 110, 110, 70, 3.0)
add(17, "Bo P2 loc luoi + soft start AC (dung)", "luc", 165, 500, 30, 47, 240, 150, 1.5)
for i in range(3): add(18, "Cuon L2 50 uH (3 cuon)", "tu", 225, 500 + 97 * i, 5, 90, 90, 100, 3.0)
for i in range(3): add(19, "Dien tro nap AC 22 Ohm (3 cai, bat day vo)", "nhiet", 330, 500 + 60 * i, T, 100, 50, 30, 0.2)
for i in range(2): add(20, "Dien tro nap DC 220 Ohm / xa 1 kOhm", "nhiet", 330, 690, T + 40 * i, 165, 60, 30, 0.45)
for i in range(2): add(21, "Contactor DC K3, K4", "luc", 530, 500 + 110 * i, 5, 80, 100, 95, 1.2)
add(22, "Cau dau luoi L1 L2 L3 (M8) - mat sau", "luc", 30, 770, 180, 130, 28, 70, 0.6)
add(23, "Cau dau DC+ DC- (M8) - mat sau", "luc", 540, 770, 180, 110, 28, 70, 0.5)
add(24, "Coc noi dat PE M8", "vo", 320, 786, 15, 30, 12, 30, 0.1)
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
    rows += [(26, "Vo thep (day 1,5 + vach + nap 1,2)", 1, KHAC_KG["vo_thep"]), (27, "Day dan, thanh cai", 1, KHAC_KG["day_thanh_cai"]), (28, "Oc vit, gia do, tru cach dien", 1, KHAC_KG["oc_vit_gia_do"])]
    return rows, sum(r[3] for r in rows)
