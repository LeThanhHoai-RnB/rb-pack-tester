"""miniplot.py - ve do thi PNG bang PIL (may chua co matplotlib).
plot(file, panels, title)  voi panels = [dict(ylabel=..., series=[(x, y, nhan, mau)], ylim=None, xlabel=None), ...]"""
from PIL import Image, ImageDraw, ImageFont
import math
COL = ["#1f77b4", "#d62728", "#2ca02c", "#ff7f0e", "#9467bd", "#8c564b", "#17becf", "#7f7f7f"]
def _font(sz):
    try: return ImageFont.truetype("arial.ttf", sz)
    except Exception: return ImageFont.load_default()
def _ticks(lo, hi, n=6):
    if hi <= lo: hi = lo + 1
    raw = (hi - lo) / n; p = 10 ** math.floor(math.log10(raw)); m = raw / p
    st = (1 if m < 1.5 else 2 if m < 3.5 else 5 if m < 7.5 else 10) * p
    t = math.ceil(lo / st) * st; out = []
    while t <= hi + st * 1e-6: out.append(round(t, 12)); t += st
    return out
def _fmt(v):
    if v == 0: return "0"
    a = abs(v)
    if a >= 1e4 or a < 1e-3: return "%.2g" % v
    return ("%.4g" % v)
def plot(fname, panels, title="", W=1500, ph=330, maxpts=3000):
    S = 2
    H = 70 + ph * len(panels) + 20
    im = Image.new("RGB", (W * S, H * S), "white"); d = ImageDraw.Draw(im)
    fT, fA, fS = _font(22 * S), _font(15 * S), _font(13 * S)
    d.text((70 * S, 14 * S), title, fill="black", font=fT)
    L, R = 95, 30
    for pi, p in enumerate(panels):
        top = 60 + pi * ph; bot = top + ph - 62
        xs = [x for (x, y, *_r) in p["series"] for x in (x[0], x[-1])]
        xlo, xhi = p.get("xlim", (min(xs), max(xs)))
        if p.get("ylim"): ylo, yhi = p["ylim"]
        else:
            ylo = min(min(y) for (x, y, *_r) in p["series"]); yhi = max(max(y) for (x, y, *_r) in p["series"])
            pad = (yhi - ylo) * 0.07 or 1.0; ylo -= pad; yhi += pad
        X = lambda v: (L + (v - xlo) / (xhi - xlo) * (W - L - R)) * S
        Y = lambda v: (bot - (v - ylo) / (yhi - ylo) * (bot - top)) * S
        for tv in _ticks(ylo, yhi):
            d.line([(L * S, Y(tv)), ((W - R) * S, Y(tv))], fill="#dddddd", width=S)
            s = _fmt(tv); d.text((L * S - d.textlength(s, font=fS) - 6 * S, Y(tv) - 8 * S), s, fill="black", font=fS)
        for tv in _ticks(xlo, xhi, 10):
            d.line([(X(tv), top * S), (X(tv), bot * S)], fill="#eeeeee", width=S)
            s = _fmt(tv); d.text((X(tv) - d.textlength(s, font=fS) / 2, bot * S + 4 * S), s, fill="black", font=fS)
        d.rectangle([L * S, top * S, (W - R) * S, bot * S], outline="black", width=S)
        d.text((8 * S, top * S), p.get("ylabel", ""), fill="black", font=fA)
        if p.get("xlabel"): d.text(((W - R) * S - d.textlength(p["xlabel"], font=fA), bot * S + 22 * S), p["xlabel"], fill="black", font=fA)
        lx = (L + 12) * S
        for si, (x, y, lab, *c) in enumerate(p["series"]):
            col = c[0] if c else COL[si % len(COL)]
            n = len(x); st = max(1, n // maxpts)
            if p.get("logx"): pass
            pts = []
            if st > 1:   # giu min/max moi khoang de khong mat dinh
                for i in range(0, n - st, st):
                    seg = y[i:i + st]; lo_, hi_ = float(min(seg)), float(max(seg)); xv = X(float(x[i]))
                    pts.append((xv, Y(min(max(lo_, ylo), yhi)))); pts.append((xv, Y(min(max(hi_, ylo), yhi))))
            else:
                pts = [(X(float(a)), Y(min(max(float(b), ylo), yhi))) for a, b in zip(x, y)]
            if len(pts) > 1: d.line(pts, fill=col, width=int(1.6 * S))
            d.line([(lx, (top + 12) * S), (lx + 26 * S, (top + 12) * S)], fill=col, width=3 * S)
            d.text((lx + 32 * S, (top + 3) * S), lab, fill="black", font=fS); lx += 46 * S + d.textlength(lab, font=fS)
    im = im.resize((W, H), Image.LANCZOS); im.save(fname)
def bars(fname, x, y, title, xlabel, ylabel, W=1500, H=420, limit=None):
    S = 2; im = Image.new("RGB", (W * S, H * S), "white"); d = ImageDraw.Draw(im)
    fT, fS = _font(22 * S), _font(13 * S)
    d.text((70 * S, 12 * S), title, fill="black", font=fT)
    L, R, top, bot = 95, 30, 60, H - 60
    yhi = max(max(y) * 1.15, 1e-9)
    X = lambda v: (L + (v - min(x) + 1) / (max(x) - min(x) + 2) * (W - L - R)) * S
    Y = lambda v: (bot - v / yhi * (bot - top)) * S
    for tv in _ticks(0, yhi):
        d.line([(L * S, Y(tv)), ((W - R) * S, Y(tv))], fill="#dddddd", width=S); s = _fmt(tv)
        d.text((L * S - d.textlength(s, font=fS) - 6 * S, Y(tv) - 8 * S), s, fill="black", font=fS)
    bw = (W - L - R) / (max(x) - min(x) + 2) * 0.6 * S
    for a, b in zip(x, y):
        d.rectangle([X(a) - bw / 2, Y(b), X(a) + bw / 2, Y(0)], fill="#1f77b4")
        if a % 2 == 1 or len(x) < 30: d.text((X(a) - 6 * S, bot * S + 4 * S), str(a), fill="black", font=fS)
    if limit is not None: d.line([(L * S, Y(limit)), ((W - R) * S, Y(limit))], fill="#d62728", width=2 * S)
    d.rectangle([L * S, top * S, (W - R) * S, bot * S], outline="black", width=S)
    d.text((8 * S, (top - 22) * S), ylabel, fill="black", font=fS); d.text(((W - R) * S - d.textlength(xlabel, font=fS), (bot + 26) * S), xlabel, fill="black", font=fS)
    im.resize((W, H), Image.LANCZOS).save(fname)
