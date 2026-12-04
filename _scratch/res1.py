import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
p = r'D:\HAOSEN\HSBT\HSBT\CommonLib.dll'
b = open(p, 'rb').read()
print('size', len(b))
txt = b.decode('utf-16-le', errors='replace')
idx = txt.find('CommonLib_EmunDescription_D0001')
print('first idx', idx)
if idx > 0:
    print(repr(txt[idx-120:idx+400]))
