import struct
# compute doubles seen in dbc files
for h in ['9A9999999999B93F','000000000000F03F','000000000000E03F','11FCA9F1D24D62503F','017B14AE47E17A843F','0000000000000000']:
    b = bytes.fromhex(h)
    print(h, '->', struct.unpack('<d', b)[0])

print('---- CAN ID checks ----')
# 29-bit ids stored LE uint32
for h in ['DD02111A','70A98384','8BAE8484','1E4E134A']:
    v = int.from_bytes(bytes.fromhex(h),'little')
    print(h, '=', hex(v), '=', v, '29bit prio', hex(v>>26), 'PF', hex((v>>16)&0xFF), 'PS', hex((v>>8)&0xFF), 'SA', hex(v&0xFF))
