import re

P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\tail_disasm.txt"
txt = open(P, "r", encoding="utf-8", errors="replace").read()
print("len", len(txt))

# find references to key string flash addresses (as immediate or literal)
for addr in ["0x801d364", "0x801d378", "0x801d38c", "0x801d3a0", "0x801d5f3", "0x801d9cc", "0x801da1d"]:
    idxs = [m.start() for m in re.finditer(re.escape(addr), txt)]
    print(f"{addr}: {len(idxs)} refs")

# find xor/shift patterns (crc candidates)
# print lines containing eor (exclusive or) 
lines = txt.splitlines()
print("\n--- lines with 'eor' ---")
for i, ln in enumerate(lines):
    if "eor" in ln.lower():
        print(f"{i}: {ln}")
