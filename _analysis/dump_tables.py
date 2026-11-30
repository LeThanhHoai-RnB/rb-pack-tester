import sys, os, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"

def read_utf8(path):
    data = open(path, "rb").read()
    return data.decode("utf-8", errors="replace")

def get_section(txt, name):
    # find [name] section body until next [xxx]
    lines = txt.splitlines()
    result = []
    insec = False
    for ln in lines:
        m = re.match(r'^\s*\[(.+)\]\s*$', ln)
        if m:
            insec = (m.group(1) == name)
            continue
        if insec:
            result.append(ln)
    return result

out = []
def dump(path, names):
    txt = read_utf8(path)
    out.append("="*100)
    out.append(f"FILE: {os.path.basename(path)}")
    for name in names:
        body = get_section(txt, name)
        out.append(f"\n--- [{name}] ---")
        for ln in body:
            if ln.strip():
                out.append(ln)

# CAN file
can = os.path.join(base, "log\\interface_CAN.txt")
dump(can, ["DCAC告警", "DCAC状态", "DCAC步骤", "DCDC告警", "流程告警", "DCDC状态", "DCDC步骤"])

# 485 file
r485 = os.path.join(base, "log\\interface_485.txt")
dump(r485, ["DCAC告警", "DCAC状态", "DCAC步骤", "DCDC告警", "流程告警", "DCDC状态", "DCDC步骤"])

with open(r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\alarm_step_tables.txt", "w", encoding="utf-8") as f:
    f.write("\n".join(out))
print("written", len(out), "lines")
