// SPDX-License-Identifier: Apache-2.0
// Dump C28x analysis to text files for external grep/read.
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.mem.*;
import ghidra.program.model.symbol.*;
import ghidra.program.model.address.*;
import java.io.*;

public class dump_c28x extends GhidraScript {
    @Override
    public void run() throws Exception {
        String outDir = "C:/Users/h/Desktop/A9-KHAO-SAT-TONG-HOP/re_fw_out";

        // 1. Full instruction listing
        PrintWriter w = new PrintWriter(new FileWriter(outDir + "/c28x_listing.txt"));
        Listing listing = currentProgram.getListing();
        InstructionIterator it = listing.getInstructions(currentProgram.getMemory(), true);
        int n = 0;
        while (it.hasNext() && !monitor.isCancelled()) {
            Instruction insn = it.next();
            Address a = insn.getAddress();
            StringBuilder bytes = new StringBuilder();
            try { for (byte b : insn.getBytes()) bytes.append(String.format("%02x", b & 0xff)); } catch (Exception e) {}
            w.println(a.toString() + "\t" + bytes + "\t" + insn.toString());
            n++;
        }
        w.close();
        println("DUMP listing instructions=" + n);

        // 2. Functions
        PrintWriter f = new PrintWriter(new FileWriter(outDir + "/c28x_functions.txt"));
        FunctionIterator fit = currentProgram.getFunctionManager().getFunctions(true);
        int nf = 0;
        while (fit.hasNext()) {
            Function fn = fit.next();
            f.println(fn.getEntryPoint().toString() + "\t" + fn.getName() + "\t" + fn.getBody().getNumAddresses());
            nf++;
        }
        f.close();
        println("DUMP functions=" + nf);

        // 3. User/analysis labels (peripheral regs, function names)
        PrintWriter l = new PrintWriter(new FileWriter(outDir + "/c28x_labels.txt"));
        SymbolTable st = currentProgram.getSymbolTable();
        SymbolIterator si = st.getAllSymbols(true);
        int nl = 0;
        while (si.hasNext()) {
            Symbol s = si.next();
            if (s.isDynamic()) continue;
            l.println(s.getAddress().toString() + "\t" + s.getName() + "\t" + s.getSource());
            nl++;
        }
        l.close();
        println("DUMP labels=" + nl);

        // 4. References into peripheral space (word 0x0B00-0x5FFFF) from code
        PrintWriter r = new PrintWriter(new FileWriter(outDir + "/c28x_periph_refs.txt"));
        ReferenceManager rm = currentProgram.getReferenceManager();
        ReferenceIterator rit = rm.getReferenceIterator(rm.getReferencesFrom(currentProgram.getMinAddress()).getAddress());
        int nr = 0;
        // iterate all references
        AddressIterator refFromAddrs = rm.getReferenceSourceIterator(currentProgram.getMinAddress(), true);
        while (refFromAddrs.hasNext()) {
            Address from = refFromAddrs.next();
            long off = from.getOffset();
            Reference[] refs = rm.getReferencesFrom(from);
            for (Reference ref : refs) {
                long to = ref.getToAddress().getOffset();
                if (to >= 0xB00L * 2 && to <= 0x5FFFFL * 2) {
                    r.println(from.toString() + "\t->\t" + ref.getToAddress().toString() + "\t" + ref.getReferenceType() + "\t" + st.getPrimarySymbol(ref.getToAddress()));
                    nr++;
                }
            }
        }
        r.close();
        println("DUMP periph_refs=" + nr);
    }
}
