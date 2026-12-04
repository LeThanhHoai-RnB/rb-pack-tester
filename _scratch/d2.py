import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
path = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\scratchpad-re-protocol\dwarf\libnet.dwarf.txt'
data = open(path, 'rb').read().decode('utf-8', errors='replace')
lines = data.split('\n')

def find(name):
    rx = re.compile(re.escape(name)+r'\s*$')
    idx = [i for i,l in enumerate(lines) if rx.search(l.strip())]
    return idx

for nm in sys.argv[1:]:
    idxs = find(nm)
    print(f'### {nm}: {len(idxs)} name-hits at lines {idxs[:8]}')
