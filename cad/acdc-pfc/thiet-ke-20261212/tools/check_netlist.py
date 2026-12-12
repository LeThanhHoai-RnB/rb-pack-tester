"""Kiem tra netlist xuat tu KiCad: net chi co 1 chan, va in thanh vien cac net chinh."""
import re, sys
t = open(sys.argv[1], encoding="utf-8").read()
nets = {}
parts = re.split(r'\(net\s+\(code', t)[1:]
for p in parts:
    name = re.search(r'\(name "([^"]*)"\)', p).group(1)
    nets[name.lstrip("/")] = re.findall(r'\(node\s+\(ref "([^"]+)"\)\s+\(pin "([^"]+)"\)', p)
print("so net:", len(nets), "| so linh kien:", len(re.findall(r'\(comp\s', t)))
print("net chi 1 chan:", sorted(n for n, v in nets.items() if len(v) < 2))
print("net khong ten (tu dat):", sum(1 for n in nets if n.startswith("Net-")))
for n in sys.argv[2:]:
    v = nets.get(n, [])
    print("%-14s %3d  %s" % (n, len(v), " ".join("%s.%s" % x for x in v[:70])))
