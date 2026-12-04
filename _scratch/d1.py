import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
path = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\scratchpad-re-protocol\dwarf\libnet.dwarf.txt'
# Stream to avoid loading 35MB fully? 35MB is fine.
data = open(path, 'rb').read().decode('utf-8', errors='replace')
lines = data.split('\n')
print('TOTAL LINES', len(lines))
for i, l in enumerate(lines[:40]):
    print(i+1, l[:200])
