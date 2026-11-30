import os, sys, io, struct
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")

DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"
with open(os.path.join(DIR, "stm32.bin"), "rb") as f:
    data = f.read()

print("=== Header (first 32 bytes) ===")
for i in range(0, 32, 16):
    chunk = data[i:i+16]
    print(hex(i), chunk.hex(" "), "|", "".join(chr(b) if 32<=b<=126 else "." for b in chunk))

print("\n=== Vector table at 0x10 (first 64 words) ===")
names = ["SP", "Reset", "NMI", "HardFault", "MemManage", "BusFault", "UsageFault",
         "res7","res8","res9","res10","SVCall","DebugMon","res13","PendSV","SysTick",
         "IRQ0..","IRQ1..","IRQ2..","IRQ3.."]
for i in range(64):
    off = 0x10 + i*4
    w = struct.unpack_from("<I", data, off)[0]
    print(f"  [{i:2d}] @0x{off:06x} = 0x{w:08x}")

print("\n=== String region around 0x15000-0x15f70 (ascii printable runs) ===")
import re
region = data[0x15000:0x15f70]
for m in re.finditer(rb"[ -~]{4,}", region):
    s = m.group().decode("latin1")
    print(f"  0x{0x15000+m.start():06x}: {s}")
