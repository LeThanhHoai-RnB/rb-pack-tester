"""Chay ngspice (thu vien ngspice.dll di kem KiCad 10) tu Python qua ctypes.
Dung:  <KiCad python> ngspice_run.py mach.cir     (netlist tu chua .control ... .endc)
Hoac import: run_netlist(path)"""
import ctypes, os, sys
KICAD_BIN = os.path.expandvars(r"%LOCALAPPDATA%\Programs\KiCad\10.0\bin")
_cb = []
def _load():
    os.add_dll_directory(KICAD_BIN)
    ng = ctypes.CDLL(os.path.join(KICAD_BIN, "ngspice.dll"))
    PR = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_char_p, ctypes.c_int, ctypes.c_void_p)
    EX = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_int, ctypes.c_bool, ctypes.c_bool, ctypes.c_int, ctypes.c_void_p)
    log = []
    def pr(s, i, p):
        t = s.decode("utf-8", "replace"); log.append(t)
        if os.environ.get("NGVERBOSE") or "rror" in t: print(t)
        return 0
    def ex(st, im, q, i, p): return 0
    c1, c2 = PR(pr), EX(ex); _cb.extend([c1, c2])
    ng.ngSpice_Init(c1, None, c2, None, None, None, None)
    ng.ngSpice_Command.argtypes = [ctypes.c_char_p]
    return ng, log
def run_netlist(path):
    ng, log = _load()
    d, f = os.path.split(os.path.abspath(path)); os.chdir(d)
    ng.ngSpice_Command(("source " + f).encode())
    return log
if __name__ == "__main__":
    log = run_netlist(sys.argv[1])
    print("\n".join(l for l in log if l.startswith("stdout") and ("=" in l or "meas" in l.lower()))[-3000:])
