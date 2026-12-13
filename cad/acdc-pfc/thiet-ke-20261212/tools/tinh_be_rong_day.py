"""tinh_be_rong_day.py - kiem be rong dong cua cac duong mang dong tren bo P1, P2 theo cong thuc IPC-2221 (uoc luong bao thu).
   I = k * dT^0.44 * A^0.725  (A: mil^2; k = 0.048 lop ngoai, 0.024 lop trong).  Chay: python tools/tinh_be_rong_day.py
   Luu y: IPC-2221 la duong cong cu, bao thu; khong tinh nhiet tu linh kien ben canh. Dung de phat hien cho thieu, khong de toi uu."""
import os
MIL = 0.0254
def cap(w_mm, cu_um, dT, inner):            # dong cho phep (A) cua 1 lop
    A = (w_mm / MIL) * (cu_um / 25.4); return (0.024 if inner else 0.048) * dT ** 0.44 * A ** 0.725
def total(w, lay, cu_o, cu_i, dT): return sum(cap(w, cu_i if i else cu_o, dT, i) for i in lay)   # lay: danh sach 0 = ngoai, 1 = trong
ROWS = [  # ten, be rong mm, cac lop (0 ngoai / 1 trong), dong yeu cau A rms, nguon cua con so dong
 ("P1  thanh pha (mo-dun -> coc AC), 2 lop trong ~55 mm", 55, [1, 1], 85, "dong luoi khi luoi thap 342 V (mo phong); lop ngoai bi day cong khoet nen KHONG tinh"),
 ("P1  thanh pha, 4 lop (doan khong co day cong, 68 mm)", 68, [0, 1, 1, 0], 85, "nhu tren"),
 ("P1  mat phang DCP (1 lop trong, rong ~200)", 200, [1], 66, "45 A DC + 47 A rms gon tu (mo phong) -> can bac hai"),
 ("P1  mat phang DCN (1 lop trong, rong ~200)", 200, [1], 66, "nhu tren"),
 ("P1  mat phang NP (2 lop ngoai, rong ~200)", 200, [0, 0], 47, "dong gon diem giua (mo phong)"),
 ("P1  chan tu bus 5 mm, 2 lop ngoai", 5, [0, 0], 7.9, "dong gon moi tu (mo phong)"),
 ("R   bo ro-le AC: mat dong 25 mm, 4 lop", 25, [0, 1, 1, 0], 85, "dong luoi khi luoi thap (mo phong)"),
 ("P2  day luoi 4 mm, 1 lop ngoai (tu loc Cf)", 4, [0], 10, "1,45 A co ban + gon dong cat; 10 A la can tren GIA DINH, chua mo phong rieng"),
]
out = []
for cu_o, cu_i, ten in ((70, 70, "dong 70 um moi lop"), (105, 70, "ngoai 105 um, trong 70 um"), (105, 105, "dong 105 um ca 4 lop (P1 va bo R ghi tren ban ve)")):
    out.append("\n== %s; do tang nhiet cho phep 20 K ==" % ten)
    out.append("%-48s %8s %8s %8s  %s" % ("Duong dong", "can A", "chiu A", "du phong", "ket luan"))
    for n, w, lay, need, src in ROWS:
        cu_o2 = 70 if n.startswith("P2") and cu_o > 70 else cu_o
        c = total(w, lay, cu_o2, cu_i, 20.0); m = c / need
        out.append("%-48s %8.1f %8.1f %7.1fx  %s" % (n, need, c, m, "DAT" if m >= 1.5 else ("SAT" if m >= 1.0 else "THIEU")))
out.append("\nNguon con so dong:"); out += ["  %s: %s" % (n.strip(), s) for n, w, l, i, s in ROWS]
t = "\n".join(out); print(t); os.makedirs("3-layout", exist_ok=True); open("3-layout/be-rong-day.txt", "w", encoding="utf-8").write(t + "\n")
