"""gen_bom_tong.py - gom MOT BOM tong cho mo-dun AC/DC 50 kW. Chay tu thu muc thiet-ke-20261212: python tools/gen_bom_tong.py
Vao:  bom-theo-loai.csv (dien tu, tu schematic), 4-vo/khoi-luong.csv + 9-gia-cong/co-khi/danh-muc-chi-tiet.csv (co khi),
      6-dau-noi/tong-hop-day.csv (day cap), bom/ngoai-schematic.csv (quat, nguon, thiet bi ngoai mo-dun, vat tu), bom/chon-ma.csv (ma da chon).
Ra:   BOM-TONG.csv + bom/thong-ke-chon-ma.txt
bom/chon-ma.csv: moi dong 'Khoa' la mot doan dau cua cot 'Mo ta / yeu cau' (khop dong DAU TIEN co khoa la tien to); 1 khoa co the co nhieu ung vien (Thu tu 1, 2...)."""
import csv, os, collections
R = lambda p: list(csv.DictReader(open(p, encoding="utf-8-sig")))
rows = []
def add(nhom, vitri, mota, giatri, sl, kyhieu, loai): rows.append(dict(nhom=nhom, vitri=vitri, mota=mota.strip(), giatri=giatri, sl=sl, kyhieu=kyhieu, loai=loai))
for r in R("bom-theo-loai.csv"):
    add("1 Dien tu (schematic)", "Bo " + r["Bo"] if r["Bo"] != "KHUNG" else "Khung (ngoai bo mach)", r["Cap linh kien (yeu cau ky thuat)"], r["Gia tri"], r["So luong"], r["Ky hieu"], "mua")
for r in R("bom/ngoai-schematic.csv"): add(r["Nhom"], r["Vi tri"], r["Mo ta / yeu cau"], r["Gia tri"], r["So luong"], r["Ky hieu"], r["Loai"])
for r in R("9-gia-cong/co-khi/danh-muc-chi-tiet.csv"):
    add("3 Co khi", "Vo / khung", r["Ten chi tiet"] + " - " + r["Vat lieu"], r["Ma ban ve"], r["So luong"], r["Ma ban ve"], "mua" if r["Ma ban ve"].startswith("(") else "gia cong")
for r in R("6-dau-noi/tong-hop-day.csv"):
    add("4 Day cap", "Bo day", r["Mo ta"], r["Loai"], r[[k for k in r if k.startswith("De nghi mua")][0]] + " m", r["Loai"], "mua")
sel = collections.defaultdict(list)
for r in R("bom/chon-ma.csv"): sel[r["Khoa"].strip()].append(r)
used = set(); out = []
for i, r in enumerate(rows, 1):
    k = next((k for k in sorted(sel, key=len, reverse=True) if r["mota"].startswith(k) or r["giatri"] == k), None)
    cands = sorted(sel[k], key=lambda c: c["Thu tu"]) if k else []
    used.add(k)
    c = cands[0] if cands else {}
    alt = "; ".join("%s %s" % (a["Hang"], a["Ma hang"]) for a in cands[1:])
    tt = c.get("Trang thai") or ("GIA CONG" if r["loai"] == "gia cong" else "CHUA CHON")
    out.append([i, r["nhom"], r["vitri"], r["mota"], r["giatri"], r["sl"], r["kyhieu"], c.get("Hang", ""), c.get("Ma hang", ""), alt, c.get("Nha cung cap", ""), tt,
                c.get("Thong so da doi chieu", ""), c.get("Kich thuoc that", ""), c.get("Nguon datasheet", ""), c.get("Ghi chu / cho khong khop thiet ke", "")])
miss = set(sel) - used
assert not miss, ("khoa trong chon-ma.csv khong khop dong nao", miss)
H = ["STT", "Nhom", "Bo / vi tri", "Mo ta / yeu cau", "Gia tri", "So luong", "Ky hieu", "Hang", "Ma hang (ung vien 1)", "Ung vien khac", "Nha cung cap", "Trang thai chon ma",
     "Thong so da doi chieu voi datasheet", "Kich thuoc that", "Nguon datasheet (URL)", "Ghi chu / cho khong khop thiet ke"]
with open("BOM-TONG.csv", "w", newline="", encoding="utf-8-sig") as f: w = csv.writer(f); w.writerow(H); w.writerows(out)
cnt = collections.Counter((o[1], o[11]) for o in out); tot = collections.Counter(o[11] for o in out)
t = ["BOM tong: %d dong" % len(out)] + ["  %-28s %s" % (k, v) for k, v in sorted(tot.items())] + ["", "Theo nhom:"] + ["  %-34s %-22s %d" % (a, b, n) for (a, b), n in sorted(cnt.items())]
print("\n".join(t)); open("bom/thong-ke-chon-ma.txt", "w", encoding="utf-8").write("\n".join(t) + "\n")
