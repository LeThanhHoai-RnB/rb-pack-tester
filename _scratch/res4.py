import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
p = r'D:\HAOSEN\HSBT\HSBT\BAT.Common.dll'
b = open(p, 'rb').read()
n = 'CommonLib_EmunDescription'.encode('utf-16-le')
offs = []
i = 0
while True:
    i = b.find(n, i)
    if i < 0:
        break
    offs.append(i)
    i += 1
print('occurrences', len(offs), 'first', offs[:3], 'last', offs[-3:])

def dec(off, ln=200):
    seg = b[off:off+ln]
    return seg.decode('utf-16-le', errors='replace')

print('FIRST KEY AREA:', repr(dec(offs[0]-40, 260)))
print()
print('LAST KEY AREA:', repr(dec(offs[-1]-40, 900)))
