import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
path = r'D:\A9 Charger - Khảo Sát\decompiled\haosen\NetConnectHelper.cs'
lines = open(path,'rb').read().decode('gbk',errors='replace').split('\n')
for i,l in enumerate(lines):
    if re.search(r'unpackreturn\s*\(', l) and 'public' in l:
        print(f'### {i+1}: {l.strip()}')
        for j in range(i+1, min(i+12, len(lines))):
            t = lines[j].rstrip()
            if t.strip()=='' : continue
            print(f'   {j+1}: {t[:160]}')
