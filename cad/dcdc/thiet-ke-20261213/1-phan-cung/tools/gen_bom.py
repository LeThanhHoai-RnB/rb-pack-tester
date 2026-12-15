"""gen_bom.py - gop schematic/bom-day-du.csv thanh bom/bom-dcdc.csv co cot TRANG THAI CHON MA. Chay tu thu muc 1-phan-cung."""
import csv, collections
rows = list(csv.DictReader(open("schematic/bom-day-du.csv", encoding="utf-8-sig")))
def status(cl, val):
    if "anh Hoai duyet 13/12/2026" in cl: return "DA DUYET 13/12/2026 (anh Hoai)"
    if "DE XUAT, CHUA DUYET" in cl: return "DE XUAT - CHO ANH HOAI DUYET"
    if "kho RB" in cl: return "DA DUYET 13/12/2026 - lay tu kho RB"
    if "da duyet o AC/DC" in cl: return "DUNG LAI MA DA DUYET O AC/DC"
    if "DAT RIENG" in cl: return "DAT RIENG - chua co nha lam, chua thiet ke tu"
    if "CHUA CHON MA" in cl: return "CHUA CHON MA"
    if cl.startswith(("7 lo ep", "Lo bat vit", "3 lo han", "2 diem do", "Dau day cao ap han")): return "KHONG PHAI LINH KIEN (lo tren bo mach)"
    if any(k in cl for k in ("RHV2", "AMC1411", "MKDS", "WR-", "Giac 2x", "402 k")): return "DUNG LAI LOAI DA DUNG O AC/DC (ma day du xem BOM AC/DC)"
    return "LINH KIEN THUONG - chua chon ma"
g = collections.OrderedDict()
for r in rows:
    k = (r["Bo"], r["Cap linh kien"], r["Gia tri"]); g.setdefault(k, []).append(r["Ref"])
order = ["KHUNG", "PD", "GD-U", "GD-L", "SD", "C"]
with open("bom/bom-dcdc.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Bo", "So luong / kenh", "Gia tri", "Yeu cau ky thuat / ma", "Trang thai chon ma", "Ky hieu"])
    w.writerow(["C", 1, "Bo dieu khien rb-acdc-c (lap rap san)", "Dung lai NGUYEN bo dieu khien cua tang AC/DC (cad/acdc-pfc/thiet-ke-20261212), chi doi vai gia tri linh kien - xem TOM-TAT", "DUNG LAI THIET KE DA CO - chua che tao, chua thu", "-"])
    for k in sorted(g, key=lambda k: (order.index(k[0]), k[1])):
        if k[0] == "C": continue          # giac tren bo C da nam trong bo C
        w.writerow([k[0], len(g[k]), k[2], k[1], status(k[1], k[2]), " ".join(g[k])])
    w.writerow(["KHUNG", 2, "Tan nhiet + quat cho 2 mo-dun", "Ton hao ban dan toi 1,33 kW / kenh (uoc luong +-30 %), Rth tan nhiet-khi <= 0,025 K/W - phien co khi chon", "CHUA CHON - phien co khi", "-"])
    w.writerow(["KHUNG", 1, "Nhanh dap R-C 470 uF + 0,3 Ohm (tuy chon)", "Chi lap neu cap bus > 5 uH va firmware khong loc duoc - xem mo-phong/ket-qua.md", "CHUA CHON MA - tuy chon", "-"])
st = collections.Counter(status(k[1], k[2]) for k in g if k[0] != "C")
for s, n in st.most_common(): print("%3d dong: %s" % (n, s))
