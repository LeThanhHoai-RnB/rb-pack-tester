import sys, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"

# Keywords in GBK
kws = ["告警", "步骤", "流程", "状态", "故障", "DCDC告警", "DCAC告警", "流程告警", "DCDC步骤", "DCAC步骤"]
kwbytes = [k.encode('gbk') for k in kws]

# gather all files (limit size)
results = {}
for root, dirs, files in os.walk(base):
    for f in files:
        p = os.path.join(root, f)
        try:
            if os.path.getsize(p) > 3_000_000:
                continue
            data = open(p, 'rb').read()
        except Exception:
            continue
        rel = os.path.relpath(p, base)
        hits = []
        for i, kb in enumerate(kwbytes):
            c = data.count(kb)
            if c:
                hits.append((kws[i], c))
        if hits:
            results[rel] = hits

for rel, hits in sorted(results.items()):
    print(f"{rel}: " + ", ".join(f"{k}x{c}" for k, c in hits))
