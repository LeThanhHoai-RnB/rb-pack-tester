import struct, os

HEX = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\dc.hex"
mem = {}
ela = 0
with open(HEX) as f:
    for line in f:
        line=line.strip()
        if not line or line[0]!=':': continue
        b=bytes.fromhex(line[1:])
        count,addr,rtype=b[0],(b[1]<<8)|b[2],b[3]
        data=b[4:4+count]
        if rtype==0:
            base=(ela<<16)+addr
            for i in range(0,count,2):
                mem[base+i//2]=(data[i]<<8)|data[i+1]
        elif rtype in (0x02,0x04):
            ela=(data[0]<<8)|data[1]

# float32: value = (word[W+1]<<16)|word[W]
def f32_at(w):
    if w in mem and w+1 in mem:
        raw = (mem[w+1] << 16) | mem[w]
        return struct.unpack('<f', struct.pack('<I', raw))[0]
    return None

# scan all words for plausible float constants
cands = {}
for w in sorted(mem):
    v = f32_at(w)
    if v is None: continue
    if v != v: continue
    if abs(v) < 1e-6 or abs(v) > 1e6: continue
    key = round(v, 5)
    cands.setdefault(key, w)

print("=== float32 candidates (unique, sorted) ===")
for k in sorted(cands):
    w = cands[k]
    print("0x%06X  %.8g" % (w, k))

# look for common DC/DC values
print("\n=== notable float values search ===")
interesting = [3.3, 5.0, 12.0, 24.0, 48.0, 0.001, 0.01, 0.1, 1.0, 2.0, 10.0, 100.0, 32768.0, 65536.0, 3.14159, 0.5]
for target in interesting:
    hits = [w for w,k in cands.items() if abs(k-target) < target*0.01+0.0001]
    for w in hits:
        print("  ~%g  @ 0x%06X  (%s)" % (target, w, cands[w]))

# quick disasm of 0x084000 region (first 40 words)
print("\n=== 0x084000 raw words (first 40) ===")
for i in range(40):
    w = 0x084000 + i
    print("0x%06X: 0x%04X" % (w, mem.get(w,0)))
