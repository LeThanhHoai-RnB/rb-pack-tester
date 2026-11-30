import os, sys, io, struct
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")

DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"
OUT = os.path.join(DIR, "_analysis")

# stm32.bin full string dump (ascii + utf8) search
with open(os.path.join(DIR, "stm32.bin"), "rb") as f:
    data = f.read()
print("stm32.bin size:", len(data), hex(len(data)))

# search specific strings in raw bytes (also allow case-insensitive for some)
def find_all(data, needle, label, ci=False):
    hay = data.lower() if ci else data
    n = needle.lower() if ci else needle
    idx = 0; found = []
    while True:
        i = hay.find(n, idx)
        if i < 0: break
        found.append(i); idx = i + 1
    return found

for pat in [b"CH_D1_FDCAN", b"CH_D2_R485", b"can2spi", b"lifeFrame", b"FDCAN", b"R485",
            b"485", b"CAN", b"SPI", b"UART", b"DBC", b"Flash", b"Boot", b"boot",
            b"STM32", b"stm32", b"G431", b"G474", b"G491", b"G4", b"V10431", b"10431"]:
    f = find_all(data, pat, pat.decode("latin1"))
    print(f"pattern {pat!r}: {len(f)} occurrences at {[hex(x) for x in f[:10]]}")

print()
# search for Cortex-M vector table: SP in 0x20000000..0x20040000
print("Vector table candidate scan (SP word in 0x20000000..0x20060000):")
cands = []
for off in range(0, len(data)-4, 4):
    sp = struct.unpack_from("<I", data, off)[0]
    if 0x20000000 <= sp <= 0x20060000:
        # also check reset vector (next word) points into flash 0x08000000..0x08100000
        if off+8 <= len(data):
            reset = struct.unpack_from("<I", data, off+4)[0]
            cands.append((off, hex(sp), hex(reset)))
print("candidates:", len(cands))
for c in cands[:30]:
    print("  off=%s SP=%s reset=%s" % (hex(c[0]), c[1], c[2]))
