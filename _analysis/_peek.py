import sys, csv
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
p = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\bms-sim\bms_28_id.csv"
raw = open(p, "rb").read()
print("first 200 bytes:", raw[:200])
txt = raw.decode("utf-8-sig", errors="replace")
print("header:", txt.splitlines()[0])
