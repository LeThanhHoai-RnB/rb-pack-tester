import os, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

def extract_gbk(data, minlen=4):
    # Decode whole regions greedily: find GBK CJK runs
    out = []
    i = 0
    n = len(data)
    cur = bytearray()
    while i < n:
        b = data[i]
        if 0x20 <= b <= 0x7E:
            cur.append(b); i += 1; continue
        if b >= 0x81:  # possible GBK lead byte
            if i+1 < n:
                b2 = data[i+1]
                # valid GBK trail: 0x40-0xFE except 0x7F
                if (0x40 <= b2 <= 0x7E) or (0x80 <= b2 <= 0xFE):
                    try:
                        ch = bytes([b,b2]).decode("gbk")
                        cur.extend(bytes([b,b2])); i += 2; continue
                    except Exception:
                        pass
            # invalid: flush
            if len(cur) >= minlen:
                out.append(cur.decode("gbk", errors="replace"))
            cur = bytearray(); i += 1; continue
        else:
            if len(cur) >= minlen:
                out.append(cur.decode("gbk", errors="replace"))
            cur = bytearray(); i += 1
    if len(cur) >= minlen:
        out.append(cur.decode("gbk", errors="replace"))
    return out

for name in ["battery_detect", "libcmlcom.so"]:
    with open(os.path.join(DIR, name), "rb") as f:
        data = f.read()
    strs = extract_gbk(data, 4)
    # keep only those containing CJK
    cjk = [s for s in strs if any('\u4e00' <= c <= '\u9fff' for c in s)]
    with open(os.path.join(DIR, "_analysis", name + ".gbk.txt"), "w", encoding="utf-8") as f:
        f.write("\n".join(cjk))
    print(f"{name}: gbk strings with CJK = {len(cjk)}")
