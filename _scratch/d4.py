import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
path = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\scratchpad-re-protocol\dwarf\libnet.dwarf.txt'
data = open(path, 'rb').read().decode('utf-8', errors='replace').replace(chr(13),'')
lines = data.split('\n')

die_re = re.compile(r'^ <(\d+)><([0-9a-f]+)>: Abbrev Number: \d+(?: \(([^)]+)\))?')
attr_re = re.compile(r'^\s+<([0-9a-f]+)>\s+(DW_AT_\w+)\s*:\s*(.*)$')

dies = {}
order = []
cur = None
for i, l in enumerate(lines):
    m = die_re.match(l)
    if m:
        cur = {'depth': int(m.group(1)), 'off': m.group(2), 'tag': m.group(3) or '',
               'attrs': {}, 'line': i+1, 'name': None, 'idx': i}
        dies[cur['off']] = cur; order.append(cur)
        continue
    m2 = attr_re.match(l)
    if m2 and cur is not None:
        cur['attrs'].setdefault(m2.group(2), m2.group(3).strip())

def clean(v):
    if v.startswith('(') and ': ' in v:
        return v.split(': ', 1)[1]
    return v

for d in order:
    if 'DW_AT_name' in d['attrs']:
        d['name'] = clean(d['attrs']['DW_AT_name'])

def ref(v):
    m = re.match(r'<0x([0-9a-f]+)>', v or '')
    return m.group(1) if m else None

def describe(toff, depth=0):
    d = dies.get(toff)
    if not d: return '?', ''
    tg = d['tag'].replace('DW_TAG_','')
    nm = d['name']
    if tg == 'typedef':
        inner = ref(d['attrs'].get('DW_AT_type',''))
        nm2, extra = describe(inner, depth)
        return (d['name'] or nm2), f'typedef->{nm2}{extra}'
    if tg == 'array_type':
        inner = ref(d['attrs'].get('DW_AT_type',''))
        cnt = d['attrs'].get('DW_AT_count','?')
        n2,_ = describe(inner, depth)
        return f'{n2}[{cnt}]', ''
    if tg in ('pointer_type','reference_type'):
        inner = ref(d['attrs'].get('DW_AT_type',''))
        n2,_ = describe(inner, depth)
        return f'{n2}*', ''
    if tg in ('const_type','volatile_type'):
        inner = ref(d['attrs'].get('DW_AT_type',''))
        return describe(inner, depth)
    if tg in ('structure_type','class_type','union_type'):
        if nm: return nm, ''
        # anonymous: describe by members count
        return '<anon-struct>', ''
    if tg == 'base_type' or tg.endswith('_type') or tg=='unspecified_type':
        return nm or tg, ''
    return nm or tg, ''

def dump_struct(soff, label, maxdepth=2):
    h = dies.get(soff)
    if not h:
        print(f'  !! no DIE at 0x{soff}'); return
    bs = h['attrs'].get('DW_AT_byte_size','?')
    print(f'--- {label}  byte_size={bs}  (dwarf line {h["line"]}, off {h["off"]}, tag={h["tag"].replace("DW_TAG_","")})')
    for d in order[h['idx']+1:]:
        if d['depth'] <= h['depth']: break
        if d['tag'] != 'DW_TAG_member': continue
        nm = d['name'] or '<anon>'
        off = d['attrs'].get('DW_AT_data_member_location','?')
        toff = ref(d['attrs'].get('DW_AT_type',''))
        tname, extra = describe(toff)
        tsize = dies.get(toff,{}).get('attrs',{}).get('DW_AT_byte_size')
        print(f'   +{off:>6}  {nm:<30} {tname:<34} size={"?" if tsize is None else tsize}')

for t in sys.argv[1:]:
    if re.fullmatch(r'0x[0-9a-f]+', t):
        dump_struct(t[2:], t); continue
    hits = [d for d in order if d['name'] == t and d['tag'] == 'DW_TAG_typedef']
    if not hits:
        print(f'\n######## {t}: NOT a typedef')
        hits2 = [d for d in order if d['name']==t and 'type' in d['tag']]
        for h in hits2[:5]:
            print('   other DIE:', h['tag'], 'line', h['line'])
        continue
    print(f'\n######## {t}: {len(hits)} typedef(s)')
    for h in hits:
        inner = ref(h['attrs'].get('DW_AT_type',''))
        dump_struct(inner, f'{t} (typedef at dwarf line {h["line"]})')
