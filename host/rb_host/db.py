"""
db.py — Lưu dữ liệu test. CLEAN-ROOM (Red-Blue).
Mặc định SQLite (0 cấu hình). Đổi sang MySQL/PostgreSQL bằng cách thay lớp này.
Schema: runs (1 lần test/kênh) + samples (điểm dữ liệu theo thời gian).
"""
import sqlite3, time, os

SCHEMA = """
CREATE TABLE IF NOT EXISTS runs (
  id         INTEGER PRIMARY KEY AUTOINCREMENT,
  ch         INTEGER,
  barcode    TEXT,
  profile    TEXT,
  started_at REAL,
  ended_at   REAL,
  result     TEXT,     -- DONE / ERROR
  err        INTEGER
);
CREATE TABLE IF NOT EXISTS samples (
  run_id   INTEGER,
  t_ms     INTEGER,
  state    INTEGER,
  step_idx INTEGER,
  pack_v   REAL, pack_i REAL, soc REAL, max_temp REAL,
  meas_v   REAL, meas_i REAL,
  FOREIGN KEY(run_id) REFERENCES runs(id)
);
CREATE INDEX IF NOT EXISTS idx_samples_run ON samples(run_id);
"""

class DB:
    def __init__(self, path="rb_tester.db"):
        self.path = path
        self.con = sqlite3.connect(path)
        self.con.executescript(SCHEMA)
        self.con.commit()

    def start_run(self, ch, barcode, profile):
        cur = self.con.execute(
            "INSERT INTO runs(ch,barcode,profile,started_at) VALUES(?,?,?,?)",
            (ch, barcode, profile, time.time()))
        self.con.commit()
        return cur.lastrowid

    def add_sample(self, run_id, t_ms, rec):
        self.con.execute(
            "INSERT INTO samples(run_id,t_ms,state,step_idx,pack_v,pack_i,soc,max_temp,meas_v,meas_i)"
            " VALUES(?,?,?,?,?,?,?,?,?,?)",
            (run_id, t_ms, rec["state"], rec["step_idx"], rec["pack_v"], rec["pack_i"],
             rec["soc"], rec["max_temp"], rec["meas_v"], rec["meas_i"]))

    def end_run(self, run_id, result, err):
        self.con.execute("UPDATE runs SET ended_at=?, result=?, err=? WHERE id=?",
                         (time.time(), result, err, run_id))
        self.con.commit()

    def commit(self): self.con.commit()
    def close(self):  self.con.commit(); self.con.close()

    # truy vấn cho dashboard
    def recent_runs(self, limit=50):
        return self.con.execute(
            "SELECT id,ch,barcode,profile,started_at,ended_at,result,err"
            " FROM runs ORDER BY id DESC LIMIT ?", (limit,)).fetchall()
    def run_curve(self, run_id):
        return self.con.execute(
            "SELECT t_ms,meas_v,meas_i,soc FROM samples WHERE run_id=? ORDER BY t_ms", (run_id,)).fetchall()

# self-test nhanh (chạy: python -m rb_host.db)
if __name__ == "__main__":
    d = DB(":memory:")
    rid = d.start_run(0, "PACK001", "demo")
    d.add_sample(rid, 0, {"state":5,"step_idx":0,"pack_v":700,"pack_i":10,"soc":50,
                          "max_temp":25,"meas_v":700,"meas_i":10})
    d.end_run(rid, "DONE", 0)
    print("runs:", d.recent_runs())
    print("curve:", d.run_curve(rid))
    print("OK")
