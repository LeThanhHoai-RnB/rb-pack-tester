import re
P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\tail_disasm2.txt"
txt = open(P, "r", encoding="utf-8").read()
lines = txt.splitlines()

def show(a, b, label):
    print(f"\n===== {label}: file {hex(a)}-{hex(b)} (flash {hex(a+0x08008000)}-{hex(b+0x08008000)}) =====")
    pat = re.compile(r"^\s*([0-9a-f]+):")
    for ln in lines:
        m = pat.match(ln)
        if not m:
            continue
        ad = int(m.group(1), 16)
        if a <= ad < b:
            print(ln)

show(0x15000, 0x15380, "gap region (code?)")
