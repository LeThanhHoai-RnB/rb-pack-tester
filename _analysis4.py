# -*- coding: utf-8 -*-
import collections, datetime, sys
BASE = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log'
def read(p):
    with open(p,'rb') as f: b=f.read()
    return b.decode('utf-8',errors='replace').replace('\x00','')
def chan_of(m):
    m=int(m)
    return m-65792 if 65793<=m<=65796 else None
def parse_dt(s):
    s=s.strip()
    if not s or s.startswith('-'): return None
    try: return datetime.datetime.strptime(s,'%Y-%m-%d %H:%M:%S')
    except: return None

recs=[]
for l in read(BASE+r'\history_alarm_status.txt').split('\n'):
    s=l.strip()
    if not s or s.startswith('[') or '/' not in s: continue
    p=s.split('/')
    if len(p)>=7:
        recs.append(dict(idx=int(p[0]),mod=int(p[1]),sc=int(p[2]),start=p[4].strip(),end=p[5].strip()))
for r in recs:
    r['chan']=chan_of(r['mod']); r['i']=r['sc']&0xFFFF
    r['dt']=parse_dt(r['start']); r['active']=r['end'].strip().startswith('-')

# classify dimension
def dim(i):
    if i in (0,1): return 'COMM'
    if i in (2,3,4,5,6,7,8,9,10,11,12,14,16,17): return 'SYS'
    if i in (20,21,22,23,35): return 'MOD'
    return 'OTHER'
NAMES={0:'通讯正常',1:'通讯失败',2:'待机',3:'恒压',4:'恒流',5:'恒功率',6:'恒阻',7:'搁置',8:'恒流恒压',11:'DCIR测试',17:'告警',21:'模块恒压',23:'模块恒功率'}

for ch in [1,2,3,4]:
    rs=[r for r in recs if r['chan']==ch]
    comm=[r for r in rs if r['i'] in (0,1)]
    syss=[r for r in rs if r['i'] in (2,3,4,7,17)]
    # comm sequence
    comm.sort(key=lambda r:(r['dt'] or datetime.datetime(2000,1,1), r['idx']))
    cseq=[]
    for r in comm:
        nm = NAMES[r['i']]
        if not cseq or cseq[-1]!=nm: cseq.append(nm)
    fail_cnt=sum(1 for r in comm if r['i']==1)
    ok_cnt=sum(1 for r in comm if r['i']==0)
    # comm drops = ok->fail transitions
    drops=sum(1 for i in range(len(cseq)-1) if cseq[i]=='通讯正常' and cseq[i+1]=='通讯失败')
    # system operational sequence (only 2,3,4,7,17)
    syss.sort(key=lambda r:(r['dt'] or datetime.datetime(2000,1,1), r['idx']))
    sseq=[]
    for r in syss:
        nm=NAMES[r['i']]
        if not sseq or sseq[-1]!=nm: sseq.append(nm)
    print(f"Kênh {ch}:")
    print(f"   COMM: 通讯正常×{ok_cnt}, 通讯失败×{fail_cnt}, số lần rớt liên lạc (OK->FAIL)={drops}")
    print(f"   COMM chuỗi rút gọn: {' -> '.join(cseq)}")
    # count alarm entries
    al=sum(1 for r in syss if r['i']==17)
    print(f"   SYS: số lần 告警={al}")
    print(f"   SYS chuỗi rút gọn: {' -> '.join(sseq)}")
    print()

# comm failure durations (reliable, TIMED)
print("=== 通讯失败 duration (TIMED) ===")
for ch in [1,2,3,4]:
    rs=[r for r in recs if r['chan']==ch and r['i']==1 and not r['active'] and r['dt']]
    ds=[]
    for r in rs:
        e=parse_dt(r['end'])
        if e and e>=r['dt']:
            # ignore cross-epoch (duration > 30 days)
            dd=(e-r['dt']).total_seconds()
            if dd < 30*86400: ds.append(dd)
    if ds:
        tot=sum(ds); print(f"  K{ch}: n={len(ds)} avg={tot/len(ds)/60:.1f} min, max={max(ds)/3600:.1f}h, min={min(ds)/60:.1f} min")
