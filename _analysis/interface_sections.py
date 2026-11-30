import sys, os, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"

def sections(path):
    data = open(path, "rb").read()
    txt = data.decode("utf-8", errors="replace")
    lines = txt.splitlines()
    out = []
    cur = None
    for i, ln in enumerate(lines):
        m = re.match(r'^\[(.+)\]\s*$', ln)
        if m:
            if cur is not None:
                out.append(cur)
            cur = [m.group(1), i, []]
        elif cur is not None:
            cur[2].append(ln)
    if cur is not None:
        out.append(cur)
    return out, lines

for f in ["log\\interface_CAN.txt", "log\\interface_485.txt"]:
    p = os.path.join(base, f)
    secs, lines = sections(p)
    print("="*90)
    print("FILE:", f, "total lines:", len(lines))
    for name, start, body in secs:
        # print section name and number of data lines (excluding comments)
        datalines = [l for l in body if l.strip() and not l.lstrip().startswith("//")]
        print(f"  [{name}]  @line{start+1}  data_lines={len(datalines)}")
