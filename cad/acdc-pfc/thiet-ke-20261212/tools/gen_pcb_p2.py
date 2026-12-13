"""gen_pcb_p2.py - bo P2: loc luoi (MOV + GDT, tu X2/Y2, tu loc Cf 3 x 20 uF) + ro-le nap mem AC K2. Chay tu thu muc thiet-ke-20261212.
Bo "re nhanh": dong chinh 100 A KHONG di qua bo nay (di bang thanh cai / cap tren khung); bo chi mang dong tu loc va dong nap mem <= 16 A.
2 lop. Moi net luoi (lop AC) cach nhau >= 6.3 mm (pha-pha 565 V dinh), day rong 4 mm (70 um: ~15 A theo IPC-2221, xem 3-layout/be-rong-day.txt). Cuon ro-le 24 V (lop LV) cach mach luoi >= 14 mm.
Cuon ro-le: bo di day theo vung (tu viet). Mach luoi: Freerouting voi luat lop AC."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
OUT = "3-layout"; W, H = 325.0, 205.0      # 13/12: them dai 35 mm phia duoi cho 3 cau chi day do + giac X17
comps = load("P2"); b = Board("rb-acdc-p2", W, H, "RB AC/DC BO P2 LOC LUOI + NAP MEM AC", layers=2)
lvn = {"+24V_SAFE", "COIL_K2"}
LVR = (164.0, 88.0, 193.0, 112.0)                                   # vung cuon ro-le (24 V)
b.regions = dict(LV=[LVR]); b.region = lambda n: "LV" if n in lvn else None
b.cls = lambda n: "LV" if n in lvn else ("SENSE" if n.startswith("S_VG_") else "ACS" if n.startswith(("FVG_", "XN_", "N_", "Net-")) or n == "PE" else "AC")      # SENSE: day do sau cau chi 1 A -> day 1 mm, van giu khoang cach luoi
b.clear = lambda a, c: 14.0 if "LV" in (a, c) and a != c else 0
b.ncrule = dict(AC=dict(clearance=6.45, track_width=4.0, via_diameter=2.0, via_drill=1.0), SENSE=dict(clearance=6.45, track_width=1.0, via_diameter=2.0, via_drill=1.0),
               ACS=dict(clearance=6.45, track_width=2.0, via_diameter=2.0, via_drill=1.0))      # ACS: nhanh tu X2/Y2, MOV, GDT (dong lien tuc < 2 A) -> day 2 mm
A = lambda r, x, y, rot=0: b.add(r, comps[r], x, y, rot)
ga, gb, gc = group(comps, "AC_A"), group(comps, "AC_B"), group(comps, "AC_C")
byv = lambda g, key: [r for r in g if key in comps[r]["val"]]
x11, x12, x13, x14, x15, x16, x17 = group(comps, "X")
# --- vung luoi (truoc cuon chan CM): giac vao, MOV, GDT, tu X2, lay mau ap sang bo S
A(x11, 10, 40, 90); A(x17, 250, 188)
for g, y in ((ga, 20), (gb, 40), (gc, 60)): A(byv(g, "S20K")[0], 35, y)
A(group(comps, "GDT")[0], 62, 40); A(x15, 80, 15)
for g, y in ((ga, 85), (gb, 110), (gc, 135)):
    x2 = byv(g, "X2")
    A([r for r in x2 if "VG_" in comps[r]["pins"]["1"]][0], 35, y)          # tu X2 phia luoi -> diem sao XN_GRID
    A([r for r in x2 if "VC_" in comps[r]["pins"]["1"]][0], 130, y)         # tu X2 phia bo bien doi -> diem sao XN_CONV
# tu Y2 + dien tro dap noi tiep ve PE: tu 13/12/2026 nam PHIA LUOI cua cuon chan (EMC, tai lieu 11)
for g, y in ((ga, 68), (gb, 84), (gc, 100)): A(byv(g, "Y2")[0], 64, y); A(byv(g, "dap Y")[0], 86, y)
# cau chi day do 1 A 10x38 (kep han bo), tu net luoi sang giac X17 -> bo S
for r in [r for r in comps if comps[r]["part"] == "FUSE_H"]:
    A(r, dict(A=180, B=110, C=40)[[v for v in comps[r]["pins"].values() if v.startswith("S_VG_")][0][-1]], 187)      # dai duoi: 3 cau chi xep hang ngang, cach nhau 70 mm
# --- vung sau cuon chan CM: giac, ro-le nap mem K2
A(x12, 100, 40, 90)
k2 = [r for r in ga if comps[r]["part"] == "REL3"][0]; A(k2, 212, 100)      # tiep diem x = 210/220/230, y = 92.5 (VC) / 107.5 (PRE); cuon day x = 190
A(x13, 220, 140); A(x16, 170, 100, 90)
# --- tu loc Cf (qua 3 dien tro dap Rd gan tren khung)
A(x14, 250, 40, 90)
for g, y in ((ga, 30), (gb, 85), (gc, 140)): A(byv(g, "20uF")[0], 290, y)
HOLES = [(5, 5), (W - 5, 5), (5, H - 5), (W - 5, H - 5), (150, H - 5), (150, 5)]
for x, y in HOLES: b.hole(x, y, 4.3)
b.rect(LVR[0] - 14, LVR[1] - 14, LVR[2] + 14, LVR[3] + 14); b.text("VUNG CUON RO-LE 24 V - MACH LUOI CACH >= 14 mm", LVR[0] - 13, LVR[1] - 12, 1.0, "Cmts.User")
b.text("LUOI (sau cau chi)", 3, 24, 1.2); b.text("SANG BO S", 236, 178, 1.2); b.text("SAU CUON CHAN CM", 91, 24, 1.2); b.text("RA 3 R NAP", 205, 148, 1.2)
b.text("TU 3 R DAP Rd", 241, 24, 1.2); b.text("PE", 78, 24, 1.5); b.text("CUON K2", 165, 95, 1.0)
b.wire("CF_N", [(316.25, 19.85), (316.25, 150.15)], "B.Cu", 4.0)
for r in [r for r in comps if comps[r]["part"] == "FUSE_H"]:      # 3 lo cua moi kep cau chi cung net: noi tay (Freerouting chi noi 1 lo / chan)
    fx = dict(A=180, B=110, C=40)[[v for v in comps[r]["pins"].values() if v.startswith("S_VG_")][0][-1]]
    b.wire(comps[r]["pins"]["1"], [(fx - 22.5, 187), (fx - 7.5, 187)], "B.Cu", 3.0); b.wire(comps[r]["pins"]["2"], [(fx + 7.5, 187), (fx + 22.5, 187)], "B.Cu", 3.0)      # diem sao 3 tu loc: day thang dat tay noi 6 chan cung hang
b.route(skip={n for n in b.nets[1:] if n not in lvn}); nr = b.write(OUT)
ko = [(LVR[0] - 8, LVR[1] - 8, LVR[2] + 8, LVR[3] + 8)] + [(x - 10, y - 10, x + 10, y + 10) for x, y in HOLES]      # quanh lo vit M4: de cho dau vit / tru kim loai
nf = b.freeroute(OUT, keepouts=ko, passes=120)   # luat 6.45 thay 6.3: Freerouting lam tron duong cheo thieu ~0.07 mm
print("   Freerouting them %d doan day, %d via (mach luoi)" % nf)
v, u = b.finish(OUT, nr); b.render(OUT)
import re as _re
act = [float(x) for x in _re.findall(r"clearance 6\.4500 mm; actual ([0-9.]+) mm", open(OUT + "/rb-acdc-p2-drc.rpt", encoding="utf-8").read())]
real = [a for a in act if a < 6.3]      # luat ve 6.45 chi de ep Freerouting; yeu cau thiet ke la 6.3 mm
print("   khoang cach luoi: %d cho duoi luat ve 6.45, nho nhat %.3f mm; duoi yeu cau 6.3 mm: %d" % (len(act), min(act) if act else 0, len(real)))
sys.exit(1 if (v - len(act) + len(real)) or u else 0)
