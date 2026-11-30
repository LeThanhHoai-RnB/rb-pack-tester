// Debug: print args and matching count.
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;

public class debug_match extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        println("DEBUG numArgs=" + args.length);
        for (int i = 0; i < args.length; i++) {
            println("DEBUG arg[" + i + "]=" + args[i]);
        }
        FunctionManager fm = currentProgram.getFunctionManager();
        int total = 0, nonthunk = 0, match = 0;
        for (Function func : fm.getFunctions(true)) {
            total++;
            if (func.isThunk()) continue;
            nonthunk++;
            String q = "";
            try { q = func.getSymbol().getName(true); } catch (Exception e) { q = func.getName(); }
            if (q.contains("BtProcess::")) {
                match++;
                if (match <= 40) {
                    println("DEBUG BtProcess func: " + func.getEntryPoint() + " | " + q);
                }
            }
        }
        println("DEBUG total=" + total + " nonthunk=" + nonthunk + " BtProcess-matching=" + match);
    }
}
