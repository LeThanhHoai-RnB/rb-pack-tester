import sys
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
from docx import Document
p = r'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\BAO-CAO-TONG-KET-3-BMS.docx'
d = Document(p)
paras = [x.text for x in d.paragraphs if x.text.strip()]
print("paragraphs:", len(paras), "| tables:", len(d.tables))
for t in d.tables:
    print("  table:", len(t.rows), "rows x", len(t.columns), "| head:", [c.text for c in t.rows[0].cells])
print("--- headings ---")
for x in d.paragraphs:
    if x.style.name.startswith('Heading') and x.text.strip():
        print(" ", x.style.name, "|", x.text[:80])
