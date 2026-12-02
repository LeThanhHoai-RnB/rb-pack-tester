import struct

P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\stm32.bin"
data = open(P, "rb").read()

# String file offsets (with header)
str_off = {
    "TxIDerror: %04X": 0x15374,
    "LENerror: %02X":  0x15388,
    "CRCerror: %04X":  0x1539c,
    "dbcC1()":         0x153b0,
    "@../Core/Src/crc.c": 0x15603,
}

# candidate bases
bases = {
    "B_08008000_hdr16": 0x08008000 - 0x10,  # flash = file + 0x08008000 - 0x10
    "B_08008000_hdr0":  0x08008000,         # flash = file(no hdr) + 0x08008000
    "B_08000000_hdr0":  0x08000000,
    "B_08000000_hdr16": 0x08000000 - 0x10,
}

for name, addr in str_off.items():
    for bname, base in bases.items():
        fa = addr + base
        pat = struct.pack("<I", fa)
        idx = data.find(pat)
        if idx >= 0:
            print(f"{name}: base={bname} flash={hex(fa)} -> literal pool found at file {hex(idx)}")

# Also just search for these byte patterns globally (raw)
print("\n--- raw byte pattern search in full file ---")
patterns = {
    "64 d3 01 08": bytes([0x64,0xd3,0x01,0x08]),
    "78 d3 01 08": bytes([0x78,0xd3,0x01,0x08]),
    "8c d3 01 08": bytes([0x8c,0xd3,0x01,0x08]),
    "a0 d3 01 08": bytes([0xa0,0xd3,0x01,0x08]),
    "74 53 01 08": bytes([0x74,0x53,0x01,0x08]),
    "64 53 01 08": bytes([0x64,0x53,0x01,0x08]),
    "8c 53 01 08": bytes([0x8c,0x53,0x01,0x08]),
    "cd d9 01 08": bytes([0xcd,0xd9,0x01,0x08]),  # reset vector (known)
}
for n, p in patterns.items():
    idxs = []
    s = 0
    while True:
        i = data.find(p, s)
        if i < 0: break
        idxs.append(i); s = i+1
    print(f"{n}: {[hex(i) for i in idxs]}")
