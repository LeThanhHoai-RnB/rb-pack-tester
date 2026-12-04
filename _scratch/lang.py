import sys
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
import openpyxl
path = r'D:\HAOSEN\HSBT\HSBT\config\Language.xlsx'
wb = openpyxl.load_workbook(path, data_only=True)
ws = wb['Sheet1']
print('max_row', ws.max_row, 'max_col', ws.max_column)
for r in ws.iter_rows(min_row=1, max_row=15, max_col=6, values_only=True):
    print([('' if v is None else str(v)[:70]) for v in r])
print('--- searching for CommonLib_EmunDescription_D0010 ---')
hits = 0
for i, r in enumerate(ws.iter_rows(min_row=1, max_row=min(ws.max_row, 20000), max_col=6, values_only=True), start=1):
    txt = ' '.join('' if v is None else str(v) for v in r)
    if 'EmunDescription' in txt:
        hits += 1
        if hits <= 6 or ('D0010' in txt) or ('A0065' in txt) or ('M0041' in txt):
            print(i, [('' if v is None else str(v)[:70]) for v in r])
print('total hits', hits)
