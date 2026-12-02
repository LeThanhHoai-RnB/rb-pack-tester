import struct, glob, os

def dump(f):
    data = open(f,'rb').read()
    name = data[13:13+32].decode('ascii','replace')
    idx = struct.unpack('<I', data[0:4])[0]
    cnt = struct.unpack('<I', data[8:12])[0]
    body = data[176:]
    print('='*72)
    print(f'{f} len={len(data)} idx={idx} cnt={cnt} name={name} body_len={len(body)}')
    # print body as 16-byte rows with offsets
    for i in range(0, len(body), 16):
        row = body[i:i+16]
        hx = ' '.join(f'{x:02X}' for x in row)
        asc = ''.join(chr(x) if 32<=x<127 else '.' for x in row)
        print(f'  {176+i:04X}  {hx:<47}  {asc}')

for f in ['log/dbc_1.cfg','log/dbc_15.cfg','log/dbc_14.cfg','log/dbc_4.cfg']:
    dump(f)
    print()
