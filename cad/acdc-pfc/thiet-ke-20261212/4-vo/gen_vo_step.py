"""gen_vo_step.py - dung mo hinh 3D (STEP + FCStd) cua mo-dun AC/DC tu vo_data.py bang FreeCAD (khong giao dien).
Chay: "<FreeCAD>/bin/python.exe" gen_vo_step.py   (dung trong thu muc 4-vo)"""
import sys, os
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here)
sys.path.append(os.path.dirname(sys.executable))
import FreeCAD as App, Part, Import
from FreeCAD import Vector as V
import vo_data as d
doc = App.newDocument("RB_ACDC_50kW")
def obj(name, shape, col, tr=0):
    o = doc.addObject("Part::Feature", name); o.Shape = shape
    try: o.ViewObject.ShapeColor = col; o.ViewObject.Transparency = tr
    except Exception: pass
    return o
W, D, H, T = d.W, d.D, d.H, d.T
# ---- vo: day + 4 vach (cat lo quat, cua thoat gio), nap roi
day = Part.makeBox(W, D, T)
truoc = Part.makeBox(W, T, H - T, V(0, 0, T))
for b in [b for b in d.B if b[0] == 1]: truoc = truoc.cut(Part.makeCylinder(57, T * 3, V(b[3] + 60, -T, b[5] + 60), V(0, 1, 0)))
b = [b for b in d.B if b[0] == 14][0]; truoc = truoc.cut(Part.makeBox(b[6], T * 3, b[8], V(b[3], -T, b[5])))
sau = Part.makeBox(W, T, H - T, V(0, D - T, T))
vx, vz, vw, vh = d.VENT; sau = sau.cut(Part.makeBox(vw, T * 3, vh, V(vx, D - 2 * T, vz)))
for (vx, vz, vw, vh) in getattr(d, "VENT2", []): sau = sau.cut(Part.makeBox(vw, T * 3, vh, V(vx, D - 2 * T, vz)))
for b in [b for b in d.B if b[0] in (22, 23)]: sau = sau.cut(Part.makeBox(b[6], T * 3, b[8], V(b[3], D - 2 * T, b[5])))
trai = Part.makeBox(T, D - 2 * T, H - T, V(0, T, T)); phai = Part.makeBox(T, D - 2 * T, H - T, V(W - T, T, T))
than = day.fuse([truoc, sau, trai, phai])
obj("Vo_than_thep_1.5", than, (0.6, 0.6, 0.62), 60)
obj("Vo_nap_tren_thep_1.2", Part.makeBox(W, D, 1.2, V(0, 0, H)), (0.6, 0.6, 0.62), 80)
obj("Luoi_thoat_gio_sau_duc_lo", Part.makeBox(vw, 1.0, vh, V(vx, D - T, vz)), (0.4, 0.4, 0.4), 50)
# ---- cac khoi
cnt = {}
for no, ten, nhom, x, y, z, dx, dy, dz, kg in d.B:
    cnt[no] = cnt.get(no, 0) + 1
    nm = "%02d_%s_%d" % (no, "".join(c if c.isalnum() else "_" for c in ten)[:40], cnt[no])
    if no == 2:   # tan nhiet: de o tren, canh o duoi
        s = Part.makeBox(dx, dy, 15, V(x, y, z + dz - 15))
        n = 44
        for k in range(n): s = s.fuse(Part.makeBox(3.0, dy, dz - 15, V(x + k * (dx - 3.0) / (n - 1), y, z)))
    else: s = Part.makeBox(dx, dy, dz, V(x, y, z))
    obj(nm, s, d.MAU[nhom], 0)
for k, (x, y) in enumerate(d.CAPS):
    obj("25_Tu_bus_D35x70_%d" % (k + 1), Part.makeCylinder(d.CAP_D / 2, d.CAP_H, V(x, y, d.ZB + 2.4)), (0.15, 0.2, 0.5), 0)
doc.recompute()
objs = doc.Objects
Import.export(objs, os.path.join(here, "rb-acdc-50kw-vo.step"))
doc.saveAs(os.path.join(here, "rb-acdc-50kw-vo.FCStd"))
# ---- kiem tra va cham giua cac khoi (tru vo) va khoang cach toi vo
solids = [(o.Name, o.Shape) for o in objs if not o.Name.startswith("Vo_") and not o.Name.startswith("Luoi")]
va = []
for i in range(len(solids)):
    for j in range(i + 1, len(solids)):
        a, b = solids[i], solids[j]
        if a[1].BoundBox.intersect(b[1].BoundBox):
            c = a[1].common(b[1])
            if c.Volume > 1.0: va.append((a[0], b[0], c.Volume))
with open(os.path.join(here, "kiem-tra-va-cham.txt"), "w", encoding="utf-8") as f:
    f.write("So khoi: %d (khong ke vo). Cap khoi chong lan nhau (the tich chung > 1 mm3): %d\n" % (len(solids), len(va)))
    for a, b, v in va: f.write("VA CHAM %s <-> %s : %.0f mm3\n" % (a, b, v))
    bb = [s.BoundBox for _, s in solids]
    f.write("Bao cua linh kien: x %.1f..%.1f, y %.1f..%.1f, z %.1f..%.1f (vo ngoai %g x %g x %g)\n" % (
        min(b.XMin for b in bb), max(b.XMax for b in bb), min(b.YMin for b in bb), max(b.YMax for b in bb), min(b.ZMin for b in bb), max(b.ZMax for b in bb), W, D, H))
    f.write("The tich thep than vo: %.0f cm3 -> %.1f kg (7,85 g/cm3), chua ke nap, vach, gia do\n" % (than.Volume / 1000, than.Volume * 7.85e-6))
