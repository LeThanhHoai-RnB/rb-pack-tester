import struct

BIN = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\re_fw_out\dc.bin"
data = open(BIN, "rb").read()
BASE = 0x080000

# word helpers
def word_le(off):
    return struct.unpack_from('<H', data, off)[0]
def word_be(off):
    return struct.unpack_from('>H', data, off)[0]

# known control-flow opcodes from SPRU430F (mask -> name)
def classify(w):
    # returns (kind, detail)
    if w == 0x7614: return 'LRET', None
    if w == 0x7610: return 'LRETE', None
    if w == 0x0006: return 'LRETR', None
    if w == 0x7602: return 'IRET', None
    if w == 0x7620: return 'LB*XAR7', None
    if w == 0x7604: return 'LC*XAR7', None
    if w == 0x7621: return 'IDLE', None
    if w == 0x7616: return 'NMI', None
    if w == 0x761C: return 'EMUINT', None
    if w == 0x763F: return 'IACK', None
    if (w & 0xFFF0) == 0xFFE0: return 'B', w & 0xF
    if (w & 0xFFF0) == 0x56C0: return 'BF', w & 0xF
    if (w & 0xFFF8) == 0x0008: return 'BANZ', w & 0x7
    if (w & 0xFFC0) == 0x8F80: return 'BAR_EQ', None
    if (w & 0xFFC0) == 0x8FC0: return 'BAR_NEQ', None
    if (w & 0xFFC0) == 0x0040: return 'LB', None
    if (w & 0xFFC0) == 0x0080: return 'LC', None
    if (w & 0xFFC0) == 0x00C0: return 'FFC', None
    if (w & 0xFFC0) == 0x7640: return 'LCR', None
    if (w & 0xFFF0) == 0x0010: return 'INTR', None
    if (w & 0xFFF8) == 0x3E60: return 'LCR*XAR', None
    if (w & 0xFF00) == 0x2E00: return 'LOOPNZ', None
    if (w & 0xFF00) == 0x2C00: return 'LOOPZ', None
    if (w & 0xFF00) == 0xB400: return 'IN', None
    return None, None

def scan(region_start_byte, region_end_byte, be=False):
    total = 0
    ctrl = 0
    kinds = {}
    off = region_start_byte
    while off + 2 <= region_end_byte:
        w = word_be(off) if be else word_le(off)
        total += 1
        k, d = classify(w)
        if k:
            ctrl += 1
            kinds[k] = kinds.get(k, 0) + 1
        off += 2
    return total, ctrl, kinds

regions = [
    ("hdr@080000", 0x080000 - BASE, 0x080004 - BASE),
    ("code@084000", 0x084000 - BASE, 0x084B4A - BASE),
    ("hdr@090000", 0x090000 - BASE, 0x090004 - BASE),
    ("main@090010", 0x090010 - BASE, 0x09A855 - BASE),
]

print("=== scan for control-flow opcode density (16-bit words) ===")
for name, s, e in regions:
    for be in (False, True):
        tot, ctrl, kinds = scan(s, e, be)
        order = 'BIG' if be else 'LIT'
        print(f"{name:<16} {order}: words={tot:<6} ctrl={ctrl:<6} ({100.0*ctrl/tot:.1f}%)  {dict(sorted(kinds.items(), key=lambda x:-x[1]))}")

# Also print the header values
print("\n=== headers ===")
print("0x080000 bytes:", data[0x080000-BASE:0x080004-BASE].hex(), "LE words:", hex(word_le(0)), hex(word_le(2)), "BE words:", hex(word_be(0)), hex(word_be(2)))
print("0x090000 bytes:", data[0x090000-BASE:0x090004-BASE].hex(), "LE words:", hex(word_le(0x090000-BASE)), hex(word_le(0x090002-BASE)), "BE words:", hex(word_be(0x090000-BASE)), hex(word_be(0x090002-BASE)))
print("0x0BFFFF bytes:", data[0x0BFFFF-BASE:0x0C0001-BASE].hex())
