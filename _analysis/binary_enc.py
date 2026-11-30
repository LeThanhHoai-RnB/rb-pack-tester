import sys, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"
p = os.path.join(base, "bin\\battery_detect")
data = open(p, "rb").read()

kws = ["告警", "步骤", "流程", "状态", "故障", "保护", "报警", "提示", "DCDC", "DCAC"]
for kw in kws:
    g = kw.encode('gbk')
    u = kw.encode('utf-8')
    cg = data.count(g)
    cu = data.count(u)
    print(f"{kw}: GBK={cg} UTF8={cu}")

# Find offsets of "DCDC" and dump context
import re
for m in re.finditer(rb'DCDC', data):
    s = m.start()
    ctx = data[s:s+40]
    print(f"\nDCDC @ {s}: ", end="")
    for enc in ('gbk','utf-8'):
        try:
            print(f"[{enc}] {ctx.decode(enc, errors='replace')!r}")
        except: pass
    # also raw
    print("   raw:", ctx.hex(' '))
