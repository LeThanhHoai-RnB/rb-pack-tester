# -*- coding: utf-8 -*-
import re, sys
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
def read_any(path):
    for enc in ('utf-8','latin-1','cp1252'):
        try:
            return open(path,'r',encoding=enc).read()
        except UnicodeDecodeError: continue
    return open(path,'r',encoding='latin-1',errors='replace').read()

def dump(path, tag, ids):
    text = read_any(path)
    msgs={}; cur=None; order=[]
    for ln in text.splitlines():
        s=ln.strip()
        if s.startswith('BO_ '):
            m=re.match(r'^BO_\s+(\d+)\s+([^:]+):\s*(\d+)\s+(\S*)',s)
            if m:
                mid=int(m.group(1)); msgs[mid]={'id':mid,'name':m.group(2).strip(),'dlc':int(m.group(3)),'tx':m.group(4),'sig':[]}; cur=mid; order.append(mid)
        elif s.startswith('SG_ '):
            m=re.match(r'^SG_\s+([^\s]+)\s*:\s*(\d+)\|(\d+)@([01])([+-])\s*\(\s*([^,]+)\s*,\s*([^)]+)\s*\)\s*\[\s*([^|]+)\s*\|\s*([^\]]+)\s*\]\s*"([^"]*)"\s*(.*)$',s)
            if m and cur is not None:
                msgs[cur]['sig'].append(dict(name=m.group(1),sb=int(m.group(2)),ln=int(m.group(3)),
                    bo='intel' if m.group(4)=='1' else 'motorola',sg=m.group(5),
                    f=m.group(6).strip(),o=m.group(7).strip(),mn=m.group(8).strip(),mx=m.group(9).strip(),u=m.group(10)))
    print('#### %s'%tag)
    for i in ids:
        m=msgs.get(i)
        if not m:
            print('[0x%X] NOT FOUND'%i); continue
        print('[0x%X] %s (dlc=%d tx=%s)'%(i,m['name'],m['dlc'],m['tx']))
        for s in m['sig']:
            print('   %-32s %3d|%-2d @%s%s (%s,%s) [%s|%s] "%s"'%(s['name'],s['sb'],s['ln'],s['bo'][0],s['sg'],s['f'],s['o'],s['mn'],s['mx'],s['u']))
    print()

dump(r'D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc','VF3_Power',[0x5E1,0x332,0x305,0x5E4,0x225,0x1109])
dump(r'D:\test\19_BA_CAN_Matrix_V11.2.1.dbc','BA',[0x307,0x309,0x226])
