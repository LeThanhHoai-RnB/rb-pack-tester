import os, re, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")

ROOT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP"
SCRATCH = os.path.join(ROOT, "scratchpad-re-protocol")
os.makedirs(SCRATCH, exist_ok=True)

def extract_ascii(data, minlen=5):
    out = []
    cur = bytearray()
    for b in data:
        if 32 <= b <= 126:
            cur.append(b)
        else:
            if len(cur) >= minlen:
                out.append(cur.decode("ascii", "ignore"))
            cur = bytearray()
    if len(cur) >= minlen:
        out.append(cur.decode("ascii", "ignore"))
    return out

def extract_utf8(data, minlen=4):
    out = []
    i = 0
    n = len(data)
    cur = bytearray()
    while i < n:
        b = data[i]
        if 0x20 <= b <= 0x7E:
            cur.append(b); i += 1; continue
        if b >= 0xC0:
            ln = None
            if 0xC0 <= b <= 0xDF: ln = 2
            elif 0xE0 <= b <= 0xEF: ln = 3
            elif 0xF0 <= b <= 0xF7: ln = 4
            else: ln = None
            if ln and i + ln <= n:
                try:
                    ch = data[i:i+ln].decode("utf-8")
                    cur.extend(data[i:i+ln]); i += ln; continue
                except Exception:
                    pass
            if len(cur) >= minlen:
                out.append(cur.decode("utf-8", "replace"))
            cur = bytearray(); i += 1; continue
        else:
            if len(cur) >= minlen:
                out.append(cur.decode("utf-8", "replace"))
            cur = bytearray(); i += 1
    if len(cur) >= minlen:
        out.append(cur.decode("utf-8", "replace"))
    return out

p = os.path.join(ROOT, "controller-full", "lib", "libnet.so")
with open(p, "rb") as f:
    data = f.read()
ascii_strs = extract_ascii(data, 5)
utf8_strs = extract_utf8(data, 4)
with open(os.path.join(SCRATCH, "libnet.so.ascii.txt"), "w", encoding="utf-8") as f:
    f.write("\n".join(ascii_strs))
with open(os.path.join(SCRATCH, "libnet.so.utf8.txt"), "w", encoding="utf-8") as f:
    f.write("\n".join(utf8_strs))
print(f"libnet.so: ascii={len(ascii_strs)}, utf8={len(utf8_strs)}")
