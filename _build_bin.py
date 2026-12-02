import struct

HEX = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\dc.hex"
OUT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\re_fw_out\dc_le.bin"

# parse word-addressed big-endian
mem = {}
ela = 0
with open(HEX) as f:
    for line in f:
        line = line.strip()
        if not line or line[0] != ':':
            continue
        b = bytes.fromhex(line[1:])
        count, addr, rtype = b[0], (b[1] << 8) | b[2], b[3]
        data = b[4:4 + count]
        if rtype == 0:
            base = (ela << 16) + addr
            for i in range(0, count, 2):
                mem[base + i // 2] = (data[i] << 8) | data[i + 1]
        elif rtype in (0x02, 0x04):
            ela = (data[0] << 8) | data[1]

print("words:", len(mem), "min", hex(min(mem)), "max", hex(max(mem)))
print("codestart 0x80000:", hex(mem.get(0x80000, 0)), "0x80001:", hex(mem.get(0x80001, 0)))
print("entry 0x9a678:", hex(mem.get(0x9a678, 0)))

# build full image 0x80000..0xBFFFF (0x40000 words -> 0x80000 bytes), fill 0xFF
LO = 0x80000
HI = 0xBFFFF
nwords = HI - LO + 1
img = bytearray([0xFF]) * (nwords * 2)
for w, v in mem.items():
    if LO <= w <= HI:
        off = (w - LO) * 2
        img[off] = v & 0xFF          # little-endian: low byte first
        img[off + 1] = (v >> 8) & 0xFF

with open(OUT, "wb") as f:
    f.write(img)
print("wrote", OUT, len(img), "bytes")

# coverage summary per 0x1000-word block
cov = {}
for w in mem:
    if LO <= w <= HI:
        b = (w - LO) // 0x1000
        cov[b] = cov.get(b, 0) + 1
print("non-FF block coverage (block -> word count):")
for b in sorted(cov):
    print("  0x%06x: %d words" % (LO + b * 0x1000, cov[b]))
