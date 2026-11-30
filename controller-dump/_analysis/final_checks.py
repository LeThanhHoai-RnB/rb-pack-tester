import os, sys, io, re
from collections import Counter
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

def read_text(name, enc="utf-8"):
    with open(os.path.join(DIR, name), "rb") as f:
        return f.read().decode(enc, errors="replace")

# 1) interface_485 head
lines = read_text("interface_485.txt").splitlines()
print("### interface_485.txt head (40 lines)")
for i in range(1, 41):
    print(f"{i:4d}: {lines[i-1]}")
print()

# 2) net.log distinct message kinds
nl = read_text("net.log").splitlines()
kinds = Counter()
for ln in nl:
    # extract the message after timestamp
    m = re.sub(r"^\S+\s+\S+\s+", "", ln).strip()
    key = re.sub(r"=\S+|PeerAddress=\S+|\d+", "X", m)
    kinds[key] += 1
print("### net.log distinct message kinds")
for k, v in kinds.most_common(40):
    print(f"  ({v:3d}) {k[:130]}")
