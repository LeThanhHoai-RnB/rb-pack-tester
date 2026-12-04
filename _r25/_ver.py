import sys, sqlite3, tempfile, os
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
raw = open(r"D:\test\test.flow", "rb").read()
tmp = os.path.join(tempfile.gettempdir(), "tv.db")
open(tmp, "wb").write(raw[16:])
con = sqlite3.connect(tmp); con.row_factory = sqlite3.Row
cur = con.cursor()
cur.execute("PRAGMA table_info(VERSION)")
print("VERSION cols:", [r[1] for r in cur.fetchall()])
for r in cur.execute("SELECT * FROM VERSION").fetchall():
    print(dict(r))
con.close()
