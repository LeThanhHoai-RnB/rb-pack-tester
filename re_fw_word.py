import struct, os, sys

HEX = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\dc.hex"
OUTDIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\re_fw_out"
os.makedirs(OUTDIR, exist_ok=True)

# Parse Intel HEX with WORD addresses (16-bit words, big-endian byte order per word)
mem = {}   # word_addr -> 16-bit word
ela = 0
with open(HEX) as f:
    for line in f:
        line = line.strip()
        if not line or line[0] != ':':
            continue
        b = bytes.fromhex(line[1:])
        count, addr, rtype = b[0], (b[1]<<8)|b[2], b[3]
        data = b[4:4+count]
        if rtype == 0x00:
            base = (ela << 16) + addr   # word address
            for i in range(0, count, 2):
                hi, lo = data[i], data[i+1]
                mem[base + i//2] = (hi << 8) | lo
        elif rtype in (0x02, 0x04):
            ela = (data[0]<<8)|data[1]
        elif rtype == 0x01:
            pass

addrs = sorted(mem)
lo, hi = addrs[0], addrs[-1]
print("WORD address range: 0x%06X .. 0x%06X" % (lo, hi))
print("BYTE address range: 0x%06X .. 0x%06X" % (lo*2, hi*2+1))
print("Total words: %d  (bytes: %d)" % (len(mem), len(mem)*2))

# segments
segs = []
s = addrs[0]; p = addrs[0]
for a in addrs[1:]:
    if a == p+1: p = a
    else:
        segs.append((s,p)); s=a; p=a
segs.append((s,p))
print("Segments (word addr):")
for s,e in segs:
    print("  0x%06X .. 0x%06X  (%d words = %d bytes)" % (s,e,e-s+1,(e-s+1)*2))

# header words
for w in [lo, 0x090000, 0x0BFFFF]:
    if w in mem:
        print("word@0x%06X = 0x%04X" % (w, mem[w]))

# C28x opcode classify (big-endian word values)
def classify(w):
    if w == 0x7614: return 'LRET'
    if w == 0x7610: return 'LRETE'
    if w == 0x0006: return 'LRETR'
    if w == 0x7602: return 'IRET'
    if w == 0x7620: return 'LB*XAR7'
    if w == 0x7604: return 'LC*XAR7'
    if w == 0x7621: return 'IDLE'
    if w == 0x7616: return 'NMI'
    if w == 0x761C: return 'EMUINT'
    if w == 0x763F: return 'IACK'
    if (w & 0xFFF0) == 0xFFE0: return 'B'
    if (w & 0xFFF0) == 0x56C0: return 'BF'
    if (w & 0xFFF8) == 0x0008: return 'BANZ'
    if (w & 0xFFC0) == 0x8F80: return 'BAR_EQ'
    if (w & 0xFFC0) == 0x8FC0: return 'BAR_NEQ'
    if (w & 0xFFC0) == 0x0040: return 'LB'
    if (w & 0xFFC0) == 0x0080: return 'LC'
    if (w & 0xFFC0) == 0x00C0: return 'FFC'
    if (w & 0xFFC0) == 0x7640: return 'LCR'
    if (w & 0xFFF0) == 0x0010: return 'INTR'
    if (w & 0xFFF8) == 0x3E60: return 'LCR*XAR'
    if (w & 0xFF00) == 0x2E00: return 'LOOPNZ'
    if (w & 0xFF00) == 0x2C00: return 'LOOPZ'
    if (w & 0xFF00) == 0xB400: return 'IN'
    return None

def is_32bit(w):
    return ((w & 0xFFF0) == 0xFFE0 or (w & 0xFFF0) == 0x56C0 or (w & 0xFFF8) == 0x0008
            or (w & 0xFFC0) == 0x8F80 or (w & 0xFFC0) == 0x8FC0 or (w & 0xFFC0) == 0x0040
            or (w & 0xFFC0) == 0x0080 or (w & 0xFFC0) == 0x00C0 or (w & 0xFFC0) == 0x7640
            or (w & 0xFFF0) == 0x0010 or w == 0x763F or (w & 0xFF00) == 0x2E00
            or (w & 0xFF00) == 0x2C00 or (w & 0xFF00) == 0xB400)

def decode(wa, w1, w2=None):
    k = classify(w1)
    if k in ('LB','LC','FFC','LCR'):
        tgt = ((w1 & 0x3F) << 16) | w2
        return "%s 0x%06X" % (k, tgt)
    if k in ('B','BF'):
        cond = w1 & 0xF
        off = w2 if w2 < 0x8000 else w2 - 0x10000
        return "%s cond=%X -> 0x%06X" % (k, cond, wa+2+off)
    if k == 'BANZ':
        off = w2 if w2 < 0x8000 else w2 - 0x10000
        return "BANZ AR%d-- -> 0x%06X" % (w1&0x7, wa+2+off)
    if k == 'INTR':
        return "INTR INT%d" % (w1 & 0xF)
    if k == 'IACK':
        return "IACK 0x%04X" % w2
    if k in ('LOOPNZ','LOOPZ'):
        return "%s 0x%04X" % (k, w2)
    if k == 'IN':
        return "IN loc16,*(PA 0x%04X)" % w2
    if k == 'BAR_EQ':
        off = w2 if w2 < 0x8000 else w2 - 0x10000
        return "BAR AR%d,AR%d,EQ -> 0x%06X" % ((w1>>3)&7, w1&7, wa+2+off)
    if k == 'BAR_NEQ':
        off = w2 if w2 < 0x8000 else w2 - 0x10000
        return "BAR AR%d,AR%d,NEQ -> 0x%06X" % ((w1>>3)&7, w1&7, wa+2+off)
    if k:
        return k
    return "0x%04X" % w1

def disasm(start, count):
    lines = []
    wa = start
    for _ in range(count):
        if wa not in mem: 
            wa += 1; continue
        w1 = mem[wa]
        if is_32bit(w1) and wa+1 in mem:
            w2 = mem[wa+1]
            lines.append("0x%06X: %s" % (wa, decode(wa, w1, w2)))
            wa += 2
        else:
            lines.append("0x%06X: %s" % (wa, decode(wa, w1)))
            wa += 1
    return lines

print("\n=== codestart (word 0x080000) ===")
for l in disasm(0x080000, 4):
    print(l)

# collect call/branch targets
targets = {}
for wa in sorted(mem):
    w1 = mem[wa]
    if classify(w1) in ('LB','LC','FFC','LCR') and is_32bit(w1) and wa+1 in mem:
        tgt = ((w1 & 0x3F) << 16) | mem[wa+1]
        targets.setdefault(tgt, 0)
        targets[tgt] += 1

print("\n=== top function entry points (call/branch targets) ===")
for t in sorted(targets, key=lambda x: -targets[x])[:40]:
    inmem = 'Y' if t in mem else ' '
    print("0x%06X  refs=%d  inImage=%s" % (t, targets[t], inmem))
