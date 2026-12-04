import sys, sqlite3, tempfile, os
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
src = r"D:\test\test.flow"
raw = open(src, "rb").read()
print("size", len(raw), "head", raw[:16])
tmp = os.path.join(tempfile.gettempdir(), "test_flow_copy.db")
open(tmp, "wb").write(raw[16:])
con = sqlite3.connect(tmp)
cur = con.cursor()
cur.execute("SELECT name FROM sqlite_master WHERE type='table'")
print("tables:", [r[0] for r in cur.fetchall()])
cur.execute("PRAGMA table_info(CHANNEL)")
cols = [r[1] for r in cur.fetchall()]
print("CHANNEL cols:", len(cols))
cur.execute("SELECT * FROM CHANNEL")
for r in cur.fetchall():
    d = dict(zip(cols, r))
    for k, v in d.items():
        if v not in (None, "", " "):
            print(f"  {k} = {v!r}"[:300])
    print("---")
con.close()
