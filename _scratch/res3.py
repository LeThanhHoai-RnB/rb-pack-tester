import sys, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
p = r'D:\HAOSEN\HSBT\HSBT\BAT.Common.dll'
b = open(p, 'rb').read()
txt = b.decode('utf-16-le', errors='replace')
i = txt.find('CommonLib_EmunDescription_D0001')
print('idx', i)
print('CONTEXT:', repr(txt[i-200:i+300]))
