"""run_all.py - bien dich (may tinh + Arm) va chay TOAN BO test; ghi tung ket qua vao test/ket-qua/*.txt va bang tong hop TONG-HOP.md.
Chay:  python run_all.py          (khoang 2 phut; rieng 2 kich ban ghep AC->DC moi cai ~20 s)"""
import os, subprocess, sys, time
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "ket-qua"); os.makedirs(OUT, exist_ok=True)
PY = sys.executable
JOBS = [("gen_params", ["gen_params.py"]), ("gen_dbc", [os.path.join("..", "can", "gen_dbc.py")]), ("build_host", ["build_host.py"]), ("build_arm", ["build_arm.py"]),
        ("test_pwm", ["test_pwm.py"]), ("test_can", ["test_can.py"])]
# Nhanh PAR (n nhanh song song) KHONG duoc chon (anh Hoai chot phuong an B xep chong 13/12/2026): khong chinh, khong chay o day.
for t in ("STK",):
    JOBS += [("test_seq_" + t, ["test_seq.py", t]), ("run_closed_loop_" + t, ["run_closed_loop.py", t]), ("run_bus4_" + t, ["run_bus4.py", t])]
JOBS += [("run_with_acdc_STK", ["run_with_acdc.py", "STK", "1.75"]), ("run_with_acdc_STK_xa", ["run_with_acdc.py", "STK", "1.55", "xa"])]

rows = []; bad = 0
for name, cmd in JOBS:
    t0 = time.time()
    r = subprocess.run([PY] + cmd, cwd=HERE, capture_output=True, text=True, errors="replace")
    txt = r.stdout + (("\n--- stderr ---\n" + r.stderr) if r.stderr.strip() else "")
    open(os.path.join(OUT, name + ".txt"), "w", encoding="utf-8", newline="\n").write(txt)
    last = [l for l in r.stdout.strip().splitlines() if l.strip()][-1] if r.stdout.strip() else ""
    fails = [l.strip() for l in r.stdout.splitlines() if l.startswith("  KHONG DAT") or l.startswith("  LOI CHAY")]
    rows.append((name, r.returncode, time.time() - t0, last, fails)); bad += (r.returncode != 0)
    print("%-24s %s  %5.1f s  %s" % (name, "OK  " if r.returncode == 0 else "LOI ", time.time() - t0, last[:110]), flush=True)

L = ["# Tổng hợp kết quả test firmware DC→DC", "", "Sinh bởi `test/run_all.py` lúc %s. Mọi số là **mô phỏng trên máy tính** (mã C thật + mô hình mạch), chưa có số đo trên chip." % time.strftime("%d/%m/%Y %H:%M"), "",
     "| Việc | Kết quả | Thời gian | Dòng cuối |", "|---|---|---|---|"]
for name, rc, dt, last, fails in rows: L.append("| `%s` | %s | %.0f s | %s |" % (name, "đạt" if rc == 0 else "**KHÔNG đạt**", dt, last.replace("|", "/")))
nf = [(n, f) for n, rc, dt, last, fl in rows for f in fl]
if nf:
    L += ["", "## Các mục không đạt", ""]
    for n, f in nf: L.append("- `%s`: %s" % (n, " ".join(f.split())[:600]))
open(os.path.join(OUT, "TONG-HOP.md"), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
print("== %d / %d viec dat" % (len(rows) - bad, len(rows)))
sys.exit(1 if bad else 0)
