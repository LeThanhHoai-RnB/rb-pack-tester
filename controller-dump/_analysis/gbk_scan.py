import os, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

# GBK-encoded Chinese terms to search raw bytes
terms_gbk = {
    "工步启动超时": "工步启动超时",
    "工步": "工步",
    "启动超时": "启动超时",
    "超时": "超时",
    "DBC离线": "DBC离线",
    "离线": "离线",
    "母线": "母线",
    "掉电": "掉电",
    "急停": "急停",
    "继电器": "继电器",
    "通信故障": "通信故障",
    "通讯故障": "通讯故障",
    "干接点": "干接点",
    "电池": "电池",
    "启动": "启动",
}

for name in ["battery_detect", "libcmlcom.so", "stm32.bin"]:
    with open(os.path.join(DIR, name), "rb") as f:
        data = f.read()
    print("=" * 60)
    print(f"{name}: GBK Chinese scan")
    for label, t in terms_gbk.items():
        gb = t.encode("gbk")
        n = data.count(gb)
        if n:
            idx = data.find(gb)
            print(f"  {label!r}: {n} hit(s), first @0x{idx:x}")
