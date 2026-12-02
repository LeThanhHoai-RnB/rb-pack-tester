# -*- coding: utf-8 -*-
import collections, datetime, sys, itertools

BASE = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect\log'
OUT = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_report_alarm.md'

def read(p):
    with open(p,'rb') as f: b=f.read()
    return b.decode('utf-8', errors='replace').replace('\x00','')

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

def parse_dt(s):
    s=s.strip()
    if s=='' or s.startswith('-'): return None
    try: return datetime.datetime.strptime(s, '%Y-%m-%d %H:%M:%S')
    except: return None

def fmt_td(td):
    if td is None: return 'n/a'
    s=int(td.total_seconds())
    d=s//86400; h=(s%86400)//3600; m=(s%3600)//60; sec=s%60
    return f"{d}d{h:02d}h{m:02d}m{sec:02d}s"

# ---------------- alarm ----------------
alarm_txt = read(BASE + r'\history_alarm_status.txt')
recs=[]
for l in alarm_txt.split('\n'):
    s=l.strip()
    if not s or s.startswith('[') or '/' not in s: continue
    p=s.split('/')
    if len(p)>=7:
        recs.append(dict(idx=int(p[0]), mod=int(p[1]), sc=int(p[2]), start=p[4].strip(), end=p[5].strip(), flag=p[6].strip()))

# decode
for r in recs:
    r['chan']=chan_of(r['mod'])
    idx=r['sc'] & 0xFFFF
    r['st']=DCDC_STATE.get(idx, f'未知{idx}')
    r['stidx']=idx
    r['dt']=parse_dt(r['start'])
    r['dt_end']=parse_dt(r['end'])
    r['active'] = (r['end'].strip().startswith('-'))

# clock epoch per record (for grouping)
def epoch(dt):
    if dt is None: return 'none'
    if dt.year>=2025: return 'real'
    return 'clock2000'

# index -> date transitions
print("=== index -> year transitions (first occurrence) ===")
last_yr=None
trans=[]
for r in recs:
    y = r['dt'].year if r['dt'] else None
    if y != last_yr:
        trans.append((r['idx'], r['start'], y))
        last_yr=y
for t in trans: print(t)

# only channel records for stats
chans = {1:[],2:[],3:[],4:[]}
for r in recs:
    if r['chan']:
        chans[r['chan']].append(r)

report=[]
def w(s=''):
    report.append(s)
def out(s=''):
    print(s); report.append(s)

out("# PHÂN TÍCH ALARM/TRẠNG THÁI TRẠM SẠC/XẢ VINFAST A9")
out()

# ============ 1. Thống kê trạng thái/kênh ============
out("## 1. Thống kê trạng thái theo kênh")
out()
out("> Ghi chú mã trạng thái (bảng DCDC状态, byte thấp của status_code):")
out("> `0`=通讯正常, `1`=通讯失败, `2`=系统-待机, `3`=系统-恒压, `4`=系统-恒流, `7`=系统-搁置, `17`=系统-告警.")
out("> *Lưu ý: bối cảnh ghi '15告警' là mã đơn giản hoá; thực tế trong bảng CAN đầy đủ, 告警 = 17 (系统-告警) và 35 (模块-告警).*")
out()
hdr="| Kênh | Trạng thái | Số lần | Số đang hoạt động (end=---) | Tổng tg (đã chốt) | TB mỗi lần |"
out(hdr); out("|---:|---|--:|--:|--:|--:|")

# duration per status per channel
def status_durations(rs):
    rs2 = sorted(rs, key=lambda r: r['idx'])
    # resolve durations
    durs = collections.defaultdict(list)
    n_act = collections.Counter()
    for i,r in enumerate(rs2):
        if r['active']:
            n_act[r['st']]+=1
            # duration until next record start (same channel), if any later
            nxt = None
            for j in range(i+1, len(rs2)):
                nd = rs2[j]['dt']
                if nd and r['dt'] and nd>=r['dt']:
                    nxt=nd; break
            if nxt and r['dt']:
                durs[r['st']].append((nxt-r['dt']).total_seconds())
        else:
            if r['dt'] and r['dt_end'] and r['dt_end']>=r['dt']:
                durs[r['st']].append((r['dt_end']-r['dt']).total_seconds())
    return durs, n_act

for ch in [1,2,3,4]:
    rs = chans[ch]
    c = collections.Counter(r['st'] for r in rs)
    durs, n_act = status_durations(rs)
    for st in ['通讯正常','通讯失败','系统-待机','系统-恒压模式','系统-恒流模式','系统-搁置','系统-告警']:
        if c.get(st,0)==0: continue
        dd = durs.get(st,[])
        tot = sum(dd)
        avg = tot/len(dd) if dd else None
        out(f"| {ch} | {st} | {c[st]} | {n_act.get(st,0)} | {fmt_td(datetime.timedelta(seconds=tot)) if dd else 'n/a'} | {fmt_td(datetime.timedelta(seconds=avg)) if avg is not None else 'n/a'} |")
out()

# ============ 2. Chuỗi chuyển trạng thái ============
out("## 2. Chuỗi chuyển trạng thái điển hình")
out()
out("Sắp xếp bản ghi theo thứ tự thời gian (theo index trong buffer vòng), rút gọn các trạng thái liên tiếp giống nhau, gom thành chuỗi chuyển.")
out()
ST_SHORT={'通讯正常':'OK','通讯失败':'FAIL','系统-待机':'待机','系统-恒压模式':'CV','系统-恒流模式':'CC','系统-搁置':'搁置','系统-告警':'告警'}
for ch in [1,2,3,4]:
    rs = sorted(chans[ch], key=lambda r:(r['dt'] or datetime.datetime(2000,1,1), r['idx']))
    seq=[]
    for r in rs:
        s = ST_SHORT.get(r['st'], r['st'])
        if not seq or seq[-1]!=s:
            seq.append(s)
    # count transitions (bigrams)
    bigrams = collections.Counter((seq[i],seq[i+1]) for i in range(len(seq)-1))
    out(f"**Kênh {ch}** — chuỗi rút gọn ({len(seq)} bước):")
    out('`' + ' → '.join(seq) + '`')
    out(f"  Chuyển trạng thái phổ biến: " + ", ".join(f"{a}→{b} ×{n}" for (a,b),n in bigrams.most_common(6)))
    out()

# ============ 3. Dấu hiệu E52 (告警/启动失败) ============
out("## 3. Dấu hiệu E52 (告警 / 启动失败)")
out()
alarm_recs = [r for r in recs if r['chan'] and r['st']=='系统-告警']
out(f"Số bản ghi 系统-告警 (status 17) theo kênh: " + ", ".join(f"kênh {ch}: {sum(1 for r in alarm_recs if r['chan']==ch)}" for ch in [1,2,3,4]))
out()
# show alarm episodes: consecutive alarm start times per channel
out("Các 'đợt' báo động (告警) theo kênh (thời điểm bắt đầu, nếu cùng phút gộp làm 1 đợt):")
for ch in [1,2,3,4]:
    rs = sorted([r for r in alarm_recs if r['chan']==ch], key=lambda r:(r['dt'] or datetime.datetime(2000,1,1)))
    episodes=[]
    for r in rs:
        t = r['dt'] or datetime.datetime(2000,1,1)
        if not episodes or (t-episodes[-1][-1])>datetime.timedelta(minutes=2):
            episodes.append([t])
        else:
            episodes[-1].append(t)
    yrs = collections.Counter(e[0].year for e in episodes)
    out(f"  Kênh {ch}: {len(episodes)} đợt; theo năm: {dict(yrs)}")
    # first & last episode times
    if episodes:
        out(f"    sớm nhất: {episodes[0][0]}, muộn nhất: {episodes[-1][0]}")

# correlate with operate_step
op_txt = read(BASE + r'\operate_step.txt')
ops=[]
for l in op_txt.split('\n'):
    s=l.strip()
    if not s or s.startswith('[') or '/' not in s: continue
    if 'OperateTime' in s or 'index' in s: continue
    p=s.split('/')
    if len(p)>=7:
        try:
            ops.append(dict(idx=int(p[0]), t=parse_dt(p[1].strip()), typ=int(p[2].strip()),
                            name=p[3].strip(), mod=int(p[4].strip()), raw=p[5].strip(), modv=p[6].strip()))
        except: pass

out()
out(f"operate_step.txt: {len(ops)} bản ghi thao tác.")
if ops:
    ot = [o for o in ops if o['t']]
    ot.sort(key=lambda o:o['t'])
    out(f"Khoảng thời gian operate_step: {ot[0]['t']} -> {ot[-1]['t']}")

# find operate 15/16/17 near alarm times (real-time only)
out()
out("Đối chiếu lệnh 15(开关机设置)/16(工作模式)/17(设定值) với thời điểm 告警 (chỉ dùng mốc thời gian thực >=2025):")
alarm_real = sorted([r for r in alarm_recs if r['dt'] and r['dt'].year>=2025], key=lambda r:r['dt'])
for r in alarm_real[:40]:
    ch=r['chan']; t=r['dt']
    # nearest preceding operate for same channel within 10 min
    near = [o for o in ops if o['t'] and o['typ'] in (15,16,17) and abs((o['t']-t).total_seconds())<600]
    near.sort(key=lambda o: (o['t']-t).total_seconds())
    if near:
        o=near[0]
        out(f"  告警 kênh{ch} @{t}  <- trước/sau đó lệnh {o['typ']}({o['name']}) @{o['t']} raw={o['raw']} mod={o['modv']} (Δ={(o['t']-t).total_seconds():.0f}s)")

# ============ 4. Phân bố thời gian ============
out()
out("## 4. Phân bố thời gian hoạt động")
out()
out("Phân bố theo năm của start_time (928 bản ghi): 2000×822, 2025×6, 2026×100.")
out("> 822 bản ghi mang năm 2000 là do đồng hồ thiết bị chưa cài / bị reset về 2000 (xem net.log cũng ghi 2000-01-01). Chỉ 106 bản ghi có mốc giờ thực 2025-09-26 → 2026-08-31.")
out()
# per-month distribution for real records (channel only)
real = [r for r in recs if r['chan'] and r['dt'] and r['dt'].year>=2025]
mon = collections.defaultdict(collections.Counter)
for r in real:
    mon[(r['dt'].year, r['dt'].month)][r['chan']]+=1
out("Số bản ghi trạng thái kênh theo tháng (mốc giờ thực):")
out("| Tháng | K1 | K2 | K3 | K4 | Tổng |")
out("|---|--:|--:|--:|--:|--:|")
for k in sorted(mon):
    c=mon[k]
    out(f"| {k[0]}-{k[1]:02d} | {c.get(1,0)} | {c.get(2,0)} | {c.get(3,0)} | {c.get(4,0)} | {sum(c.values())} |")
out()

# operate_step per channel per month
if ops:
    omon = collections.defaultdict(collections.Counter)
    for o in ops:
        if o['t'] and o['t'].year>=2025:
            ch = chan_of(o['mod'])
            omon[(o['t'].year, o['t'].month)][ch if ch else 0]+=1
    out("Số thao tác (operate_step) theo tháng — cột 0 = biến hệ thống/không rõ kênh:")
    out("| Tháng | K0/sys | K1 | K2 | K3 | K4 | Tổng |")
    out("|---|--:|--:|--:|--:|--:|--:|")
    for k in sorted(omon):
        c=omon[k]
        out(f"| {k[0]}-{k[1]:02d} | {c.get(0,0)} | {c.get(1,0)} | {c.get(2,0)} | {c.get(3,0)} | {c.get(4,0)} | {sum(c.values())} |")
    out()

# ============ 5. operate_step ============
out("## 5. operate_step.txt — thống kê thao tác")
out()
if ops:
    # OperateType per channel
    out("### 5.1 OperateType theo kênh (top)")
    ct = collections.defaultdict(collections.Counter)
    for o in ops:
        ch = chan_of(o['mod'])
        ct[ch if ch else 0][o['typ']]+=1
    for ch in [1,2,3,4,0]:
        if ch not in ct: continue
        lbl = f"Kênh {ch}" if ch else "Sys/khác"
        top = ct[ch].most_common(10)
        out(f"**{lbl}** (tổng {sum(ct[ch].values())} thao tác):")
        for typ,n in top:
            out(f"  - {typ}({DCDC_STEP.get(typ,'?')}): {n}")
        out()
    # Raw/Modified common values for key types
    out("### 5.2 Giá trị Raw/Modified phổ biến cho các lệnh then chốt")
    for typ in [15,16,17,33,6,8,9,0,1]:
        sub = [o for o in ops if o['typ']==typ]
        if not sub: continue
        name = DCDC_STEP.get(typ,'?')
        out(f"**{typ} = {name}** ({len(sub)} lần):")
        rc = collections.Counter((o['raw'],o['modv']) for o in sub)
        for (raw,modv),n in rc.most_common(8):
            out(f"  - raw={raw} → mod={modv}: {n} lần")
        # by channel
        cc = collections.Counter(chan_of(o['mod']) for o in sub)
        out(f"    theo kênh: " + ", ".join(f"K{ch if ch else 'sys'}:{n}" for ch,n in sorted(cc.items(), key=lambda x:(x[0] is None, x[0]))))
        out()

# ============ 6. Kết luận ============
out("## 6. Kết luận (sơ bộ)")
out()

open(OUT,'w',encoding='utf-8').write('\n'.join(report))
print("\n\n[report written to]", OUT, "lines:", len(report))
