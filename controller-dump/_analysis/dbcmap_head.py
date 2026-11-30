import os, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

def read_text(name, enc):
    with open(os.path.join(DIR, name), "rb") as f:
        return f.read().decode(enc, errors="replace")

lines = read_text("DbcMap.xls", "gbk").splitlines()
print("DbcMap.xls total lines:", len(lines))
for i, ln in enumerate(lines[:120], 1):
    print(f"{i:4d}: {ln}")
