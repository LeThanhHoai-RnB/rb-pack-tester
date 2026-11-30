# Ghidra post-script (Jython): decompile specific functions by name substring.
# Usage: -postScript ghidra_decompile.py <output_file> <substr1> <substr2> ...
import sys
from ghidra.app.decompiler import DecompInterface
from ghidra.util.task import ConsoleTaskMonitor

args = getScriptArgs()
out_path = args[0]
needles = args[1:]

dif = DecompInterface()
dif.openProgram(currentProgram)
mon = ConsoleTaskMonitor()
fm = currentProgram.getFunctionManager()

fh = open(out_path, "w")
cnt = 0
for func in fm.getFunctions(True):
    name = func.getName()
    if any(n in name for n in needles):
        try:
            res = dif.decompileFunction(func, 120, mon)
            if res is not None and res.decompileCompleted():
                ep = func.getEntryPoint()
                fh.write("// ===== %s @ %s =====\n" % (name, ep))
                fh.write(res.getDecompiledFunction().getC())
                fh.write("\n\n")
                cnt += 1
        except Exception as e:
            fh.write("// ERROR decompiling %s: %s\n\n" % (name, str(e)))
fh.close()
print("[*] Exported %d functions to %s" % (cnt, out_path))
