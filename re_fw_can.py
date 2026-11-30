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

addrs = sorted(mem)
# scan for 32-bit immediates matching peripheral bases (low word, high word)
targets = {
    0x00048000: "CANA (D_CAN-A)",
    0x0004A000: "CANB (D_CAN-B)",
    0x00050000: "ADCA",
    0x00050200: "ADCB",
    0x00048000: "CANA",
    0x0004A000: "CANB",
    0x00056000: "SPI frame",
    0x00074000: "DMA",
    0x0005F000: "DCSM",
}
print("=== scan 32-bit immediates (low,high) near peripheral bases ===")
for i in range(len(addrs)-1):
    w = addrs[i]
    nxt = addrs[i+1]
    if nxt != w+1: continue
    lo, hi = mem[w], mem[w+1]
    v = (hi << 16) | lo
    for base, name in targets.items():
        if base <= v < base + 0x400:
            print("word 0x%06X: 32-bit imm 0x%08X -> %s (+0x%X)" % (w, v, name, v-base))
            break

# count occurrences of 0x4800/0x4A00 as a word (CAN page hint in DP-adjacent)
print("\n=== words == 0x4800..0x4AFF (CAN page) in image ===")
for w in addrs:
    v = mem[w]
    if 0x4800 <= v <= 0x4AFF:
        print("word 0x%06X = 0x%04X" % (w, v))
