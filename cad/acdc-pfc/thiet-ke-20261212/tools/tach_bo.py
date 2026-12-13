"""tach_bo.py - tach schematic chuc nang thanh tung bo mach va kiem tra giao tiep giua cac bo.
Chay tu thu muc thiet-ke-20261212:  <KiCad python> tools/tach_bo.py
Vao: 1-schematic/rb-acdc.net (netlist KiCad), 1-schematic/bom-day-du.csv (cot "Bo").
Ra:  1-schematic/theo-bo/<bo>-linh-kien.csv, <bo>-netlist.txt, giao-tiep-giua-cac-bo.md, kiem-tra-giao-tiep.txt; bom-theo-loai.csv (co cot Bo).
Quy tac kiem tra: moi net co chan tren >= 2 bo (hoac 1 bo + linh kien gan khung) thi TREN MOI BO MACH phai co it nhat 1 chan giac noi (ky hieu X/J)
tren net do. Ngoai le: chan thu cap cua cam bien Hall (V+, M, V-) vi cam bien co giac rieng, day di thang ve bo C."""
import re, csv, os, sys, collections
D = "1-schematic"; OUT = D + "/theo-bo"; os.makedirs(OUT, exist_ok=True)
t = open(D + "/rb-acdc.net", encoding="utf-8").read()
rows = list(csv.DictReader(open(D + "/bom-day-du.csv", encoding="utf-8-sig")))
BOARD = {r["Ref"]: r["Bo"] for r in rows}; INFO = {r["Ref"]: r for r in rows}
PART = dict(re.findall(r'\(comp\s*\(ref "([^"]+)"\).*?\(libsource\s*\(lib "[^"]*"\)\s*\(part "([^"]+)"\)', t, re.S))
nets = {}
for blk in re.split(r'\(net\s*\(code', t)[1:]:
    nm = re.search(r'\(name "([^"]*)"\)', blk).group(1).lstrip("/")
    nets[nm] = re.findall(r'\(node\s*\(ref "([^"]+)"\)\s*\(pin "([^"]+)"\)', blk)
miss = sorted({r for v in nets.values() for r, _ in v} - set(BOARD))
assert not miss, "linh kien khong co truong Bo: %s" % miss
ORDER = ["P1", "P2", "S", "G-A", "G-B", "G-C", "R", "C", "KHUNG"]
assert set(BOARD.values()) <= set(ORDER), set(BOARD.values())
NAME = {"P1": "P1 - cong suat + DC-link", "P2": "P2 - loc luoi + nap mem AC", "S": "S - do ap cach ly", "G-A": "G-A - driver cong pha A", "G-B": "G-B - driver cong pha B",
        "G-C": "G-C - driver cong pha C", "R": "R - ro-le AC K1", "C": "C - dieu khien", "KHUNG": "KHUNG - linh kien gan khung, dau day truc tiep"}
is_conn = lambda r: PART.get(r, "").startswith("CONN")
self_term = lambda r, p: PART.get(r) == "HALL" and p in ("V+", "M", "V-")
key = lambda r: (re.match(r"[A-Z]+", r).group(0), int(re.search(r"\d+", r).group(0)))
# ---- 1) linh kien + netlist tung bo
cnt = {}
for b in ORDER:
    refs = sorted([r for r, x in BOARD.items() if x == b], key=key); cnt[b] = len(refs)
    with open("%s/%s-linh-kien.csv" % (OUT, b), "w", newline="", encoding="utf-8-sig") as f:
        w = csv.writer(f); w.writerow(["Ref", "Gia tri", "Cap linh kien", "Ghi chu", "Trang schematic"])
        for r in refs: w.writerow([r, INFO[r]["Gia tri"], INFO[r]["Cap linh kien"], INFO[r]["Ghi chu"], INFO[r]["Trang"]])
    with open("%s/%s-netlist.txt" % (OUT, b), "w", encoding="utf-8") as f:
        f.write("Netlist rieng cua bo %s (chi cac chan nam tren bo nay). [ra ngoai] = net co chan o bo khac / tren khung.\n\n" % NAME[b])
        for n in sorted(nets):
            mine = ["%s.%s" % (r, p) for r, p in nets[n] if BOARD[r] == b]
            if mine: f.write("%-18s %s%s\n" % (n, "[ra ngoai] " if any(BOARD[r] != b for r, _ in nets[n]) else "", " ".join(mine)))
# ---- 2) kiem tra giao tiep
err = []; cross = collections.OrderedDict()
for n in sorted(nets):
    bs = {BOARD[r] for r, p in nets[n] if not self_term(r, p)} | {BOARD[r] for r, p in nets[n] if self_term(r, p)}
    if len(bs) < 2: continue
    cross[n] = bs
    for b in bs - {"KHUNG"}:
        pins = [(r, p) for r, p in nets[n] if BOARD[r] == b]
        if all(self_term(r, p) for r, p in pins): continue
        if not any(is_conn(r) for r, p in pins): err.append("THIEU GIAC: net %s co chan tren bo %s (%s) nhung bo nay khong co giac nao tren net" % (n, b, " ".join("%s.%s" % x for x in pins[:6])))
# giac co chan ma net khong ra khoi bo (giac thua / dat nham net)
for r in sorted((r for r in BOARD if is_conn(r) and r.startswith("X")), key=key):
    for n, v in nets.items():
        for rr, p in v:
            if rr == r and n not in cross: err.append("GIAC THUA: %s.%s tren net %s, net nay khong di ra khoi bo %s" % (r, p, n, BOARD[r]))
with open(OUT + "/kiem-tra-giao-tiep.txt", "w", encoding="utf-8") as f:
    f.write("Kiem tra giao tiep giua cac bo: %d net di qua >= 2 bo, %d loi\n" % (len(cross), len(err)))
    f.write("\n".join(err) + "\n\nSo linh kien tung bo: " + ", ".join("%s=%d" % (b, cnt[b]) for b in ORDER) + "\n")
# ---- 3) bang giac noi
pinnet = {}
for n, v in nets.items():
    for r, p in v: pinnet[(r, p)] = n
with open(OUT + "/giao-tiep-giua-cac-bo.md", "w", encoding="utf-8") as f:
    f.write("# Giắc nối giữa các bo (sinh tự động từ netlist — không sửa tay)\n\nCột \"Nối tới\" liệt kê các bo khác (hoặc KHUNG) có chân trên cùng net.\n")
    for b in ORDER[:-1]:
        f.write("\n## Bo %s\n" % NAME[b])
        for r in sorted((r for r in BOARD if BOARD[r] == b and is_conn(r)), key=key):
            pins = sorted(((int(p), n) for (rr, p), n in pinnet.items() if rr == r))
            f.write("\n**%s — %s** (%s)\n\n| Chân | Net | Nối tới |\n|---|---|---|\n" % (r, INFO[r]["Gia tri"], INFO[r]["Cap linh kien"]))
            for p, n in pins: f.write("| %d | %s | %s |\n" % (p, n, ", ".join(x for x in ORDER if x in cross.get(n, ()) and x != b) or "—"))
# ---- 4) BOM theo loai, co cot Bo
grp = collections.OrderedDict()
for r in rows: grp.setdefault((r["Bo"], r["Trang"], r["Cap linh kien"], r["Gia tri"]), []).append(r["Ref"])
with open("bom-theo-loai.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Bo", "Trang schematic", "Cap linh kien (yeu cau ky thuat)", "Gia tri", "So luong", "Ky hieu"])
    for b in ORDER:
        for (bb, tr, c, v), refs in grp.items():
            if bb == b: w.writerow([b, tr, c, v, len(refs), " ".join(refs)])
print("tach bo: %d net qua >= 2 bo, %d loi giao tiep | " % (len(cross), len(err)) + ", ".join("%s=%d" % (b, cnt[b]) for b in ORDER))
for e in err[:40]: print("  " + e)
sys.exit(1 if err else 0)
