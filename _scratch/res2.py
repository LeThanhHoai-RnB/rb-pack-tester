import sys, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
root = r'D:\HAOSEN\HSBT\HSBT'
needle = 'CommonLib_EmunDescription'
n16 = needle.encode('utf-16-le')
n8 = needle.encode('utf-8')
for dp, dn, fn in os.walk(root):
    dn[:] = [d for d in dn if d.lower() not in ('applog','hisdata','hisstep','temp','tempfile','unzippath','backuppath')]
    for f in fn:
        if not f.lower().endswith(('.dll','.exe','.resources','.dat','.xml','.json')):
            continue
        p = os.path.join(dp, f)
        try:
            b = open(p,'rb').read()
        except Exception:
            continue
        c16 = b.count(n16); c8 = b.count(n8)
        if c16 or c8:
            print(f'{c16:4d} utf16 / {c8:4d} utf8  {p}')
