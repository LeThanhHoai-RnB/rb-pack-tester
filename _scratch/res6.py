import sys, re, json
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
b = open(r"D:\HAOSEN\HSBT\HSBT\BAT.Common.dll", "rb").read()
n = "CommonLib_EmunDescription".encode("utf-16-le")
offs = []
i = 0
while True:
    i = b.find(n, i)
    if i < 0: break
    offs.append(i); i += 1

def clean(seg):
    out = []
    for c in seg:
        o = ord(c)
        if o < 0x20: continue
        if o < 0x4E00 and (o & 0xFF) <= 0x01: continue
        out.append(c)
    return ''.join(out).strip()

pairs = {}
order = []
for k, st in enumerate(offs):
    seg = b[st:st + 140].decode("utf-16-le", errors="replace")
    m = re.match(r"(CommonLib_EmunDescription_[0-9A-Za-z_]+)", seg)
    if not m: continue
    key = m.group(1)
    nxt = offs[k + 1] if k + 1 < len(offs) else st + 160
    val = clean(b[st + len(key) * 2: nxt].decode("utf-16-le", errors="replace"))
    if key not in pairs or (not pairs[key] and val):
        pairs[key] = val
    order.append(key)

json.dump(pairs, open(r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_scratch\res_pairs.json", "w", encoding="utf-8"), ensure_ascii=False, indent=1)
for pref in ("D", "A", "M"):
    ks = [x for x in pairs if re.fullmatch(r"CommonLib_EmunDescription_%s\d{4}" % pref, x)]
    ks.sort()
    print(f"=== {pref}: {len(ks)} keys")
    for x in ks:
        print(f"   {x[-4:]} = {pairs[x]}")
