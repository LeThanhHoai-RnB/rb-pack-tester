import sys, os, struct
from collections import Counter
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"
def rd(rel): return open(os.path.join(base, rel), "rb").read()

print("############ operate_step.txt stats ############")
t = rd("log\\operate_step.txt").decode("utf-8", errors="replace")
lines = [l for l in t.splitlines() if l and not l.startswith("[") and "/" in l and "Operate" not in l and "index" not in l]
print("total records:", len(lines))
types = Counter(); names = Counter(); mods = Counter()
for ln in lines:
    p = ln.split("/")
    if len(p) >= 7:
        types[p[2].strip()] += 1
        names[p[3].strip()] += 1
        mods[p[4].strip()] += 1
print("top OperateType (code,count):")
for k,v in types.most_common(25):
    print(f"  {k}: {v}")
print("top OperateName:")
for k,v in names.most_common(20):
    print(f"  {k}: {v}")
print("top ModuleNum:")
for k,v in mods.most_common(10):
    print(f"  {k}: {v}")
# time range
print("first:", lines[0].split("/")[1], "last:", lines[-1].split("/")[1])

print("\n############ history_alarm_status.txt stats ############")
t = rd("log\\history_alarm_status.txt").decode("utf-8", errors="replace")
lines = [l for l in t.splitlines() if l and "/" in l and "RECORD" not in l and not l.startswith("[")]
print("total records:", len(lines))
fa = Counter(); fb = Counter(); active = 0; resolved = 0
for ln in lines:
    p = ln.split("/")
    if len(p) >= 7:
        fa[p[1].strip()] += 1
        fb[p[2].strip()] += 1
        if "---" in p[5]: active += 1
        else: resolved += 1
print("active (no end time):", active, "resolved:", resolved)
print("top fieldA:")
for k,v in fa.most_common(20):
    print(f"  {k} (0x{int(k):06X}): {v}")
print("top fieldB:")
for k,v in fb.most_common(20):
    print(f"  {k} (0x{int(k):06X}): {v}")
print("first:", lines[0].split("/")[4], "last:", lines[-1].split("/")[4])

print("\n############ ChannelCfg.ini record analysis ############")
d = rd("conf-dcdc\\ChannelCfg.ini")
print("len", len(d))
# header
print("head i32:", [struct.unpack_from('<i',d,i)[0] for i in range(0,32,4)])
# find nonzero offsets across whole file, print first 60
nz = [i for i in range(0, len(d)-4, 4) if struct.unpack_from('<i',d,i)[0] != 0]
print("num nonzero i32:", len(nz))
print("nonzero offsets (first 60):", nz[:60])
# check stride
if len(nz) >= 3:
    diffs = [nz[i+1]-nz[i] for i in range(min(40,len(nz)-1))]
    print("diffs:", diffs[:40])
