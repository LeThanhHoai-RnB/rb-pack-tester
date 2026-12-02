# -*- coding: utf-8 -*-
import re

def read_any(path):
    for enc in ('utf-8', 'latin-1', 'cp1252'):
        try:
            with open(path, 'r', encoding=enc) as f:
                return f.read()
        except UnicodeDecodeError:
            continue
    with open(path, 'r', encoding='latin-1', errors='replace') as f:
        return f.read()

def parse(path):
    text = read_any(path)
    msgs = {}
    order = []
    cur = None
    for ln in text.splitlines():
        s = ln.strip()
        if s.startswith('BO_ '):
            m = re.match(r'^BO_\s+(\d+)\s+([^:]+):\s*(\d+)\s+(\S*)', s)
            if m:
                mid = int(m.group(1)); name=m.group(2).strip(); dlc=int(m.group(3)); tx=m.group(4)
                msgs[mid] = {'id':mid,'name':name,'dlc':dlc,'tx':tx,'cycle':None,'nsig':0}
                order.append(mid); cur = mid
        elif s.startswith('SG_ '):
            if cur is not None and cur in msgs:
                msgs[cur]['nsig'] += 1
        elif s.startswith('BA_ "GenMsgCycleTime" BO_ '):
            m = re.match(r'^BA_\s+"GenMsgCycleTime"\s+BO_\s+(\d+)\s+(\d+);', s)
            if m and int(m.group(1)) in msgs:
                msgs[int(m.group(1))]['cycle'] = int(m.group(2))
    return msgs, order, text

for path, tag in [(r'D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc','VF3_Power'),
                  (r'D:\test\19_BA_CAN_Matrix_V11.2.1.dbc','BA')]:
    msgs, order, text = parse(path)
    bms = [m for m in msgs.values() if m['tx']=='BMS' or m['name'].lower().startswith('bms')]
    print('='*90)
    print('%s: total=%d, BMS-msgs=%d' % (tag, len(msgs), len(bms)))
    print('='*90)
    for m in sorted(bms, key=lambda x: x['id']):
        print('0x%-4X %4d  %-34s dlc=%d cycle=%sms nsig=%d' % (m['id'], m['id'], m['name'], m['dlc'], m['cycle'] or 0, m['nsig']))
    print()
