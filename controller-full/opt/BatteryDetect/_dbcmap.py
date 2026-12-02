import io

data = open('conf-dcdc/DbcMap.xls','rb').read().decode('gbk', errors='replace')
out = []
out.append("=== DbcMap.xls (GBK) ===")
out.append(repr(data[:2000]))
out.append("")
rows = [r for r in data.replace('\r','').split('\n')]
out.append(f"total lines: {len(rows)}")
for i,r in enumerate(rows):
    if r.strip():
        out.append(f"{i}\t{r}")
open('_dbcmap_out.txt','w',encoding='utf-8').write('\n'.join(out))
print("done", len(rows))
