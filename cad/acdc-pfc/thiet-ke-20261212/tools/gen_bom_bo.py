"""gen_bom_bo.py - BOM rieng tung bo + BOM bo day + BOM co khi/lap rap, kem kiem khop voi file vi tri linh kien.
Chay tu thu muc thiet-ke-20261212 SAU gen_bom_tong.py:  python tools/gen_bom_bo.py
Vao: 1-schematic/theo-bo/<BO>-linh-kien.csv, bom/chon-ma.csv, 9-gia-cong/pcb/rb-acdc-<bo>/rb-acdc-<bo>-pos.csv, BOM-TONG.csv, bom/oc-vit-lap-rap.csv
Ra:  bom/BOM-bo-<BO>.csv (8 file), bom/BOM-bo-day.csv, bom/BOM-co-khi-lap-rap.csv, bom/kiem-khop-vi-tri.txt"""
import csv, collections, os, re
R = lambda p: list(csv.DictReader(open(p, encoding="utf-8-sig")))
sel = collections.defaultdict(list)
for r in R("bom/chon-ma.csv"): sel[r["Khoa"].strip()].append(r)
keys = sorted(sel, key=len, reverse=True)
def pick(mota, giatri):
    k = next((k for k in keys if mota.startswith(k) or giatri == k), None)
    c = sorted(sel[k], key=lambda c: c["Thu tu"]) if k else []
    return c
nat = lambda s: [int(t) if t.isdigit() else t for t in re.split(r"(\d+)", s)]
log = []
for bo in ["P1", "P2", "S", "C", "R", "G-A", "G-B", "G-C"]:
    comps = R("1-schematic/theo-bo/%s-linh-kien.csv" % bo)
    name = "rb-acdc-" + bo.lower()
    pos = {}
    pf = "9-gia-cong/pcb/%s/%s-pos.csv" % (name, name)
    if os.path.exists(pf):
        for r in R(pf): pos[r["Ref"]] = r["Package"]
    g = collections.OrderedDict()
    quarter = [c["Ref"] for c in comps if c["Cap linh kien"].startswith("1/4 module")]      # 12 khoa = 3 mo-dun M1..M3 tren bo
    for c in comps:
        if c["Ref"] in quarter: continue
        g.setdefault((c["Cap linh kien"].strip(), c["Gia tri"]), []).append(c["Ref"])
    if quarter:
        c0 = next(c for c in comps if c["Ref"] == quarter[0])
        g[("Mo-dun NPC 3 muc 1200 V / 200 A (moi mo-dun = 4 khoa %s... + diode kep)" % quarter[0], "flowNPC 2, 1 mo-dun / pha")] = ["M%d" % (k + 1) for k in range(len(quarter) // 4)]
        sel["Mo-dun NPC 3 muc"] = pick(c0["Cap linh kien"].strip(), c0["Gia tri"]); keys.insert(0, "Mo-dun NPC 3 muc")
    out = []; inmod = set()
    for i, ((mota, gt), refs) in enumerate(g.items(), 1):
        c = pick(mota, gt); c1 = c[0] if c else {}
        refs = sorted(refs, key=nat)
        # mot ky hieu schematic co the la nhieu linh kien tren bo (bo R: K1 -> K1A/K1B/K1C; X4 -> X4-1..3)
        real = []
        for r in refs:
            sub = sorted([q for q in pos if q != r and re.fullmatch(re.escape(r) + r"(-\d+|[A-C])", q)], key=nat)
            real += sub or [r]
        if "thuoc mo-dun" in (c1.get("Trang thai", "") + c1.get("Ma hang", "")) or c1.get("Trang thai", "").startswith("KHONG MUA RIENG"): inmod.update(refs)
        refs = real
        fps = sorted({pos.get(r, "(trong mo-dun)" if r in inmod else "?") for r in refs})
        out.append([i, " ".join(refs), len(refs), mota, gt, " / ".join(fps), c1.get("Hang", ""), c1.get("Ma hang", ""),
                    "; ".join("%s %s" % (a["Hang"], a["Ma hang"]) for a in c[1:]), c1.get("Trang thai", "CHUA CHON"), c1.get("Ghi chu / cho khong khop thiet ke", "")])
    with open("bom/BOM-bo-%s.csv" % bo, "w", newline="", encoding="utf-8-sig") as f:
        w = csv.writer(f); w.writerow(["STT", "Ky hieu", "So luong", "Mo ta / yeu cau", "Gia tri", "Footprint tren bo", "Hang", "Ma hang", "Ung vien khac", "Trang thai", "Ghi chu"]); w.writerows(out)
    rs = {r for o in out for r in o[1].split()} - inmod
    cokhi = {q for q in pos if re.fullmatch(r"(H|HG[A-C]|XT|LO)\d+", q)}       # chi co tren PCB: lo bat, cum chan cam driver, giac NTC, mo-dun
    a, b = sorted(rs - set(pos), key=nat), sorted(set(pos) - rs - cokhi, key=nat)
    if cokhi or inmod: log.append("     (%s: %d ky hieu nam trong mo-dun NPC, khong co footprint rieng; %d footprint chi co tren PCB: %s)" % (bo, len(inmod), len(cokhi), " ".join(sorted({re.sub(r"\d+.*", "", q) for q in cokhi}))))
    giu = sorted({p for p in pos.values() if "GIUCHO" in p or p.endswith("_CU")})
    log.append("%-4s %3d linh kien, %3d dong BOM, %3d dong vi tri | co trong BOM thieu trong vi tri: %s | nguoc lai: %s | chua chon ma: %d | footprint giu cho: %s"
               % (bo, len(comps), len(out), len(pos), a or "-", b or "-", sum(o[9] == "CHUA CHON" for o in out), giu or "-"))
T = R("BOM-TONG.csv"); H = list(T[0].keys())
def dump(path, rows, extra=None):
    with open(path, "w", newline="", encoding="utf-8-sig") as f:
        w = csv.writer(f); w.writerow(H); w.writerows([list(r.values()) for r in rows])
        if extra: w.writerow([]); w.writerows(extra)
day = [r for r in T if r["Nhom"].startswith("4")]
ck = [r for r in T if r["Nhom"].startswith(("2", "3"))]
ov = list(csv.reader(open("bom/oc-vit-lap-rap.csv", encoding="utf-8-sig"))) if os.path.exists("bom/oc-vit-lap-rap.csv") else None
dump("bom/BOM-bo-day.csv", day); dump("bom/BOM-co-khi-lap-rap.csv", ck, ov)
log.append("bo day: %d dong | co khi + lam mat + lap rap: %d dong%s" % (len(day), len(ck), " + %d dong oc vit chi tiet" % (len(ov) - 1) if ov else ""))
print("\n".join(log)); open("bom/kiem-khop-vi-tri.txt", "w", encoding="utf-8").write("\n".join(log) + "\n")
