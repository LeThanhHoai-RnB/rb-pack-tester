"""gen_banve.py - ban ve 3 hinh chieu co kich thuoc + hinh phoi canh (PNG, SVG) tu vo_data.py (mo-dun) hoac tu_data.py (ca tu).
Chay bang Python cua KiCad (co PIL):  python gen_banve.py vo | tu      Ra: ../ban-ve/<FILE>-3-hinh-chieu.png/.svg, <FILE>-phoi-canh.png, khoi-luong-<kieu>.csv"""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here)
from PIL import Image, ImageDraw, ImageFont
kieu = sys.argv[-1] if sys.argv[-1] in ("vo", "tu") else "vo"
d = __import__(kieu + "_data"); OUT = os.path.join(here, "..", "ban-ve")
S = 1.0 if kieu == "vo" else 0.36          # don vi ve / mm
K = 2
W, D, H = d.W * S, d.D * S, d.H * S
TX, TY = 90, 100; FX, FY = 90, TY + D + 150; SX, SY = 90 + W + 130, FY
LX = max(SX + D + 110, TX + W + 130) if kieu == "vo" else TX + W + 60
CW = int(LX + 700); CH = int(FY + H + 90); rows, tot = d.khoi_luong()
if kieu == "tu": LX = SX + D + 100; CW = int(max(TX + W + 60, LX + 700)); CH = int(max(FY + H + 90, 0))
CH = max(CH, int((TY if kieu == "vo" else FY) + 40 + 17 * len(rows) + 190))
im = Image.new("RGB", (CW * K, CH * K), "white"); dr = ImageDraw.Draw(im); svg = []
def font(s, b=False):
    try: return ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", int(s * K))
    except Exception: return ImageFont.load_default()
def hexc(c): return "#%02x%02x%02x" % tuple(int(255 * (0.55 + 0.45 * v)) for v in c)
def rect(x, y, w, h, fill=None, ol="#222", lw=1.0):
    dr.rectangle([x * K, y * K, (x + w) * K, (y + h) * K], fill=fill, outline=ol, width=max(1, int(lw * K)))
    svg.append('<rect x="%.1f" y="%.1f" width="%.1f" height="%.1f" fill="%s" stroke="%s" stroke-width="%.1f"/>' % (x, y, w, h, fill or "none", ol, lw))
def line(x1, y1, x2, y2, col="#222", lw=1.0):
    dr.line([x1 * K, y1 * K, x2 * K, y2 * K], fill=col, width=max(1, int(lw * K))); svg.append('<line x1="%.1f" y1="%.1f" x2="%.1f" y2="%.1f" stroke="%s" stroke-width="%.1f"/>' % (x1, y1, x2, y2, col, lw))
def text(x, y, s, sz=11, col="#111", b=False, anchor="l"):
    f = font(sz, b); w = dr.textlength(s, font=f) / K
    xx = x - (w / 2 if anchor == "m" else w if anchor == "r" else 0)
    dr.text((xx * K, y * K), s, fill=col, font=f)
    svg.append('<text x="%.1f" y="%.1f" font-family="Arial" font-size="%g" fill="%s"%s>%s</text>' % (xx, y + sz, sz, col, ' font-weight="bold"' if b else "", s.replace("&", "&amp;").replace("<", "&lt;")))
def dimh(x1, x2, y, s): line(x1, y, x2, y, "#c00"); line(x1, y - 6, x1, y + 6, "#c00"); line(x2, y - 6, x2, y + 6, "#c00"); text((x1 + x2) / 2, y - 15, s, 12, "#c00", True, "m")
def dimv(x, y1, y2, s): line(x, y1, x, y2, "#c00"); line(x - 6, y1, x + 6, y1, "#c00"); line(x - 6, y2, x + 6, y2, "#c00"); text(x - 8, (y1 + y2) / 2 - 7, s, 12, "#c00", True, "r")
def top(x, y, dx, dy): return TX + x * S, TY + D - (y + dy) * S, dx * S, dy * S
def front(x, z, dx, dz): return FX + x * S, FY + H - (z + dz) * S, dx * S, dz * S
def side(y, z, dy, dz): return SX + y * S, SY + H - (z + dz) * S, dy * S, dz * S
text(20, 14, d.TEN + " — 3 hình chiếu, %s — bản nháp 13/12/2026, cần kỹ sư cơ khí duyệt" % ("1 đơn vị vẽ = 1 mm" if S == 1 else "tỉ lệ thu nhỏ"), 14, b=True)
text(TX, TY - 40, "HÌNH CHIẾU BẰNG (nhìn từ trên, bỏ nắp) — mặt trước ở phía dưới", 12, b=True)
text(FX, FY - 40, "HÌNH CHIẾU ĐỨNG (nhìn từ mặt trước)", 12, b=True); text(SX, SY - 40, "HÌNH CHIẾU CẠNH (nhìn từ bên phải) — mặt trước ở bên trái", 12, b=True)
rect(TX, TY, W, D, "#fbfbfb", lw=2); rect(FX, FY, W, H, "#fbfbfb", lw=2); rect(SX, SY, D, H, "#fbfbfb", lw=2)
VIEN = (20, 40) if kieu == "vo" else ()       # san thep: chi ve vien tren hinh chieu bang
clip = lambda y, dy: (max(y, 0), dy if y >= 0 else dy + y)
for b in sorted(d.B, key=lambda b: b[5] + b[8]):
    y, dy = clip(b[4], b[7]); rect(*top(b[3], y, b[6], dy), fill=None if b[0] in VIEN else hexc(d.MAU[b[2]]), lw=0.8)
for b in sorted(d.B, key=lambda b: -b[4]): rect(*front(b[3], b[5], b[6], b[8]), fill=hexc(d.MAU[b[2]]), lw=0.8)
for b in sorted(d.B, key=lambda b: b[3]):
    y, dy = clip(b[4], b[7]); rect(*side(y, b[5], dy, b[8]), fill=hexc(d.MAU[b[2]]), lw=0.8)
seen = set()
for no, ten, nhom, x, y, z, dx, dy, dz, kg in d.B:
    if no not in VIEN and dx * S > 14 and dy * S > 10 and (no, "t") not in seen or (kieu == "vo" and no not in VIEN and dx > 30 and dy > 30):
        text(TX + (x + dx / 2) * S, TY + D - (max(y, 0) + dy / 2) * S - 7, str(no), 10, "#000", True, "m"); seen.add((no, "t"))
    if (no, "f") not in seen and dx * S > 12 and dz * S > 9: text(FX + (x + dx / 2) * S, FY + H - (z + dz / 2) * S - 7, str(no), 10, "#000", True, "m"); seen.add((no, "f"))
    if (no, "s") not in seen and dy * S > 12 and dz * S > 9: text(SX + (max(y, 0) + dy / 2) * S, SY + H - (z + dz / 2) * S - 7, str(no), 10, "#000", True, "m"); seen.add((no, "s"))
dimh(TX, TX + W, TY + D + 55, "%d" % d.W); dimv(TX - 30, TY, TY + D, "%d" % d.D)
dimh(FX, FX + W, FY + H + 40, "%d" % d.W); dimv(FX - 30, FY, FY + H, "%d" % d.H); dimh(SX, SX + D, SY + H + 40, "%d" % d.D)
if kieu == "vo":
    for b in [b for b in d.B if b[0] == 1]:
        xx = TX + b[3] + 60; line(xx, TY + D + 30, xx, TY + D + 8, "#1565c0", 2); line(xx - 5, TY + D + 16, xx, TY + D + 8, "#1565c0", 2); line(xx + 5, TY + D + 16, xx, TY + D + 8, "#1565c0", 2)
    text(TX + W + 20, TY + D + 10, "GIÓ VÀO (mặt trước, qua lưới lọc) → cánh tản nhiệt → cuộn cảm → ra mặt sau", 11, "#1565c0", True)
    vx, vz, vw, vh = d.VENT; rect(TX + vx, TY - 6, vw, 6, fill="#888"); text(TX + vx + vw / 2, TY - 22, "cửa thoát kênh gió (đục lỗ)", 10, "#444", anchor="m")
    for z, s in ((d.ZR, "nóc kênh gió z = %d" % d.ZR), (d.ZB, "mặt bo lực z = %d" % d.ZB), (d.ZC, "sàn điều khiển / sàn sau z = %d" % d.ZC)):
        line(SX, SY + H - z, SX + D, SY + H - z, "#c00", 0.5); text(SX + D + 6, SY + H - z - 7, s, 10, "#c00")
    dimh(TX + d.X0, TX + d.X0 + d.PW, TY + D - d.Y0 + 22, "bo lực: %d" % d.PW)
else:
    for xr, s in ((0, "KHOANG BIẾN ÁP"), (d.X1, "TỦ 1 — AC→DC"), (d.X2, "TỦ 2 — DC→DC")): text(FX + xr * S + 6, FY + 4, s, 11, "#333", True)
    text(TX, TY + D + 70, "MẶT TRƯỚC: gió vào, lối rút mô-đun (trống ≥ 1200). MẶT SAU: gió ra, cáp lực, thanh cái (trống ≥ 800).", 11, "#1565c0", True)
lx, ly = LX, (70 if kieu == "vo" else FY - 20)
text(lx, ly, "Số   Tên khối", 11, b=True); text(lx + 560, ly, "SL", 11, b=True); text(lx + 640, ly, "kg", 11, b=True, anchor="r"); ly += 20
for no, ten, n, m in rows:
    text(lx, ly, "%d" % no, 10.5, b=True); text(lx + 32, ly, ten[:92], 10.5); text(lx + 560, ly, "%d" % n, 10.5); text(lx + 640, ly, "%.1f" % m, 10.5, anchor="r"); ly += 17
line(lx, ly + 2, lx + 650, ly + 2); text(lx + 32, ly + 6, "TỔNG ƯỚC TÍNH (±15 %)", 11, b=True); text(lx + 640, ly + 6, "%.0f kg" % tot, 11, b=True, anchor="r"); ly += 34
ghi = ("Khối là HỘP BAO GIỮ CHỖ; kích thước linh kiện thật lấy theo datasheet khi chọn mã. Dây, cáp, thanh cái trong mô-đun chưa vẽ.",
       "Màu: cam = mạch lực, nâu = cuộn cảm, xám = tản nhiệt/điện trở, xanh lá = điều khiển, xanh dương = quạt, vàng = cách điện.",
       "Đang vẽ %d mô-đun bán dẫn, %d cuộn cảm (phương án B, ±150 A — đã chốt 13/12/2026; mã linh kiện chưa duyệt)." % (d.NMOD, d.NL)) if kieu == "vo" else (
       "Kích thước tủ rack và biến áp là GIẢ ĐỊNH; cửa và vách tủ không vẽ. Cáp nhánh từ thanh cái tới mô-đun chưa vẽ.",
       "Tủ 1: %d kg; Tủ 2: %d kg (không kể cửa, vách, cáp)." % (sum(b[9] for b in d.B if d.X1 <= b[3] < d.X2), sum(b[9] for b in d.B if b[3] >= d.X2)))
for s in ghi: text(lx, ly, s, 10.5); ly += 17
im.save(os.path.join(OUT, d.FILE + "-3-hinh-chieu.png"))
open(os.path.join(OUT, d.FILE + "-3-hinh-chieu.svg"), "w", encoding="utf-8").write('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 %d %d" width="%d" height="%d"><rect width="100%%" height="100%%" fill="white"/>%s</svg>' % (CW, CH, CW, CH, "\n".join(svg)))
with open(os.path.join(OUT, "khoi-luong-%s.csv" % kieu), "w", encoding="utf-8-sig") as f:
    f.write("So,Ten khoi,So luong,Khoi luong uoc tinh [kg]\n" + "".join('%d,"%s",%d,%.1f\n' % r for r in rows) + ',"TONG",,%.1f\n' % tot)
# ---------------- phoi canh (truc do, nhin tu truoc - phai - tren; thuat toan hoa si: ve khoi xa truoc)
import math
A = math.radians(30); P = 0.9 if kieu == "vo" else 0.33
def pj(x, y, z): return ((x - (-y) * 0.0) * 1.0, 0)   # placeholder
def pr(x, y, z):        # x sang phai-xuong, y (chieu sau) sang trai... -> dung truc do: x -> phai, y -> phai-len (lui xa), z -> len
    return (x * math.cos(A) + y * math.cos(A)) * P, (x * math.sin(A) - y * math.sin(A)) * P - z * P
pts = [pr(x, y, z) for x in (0, d.W) for y in (-12, d.D) for z in (0, d.H)]
mnx, mxx, mny, mxy = min(p[0] for p in pts), max(p[0] for p in pts), min(p[1] for p in pts), max(p[1] for p in pts)
IW, IH = int(mxx - mnx + 120), int(mxy - mny + 150)
ip = Image.new("RGB", (IW * K, IH * K), "white"); di = ImageDraw.Draw(ip)
def Q(x, y, z): u, v = pr(x, y, z); return ((u - mnx + 60) * K, (v - mny + 90) * K)
def shade(c, f): return tuple(int(255 * min(1, (0.45 + 0.55 * v) * f)) for v in c)
def box(x, y, z, dx, dy, dz, c, ol=(40, 40, 40)):
    di.polygon([Q(x, y, z + dz), Q(x + dx, y, z + dz), Q(x + dx, y + dy, z + dz), Q(x, y + dy, z + dz)], fill=shade(c, 1.0), outline=ol)       # mat tren
    di.polygon([Q(x, y, z), Q(x + dx, y, z), Q(x + dx, y, z + dz), Q(x, y, z + dz)], fill=shade(c, 0.86), outline=ol)                            # mat truoc (y nho)
    di.polygon([Q(x + dx, y, z), Q(x + dx, y + dy, z), Q(x + dx, y + dy, z + dz), Q(x + dx, y, z + dz)], fill=shade(c, 0.70), outline=ol)        # mat phai
# khung bao (vo / mat san)
for a, b in (((0, 0, 0), (d.W, 0, 0)), ((d.W, 0, 0), (d.W, d.D, 0)), ((0, 0, 0), (0, d.D, 0)), ((0, d.D, 0), (d.W, d.D, 0)), ((0, d.D, 0), (0, d.D, d.H)), ((d.W, d.D, 0), (d.W, d.D, d.H)), ((0, d.D, d.H), (d.W, d.D, d.H)), ((0, 0, 0), (0, 0, d.H)), ((0, 0, d.H), (0, d.D, d.H))):
    di.line([Q(*a), Q(*b)], fill=(150, 150, 150), width=K)
# thu tu ve: khoi o xa (y lon), ben trai (x nho), thap (z nho) truoc. Sap xep theo quan he che khuat tung cap (topo), du phong bang khoa don gian
bl = [b for b in d.B if not (kieu == "vo" and b[0] in (20, 40, 6)) and not (kieu == "tu" and b[5] > 1900)] if "--day-du" not in sys.argv else list(d.B)
def truoc(a, b):        # True neu a phai ve TRUOC b (a bi b che)
    if a[4] >= b[4] + b[7] - 0.01: return True       # a o sau b
    if a[3] + a[6] <= b[3] + 0.01: return True       # a o ben trai b
    if a[5] + a[8] <= b[5] + 0.01: return True       # a o duoi b
    return False
order = []; rest = bl[:]
while rest:
    for c in rest:
        if all(c is o or truoc(c, o) or not truoc(o, c) for o in rest):
            if all(not (truoc(o, c) and not truoc(c, o)) for o in rest if o is not c): order.append(c); rest.remove(c); break
    else:
        c = max(rest, key=lambda b: b[4] - b[3] - b[5]); order.append(c); rest.remove(c)
for no, ten, nhom, x, y, z, dx, dy, dz, kg in order: box(x, y, z, dx, dy, dz, d.MAU[nhom])
for a, b in (((0, 0, d.H), (d.W, 0, d.H)), ((d.W, 0, d.H), (d.W, d.D, d.H)), ((d.W, 0, 0), (d.W, 0, d.H))): di.line([Q(*a), Q(*b)], fill=(150, 150, 150), width=K)
f = font(13, True); di.text((20 * K, 12 * K), d.TEN + " — PHỐI CẢNH (nhìn từ trước-phải-trên)", fill="#111", font=f)
di.text((20 * K, 34 * K), ("Đã bỏ nắp, sàn điều khiển, sàn sau và nóc kênh gió để thấy bên trong. " if kieu == "vo" else "Không vẽ cửa, vách và nóc tủ. ") + "Hộp bao giữ chỗ — bản nháp 13/12/2026, cần kỹ sư cơ khí duyệt.", fill="#444", font=font(10.5))
di.text((20 * K, 52 * K), "Mặt trước ở phía dưới-trái của hình.", fill="#444", font=font(10.5))
ip.save(os.path.join(OUT, d.FILE + "-phoi-canh.png"))
print("xong", kieu, "tong kg %.1f" % tot, CW, CH, IW, IH)
