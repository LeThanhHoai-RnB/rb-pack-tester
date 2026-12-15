"""gen_pcb_pd.py - bo PD: tu film + thanh cai dang bo mach (laminated) cua tang DC/DC. Chay tu thu muc 1-phan-cung.
Bo bat thang len 4 cuc DC (vit M6) cua 2 mo-dun nua cau dat song song, cach tam 90 mm; canh trai bo sat dau cuc DC cua mo-dun.
Hang tren: tu DCP2-M (3 con) + tu VO1-M (2 con). Hang duoi: tu M-DCN2 (3 con) + tu M-VO2 (2 con). Dai giua = diem giua M.
Lop: M phu kin lop In1 + B; DCP2 / DCN2 / VO1 / VO2 nam tren F + In2, chong len M -> vong chuyen mach hep. Khong co day tin hieu: toan bo la mat dong.
Tu TDK B32778G8107: than 60 x 45 x 57,5 (rong x cao x dai), 4 chan 52,5 x 20,3, chan 1,2 mm (datasheet 06/2026 trong tai-lieu-hang)."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pcblib import *
OUT = "layout"; W, H = 362.0, 146.0
XC = [70.0 + 61.0 * k for k in range(5)]            # tam 5 cot tu (3 cot vao + 2 cot ra)
YA, YB = 35.0, 110.0                                # tam hang tu tren / duoi; chan 1 o tren (y - 26,25), chan 2 o duoi (y + 26,25)
XT, YU, PITCH = 11.0, 24.0, 90.0                    # cot cuc DC mo-dun; cuc DC+ cua QU; buoc 2 mo-dun
XI1, XI2 = 219.3, 225.6                             # ranh gioi phan vao (DCP2 / DCN2) va phan ra (VO1 / VO2), cach nhau 6,3 mm
comps = load("PD"); b = Board("rb-dcdc-pd", W, H, "RB DC/DC BO PD TU FILM + THANH CAI (4 LOP, DONG DAY, BO DAY 2,4 mm)", thick=2.4)
b.loose = True
CAP = lambda c: ("TDK_B32778_4PIN_P52", [P("1", -26.25, -10.15, 3.2, 3.2, 1.6), P("1", -26.25, 10.15, 3.2, 3.2, 1.6), P("2", 26.25, -10.15, 3.2, 3.2, 1.6), P("2", 26.25, 10.15, 3.2, 3.2, 1.6)], (57.5, 60.0))
RAX = ("R_TRUC_3W_P20", [P("1", -10.0, 0, 2.4, 2.4, 1.1), P("2", 10.0, 0, 2.4, 2.4, 1.1)], (17.0, 6.0))     # dien tro truc 3 W, buoc 20: CHUA CHON MA
def pads(ref, name, lst, d, dr):                   # cum pad roi (cuc vit, coc, diem han day): goc footprint = pad dau
    x0, y0 = lst[0][1], lst[0][2]
    b.add(ref, comps[ref], x0, y0, 0, fp=(name, [P(n, x - x0, y - y0, d, d, dr) for n, x, y in lst], (1.0, 1.0)))
for k, r in enumerate(group(comps, "CINU")): b.add(r, comps[r], XC[k], YA, 90, fp=CAP(comps[r]))
for k, r in enumerate(group(comps, "CINL")): b.add(r, comps[r], XC[k], YB, 90, fp=CAP(comps[r]))
for k, r in enumerate(group(comps, "COA")): b.add(r, comps[r], XC[3 + k], YA, 90, fp=CAP(comps[r]))
for k, r in enumerate(group(comps, "COB")): b.add(r, comps[r], XC[3 + k], YB, 90, fp=CAP(comps[r]))
ru = group(comps, "BALU"); rl = group(comps, "BALL")
b.add(ru[0], comps[ru[0]], 27, 31, 90, fp=RAX); b.add(ru[1], comps[ru[1]], 27, 53, 90, fp=RAX)      # DCP2 (27;21) - BAL_U (27;41 / 27;43) - M (27;63)
b.add(rl[0], comps[rl[0]], 27, 93, 90, fp=RAX); b.add(rl[1], comps[rl[1]], 27, 115, 90, fp=RAX)     # M (27;83) - BAL_L (27;103 / 27;105) - DCN2 (27;125)
x9, x10, x11, x12, x13, x14 = group(comps, "X")
pads(x9, "COC_M6_BAT_DAU_COT", [("1", 27, 10), ("2", 27, 136)], 14.0, 6.6)                           # vao tu bus (sau KB): DCP2, DCN2
pads(x10, "CUC_DC_ECONODUAL3_M6", [("1", XT, YU), ("2", XT, YU + 22)], 14.0, 6.6)                    # mo-dun QU: cuc 4 = DCP2, cuc 3 = M
pads(x11, "CUC_DC_ECONODUAL3_M6", [("1", XT, YU + PITCH), ("2", XT, YU + PITCH + 22)], 14.0, 6.6)    # mo-dun QL: cuc 4 = M, cuc 3 = DCN2
pads(x12, "COC_M6_BAT_DAU_COT", [("1", 353, 20), ("2", 353, 126)], 14.0, 6.6)                        # nhanh re tu cuon cam: VO1, VO2
pads(x13, "DAU_DAY_CAO_AP_ROI", [("1", 4.5, 6), ("2", 4.5, 66), ("3", 4.5, 141)], 2.5, 1.3)          # lay mau ap sang cau chi day do -> bo SD
pads(x14, "DIEM_DO_ROI", [("1", 33.5, 42), ("2", 33.5, 104)], 2.0, 1.0)                              # diem do can bang
b.cls = lambda n: {"BAL_U": "BALU", "BAL_L": "BALL"}.get(n, n)
V = dict(DCP2=976, BALU=732, M=488, VO1=None, BALL=244, DCN2=0, VO2=None)                              # ap so voi DCN2; VO1 chay giua M..DCP2, VO2 giua DCN2..M
def clear(a, c):
    p = {a, c}
    if p in ({"VO1", "M"}, {"VO1", "DCP2"}, {"VO2", "M"}, {"VO2", "DCN2"}): return 6.3
    if "VO1" in p or "VO2" in p: return 12.5
    dv = abs(V[a] - V[c])
    return 4.0 if dv <= 250 else 6.3 if dv <= 500 else 12.5
b.clear = clear
for L in ("In1.Cu", "B.Cu"): b.plane("M", L, 2, 2, W - 2, H - 2)
for L in ("F.Cu", "In2.Cu"):
    b.plane("DCP2", L, 2, 2, XI1, 53); b.plane("DCN2", L, 2, 92, XI1, H - 2)
    b.plane("VO1", L, XI2, 2, W - 2, 53); b.plane("VO2", L, XI2, 92, W - 2, H - 2)
    b.plane("M", L, 2, 59.4, W - 2, 85.6)
b.wire("BAL_U", [(27, 41), (27, 43)], "F.Cu", 1.0); b.wire("BAL_U", [(27, 42), (33.5, 42)], "F.Cu", 1.0)
b.wire("BAL_L", [(27, 103), (27, 105)], "F.Cu", 1.0); b.wire("BAL_L", [(27, 104), (33.5, 104)], "F.Cu", 1.0)
for hx, hy in ((5, 80), (100.5, 72.5), (222.5, 72.5), (340, 72.5), (100.5, 3.5), (222.5, 3.5), (100.5, 142.5), (222.5, 142.5), (357, 4), (357, 142)): b.hole(hx, hy)
b.text("TRU DO BANG NHUA (10 LO M3) - KHONG DUNG TRU KIM LOAI", 110, 72.5, 1.2)
b.text("QU 4 = DCP2", 2, YU - 9, 1.0); b.text("QU 3 = M", 2, YU + 31, 1.0); b.text("QL 4 = M", 2, YU + PITCH - 9, 1.0); b.text("QL 3 = DCN2", 2, YU + PITCH + 31 - 22, 1.0)
b.text("DCP2", 40, 4, 1.5); b.text("DCN2", 40, 143, 1.5); b.text("VO1", 232, 4, 1.5); b.text("VO2", 232, 143, 1.5); b.text("M", 60, 72.5, 2.0)
b.text("4 lop, dong >= 105 um moi lop, bo day 2,4 mm, lop cach dien giua cac lop >= 2 tam prepreg: KY SU PHAI CHOT", 110, 76, 1.0, "Cmts.User")
b.nrip = 0
nr = b.write(OUT)
v, u = b.finish(OUT, nr); b.render(OUT)
sys.exit(1 if v or u else 0)
