import struct, os

HEX = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\dc.hex"
OUTDIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\re_fw_out"
os.makedirs(OUTDIR, exist_ok=True)

# parse word-addressed big-endian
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

COND={0:'NEQ',1:'EQ',2:'GT',3:'GEQ',4:'LT',5:'LEQ',6:'HI',7:'HIS',8:'LO',9:'LOS',10:'NOV',11:'OV',12:'NTC',13:'TC',14:'NBIO',15:'UNC'}

def is32(w):
    return ((w&0xFFF0)==0xFFE0 or (w&0xFFF0)==0x56C0 or (w&0xFFF8)==0x0008
        or (w&0xFFC0)==0x8F80 or (w&0xFFC0)==0x8FC0 or (w&0xFFC0)==0x0040
        or (w&0xFFC0)==0x0080 or (w&0xFFC0)==0x00C0 or (w&0xFFC0)==0x7640
        or (w&0xFFF0)==0x0010 or w==0x763F or (w&0xFF00)==0x2E00
        or (w&0xFF00)==0x2C00 or (w&0xFF00)==0xB400
        or (w&0xFF00)==0x2800)   # MOV loc16,#imm16 (2-word)

def loc16_str(b):
    # b = low 8 bits of word (addressing field)
    if b & 0x80 == 0:
        return "@0x%02X" % (b & 0x3F)
    n = (b >> 3) & 0x7
    m = b & 0x7
    modes = {0:'*XAR%d++',1:'*--XAR%d',2:'*XAR%d++',3:'*XAR%d[AR0]',4:'*XAR%d[AR1]',5:'*XAR%d[3bit]',6:'*XAR%d[AR%]',7:'*XAR%d'}
    # simplify
    return ("*XAR%d" % n) + ("[%d]"%m if m else "")

def dec(wa, w1, w2=None):
    top8 = w1 >> 8
    top7 = w1 >> 9
    hi5  = w1 >> 11
    low8 = w1 & 0xFF
    # 32-bit control
    if (w1&0xFFC0)==0x0040: return "LB 0x%06X" % (((w1&0x3F)<<16)|w2)
    if (w1&0xFFC0)==0x0080: return "LC 0x%06X" % (((w1&0x3F)<<16)|w2)
    if (w1&0xFFC0)==0x00C0: return "FFC 0x%06X" % (((w1&0x3F)<<16)|w2)
    if (w1&0xFFC0)==0x7640: return "LCR 0x%06X" % (((w1&0x3F)<<16)|w2)
    if (w1&0xFFF0)==0xFFE0:
        off=w2 if w2<0x8000 else w2-0x10000; return "B %s, 0x%06X" % (COND[w1&0xF], wa+2+off)
    if (w1&0xFFF0)==0x56C0:
        off=w2 if w2<0x8000 else w2-0x10000; return "BF %s, 0x%06X" % (COND[w1&0xF], wa+2+off)
    if (w1&0xFFF8)==0x0008:
        off=w2 if w2<0x8000 else w2-0x10000; return "BANZ AR%d--,0x%06X" % (w1&7, wa+2+off)
    if (w1&0xFFC0)==0x8F80:
        off=w2 if w2<0x8000 else w2-0x10000; return "BAR AR%d,AR%d,EQ ->0x%06X"%((w1>>3)&7,w1&7,wa+2+off)
    if (w1&0xFFC0)==0x8FC0:
        off=w2 if w2<0x8000 else w2-0x10000; return "BAR AR%d,AR%d,NEQ ->0x%06X"%((w1>>3)&7,w1&7,wa+2+off)
    if (w1&0xFFF0)==0x0010: return "INTR INT%d" % (w1&0xF)
    if w1==0x763F: return "IACK 0x%04X" % w2
    if (w1&0xFF00)==0x2E00: return "LOOPNZ %s,#0x%04X"%(loc16_str(low8),w2)
    if (w1&0xFF00)==0x2C00: return "LOOPZ %s,#0x%04X"%(loc16_str(low8),w2)
    if (w1&0xFF00)==0xB400: return "IN %s,*(PA 0x%04X)"%(loc16_str(low8),w2)
    if (w1&0xFF00)==0x2800: return "MOV %s,#0x%04X" % (loc16_str(low8), w2)
    # 16-bit
    if w1==0x761F: return "MOVW DP,#?"  # handled specially, but 761F is 2-word
    if w1==0x7614: return "LRET"
    if w1==0x7610: return "LRETE"
    if w1==0x0006: return "LRETR"
    if w1==0x7602: return "IRET"
    if w1==0x7620: return "LB *XAR7"
    if w1==0x7604: return "LC *XAR7"
    if w1==0x7621: return "IDLE"
    if w1==0x7616: return "NMI"
    if w1==0x761C: return "EMUINT"
    if (w1&0xFFF8)==0x3E60: return "LCR *XAR%d" % (w1&7)
    if w1==0xFF54: return "NEG ACC"
    if w1==0xFF55: return "NOT ACC"
    # MOVW DP (2-word) -- detect before generic
    # data movement
    if top7==0x49: return "MOV AX,%s" % loc16_str(low8)
    if top7==0x4B: return "MOV %s,AX" % loc16_str(low8)
    if top8==0x2B: return "MOV %s,#0" % loc16_str(low8)
    if top8==0x2D: return "MOV T,%s" % loc16_str(low8)
    if top8==0x21: return "MOV %s,T" % loc16_str(low8)
    if top8==0x02: return "MOVB ACC,#0x%02X" % low8
    if top7==0x4D: return "MOVB AX,#0x%02X" % low8
    if top8==0x06: return "MOVL ACC,%s" % loc16_str(low8)
    if top8==0x1E: return "MOVL %s,ACC" % loc16_str(low8)
    if top8==0x07: return "ADDL ACC,%s" % loc16_str(low8)
    if top8==0x03: return "SUBL ACC,%s" % loc16_str(low8)
    if top8==0x0F: return "CMPL ACC,%s" % loc16_str(low8)
    # MOVL loc32,XARn store family
    xar = {0x3A:'XAR0',0xB2:'XAR1',0xAA:'XAR2',0xA2:'XAR3',0xA8:'XAR4',0xA0:'XAR5',0xC2:'XAR6',0xC3:'XAR7'}
    if top8 in xar: return "MOVL %s,%s" % (loc16_str(low8), xar[top8])
    # ALU AX
    if top7==0x4A: return "ADD AX,%s" % loc16_str(low8)
    if top7==0x4F: return "SUB AX,%s" % loc16_str(low8)
    if top7==0x2A: return "CMP AX,%s" % loc16_str(low8)
    if top7==0x67: return "AND AX,%s" % loc16_str(low8)
    if top7==0x65: return "OR AX,%s" % loc16_str(low8)
    if top7==0x38: return "XOR AX,%s" % loc16_str(low8)
    # ACC logical
    if top8==0x89: return "AND ACC,%s" % loc16_str(low8)
    if top8==0xAF: return "OR ACC,%s" % loc16_str(low8)
    if top8==0xB7: return "XOR ACC,%s" % loc16_str(low8)
    # INC/DEC
    if top8==0x0A: return "INC %s" % loc16_str(low8)
    if top8==0x0B: return "DEC %s" % loc16_str(low8)
    # TBIT
    if (w1 & 0xF000)==0x4000: return "TBIT %s,#%d" % (loc16_str(low8 & 0x0F), (w1>>8)&0xF)
    # MOV loc16,ARn (0x78xx-0x7Fxx)
    if hi5==0x0F: 
        n=(w1>>8)&7
        return "MOV %s,AR%d" % (loc16_str(low8), n)
    return "0x%04X" % w1

def disasm(start, count):
    out=[]
    wa=start
    for _ in range(count):
        if wa not in mem: out.append("0x%06X: (gap)"%wa); wa+=1; continue
        w1=mem[wa]
        if is32(w1) and wa+1 in mem:
            w2=mem[wa+1]
            out.append("0x%06X: %s" % (wa, dec(wa,w1,w2)))
            wa+=2
        else:
            out.append("0x%06X: %s" % (wa, dec(wa,w1)))
            wa+=1
    return out

print("===== ENTRY POINT 0x09A678 (disasm) =====")
for l in disasm(0x09A678, 90):
    print(l)

print("\n===== CODESTART 0x080000 =====")
for l in disasm(0x080000, 3):
    print(l)
print("\n===== 0x090000 header =====")
for l in disasm(0x090000, 3):
    print(l)

# MOVW DP histogram
print("\n===== MOVW DP immediate histogram (top 50) =====")
from collections import Counter
dp=Counter()
for wa in sorted(mem):
    if wa+1 in mem and mem[wa]==0x761F:
        dp[mem[wa+1]]+=1
for v,c in dp.most_common(50):
    # classify
    print("DP=0x%04X  (%4d)  -> page addr 0x%04X" % (v, c, v<<6))

# also count 0x28xx MOV loc16,#imm (to see immediate constants like CAN ids)
print("\n===== MOV loc16,#imm16 immediate histogram (top 40) =====")
mi=Counter()
for wa in sorted(mem):
    w1=mem.get(wa,0)
    if (w1&0xFF00)==0x2800 and wa+1 in mem:
        mi[mem[wa+1]]+=1
for v,c in mi.most_common(40):
    print("imm=0x%04X (%4d)" % (v,c))

# word-family histogram
print("\n===== opcode top-byte histogram (top 30) =====")
fam=Counter()
for wa in sorted(mem):
    w1=mem[wa]
    fam[w1>>8]+=1
for v,c in fam.most_common(30):
    print("0x%02Xxx  (%5d)" % (v,c))
