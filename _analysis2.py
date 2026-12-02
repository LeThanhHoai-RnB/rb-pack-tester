# -*- coding: utf-8 -*-
import collections, datetime, re, sys

BASE = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log'

def read(p):
    with open(p,'rb') as f: b=f.read()
    return b.decode('utf-8', errors='replace').replace('\x00','')

# DCDC状态 table (index -> name)
DCDC_STATE = {
0:'通讯正常',1:'通讯失败',2:'系统-待机',3:'系统-恒压模式',4:'系统-恒流模式',
5:'系统-恒功率模式',6:'系统-恒阻放电',7:'系统-搁置',8:'系统-恒流恒压模式',9:'系统-脉冲',
10:'系统-斜坡',11:'系统-直流内阻测试',12:'系统-工况模拟',13:'系统-预留',14:'系统-恒功率恒压模式',
15:'系统-预留',16:'系统-自定义',17:'系统-告警',18:'系统-本地模式',19:'系统-远程模式',
20:'模块-待机',21:'模块-恒压模式',22:'模块-恒流模式',23:'模块-恒功率模式',24:'模块-预留',
25:'模块-预留',26:'模块-预留',27:'模块-预留',28:'模块-预留',29:'模块-预留',30:'模块-预留',
31:'模块-预留',32:'模块-预留',33:'模块-预留',34:'模块-预留',35:'模块-告警',36:'模块-本地模式',
37:'模块-远程模式'}

DCDC_STEP = {
0:'电压上限',1:'电压下限',2:'电流上限',3:'电流下限',4:'功率上限',5:'功率下限',
6:'电池电压',7:'充电电压',8:'电池电流',9:'BUS电压',10:'BUS软启电压',11:'BUS电流',
12:'A相电感电流',13:'B相电感电流',14:'C相电感电流',15:'开关机设置',16:'工作模式',17:'设定值',
18:'故障清除',19:'限幅值',20:'并机关系',21:'数据上送频率',22:'动态时间',23:'型号编码',
24:'设备电压上限',25:'设备电流上限',26:'设备电压下限',27:'自定义配置完成',28:'时间',
29:'电压零点校正',30:'输出干接点',31:'工作方式',32:'高精度霍尔比率',33:'母线启动电压',
34:'单体电压上限',35:'单体电压下限',36:'单体温度上限',37:'单体温度下限',38:'清除容量',
40:'斜坡下发完成',41:'运行时间1',42:'采样时间1',43:'工况模拟下发完成',44:'工况模拟总步数',
45:'电流零点校正',46:'电压微调增大',47:'电压微调减小',48:'电流微调增大',49:'电流微调减小',
50:'掉电续接设置完成',51:'分容点灯模式',52:'温度保护上限',53:'温度保护下限',54:'电压突变时间',
55:'电压突变幅值',56:'电压变化率',57:'电流变化率',58:'容量变化率',59:'充电容量增量保护值',
60:'充电容量增量电压变化',61:'放电容量增量保护值',62:'放电容量增量电压变化',63:'NTC型号选择',
64:'电池温度校准',65:'保护板动作',66:'极性设置',67:'电压突变幅值下限',68:'AC等级切换',
69:'启动周期',70:'启动时间',71:'异口模式',72:'串线判定值',73:'串线检测指令',74:'数据上送周期',
75:'限幅值使能',76:'电流限幅值上限',77:'电流限幅值下限',78:'电压限幅值上限',79:'电压限幅值下限',
80:'功率限幅值上限',81:'功率限幅值下限',82:'最大单体电压',83:'最小单体电压',84:'电池电压实际值',
85:'电池电流实际值',86:'母线电压实际值',87:'母线电流实际值',88:'待机电压实际值',89:'负端电流实际值',
90:'主从机电压判断'}

def chan_of(m):
    m=int(m)
    if 65793<=m<=65796: return m-65792
    return None

def state_of(sc):
    sc=int(sc)
    idx = sc & 0xFFFF
    typ = sc >> 16
    nm = DCDC_STATE.get(idx, f'未知({idx})')
    return typ, idx, nm

# ---------------- parse alarm ----------------
alarm_txt = read(BASE + r'\history_alarm_status.txt')
recs=[]
for l in alarm_txt.split('\n'):
    s=l.strip()
    if not s or s.startswith('['): continue
    if '/' not in s: continue
    p=s.split('/')
    if len(p)>=7:
        recs.append(dict(idx=int(p[0]), mod=int(p[1]), sc=int(p[2]), start=p[4].strip(), end=p[5].strip(), flag=p[6].strip()))

def parse_dt(s):
    s=s.strip()
    if s=='' or s.startswith('-'): return None
    try: return datetime.datetime.strptime(s, '%Y-%m-%d %H:%M:%S')
    except: return None

# cross-tab module x status
print("=== cross-tab: module (field A) x status index (decoded) ===")
ct = collections.defaultdict(collections.Counter)
for r in recs:
    typ, idx, nm = state_of(r['sc'])
    ch = chan_of(r['mod'])
    key = f"ch{ch}" if ch else f"sys(0x{r['mod']:06X})"
    ct[key][(typ,idx,nm)] += 1
for k in sorted(ct, key=lambda x:(x[0]=='s', x)):
    print(f"\n--- {k} ---")
    for (typ,idx,nm),c in sorted(ct[k].items(), key=lambda x:-x[1]):
        print(f"   type=0x{typ:02X} idx={idx:2d} {nm:<16} count={c}")

# year distribution of start times
print("\n=== start_time year distribution ===")
yr = collections.Counter()
for r in recs:
    dt = parse_dt(r['start'])
    yr[dt.year if dt else '?'] += 1
for k,v in sorted(yr.items(), key=lambda x:str(x[0])):
    print(f"  {k}: {v}")

# flag + end marker
print("\n=== flag x end_marker ===")
def endmark(e):
    if e.strip()=='' or set(e.strip())=={' '}: return 'BLANK'
    if e.startswith('-'): return 'ACTIVE'
    return 'TIMED'
fm = collections.Counter((r['flag'], endmark(r['end'])) for r in recs)
for k,v in sorted(fm.items()):
    print(f"  flag={k[0]} end={k[1]}: {v}")

# min/max real (non-2000) dates
real = [r for r in recs if parse_dt(r['start']) and parse_dt(r['start']).year>=2025]
if real:
    mn=min(parse_dt(r['start']) for r in real)
    mx=max(parse_dt(r['start']) for r in real)
    print(f"\nNon-2000 records: {len(real)}; range {mn} -> {mx}")
