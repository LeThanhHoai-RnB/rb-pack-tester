import subprocess, re

OBJDUMP = r"D:\Tools\arm-gnu\bin\arm-none-eabi-objdump.exe"
CODE = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\stm32_code.bin"
OUT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\full_disasm.txt"

cmd = [OBJDUMP, "-D", "-b", "binary", "-m", "arm",
       "--disassembler-options=force-thumb", CODE]
p = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
txt = p.stdout.decode("latin-1")
open(OUT, "w", encoding="utf-8").write(txt)
print("wrote", OUT, "lines", len(txt.splitlines()))

# string addresses (flash) -> low/high 16-bit for movw/movt
targets = {
    "TxIDerror": 0x0801d364,
    "LENerror":  0x0801d378,
    "CRCerror":  0x0801d38c,
    "dbcC1":     0x0801d3a0,
    "crc.c":     0x0801d5f3,
}
for name, a in targets.items():
    lo = a & 0xffff
    hi = (a >> 16) & 0xffff
    print(f"{name}: addr={hex(a)} lo={hex(lo)} hi={hex(hi)}")

# search disassembly for movw/movt immediates and literal refs
lines = txt.splitlines()
addr_re = re.compile(r"^\s*([0-9a-f]+):")
for i, ln in enumerate(lines):
    # movw/movt with our hi or lo
    for name, a in targets.items():
        lo = a & 0xffff
        hi = (a >> 16) & 0xffff
        if re.search(rf"movw.*#0x{lo:x}\b", ln) or re.search(rf"movw.*#{lo}\b", ln):
            print(f"[movw lo {name}] line {i}: {ln.strip()}")
        if re.search(rf"movt.*#0x{hi:x}\b", ln) or re.search(rf"movt.*#{hi}\b", ln):
            print(f"[movt hi {name}] line {i}: {ln.strip()}")
    # literal pool: "word 0x..." or ldr target
    for name, a in targets.items():
        if f"0x{a:x}" in ln:
            print(f"[literal {name}] line {i}: {ln.strip()}")
