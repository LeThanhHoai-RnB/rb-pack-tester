"""tai_datasheet.py <thu-muc-con> <url> [ten-file]  - tai MOT file PDF datasheet tu trang chinh hang vao tai-lieu-hang/<thu-muc-con>/ va ghi danh muc.
Chi nhan host trong danh sach hang; file phai bat dau bang %PDF. Danh muc: tai-lieu-hang/DANH-MUC.csv (thu muc, file, URL, byte, SHA-256, ngay)."""
import sys, os, subprocess, hashlib, datetime, urllib.parse
OK = ("ti.com", "we-online.com", "vishay.com", "bourns.com", "yageo.com", "yageogroup.com", "tdk-electronics.tdk.com", "tdk.com", "littelfuse.com", "ohmite.com", "arcolresistors.com", "eaton.com", "wago.com",
      "schurter.com", "phoenixcontact.com", "harting.com", "lapp.com", "lappgroup.com", "microchip.com", "st.com", "nexperia.com", "toshiba.semicon-storage.com", "liteon.com", "diodes.com",
      "panasonic.com", "recom-power.com", "abracon.com", "sanyodenki.com", "qualtekusa.com", "meanwell.com", "samtec.com", "molex.com", "te.com", "omron.com", "vincotech.com", "murata.com", "lem.com", "infineon.com", "mersen.com")
sub, url = sys.argv[1], sys.argv[2]
host = urllib.parse.urlparse(url).hostname or ""
if not any(host == h or host.endswith("." + h) for h in OK): sys.exit("TU CHOI: host khong thuoc danh sach hang: " + host)
d = os.path.join("tai-lieu-hang", sub); os.makedirs(d, exist_ok=True)
name = sys.argv[3] if len(sys.argv) > 3 else os.path.basename(urllib.parse.urlparse(url).path) or "datasheet.pdf"
if not name.lower().endswith(".pdf"): name += ".pdf"
p = os.path.join(d, name)
if os.path.exists(p): sys.exit("DA CO file %s - khong tai de, xoa tay neu muon tai lai" % p)
r = subprocess.run(["curl", "-sSL", "--fail", "--max-time", "120", "-A", "Mozilla/5.0 (generic client)", "-o", p, url], capture_output=True, text=True)
if r.returncode or not os.path.exists(p): 
    if os.path.exists(p): os.remove(p)
    sys.exit("LOI tai: %s %s" % (url, r.stderr.strip()[:120]))
b = open(p, "rb").read()
if b[:4] != b"%PDF": os.remove(p); sys.exit("KHONG PHAI PDF (%d byte, dau: %r): %s" % (len(b), b[:40], url))
cat = os.path.join("tai-lieu-hang", "DANH-MUC.csv"); new = not os.path.exists(cat)
with open(cat, "a", encoding="utf-8") as f:
    if new: f.write("Thu muc,File,URL,Byte,SHA-256,Ngay tai\n")
    f.write("%s,%s,%s,%d,%s,%s\n" % (sub, name, url, len(b), hashlib.sha256(b).hexdigest(), datetime.date.today().isoformat()))
print("OK %s/%s %d byte" % (sub, name, len(b)))
