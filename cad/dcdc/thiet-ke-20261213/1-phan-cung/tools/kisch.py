"""kisch.py - bo sinh schematic KiCad (.kicad_sch) toi gian cho thiet ke clean-room Red-Blue.
Tu dinh nghia ky hieu (khong lay tu thu vien hang nao). Don vi mm, luoi 1.27.
Toa do schematic: y huong xuong. Ky hieu KHONG xoay (co bien the _V/_H)."""
import uuid, math

def U(): return str(uuid.uuid4())
def f(v): return ("%.3f" % v).rstrip("0").rstrip(".")
FONT = "(effects (font (size 1.27 1.27)))"
STK = "(stroke (width 0.254) (type default)) (fill (type none))"

# ------------------------------------------------------------------ ky hieu
class SymDef:
    def __init__(self, name, ref, units):
        # units: list of (graphics_sexpr_list, pins[(num,name,x,y,ang,len)])  toa do ky hieu (y huong len)
        self.name, self.ref, self.units = name, ref, units
        self.hide_pins = True
    def sexpr(self):
        o = ['(symbol "rb:%s" %s (exclude_from_sim no) (in_bom yes) (on_board yes)' % (
            self.name, '(pin_numbers (hide yes)) (pin_names (offset 0.5) (hide yes))' if self.hide_pins else '(pin_names (offset 0.8))')]
        o.append('(property "Reference" "%s" (at 0 0 0) %s)' % (self.ref, FONT))
        o.append('(property "Value" "%s" (at 0 0 0) %s)' % (self.name, FONT))
        o.append('(property "Footprint" "" (at 0 0 0) (effects (font (size 1.27 1.27)) (hide yes)))')
        o.append('(property "Datasheet" "" (at 0 0 0) (effects (font (size 1.27 1.27)) (hide yes)))')
        for i, (gfx, pins) in enumerate(self.units, 1):
            o.append('(symbol "%s_%d_1"' % (self.name, i))
            o.extend(gfx)
            for (num, nm, x, y, ang, ln) in pins:
                o.append('(pin passive line (at %s %s %d) (length %s) (name "%s" %s) (number "%s" %s))' % (
                    f(x), f(y), ang, f(ln), nm, FONT, num, FONT))
            o.append(')')
        o.append(')')
        return "\n".join(o)
    def pinpos(self, unit, x, y):
        return {num: (round(x + px, 3), round(y - py, 3)) for (num, nm, px, py, a, l) in self.units[unit - 1][1]}

def line(*pts): return '(polyline (pts %s) %s)' % (" ".join("(xy %s %s)" % (f(x), f(y)) for x, y in pts), STK)
def rect(x1, y1, x2, y2, fill=False):
    return '(rectangle (start %s %s) (end %s %s) (stroke (width 0.254) (type default)) (fill (type %s)))' % (
        f(x1), f(y1), f(x2), f(y2), "background" if fill else "none")
def circ(x, y, r): return '(circle (center %s %s) (radius %s) %s)' % (f(x), f(y), f(r), STK)
def arc(x1, y1, xm, ym, x2, y2):
    return '(arc (start %s %s) (mid %s %s) (end %s %s) %s)' % (f(x1), f(y1), f(xm), f(ym), f(x2), f(y2), STK)
def txt(s, x, y, size=1.0):
    return '(text "%s" (at %s %s 0) (effects (font (size %s %s))))' % (s, f(x), f(y), f(size), f(size))

SYMS = {}
def defsym(name, ref, units):
    SYMS[name] = SymDef(name, ref, units); return SYMS[name]

def _two(name, ref, gfx_v, half=3.81, plen=1.27):
    """tao bien the _V (pin 1 tren, 2 duoi) va _H (pin 1 trai, 2 phai) tu do hoa dung."""
    defsym(name + "_V", ref, [(gfx_v, [("1", "1", 0, half, 270, plen), ("2", "2", 0, -half, 90, plen)])])
    # xoay do hoa 90 do: (x,y)->(-y... ) lam thu cong bang cach thay the toa do
    import re
    def rot(s):
        def r2(m): return "(xy %s %s)" % (f(-float(m.group(2))), f(float(m.group(1))))
        s = re.sub(r"\(xy (-?[\d.]+) (-?[\d.]+)\)", r2, s)
        for key in ("start", "end", "mid", "center", "at"):
            s = re.sub(r"\(%s (-?[\d.]+) (-?[\d.]+)" % key, lambda m, k=key: "(%s %s %s" % (k, f(-float(m.group(2))), f(float(m.group(1)))), s)
        return s
    gh = [rot(g) for g in gfx_v]
    defsym(name + "_H", ref, [(gh, [("1", "1", -half, 0, 0, plen), ("2", "2", half, 0, 180, plen)])])

# R, C, CP, L, D, FUSE, MOV, NTC, SW(tiep diem), COIL
_two("R", "R", [rect(-1.016, -2.54, 1.016, 2.54)])
_two("C", "C", [line((-2.032, 0.508), (2.032, 0.508)), line((-2.032, -0.508), (2.032, -0.508))], half=2.54, plen=2.032)
_two("CP", "C", [line((-2.032, 0.508), (2.032, 0.508)), line((-2.032, -0.508), (2.032, -0.508)),
                 line((-1.9, 1.6), (-0.9, 1.6)), line((-1.4, 2.1), (-1.4, 1.1))], half=2.54, plen=2.032)
_two("L", "L", [arc(0, 2.54, 0.85, 1.693, 0, 0.847), arc(0, 0.847, 0.85, 0, 0, -0.847), arc(0, -0.847, 0.85, -1.693, 0, -2.54)])
_two("D", "D", [line((-1.27, 1.27), (1.27, 1.27), (0, -1.27), (-1.27, 1.27)), line((-1.27, -1.27), (1.27, -1.27))], half=2.54, plen=1.27)
_two("FUSE", "F", [rect(-0.762, -2.54, 0.762, 2.54), line((0, 2.54), (0, -2.54))])
_two("MOV", "RV", [rect(-1.016, -2.54, 1.016, 2.54), line((-1.8, -2.2), (-1.8, -1.4), (1.8, 1.4), (1.8, 2.2))])
_two("NTC", "RT", [rect(-1.016, -2.54, 1.016, 2.54), line((-1.8, -2.2), (1.8, 2.2)), txt("t", 2.4, -1.6, 0.9)])
_two("SW", "K", [circ(0, 1.9, 0.38), circ(0, -1.9, 0.38), line((0, -1.52), (1.5, 1.9)), line((0, 2.28), (0, 2.54)), line((0, -2.28), (0, -2.54))])
_two("COIL", "K", [rect(-1.5, -2.54, 1.5, 2.54), line((-1.5, -1.2), (1.5, 1.2))])
_two("LED", "D", [line((-1.27, 1.27), (1.27, 1.27), (0, -1.27), (-1.27, 1.27)), line((-1.27, -1.27), (1.27, -1.27)),
                  line((1.8, 0.5), (2.8, -0.5)), line((1.8, -0.6), (2.8, -1.6))], half=2.54, plen=1.27)

# IGBT + diode nguoc: C tren, E duoi, G trai
defsym("IGBT", "Q", [([
    line((-2.54, 0), (-1.27, 0)), line((-1.27, 1.9), (-1.27, -1.9)), line((-0.76, 1.9), (-0.76, -1.9)),
    line((-0.76, 1.0), (0, 2.54), (0, 3.81)), line((-0.76, -1.0), (0, -2.54), (0, -3.81)),
    line((-0.5, -1.9), (0, -2.54), (-0.75, -2.3)),
    line((0, 3.2), (2.54, 3.2), (2.54, 0.8)), line((0, -3.2), (2.54, -3.2), (2.54, -0.8)),
    line((1.6, -0.8), (3.48, -0.8), (2.54, 0.8), (1.6, -0.8)), line((1.6, 0.8), (3.48, 0.8)),
], [("C", "C", 0, 5.08, 270, 1.27), ("G", "G", -5.08, 0, 0, 2.54), ("E", "E", 0, -5.08, 90, 1.27)])])
# N-MOSFET nho (driver tai): D tren, S duoi, G trai
defsym("NMOS", "Q", [([
    line((-2.54, 0), (-1.27, 0)), line((-1.27, 1.9), (-1.27, -1.9)), line((-0.76, 1.9), (-0.76, -1.9)),
    line((-0.76, 1.3), (0, 1.3), (0, 2.54)), line((-0.76, -1.3), (0, -1.3), (0, -2.54)), line((-0.76, 0), (0, 0), (0, -1.3)),
], [("D", "D", 0, 3.81, 270, 1.27), ("G", "G", -5.08, 0, 0, 2.54), ("S", "S", 0, -3.81, 90, 1.27)])])

def box(name, ref, left=(), right=(), top=(), bottom=(), w=None, title=None):
    """IC dang hop. Moi pin: 'TEN' (so pin tu dong) hoac ('so','TEN'). Tra SymDef; pin tra theo TEN."""
    n = max(len(left), len(right), 1)
    h = (n + 1) * 2.54
    nw = max(len(top), len(bottom))
    if w is None:
        w = max(10.16, 2.54 * (nw + 1), 5.08 * math.ceil((max([len(p) for p in list(left) + [""]]) + max([len(p) for p in list(right) + [""]])) * 1.1 / 5.08 + 1))
    w = 5.08 * math.ceil(w / 5.08)
    x0, y0 = -w / 2, h / 2
    y0 = 2.54 * round(y0 / 2.54)
    pins = []
    for i, p in enumerate(left):
        if p: pins.append((p, p, x0 - 2.54, y0 - 2.54 * (i + 1), 0, 2.54))
    for i, p in enumerate(right):
        if p: pins.append((p, p, -x0 + 2.54, y0 - 2.54 * (i + 1), 180, 2.54))
    for i, p in enumerate(top):
        if p: pins.append((p, p, x0 + 2.54 * (i + 1), y0 + 2.54, 270, 2.54))
    for i, p in enumerate(bottom):
        if p: pins.append((p, p, x0 + 2.54 * (i + 1), y0 - h - 2.54, 90, 2.54))
    s = defsym(name, ref, [([rect(x0, y0, -x0, y0 - h, True)], pins)])
    s.hide_pins = False
    s.size = (w, h)
    return s

# ------------------------------------------------------------------ sheet
class Project:
    def __init__(self, name):
        self.name = name; self.root_uuid = U(); self.sheets = []; self.cnt = {}; self.bom = []
    def ref(self, prefix):
        self.cnt[prefix] = self.cnt.get(prefix, 0) + 1
        return "%s%d" % (prefix, self.cnt[prefix])

class Sheet:
    def __init__(self, prj, fname, title, paper="A1"):
        self.prj, self.fname, self.title, self.paper = prj, fname, title, paper
        self.uuid = U(); self.items = []; self.segs = []; self.pinpts = []; self.used = set()
        self.page = len(prj.sheets) + 2
        prj.sheets.append(self)
    def path(self): return "/%s/%s" % (self.prj.root_uuid, self.uuid)
    def sym(self, name, ref, value, x, y, unit=1, cls="", note="", bom=True, board=None):
        sd = SYMS[name]; self.used.add(name)
        if ref[-1].isdigit() is False: ref = self.prj.ref(ref)
        x, y = round(x / 1.27) * 1.27, round(y / 1.27) * 1.27
        vals = self.prj.__dict__.setdefault("vals", {})
        value = vals.setdefault(ref, value)   # cac unit cua cung 1 linh kien phai cung gia tri
        board = self.prj.__dict__.setdefault("boards", {}).setdefault(ref, board or getattr(self, "board", ""))
        pp = sd.pinpos(unit, x, y)
        # vi tri chu
        xs = [p[0] for p in pp.values()] + [x]; ys = [p[1] for p in pp.values()] + [y]
        if hasattr(sd, "size"):
            rx, ry = x - sd.size[0] / 2, y - sd.size[1] / 2 - 1.5; vx, vy = x - sd.size[0] / 2, y + sd.size[1] / 2 + 2.2; just = "(justify left)"
            ry = y - 2.54 * round(sd.size[1] / 2 / 2.54) - 1.5; vy = ry + sd.size[1] + 3.7
        elif name.endswith("_H"):
            rx, ry, vx, vy, just = x, y - 2.6, x, y + 2.8, ""
        else:
            rx, ry, vx, vy, just = x + 2.2, y - 1.1, x + 2.2, y + 1.3, "(justify left)"
            if name in ("IGBT",): rx, vx = x + 4.2, x + 4.2
        pins = " ".join('(pin "%s" (uuid "%s"))' % (num, U()) for (num, *_r) in sd.units[unit - 1][1])
        self.items.append(
            '(symbol (lib_id "rb:%s") (at %s %s 0) (unit %d) (exclude_from_sim no) (in_bom yes) (on_board yes) (dnp no) (uuid "%s")\n'
            ' (property "Reference" "%s" (at %s %s 0) (effects (font (size 1.27 1.27)) %s))\n'
            ' (property "Value" "%s" (at %s %s 0) (effects (font (size 1.27 1.27)) %s))\n'
            ' (property "Footprint" "" (at %s %s 0) (effects (font (size 1.27 1.27)) (hide yes)))\n'
            ' (property "Datasheet" "" (at %s %s 0) (effects (font (size 1.27 1.27)) (hide yes)))\n'
            ' (property "Cap_linh_kien" "%s" (at %s %s 0) (effects (font (size 1.27 1.27)) (hide yes)))\n'
            ' (property "Bo" "%s" (at %s %s 0) (effects (font (size 1.27 1.27)) (hide yes)))\n'
            ' %s\n (instances (project "%s" (path "%s" (reference "%s") (unit %d)))))' % (
                name, f(x), f(y), unit, U(), ref, f(rx), f(ry), just, value, f(vx), f(vy), just,
                f(x), f(y), f(x), f(y), cls.replace('"', "'"), f(x), f(y), board, f(x), f(y), pins, self.prj.name, self.path(), ref, unit))
        for p in pp.values(): self.pinpts.append(p)
        if bom and unit == 1: gc = self.prj.__dict__.setdefault("gcnt", {}); g = getattr(self, "group", ""); gc[g] = gc.get(g, 0) + 1; self.prj.bom.append((ref, value, cls, note, self.title, board, g, gc[g]))
        # tra pin theo ten va theo so
        out = dict(pp)
        for (num, nm, *_r) in sd.units[unit - 1][1]: out[nm] = pp[num]
        out["ref"] = ref; out["xy"] = (x, y)
        return out
    def w(self, *pts):
        """day noi; hai diem khong thang hang -> gap chu L (ngang truoc)."""
        sn = lambda p: (round(round(p[0] / 1.27) * 1.27, 3), round(round(p[1] / 1.27) * 1.27, 3))
        pts = [sn(p) for p in pts]
        P = [pts[0]]
        for q in pts[1:]:
            a = P[-1]
            if abs(a[0] - q[0]) > 1e-6 and abs(a[1] - q[1]) > 1e-6: P.append((q[0], a[1]))
            P.append(q)
        for a, b in zip(P, P[1:]):
            if a == b: continue
            self.segs.append((a, b))
            self.items.append('(wire (pts (xy %s %s) (xy %s %s)) (stroke (width 0) (type default)) (uuid "%s"))' % (f(a[0]), f(a[1]), f(b[0]), f(b[1]), U()))
    def wv(self, a, b):
        """nhu w nhung di doc truoc."""
        if abs(a[0] - b[0]) > 1e-6 and abs(a[1] - b[1]) > 1e-6: self.w(a, (a[0], b[1])); self.w((a[0], b[1]), b)
        else: self.w(a, b)
    def lab(self, pt, name, d="R", g=False, stub=2.54):
        dx, dy = {"R": (stub, 0), "L": (-stub, 0), "U": (0, -stub), "D": (0, stub)}[d]
        pt = (round(round(pt[0] / 1.27) * 1.27, 3), round(round(pt[1] / 1.27) * 1.27, 3))
        q = (round(pt[0] + dx, 3), round(pt[1] + dy, 3))
        if stub: self.w(pt, q)
        ang = {"R": 0, "L": 180, "U": 90, "D": 270}[d]
        jus = "(justify right)" if d in ("L", "D") else "(justify left)"
        if g:
            self.items.append('(global_label "%s" (shape passive) (at %s %s %d) (effects (font (size 1.27 1.27)) %s) (uuid "%s")\n'
                              ' (property "Intersheetrefs" "${INTERSHEET_REFS}" (at 0 0 0) (effects (font (size 1.27 1.27)) (hide yes))))' % (name, f(q[0]), f(q[1]), ang, jus, U()))
        else:
            jus = "(justify right bottom)" if d in ("L", "D") else "(justify left bottom)"
            self.items.append('(label "%s" (at %s %s %d) (effects (font (size 1.27 1.27)) %s) (uuid "%s"))' % (name, f(q[0]), f(q[1]), ang, jus, U()))
        return q
    def nc(self, pt):
        self.items.append('(no_connect (at %s %s) (uuid "%s"))' % (f(pt[0]), f(pt[1]), U()))
    def text(self, x, y, s, size=2.0, bold=False):
        s = s.replace('"', "'").replace("\n", "\\n")
        self.items.append('(text "%s" (exclude_from_sim no) (at %s %s 0) (effects (font (size %s %s)%s) (justify left top)) (uuid "%s"))' % (
            s, f(x), f(y), f(size), f(size), " (bold yes)" if bold else "", U()))
    def frame(self, x1, y1, x2, y2, title):
        self.items.append('(rectangle (start %s %s) (end %s %s) (stroke (width 0.2) (type dash)) (fill (type none)) (uuid "%s"))' % (f(x1), f(y1), f(x2), f(y2), U()))
        self.text(x1 + 2, y1 + 1.5, title, 2.5, True)
    def _junctions(self):
        ends = {}
        for a, b in self.segs:
            for p in (a, b): ends[p] = ends.get(p, 0) + 1
        for p in self.pinpts: ends[p] = ends.get(p, 0) + 1
        js = set()
        for p, n in ends.items():
            if n >= 3: js.add(p)
            for a, b in self.segs:
                if p == a or p == b: continue
                if abs(a[0] - b[0]) < 1e-6 and abs(p[0] - a[0]) < 1e-6 and min(a[1], b[1]) < p[1] < max(a[1], b[1]): js.add(p)
                if abs(a[1] - b[1]) < 1e-6 and abs(p[1] - a[1]) < 1e-6 and min(a[0], b[0]) < p[0] < max(a[0], b[0]): js.add(p)
        return ['(junction (at %s %s) (diameter 0) (color 0 0 0 0) (uuid "%s"))' % (f(x), f(y), U()) for x, y in js]
    def write(self, folder, rev="A", date="2026-12-12"):
        o = ['(kicad_sch (version 20231120) (generator "rb_kisch") (generator_version "1.0") (uuid "%s") (paper %s)' % (self.uuid, ('"User" ' + self.paper[5:]) if self.paper.startswith("User") else '"%s"' % self.paper),
             '(title_block (title "%s") (date "%s") (rev "%s") (company "Red-Blue - clean-room - CAN KY SU DTCS REVIEW TRUOC KHI CHE TAO"))' % (self.title, date, rev),
             '(lib_symbols'] + [SYMS[n].sexpr() for n in sorted(self.used)] + [')']
        o += self._junctions() + self.items
        o.append(')')
        open(folder + "/" + self.fname, "w", encoding="utf-8").write("\n".join(o))

def write_root(prj, folder, title, notes, paper="A3"):
    o = ['(kicad_sch (version 20231120) (generator "rb_kisch") (generator_version "1.0") (uuid "%s") (paper "%s")' % (prj.root_uuid, paper),
         '(title_block (title "%s") (date "2026-12-12") (rev "A") (company "Red-Blue - clean-room - CAN KY SU DTCS REVIEW TRUOC KHI CHE TAO"))' % title,
         '(lib_symbols)']
    o.append('(text "%s" (exclude_from_sim no) (at 20 20 0) (effects (font (size 2.2 2.2)) (justify left top)) (uuid "%s"))' % (notes.replace('"', "'").replace("\n", "\\n"), U()))
    for i, sh in enumerate(prj.sheets):
        x, y = 30 + (i % 4) * 95, 215
        o.append('(sheet (at %d %d) (size 80 30) (fields_autoplaced yes) (stroke (width 0.2) (type solid)) (fill (color 255 255 200 1)) (uuid "%s")\n'
                 ' (property "Sheetname" "%s" (at %d %d 0) (effects (font (size 1.6 1.6)) (justify left bottom)))\n'
                 ' (property "Sheetfile" "%s" (at %d %d 0) (effects (font (size 1.27 1.27)) (justify left top)))\n'
                 ' (instances (project "%s" (path "/%s" (page "%d")))))' % (x, y, sh.uuid, sh.title, x, y - 1, sh.fname, x, y + 31, prj.name, prj.root_uuid, sh.page))
    o.append('(sheet_instances (path "/" (page "1")))')
    o.append(')')
    open(folder + "/" + prj.name + ".kicad_sch", "w", encoding="utf-8").write("\n".join(o))
    open(folder + "/" + prj.name + ".kicad_pro", "w", encoding="utf-8").write('{"erc": {"rule_severities": {"single_global_label": "warning", "lib_symbol_issues": "ignore"}}, "meta": {"filename": "%s.kicad_pro", "version": 1}}' % prj.name)

def write_symlib(folder):
    open(folder + "/rb.kicad_sym", "w", encoding="utf-8").write(
        '(kicad_symbol_lib (version 20231120) (generator "rb_kisch") (generator_version "1.0")\n' +
        "\n".join(SYMS[n].sexpr().replace('(symbol "rb:', '(symbol "', 1) for n in sorted(SYMS)) + "\n)")
    open(folder + "/sym-lib-table", "w", encoding="utf-8").write(
        '(sym_lib_table\n  (version 7)\n  (lib (name "rb")(type "KiCad")(uri "${KIPRJMOD}/rb.kicad_sym")(options "")(descr "Ky hieu tu ve Red-Blue"))\n)\n')
