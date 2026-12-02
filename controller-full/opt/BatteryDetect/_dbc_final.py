import struct, glob, os

def dbl(b):
    return struct.unpack('<d', b)[0]

# compute the dbc_15 factor
print('dbc_15 factor bytes:', dbl(bytes.fromhex('FCA9F1D24D62503F')))
print('dbc_4 0.01 factor:', dbl(bytes.fromhex('7B14AE47E17A843F')))

def can_id_str(v):
    p = (v>>26)&0x7
    pf = (v>>16)&0xFF
    ps = (v>>8)&0xFF
    sa = v&0xFF
    return f'0x{v:08X} (P={p} PF=0x{pf:02X} PS=0x{ps:02X} SA=0x{sa:02X})'

names = {
 'E7ACDC2F42E370E3FB46CA851481CBE1':'profile-A (8-sig)',
 '3648D13C8529D4002A2C3E247C10F90A':'profile-B (7-sig)',
 'BEECAECA4F514181725C8E4D4B407D3D':'profile-C (10-sig)',
 '3A3E7340726296D109FA122A3AEC61E8':'profile-D (4-sig)',
 'BBB8F18916D16F791E6F3A48169FC758':'profile-E (4-sig)',
}

out=[]
for f in sorted(glob.glob('log/dbc_*.cfg'), key=lambda x:int(''.join(filter(str.isdigit,os.path.basename(x))))):
    d=open(f,'rb').read()
    idx=struct.unpack('<I',d[0:4])[0]
    name=d[13:45].decode('ascii')
    body=d[176:]
    canid=struct.unpack('<I',body[0:4])[0]
    period=struct.unpack('<I',body[4:8])[0]
    baud=struct.unpack('<I',body[8:12])[0]
    f16=struct.unpack('<H',body[12:14])[0]
    f32=struct.unpack('<I',body[14:18])[0]
    f1820=struct.unpack('<H',body[18:20])[0]
    f2022=struct.unpack('<H',body[20:22])[0]
    out.append(f"=== {f}  idx={idx}  {names.get(name,name)} ===")
    out.append(f"  CAN_ID={can_id_str(canid)}  period={period}ms  baud={baud}")
    out.append(f"  hdr[12:14]=0x{f16:04X} [14:18]=0x{f32:08X} [18:20]=0x{f1820:04X} [20:22]=0x{f2022:04X}")
    # scan signals: find all float64 factors that are "nice"
    sigs=[]
    for i in range(22, len(body)-8):
        v=dbl(body[i:i+8])
        nice = (v==0.1 or v==0.2 or v==0.5 or v==1.0 or v==0.01 or v==0.02 or v==0.05 or v==10.0 or v==100.0 or v==1000.0 or v==10000.0 or v==100000.0 or v==1000000.0 or v==0.0625 or v==0.125 or v==0.25 or v==2.0)
        if nice:
            ln=struct.unpack('<H',body[i-2:i])[0]
            sb=struct.unpack('<H',body[i-4:i-2])[0]
            sy=struct.unpack('<H',body[i-6:i-4])[0]
            iid=struct.unpack('<I',body[i-10:i-6])[0]
            sigs.append((i, v, iid, sy, sb, ln))
    out.append(f"  signals({len(sigs)}):")
    for off,v,iid,sy,sb,ln in sigs:
        out.append(f"    id={iid:#x} start_byte={sy} start_bit={sb} len={ln} factor={v!r}  (@body+{off:#x})")
    out.append('')

open('_dbc_final.txt','w',encoding='utf-8').write('\n'.join(out))
print('wrote _dbc_final.txt')
