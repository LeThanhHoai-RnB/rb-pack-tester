import os, sys, io
from collections import Counter, defaultdict
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

with open(os.path.join(DIR, "history_alarm_status.txt"), "rb") as f:
    raw = f.read().decode("utf-8", errors="replace")

lines = raw.splitlines()
records = []
for ln in lines:
    ln = ln.strip()
    if not ln or ln.startswith("[") or ln.startswith("0"):
        # records start with index then '/'
        pass
    parts = ln.split("/")
    if len(parts) >= 4 and parts[0].strip().isdigit() and len(parts[0].strip()) <= 4:
        # but exclude [NEXT]/[SIZE] values like 0929 which are single numbers w/o slash
        records.append(parts)

print("total records:", len(records))
# fields: index / module / param / value / time / endtime / flag
modules = Counter()
params = Counter()
for r in records:
    if len(r) >= 3:
        modules[r[1]] += 1
        params[r[2]] += 1

print("\n=== distinct MODULE (field2) values ===")
for k, v in sorted(modules.items(), key=lambda x: int(x[0])):
    print(f"  module {k} (dec={int(k)}, hex={hex(int(k))}): {v} records")

print("\n=== distinct PARAM (field3) values (top 60) ===")
for k, v in sorted(params.items(), key=lambda x: int(x[0])):
    print(f"  param {k} (dec={int(k)}, hex={hex(int(k))}): {v}")
