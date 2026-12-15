"""gen_gia_cong.py - ban ve chi tiet gia cong MUC NHAP cho mo-dun DC->DC va chi tiet cap tu (PA-1).
Chay bang Python cua KiCad (co PIL): python gen_gia_cong.py     Ra: gia-cong/GD-xx-*.png / .svg / .dxf + gia-cong/danh-muc-chi-tiet.csv
Moi kich thuoc lay tu ../mo-hinh/vo_data.py va tu_data.py (ban ve khop mo hinh vi cung nguon so). Hinh trai phang ve theo kich thuoc SAU GAP, chua tru bu gap.
Lo bat linh kien mua ngoai chua chon ma (cau chi, cuon cam, dien tro, tu) KHONG ve."""
import os, sys, csv
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here); sys.path.insert(0, os.path.join(here, "..", "mo-hinh"))
import vo_data as d, tu_data as t, gc_lib
from gc_lib import Dwg
gc_lib.OUT = os.path.join(here, "gia-cong"); os.makedirs(gc_lib.OUT, exist_ok=True)
W, D, H, T = d.W, d.D, d.H, d.T; rows = []
blk = lambda no: [b for b in d.B if b[0] == no]
# ---- GD-01 than vo
g = Dwg("GD-01-than-vo", "Thân vỏ mô-đun DC→DC 440 × 840 × 355: đáy + 4 thành, trải phẳng", "Thép tấm mạ kẽm 1,5 mm", 1, W + 2 * H, D + 2 * H, ["Gốc đáy = góc trước-trái.", "Hàn hoặc tán 4 góc sau khi gấp.", "Đáy vỏ là đáy KÊNH GIÓ KÍN: không khoan lỗ thừa."])
ox, oy = H, H
g.rect(ox, oy, W, D, "bend"); g.rect(ox, 0, W, H); g.rect(ox, oy + D, W, H); g.rect(0, oy, H, D); g.rect(ox + W, oy, H, D)
g.dimh(ox, ox + W, 0, -25); g.dimv(oy, oy + D, 0, -25); g.dimv(0, H, ox, -25); g.dimh(0, H, oy, -25)
fz = lambda z: H - z
for b in blk(1): cx, cz = b[3] + 60, b[5] + 60; g.circ(ox + cx, fz(cz), 114); g.holes([(ox + cx + a, fz(cz + c)) for a in (-52.5, 52.5) for c in (-52.5, 52.5)], 4.5)
for b in blk(16): cx, cz = b[3] + 40, b[5] + 40; g.circ(ox + cx, fz(cz), 76); g.holes([(ox + cx + a, fz(cz + c)) for a in (-35.75, 35.75) for c in (-35.75, 35.75)], 4.5)
for b in blk(24): g.circ(ox + b[3] + 30, fz(b[5] + 30), 56); g.holes([(ox + b[3] + 30 + a, fz(b[5] + 30 + c)) for a in (-25, 25) for c in (-25, 25)], 4.5)
b = blk(23)[0]; g.rect(ox + b[3] + 5, fz(b[5] + b[8] - 5), b[6] - 10, b[8] - 10); g.text(ox + b[3] + 8, fz(b[5] + b[8]) + 4, "giắc mặt trước", 8)
g.text(ox + 10, 8, "MẶT TRƯỚC (3 quạt Ø114 + lưới lọc thô; 2 quạt Ø76 và 1 quạt Ø56 có tấm lọc) — tai rack 8U: GD-10", 9)
rz = lambda z: oy + D + z
vx, vz, vw, vh = d.VENT; g.rect(ox + vx, rz(vz), vw, vh); g.text(ox + vx + 8, rz(vz + vh / 2), "cửa thoát KÊNH GIÓ: đục lỗ Ø6 bước 9 so le", 8)
for (vx, vz, vw, vh) in d.VENT2: g.rect(ox + vx, rz(vz), vw, vh); g.text(ox + vx + 4, rz(vz + vh / 2), "cửa thoát khoang điện tử: lưới ≤ 3 mm", 7)
for no, nm in ((50, "J1 bus DC±"), (51, "J2 pack±")):
    b = blk(no)[0]; g.rect(ox + b[3] + 5, rz(b[5] + 5), b[6] - 10, b[8] - 10); g.text(ox + b[3] + 8, rz(b[5] + b[8] - 20), nm, 8)
b = blk(52)[0]; g.circ(ox + b[3] + 15, rz(b[5] + 15), 9); g.text(ox + b[3] - 8, rz(b[5] + 32), "PE Ø9", 8); g.text(ox + 10, oy + D + H - 16, "MẶT SAU", 9)
for no in (3, 5):
    for b in blk(no): g.rect(ox + b[3], oy + b[4], b[6], b[7], "ref"); g.text(ox + b[3] + 3, oy + b[4] + b[7] / 2, "(%d)" % no, 7)
g.text(ox + 10, oy + 55, "ĐÁY — số trong ngoặc = số khối trong khoi-luong-vo.csv; lỗ bắt cuộn cảm chờ linh kiện thật", 9)
rows.append(g.save())
# ---- GD-02 nap
g = Dwg("GD-02-nap", "Nắp trên, mép gấp 20 mm bốn cạnh", "Thép tấm mạ kẽm 1,2 mm", 1, W + 40, D + 40, ["Mép gấp xuống ôm ngoài thân vỏ.", "Mép tiếp xúc không sơn (tiếp điện).", "Công tắc liên động nắp nối vào vòng dừng khẩn: vị trí chốt khi lắp thử."])
g.rect(0, 0, W + 40, D + 40); g.rect(20, 20, W, D, "bend"); g.dimh(0, W + 40, 0, -25); g.dimv(0, D + 40, 0, -25)
pts = [(20 + x, 10) for x in range(40, int(W), 150)] + [(20 + x, D + 30) for x in range(40, int(W), 150)] + [(10, 20 + y) for y in range(40, int(D), 144)] + [(W + 30, 20 + y) for y in range(40, int(D), 144)]
g.holes(pts, 4.5, "%d × Ø4,5 vít M4 trên mép" % len(pts)); g.circ(60, 60, 6.5); g.text(70, 55, "Ø6,5 cọc nối đất nắp", 8); rows.append(g.save())
# ---- GD-03 san dieu khien, GD-09 san sau
for ma, no, ten, vl, ghi, refs in (("GD-03-san-dieu-khien", 20, "Sàn khoang điều khiển (z = %d), mép gấp 15 mm" % d.ZC, "Thép tấm mạ kẽm 1,5 mm", ["Bắt lên 4 ke góc ở vách trái/phải; nối đất bằng dây bện.", "Lỗ trụ bo C và XT1: theo linh kiện thật.", "Cắt 2 lỗ luồn cáp 60 × 30 ở mép sau, lắp viền cao su."], ((21, "bo C 220×160"), (22, "XT1"))),
                                   ("GD-09-san-sau", 40, "Sàn sau (z = %d) đỡ bo đo áp SD" % d.ZS, "Thép tấm mạ kẽm 2 mm", ["Bắt lên 2 ke ở mặt sau + 2 trụ đứng từ nóc kênh.", "5 lỗ trụ M3 bo SD: theo file layout của phiên phần cứng.", "Phủ tấm lót GD-11 trước khi lắp bo."], ((41, "bo SD 230×104"),))):
    b = blk(no)[0]; g = Dwg(ma, ten, vl, 1, b[6], b[7], ghi); g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22)
    for bn, nm in refs:
        c = blk(bn)[0]; g.rect(c[3] - b[3], c[4] - b[4], c[6], c[7], "ref"); g.text(c[3] - b[3] + 4, c[4] - b[4] + 6, nm, 8)
    rows.append(g.save())
# ---- GD-04 noc kenh gio (tam sau)
b = [q for q in blk(6) if q[5] == d.ZR2 - 2 and q[8] == 2][0]
g = Dwg("GD-04-noc-kenh-gio", "Nóc kênh gió, tấm sau ở cao độ %d (đỡ tầng khí cụ)" % d.ZR2, "Thép tấm mạ kẽm 2 mm; mép gấp xuống 15 mm hai bên, dán gioăng xốp kín khí", 1, b[6], b[7], ["Ranh giới giữa kênh gió bẩn (dưới) và khoang điện tử sạch (trên): mọi lỗ phải kín (ốc siết cáp IP54, đai ốc tán kín).", "Các tấm nóc nửa trước (cao độ %d: trước tản nhiệt 432 × %d — đỡ bo PD và khí cụ phía bus, hai bên 26 × %d, sau tản nhiệt 432 × %d) và vách bậc đứng 432 × %d: cắt theo kích thước, cùng vật liệu, chưa vẽ riêng." % (d.ZR, d.Y_HS - 40, d.HSL, d.Y_BAC - 2 - d.Y_HS - d.HSL, d.ZR2 - d.ZR + 2), "Lỗ bắt cầu chì, Hall, điện trở: theo linh kiện thật."])
g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22)
for c in blk(8): g.circ(c[3] - b[3] + 17, c[4] - b[4] + 12, 32.5)
g.text(180, 40, "4 × Ø32,5 ốc siết cáp M32 (dây cuộn cảm)", 7); g.text(20, 262, "Lỗ bắt contactor pack, cầu chì, Hall: chờ kích thước linh kiện thật", 7)
for no in (30, 33, 32, 5):
    for c in blk(no):
        if c[4] < b[4] - 20: continue
        y0 = max(c[4] - b[4], 0); g.rect(c[3] - b[3], y0, c[6], c[7] - (y0 - (c[4] - b[4])), "ref"); g.text(c[3] - b[3] + 3, y0 + 4, "(%d)" % no, 7)
rows.append(g.save())
# ---- GD-05 tam cach dien duoi bo luc
bs = blk(15)
g = Dwg("GD-05-tam-cach-dien-bo-luc", "Tấm cách điện phủ nóc kênh trước, dưới bo PD và khí cụ phía bus", "FR-4 hoặc polycarbonate V-0 dày 2 mm, CTI ≥ 175, chịu ≥ 105 °C", 1, bs[0][6], bs[0][7], ["10 lỗ trụ nhựa M3 đỡ bo PD: theo file layout rb-dcdc-pd của phiên phần cứng — CHƯA chép toạ độ vào đây.", "Lỗ bắt contactor bus, điện trở, đế cầu chì dây đo: theo linh kiện thật."])
g.rect(0, 0, bs[0][6], bs[0][7]); g.dimh(0, bs[0][6], 0, -18); g.dimv(0, bs[0][7], 0, -22)
for no in (10, 32, 34, 35, 43, 33):
    for c in blk(no):
        if c[4] + c[7] <= bs[0][4] + bs[0][7] and c[5] < d.ZB + 5: g.rect(c[3] - bs[0][3], c[4] - bs[0][4], c[6], c[7], "ref"); g.text(c[3] - bs[0][3] + 3, c[4] - bs[0][4] + 4, "(%d)" % no, 7)
rows.append(g.save())
# ---- GD-06 thanh cai trong mo-dun (TC1-TC4) va thanh cai bus (TCB)
P = lambda no, i: blk(no)[i]
def tc(a, b_): return int(round((abs(a[3] + a[6] / 2 - b_[3] - b_[6] / 2) + abs(a[4] + a[7] / 2 - b_[4] - b_[7] / 2) + abs(a[5] + a[8] - b_[5] - b_[8]) + 30) / 5.0) * 5)
LTC = [("TC1  FP+ → KP+", tc(P(31, 2), P(32, 2)), 9.0, 9.0), ("TC2  KP+ → J2 PACK+", tc(P(32, 2), P(51, 0)), 9.0, 11.0), ("TC3  FP− → KP−", tc(P(31, 3), P(32, 3)), 9.0, 9.0), ("TC4  KP− → J2 PACK−", tc(P(32, 3), P(51, 0)), 9.0, 11.0)]
g = Dwg("GD-06-thanh-cai-mo-dun", "Thanh đồng TC1–TC4 trong mô-đun (chiều dài trải ƯỚC LƯỢNG, CHƯA có vị trí uốn)", "Đồng E-Cu 25 × 4 mm mạ thiếc; bọc co nhiệt ≥ 2 kV trừ 25 mm hai đầu", "mỗi loại 1", max(l for _, l, _, _ in LTC), 50 * len(LTC) + 20, ["Tiết diện 100 mm² cho 150 A: chọn theo trí nhớ, chưa tra tiêu chuẩn.", "Chiều dài = đường vuông góc giữa tâm hai khối + 30 mm; PHẢI đo lại khi lắp thử.", "Lỗ đầu cầu chì và đầu contactor pack: vẽ tạm Ø9, theo linh kiện thật (kích thước cọc contactor 250 A chưa có). Đầu J2: Ø11 (M10)."])
for i, (ten, L, h1, h2) in enumerate(LTC):
    y = 20 + 50 * i; g.rect(0, y, L, 25); g.circ(12.5, y + 12.5, h1); g.circ(L - 12.5, y + 12.5, h2); g.dimh(0, L, y, -8); g.text(34, y + 8, ten, 8)
rows.append(g.save())
LB = t.ZB1 - t.ZB0
g = Dwg("GD-07-thanh-cai-bus", "Thanh cái bus DC chung: thanh đứng Tủ 1 (trên, 2 cái) và Tủ 2 (dưới, 2 cái)", "Đồng E-Cu 30 × 5 mm mạ thiếc; bọc co nhiệt ≥ 2 kV trừ vùng lỗ", "2 + 2", LB, 150, ["Đầu trái hình = đầu dưới thanh (cao độ %d trong tủ)." % t.ZB0, "4 lỗ Ø9 nhánh mô-đun (M8) theo cao độ cọc mặt sau từng mô-đun + 8 lỗ chờ Ø6,6 + 2 lỗ Ø11 đầu trên nối thanh ngang — VỊ TRÍ LỖ CHỐT KHI CÓ TỦ THẬT.", "LỖ CHỜ: 2 lỗ Ø6,6 (M6) cách mỗi lỗ nhánh 40 mm về hai phía, để sau này gắn đế cầu chì nhánh nếu phép kiểm I²t của phiên phần cứng không đạt. Bước 40 mm là GIÁ TRỊ TẠM, chưa có mã đế cầu chì; không dùng thì để trống.", "Thanh ngang nối 2 tủ: cùng tiết diện, dài %d (DC+) và %d (DC−) mm, 2 lỗ Ø11 mỗi đầu — chưa vẽ riêng." % (t.XB["p2"] + 30 - t.XB["p1"], t.XB["n2"] + 30 - t.XB["n1"])])
for k, (ten, u0, du) in enumerate((("Tủ 2 (DC→DC)", 6, t.DC_U), ("Tủ 1 (AC→DC)", 2, t.AC_U))):
    y = 90 * k; g.rect(0, y, LB, 30); g.dimh(0, LB, y, -14)
    zs = [t.zu(u0 + du * i) + (275 if k == 1 else d.ZJ + 32) - t.ZB0 for i in range(4)]
    for z in zs:
        g.circ(z, y + 15, 9)
        for dz in (-40, 40): g.circ(z + dz, y + 15, 6.6)
    for x in (LB - 25, LB - 75): g.circ(x, y + 15, 11)
    g.text(0, y + 52, "%s: lỗ nhánh Ø9 cách đầu dưới %s mm (mỗi lỗ kèm 2 lỗ chờ Ø6,6 ở ±40); 2 lỗ Ø11 cách đầu trên 25 và 75" % (ten, ", ".join("%d" % z for z in zs)), 9)
rows.append(g.save())
# ---- GD-08 tan nhiet (cung chi tiet voi GC-07 cua AC->DC, khac lo bat mo-dun)
b = blk(3)[0]
g = Dwg("GD-08-tan-nhiet", "Tản nhiệt: đế nhôm %d × %d × %d, cánh ghép 85 × 1,5 × %d, khe 3,0 (phôi chung với GC-07 của AC→DC)" % (d.HSW, d.HSL, d.HS_BASE, d.HS_FIN), "Nhôm 6063-T5; mặt lắp mô-đun phay phẳng ≤ 0,05 mm / 100 mm, Ra ≤ 1,6", 1, b[6], b[7] + 140, ["Cùng đế và cánh với GC-07 của AC→DC; CHỈ KHÁC số và vị trí lỗ bắt mô-đun.", "Yêu cầu: trở nhiệt ≤ 0,03 K/W ở 0,2 m³/s.", "8 lỗ ren M5 sâu 10: mỗi mô-đun 4 lỗ ở (±25; ±55) quanh tâm mô-đun — số phiên phần cứng đọc từ ảnh bản vẽ datasheet, CHƯA AI ĐO LẠI; đối chiếu bản vẽ hãng trước khi khoan.", "Hai mô-đun cách tâm 90 mm, nằm giữa đế: nhiệt tập trung, xem lam-mat/03-lam-mat.md."])
g.rect(0, 140, b[6], b[7]); g.dimh(0, b[6], 140, -14); g.dimv(140, 140 + b[7], 0, -22); g.text(6, 140 + b[7] - 14, "MẶT ĐẾ (nhìn từ trên)", 9)
for cx in d.MODX:
    cx -= b[3]; g.rect(cx - d.MD / 2, 140 + b[7] / 2 - d.MW / 2, d.MD, d.MW, "ref"); g.holes([(cx + a, 140 + b[7] / 2 + c) for a in (-25, 25) for c in (-55, 55)], 4.2)
g.text(100, 140 + b[7] - 30, "8 × M5 sâu 10 bắt %d mô-đun bán dẫn %g × %g (cách tâm %g)" % (d.NMOD, d.MD, d.MW, d.MOD_PITCH), 8)
for cx in d.MODX: g.circ(cx - b[3] + 45, 140 + b[7] / 2, 4.2)
g.text(80, 140 + 6, "%d × M4 sâu 8: NTC đầu cốt (cạnh mỗi mô-đun)" % d.NMOD, 8); g.rect(0, 105, b[6], 15)
n = 85; pitch = (b[6] - 1.5) / (n - 1)
for i in range(n): g.rect(i * pitch, 15, 1.5, 90)
g.dimv(15, 105, 0, -22); g.text(6, 2, "MẶT CẮT NGANG: 85 cánh dày 1,5, bước %.2f, cao %d" % (pitch, d.HS_FIN), 8); rows.append(g.save())
# ---- GD-10 tai rack 8U
HU = 8 * 44.45
g = Dwg("GD-10-tai-rack-8U", "Tai rack 19 inch cao 8U (2 cái, trái/phải đối xứng), trải phẳng", "Thép tấm 3 mm, sơn hoặc mạ", 2, 61.3, HU, ["Gấp 90°: cánh 21,3 ra mặt trước, cánh 40 bắt vào vách bên.", "Lỗ rack: trong mỗi U (44,45) lỗ ở 6,35 / 22,225 / 38,1 — GHI THEO TRÍ NHỚ về EIA-310, đối chiếu tiêu chuẩn và tủ thật trước khi gia công.", "Cùng chiều cao với tai rack của AC→DC (8U); đối chiếu để dùng chung một chi tiết.", "Tai chỉ giữ; mô-đun ~87 kg nằm trên ray đỡ."])
g.rect(0, 0, 61.3, HU); g.line(21.3, 0, 21.3, HU); g.dimh(0, 21.3, 0, -18); g.dimh(21.3, 61.3, 0, -18); g.dimv(0, HU, 0, -22)
g.holes([(8.75, 44.45 * u + o) for u in range(8) for o in (6.35, 38.1)], 7.0, "16 × Ø7"); g.holes([(45, y) for y in (30, 120, HU - 120, HU - 30)], 4.5, "4 × Ø4,5 bắt vách bên"); rows.append(g.save())
# ---- GD-11 tam do cau chi, GD-12 tam lot bo S
b = blk(30)[0]
g = Dwg("GD-11-tam-do-cau-chi", "Tấm đỡ 4 cầu chì DC (FB+, FB−, FP+, FP−)", "GPO-3 (UPGM 203) dày 6 mm, CTI ≥ 600", 1, b[6], b[7], ["Bắt lên nóc kênh GD-04 bằng 4 vít M5 chìm ở 4 góc (cách mép 10).", "Lỗ bắt đế cầu chì: CHƯA khoan — theo đế cầu chì thật.", "Giữa hai cầu chì kề nhau có thể chênh tới 880 V: khe thân–thân trong mô hình 30 mm; cần vách ngăn nếu đầu cực hở."])
g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22); g.holes([(10, 10), (b[6] - 10, 10), (10, b[7] - 10), (b[6] - 10, b[7] - 10)], 5.5)
for c in blk(31): g.rect(c[3] - b[3], c[4] - b[4], c[6], c[7], "ref")
rows.append(g.save())
b = blk(42)[0]
g = Dwg("GD-12-tam-lot-bo-S", "Tấm lót cách điện dưới bo đo áp S", "FR-4 hoặc polycarbonate UL 94 V-0 dày 1 mm, CTI ≥ 175", 1, b[6], b[7], ["Rộng hơn mép bo 4 mm mỗi phía.", "Lỗ trụ: theo file PCB bo S."])
g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22); rows.append(g.save())
# ---- GD-13 tam coc pack + nap che (ngan ra pack cua Tu 2)
PWD, PHT = 400.0, 220.0
g = Dwg("GD-13-tam-coc-pack", "Tấm cọc ra pack XP1–XP4 (ngăn ra pack, Tủ 2) và nắp che trong suốt", "Tấm cọc: GPO-3 dày 10 mm, CTI ≥ 600. Nắp che: polycarbonate V-0 dày 4 mm, cùng biên dạng, bắt 4 trụ cao 60", 1, PWD, PHT, ["8 cọc M10 đồng thau xuyên tấm: hàng trên là cực +, hàng dưới là cực −; hai cực của một kênh cách nhau 90, hai kênh cách nhau 90.", "Khoảng cách này là GIÁ TRỊ THIẾT KẾ (≥ 60 mm không khí giữa hai cọc khác cực), chưa đối chiếu tiêu chuẩn.", "Nắp che có công tắc liên động (2 tiếp điểm) nối vào vòng dừng khẩn; nhãn kênh và cực khắc trên tấm.", "Cáp pack ra phía dưới qua ốc siết cáp M40 trên tấm đáy ngăn (chưa vẽ)."])
g.rect(0, 0, PWD, PHT); g.dimh(0, PWD, 0, -18); g.dimv(0, PHT, 0, -22)
for n in range(4):
    x = 65 + 90 * n; g.holes([(x, 155), (x, 65)], 10.5); g.text(x - 22, 175, "XP%d+" % (n + 1), 9); g.text(x - 22, 40, "XP%d−" % (n + 1), 9)
g.holes([(15, 15), (PWD - 15, 15), (15, PHT - 15), (PWD - 15, PHT - 15)], 6.5, "4 × Ø6,5 trụ nắp che"); g.dimh(65, 155, 65, -30); g.dimv(65, 155, 65, -30); rows.append(g.save())
# ---- GD-14 nap che thanh cai
g = Dwg("GD-14-nap-che-thanh-cai", "Nắp che thanh cái bus (4 tấm: trước và sau, mỗi tủ)", "Polycarbonate UL 94 V-0 dày 3 mm", 4, LB + 40, 150, ["Tấm phía mô-đun khoét 4 cửa 60 × 40 cho cáp nhánh, vị trí theo GD-07 (chưa vẽ).", "Dán nhãn cảnh báo 880 V DC và thời gian chờ xả tụ."])
g.rect(0, 0, LB + 40, 150); g.dimh(0, LB + 40, 0, -18); g.dimv(0, 150, 0, -22); g.holes([(10, 10), (10, 140), (LB + 30, 10), (LB + 30, 140), ((LB + 40) / 2, 10), ((LB + 40) / 2, 140)], 5.5, "6 × Ø5,5"); rows.append(g.save())
with open(os.path.join(gc_lib.OUT, "danh-muc-chi-tiet.csv"), "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Ma ban ve", "Ten chi tiet", "Vat lieu", "So luong (1 mo-dun hoac ca tu)"]); w.writerows(rows)
    for r in (("(mua san)", "Ray do rack 19 inch chiu >= 100 kg, sau >= 860", "", "2 / mo-dun"), ("(mua san)", "Oc siet cap M25 IP54", "", "4 / mo-dun"), ("(mua san)", "Tru cach dien M8 >= 1,5 kV do thanh cai bus", "", "~16"), ("(mua san)", "Ong co nhiet >= 2 kV", "", "~20 m"), ("(chua ve)", "Vach dan gio 2 ben tan nhiet, 3 tam noc nho, khung tam loc, tay nam, ke goc", "", "")): w.writerow(r)
print("da ve %d chi tiet" % len(rows))
