// SPDX-License-Identifier: Apache-2.0
// Root the C-runtime entry point (_c_int00) and codestart so auto-analysis
// disassembles the main code path. Word addresses in -> toAddr(word*2).
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;

public class RootEntry extends GhidraScript {
    @Override
    public void run() throws Exception {
        long[] entries = {0x09A678L, 0x080000L, 0x090000L};
        SymbolTable st = currentProgram.getSymbolTable();
        for (long word : entries) {
            Address a = toAddr(word * 2);
            if (getInstructionAt(a) == null) {
                disassemble(a);
            }
            Function fn = getFunctionAt(a);
            if (fn == null) {
                fn = createFunction(a, "entry_" + Long.toHexString(word));
            }
            if (fn != null) {
                st.addExternalEntryPoint(fn.getEntryPoint());
                println("rooted " + a.toString() + " " + fn.getName());
            }
        }
    }
}
