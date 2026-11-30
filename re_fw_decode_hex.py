import sys, os

HEX = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\dc.hex"
OUTDIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\re_fw_out"
os.makedirs(OUTDIR, exist_ok=True)

records = []
ela = 0
with open(HEX, "r") as f:
    for lineno, line in enumerate(f, 1):
        line = line.strip()
        if not line or line[0] != ':':
            continue
        # parse
        try:
            b = bytes.fromhex(line[1:])
        except Exception as e:
            print("BAD HEX line", lineno, repr(line), e)
            continue
        # checksum
        s = sum(b) & 0xFF
        if s != 0:
            print("CHECKSUM FAIL line", lineno, "sum=%02X" % s)
        count = b[0]
        addr = (b[1] << 8) | b[2]
        rtype = b[3]
        data = b[4:4+count]
        if rtype == 0x00:
            full = (ela << 16) + addr
            records.append((full, data))
        elif rtype == 0x04:
            ela = (data[0] << 8) | data[1]
        elif rtype == 0x02:
            ela = (data[0] << 8) | data[1]
        elif rtype == 0x05:
            pass
        elif rtype == 0x01:
            pass
        else:
            print("rtype", rtype, "line", lineno)

# merge contiguous / analyze ranges
records.sort(key=lambda x: x[0])
# build dict
mem = {}
for addr, data in records:
    for i, c in enumerate(data):
        mem[addr + i] = c

if not mem:
    print("no data")
    sys.exit(1)

addrs = sorted(mem.keys())
lo, hi = addrs[0], addrs[-1]
print("Address range: 0x%08X .. 0x%08X" % (lo, hi))
print("Total bytes: %d (0x%X)" % (len(mem), len(mem)))

# gap analysis
gaps = []
prev = addrs[0]
for a in addrs[1:]:
    if a != prev + 1:
        gaps.append((prev + 1, a - 1))
    prev = a
print("Gaps (non-contiguous):")
for g in gaps:
    print("  0x%08X .. 0x%08X  (size %d)" % (g[0], g[1], g[1]-g[0]+1))

# segment summary
segs = []
start = addrs[0]; prev = addrs[0]
for a in addrs[1:]:
    if a == prev + 1:
        prev = a
    else:
        segs.append((start, prev))
        start = a; prev = a
segs.append((start, prev))
print("Contiguous segments:")
for s in segs:
    print("  0x%08X .. 0x%08X  (size 0x%X = %d)" % (s[0], s[1], s[1]-s[0]+1, s[1]-s[0]+1))

# write full binary mapped to absolute addresses (sparse)
bin_path = os.path.join(OUTDIR, "dc.bin")
with open(bin_path, "wb") as fo:
    for a in range(lo, hi + 1):
        fo.write(bytes([mem.get(a, 0xFF)]))
print("Wrote", bin_path, "size", os.path.getsize(bin_path))

# Also write a 0x080000-based dump
print()
print("First 64 bytes @0x080000:")
print(' '.join('%02X' % mem.get(0x080000+i, 0) for i in range(64)))
print("Bytes @0x084000:")
print(' '.join('%02X' % mem.get(0x084000+i, 0) for i in range(64)))
print("Bytes @0x08A000 (tail area):")
print(' '.join('%02X' % mem.get(0x08A000+i, 0) for i in range(64)))
print("Bytes @0x0BFFFF:")
print(' '.join('%02X' % mem.get(0x0BFFFF+i, 0) for i in range(4)))
