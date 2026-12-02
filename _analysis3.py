# -*- coding: utf-8 -*-
import collections, datetime, sys

BASE = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log'

def read(p):
    with open(p,'rb') as f: b=f.read()
    return b.decode('utf-8', errors='replace').replace('\x00','')

DCDC_STATE = {0:'通讯正常',1:'通讯失败',2:'系统-待机',3:'系统-恒压模式',4:'系统-恒流模式',
5:'系统-恒功率模式',6:'系统-恒阻放电',7:'系统-搁置',8:'系统-恒流恒压模式',9:'系统-脉冲',
10:'系统-斜坡',11:'系统-直流内阻测试',12:'系统-工况模拟',13:'系统-预留',14:'系统-恒功率恒压模式',
15:'系统-预留',16:'系统-自定义',17:'系统-告警',18:'系统-本地模式',19:'系统-远程模式',
20:'模块-待机',21:'模块-恒压模式',22:'模块-恒流模式',23:'模块-恒功率模式',24:'模块-预留',35:'模块-告警',36:'模块-本地模式',37:'模块-远程模式'}
DCDC_STEP = {0:'电压上限',1:'电压下限',2:'电流上限',3:'电流下限',4:'功率上限',5:'功率下限',
6:'电池电压',7:'充电电压',8:'电池电流',9:'BUS电压',10:'BUS软启电压',11:'BUS电流',
15:'开关机设置',16:'工作模式',17:'设定值',18:'故障清除',19:'限幅值',20:'并机关系',23:'型号编码',
28:'时间',29:'电压零点校正',30:'输出干接点',31:'工作方式',32:'高精度霍尔比率',33:'母线启动电压',
38:'清除容量',65:'保护板动作',66:'极性设置',68:'AC等级切换',69:'启动周期',70:'启动时间',71:'异口模式',
74:'数据上送周期'}

def chan_of(m):
    m=int(m)
    if 65793<=m<=65796: return m-65792
    return None
def parse_dt(s):
    s=s.strip()
    if not s or s.startswith('-'): return None
    try: return datetime.datetime.strptime(s,'%Y-%m-%d %H:%M:%S')
    except: return None
def td(t): 
    if t is None: return 'n/a'
    s=int(t.total_seconds()); 
    return f"{s//86400}d{(s%86400)//3600:02d}h{(s%3600)//60:02d}m{s%60:02d}s"

alarm_txt = read(BASE + r'\history_alarm_status.txt')
recs=[]
for l in alarm_txt.split('\n'):
    s=l.strip()
    if not s or s.startswith('[') or '/' not in s: continue
    p=s.split('/')
    if len(p)>=7:
        recs.append(dict(idx=int(p[0]),mod=int(p[1]),sc=int(p[2]),start=p[4].strip(),end=p[5].strip(),flag=p[6].strip()))
for r in recs:
    r['chan']=chan_of(r['mod']); r['st']=DCDC_STATE.get(r['sc']&0xFFFF,f"x{r['sc']&0xFFFF}")
    r['dt']=parse_dt(r['start']); r['dte']=parse_dt(r['end'])
    r['active']=r['end'].strip().startswith('-')

# ===== corrected duration: TIMED records only =====
print("=== Duration (TIMED records only, end-start) per channel per status ===")
for ch in [1,2,3,4]:
    rs=[r for r in recs if r['chan']==ch]
    dd=collections.defaultdict(list)
    for r in rs:
        if not r['active'] and r['dt'] and r['dte'] and r['dte']>=r['dt']:
            dd[r['st']].append((r['dte']-r['dt']).total_seconds())
    print(f"\nKênh {ch}:")
    for st in ['通讯正常','通讯失败','系统-待机','系统-恒压模式','系统-恒流模式','系统-搁置','系统-告警']:
        v=dd.get(st)
        if not v: continue
        tot=sum(v); mx=max(v); mn=min(v)
        print(f"  {st:<12} n={len(v):3d}  total={td(datetime.timedelta(seconds=tot)):>16s}  avg={td(datetime.timedelta(seconds=tot/len(v))):>12s}  min={td(datetime.timedelta(seconds=mn)):>10s}  max={td(datetime.timedelta(seconds=mx)):>10s}")

# ===== operate_step year distribution =====
op_txt = read(BASE + r'\operate_step.txt')
ops=[]
for l in op_txt.split('\n'):
    s=l.strip()
    if not s or s.startswith('[') or '/' not in s: continue
    if 'OperateTime' in s or 'index' in s: continue
    p=s.split('/')
    if len(p)>=7:
        try: ops.append(dict(idx=int(p[0]),t=parse_dt(p[1].strip()),typ=int(p[2].strip()),name=p[3].strip(),mod=int(p[4].strip()),raw=p[5].strip(),modv=p[6].strip()))
        except: pass
print("\n=== operate_step year distribution ===")
yr=collections.Counter(o['t'].year if o['t'] else '?' for o in ops)
for k,v in sorted(yr.items(), key=str): print(f"  {k}: {v}")

# ===== power-on (开关机) transitions per channel =====
print("\n=== 开关机设置(15) transitions (raw -> mod), per channel ===")
pwr=[o for o in ops if o['typ']==15]
print("value meaning: 0000000000=关机(0), 0000001000=开机(1)  [scale x1000]")
pc=collections.Counter((o['raw'],o['modv']) for o in pwr)
for (a,b),n in pc.most_common(): print(f"  {a} -> {b}: {n}")
print("power-ON events (raw=0 -> mod=1000):")
on=[o for o in pwr if o['raw'].strip()=='0000000000' and o['modv'].strip()=='0000001000']
for o in on: print(f"   {o['t']}  module={o['mod']}  ch={chan_of(o['mod'])}")
print("power-OFF events (raw=1000 -> mod=0):")
off=[o for o in pwr if o['raw'].strip()=='0000001000' and o['modv'].strip()=='0000000000']
for o in off: print(f"   {o['t']}  module={o['mod']}  ch={chan_of(o['mod'])}")

# ===== work mode transitions =====
print("\n=== 工作模式(16) transitions ===")
wm=collections.Counter((o['raw'],o['modv']) for o in ops if o['typ']==16)
for (a,b),n in wm.most_common(): print(f"  {a} -> {b}: {n}")

# ===== alarm real-time with full nearby operate context =====
print("\n=== 告警 (real-time) with nearby operate context (window ±5min, any type) ===")
alarm_real=sorted([r for r in recs if r['chan'] and r['st']=='系统-告警' and r['dt'] and r['dt'].year>=2025], key=lambda r:r['dt'])
for r in alarm_real:
    t=r['dt']; ch=r['chan']
    near=[o for o in ops if o['t'] and abs((o['t']-t).total_seconds())<=300]
    near.sort(key=lambda o:(o['t']-t).total_seconds())
    print(f"\n告警 K{ch} @ {t}  (idx={r['idx']}, end={r['end']})")
    if not near:
        print("   (không có thao tác nào trong ±5 phút)")
    for o in near:
        d=(o['t']-t).total_seconds()
        print(f"   {d:+7.0f}s  type={o['typ']}({o['name']})  module={o['mod']} ch={chan_of(o['mod'])}  raw={o['raw']} -> {o['modv']}")

# ===== full timeline 2026 real records per channel =====
print("\n=== Timeline thực 2026 (các bản ghi trạng thái kênh, mốc giờ thực) ===")
real=[r for r in recs if r['chan'] and r['dt'] and r['dt'].year>=2025]
real.sort(key=lambda r:r['dt'])
for r in real:
    print(f"  {r['dt']}  K{r['chan']}  {r['st']:<10}  {'ACTIVE' if r['active'] else r['end']}")
