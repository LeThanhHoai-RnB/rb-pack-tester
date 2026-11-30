import os, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"
with open(os.path.join(DIR, "battery_detect"), "rb") as f:
    data = f.read()

region = data[0x48000:0x4d000]
print("battery_detect rodata 0x48000-0x4d000 (GBK null-separated strings):")
start = 0x48000
cur = bytearray(); cur_off = None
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
    t = s.strip()
    if len(t) >= 1 and any(c.isprintable() for c in t):
        print(f"0x{off:06x}: {t}")
