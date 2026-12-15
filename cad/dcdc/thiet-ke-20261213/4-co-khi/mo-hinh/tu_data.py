"""tu_data.py - du lieu bo tri CA TU theo PA-1 (anh Hoai chon 13/12/2026): khoang bien ap | Tu 1 (4 AC->DC) | Tu 2 (4 DC->DC + ra pack + dieu khien).
Goc toa do: goc truoc - trai - san cua khoang bien ap. x = doc day tu (trai -> phai, nhin tu mat truoc), y = sau, z = cao. Don vi mm.
Moi khoi: (so, ten, nhom, x, y, z, dx, dy, dz, kg). Kich thuoc tu rack, bien ap la GIA DINH (gd) - chua co tu that, chua co so nha che tao."""
import vo_data as m
U = 44.45                                      # 1U (theo tri nho ve EIA-310, chua doi chieu)
RW, RD, RH, POST = 800.0, 1200.0, 2000.0, 60.0 # tu rack 42U: gd
Z0 = 90.0                                      # cao do U thu nhat (tren khung de)
YR = 120.0                                     # mat phang bat tai rack (mat truoc than mo-dun)
BA_W, BA_D, BA_H, BA_KG = 1100.0, 900.0, 1600.0, 1000.0   # khoang bien ap 250 kVA 4 thu cap: gd theo tri nho
X1 = BA_W + 100.0                              # goc trai Tu 1 (ho 100 mm voi khoang bien ap cho gio)
X2 = X1 + RW                                   # goc trai Tu 2 (ghep sat, bo vach giua)
AC_W, AC_D, AC_H, AC_KG, AC_U = 440.0, 840.0, 355.0, 105.0, 8     # mo-dun AC->DC (ho so AC->DC)
DC_W, DC_D, DC_H, DC_U = m.W, m.D, m.H, 8
DC_KG = round(m.khoi_luong()[1])
B = []
def add(no, ten, nhom, x, y, z, dx, dy, dz, kg=0.0): B.append((no, ten, nhom, x, y, z, dx, dy, dz, kg))
def zu(u): return Z0 + u * U                   # cao do day cua vi tri U (dem tu 0)
# ---- khoang bien ap
add(1, "Bien ap cach ly 250 kVA, 4 thu cap (gd %dx%dx%d, ~%d kg)" % (BA_W, BA_D, BA_H, BA_KG), "tu", 0, 150, 0, BA_W, BA_D, BA_H, BA_KG)
add(2, "Hop dau vao: ap-to-mat chinh, chong set, ap-to-mat nguon phu (gd)", "luc", 350, 0, 900, 400, 150, 600, 40)
# ---- khung 2 tu rack
for k, xr in enumerate((X1, X2)):
    for (px, py) in ((0, 0), (RW - POST, 0), (0, RD - POST), (RW - POST, RD - POST)):
        add(3, "Khung tu rack 42U %dx%dx%d (4 tru + de + noc) x 2 tu - gd" % (RW, RD, RH), "vo", xr + px, py, Z0 - 10, POST, POST, RH - Z0 - 30, 12)
    add(3, "Khung tu rack 42U %dx%dx%d (4 tru + de + noc) x 2 tu - gd" % (RW, RD, RH), "vo", xr, 0, 0, RW, RD, Z0 - 10, 45)
    add(3, "Khung tu rack 42U %dx%dx%d (4 tru + de + noc) x 2 tu - gd" % (RW, RD, RH), "vo", xr, 0, RH - 40, RW, RD, 40, 35)
xm1 = X1 + (RW - AC_W) / 2; xm2 = X2 + (RW - DC_W) / 2
# ---- Tu 1: 2U trong, 4 x AC->DC 8U, ngan thanh cai 4U
for i in range(4):
    add(10, "Mo-dun AC->DC 50 kW %dx%dx%d (8U) x 4" % (AC_W, AC_D, AC_H), "luc", xm1, YR, zu(2 + AC_U * i), AC_W, AC_D, AC_H, AC_KG)
    for sx in (-34, AC_W + 4): add(11, "Ray do mo-dun (thep goc 30 rong x 3 day, bat tru truoc-sau), 2 cai / mo-dun", "vo", xm1 + sx, YR, zu(2 + AC_U * i) - 4, 30, 860, 3, 2.5)
add(12, "Ngan noi bus DC (4U): hop che thanh cai ngang + coc noi sang Tu 2", "cachdien", xm1, 700, zu(34), 440, 250, 4 * U - 4, 6)
# ---- Tu 2: ngan ra pack 6U, 4 x DC->DC 8U, ngan dieu khien 4U = du 42U, KHONG con cho du phong
add(20, "Ngan ra pack (6U): 8 coc M10 pack 1-4 sau nap co khoa lien dong, 4 den bao con dien ap (moi cap coc 1 den), cho dat board giam sat cach dien RB", "dk", xm2, YR, zu(0), 440, 450, 6 * U - 4, 25)
for i in range(4):
    add(21, "Mo-dun DC->DC 50 kW %dx%dx%d (8U) x 4" % (DC_W, DC_D, DC_H), "luc", xm2, YR, zu(6 + DC_U * i), DC_W, DC_D, DC_H, DC_KG)
    for sx in (-34, DC_W + 4): add(11, "Ray do mo-dun (thep goc 30 rong x 3 day, bat tru truoc-sau), 2 cai / mo-dun", "vo", xm2 + sx, YR, zu(6 + DC_U * i) - 4, 30, 860, 3, 2.5)
add(22, "Ngan dieu khien (4U): bo dieu khien tram, nguon 24 V, ro-le an toan E-STOP", "dk", xm2, YR, zu(38), 440, 400, 4 * U - 4, 12)
# ---- thanh cai bus DC chung 880 V: 2 thanh dung moi tu (khoang ben, ngoai vung 19 inch) + 2 thanh ngang noi 2 tu
BUS_W, BUS_T = 30.0, 5.0; YB = 1040.0; ZB0, ZB1 = 300.0, 1900.0
XB = dict(p1=X1 + 635, n1=X1 + 690, n2=X2 + 80, p2=X2 + 135)
for key, ten in (("p1", "DC+"), ("n1", "DC-"), ("n2", "DC-"), ("p2", "DC+")):
    add(30, "Thanh cai dung bus DC %gx%g dong, boc co nhiet (DC+ / DC-, 2 thanh moi tu)" % (BUS_W, BUS_T), "nhiet", XB[key], YB, ZB0, BUS_W, BUS_T, ZB1 - ZB0, 0.0)
add(31, "Thanh cai ngang noi 2 tu (DC+ tren, DC- duoi), cach thanh dung 25 mm bang tru dem", "nhiet", XB["p1"], YB + 30, 1840, XB["p2"] + BUS_W - XB["p1"], BUS_T, BUS_W, 0.0)
add(31, "Thanh cai ngang noi 2 tu (DC+ tren, DC- duoi), cach thanh dung 25 mm bang tru dem", "nhiet", XB["n1"], YB + 30, 1780, XB["n2"] + BUS_W - XB["n1"], BUS_T, BUS_W, 0.0)
for xr in (X1 + 605, X2 + 50):
    add(32, "Nap che thanh cai: polycarbonate 3 mm (phia truoc va phia sau thanh)", "cachdien", xr, YB - 40, ZB0 - 20, 150, 3, ZB1 - ZB0 + 40, 1.0)
    add(32, "Nap che thanh cai: polycarbonate 3 mm (phia truoc va phia sau thanh)", "cachdien", xr, YB + 60, ZB0 - 20, 150, 3, ZB1 - ZB0 + 40, 1.0)
# ---- thanh PE moi tu, mang cap
for xr in (X1, X2): add(33, "Thanh noi dat PE dong 30x5 (moi tu 1 thanh, noi nhau va noi ve PE nha may)", "nhiet", xr + 100, RD - 100, 100, 600, 5, 30, 0.8)
add(34, "Mang kim loai cap thu cap bien ap -> J1 cac mo-dun AC->DC (sau Tu 1, ben trai)", "vo", X1 + 70, 1050, 150, 100, 60, 1650, 8)
for xr in (X1, X2): add(35, "Mang nhua day dieu khien (CAN, 24 V, E-STOP) doc tru truoc ben phai", "dk", xr + RW - POST - 62, 20, 150, 60, 60, 1700, 2)
add(36, "Mang cap pack di xuong san (sau Tu 2, ben phai)", "vo", X2 + 660, 600, 100, 80, 60, 300, 3)
CU = 8.96e-6
B = [(no, ten, nhom, x, y, z, dx, dy, dz, kg if kg else round(dx * dy * dz * CU, 2)) for (no, ten, nhom, x, y, z, dx, dy, dz, kg) in B]
W, D, H = X2 + RW, RD, RH
MAU = dict(gio=(0.35, 0.6, 0.9), nhiet=(0.85, 0.45, 0.35), luc=(0.95, 0.65, 0.3), dk=(0.3, 0.55, 0.35), tu=(0.7, 0.7, 0.75), cachdien=(0.95, 0.95, 0.6), vo=(0.6, 0.6, 0.62))
TEN = "RB - BỐ TRÍ CẢ TỦ PA-1: khoang biến áp | Tủ 1 (AC→DC) | Tủ 2 (DC→DC)"; FILE = "rb-tu-pa1"
def khoi_luong():
    seen = {}
    for no, ten, nhom, x, y, z, dx, dy, dz, kg in B: seen.setdefault((no, ten), [0, 0.0]); seen[(no, ten)][0] += 1; seen[(no, ten)][1] += kg
    rows = [(no, ten, n, m_) for (no, ten), (n, m_) in sorted(seen.items())]
    rows += [(90, "Cua, vach ben, cap, phu kien 2 tu - uoc", 1, 120.0)]
    return rows, sum(r[3] for r in rows)
