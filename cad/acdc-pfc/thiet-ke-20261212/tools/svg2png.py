"""svg2png.py <in.svg> <out.png> [px_moi_mm]  - raster hoa SVG do KiCad xuat (path M/L, circle, rect) bang PIL.
Chi de XEM NHANH; ban chinh la file .kicad_sch / PDF / SVG."""
import sys, re
from PIL import Image, ImageDraw
Image.MAX_IMAGE_PIXELS = None
t = open(sys.argv[1], encoding="utf-8").read()
sc = float(sys.argv[3]) if len(sys.argv) > 3 else 5.0
m = re.search(r'viewBox="[\d.]+ [\d.]+ ([\d.]+) ([\d.]+)"', t)
W, H = float(m.group(1)), float(m.group(2))
im = Image.new("RGB", (int(W * sc), int(H * sc)), "white"); d = ImageDraw.Draw(im)
col, wid, fill = "#000000", 1, None
for tok in re.finditer(r'<g style="([^"]*)"|<path[^>]*?\sd="([^"]*)"|<circle cx="([\d.-]+)" cy="([\d.-]+)" r="([\d.-]+)"|<rect x="([\d.-]+)" y="([\d.-]+)" width="([\d.-]+)" height="([\d.-]+)"', t):
    if tok.group(1) is not None:
        st = tok.group(1)
        c = re.search(r'stroke:(#[0-9A-Fa-f]{6})', st); col = c.group(1) if c else col
        w = re.search(r'stroke-width:([\d.]+)', st); wid = max(1, int(round(float(w.group(1)) * sc))) if w else 1
        fl = re.search(r'fill:(#[0-9A-Fa-f]{6})', st); fill = fl.group(1) if fl else None
    elif tok.group(2) is not None:
        if "A" in tok.group(2): continue
        pts = [(float(a) * sc, float(b) * sc) for a, b in re.findall(r'(-?[\d.]+)[ ,](-?[\d.]+)', tok.group(2))]
        if len(pts) >= 2:
            if fill and "Z" in tok.group(2) and len(pts) > 2: d.polygon(pts, fill=fill, outline=col)
            else: d.line(pts, fill=col, width=wid)
    elif tok.group(3) is not None:
        x, y, r = (float(tok.group(i)) * sc for i in (3, 4, 5))
        d.ellipse((x - r, y - r, x + r, y + r), outline=col, fill=fill, width=wid)
    else:
        x, y, w, h = (float(tok.group(i)) * sc for i in (6, 7, 8, 9))
        if w < W * sc * 0.99: d.rectangle((x, y, x + w, y + h), outline=col, fill=fill, width=wid)
im.save(sys.argv[2]); print(im.size)
