import os, sys, io, re
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"
OUT = os.path.join(DIR, "_analysis")

def load(name, kind):
    with open(os.path.join(OUT, name + "." + kind + ".txt"), "r", encoding="utf-8") as f:
        return f.read().splitlines()

for name in ["battery_detect", "libcmlcom.so"]:
    strs = load(name, "ascii") + load(name, "utf8")
    print("=" * 70)
    print(f"### {name}: alarm/fault/timeout/step/offline identifiers (filtered)")
    print("=" * 70)
    pat = re.compile(r"(alarm|fault|timeout|overtime|offline|online|step|Step|EPO|epo|Stop|stop|Over|over|Fail|fail|Comm|comm)", re.IGNORECASE)
    seen = set()
    for s in strs:
        if pat.search(s):
            # filter STL/mangled noise
            if any(x in s for x in ["_Z", "iterator", "bits", "gnu", "arm-none", "include/", "stl_"]):
                continue
            if s in seen:
                continue
            seen.add(s)
    for s in sorted(seen):
        print("   ", s[:160])
