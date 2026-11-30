import os, sys, io, re
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"
OUT = os.path.join(DIR, "_analysis")

def load(name, kind):
    with open(os.path.join(OUT, name + "." + kind + ".txt"), "r", encoding="utf-8") as f:
        return f.read().splitlines()

gbk = load("battery_detect", "gbk")
ascii_s = load("battery_detect", "ascii")

terms = ["工步", "启动超时", "超时", "离线", "掉电", "EPO", "急停", "紧急", "通讯故障", "通信故障",
         "继电器", "干接点", "母线启动", "启动电压", "母线", "start", "Start", "overtime", "Overtime",
         "Offline", "offline", "PowerLoss", "powerloss", "DBC", "BMS", "电池未接入", "设备通讯", "设备通信"]

print("===== battery_detect GBK strings matching key terms =====")
for t in terms:
    hits = [s for s in gbk if t in s]
    if hits:
        print(f"\n--- [{t}] ({len(hits)}) ---")
        for s in hits[:40]:
            print("   ", s[:160])
