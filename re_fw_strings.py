import os, struct, re

BIN = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\re_fw_out\dc.bin"
data = open(BIN, "rb").read()
BASE = 0x080000
print("bin size", len(data))

# ---- ASCII strings (>=4 printable) ----
def extract_strings(buf, minlen=4):
    out = []
    cur = []
    start = 0
    for i, b in enumerate(buf):
        if 0x20 <= b < 0x7f:
            if not cur:
                start = i
            cur.append(chr(b))
        else:
            if len(cur) >= minlen:
                out.append((BASE + start, ''.join(cur)))
            cur = []
    if len(cur) >= minlen:
        out.append((BASE + start, ''.join(cur)))
    return out

strs = extract_strings(data)
print("\n=== ASCII strings (addr, text) ===")
for a, s in strs:
    print("0x%06X  %r" % (a, s))

# ---- IEEE754 float32 candidates (scan 4-byte aligned, values in plausible range) ----
print("\n=== float32 candidates (IEEE754) ===")
floats = []
for off in range(0, len(data)-3, 2):
    raw = data[off:off+4]
    v = struct.unpack('<f', raw)[0]
    if abs(v) > 0.001 and abs(v) < 100000 and not (v != v):
        # plausibility: finite and in range
        floats.append((BASE+off, raw, v))
# dedupe by value, show first ~120
seen = {}
for a, raw, v in floats:
    key = round(v, 6)
    seen.setdefault(key, (a, raw))
print("total float candidates:", len(floats), "unique:", len(seen))
for key in sorted(seen):
    a, raw = seen[key]
    print("0x%06X  %.8g   (raw %s)" % (a, key, raw.hex()))
