import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
P = r"D:\A9 Charger - Khảo Sát\decompiled\haosen\NetConnectHelper.cs"
data = open(P,'rb').read().decode('gbk', errors='replace')
L = data.split('\n')
pat = sys.argv[1]
ctx = int(sys.argv[2]) if len(sys.argv)>2 else 0
for i,l in enumerate(L):
    if re.search(pat, l):
        lo=max(0,i-ctx); hi=min(len(L), i+ctx+1)
        print('=== match at line', i+1)
        for j in range(lo,hi):
            print(j+1, L[j].rstrip())
print('TOTAL LINES', len(L))
