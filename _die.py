import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
P = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\scratchpad-re-protocol\dwarf\libnet.dwarf.txt'
L = open(P,'rb').read().decode('utf-8', errors='replace').split('\n')

# line index of DIE offsets
off2line = {}
rec = re.compile(r'^ <(\d+)><([0-9a-f]+)>:\s*(Abbrev Number:.*)$')
for i,l in enumerate(L):
    m = rec.match(l)
    if m:
        off2line.setdefault(m.group(2), i)

def die(off, maxlines=400):
    i = off2line.get(off)
    if i is None:
        print('no die', off); return
    m = rec.match(L[i])
    depth = int(m.group(1))
    out=[]
    j=i
    while j < len(L):
        mm = rec.match(L[j])
        if mm:
            d = int(mm.group(1))
            if j>i and d <= depth: break
            out.append((d, mm.group(2), mm.group(3), L[j]))
        else:
            out.append((None,None,None,L[j]))
        j+=1
        if len(out)>maxlines: break
    for d,o,a,raw in out:
        print(raw[:200])

if __name__ == '__main__':
    die(sys.argv[1], int(sys.argv[2]) if len(sys.argv)>2 else 400)
