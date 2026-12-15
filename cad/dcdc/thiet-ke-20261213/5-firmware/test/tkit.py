"""tkit.py - bo chay test toi gian: moi test la 1 ham tra ve chuoi so lieu; in DAT / KHONG DAT kem so."""
import sys, time, traceback

class Suite:
    def __init__(self, name): self.name = name; self.rows = []; self.t0 = time.time()
    def check(self, cond, msg):
        if not cond: raise AssertionError(msg)
    def run(self, title, fn):
        try:
            info = fn() or ""
            self.rows.append((True, title, info)); print("  DAT        %-46s %s" % (title, info), flush=True)
        except AssertionError as e:
            self.rows.append((False, title, str(e))); print("  KHONG DAT  %-46s %s" % (title, e), flush=True)
        except Exception as e:
            self.rows.append((False, title, "LOI CHAY: %r" % e)); print("  LOI CHAY   %-46s %r" % (title, e), flush=True); traceback.print_exc()
    def done(self):
        ok = sum(1 for r in self.rows if r[0]); n = len(self.rows)
        print("== %s: %d / %d dat (%.1f s)" % (self.name, ok, n, time.time() - self.t0), flush=True)
        return 0 if ok == n else 1
