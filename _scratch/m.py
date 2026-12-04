import sys, re, glob, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
root = r'D:\A9 Charger - Khảo Sát\decompiled\haosen'
pat = sys.argv[1]
ctx = int(sys.argv[2]) if len(sys.argv) > 2 else 0
maxh = int(sys.argv[3]) if len(sys.argv) > 3 else 60
exts = ('.cs',)
rx = re.compile(pat, re.I)
total = 0
for path in sorted(glob.glob(os.path.join(root, '**', '*'), recursive=True)):
    if not path.endswith(exts): continue
    try:
        lines = open(path, 'rb').read().decode('gbk', errors='replace').split('\n')
    except Exception as e:
        continue
    for i, l in enumerate(lines):
        if rx.search(l):
            total += 1
            if total > maxh:
                print('... truncated'); sys.exit()
            print(f'{os.path.basename(path)}:{i+1}: {l.strip()[:220]}')
            if ctx:
                for j in range(i+1, min(i+1+ctx, len(lines))):
                    print(f'    {j+1}: {lines[j].strip()[:200]}')
