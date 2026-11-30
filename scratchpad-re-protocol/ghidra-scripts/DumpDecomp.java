// DumpDecomp.java - Ghidra headless post-script: decompile named functions to stdout
// @category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;
import ghidra.program.model.address.*;
import java.util.*;

public class DumpDecomp extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        FunctionManager fm = currentProgram.getFunctionManager();
        DecompInterface ifc = new DecompInterface();
        ifc.openProgram(currentProgram);
        for (String name : args) {
            Function f = null;
            // by exact name first
            for (Function cand : fm.getFunctions(true)) {
                if (cand.getName().equals(name)) { f = cand; break; }
            }
            if (f == null) {
                // by containing substring
                for (Function cand : fm.getFunctions(true)) {
                    if (cand.getName().contains(name)) { f = cand; break; }
                }
            }
            if (f == null) {
                println("### NOT FOUND: " + name);
                continue;
            }
            println("======================================================================");
            println("### FUNCTION: " + f.getName() + " @ " + f.getEntryPoint());
            println("======================================================================");
            DecompileResults res = ifc.decompileFunction(f, 60, monitor);
            if (res != null && res.decompileCompleted()) {
                println(res.getDecompiledFunction().getC());
            } else {
                println("### decompile failed for " + name);
            }
        }
        ifc.dispose();
    }
}
