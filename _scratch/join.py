import sys, re, json
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
enums = json.load(open(r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_scratch\alarm_enums.json', encoding='utf-8'))
pairs = json.load(open(r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_scratch\res_pairs.json', encoding='utf-8'))

def name_for(desc):
    if not desc: return ''
    return pairs.get(desc, '')

out = {}
for e, mem in enums.items():
    rows = []
    for m in mem:
        rows.append({'member': m['name'], 'value': m['value'], 'key': m['desc'], 'name': name_for(m['desc'])})
    out[e] = rows

json.dump(out, open(r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_scratch\alarm_table.json','w',encoding='utf-8'), ensure_ascii=False, indent=1)

for e in ('DCAlarmTypes', 'DCAlarmTypes2', 'ACAlarmTypes', 'ACAlarmTypesCan', 'MDAlarmTypes'):
    print(f'==== {e} (members={len(out[e])})')
    for r in out[e]:
        # mask bit that selects this member = value-1
        print(f"  val={r['value']:>3} maskbit={r['value']-1:>3} {r['member']:<7} {r['key'] or '':<40} {r['name']}")
