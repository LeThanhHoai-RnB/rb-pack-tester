import os, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")

DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"
files = ["ac_set.ini", "operate_step.txt", "history_alarm_status.txt",
         "interface_CAN.txt", "interface_485.txt", "net.log", "DbcMap.xls"]

def detect(path):
    with open(path, "rb") as f:
        raw = f.read()
    info = {"size": len(raw), "enc": None, "bom": None}
    if raw.startswith(b"\xef\xbb\xbf"): info["bom"] = "UTF-8 BOM"
    # try utf-8
    try:
        raw.decode("utf-8"); info["utf8"] = True
    except Exception:
        info["utf8"] = False
    # try gbk
    try:
        raw.decode("gbk"); info["gbk"] = True
    except Exception:
        info["gbk"] = False
    # count CJK-ish high bytes
    info["nonascii"] = sum(1 for b in raw if b >= 0x80)
    return info

for f in files:
    print(f, detect(os.path.join(DIR, f)))
    print()

# read ac_set.ini as gbk
with open(os.path.join(DIR, "ac_set.ini"), "rb") as f:
    raw = f.read()
print("=" * 60)
print("ac_set.ini (GBK decode):")
print("=" * 60)
print(raw.decode("gbk", errors="replace"))
