import subprocess, sys

OBJDUMP = r"D:\Tools\arm-gnu\bin\arm-none-eabi-objdump.exe"
CODE = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\stm32_code.bin"
OUT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\tail_disasm2.txt"

cmd = [OBJDUMP, "-D", "-b", "binary", "-m", "arm",
       "--disassembler-options=force-thumb",
       "--start-address=0x15000", "--stop-address=0x15f60", CODE]
p = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
data = p.stdout
# objdump outputs ascii; decode latin-1 to be safe
txt = data.decode("latin-1")
open(OUT, "w", encoding="utf-8").write(txt)
print("wrote", OUT, "bytes", len(data))

# quick sanity: show first lines
for ln in txt.splitlines()[:12]:
    print(ln)
