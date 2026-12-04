import sys, re, json
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
p = r'D:\HAOSEN\HSBT\HSBT\BAT.Common.dll'
b = open(p, 'rb').read()
n = 'CommonLib_EmunDescription'.encode('utf-16-le')
offs = []
i = 0
while True:
    i = b.find(n, i)
    if i < 0: break
    offs.append(i); i += 1

def payload_chars(start_byte, end_byte):
    seg = b[start_byte:end_byte].decode('utf-16-le', errors='replace')
    out = []
    for c in seg:
        o = ord(c)
        if o < 0x20: continue
        if 0x0B00 <= o <= 0x0BFF: continue
        if 0x1400 <= o <= 0x14FF: continue
        if 0x3C00 <= o <= 0x3CFF: continue
        out.append(c)
    return ''.join(out)

# key end: name is ascii, find terminating NUL-ish; scan forward from key start for first 2 bytes <0x20 after ascii run
pairs = {}
for k, st in enumerate(offs):
    end = offs[k+1] if k+1 < len(offs) else st + 200
    seg = b[st:st+120].decode('utf-16-le', errors='replace')
    m = re.match(r'(CommonLib_EmunDescription_\w+)', seg)
    if not m: continue
    key = m.group(1)
    key_bytes = len(key)*2
    val = payload_chars(st + key_bytes, end).strip()
    pairs[key] = val

print('pairs', len(pairs))
for key in ['CommonLib_EmunDescription_00000', 'CommonLib_EmunDescription_D0001', 'CommonLib_EmunDescription_D0004',
            'CommonLib_EmunDescription_D0005', 'CommonLib_EmunDescription_D0010', 'CommonLib_EmunDescription_D0053',
            'CommonLib_EmunDescription_D0065', 'CommonLib_EmunDescription_A0001', 'CommonLib_EmunDescription_A0065',
            'CommonLib_EmunDescription_M0041']:
    print(f'  {key} = {pairs.get(key)!r}')
json.dump(pairs, open(r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_scratch\res_pairs.json','w',encoding='utf-8'), ensure_ascii=False, indent=1)
