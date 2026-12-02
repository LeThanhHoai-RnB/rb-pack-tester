// SPDX-License-Identifier: Apache-2.0
// Full recursive-descent disassembly: worklist from all entry points and all
// function entries, following flow targets + call references, staying in flash.
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.address.*;
import ghidra.program.model.symbol.*;
import java.util.*;

public class FullDisasm extends GhidraScript {
    @Override
    public void run() throws Exception {
        long FLASH_LO = 0x80000L * 2;
        long FLASH_HI = 0x9FFFFL * 2;

        List<Address> seeds = new ArrayList<>();
        long[] es = {0x09A678L, 0x080000L, 0x090000L};
        for (long w : es) seeds.add(toAddr(w * 2));
        FunctionIterator fit = currentProgram.getFunctionManager().getFunctions(true);
        while (fit.hasNext()) seeds.add(fit.next().getEntryPoint());

        ArrayDeque<Address> work = new ArrayDeque<>();
        Set<Long> seen = new HashSet<>();
        Set<Long> doneFlow = new HashSet<>();
        for (Address s : seeds) work.add(s);

        ReferenceManager rm = currentProgram.getReferenceManager();

        while (!work.isEmpty() && !monitor.isCancelled()) {
            Address a = work.poll();
            long off = a.getOffset();
            if (seen.contains(off)) continue;
            seen.add(off);
            if (off < FLASH_LO || off > FLASH_HI) continue;
            if (getInstructionAt(a) == null) {
                disassemble(a);
            }
        }
        // second pass: follow flow from everything disassembled
        InstructionIterator it = currentProgram.getListing().getInstructions(currentProgram.getMemory(), true);
        while (it.hasNext() && !monitor.isCancelled()) {
            Instruction insn = it.next();
            Address a = insn.getAddress();
            long off = a.getOffset();
            if (doneFlow.contains(off)) continue;
            doneFlow.add(off);
            for (Address t : insn.getFlows()) {
                long to = t.getOffset();
                if (to >= FLASH_LO && to <= FLASH_HI && !seen.contains(to)) {
                    seen.add(to);
                    work.add(t);
                }
            }
            Address ft = insn.getFallThrough();
            if (ft != null && ft.getOffset() >= FLASH_LO && ft.getOffset() <= FLASH_HI && !seen.contains(ft.getOffset())) {
                seen.add(ft.getOffset());
                work.add(ft);
            }
            // call references
            Reference[] refs = rm.getReferencesFrom(a);
            for (Reference r : refs) {
                if (r.getReferenceType().isCall() || r.getReferenceType().isJump()) {
                    long to = r.getToAddress().getOffset();
                    if (to >= FLASH_LO && to <= FLASH_HI && !seen.contains(to)) {
                        seen.add(to);
                        work.add(r.getToAddress());
                    }
                }
            }
        }
        // drain worklist again (disassemble newly found targets)
        while (!work.isEmpty() && !monitor.isCancelled()) {
            Address a = work.poll();
            long off = a.getOffset();
            if (off < FLASH_LO || off > FLASH_HI) continue;
            if (getInstructionAt(a) == null) {
                disassemble(a);
            }
        }
        // count
        int n = 0;
        InstructionIterator it2 = currentProgram.getListing().getInstructions(currentProgram.getMemory(), true);
        while (it2.hasNext()) { it2.next(); n++; }
        println("FullDisasm: total instructions now=" + n);
    }
}
