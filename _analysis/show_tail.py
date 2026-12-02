import re
P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\tail_disasm.txt"
txt = open(P, "r", encoding="utf-8", errors="replace").read()
lines = txt.splitlines()

# print disassembly lines from 0x15000 to 0x15400 (flash 0x0801d000-0x0801d400) = code + start of strings
def show(start, end, label):
    print(f"\n===== {label} (file {hex(start)}-{hex(end)}) =====")
    pat = re.compile(r"^\s*([0-9a-f]+):")
    for ln in lines:
        m = pat.match(ln)
        if not m:
            continue
        a = int(m.group(1), 16)
        if start <= a < end:
            print(ln)

show(0x15000, 0x15400, "region 0x15000-0x15400")
