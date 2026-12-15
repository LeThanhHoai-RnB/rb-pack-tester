"""gen_step.py - dung mo hinh 3D (STEP + FCStd) tu vo_data.py (mo-dun DC->DC) hoac tu_data.py (ca tu) bang FreeCAD khong giao dien,
roi KIEM CHONG LAN giua moi cap khoi (the tich chung > 1 mm3) va kiem khoi co nam trong bao khong.
Chay: "<FreeCAD>/bin/python.exe" gen_step.py vo      hoac      ... gen_step.py tu"""
import sys, os
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here); sys.path.append(os.path.dirname(sys.executable))
import FreeCAD as App, Part, Import
from FreeCAD import Vector as V
kieu = sys.argv[-1] if sys.argv[-1] in ("vo", "tu") else "vo"
d = __import__(kieu + "_data")
TEST = bool(os.environ.get("RB_TEST_VA"))      # tu kiem: chen 1 khoi co y de chong lan, phai bao >= 1 cap
if TEST: b0 = d.B[len(d.B) // 2]; d.B.append((99, "KHOI THU CHONG LAN", b0[2], b0[3] + 5, b0[4] + 5, b0[5] + 5, 20, 20, 20, 0))
doc = App.newDocument("RB")
def obj(name, shape, col, tr=0):
    o = doc.addObject("Part::Feature", name); o.Shape = shape
    try: o.ViewObject.ShapeColor = col; o.ViewObject.Transparency = tr
    except Exception: pass
    return o
than = None
if kieu == "vo":
    W, D, H, T = d.W, d.D, d.H, d.T
    day = Part.makeBox(W, D, T); truoc = Part.makeBox(W, T, H - T, V(0, 0, T))
    for b in d.B:
        if b[0] == 1: truoc = truoc.cut(Part.makeCylinder(57, T * 3, V(b[3] + 60, -T, b[5] + 60), V(0, 1, 0)))
        if b[0] == 16: truoc = truoc.cut(Part.makeCylinder(38, T * 3, V(b[3] + 40, -T, b[5] + 40), V(0, 1, 0)))
        if b[0] == 24: truoc = truoc.cut(Part.makeCylinder(28, T * 3, V(b[3] + 30, -T, b[5] + 30), V(0, 1, 0)))
        if b[0] == 23: truoc = truoc.cut(Part.makeBox(b[6], T * 3, b[8], V(b[3], -T, b[5])))
    sau = Part.makeBox(W, T, H - T, V(0, D - T, T))
    for (vx, vz, vw, vh) in [d.VENT] + d.VENT2: sau = sau.cut(Part.makeBox(vw, T * 3, vh, V(vx, D - 2 * T, vz)))
    for b in d.B:
        if b[0] in (50, 51): sau = sau.cut(Part.makeBox(b[6], T * 3, b[8], V(b[3], D - 2 * T, b[5])))
    trai = Part.makeBox(T, D - 2 * T, H - T, V(0, T, T)); phai = Part.makeBox(T, D - 2 * T, H - T, V(W - T, T, T))
    than = day.fuse([truoc, sau, trai, phai])
    obj("Vo_than_thep_1.5", than, (0.6, 0.6, 0.62), 60); obj("Vo_nap_tren_thep_1.2", Part.makeBox(W, D, 1.2, V(0, 0, H)), (0.6, 0.6, 0.62), 80)
cnt = {}
for no, ten, nhom, x, y, z, dx, dy, dz, kg in d.B:
    cnt[no] = cnt.get(no, 0) + 1
    nm = "%02d_%s_%d" % (no, "".join(c if c.isalnum() else "_" for c in ten)[:40], cnt[no])
    if kieu == "vo" and no == 3:       # tan nhiet: de o tren, canh o duoi (ve 44 canh dai dien)
        s = Part.makeBox(dx, dy, d.HS_BASE, V(x, y, z + dz - d.HS_BASE))
        for k in range(44): s = s.fuse(Part.makeBox(3.0, dy, dz - d.HS_BASE, V(x + k * (dx - 3.0) / 43, y, z)))
    else: s = Part.makeBox(dx, dy, dz, V(x, y, z))
    obj(nm, s, d.MAU[nhom], 0)
doc.recompute(); objs = doc.Objects
if not TEST: Import.export(objs, os.path.join(here, d.FILE + ".step")); doc.saveAs(os.path.join(here, d.FILE + ".FCStd"))
solids = [(o.Name, o.Shape) for o in objs if not o.Name.startswith("Vo_")]
va = []
for i in range(len(solids)):
    for j in range(i + 1, len(solids)):
        a, b = solids[i], solids[j]
        if a[1].BoundBox.intersect(b[1].BoundBox):
            c = a[1].common(b[1])
            if c.Volume > 1.0: va.append((a[0], b[0], c.Volume))
ngoai = []
if kieu == "vo":      # khoi phai nam trong long vo (tru phan nho ra mat truoc: luoi loc, giac)
    for n, s in solids:
        bb = s.BoundBox
        if bb.XMin < d.T - 0.01 or bb.XMax > d.W - d.T + 0.01 or bb.YMax > d.D - d.T + 0.01 or bb.ZMin < d.T - 0.01 or bb.ZMax > d.H + 0.01 or bb.YMin < -12.01: ngoai.append(n)
with open(os.path.join(here, "kiem-tra-va-cham-%s%s.txt" % (kieu, "-TU-KIEM" if TEST else "")), "w", encoding="utf-8") as f:
    f.write("%s\nSo khoi: %d (khong ke vo). Cap khoi chong lan nhau (the tich chung > 1 mm3): %d\n" % (d.TEN, len(solids), len(va)))
    for a, b, v in va: f.write("VA CHAM %s <-> %s : %.0f mm3\n" % (a, b, v))
    bb = [s.BoundBox for _, s in solids]
    f.write("Bao cua cac khoi: x %.1f..%.1f, y %.1f..%.1f, z %.1f..%.1f (bao ngoai %g x %g x %g)\n" % (min(b.XMin for b in bb), max(b.XMax for b in bb), min(b.YMin for b in bb), max(b.YMax for b in bb), min(b.ZMin for b in bb), max(b.ZMax for b in bb), d.W, d.D, d.H))
    if kieu == "vo":
        f.write("Khoi vuot ra ngoai long vo (cho phep nho ra mat truoc toi 12 mm): %d %s\n" % (len(ngoai), ngoai))
        f.write("The tich thep than vo: %.0f cm3 -> %.1f kg (7,85 g/cm3), chua ke nap, san, gia do\n" % (than.Volume / 1000, than.Volume * 7.85e-6))
    f.write("Tong khoi luong uoc: %.0f kg\n" % d.khoi_luong()[1])
    f.write("LUU Y: day la kiem HOP BAO. Khong kiem khe cach dien, ban kinh uon cap, loi van vit, day va thanh cai chua ve.\n")
print("xong", kieu, len(solids), "khoi,", len(va), "cap chong lan")
