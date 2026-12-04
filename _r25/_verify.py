import sys
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
p = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_r25\golden-0211.hex"
tot = 0
for line in open(p, encoding="utf-8"):
    line = line.rstrip("\n")
    if not line or line.startswith("#"): continue
    parts = line.split("|")
    if len(parts) >= 3:
        n = int(parts[1])
        hx = parts[2].split()
        tot += n
        if len(hx) != n: print("MISMATCH", parts[0], n, len(hx))
print("total bytes in golden =", tot, "| payload after cmd =", tot-2)
