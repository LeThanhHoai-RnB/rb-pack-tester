import re
P = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\tail_disasm2.txt"
txt = open(P, "r", encoding="utf-8").read()
lines = txt.splitlines()

# 1. references to string addresses
for addr in ["801d364", "801d378", "801d38c", "801d3a0", "801d3ac", "801d3b8",
             "801d3c4", "801d3d4", "801d3e4", "801d5f3", "801d9cc", "801da1d",
             "801d100", "801d300"]:
    hits = [i for i, ln in enumerate(lines) if addr in ln]
    if hits:
        print(f"== {addr}: {len(hits)} hits, first line idx {hits[0]}")

# 2. eor instructions
print("\n--- eor lines ---")
for i, ln in enumerate(lines):
    if re.search(r"\beor", ln):
        print(f"{i}: {ln}")
