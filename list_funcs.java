// Ghidra script (Java): list all function names + entry points.
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import java.io.FileWriter;
import java.io.PrintWriter;

public class list_funcs extends GhidraScript {
    @Override
    public void run() throws Exception {
        String outPath = getScriptArgs()[0];
        FunctionManager fm = currentProgram.getFunctionManager();
        PrintWriter fh = new PrintWriter(new FileWriter(outPath));
        int cnt = 0;
        for (Function func : fm.getFunctions(true)) {
            fh.println(func.getEntryPoint().toString() + " | " + func.getName());
            cnt++;
        }
        fh.close();
        println("[*] Listed " + cnt + " functions to " + outPath);
    }
}
