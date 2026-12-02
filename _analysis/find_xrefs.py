import struct

P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\stm32.bin"
data = open(P, "rb").read()

# strip 16-byte header -> flash base 0x08008000
HDR = 0x10
BASE = 0x08008000
code = data[HDR:]
print("code len", len(code), hex(len(code)))

def flash_to_off(addr):
    return addr - BASE  # offset in 'code'

# key string addresses (flash)
strs = {
    "TxIDerror: %04X": 0x0801D364,
    "LENerror: %02X":  0x0801D378,
    "CRCerror: %04X":  0x0801D38C,
    "dbcC1()":         0x0801D3A0,
    "dbcC2()":         0x0801D3AC,
    "dbcC3()":         0x0801D3B8,
    "Setsenddbc1()":   0x0801D3C4,
    "Setsenddbc2()":   0x0801D3D4,
    "Setsenddbc3()":   0x0801D3E4,
    "@../Core/Src/crc.c": 0x0801D5F3,
}

for name, addr in strs.items():
    pat = struct.pack("<I", addr)
    offs = []
    start = 0
    while True:
        i = code.find(pat, start)
        if i < 0:
            break
        offs.append(i)
        start = i + 1
    print(f"{name} @ {hex(addr)} -> literal pool refs (code offsets): {[hex(o) for o in offs]}")

# Also search for the string addresses directly in full file (to confirm)
print("\n--- verify string addresses via file offsets ---")
for name in ["TxIDerror: %04X", "LENerror: %02X", "CRCerror: %04X", "dbcC1()"]:
    b = name.encode()
    fo = data.find(b)
    fa = fo - HDR + BASE
    print(f"{name}: file {hex(fo)} -> flash {hex(fa)}")
