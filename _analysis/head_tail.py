import re
P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\tail_disasm.txt"
txt = open(P, "r", encoding="utf-8", errors="replace").read()
lines = txt.splitlines()
out = []
out.append(f"total lines {len(lines)}")
for ln in lines[:120]:
    out.append(ln)
open(r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\head_tail_out.txt", "w", encoding="utf-8").write("\n".join(out))
print("done")
