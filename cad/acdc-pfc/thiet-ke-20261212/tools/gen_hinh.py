"""gen_hinh.py - ve so do khoi va ban bo tri tong the (PNG + SVG) bang cac hinh co ban.
Chay tu thu muc thiet-ke-20261212: <KiCad python> tools/gen_hinh.py"""
from PIL import Image, ImageDraw, ImageFont
def font(sz, b=False):
    try: return ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", sz)
    except Exception: return ImageFont.load_default()
class Cv:
    def __init__(s, w, h, sc=2): s.w, s.h, s.sc = w, h, sc; s.im = Image.new("RGB", (w * sc, h * sc), "white"); s.d = ImageDraw.Draw(s.im); s.svg = []
    def box(s, x, y, w, h, txt, fill="#eef3fb", ol="#1f4e8c", sz=13, bold=False):
        k = s.sc; s.d.rectangle([x * k, y * k, (x + w) * k, (y + h) * k], fill=fill, outline=ol, width=2 * k // 2)
        s.svg.append('<rect x="%g" y="%g" width="%g" height="%g" fill="%s" stroke="%s" stroke-width="1.2"/>' % (x, y, w, h, fill, ol))
        lines = txt.split("\n"); lh = sz + 3; y0 = y + h / 2 - lh * len(lines) / 2
        for i, ln in enumerate(lines):
            f = font(int(sz * k), bold and i == 0); tw = s.d.textlength(ln, font=f) / k
            s.d.text(((x + w / 2 - tw / 2) * k, (y0 + i * lh) * k), ln, fill="#111", font=f)
            s.svg.append('<text x="%g" y="%g" font-family="Arial" font-size="%g" text-anchor="middle"%s>%s</text>' % (x + w / 2, y0 + i * lh + sz, sz, ' font-weight="bold"' if bold and i == 0 else "", ln.replace("&", "&amp;").replace("<", "&lt;")))
    def line(s, pts, col="#111", w=2, arrow=False, dash=False):
        k = s.sc
        for a, b in zip(pts, pts[1:]):
            if dash:
                n = max(1, int((abs(b[0] - a[0]) + abs(b[1] - a[1])) / 8))
                for i in range(0, n, 2):
                    p = (a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n); q = (a[0] + (b[0] - a[0]) * (i + 1) / n, a[1] + (b[1] - a[1]) * (i + 1) / n)
                    s.d.line([p[0] * k, p[1] * k, q[0] * k, q[1] * k], fill=col, width=w * k // 2)
            else: s.d.line([a[0] * k, a[1] * k, b[0] * k, b[1] * k], fill=col, width=w * k // 2)
        s.svg.append('<polyline points="%s" fill="none" stroke="%s" stroke-width="%g"%s/>' % (" ".join("%g,%g" % p for p in pts), col, w * 0.7, ' stroke-dasharray="6 4"' if dash else ""))
        if arrow:
            (x1, y1), (x2, y2) = pts[-2], pts[-1]; import math
            a = math.atan2(y2 - y1, x2 - x1); P = [(x2, y2), (x2 - 9 * math.cos(a - .4), y2 - 9 * math.sin(a - .4)), (x2 - 9 * math.cos(a + .4), y2 - 9 * math.sin(a + .4))]
            s.d.polygon([(p[0] * k, p[1] * k) for p in P], fill=col); s.svg.append('<polygon points="%s" fill="%s"/>' % (" ".join("%g,%g" % p for p in P), col))
    def text(s, x, y, txt, sz=12, col="#111", bold=False):
        k = s.sc
        for i, ln in enumerate(txt.split("\n")):
            s.d.text((x * k, (y + i * (sz + 3)) * k), ln, fill=col, font=font(int(sz * k), bold))
            s.svg.append('<text x="%g" y="%g" font-family="Arial" font-size="%g" fill="%s"%s>%s</text>' % (x, y + i * (sz + 3) + sz, sz, col, ' font-weight="bold"' if bold else "", ln.replace("&", "&amp;").replace("<", "&lt;")))
    def save(s, name):
        s.im.save(name + ".png"); open(name + ".svg", "w", encoding="utf-8").write('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 %d %d" width="%d" height="%d"><rect width="100%%" height="100%%" fill="white"/>%s</svg>' % (s.w, s.h, s.w, s.h, "\n".join(s.svg)))

# ================================================================ SO DO KHOI
c = Cv(1880, 830)
c.text(20, 12, "RB AC/DC 50 kW - SƠ ĐỒ KHỐI (chỉnh lưu tích cực 3 pha, 3 mức NPC, hai chiều) - bản thiết kế nháp 12/12/2026, chưa được kỹ sư ĐTCS duyệt", 16, bold=True)
P = "#fdf1e3"; PO = "#b45f06"; y = 90; h = 90
blk = [("LƯỚI 3 PHA\n380/400 V 50 Hz\n3P + PE", 110), ("Cầu chì aR 125 A\nMOV + GDT\nTụ X/Y + cuộn CM", 150), ("SOFT START AC\nK1 contactor 3P\n// K2 + 3 × 22 Ω", 150), ("L2 (phía lưới)\n3 × 50 µH", 110), ("Cf + Rd\n3 × 20 µF sao\n+ 0,5 Ω", 110),
       ("L1 (phía cầu)\n3 × 300 µH\nIsat ≥ 200 A", 120), ("Hall dòng\n3 pha", 80), ("CẦU NPC 3 MỨC\n3 mô-đun 1200 V\n16 kHz, tản nhiệt gió", 160), ("DC-LINK ±550 V\n2 × 3000 µF\n(24 tụ 1000 µF/400 V)", 160),
       ("Cầu chì DC\nHall DC\nxả K6 + 1 kΩ", 110), ("SOFT START DC\nK3/K4 contactor\n// K5 + 220 Ω", 140), ("BUS DC\n1100 V\n±45 A", 90)]
x = 20; pos = []
for t, w in blk:
    c.box(x, y, w, h, t, P, PO, 12, True); pos.append((x, w)); x += w + 22
for (x1, w1), (x2, w2) in zip(pos, pos[1:]): c.line([(x1 + w1, y + h / 2), (x2, y + h / 2)], PO, 4, True)
c.text(20, y + h + 8, "← trả lưới (regen)      nạp (chỉnh lưu) →      Mạch lực: cam", 12, PO)
# do luong
my = 300
c.box(170, my, 190, 70, "ĐO ÁP LƯỚI 3 pha\nphân áp HV + KĐ cách ly", "#e8f6ea", "#2d7d32", 12, True)
c.box(820, my, 150, 70, "ĐO DÒNG 3 pha\nHall vòng kín", "#e8f6ea", "#2d7d32", 12, True)
c.box(1000, my, 190, 70, "DRIVER CỔNG × 12\ncách ly, DESAT, +15/−8 V", "#e8f6ea", "#2d7d32", 12, True)
c.box(1215, my, 190, 70, "ĐO ÁP 2 NỬA BUS + NTC\nKĐ cách ly", "#e8f6ea", "#2d7d32", 12, True)
c.box(1430, my, 150, 70, "ĐO DÒNG DC\n(bù tải)", "#e8f6ea", "#2d7d32", 12, True)
for xx, top in ((265, 180), (895, 180), (1310, 180), (1505, 180)): c.line([(xx, top), (xx, my)], "#2d7d32", 2, True)
c.line([(1095, my), (1095, 180)], "#2d7d32", 2, True)
c.box(560, 470, 420, 110, "BẢO VỆ PHẦN CỨNG (không qua phần mềm)\nso sánh cửa sổ quá dòng ±190 A · quá áp từng nửa bus\nDESAT · chốt lỗi → khóa xung: van ngoài trước, van trong sau ~3 µs", "#fdeaea", "#b71c1c", 12, True)
c.box(560, 640, 420, 150, "ĐIỀU KHIỂN - MCU STM32G474 (HRTIM 12 kênh PWM)\nPLL · vòng dòng dq + cộng hưởng bậc 6 · vòng áp bus 60 Hz + bù tải\ncân bằng điểm giữa · bù dead-time · trình tự soft start\nđiều khiển 2 lần/chu kỳ (32 kHz)", "#eef3fb", "#1f4e8c", 12, True)
c.box(1060, 640, 220, 70, "CAN-FD cách ly\n→ bộ điều khiển trạm", "#eef3fb", "#1f4e8c", 12, True)
c.box(1060, 730, 220, 60, "Điều khiển 6 rơ-le/contactor\n(nguồn cuộn qua +24V_SAFE)", "#eef3fb", "#1f4e8c", 12)
c.box(240, 640, 240, 70, "VÒNG E-STOP / EPO\ncắt +24V_SAFE + khóa xung", "#fdeaea", "#b71c1c", 12, True)
c.box(240, 730, 240, 60, "NGUỒN PHỤ 24 V → 5/3,3 V,\n+15 V driver, ±15 V Hall, quạt", "#eef3fb", "#1f4e8c", 12)
for a in ([(265, 370), (265, 430), (700, 430), (700, 470)], [(895, 370), (895, 470)], [(1310, 370), (1310, 430), (840, 430), (840, 470)], [(1505, 370), (1505, 610), (900, 610), (900, 640)]): c.line(a, "#2d7d32", 2, True)
c.line([(770, 580), (770, 640)], "#b71c1c", 2, True); c.line([(980, 525), (1095, 525), (1095, 370)], "#b71c1c", 2, True)
c.line([(980, 700), (990, 700), (990, 335), (1000, 335)], "#1f4e8c", 2, True); c.line([(980, 675), (1060, 675)], "#1f4e8c", 2, True); c.line([(980, 760), (1060, 760)], "#1f4e8c", 2, True)
c.line([(480, 675), (560, 675)], "#b71c1c", 2, True); c.line([(480, 760), (560, 760)], "#1f4e8c", 2, True)
c.text(1535, 430, "Chú thích màu:\ncam = mạch lực (nguy hiểm, tới 1100 V)\nxanh lá = đo lường / driver (có hàng rào cách ly)\nđỏ = bảo vệ cứng, dừng khẩn\nxanh dương = điều khiển, nguồn phụ, truyền thông", 12)
c.save("1-schematic/so-do-khoi")

# ================================================================ BO TRI TONG THE (nhin tu tren, mm -> 1 px = 1 mm * 1.6)
c = Cv(1800, 1000); k = 1.6; ox, oy = 60, 90
def R(x, y, w, h, t, fill, ol, sz=11, b=True): c.box(ox + x * k, oy + y * k, w * k, h * k, t, fill, ol, sz, b)
c.text(20, 12, "RB AC/DC 50 kW - BỐ TRÍ TỔNG THỂ MÔ-ĐUN (nhìn từ trên, kích thước mm) - bản nháp để kỹ sư cơ khí/ĐTCS duyệt", 16, bold=True)
R(0, 0, 800, 520, "", "#fafafa", "#555")
c.text(ox + 5, oy + 524 * k, "Khung mô-đun 800 × 520 × ~260 (cao) mm.  Gió thổi từ trái sang phải dọc cánh tản nhiệt và qua cuộn cảm.", 12)
R(10, 10, 150, 240, "P2 - BO LỌC LƯỚI + SOFT START AC\n150 × 240\ncầu chì, MOV/GDT, tụ X/Y,\nK2 + giắc 3 × 22 Ω,\nCf 3 × 20 µF + Rd,\nlấy mẫu áp lưới", "#fdf1e3", "#b45f06")
R(10, 260, 150, 120, "K1 contactor 3P\n+ cuộn lọc CM\n(gắn khung)", "#fdf1e3", "#b45f06")
R(10, 390, 150, 120, "3 quạt 120 mm\n(hút gió vào)", "#e3f2fd", "#1565c0")
R(170, 390, 160, 120, "L2: 3 × 50 µH\n(gắn khung)", "#fdf1e3", "#b45f06")
R(170, 260, 160, 120, "Điện trở nạp/xả\nvỏ nhôm gắn khung\n3×22 Ω, 220 Ω, 1 kΩ", "#fdf1e3", "#b45f06")
R(170, 10, 160, 240, "L1: 3 × 300 µH\n100 A rms\n(gắn khung, trong luồng gió)", "#fdf1e3", "#b45f06")
R(340, 10, 460 * 0.83, 385 * 0.83, "", "#fff7ea", "#b45f06")
c.text(ox + 345 * k, oy + 14 * k, "P1 - BO CÔNG SUẤT + DC-LINK  460 × 385 (vẽ thu nhỏ)", 12, "#b45f06", True)
R(350, 35, 250, 135, "Giàn tụ DC-link\n24 × Ø35, 4 hàng × 6 cột", "#fdf1e3", "#b45f06")
R(610, 35, 100, 135, "Ra DC:\ncầu chì, Hall,\nK5, cọc", "#fdf1e3", "#b45f06")
R(350, 205, 360, 62, "3 mô-đun NPC trên tản nhiệt (mặt dưới bo) + 3 bo driver G1..G3 cắm đứng", "#fdeaea", "#b71c1c")
R(350, 275, 360, 50, "Hall AC × 3 + cọc ra L1", "#fdf1e3", "#b45f06")
R(730, 10, 60, 240, "K3/K4\ncontactor DC\n+ cổng DC", "#fdf1e3", "#b45f06")
R(340, 340, 300, 170, "C - BO ĐIỀU KHIỂN 160 × 120 (đặt trong hộp che chắn)\nMCU, CAN-FD cách ly, bảo vệ cứng, nguồn phụ\nCách mạch lực ≥ 30 mm, cáp tín hiệu đi máng riêng", "#eef3fb", "#1f4e8c")
R(650, 340, 140, 170, "Nguồn phụ 24 V\n+ cầu đấu điều khiển\n+ E-STOP", "#eef3fb", "#1f4e8c")
c.line([(ox - 30, oy + 450 * k), (ox + 5, oy + 450 * k)], "#1565c0", 4, True); c.text(ox - 55, oy + 420 * k, "GIÓ", 12, "#1565c0", True)
c.text(ox + 820 * k - 10, oy + 20, "Nguyên tắc:\n1. Đường lực đi một chiều:\n   lưới → P2 → K1 → L2 → L1 → P1 → DC.\n2. Mạch lực (cam) và điều khiển\n   (xanh) ở hai vùng tách biệt.\n3. Tụ DC-link không nằm trên\n   tản nhiệt, không sát cuộn cảm.\n4. Driver cắm ngay trên chân\n   cổng mô-đun (dây cổng < 30 mm).\n5. Cáp Hall, cáp driver đi vuông\n   góc với thanh cái AC.", 12)
c.save("3-layout/bo-tri-tong-the")
print("ok")
