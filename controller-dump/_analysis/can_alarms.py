import os, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

def read_text(name, enc="utf-8"):
    with open(os.path.join(DIR, name), "rb") as f:
        return f.read().decode(enc, errors="replace")

def show(name, a, b, enc="utf-8"):
    lines = read_text(name, enc).splitlines()
    print("#" * 78)
    print(f"### {name}  lines {a}-{b}")
    print("#" * 78)
    for i in range(a, min(b, len(lines)) + 1):
        print(f"{i:4d}: {lines[i-1]}")
    print()

# interface_CAN: alarm/status/register list section
show("interface_CAN.txt", 1100, 1240)
show("interface_CAN.txt", 1330, 1430)
