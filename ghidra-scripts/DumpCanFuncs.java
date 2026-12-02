// DumpCanFuncs.java - decompile key libcan.so functions by hex entry address
// @category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.listing.*;
import ghidra.program.model.address.*;

public class DumpCanFuncs extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        FunctionManager fm = currentProgram.getFunctionManager();
        DecompInterface ifc = new DecompInterface();
        ifc.openProgram(currentProgram);
        for (String arg : args) {
            long addr = Long.parseUnsignedLong(arg, 16);
            Address a = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(addr);
            Function f = fm.getFunctionAt(a);
            if (f == null) {
                println("### NO FUNCTION AT " + arg);
                continue;
            }
            println("======================================================================");
            println("### FUNCTION: " + f.getName() + " @ " + f.getEntryPoint());
            println("======================================================================");
            DecompileResults res = ifc.decompileFunction(f, 120, monitor);
            if (res != null && res.decompileCompleted()) {
                println(res.getDecompiledFunction().getC());
            } else {
                println("### decompile failed for " + arg);
            }
        }
        ifc.dispose();
    }
}
