import os, sys, io, re
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")

DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

def read_text(name, enc="utf-8"):
    with open(os.path.join(DIR, name), "rb") as f:
        raw = f.read()
    return raw.decode(enc, errors="replace")

# show head of operate_step.txt
t = read_text("operate_step.txt")
lines = t.splitlines()
print("operate_step.txt total lines:", len(lines))
print("=" * 70)
for i, ln in enumerate(lines[:70], 1):
    print(f"{i:4d}: {ln}")
