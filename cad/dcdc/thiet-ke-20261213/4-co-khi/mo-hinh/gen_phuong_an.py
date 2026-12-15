"""gen_phuong_an.py - hinh so sanh 3 phuong an bo tri tu (viec 1). Chay bang Python cua KiCad (co PIL), dung o bat ky dau.
Moi kich thuoc la THAM SO TAM (xem 01-phuong-an-bo-tri.md muc 2). Ra: ../ban-ve/phuong-an-bo-tri.png"""
import os
from PIL import Image, ImageDraw, ImageFont
here = os.path.dirname(os.path.abspath(__file__))
U = 44.45                       # mm / 1U (theo tri nho ve EIA-310, chua doi chieu)
RACK_W, RACK_H, RACK_U, Z0 = 800.0, 2000.0, 42, 90.0   # tu rack 42U rong 800 (gia dinh), chan de 90
S = 0.36                        # px / mm
K = 2
CW, CH = 1900, 1010
im = Image.new("RGB", (CW * K, CH * K), "white"); dr = ImageDraw.Draw(im)
def font(s, b=False):
    try: return ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", int(s * K))
    except Exception: return ImageFont.load_default()
def rect(x, y, w, h, fill=None, ol="#222", lw=1): dr.rectangle([x * K, y * K, (x + w) * K, (y + h) * K], fill=fill, outline=ol, width=int(lw * K))
def text(x, y, s, sz=11, col="#111", b=False, anchor="l"):
    f = font(sz, b); w = dr.textlength(s, font=f) / K
    dr.text(((x - (w / 2 if anchor == "m" else w if anchor == "r" else 0)) * K, y * K), s, fill=col, font=f)
C = dict(acdc="#f2c38a", dcdc="#9cc7ee", gop="#d9b3e6", ra="#f4e58c", dk="#a9d6a9", bus="#e6a0a0", trong="#eeeeee", ba="#c9c9cf")
AC = ("AC→DC %d · 8U · ~105 kg", 8, "acdc"); DC = ("DC→DC %d · 7U · ~65 kg (tạm)", 7, "dcdc")
PA = [
 ("PA-1 (ĐỀ XUẤT): mỗi kênh DC→DC một mô-đun rack riêng", [
   ("Tủ 1 — AC→DC", [("Chân / trống 2U", 2, "trong")] + [AC] * 4 + [("Thanh cái bus DC chung + cầu chì nhánh · 4U", 4, "bus"), ("Trống 4U", 4, "trong")]),
   ("Tủ 2 — DC→DC + ra pack", [("Ngăn ra pack 1–4 + giám sát cách điện · 6U", 6, "ra")] + [DC] * 4 + [("Điều khiển trạm, 24 V, rơ-le E-STOP · 4U", 4, "dk"), ("Trống 4U", 4, "trong")])]),
 ("PA-2: gộp DC→DC vào chung vỏ với AC→DC", [
   ("Tủ 1 — kênh 1, 2", [("Ngăn ra pack 1–2 · 6U", 6, "ra"), ("AC→DC + DC→DC %d · 13U · ~165 kg", 13, "gop"), ("AC→DC + DC→DC %d · 13U · ~165 kg", 13, "gop"), ("Thanh cái bus DC chung · 4U", 4, "bus"), ("Điều khiển trạm · 4U", 4, "dk"), ("Trống 2U", 2, "trong")]),
   ("Tủ 2 — kênh 3, 4", [("Ngăn ra pack 3–4 · 6U", 6, "ra"), ("AC→DC + DC→DC %d · 13U · ~165 kg", 13, "gop"), ("AC→DC + DC→DC %d · 13U · ~165 kg", 13, "gop"), ("Thanh cái bus DC chung · 4U", 4, "bus"), ("Trống 6U", 6, "trong")])]),
 ("PA-3: một khối DC→DC 4 kênh", [
   ("Tủ 1 — AC→DC", [("Chân / trống 2U", 2, "trong")] + [AC] * 4 + [("Thanh cái bus DC chung + cầu chì nhánh · 4U", 4, "bus"), ("Trống 4U", 4, "trong")]),
   ("Tủ 2 — DC→DC + ra pack", [("Ngăn ra pack 1–4 + giám sát cách điện · 6U", 6, "ra"), ("Khối DC→DC 4 kênh · ~22U · ~230 kg (tạm)", 22, "dcdc"), ("Điều khiển trạm, 24 V, rơ-le E-STOP · 4U", 4, "dk"), ("Trống 10U", 10, "trong")])]),
]
text(20, 12, "RB — BỐ TRÍ TỦ CHO TẦNG DC→DC: 3 PHƯƠNG ÁN (nhìn từ mặt trước) — bản nháp 13/12/2026, kích thước DC→DC là giả định tạm, cần kỹ sư cơ khí duyệt", 14, b=True)
x0 = 30
for ten, racks in PA:
    text(x0, 48, ten, 12.5, b=True)
    gy = 120 + RACK_H * S
    # bien ap (chung cho ca 3 phuong an): 250 kVA 4 thu cap, khoang rieng ben trai
    bw, bh = 150, 1500 * S
    rect(x0, gy - bh, bw, bh, C["ba"]); text(x0 + bw / 2, gy - bh + 8, "Khoang biến áp", 10, b=True, anchor="m")
    for i, s in enumerate(("250 kVA", "4 thứ cấp", "~1 t (chưa có số)", "gió riêng", "+ áp-tô-mát,", "chống sét")): text(x0 + bw / 2, gy - bh + 26 + 14 * i, s, 9.5, anchor="m")
    x = x0 + bw + 8; n = 0
    for rten, items in racks:
        rw = RACK_W * S * 0.72
        rect(x, gy - RACK_H * S, rw, RACK_H * S, "#fafafa", lw=2); text(x + rw / 2, gy - RACK_H * S - 18, rten, 10.5, b=True, anchor="m")
        z = Z0; tot = 0
        for lab, u, col in items:
            h = u * U
            if "%d" in lab: n += 1; lab = lab % ((n - 1) % 4 + 1 if col != "gop" else n)
            rect(x + 14, gy - (z + h) * S, rw - 28, h * S, C[col])
            parts = lab.split(" · ")
            if h * S > 30:
                for j, p in enumerate(parts): text(x + rw / 2, gy - (z + h) * S + h * S / 2 - 7 * len(parts) + 14 * j, p, 9.5, anchor="m", b=(j == 0))
            else: text(x + rw / 2, gy - (z + h) * S + h * S / 2 - 6, parts[0] if len(lab) > 34 else lab, 8.5, anchor="m")
            z += h; tot += u
        assert tot <= RACK_U, (rten, tot)
        x += rw + 8
    x0 += 630
# chu thich
ly = 120 + RACK_H * S + 22
for s in ("Tủ rack 19 inch 42U, giả định rộng 800 × sâu 1200 × cao 2000. Gió: vào mặt trước từng mô-đun (có lọc) → kênh tản nhiệt kín → ra mặt sau tủ. Dây lực và thanh cái ở mặt sau; CAN, 24 V, E-STOP ở mặt trước.",
          "Màu: cam = AC→DC (đã thiết kế, 440 × 840 × 355), xanh = DC→DC, tím = mô-đun gộp, đỏ nhạt = bus DC 880 V chung, vàng = ngăn ra pack, xanh lá = điều khiển, xám = biến áp cách ly 50 Hz (ngoài tủ rack).",
          "Số U, kg của DC→DC và của biến áp là ƯỚC LƯỢNG TẠM (chưa có đầu vào từ phiên hệ thống / phần cứng, chưa có số nhà chế tạo biến áp). Hình không vẽ đúng tỉ lệ bề rộng."):
    text(30, ly, s, 10.5); ly += 17
out = os.path.join(here, "..", "ban-ve", "phuong-an-bo-tri.png"); im.save(out); print(os.path.abspath(out))
