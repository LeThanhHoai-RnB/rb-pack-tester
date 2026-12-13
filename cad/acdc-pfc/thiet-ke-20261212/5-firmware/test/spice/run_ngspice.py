"""Chay spice/xa_bus.cir bang ngspice.dll di kem KiCad (cung netlist mo duoc trong LTspice).
Dung:  <KiCad python> run_ngspice.py [file.cir]"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "..", "..", "tools"))
import ngspice_run
cir = os.path.abspath(sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, "xa_bus.cir"))
ng, log = ngspice_run._load()
os.chdir(os.path.dirname(cir))
ng.ngSpice_Command(("source " + os.path.basename(cir)).encode())
ng.ngSpice_Command(b"run")
out = [l.replace("stdout ", "") for l in log if "=" in l and any(k in l for k in ("va_", "ta_", "ea_", "pb_", "eb_", "vc_", "ec_"))]
print("\n".join(out))
open(os.path.splitext(cir)[0] + "-ngspice.txt", "w", encoding="utf-8").write("\n".join(out) + "\n")
