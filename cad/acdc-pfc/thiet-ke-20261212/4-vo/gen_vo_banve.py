"""gen_vo_banve.py - ban ve 3 hinh chieu co kich thuoc (PNG + SVG) tu vo_data.py.  Chay bang Python cua KiCad (co PIL), dung trong 4-vo."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here)
from PIL import Image, ImageDraw, ImageFont
import vo_data as d
K = 2; CW, CH = 1960, 1540
im = Image.new("RGB", (CW * K, CH * K), "white"); dr = ImageDraw.Draw(im); svg = []
def font(s, b=False):
    try: return ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", int(s * K))
    except Exception: return ImageFont.load_default()
def hexc(c): return "#%02x%02x%02x" % tuple(int(255 * (0.55 + 0.45 * v)) for v in c)
def rect(x, y, w, h, fill=None, ol="#222", lw=1.0, dash=False):
    dr.rectangle([x * K, y * K, (x + w) * K, (y + h) * K], fill=fill, outline=ol, width=max(1, int(lw * K)))
    svg.append('<rect x="%.1f" y="%.1f" width="%.1f" height="%.1f" fill="%s" stroke="%s" stroke-width="%.1f"%s/>' % (x, y, w, h, fill or "none", ol, lw, ' stroke-dasharray="5 3"' if dash else ""))
def circ(x, y, r, fill=None, ol="#222"):
    dr.ellipse([(x - r) * K, (y - r) * K, (x + r) * K, (y + r) * K], fill=fill, outline=ol, width=K)
    svg.append('<circle cx="%.1f" cy="%.1f" r="%.1f" fill="%s" stroke="%s"/>' % (x, y, r, fill or "none", ol))
def line(x1, y1, x2, y2, col="#222", lw=1.0):
    dr.line([x1 * K, y1 * K, x2 * K, y2 * K], fill=col, width=max(1, int(lw * K))); svg.append('<line x1="%.1f" y1="%.1f" x2="%.1f" y2="%.1f" stroke="%s" stroke-width="%.1f"/>' % (x1, y1, x2, y2, col, lw))
def text(x, y, s, sz=11, col="#111", b=False, anchor="l"):
    f = font(sz, b); w = dr.textlength(s, font=f) / K
    xx = x - (w / 2 if anchor == "m" else w if anchor == "r" else 0)
    dr.text((xx * K, y * K), s, fill=col, font=f)
    svg.append('<text x="%.1f" y="%.1f" font-family="Arial" font-size="%g" fill="%s"%s>%s</text>' % (xx, y + sz, sz, col, ' font-weight="bold"' if b else "", s.replace("&", "&amp;").replace("<", "&lt;")))
def dimh(x1, x2, y, s):
    line(x1, y, x2, y, "#c00"); line(x1, y - 6, x1, y + 6, "#c00"); line(x2, y - 6, x2, y + 6, "#c00"); text((x1 + x2) / 2, y - 15, s, 12, "#c00", True, "m")
def dimv(x, y1, y2, s):
    line(x, y1, x, y2, "#c00"); line(x - 6, y1, x + 6, y1, "#c00"); line(x - 6, y2, x + 6, y2, "#c00"); text(x - 8, (y1 + y2) / 2 - 7, s, 12, "#c00", True, "r")

TX, TY = 90, 90            # hinh chieu bang (nhin tu tren): mat truoc o phia duoi
FX, FY = 90, 90 + int(d.D) + 140           # hinh chieu dung (nhin tu mat truoc)
SX, SY = 870, 90 + int(d.D) + 140          # hinh chieu canh (nhin tu ben phai): mat truoc o ben trai
def top(x, y, dx, dy): return TX + x, TY + (d.D - y - dy), dx, dy
def front(x, z, dx, dz): return FX + x, FY + (d.H - z - dz), dx, dz
def side(y, z, dy, dz): return SX + y, SY + (d.H - z - dz), dy, dz
text(20, 14, "RB AC/DC 50 kW - VỎ VÀ BỐ TRÍ CƠ KHÍ MÔ-ĐUN - 3 hình chiếu, tỉ lệ 1:1 theo mm (1 đơn vị vẽ = 1 mm) - bản nháp 13/12/2026, cần kỹ sư cơ khí duyệt", 15, b=True)
text(TX, TY - 40, "HÌNH CHIẾU BẰNG (nhìn từ trên, đã bỏ nắp) - mặt trước ở phía dưới", 12, b=True)
text(FX, FY - 40, "HÌNH CHIẾU ĐỨNG (nhìn từ mặt trước)", 12, b=True); text(SX, SY - 40, "HÌNH CHIẾU CẠNH (nhìn từ bên phải) - mặt trước ở bên trái", 12, b=True)
rect(*top(0, 0, d.W, d.D), fill="#fbfbfb", lw=2); rect(*front(0, 0, d.W, d.H), fill="#fbfbfb", lw=2); rect(*side(0, 0, d.D, d.H), fill="#fbfbfb", lw=2)
order = sorted(d.B, key=lambda b: b[5])       # ve tu thap len cao
seen = set()
for no, ten, nhom, x, y, z, dx, dy, dz, kg in order:
    c = hexc(d.MAU[nhom])
    rect(*top(x, max(y, 0), dx, dy if y >= 0 else dy + y), fill=None if no in (10, 42) else c, lw=0.8)
for (x, y) in d.CAPS: circ(TX + x, TY + d.D - y, d.CAP_D / 2, "#9aa6d8")
for no, ten, nhom, x, y, z, dx, dy, dz, kg in sorted(d.B, key=lambda b: -b[4]):   # nhin tu truoc: ve cai o sau truoc
    rect(*front(x, z, dx, dz), fill=hexc(d.MAU[nhom]), lw=0.8)
for (x, y) in d.CAPS[::4]: rect(*front(x - d.CAP_D / 2, d.ZB + 2.4, d.CAP_D, d.CAP_H), fill="#9aa6d8", lw=0.8)
for no, ten, nhom, x, y, z, dx, dy, dz, kg in sorted(d.B, key=lambda b: b[3]):    # nhin tu phai: ve cai o trai truoc
    if no == 10: continue
    rect(*side(max(y, 0), z, dy if y >= 0 else dy + y, dz), fill=hexc(d.MAU[nhom]), lw=0.8)
for (x, y) in d.CAPS[:4]: rect(*side(y - d.CAP_D / 2, d.ZB + 2.4, d.CAP_D, d.CAP_H), fill="#9aa6d8", lw=0.8)
for no, ten, nhom, x, y, z, dx, dy, dz, kg in d.B:      # so chu thich
    if no not in (2, 6, 10, 42) and dx > 14 and dy > 10:
        text(TX + x + dx / 2, TY + d.D - y - dy / 2 - 7, str(no), 11, "#000", True, "m")
    if (no, "f") not in seen: text(FX + x + dx / 2, FY + d.H - z - dz / 2 - 7, str(no), 10, "#000", True, "m"); seen.add((no, "f"))
    if (no, "s") not in seen and no != 10: text(SX + max(y, 0) + dy / 2, SY + d.H - z - dz / 2 - 7, str(no), 10, "#000", True, "m"); seen.add((no, "s"))
text(TX + d.CAPS[10][0], TY + d.D - d.CAPS[10][1] - 7, "25", 11, "#000", True, "m")
vx, vz, vw, vh = d.VENT
rect(TX + vx, TY - 6, vw, 6, fill="#888"); text(TX + vx + vw / 2, TY - 22, "cửa thoát gió (tôn đục lỗ)", 10, "#444", anchor="m")
rect(SX + d.D - 4, SY + d.H - vz - vh, 4, vh, fill="#888")
for b in [b for b in d.B if b[0] == 1]: circ(FX + b[3] + 60, FY + d.H - b[5] - 60, 57, None, "#1565c0")
for xx in [b[3] + 60 for b in d.B if b[0] == 1]: line(TX + xx, TY + d.D + 30, TX + xx, TY + d.D + 8, "#1565c0", 2); line(TX + xx - 5, TY + d.D + 16, TX + xx, TY + d.D + 8, "#1565c0", 2); line(TX + xx + 5, TY + d.D + 16, TX + xx, TY + d.D + 8, "#1565c0", 2)
text(TX + d.W + 20, TY + d.D + 12, "GIÓ VÀO (mặt trước) → tản nhiệt → cuộn 300 µH → ra mặt sau", 11, "#1565c0", True)
dimh(TX, TX + d.W, TY + d.D + 60, "%d" % d.W); dimv(TX - 30, TY, TY + d.D, "%d" % d.D)
dimh(FX, FX + d.W, FY + d.H + 40, "%d" % d.W); dimv(FX - 30, FY, FY + d.H, "%d" % d.H); dimh(SX, SX + d.D, SY + d.H + 40, "%d" % d.D); dimv(SX + d.D + 60, SY, SY + d.H, "%d" % d.H)
dimh(TX + d.X0, TX + d.X0 + d.PW, TY + d.D - d.Y0 + 22, "bo P1: %d" % d.PW); dimv(TX + d.W + 45, TY + d.D - d.Y0 - d.PH, TY + d.D - d.Y0, "%d" % d.PH)
dimh(TX, TX + 515, TY - 55 + 30, "khoang lực 515") if False else None
line(SX, SY + d.H - d.ZB, SX + d.D, SY + d.H - d.ZB, "#c00", 0.5); text(SX + d.D + 6, SY + d.H - d.ZB - 7, "mặt bo P1: z = %d" % d.ZB, 10, "#c00")
# bang chu thich + khoi luong
rows, tot = d.khoi_luong(); lx, ly = 870, 70
text(lx, ly, "Số   Tên khối                                                                          SL     kg", 11, b=True); ly += 20
for no, ten, n, m in rows:
    text(lx, ly, "%d" % no, 11, b=True); text(lx + 32, ly, ten, 11); text(lx + 520, ly, "%d" % n, 11); text(lx + 600, ly, "%.1f" % m, 11, anchor="r"); ly += 17
line(lx, ly + 2, lx + 610, ly + 2); text(lx + 32, ly + 6, "TỔNG ƯỚC TÍNH (±15 %)", 11, b=True); text(lx + 600, ly + 6, "%.0f kg" % tot, 11, b=True, anchor="r"); ly += 40
for s in ("Vỏ: thép mạ kẽm, đáy + 4 vách dày 1,5 mm, nắp 1,2 mm; kích thước bao %d × %d × %d mm (rộng × sâu × cao); mặt trước 482,6 × 355,6 (8U) có tai rack." % (d.W, d.D, d.H),
          "Lắp tủ rack 19 inch sâu ≥ 1000 mm; ~100 kg nên PHẢI có ray đỡ/khay chịu ≥ 150 kg, tai rack chỉ để giữ, không chịu tải.",
          "Cấp bảo vệ mục tiêu: IP20 (lỗ thông gió ≤ 5 mm). Cổng lực ở mặt sau, điều khiển ở mặt trước.",
          "Màu: cam = mạch lực, nâu = cuộn cảm, xám = tản nhiệt/điện trở, xanh lá = điều khiển, xanh dương = quạt, vàng = tấm cách điện.",
          "Khối là hộp bao giữ chỗ; kích thước linh kiện thật phải lấy theo datasheet khi chọn mã.",
          "Không tô trên hình chiếu bằng: sàn điều khiển 10 (z = 245) và sàn sau 42 (z = 245) — chỉ vẽ viền. Dưới P1: tản nhiệt 2, tấm cách điện 6, 3 cuộn cảm 7 (trong kênh gió kín).",
          "Bo P2 (17) và bo S (29) nằm trên sàn sau, che cuộn lọc đồng pha, cầu chì và điện trở bên dưới trên hình chiếu bằng."):
    text(lx, ly, s, 11); ly += 18
im.save(os.path.join(here, "ban-ve-3-hinh-chieu.png"))
open(os.path.join(here, "ban-ve-3-hinh-chieu.svg"), "w", encoding="utf-8").write('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 %d %d" width="%d" height="%d"><rect width="100%%" height="100%%" fill="white"/>%s</svg>' % (CW, CH, CW, CH, "\n".join(svg)))
with open(os.path.join(here, "khoi-luong.csv"), "w", encoding="utf-8-sig") as f:
    f.write("So,Ten khoi,So luong,Khoi luong uoc tinh [kg]\n" + "".join('%d,"%s",%d,%.1f\n' % r for r in rows) + ',"TONG",,%.1f\n' % tot)
print("tong kg %.1f" % tot)
