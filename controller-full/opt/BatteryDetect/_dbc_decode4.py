import struct

def show(f, start=0xB0):
    data = open(f,'rb').read()
    body = data[start:]
    print(f'=== {f} (body from {start:#x}, len {len(body)}) ===')
    for i in range(0, len(body), 8):
        chunk = body[i:i+8]
        hx = ' '.join(f'{x:02X}' for x in chunk)
        asc = ''.join(chr(x) if 32<=x<127 else '.' for x in chunk)
        print(f'{start+i:04X}  {hx:<23}  {asc}')
    # candidate doubles at every offset
    print('--- candidate float64 (nice values) ---')
    for i in range(0, len(body)-8):
        v = struct.unpack('<d', body[i:i+8])[0]
        if abs(v) < 1e6 and v != 0 and (abs(v) in (0.1,0.2,0.5,1.0,0.01,0.02,0.05,10.0,100.0,1000.0,10000.0,100000.0,1000000.0) or abs(v - round(v,1))<1e-9):
            # check the 2 bytes before as a plausible length
            ln = struct.unpack('<H', body[i-2:i])[0] if i>=2 else None
            sb = struct.unpack('<H', body[i-4:i-2])[0] if i>=4 else None
            print(f'  off {start+i:#x}: double={v!r}  len@-2={ln}  startbit@-4={sb}')

for f in ['log/dbc_15.cfg','log/dbc_4.cfg','log/dbc_1.cfg']:
    show(f)
    print()
