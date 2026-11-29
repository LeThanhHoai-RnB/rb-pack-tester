#!/usr/bin/env python3
"""
gen_cabinet.py — Mô hình 3D tủ test (parametric) bằng FreeCAD. CLEAN-ROOM (Red-Blue).
Chạy: freecadcmd gen_cabinet.py  -> cad/cabinet/cabinet.step
Dựng bằng TẤM panel gộp 1 compound rồi exportStep (bền với build headless). Kích thước đại diện.
"""
import FreeCAD as App, Part, os

W, D, H = 600.0, 800.0, 2000.0   # tủ rack đứng (mm)
T = 2.0                          # tôn 2mm
OUT = r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\cabinet\cabinet.step"

shapes = []
def box(x, y, z, lx, ly, lz):
    shapes.append(Part.makeBox(lx, ly, lz, App.Vector(x, y, z)))

# ---- vỏ tủ (6 tấm) ----
box(0,0,0,     W,D,T)        # bottom
box(0,0,H-T,   W,D,T)        # top
box(0,0,0,     T,D,H)        # left
box(W-T,0,0,   T,D,H)        # right
box(0,D-T,0,   W,T,H)        # back
# cửa trước (chừa khe HMI bằng cách ghép tấm)
box(0,0,0,     W,T,1540)
box(0,0,1690,  W,T,H-1690)
box(0,0,1540,  (W-220)/2,T,150)
box((W+220)/2,0,1540, (W-220)/2,T,150)
box(W/2-110,-4,1545, 220,4,140)   # màn HMI nhô ra

# ---- kệ ngang ----
for z in (100,350,600,850,1100,1350,1650):
    box(T,T,z, W-2*T,D-2*T,T)

# ---- khối module (không gian chiếm) ----
box(60,60,1660, 480,600,250)                 # AC/DC
for z in (610,860,1110,1360):
    box(60,60,z, 480,500,200)                # 4x DC/DC
box(60,60,110, 480,500,200)                  # PSU
# ---- controller: BASE BOARD + module CAN/RS485 XẾP CHỒNG (mezzanine) ----
box(60,60,360, 320,420,15)                   # base board (carrier)
for i in range(3):                           # 3 module CAN stack
    box(90, 90, 380 + i*22, 170,110,18)
for i in range(2):                           # 2 module RS485 stack
    box(90, 230, 380 + i*22, 170,110,18)
box(300,100,378, 60,260,70)                  # SBC controller trên base

os.makedirs(os.path.dirname(OUT), exist_ok=True)
_lg = open(os.path.join(os.path.dirname(OUT), "prog.txt"), "w")
def L(m): _lg.write(m+"\n"); _lg.flush()
L("shapes=%d" % len(shapes))
for i,s in enumerate(shapes):
    L("  box %d valid=%s vol=%.1f" % (i, s.isValid(), s.Volume))
comp = Part.makeCompound(shapes); L("compound vol=%.0f" % comp.Volume)
comp.exportStep(OUT); L("exportStep exists=%s" % os.path.exists(OUT))
print("solids:", len(shapes), "exported:", os.path.exists(OUT))
