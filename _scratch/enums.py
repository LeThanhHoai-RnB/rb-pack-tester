import sys, re, json
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
path = r'D:\A9 Charger - Khảo Sát\decompiled\haosen\CommonLib.cs'
lines = open(path, 'rb').read().decode('gbk', errors='replace').split('\n')

enum_re = re.compile(r'^\s*(?:public|internal)\s+enum\s+(\w+)\s*$')
member_re = re.compile(r'^\s*(?:\[Description\("([^"]+)"\)\]\s*)?$')
name_re = re.compile(r'^\s*(\w+)\s*(?:=\s*(-?\d+))?\s*,?\s*$')

out = {}
i = 0
while i < len(lines):
    m = enum_re.match(lines[i])
    if not m:
        i += 1
        continue
    ename = m.group(1)
    j = i + 1
    # skip '{'
    members = []
    pending_desc = None
    val = -1
    while j < len(lines):
        l = lines[j]
        if re.match(r'^\s*\}', l):
            break
        dm = re.search(r'\[Description\("([^"]+)"\)\]', l)
        if dm:
            pending_desc = dm.group(1)
            j += 1
            continue
        nm = name_re.match(l)
        if nm and nm.group(1) != '':
            name = nm.group(1)
            if nm.group(2) is not None:
                val = int(nm.group(2))
            else:
                val += 1
            members.append({'name': name, 'value': val, 'desc': pending_desc})
            pending_desc = None
        j += 1
    out[ename] = members
    i = j + 1

for e in ['DCAlarmTypes', 'DCAlarmTypes2', 'ACAlarmTypes', 'ACAlarmTypesCan', 'MDAlarmTypes']:
    mem = out.get(e, [])
    print(f'==== {e}: {len(mem)} members, value range {mem[0]["value"]}..{mem[-1]["value"]}' if mem else f'==== {e}: MISSING')
    for x in mem[:4] + [{'name': '...', 'value': '...', 'desc': ''}] + mem[-3:]:
        print('   ', x)
json.dump(out, open(r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_scratch\alarm_enums.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print('saved json')
