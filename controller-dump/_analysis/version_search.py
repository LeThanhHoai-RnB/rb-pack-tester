import os, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

# 1) search binaries for version-ish strings
def load(name, kind):
    p = os.path.join(DIR, "_analysis", name + "." + kind + ".txt")
    with open(p, "r", encoding="utf-8") as f:
        return f.read().splitlines()

for name in ["battery_detect", "libcmlcom.so", "stm32.bin"]:
    strs = load(name, "ascii") + load(name, "utf8") + (load(name, "gbk") if os.path.exists(os.path.join(DIR,"_analysis",name+".gbk.txt")) else [])
    print("="*60)
    print(f"{name}: version/build markers")
    for s in strs:
        for pat in ["version", "Version", "VERSION", "V1", "V2", "4.60", "C8", "M258", "M107", "M347", "M1402", "M114", "sinexcel", "Sinexcel", "SINEXCEL", "build", "Build", "Apr ", "2024", "2023", "2025", "2026", "rel1", "gnu-tools"]:
            if pat in s and not any(x in s for x in ["_Z", "iterator", "bits/", "include/", "arm-none"]):
                print(f"   [{pat}] {s[:140]}")
                break
