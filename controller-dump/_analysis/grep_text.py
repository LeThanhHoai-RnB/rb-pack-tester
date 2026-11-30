import os, sys, io, re
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")

DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

ENC = {
    "operate_step.txt": "utf-8",
    "history_alarm_status.txt": "utf-8",
    "interface_CAN.txt": "utf-8",
    "interface_485.txt": "utf-8",
    "net.log": "utf-8",
    "DbcMap.xls": "gbk",
    "ac_set.ini": "gbk",
    "communication.txt": "utf-8",
}

def read_text(name):
    with open(os.path.join(DIR, name), "rb") as f:
        raw = f.read()
    return raw.decode(ENC.get(name, "utf-8"), errors="replace")

PATTERNS = [
    ("E52 / 168 / bit51", ["E52", "168", "工步", "启动超时", "超时", "overtime", "timeout", "Timeout"]),
    ("DBC / BMS / offline", ["DBC", "dbc", "BMS", "bms", "离线", "offline", "Offline", "online", "Online", "在线"]),
    ("EPO / ESTOP / 急停", ["EPO", "E-STOP", "ESTOP", "EStop", "急停", "紧急", "Emergency"]),
    ("母线 / 启动电压 / 0033 / 500", ["母线", "启动电压", "启动", "0033", "500V", "500.0", "bus", "Bus", "BusStart", "busStart"]),
    ("relay / 继电器 / 干接点 / 050B", ["relay", "Relay", "继电器", "干接点", "050B", "Dry", "dry"]),
    ("掉电 / 断电 / 通信故障", ["掉电", "断电", "通信故障", "通讯故障", "power loss", "PowerLoss"]),
    ("state machine", ["Disconnect", "Charge", "Discharge", "Complete", "ErrRestart", "断开", "充电", "放电", "Idle", "ErrRestart", "Restart"]),
    ("version", ["M2587", "M107", "M347", "M1402", "M114", "4.60", "BG", "TCP", "V10431", "10431", "Version"]),
    ("BMSSTARTVOLTAGES / BMSENDVOLTAGES / gate", ["BMSSTARTVOLTAGES", "BMSENDVOLTAGES", "STARTVOLTAGE", "ENDVOLTAGE", "BMSSTART", "BMSEND"]),
]

def grep_file(name, patterns, max_per_pat=40):
    text = read_text(name)
    lines = text.splitlines()
    print("#" * 78)
    print(f"### FILE: {name}  (lines={len(lines)})")
    print("#" * 78)
    for label, pats in patterns:
        # compile case-sensitive by default
        hits = []
        for i, ln in enumerate(lines, 1):
            for p in pats:
                if p in ln:
                    hits.append((i, ln))
                    break
        if not hits:
            continue
        print(f"\n  --- [{label}] : {len(hits)} matching lines ---")
        for i, ln in hits[:max_per_pat]:
            ln = ln.strip()
            if len(ln) > 160:
                ln = ln[:160] + "..."
            print(f"    L{i}: {ln}")

for name in ["interface_CAN.txt", "interface_485.txt", "operate_step.txt",
             "history_alarm_status.txt", "net.log", "DbcMap.xls"]:
    grep_file(name, PATTERNS)
    print()
