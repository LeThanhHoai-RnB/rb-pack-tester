import os, struct

P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\stm32.bin"
data = open(P, "rb").read()
print("size =", len(data), "hex =", hex(len(data)))

keys = [
    b"TxIDerror: %04X",
    b"LENerror: %02X",
    b"CRCerror: %04X",
    b"dbcC1()",
    b"dbcC2()",
    b"dbcC3()",
    b"Setsenddbc1()",
    b"Setsenddbc2()",
    b"Setsenddbc3()",
    b"@../Core/Src/crc.c",
    b"../Core/Src/can2spi.c",
    b"../Core/Src/fdcan.c",
    b"../Core/Src/main.c",
]
for k in keys:
    offs = []
    start = 0
    while True:
        i = data.find(k, start)
        if i < 0:
            break
        offs.append(i)
        start = i + 1
    print(f"{k!r}: offsets={[hex(o) for o in offs]}")

# Dump first 64 bytes as words to inspect vector table candidates
print("\n--- first 64 bytes ---")
for i in range(0, 64, 16):
    chunk = data[i:i+16]
    print(hex(i), chunk.hex(' '))

# Try interpreting offsets 0x00, 0x10, 0x20, 0x40 as vector tables
for base in [0x00, 0x10, 0x20, 0x40, 0x80, 0x100]:
    words = struct.unpack_from("<8I", data, base)
    print(f"\nbase {hex(base)}: " + " ".join(hex(w) for w in words))
