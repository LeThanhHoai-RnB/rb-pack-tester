import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
path = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\scratchpad-re-protocol\dwarf\libnet.dwarf.txt'
raw = open(path, 'rb').read().decode('utf-8', errors='replace')
lines = raw.replace('\r', '').split('\n')

die_re = re.compile(r'^ <(\d+)><([0-9a-f]+)>: Abbrev Number: \d+(?: \(([^)]+)\))?')
attr_re = re.compile(r'^\s+<([0-9a-f]+)>\s+(DW_AT_\w+)\s*:\s*(.*)$')

dies = {}
order = []
cur = None
for i, l in enumerate(lines):
    m = die_re.match(l)
    if m:
        cur = {'depth': int(m.group(1)), 'off': m.group(2), 'tag': m.group(3) or '',
               'attrs': {}, 'line': i + 1, 'name': None, 'seq': len(order)}
        dies[cur['off']] = cur
        order.append(cur)
        continue
    m2 = attr_re.match(l)
    if m2 is not None and cur is not None:
        cur['attrs'].setdefault(m2.group(2), m2.group(3).strip())

def clean(v):
    if v.startswith('('):
        if '): ' in v:
            return v.rsplit('): ', 1)[-1]
        return v.split('):', 1)[-1].lstrip(': ')
    return v

for d in order:
    if 'DW_AT_name' in d['attrs']:
        d['name'] = clean(d['attrs']['DW_AT_name'])

def ref(v):
    m = re.match(r'<0x([0-9a-f]+)>', v or '')
    return m.group(1) if m else None

def describe(toff):
    d = dies.get(toff)
    if not d:
        return '?'
    tg = d['tag'].replace('DW_TAG_', '')
    if tg == 'typedef':
        return f"{d['name'] or describe(ref(d['attrs'].get('DW_AT_type','')))}"
    if tg == 'array_type':
        cnt = d['attrs'].get('DW_AT_count') or ('ub:' + d['attrs'].get('DW_AT_upper_bound','?'))
        return f"{describe(ref(d['attrs'].get('DW_AT_type','')))}[{cnt}]"
    if tg in ('pointer_type', 'reference_type'):
        return f"{describe(ref(d['attrs'].get('DW_AT_type','')))}*"
    if tg in ('const_type', 'volatile_type'):
        return describe(ref(d['attrs'].get('DW_AT_type', '')))
    return d['name'] or f'<anon:{tg}>'

def dump_struct(soff, label):
    h = dies.get(soff)
    if not h:
        print(f'  !! no DIE at 0x{soff}')
        return
    bs = h['attrs'].get('DW_AT_byte_size', '?')
    print(f'--- {label}   byte_size={bs}   [dwarf line {h["line"]}, off 0x{h["off"]}]')
    for d in order[h['seq'] + 1:]:
        if d['depth'] <= h['depth']:
            break
        if d['tag'] != 'DW_TAG_member':
            continue
        nm = d['name'] or '<anon>'
        off = d['attrs'].get('DW_AT_data_member_location', '?')
        toff = ref(d['attrs'].get('DW_AT_type', ''))
        tsize = dies.get(toff, {}).get('attrs', {}).get('DW_AT_byte_size')
        print(f'   +{off:>6}  {nm:<32} {describe(toff):<40} size={"?" if tsize is None else tsize}')

mode = sys.argv[1]
if mode == 'find':
    sub = sys.argv[2]
    seen = set()
    for d in order:
        if d['name'] and sub.lower() in d['name'].lower():
            key = (d['name'], d['tag'])
            if key in seen:
                continue
            seen.add(key)
            bs = d['attrs'].get('DW_AT_byte_size', '')
            print(f"{d['tag'].replace('DW_TAG_',''):<16} {d['name']:<40} size={bs:<6} line={d['line']} off=0x{d['off']}")
elif mode == 'dump':
    for t in sys.argv[2:]:
        if re.fullmatch(r'0x[0-9a-f]+', t):
            dump_struct(t[2:], t)
            continue
        hits = [d for d in order if d['name'] == t]
        for h in hits:
            tg = h['tag'].replace('DW_TAG_', '')
            if tg == 'typedef':
                dump_struct(ref(h['attrs'].get('DW_AT_type', '')), f'{t} (typedef line {h["line"]})')
            elif tg in ('structure_type', 'class_type', 'union_type'):
                dump_struct(h['off'], f'{t} (struct line {h["line"]})')
