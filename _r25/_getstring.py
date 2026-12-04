import sys, os
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
p = r"D:\A9 Charger - Khảo Sát\decompiled\haosen\BAT.Common.cs"
txt = open(p, "rb").read().decode("gbk", errors="replace")
lines = txt.split("\n")
for i, l in enumerate(lines):
    if "public static string GetString" in l or "GetString(string" in l:
        for j in range(i, min(i+12, len(lines))):
            print(f"{j+1}: {lines[j].strip()[:150]}")
        break
