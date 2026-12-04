import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
P = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\scratchpad-re-protocol\dwarf\libnet.dwarf.txt'
L = [l.rstrip('\r\n') for l in open(P,'rb').read().decode('utf-8', errors='replace').split('\n')]

rec = re.compile(r'^ <(\d+)><([0-9a-f]+)>:\s*Abbrev Number:\s*(\d+)\s*(?:\((DW_TAG_[a-z_]+)\))?')
attr = re.compile(r'^\s+<([0-9a-f]+)>\s+(DW_AT_[a-z_]+)\s*:\s*(.*)$')

dies = {}
order = []
stack = []
cur = None
for line in L:
    m = rec.match(line)
    if m:
        depth = int(m.group(1)); off = m.group(2); num = int(m.group(3)); tag = m.group(4)
        if tag is None:            # abbrev 0 -> end of children list
            if stack: stack.pop()
            cur = None
            continue
        d = {'tag': tag, 'off': off, 'depth': depth, 'attrs': {}, 'children': []}
        dies[off] = d
        order.append(off)
        while stack and dies[stack[-1]]['depth'] >= depth:
            stack.pop()
        if stack:
            dies[stack[-1]]['children'].append(off)
        stack.append(off)
        cur = d
        continue
    a = attr.match(line)
    if a and cur is not None:
        cur['attrs'].setdefault(a.group(2), a.group(3).strip())

def off_of(v):
    m = re.search(r'<0x([0-9a-f]+)>', v or '')
    return m.group(1) if m else None

def resolve(v, depth=0):
    o = off_of(v)
    if o is None or o not in dies or depth > 10: return str(v)
    d = dies[o]; t = d['tag']; at = d['attrs']
    if t == 'DW_TAG_base_type':
        return f"{at.get('DW_AT_name','?')}({at.get('DW_AT_byte_size','?')}B)"
    if t in ('DW_TAG_structure_type','DW_TAG_class_type','DW_TAG_union_type','DW_TAG_enumeration_type'):
        return f"{t.replace('DW_TAG_','')} {at.get('DW_AT_name','?')} sz={at.get('DW_AT_byte_size','?')}"
    if t == 'DW_TAG_typedef':
        return f"typedef {at.get('DW_AT_name','?')} = {resolve(at.get('DW_AT_type',''), depth+1)}"
    if t == 'DW_TAG_array_type':
        cnt = '?'
        for c in d['children']:
            cd = dies.get(c, {})
            if cd['tag'] == 'DW_TAG_subrange_type':
                cnt = cd['attrs'].get('DW_AT_count') or cd['attrs'].get('DW_AT_upper_bound', '?')
        return f"array[{cnt}] of {resolve(at.get('DW_AT_type',''), depth+1)}"
    if t == 'DW_TAG_pointer_type':
        return 'ptr->' + resolve(at.get('DW_AT_type',''), depth+1)
    if t == 'DW_TAG_const_type':
        return 'const ' + resolve(at.get('DW_AT_type',''), depth+1)
    if t == 'DW_TAG_reference_type':
        return 'ref ' + resolve(at.get('DW_AT_type',''), depth+1)
    return t

def dumpstruct(off, depth=0, maxd=1):
    d = dies[off]; at = d['attrs']
    print(f"== {d['tag']} name={at.get('DW_AT_name','<anon>')} byte_size={at.get('DW_AT_byte_size')} off={off}")
    for c in d['children']:
        cd = dies[c]
        if cd['tag'] != 'DW_TAG_member': continue
        loc = cd['attrs'].get('DW_AT_data_member_location', '0')
        print(f"  +{loc:>4}  {cd['attrs'].get('DW_AT_name','?'):30} {resolve(cd['attrs'].get('DW_AT_type',''))}")
        if depth < maxd:
            o = off_of(cd['attrs'].get('DW_AT_type',''))
            if o and o in dies and dies[o]['tag'] in ('DW_TAG_structure_type','DW_TAG_class_type','DW_TAG_union_type'):
                dumpstruct(o, depth+1, maxd)

if __name__ == '__main__':
    cmd = sys.argv[1]
    if cmd == 'find':
        pat = sys.argv[2]
        seen = set()
        for o in order:
            d = dies[o]; n = d['attrs'].get('DW_AT_name', '')
            if re.search(pat, n):
                key = (n, d['attrs'].get('DW_AT_byte_size'))
                print(o, d['tag'], n, d['attrs'].get('DW_AT_byte_size', ''))
    elif cmd == 'struct':
        dumpstruct(sys.argv[2], 0, int(sys.argv[3]) if len(sys.argv) > 3 else 1)
    elif cmd == 'type':
        print(resolve(' ' + sys.argv[2]))
    elif cmd == 'line':
        a = int(sys.argv[2]); b = int(sys.argv[3])
        for i in range(a-1, min(b, len(L))): print(i+1, L[i][:200])
