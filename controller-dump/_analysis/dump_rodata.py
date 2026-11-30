import os, sys, io, re
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

with open(os.path.join(DIR, "battery_detect"), "rb") as f:
    data = f.read()

# dump region 0x46000-0x48000 decoded as GBK, showing printable runs with offsets
region = data[0x45800:0x48000]
print("Dump battery_detect 0x45800-0x48000 (GBK):")
# split into null-separated strings and print with offset
start = 0x45800
cur = bytearray()
cur_off = None
out = []
for i, b in enumerate(region):
    if b == 0:
        if len(cur) >= 2:
            out.append((cur_off, cur.decode("gbk", errors="replace")))
        cur = bytearray(); cur_off = None
    else:
        if cur_off is None:
            cur_off = start + i
        cur.append(b)
if len(cur) >= 2:
    out.append((cur_off, cur.decode("gbk", errors="replace")))

for off, s in out:
    if len(s.strip()) >= 2:
        print(f"0x{off:06x}: {s}")
