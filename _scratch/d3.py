import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
path = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\scratchpad-re-protocol\dwarf\libnet.dwarf.txt'
data = open(path, 'rb').read().decode('utf-8', errors='replace')
lines = data.split('\n')

die_re = re.compile(r'^ <(\d+)><([0-9a-f]+)>: Abbrev Number: \d+(?: \(([^)]+)\))?')
attr_re = re.compile(r'^\s+<([0-9a-f]+)>\s+(DW_AT_\w+)\s*:\s*(.*)$')

dies = {}          # off -> dict(depth, tag, attrs)
order = []
cur = None
for i, l in enumerate(lines):
    m = die_re.match(l)
    if m:
        depth = int(m.group(1)); off = m.group(2); tag = m.group(3) or ''
        cur = {'depth': depth, 'off': off, 'tag': tag, 'attrs': {}, 'line': i+1, 'name': None}
        dies[off] = cur; order.append(cur)
        continue
    m2 = attr_re.match(l)
    if m2 and cur is not None:
        a = m2.group(2); v = m2.group(3).strip()
        cur['attrs'].setdefault(a, v)

def clean(v):
    # "(indirect string, offset: 0x123): NAME"  or  "0x5"
    if ': ' in v and v.startswith('('):
        return v.split(': ', 1)[1]
    return v

for d in order:
    if 'DW_AT_name' in d['attrs']:
        d['name'] = clean(d['attrs']['DW_AT_name'])

def ref(off_val):
    m = re.match(r'<0x([0-9a-f]+)>', off_val or '')
    return m.group(1) if m else None

targets = sys.argv[1:]
for t in targets:
    hits = [d for d in order if d['name'] == t and d['tag'] in ('DW_TAG_structure_type','DW_TAG_class_type','DW_TAG_union_type')]
    print(f'\n######## {t}: {len(hits)} struct DIE(s)')
    for h in hits:
        bs = h['attrs'].get('DW_AT_byte_size','?')
        print(f"--- struct {t} byte_size={bs}  (dwarf line {h['line']}, off {h['off']})")
        # members: subsequent DIEs with depth = h.depth+1, tag member, until depth <= h.depth
        idx = order.index(h)
        for d in order[idx+1:]:
            if d['depth'] <= h['depth']:
                break
            if d['tag'] == 'DW_TAG_member':
                nm = d['name'] or '<anon>'
                off = d['attrs'].get('DW_AT_data_member_location','?')
                ty = d['attrs'].get('DW_AT_type','')
                toff = ref(ty)
                tn = dies.get(toff, {}).get('name') if toff else None
                tsize = dies.get(toff, {}).get('attrs',{}).get('DW_AT_byte_size') if toff else None
                ttag = dies.get(toff, {}).get('tag','') if toff else ''
                print(f"   +{off:>6}  {nm:<34} type={tn or ty} [{ttag.replace('DW_TAG_','')}, size={tsize}]")
