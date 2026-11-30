import os, re, sys

DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"
OUT = os.path.join(DIR, "_analysis")
os.makedirs(OUT, exist_ok=True)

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
    # find runs of valid utf8 chars, prefer CJK
    out = []
    i = 0
    n = len(data)
    cur = bytearray()
    while i < n:
        b = data[i]
        # ascii printable or CJK utf8
        if 0x20 <= b <= 0x7E:
            cur.append(b); i += 1; continue
        # try decode a utf8 sequence
        if b >= 0xC0:
            ln = None
            if 0xC0 <= b <= 0xDF: ln = 2
            elif 0xE0 <= b <= 0xEF: ln = 3
            elif 0xF0 <= b <= 0xF7: ln = 4
            else:
                ln = None
            if ln and i + ln <= n:
                try:
                    ch = data[i:i+ln].decode("utf-8")
                    cur.extend(data[i:i+ln]); i += ln; continue
                except Exception:
                    pass
            # invalid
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

for name in ["battery_detect", "libcmlcom.so", "stm32.bin"]:
    p = os.path.join(DIR, name)
    with open(p, "rb") as f:
        data = f.read()
    ascii_strs = extract_ascii(data, 5)
    utf8_strs = extract_utf8(data, 4)
    # save
    with open(os.path.join(OUT, name + ".ascii.txt"), "w", encoding="utf-8") as f:
        f.write("\n".join(ascii_strs))
    with open(os.path.join(OUT, name + ".utf8.txt"), "w", encoding="utf-8") as f:
        f.write("\n".join(utf8_strs))
    print(f"{name}: ascii_strings={len(ascii_strs)}, utf8_strings={len(utf8_strs)}")
