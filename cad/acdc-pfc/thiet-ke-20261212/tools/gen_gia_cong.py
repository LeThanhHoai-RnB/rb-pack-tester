"""gen_gia_cong.py - ban ve chi tiet gia cong MUC NHAP cho vo mo-dun AC/DC 50 kW. Chay tu thu muc thiet-ke-20261212:
   <python co PIL> tools/gen_gia_cong.py     Ra: 9-gia-cong/co-khi/GC-xx-*.png / .svg / .dxf + danh-muc-chi-tiet.csv
Kich thuoc lay tu 4-vo/vo_data.py. Hinh trai phang ve theo KICH THUOC SAU GAP (chua tru bu gap) - xuong tu tinh bu gap theo may va dao.
Lo bat linh kien mua ngoai (contactor, cuon cam, cau chi, mo-dun...) KHONG ve: cho linh kien that."""
import sys, os, csv
sys.path.insert(0, "4-vo")
import vo_data as d
from PIL import Image, ImageDraw, ImageFont
OUT = "9-gia-cong/co-khi"; os.makedirs(OUT, exist_ok=True)
FN, FBD = "C:/Windows/Fonts/arial.ttf", "C:/Windows/Fonts/arialbd.ttf"
class Dwg:
    def __init__(s, ma, ten, vatlieu, sl, w, h, ghi=()):
        s.ma, s.ten, s.vl, s.sl, s.w, s.h, s.ghi = ma, ten, vatlieu, sl, float(w), float(h), list(ghi); s.p = []
    def rect(s, x, y, w, h, st="cut"): s.p.append(("rect", x, y, w, h, st))
    def circ(s, x, y, dia, st="cut"): s.p.append(("circ", x, y, dia, st))
    def line(s, x1, y1, x2, y2, st="bend"): s.p.append(("line", x1, y1, x2, y2, st))
    def text(s, x, y, t, sz=9): s.p.append(("text", x, y, t, sz))
    def dimh(s, x1, x2, y, off=-18): s.p.append(("dimh", x1, x2, y, off))
    def dimv(s, y1, y2, x, off=-18): s.p.append(("dimv", y1, y2, x, off))
    def holes(s, pts, dia, note=None):
        for x, y in pts: s.circ(x, y, dia)
        if note: s.text(pts[0][0] + dia, pts[0][1] + dia, note, 8)
    def save(s):
        M = 70.0; sc = min(2200 / (s.w + 2 * M), 1500 / (s.h + 2 * M)); sc = max(sc, 0.9)
        W_, H_ = int((s.w + 2 * M) * sc), int((s.h + 2 * M) * sc) + 150
        X = lambda x: (x + M) * sc; Y = lambda y: (s.h - y + M) * sc
        im = Image.new("RGB", (W_, H_), "white"); dr = ImageDraw.Draw(im); svg = []; dxf = ["0", "SECTION", "2", "ENTITIES"]
        f = lambda z, b=False: ImageFont.truetype(FBD if b else FN, int(z))
        COL = dict(cut="#111111", bend="#1f6fb5", ref="#999999", dim="#b03030")
        def dl(x1, y1, x2, y2, st, lw=2):
            c = COL[st]; dash = st in ("bend", "ref")
            if dash:
                import math; L = math.hypot(x2 - x1, y2 - y1); n = max(1, int(L * sc / 14))
                for i in range(n):
                    a, b = i / n, (i + 0.55) / n; dr.line([X(x1 + (x2 - x1) * a), Y(y1 + (y2 - y1) * a), X(x1 + (x2 - x1) * b), Y(y1 + (y2 - y1) * b)], fill=c, width=lw)
            else: dr.line([X(x1), Y(y1), X(x2), Y(y2)], fill=c, width=lw)
            svg.append('<line x1="%.1f" y1="%.1f" x2="%.1f" y2="%.1f" stroke="%s" stroke-width="%d"%s/>' % (X(x1), Y(y1), X(x2), Y(y2), c, lw, ' stroke-dasharray="8 6"' if dash else ""))
            if st != "dim": dxf.extend(["0", "LINE", "8", {"cut": "CAT", "bend": "GAP", "ref": "THAM_KHAO"}[st], "10", "%.3f" % x1, "20", "%.3f" % y1, "11", "%.3f" % x2, "21", "%.3f" % y2])
        def tx(x, y, t, z=9, col="#111", anc="la", b=False):
            dr.text((x, y), t, fill=col, font=f(z * 1.9, b), anchor=anc)
            svg.append('<text x="%.1f" y="%.1f" font-family="Arial" font-size="%d" fill="%s" text-anchor="%s"%s>%s</text>' % (x, y, int(z * 1.9), col, {"l": "start", "m": "middle", "r": "end"}[anc[0]], ' font-weight="bold"' if b else "", t.replace("&", "&amp;").replace("<", "&lt;")))
        for q in s.p:
            k = q[0]
            if k == "rect":
                _, x, y, w, h, st = q
                for a in ((x, y, x + w, y), (x + w, y, x + w, y + h), (x + w, y + h, x, y + h), (x, y + h, x, y)): dl(*a, st)
            elif k == "circ":
                _, x, y, dia, st = q; r = dia / 2 * sc
                dr.ellipse([X(x) - r, Y(y) - r, X(x) + r, Y(y) + r], outline=COL[st], width=2)
                svg.append('<circle cx="%.1f" cy="%.1f" r="%.1f" fill="none" stroke="%s" stroke-width="2"/>' % (X(x), Y(y), r, COL[st]))
                dxf.extend(["0", "CIRCLE", "8", "CAT" if st == "cut" else "THAM_KHAO", "10", "%.3f" % x, "20", "%.3f" % y, "40", "%.3f" % (dia / 2)])
            elif k == "line": dl(*q[1:5], q[5])
            elif k == "text": tx(X(q[1]), Y(q[2]), q[3], q[4]); dxf.extend(["0", "TEXT", "8", "CHU", "10", "%.3f" % q[1], "20", "%.3f" % q[2], "40", "%.1f" % (q[4] * 0.6), "1", q[3]])
            elif k == "dimh":
                _, x1, x2, y, off = q; yy = y + off; dl(x1, yy, x2, yy, "dim", 1); dl(x1, y, x1, yy + (-4 if off < 0 else 4), "dim", 1); dl(x2, y, x2, yy + (-4 if off < 0 else 4), "dim", 1)
                tx(X((x1 + x2) / 2), Y(yy) + (4 if off < 0 else -22), "%g" % abs(x2 - x1), 9, COL["dim"], "ma")
            elif k == "dimv":
                _, y1, y2, x, off = q; xx = x + off; dl(xx, y1, xx, y2, "dim", 1); dl(x, y1, xx + (-4 if off < 0 else 4), y1, "dim", 1); dl(x, y2, xx + (-4 if off < 0 else 4), y2, "dim", 1)
                tx(X(xx) + (-6 if off < 0 else 6), Y((y1 + y2) / 2), "%g" % abs(y2 - y1), 9, COL["dim"], "rm" if off < 0 else "lm")
        y0 = H_ - 145
        dr.line([20, y0, W_ - 20, y0], fill="#111", width=2); svg.append('<line x1="20" y1="%d" x2="%d" y2="%d" stroke="#111" stroke-width="2"/>' % (y0, W_ - 20, y0))
        tx(24, y0 + 6, "%s — %s" % (s.ma, s.ten), 13, b=True); tx(24, y0 + 40, "Vật liệu: %s    Số lượng: %s    Đơn vị: mm    Dung sai chung: ±0,3 (lỗ ±0,1)" % (s.vl, s.sl), 9)
        tx(24, y0 + 62, "Nét liền đen: cắt.  Nét đứt xanh: đường gấp.  Nét đứt xám: tham khảo, không gia công.  " + "  ".join(s.ghi), 8, "#333")
        tx(24, y0 + 84, "BẢN NHÁP 13/12/2026 — CHƯA ĐƯỢC KỸ SƯ CƠ KHÍ DUYỆT, KHÔNG PHÁT HÀNH CHO XƯỞNG. Kích thước sau gấp, chưa trừ bù gấp. Lỗ bắt linh kiện mua ngoài chưa vẽ.", 8, "#b03030", b=True)
        tx(24, y0 + 106, "RB AC/DC 50 kW — sinh từ 4-vo/vo_data.py bằng tools/gen_gia_cong.py", 8, "#777")
        nm = "%s/%s" % (OUT, s.ma)
        im.save(nm + ".png"); open(nm + ".svg", "w", encoding="utf-8").write('<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d"><rect width="100%%" height="100%%" fill="white"/>%s</svg>' % (W_, H_, W_, H_, "".join(svg)))
        open(nm + ".dxf", "w", encoding="ascii", errors="replace").write("\n".join(dxf + ["0", "ENDSEC", "0", "EOF"]) + "\n")
        return (s.ma, s.ten, s.vl, s.sl)
W, D, H, T = d.W, d.D, d.H, d.T; rows = []
blk = lambda no: [b for b in d.B if b[0] == no]
# ---------------------------------------------------------------- GC-01 than vo: day + 4 thanh (trai phang hinh chu thap)
g = Dwg("GC-01-than-vo", "Thân vỏ: đáy + 4 thành, trải phẳng", "Thép tấm mạ kẽm 1,5 mm", 1, W + 2 * H, D + 2 * H, ["Gốc đáy = góc trước-trái.", "Hàn hoặc tán 4 góc sau khi gấp."])
ox, oy = H, H                                           # goc day trong hinh trai; y hinh = chieu sau, mat truoc o duoi
g.rect(ox, oy, W, D, "bend"); g.rect(ox, 0, W, H); g.rect(ox, oy + D, W, H); g.rect(0, oy, H, D); g.rect(ox + W, oy, H, D)
g.dimh(ox, ox + W, 0, -25); g.dimv(oy, oy + D, 0, -25); g.dimv(0, H, ox, -25); g.dimh(0, H, oy, -25)
# mat truoc (tam duoi): z=0 o canh gap (y = H), z tang ve phia y = 0
fz = lambda z: H - z
for b in blk(1):                                        # quat 120
    cx, cz = b[3] + 60, b[5] + 60; g.circ(ox + cx, fz(cz), 114); g.holes([(ox + cx + a, fz(cz + c)) for a in (-52.5, 52.5) for c in (-52.5, 52.5)], 4.5)
for b in blk(34):                                       # quat 80
    cx, cz = b[3] + 40, b[5] + 40; g.circ(ox + cx, fz(cz), 76); g.holes([(ox + cx + a, fz(cz + c)) for a in (-35.75, 35.75) for c in (-35.75, 35.75)], 4.5)
for b in blk(51): g.circ(ox + b[3] + 30, fz(b[5] + 30), 56); g.holes([(ox + b[3] + 30 + a, fz(b[5] + 30 + c)) for a in (-25, 25) for c in (-25, 25)], 4.5)
b = blk(14)[0]; g.rect(ox + b[3] + 5, fz(b[5] + b[8] - 5), b[6] - 10, b[8] - 10); g.text(ox + b[3] + 8, fz(b[5] + b[8]) + 4, "giắc mặt trước", 8)
g.text(ox + 10, 8, "MẶT TRƯỚC (3 quạt Ø114 + lưới lọc thô; 2 quạt Ø76 và 1 quạt Ø56 có tấm lọc G3) — tai rack 8U: GC-10", 9)
# mat sau (tam tren): z=0 o canh gap y = oy+D
rz = lambda z: oy + D + z
vx, vz, vw, vh = d.VENT; g.rect(ox + vx, rz(vz), vw, vh); g.text(ox + vx + 8, rz(vz + vh / 2), "cửa thoát KÊNH GIÓ: đục lỗ Ø6 bước 9 so le (~40 % hở)", 8)
for (vx, vz, vw, vh) in d.VENT2: g.rect(ox + vx, rz(vz), vw, vh); g.text(ox + vx + 4, rz(vz + vh / 2), "cửa thoát khoang điện tử: lưới ≤ 3 mm", 7)
for no, nm in ((22, "J1 lưới"), (23, "J2 DC")):
    b = blk(no)[0]; g.rect(ox + b[3] + 5, rz(b[5] + 5), b[6] - 10, b[8] - 10); g.text(ox + b[3] + 8, rz(b[5] + b[8] - 20), nm, 8)
b = blk(24)[0]; g.circ(ox + b[3] + 15, rz(b[5] + 15), 9); g.text(ox + b[3] - 8, rz(b[5] + 32), "PE Ø9", 8)
b = blk(38)[0]; g.rect(ox + b[3] - 12, rz(b[5]), 28, b[8]); g.text(ox + b[3] - 60, rz(b[5] + 15), "230 V", 8)
g.text(ox + 10, oy + D + H - 16, "MẶT SAU", 9)
# day: lo tru P2, chan gia cau chi; cac khoi khac ve tham khao
g.text(ox + 60, oy + 470, "Đáy vỏ là đáy KÊNH GIÓ KÍN: không khoan lỗ thừa; mối ghép với nóc kênh GC-04 dán gioăng", 8)
lg = sorted(b[3] for b in blk(37) if b[6] == 3)
for k, x in enumerate(lg):
    for y in (633 + 20, 633 + 94): g.circ(ox + x + 1.5 + (-12 if k == 0 else 12), oy + y, 6.5)
for no in (2, 7, 9, 15, 16, 19, 20, 21, 30, 32, 35, 39, 12, 13):
    for b in blk(no):
        if b[5] <= 25: g.rect(ox + b[3], oy + b[4], b[6], b[7], "ref"); g.text(ox + b[3] + 3, oy + b[4] + b[7] / 2, "(%d)" % no, 7)
g.text(ox + 10, oy + 55, "ĐÁY — số trong ngoặc = số khối trong 4-vo/khoi-luong.csv; lỗ bắt các khối này chờ linh kiện thật", 9)
rows.append(g.save())
# ---------------------------------------------------------------- GC-02 nap
g = Dwg("GC-02-nap", "Nắp trên, có mép gấp 20 mm bốn cạnh", "Thép tấm mạ kẽm 1,2 mm", 1, W + 40, D + 40, ["Mép gấp xuống ôm ngoài thân vỏ.", "Mép tiếp xúc không sơn (tiếp điện cho EMC)."])
g.rect(0, 0, W + 40, D + 40); g.rect(20, 20, W, D, "bend"); g.dimh(0, W + 40, 0, -25); g.dimv(0, D + 40, 0, -25); g.dimh(20, 20 + W, D + 40, 20)
pts = [(20 + x, 10) for x in range(40, int(W), 150)] + [(20 + x, D + 30) for x in range(40, int(W), 150)] + [(10, 20 + y) for y in range(40, int(D), 144)] + [(W + 30, 20 + y) for y in range(40, int(D), 144)]
g.holes(pts, 4.5, "%d × Ø4,5 vít M4 trên mép" % len(pts)); g.circ(60, 60, 6.5); g.text(70, 55, "Ø6,5 cọc nối đất nắp (dây bện về PE)", 8)
rows.append(g.save())
# ---------------------------------------------------------------- GC-03 san khoang dieu khien + san sau
for ma, no, ten, vl, ghi in (("GC-03-san-dieu-khien", 10, "Sàn khoang điều khiển (z = 245), mép gấp 15 mm bốn cạnh", "Thép tấm mạ kẽm 1,5 mm", ["Bắt lên 4 ke góc hàn vào vách trái/phải.", "Lỗ trụ bo C, lỗ bắt nguồn phụ và XT1: theo linh kiện thật.", "Cắt 2 lỗ luồn cáp 60 × 30 ở mép sau (về bo G, bo S), lắp viền cao su."]),
                             ("GC-11-san-sau", 42, "Sàn sau (z = 175) đỡ bo P2 và bo S", "Thép tấm mạ kẽm 2 mm", ["Bắt lên 4 ke góc; nối đất bằng dây bện.", "Lỗ trụ bo P2 và bo S: theo file PCB.", "Cắt lỗ luồn cáp ở mép trái (về bo R) và mép phải (về contactor)."])):
    b = blk(no)[0]
    g = Dwg(ma, ten, vl, 1, b[6], b[7], ghi)
    g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22)
    for bn, nm in ((11, "bo C 220×160"), (12, "nguồn phụ"), (13, "XT1"), (17, "bo P2 325×205"), (29, "bo S 206×104")):
        for c in blk(bn):
            if b[5] < c[5] < b[5] + 30 and b[4] <= c[4] <= b[4] + b[7]: g.rect(c[3] - b[3], c[4] - b[4], c[6], c[7], "ref"); g.text(c[3] - b[3] + 4, c[4] - b[4] + 6, nm, 8)
    if no == 10:      # lo nhin den bao "bus con dien" (LED DL1 tren bo P1 tai x 13, y 130,5 cua bo)
        lx, ly = d.p1(13, 130.5); g.circ(lx - b[3], ly - b[4], 12); g.text(lx - b[3] + 10, ly - b[4] - 4, "Ø12 lỗ nhìn đèn báo BUS CÒN ĐIỆN (gắn nắp nhựa trong + nhãn)", 8)
    rows.append(g.save())
# ---------------------------------------------------------------- GC-04 noc kenh gio (tam sau, mang tang khi cu)
b = max(blk(46), key=lambda q: q[6] * q[7])
g = Dwg("GC-04-noc-kenh-gio", "Nóc kênh gió, tấm sau (đỡ tầng khí cụ) — PA-1", "Thép tấm mạ kẽm 2 mm; mép gấp xuống 15 mm hai bên, dán gioăng xốp kín khí", 1, b[6], b[7], ["Tấm này là ranh giới giữa kênh gió bẩn (dưới) và khoang điện tử sạch (trên): mọi lỗ phải kín (ốc siết cáp IP54, đai ốc tán kín).", "Ba tấm nóc nhỏ còn lại (trước tản nhiệt 432 × 65, hai bên 26 × 170): cắt theo kích thước, cùng vật liệu; quanh đế tản nhiệt dán gioăng.", "Lỗ bắt khí cụ ngoài contactor và ốc siết cáp: lấy theo linh kiện thật.", "Đoạn nằm dưới bo P1 (193 mm đầu) phủ tấm cách điện GC-05."])
g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22)
for c in blk(21): g.holes([(c[3] - b[3] + c[6] / 2 + a, c[4] - b[4] + c[7] / 2) for a in (-23.15, 23.15)], 4.5)
for c in blk(48):
    if c[4] > 400: g.circ(c[3] - b[3] + 15, c[4] - b[4] + 12, 25.5)
g.text(60, 180, "3 × Ø25,5 ốc siết cáp M25 (dây cuộn cảm về bo R)", 7); g.text(250, 200, "8 × Ø4,5 contactor (2 lỗ cách 46,3)", 7)
for no in (15, 16, 31, 32, 35, 43, 9, 39, 20, 19, 30):
    for c in blk(no):
        if c[5] >= d.ZK and c[4] >= b[4]: g.rect(c[3] - b[3], c[4] - b[4], c[6], c[7], "ref")
for c in blk(7): g.rect(c[3] - b[3], max(c[4] - b[4], 0), c[6], c[7] if c[4] >= b[4] else c[7] + c[4] - b[4], "ref")
rows.append(g.save())
# ---------------------------------------------------------------- GC-05 tam cach dien
b = max(blk(6), key=lambda q: q[7])
g = Dwg("GC-05-tam-cach-dien", "Tấm cách điện trên nóc kênh, dưới bo P1 (tấm sau; tấm trước 414 × 43 cùng vật liệu)", "FR-4 hoặc polycarbonate V-0 dày 2 mm, CTI ≥ 175, chịu ≥ 105 °C", 1, b[6], b[7], ["Không dùng vít kim loại xuyên tấm trong vùng dưới mạch 1100 V."])
g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22); g.holes([(10, 10), (b[6] - 10, 10), (10, b[7] - 10), (b[6] - 10, b[7] - 10), (b[6] / 2, 10), (b[6] / 2, b[7] - 10)], 4.5, "6 × Ø4,5 (trụ nhựa)")
rows.append(g.save())
# ---------------------------------------------------------------- GC-06 thanh cai
def _tc(stud_by, fuse_z):          # do lech tu coc X2 cua P1 toi dau truoc cau chi DC: (dx ngang, dy doc, dz cao)
    sx, sy = d.p1(375, stud_by); f = blk(8)[fuse_z]
    return round(abs(sx - (f[3] + f[6] / 2)), 1), round(abs(f[4] + 10 - sy), 1), round(abs((f[5] + f[8] / 2) - (d.ZB + 8)), 1)
# Thanh cai cat phang hinh chu L tu dong tam 3 mm, roi be bac (2 nep 90 do) de len cao do luoi cau chi.
RB_, TB_, KB_ = 3.0, 3.0, 0.4                      # ban kinh trong, be day, he so K (gia dinh cho dong mem - xuong chinh theo may)
BA_ = 3.14159 / 2 * (RB_ + KB_ * TB_)              # chieu dai trai cua 1 nep 90 do
TC = [("TC4", "P1 X2 DC+ → cầu chì F5") + _tc(130, 0), ("TC5", "P1 X2 DC− → cầu chì F6") + _tc(175, 1)]
g = Dwg("GC-06-thanh-cai", "Thanh cái đồng TC4, TC5: hình trải chữ L, có 2 nếp bẻ bậc", "Đồng tấm E-Cu 3 mm, rộng thanh 20, mạ thiếc; bọc co nhiệt ≥ 2 kV trừ 25 mm hai đầu", "mỗi loại 1", 560, 330,
        ["Bẻ bậc: 2 nếp 90° ngược chiều, bán kính trong 3 mm, hệ số K 0,4 (giả định).", "Kích thước lấy từ mô hình khối, phải đo lại trên mẫu lắp thật.", "Lỗ Ø9 đầu cầu chì CHƯA đối chiếu bản vẽ Mersen."])
for i_, (nm, ghi, dx, dy, dz) in enumerate(TC):
    ox, oy = 150 + 280 * i_, 20                    # tam lo coc
    lv = dz - 2 * RB_ - TB_                        # doan thang dung giua 2 nep
    ext = 2 * BA_ + lv - (2 * RB_ + TB_)           # phan dai them cua hinh trai so voi hinh chieu bang
    L = round(dy + ext, 1); y1 = 40.0; y2 = round(y1 + BA_ + lv, 1)
    P_ = [(-10, -12), (10, -12), (10, L + 10), (-dx - 12, L + 10), (-dx - 12, L - 10), (-10, L - 10)]
    for a, b in zip(P_, P_[1:] + P_[:1]): g.line(ox + a[0], oy + a[1], ox + b[0], oy + b[1], "cut")
    g.circ(ox, oy, 6.6); g.circ(ox - dx, oy + L, 9.0)
    g.line(ox - 10, oy + y1, ox + 10, oy + y1, "bend"); g.line(ox - 10, oy + y2, ox + 10, oy + y2, "bend")
    g.dimv(oy - 12, oy + L + 10, ox + 10, 22); g.dimh(ox - dx - 12, ox + 10, oy + L + 10, 16); g.dimv(oy, oy + y1, ox - 10, -14); g.dimv(oy + y1, oy + y2, ox - 10, -14); g.dimh(ox - dx, ox, oy + L - 10, -14)
    g.text(ox - dx - 12, oy + L + 34, "%s — %s" % (nm, ghi), 8)
    g.text(ox - dx - 12, oy - 34, "lệch ngang %g, dọc %g, bậc cao %g; nếp ở %g và %g từ tâm lỗ Ø6,6" % (dx, dy, dz, y1, y2), 7)
rows.append(g.save())
# ---------------------------------------------------------------- GC-07 tan nhiet
b = blk(2)[0]
g = Dwg("GC-07-tan-nhiet", "Tản nhiệt: đế nhôm 380 × 170 × 15, cánh ghép 85 × 1,5 × 90, khe 3,0", "Nhôm 6063-T5; mặt lắp mô-đun phay phẳng ≤ 0,05 mm / 100 mm, nhám Ra ≤ 1,6", 1, b[6], b[7] + 140, ["Đặt hàng theo yêu cầu: trở nhiệt ≤ 0,03 K/W ở 0,25 m³/s.", "Lỗ ren bắt mô-đun: theo datasheet mô-đun thật."])
g.rect(0, 140, b[6], b[7]); g.dimh(0, b[6], 140, -14); g.dimv(140, 140 + b[7], 0, -22); g.text(6, 140 + b[7] - 14, "MẶT ĐẾ (nhìn từ trên)", 9)
for cx in d.MODX:
    cx = cx + d.X0 - 30
    x0 = cx - 53.6; g.rect(x0, 140 + (190 - 23.5 - b[4]), 107.2, 47, "ref"); g.text(x0 + 4, 140 + 190 - b[4] - 20, "mô-đun flow2 107,2×47", 7); g.holes([(cx - 46.5, 140 + 190 - b[4]), (cx + 46.5, 140 + 190 - b[4])], 4.2)
g.text(120, 140 + b[7] - 14, "6 × M5 sâu 10 bắt mô-đun (2 lỗ / mô-đun, cách 93) — đối chiếu bản vẽ hãng trước khi khoan", 8)
for k, x in enumerate((68, 190, 312)): g.circ(x, 140 + 20, 4.2); 
g.text(80, 140 + 14, "3 × M4 sâu 8: NTC đầu cốt RT1–RT3", 8)
g.rect(0, 105, b[6], 15); g.text(6, 108, "đế 15", 7)
n = 85; pitch = (b[6] - 1.5) / (n - 1)
for i in range(n): g.rect(i * pitch, 15, 1.5, 90)
g.dimv(15, 105, 0, -22); g.text(6, 2, "MẶT CẮT NGANG: 85 cánh dày 1,5, bước %.2f, cao 90 (hướng gió vuông góc mặt giấy)" % pitch, 8)
rows.append(g.save())
# ---------------------------------------------------------------- GC-08 gia do 3 cam bien Hall AC
b = blk(40)[0]
g = Dwg("GC-08-gia-hall", "Giá đỡ 3 cảm biến Hall AC (bắt vách trước, trên mép trước bo P1)", "Thép tấm mạ kẽm 3 mm (hoặc nhôm 3 mm)", 1, b[6], b[7] + 40, ["Gấp 2 tai 20 mm ở hai đầu ngắn để bắt lên trụ/vách — chốt khi lắp thử.", "Lỗ cảm biến: 2 × Ø5,5 chéo 50 × 44,5 (LEM LA 205-S).", "Cáp pha 35 mm² luồn qua lỗ cảm biến, KHÔNG xuyên qua tấm."])
g.rect(0, 20, b[6], b[7]); g.dimh(0, b[6], 20, -14); g.dimv(20, 20 + b[7], 0, -22)
for h in [x for x in blk(9) if x[5] > 100]:
    cx, cy = h[3] - b[3] + 33, 20 + h[4] - b[4] + 28.25; g.rect(cx - 33, cy - 28.25, 66, 56.5, "ref"); g.holes([(cx - 25, cy - 22.25), (cx + 25, cy + 22.25)], 5.5)
rows.append(g.save())
# ---------------------------------------------------------------- GC-09 tam cach dien bo R
b = blk(41)[0]
g = Dwg("GC-09-tam-cach-dien-bo-R", "Tấm cách điện giữa bo rơ-le R và vách trái", "FR-4 hoặc polycarbonate V-0 dày 2 mm, CTI ≥ 175", 1, b[7], b[8], ["Lỗ trụ đỡ bo R: theo file PCB rb-acdc-r (6 lỗ Ø4,3).", "Bo R đứng, cạnh có cọc M6 ở phía trên."])
g.rect(0, 0, b[7], b[8]); g.dimh(0, b[7], 0, -18); g.dimv(0, b[8], 0, -22)
rows.append(g.save())
# ---------------------------------------------------------------- GC-10 tai rack 8U
g = Dwg("GC-10-tai-rack", "Tai rack 19 inch cao 8U (2 cái, trái/phải đối xứng), trải phẳng", "Thép tấm 3 mm, sơn hoặc mạ", 2, 21.3 + 40, 355.6, ["Gấp 90° theo đường gấp: cánh 21,3 ra mặt trước, cánh 40 bắt vào vách bên.", "Lỗ rack theo EIA-310: trong mỗi U (44,45) lỗ ở 6,35 / 22,225 / 38,1 — GHI THEO TRÍ NHỚ, đối chiếu tiêu chuẩn và tủ thật trước khi gia công.", "Tai chỉ giữ thiết bị; ~100 kg phải nằm trên ray đỡ hoặc khay."])
g.rect(0, 0, 61.3, 355.6); g.line(21.3, 0, 21.3, 355.6); g.dimh(0, 21.3, 0, -18); g.dimh(21.3, 61.3, 0, -18); g.dimv(0, 355.6, 0, -22)
g.holes([(8.75, 44.45 * u + o) for u in range(8) for o in (6.35, 38.1)], 7.0, "16 × Ø7 (2 lỗ ngoài của mỗi U)")
g.holes([(45, y) for y in (30, 130, 225.6, 325.6)], 4.5, "4 × Ø4,5 bắt vách bên")
rows.append(g.save())
# ---------------------------------------------------------------- GC-12 tam do cau chi DC, GC-13 thanh kep cap pha
b = blk(43)[0]
g = Dwg("GC-12-tam-do-cau-chi-DC", "Tấm đỡ cầu chì DC F5 / F6 (1 tấm, 2 cầu chì cạnh nhau)", "Tấm cách điện GPO-3 (UPGM 203) dày 6 mm, CTI ≥ 600", 1, b[6], b[7], ["Bắt thẳng lên nóc kênh gió GC-04 bằng 4 vít M5 chìm; đầu vít không nhô lên vùng dưới thân cầu chì.", "Lỗ bắt đế cầu chì: CHƯA khoan — lấy theo đế cầu chì thật sau khi chọn mã (khối trong mô hình là hộp giữ chỗ).", "Vát mép, không để ba-via; không khoan thêm lỗ trong vùng dưới thân cầu chì."])
g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22)
g.holes([(8, 8), (b[6] - 8, 8), (8, b[7] - 8), (b[6] - 8, b[7] - 8)], 5.5, "4 × Ø5,5 trụ M5")
for f in blk(8): g.rect(f[3] - b[3], f[4] - b[4], f[6], f[7], "ref"); g.text(f[3] - b[3] + 3, f[4] - b[4] + 90, "cầu chì", 7)
rows.append(g.save())
b = blk(44)[0]
g = Dwg("GC-13-kep-cap-pha", "Thanh kẹp 3 cáp pha 35 mm² (2 bộ, mỗi bộ 2 nửa)", "Nhựa POM hoặc GPO-3 dày 12 mm", 4, b[8], 22, ["Mỗi bộ gồm 2 nửa úp vào nhau, 3 rãnh bán nguyệt cho cáp.", "Đường kính rãnh Ø13 là ƯỚC LƯỢNG cho cáp mềm 35 mm² — đo cáp thật trước khi gia công.", "Bắt vào vách trái bằng 2 vít M4 xuyên cả hai nửa; đặt trong khe giữa vách và tản nhiệt."])
g.rect(0, 0, b[8], 11); g.rect(0, 11, b[8], 11); g.dimh(0, b[8], 0, -18); g.dimv(0, 22, 0, -22)
for x in (24, 56, 88): g.circ(x, 11, 13)
g.holes([(8, 11), (b[8] - 8, 11)], 4.5, "2 × Ø4,5 (M4)")
g.dimh(24, 56, 22, 14); g.dimh(56, 88, 22, 14)
rows.append(g.save())
# ---------------------------------------------------------------- GC-14 tam cach dien giua bo driver va bo P1 (D-1)
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import driver_d1 as DD
b = blk(49)[0]
g = Dwg("GC-14-tam-cach-dien-duoi-bo-driver", "Tấm cách điện giữa bo driver (úp ngang) và bo P1", "Polycarbonate UL 94 V-0 dày 0,5 mm (hoặc Formex GK-17)", 3, b[6], b[7], ["Luồn vào 4 trụ nhựa M3 × 11, nằm giữa hai bo; che toàn bộ dải hạ áp của bo driver.", "5 cửa sổ cho các cụm chân cắm bo–bo; vị trí theo tools/driver_d1.py.", "Gốc toạ độ = góc bo driver phía tụ; kiểm lại với bo thật trước khi cắt."])
g.rect(0, 0, b[6], b[7]); g.dimh(0, b[6], 0, -18); g.dimv(0, b[7], 0, -22)
g.holes([(u - DD.U0, v - DD.V0) for (u, v, r) in DD.HOLES], 3.5, "4 × Ø3,5 trụ nhựa")
for ns in ((1, 2, 9), (3, 4), (5, 6), (7, 8)):
    pts = [(u - DD.U0, v - DD.V0) for n in ns for (u, v) in DD.PINS[n]]; xs = [q[0] for q in pts]; ys = [q[1] for q in pts]
    g.rect(min(xs) - 3, min(ys) - 3, max(xs) - min(xs) + 6, max(ys) - min(ys) + 6)
rows.append(g.save())
# ---------------------------------------------------------------- GC-15 tam huong gio gian tu bus
bb = blk(52); top = max(bb, key=lambda q: q[6] * q[7]); vs = [q for q in bb if q[7] == 2]
x0 = min(q[3] for q in vs); x1 = max(q[3] + q[6] for q in vs); z0 = min(q[5] for q in vs); z1 = max(q[5] + q[8] for q in vs)
g = Dwg("GC-15-tam-huong-gio-tu", "Tấm hướng gió giàn tụ bus: vách chắn có cửa sổ (trái) + hầm chữ U trải phẳng (phải)", "Polycarbonate UL 94 V-0 dày 2 mm (hoặc FR-4 2 mm); uốn nóng 2 đường cho hầm chữ U", 1, (x1 - x0) + 40 + top[6] + 2 * 69, max(z1 - z0, top[7]), ["Vách chắn dựng ở sau hàng tụ film, trước giàn tụ hóa; mép trên sát sàn điều khiển, mép dưới cách mặt bo P1 khoảng 5 mm.", "Hầm chữ U úp trên 24 tụ: nóc cách đỉnh tụ 3–4 mm, hai vách bên cách thân tụ ≥ 10 mm; treo dưới sàn điều khiển bằng 4 trụ nhựa M4 dài 30.", "Khoét rãnh cho cáp pha (bên trái) và cáp DC (bên phải) theo thực tế khi lắp; bịt khe bằng xốp.", "KHÔNG dùng chi tiết kim loại; kiểm khe tới linh kiện cao trên bo P1 (tụ film, điện trở cân bằng) với bo thật trước khi cắt."])
g.rect(0, 0, x1 - x0, z1 - z0); g.rect(top[3] - x0, z1 - top[5], top[6], top[5] - z0); g.dimh(0, x1 - x0, 0, -18); g.dimv(0, z1 - z0, 0, -22); g.text(top[3] - x0 + 60, 50, "CỬA SỔ %d × %d" % (top[6], top[5] - z0), 9)
ux = (x1 - x0) + 40; g.rect(ux, 0, top[6] + 138, top[7]); g.line(ux + 69, 0, ux + 69, top[7]); g.line(ux + 69 + top[6], 0, ux + 69 + top[6], top[7])
g.dimh(ux, ux + 69, 0, -18); g.dimh(ux + 69, ux + 69 + top[6], 0, -18); g.dimv(top[7], 0, ux + top[6] + 138, 20); g.text(ux + 150, 80, "NÓC (2 đường uốn 90°)", 9)
g.holes([(ux + 69 + a, c) for a in (20, top[6] - 20) for c in (20, top[7] - 20)], 4.5, "4 × Ø4,5 trụ treo")
rows.append(g.save())
# ---------------------------------------------------------------- GC-16 tam lot cach dien duoi bo P2 va bo S
bb = sorted(blk(53), key=lambda q: -q[6]); a_, b_ = bb[0], bb[1]
g = Dwg("GC-16-tam-lot-cach-dien-P2-S", "Tấm lót cách điện dưới bo P2 (trái) và bo S (phải)", "FR-4 hoặc polycarbonate UL 94 V-0 dày 1 mm, CTI ≥ 175", 1, a_[6] + 40 + b_[6], max(a_[7], b_[7]), ["Lót giữa sàn sau (thép) và bo; rộng hơn mép bo 4 mm mỗi phía.", "Khoét lỗ Ø8 tại các trụ đỡ bo theo vị trí lỗ bắt của bo thật.", "Bo R đã có tấm GC-09."])
g.rect(0, 0, a_[6], a_[7]); g.dimh(0, a_[6], 0, -18); g.dimv(0, a_[7], 0, -22); g.text(20, 30, "dưới bo P2", 9)
g.rect(a_[6] + 40, 0, b_[6], b_[7]); g.dimh(a_[6] + 40, a_[6] + 40 + b_[6], 0, -18); g.dimv(b_[7], 0, a_[6] + 40 + b_[6], 20); g.text(a_[6] + 60, 30, "dưới bo S", 9)
rows.append(g.save())
# ---------------------------------------------------------------- GC-17 khung giu tam loc bui chung cho 3 quat 120
g = Dwg("GC-17-khung-loc-bui", "Khung giữ tấm lọc bụi chung cho 3 quạt 120 (tháo từ mặt trước)", "Thép tấm mạ kẽm 1 mm hoặc nhôm 1,5 mm; sơn tĩnh điện", 1, 376, 136,
        ["Tấm lọc G3 cắt 360 × 120, kẹp giữa khung và mặt trước.", "Bước lỗ quạt 105 × 105 và cửa Ø116 là kích thước thông dụng của quạt 120, CHƯA đối chiếu bản vẽ Sanyo Denki.", "4 vít tai hồng M4 để tháo không cần dụng cụ."])
g.rect(0, 0, 376, 136); g.dimh(0, 376, 0, -18); g.dimv(0, 136, 0, -22)
for i in range(3):
    cx = 68 + 120 * i; g.circ(cx, 68, 116); g.holes([(cx + a, 68 + b) for a in (-52.5, 52.5) for b in (-52.5, 52.5)], 4.5)
g.holes([(4, 68), (372, 68), (128, 4), (248, 132)], 4.5, None); g.dimh(68, 188, 136, 14); g.dimh(15.5, 120.5, 136, 30); g.text(8, 122, "3 × cửa Ø116; 12 × Ø4,5 (bước 105); 4 × Ø4,5 bắt khung", 8)
rows.append(g.save())
with open(OUT + "/danh-muc-chi-tiet.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Ma ban ve", "Ten chi tiet", "Vat lieu", "So luong"]); w.writerows(rows)
    w.writerow(["(mua san)", "Ray do / khay rack 19 inch chiu >= 150 kg, sau >= 850", "", "1 bo"]); w.writerow(["(mua san)", "Ong co nhiet >= 2 kV cho thanh cai", "", "~2 m"])
print("da ve %d chi tiet -> %s" % (len(rows), OUT))
