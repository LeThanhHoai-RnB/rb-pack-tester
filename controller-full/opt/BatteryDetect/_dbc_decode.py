import struct, glob, os

def hexdump(b, off=0, n=None):
    if n is None: n = len(b)
    return ' '.join(f'{x:02X}' for x in b[off:off+n])

for f in sorted(glob.glob('log/dbc_*.cfg'), key=lambda x: int(''.join(filter(str.isdigit, os.path.basename(x))))):
    data = open(f,'rb').read()
    print('='*70)
    print(f, 'len=', len(data))
    # header
    h = data[:13]
    idx = struct.unpack('<I', h[0:4])[0]
    r0  = struct.unpack('<I', h[4:8])[0]
    cnt = struct.unpack('<I', h[8:12])[0]
    typ = h[12]
    name = data[13:13+32].decode('ascii','replace')
    print(f'  idx={idx} r0={r0} cnt={cnt} type_byte={typ:#x} name(32)={name!r}')
    # find first non-zero after name (offset 45)
    tail = data[45:]
    nz = next((i for i,b in enumerate(tail) if b!=0), None)
    print(f'  first non-zero after name at abs offset {45+nz}')
    print('  tail hex:', hexdump(tail, 0, 120))
    print()
