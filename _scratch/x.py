import sys, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
import openpyxl
path = r'D:\HAOSEN\HSBT\HSBT\config\事件保护码.xlsx'
wb = openpyxl.load_workbook(path, data_only=True)
for ws in wb.worksheets:
    print(f'=== SHEET: {ws.title}  dims={ws.dimensions} max_row={ws.max_row} max_col={ws.max_column}')
    for r in ws.iter_rows(min_row=1, max_row=min(ws.max_row, 400), max_col=min(ws.max_column, 12), values_only=True):
        if all(v is None for v in r): continue
        cells = ['' if v is None else str(v).replace('\n', '\\n') for v in r]
        while cells and cells[-1] == '': cells.pop()
        print(' | '.join(cells)[:300])
