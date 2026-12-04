import sys, re, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')

CACHE = {}

def load(path):
    if path in CACHE: return CACHE[path]
    data = open(path, 'rb').read()
    for enc in ('gbk', 'gb18030', 'utf-8'):
        try:
            txt = data.decode(enc)
            break
        except Exception:
            continue
    else:
        txt = data.decode('gbk', errors='replace')
    CACHE[path] = txt.split('\n')
    return CACHE[path]

def search(path, pattern, ctx=0, maxhits=200, flags=re.I):
    lines = load(path)
    rx = re.compile(pattern, flags)
    hits = 0
    for i, l in enumerate(lines):
        if rx.search(l):
            hits += 1
            if hits > maxhits:
                print('... more hits truncated')
                return
            lo = max(0, i - ctx); hi = min(len(lines), i + 1 + ctx)
            for j in range(lo, hi):
                mark = '>' if j == i else ' '
                print(f'{mark}{j+1}: {lines[j].rstrip()[:400]}')
            if ctx: print('---')

def show(path, a, b):
    lines = load(path)
    for j in range(a-1, min(b, len(lines))):
        print(f'{j+1}: {lines[j].rstrip()[:400]}')

if __name__ == '__main__':
    cmd = sys.argv[1]
    if cmd == 's':
        path = sys.argv[2]; pat = sys.argv[3]
        ctx = int(sys.argv[4]) if len(sys.argv) > 4 else 0
        maxh = int(sys.argv[5]) if len(sys.argv) > 5 else 200
        search(path, pat, ctx, maxh)
    elif cmd == 'r':
        show(sys.argv[2], int(sys.argv[3]), int(sys.argv[4]))
