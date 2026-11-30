// ListFuncs.java - list functions matching a substring (or all if none)
// @category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.address.*;

public class ListFuncs extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String pat = args.length > 0 ? args[0] : "";
        println("IMAGE BASE = " + currentProgram.getImageBase());
        FunctionManager fm = currentProgram.getFunctionManager();
        int n = 0;
        for (Function f : fm.getFunctions(true)) {
            if (pat.isEmpty() || f.getName().contains(pat)) {
                println(f.getEntryPoint() + "  " + f.getName());
                n++;
                if (n > 500) { println("... truncated"); break; }
            }
        }
        println("TOTAL MATCHED = " + n);
    }
}
