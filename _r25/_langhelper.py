import sys, os, re
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
base = r"D:\A9 Charger - Khảo Sát\decompiled\haosen"
for fn in os.listdir(base):
    if not fn.endswith(".cs"): continue
    p = os.path.join(base, fn)
    raw = open(p, "rb").read()
    txt = raw.decode("gbk", errors="replace")
    if "class LanguageHelper" in txt:
        print("FOUND in", fn)
        lines = txt.split("\n")
        for i, l in enumerate(lines):
            if "class LanguageHelper" in l:
                for j in range(i, min(i+40, len(lines))):
                    print(f"{j+1}: {lines[j].strip()[:140]}")
                break
        break
