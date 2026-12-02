# -*- coding: utf-8 -*-
import re, sys, collections, datetime

ALARM = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\history_alarm_status.txt'
OP = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log\operate_step.txt'

def read_utf8(p):
    with open(p, 'rb') as f:
        b = f.read()
    return b.decode('utf-8', errors='replace').replace('\x00','')

alarm_txt = read_utf8(ALARM)
op_txt = read_utf8(OP)

# ---------- parse alarm ----------
alarm_lines = [l for l in alarm_txt.split('\n')]
recs = []
inrec = False
for l in alarm_lines:
    s = l.strip()
    if s.startswith('[RECORD]'):
        inrec = True
        continue
    if inrec and s and '/' in s:
        parts = s.split('/')
        if len(parts) >= 7:
            recs.append(parts)

print("ALARM records parsed:", len(recs))

# module -> channel
def mod2chan(m):
    m = int(m)
    if 65793 <= m <= 65796:
        return m - 65792  # 1..4
    return None  # system/other

# distinct status codes
sc = collections.Counter(int(r[2]) for r in recs)
print("\n=== Distinct status_code values (dec, hex, lowbyte, count) ===")
for v,c in sorted(sc.items()):
    print(f"{v:>9d}  0x{v:06X}  lowbyte={v & 0xFF:3d}  type=0x{(v>>16):02X}  count={c}")

# distinct modules
mods = collections.Counter(int(r[1]) for r in recs)
print("\n=== Distinct module values ===")
for v,c in sorted(mods.items()):
    print(f"{v:>9d}  0x{v:06X}  count={c}")

# status low byte -> guess name
STATUS_NAME = {
    0:'通讯正常', 1:'通讯失败', 2:'待机', 3:'?3', 4:'?4', 5:'?5', 6:'?6', 7:'?7',
    8:'?8', 9:'?9', 10:'?10', 11:'?11', 12:'?12', 13:'?13', 14:'?14', 15:'告警',
    16:'?16', 17:'?17', 18:'?18', 19:'?19',
}
print("\n=== Low-byte distribution (all modules) ===")
lb = collections.Counter(int(r[2]) & 0xFF for r in recs)
for v,c in sorted(lb.items()):
    print(f"{v:3d} {STATUS_NAME.get(v,'?'):<10} count={c}")

print("\n=== flag distribution ===")
fl = collections.Counter(r[6].strip() for r in recs)
print(fl)

print("\n=== end_time markers ===")
def endmark(e):
    e=e.strip()
    if e=='-------------------': return 'ACTIVE'
    if e=='' or set(e)=={' '}: return 'BLANK'
    return 'TIMED'
em = collections.Counter(endmark(r[5]) for r in recs)
print(em)
