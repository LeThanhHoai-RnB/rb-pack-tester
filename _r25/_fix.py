import sys
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
p = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_r25\build_0211.py"
t = open(p, encoding="utf-8", errors="replace").read()
t = t.replace("\ufffd\ufffd[", "P[")
open(p, "w", encoding="utf-8").write(t)
print("fixed", t.count("\ufffd"))
