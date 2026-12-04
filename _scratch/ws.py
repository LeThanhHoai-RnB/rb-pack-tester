import sys, os, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
roots = [
 r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP',
 r'D:\A9 Charger - Khảo Sát',
]
skip_dirs = {'tools','node_modules','.git','rb-pack-tester.git','_mongoread','build','ghidra_proj','_ghidra_proj','_c28x_ghidra','rb-ghidra-v10431'}
text_ext = {'.cs','.md','.txt','.py','.c','.h','.cpp','.java','.ini','.json','.ps1','.log','.bat','.xml','.csv'}
pat = re.compile(sys.argv[1], re.I)
maxh = int(sys.argv[2]) if len(sys.argv)>2 else 80
n=0
seen=set()
for root in roots:
    for dp, dn, fn in os.walk(root):
        dn[:] = [d for d in dn if d not in skip_dirs and not d.startswith('.')]
        for f in fn:
            ext = os.path.splitext(f)[1].lower()
            if ext not in text_ext: continue
            p = os.path.join(dp,f)
            if p in seen: continue
            seen.add(p)
            try:
                if os.path.getsize(p) > 8_000_000: continue
                txt = open(p,'rb').read().decode('utf-8', errors='replace')
            except Exception: continue
            for i,l in enumerate(txt.split('\n')):
                if pat.search(l):
                    n+=1
                    if n>maxh:
                        print('... truncated'); sys.exit()
                    print(f'{p}:{i+1}: {l.strip()[:200]}')
