// Ghidra script (Java): decompile functions whose qualified name matches any substring.
// Skips PLT stubs (entry point below 0x3b528 for libmodbus.so at base 0x10000).
// Usage: -postScript ghidra_decompile.java <output_file> <substr1> <substr2> ...
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.program.model.address.Address;
import ghidra.util.task.ConsoleTaskMonitor;
import java.io.FileWriter;
import java.io.PrintWriter;
import java.util.ArrayList;
import java.util.List;

public class ghidra_decompile extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String outPath = args[0];
        List<String> needles = new ArrayList<String>();
        for (int i = 1; i < args.length; i++) {
            needles.add(args[i]);
        }
        DecompInterface dif = new DecompInterface();
        dif.openProgram(currentProgram);
        ConsoleTaskMonitor mon = new ConsoleTaskMonitor();
        FunctionManager fm = currentProgram.getFunctionManager();
        PrintWriter fh = new PrintWriter(new FileWriter(outPath));
        int cnt = 0;
        for (Function func : fm.getFunctions(true)) {
            // skip PLT thunks
            if (func.isThunk()) {
                continue;
            }
            Address ep = func.getEntryPoint();
            String qname = "";
            try { qname = func.getSymbol().getName(true); } catch (Exception e) { qname = func.getName(); }
            String shortName = func.getName();
            boolean match = false;
            for (String n : needles) {
                if (qname.contains(n) || shortName.contains(n)) {
                    match = true;
                    break;
                }
            }
            if (!match) {
                continue;
            }
            try {
                DecompileResults res = dif.decompileFunction(func, 120, mon);
                if (res != null && res.decompileCompleted()) {
                    fh.println("// ===== " + qname + " @ " + ep + " =====");
                    fh.println(res.getDecompiledFunction().getC());
                    fh.println();
                    cnt++;
                }
            }
            catch (Exception e) {
                fh.println("// ERROR decompiling " + qname + ": " + e.getMessage());
                fh.println();
            }
        }
        fh.close();
        println("[*] Exported " + cnt + " functions to " + outPath);
    }
}
