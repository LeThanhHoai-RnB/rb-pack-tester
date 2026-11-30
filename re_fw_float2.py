import struct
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

print("=== 0x084000 region (first 48 words) ===")
for i in range(48):
    w=0x084000+i
    print("0x%06X: 0x%04X" % (w, mem.get(w,0)))

# float both orders, only look for "nice" values
def tryf(w, order):
    if w not in mem or w+1 not in mem: return None
    if order==0:
        raw=(mem[w+1]<<16)|mem[w]
    else:
        raw=(mem[w]<<16)|mem[w+1]
    return struct.unpack('<f', struct.pack('<I', raw))[0]

print("\n=== plausible 'nice' float32 (both word orders) ===")
for w in sorted(mem):
    for o in (0,1):
        v=tryf(w,o)
        if v is None or v!=v: continue
        if abs(v)<0.0001 or abs(v)>100000: continue
        # "nice" = within 1% of a small integer or common value
        for nice in [0.5,1,2,3,3.3,4,5,6,8,10,12,16,24,32,48,50,64,100,128,256,300,500,1000,1500,2000,3000,4000,5000,8000,10000,32768,65536,3.14159]:
            if abs(v-nice) < nice*0.02+0.001:
                print("0x%06X order%d = %.6g  (~ %g)" % (w, o, v, nice))
                break
