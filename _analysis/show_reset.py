import re
P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\full_disasm.txt"
txt = open(P, "r", encoding="utf-8").read()
lines = txt.splitlines()

def show(a, b, label):
    print(f"\n===== {label}: file {hex(a)}-{hex(b)} (flash {hex(a+0x08008000)}) =====")
    pat = re.compile(r"^\s*([0-9a-f]+):")
    for ln in lines:
        m = pat.match(ln)
        if not m: continue
        ad = int(m.group(1), 16)
        if a <= ad < b:
            print(ln)

# reset handler at flash 0x0801d9cc -> file 0x159dc
show(0x159c0, 0x15b80, "reset handler region")
