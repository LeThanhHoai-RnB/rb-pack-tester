import sys, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"

kws = ["告警", "步骤", "流程", "状态", "故障", "DCDC告警", "DCDC步骤", "DCAC告警", "DCAC步骤", "流程告警", "DCDC状态", "DCAC状态"]
# both encodings
encs = {'gbk': [k.encode('gbk') for k in kws], 'utf8': [k.encode('utf-8') for k in kws]}

for root, dirs, files in os.walk(base):
    for f in files:
        p = os.path.join(root, f)
        try:
            if os.path.getsize(p) > 4_000_000:
                continue
            data = open(p, 'rb').read()
        except Exception:
            continue
        rel = os.path.relpath(p, base)
        for enc, kbs in encs.items():
            hits = []
            for i, kb in enumerate(kbs):
                c = data.count(kb)
                if c:
                    hits.append(f"{kws[i]}x{c}")
            if hits:
                print(f"{rel} [{enc}]: " + ", ".join(hits))
