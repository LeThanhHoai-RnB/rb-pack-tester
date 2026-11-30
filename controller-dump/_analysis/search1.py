import os, re

OUT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump\_analysis"

files = ["battery_detect", "libcmlcom.so", "stm32.bin"]

def load(name, kind):
    p = os.path.join(OUT, name + "." + kind + ".txt")
    with open(p, "r", encoding="utf-8") as f:
        return f.read().splitlines()

# build index: name -> list of strings (ascii+utf8 dedup)
data = {}
for name in files:
    lines = load(name, "ascii") + load(name, "utf8")
    data[name] = lines

def search(patterns, label, limit=200):
    print("=" * 70)
    print("SEARCH:", label, "| patterns:", patterns)
    print("=" * 70)
    total = 0
    for name in files:
        hits = []
        for s in data[name]:
            for pat in patterns:
                if pat in s:
                    hits.append(s)
                    break
        # dedup preserve order
        seen = set(); uniq = []
        for s in hits:
            if s not in seen:
                seen.add(s); uniq.append(s)
        if uniq:
            print(f"\n--- {name} ({len(uniq)} hits) ---")
            for s in uniq[:limit]:
                print("   ", s[:200])
            total += len(uniq)
    if total == 0:
        print("   (no hits)")
    print()

# E52 / timeout / step start
search(["E52", "overtime", "timeout", "TimeOut", "Timeout", "step start", "StepStart", "start overtime"], "E52 / timeout / step start")
