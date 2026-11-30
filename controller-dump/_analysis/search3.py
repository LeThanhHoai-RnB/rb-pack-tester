import os, re, sys, io

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")

OUT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump\_analysis"
files = ["battery_detect", "libcmlcom.so", "stm32.bin"]

def load(name, kind):
    p = os.path.join(OUT, name + "." + kind + ".txt")
    with open(p, "r", encoding="utf-8") as f:
        return f.read().splitlines()

data = {name: load(name, "ascii") + load(name, "utf8") for name in files}

RESULT = []

def search(patterns, label, limit=120, names=files):
    buf = []
    buf.append("=" * 70)
    buf.append("SEARCH: " + label)
    buf.append("patterns: " + repr(patterns))
    buf.append("=" * 70)
    total = 0
    for name in names:
        hits = []
        for s in data[name]:
            for pat in patterns:
                if pat in s:
                    hits.append(s); break
        seen = set(); uniq = []
        for s in hits:
            if s not in seen:
                seen.add(s); uniq.append(s)
        if uniq:
            buf.append(f"\n--- {name} ({len(uniq)} hits) ---")
            for s in uniq[:limit]:
                buf.append("   " + s[:200])
            total += len(uniq)
    if total == 0:
        buf.append("   (no hits)")
    buf.append("")
    RESULT.append("\n".join(buf))

search(["EPO", "E-STOP", "ESTOP", "Emergency", "emergency", "急停", "Estop", "EStop", "Epo"], "EPO / E-STOP / emergency")
search(["Disconnect", "Discharge", "Charge", "Complete", "ErrRestart", "Idle", "Running", "Ready"], "state machine states")
search(["Relay", "relay", "Dry", "drycontact", "DryContact", "050B"], "Relay / Drycontact / 0x050B")
search(["M2587", "M107", "M347", "M1402", "M114", "BG M", "TCP M", "4.60", "V10431", "10431", "M258", "DP241"], "versions")
search(["工步", "超时", "启动", "离线", "母线", "断电", "通信故障", "掉电", "电流", "电压", "温度", "急停", "继电器", "干接点"], "Chinese terms")
search(["alarm", "Alarm", "ALARM", "bit", "Bit", "0033", "BusStart", "busStart", "bus_voltage", "BusVoltage"], "alarm / bit / 0033 / bus")
search(["admi_", "Admi", "ADMI", "AdmiAlarm", "alarm_", "Alarm_"], "admi / alarm identifiers")

with open(os.path.join(OUT, "search_results.txt"), "w", encoding="utf-8") as f:
    f.write("\n".join(RESULT))
print("\n".join(RESULT))
