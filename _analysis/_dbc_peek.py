import sys, re
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
p = r"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc"
txt = open(p, "rb").read().decode("utf-8", errors="replace")
# find BO_ 0x5E0 / 0x215 lines and their SG_ lines
lines = txt.splitlines()
for i, ln in enumerate(lines):
    if re.match(r"\s*BO_\s+(1504|533|536)\s", ln):
        print(ln.strip())
        j = i + 1
        while j < len(lines) and not lines[j].strip().startswith("BO_"):
            if lines[j].strip().startswith("SG_"):
                print("   ", lines[j].strip()[:150])
            j += 1
