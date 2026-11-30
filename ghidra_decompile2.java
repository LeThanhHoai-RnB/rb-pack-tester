// Ghidra script (Java): decompile functions whose qualified name matches any needle read from a file.
// Usage: -postScript ghidra_decompile2.java <output_file> <needles_file>
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.program.model.address.Address;
import ghidra.util.task.ConsoleTaskMonitor;
import java.io.BufferedReader;
import java.io.FileReader;
import java.io.FileWriter;
import java.io.PrintWriter;
import java.util.ArrayList;
import java.util.List;

public class ghidra_decompile2 extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String outPath = args[0];
        String needlesPath = args[1];
        List<String> needles = new ArrayList<String>();
        BufferedReader br = new BufferedReader(new FileReader(needlesPath));
        String line;
        while ((line = br.readLine()) != null) {
            line = line.trim();
            if (!line.isEmpty()) {
                needles.add(line);
            }
        }
        br.close();
        DecompInterface dif = new DecompInterface();
        dif.openProgram(currentProgram);
        ConsoleTaskMonitor mon = new ConsoleTaskMonitor();
        FunctionManager fm = currentProgram.getFunctionManager();
        PrintWriter fh = new PrintWriter(new FileWriter(outPath));
        int cnt = 0;
        for (Function func : fm.getFunctions(true)) {
            if (func.isThunk()) {
                continue;
            }
            String qname = "";
            try { qname = func.getSymbol().getName(true); } catch (Exception e) { qname = func.getName(); }
            boolean match = false;
            for (String n : needles) {
                if (qname.contains(n)) {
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
                    fh.println("// ===== " + qname + " @ " + func.getEntryPoint() + " =====");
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
