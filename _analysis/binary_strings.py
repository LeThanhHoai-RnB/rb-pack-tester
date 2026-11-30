import sys, os, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"
p = os.path.join(base, "bin\\battery_detect")
data = open(p, "rb").read()
print("binary len", len(data))

# Extract GBK strings: sequences of bytes that decode as GBK CJK
# Find runs of CJK-ish bytes
def extract_gbk_strings(data, minlen=2):
    # Try to find printable GBK CJK sequences: high bytes 0x81-0xFE
    results = []
    i = 0
    n = len(data)
    cur = bytearray()
    while i < n:
        b = data[i]
        if b >= 0x81:
            if i+1 < n and 0x40 <= data[i+1] <= 0xFE:
                # GBK double byte
                cur += data[i:i+2]
                i += 2
                continue
        # printable ascii
        if 0x20 <= b < 0x7f:
            cur.append(b)
            i += 1
            continue
        # boundary
        if len(cur) >= 4:
            try:
                s = cur.decode('gbk')
                if re.search(r'[\u4e00-\u9fff]', s):
                    results.append(s)
            except Exception:
                pass
        cur = bytearray()
        i += 1
    return results

strs = extract_gbk_strings(data)
print("num CJK strings:", len(strs))

# search keywords
kws = ["告警", "步骤", "流程", "状态", "故障", "DCDC", "DCAC", "保护", "超温", "过压", "欠压", "过流"]
for kw in kws:
    matches = [s for s in strs if kw in s]
    print(f"\n### {kw} : {len(matches)} matches")
    for m in matches[:60]:
        print("   ", m)
