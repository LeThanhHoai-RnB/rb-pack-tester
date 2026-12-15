"""gc_lib.py - lop Dwg ve ban ve chi tiet (PNG + SVG + DXF). Chep tu cad/acdc-pfc/thiet-ke-20261212/tools/gen_gia_cong.py (ma cua Red-Blue), chi doi dong chu chan trang."""
import os
from PIL import Image, ImageDraw, ImageFont
OUT = os.path.dirname(os.path.abspath(__file__))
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
        tx(24, y0 + 106, "RB DC/DC 50 kW + tủ PA-1 — sinh từ mo-hinh/vo_data.py, tu_data.py bằng ban-ve/gen_gia_cong.py", 8, "#777")
        nm = "%s/%s" % (OUT, s.ma)
        im.save(nm + ".png"); open(nm + ".svg", "w", encoding="utf-8").write('<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d"><rect width="100%%" height="100%%" fill="white"/>%s</svg>' % (W_, H_, W_, H_, "".join(svg)))
        open(nm + ".dxf", "w", encoding="ascii", errors="replace").write("\n".join(dxf + ["0", "ENDSEC", "0", "EOF"]) + "\n")
        return (s.ma, s.ten, s.vl, s.sl)
