// DumpStruct.java - dump a named structure/typedef from DWARF data types
// @category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.program.model.data.*;
import ghidra.program.model.listing.*;

public class DumpStruct extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        DataTypeManager dtm = currentProgram.getDataTypeManager();
        for (String name : args) {
            DataType dt = dtm.getDataType("/" + name);
            if (dt == null) {
                // search by name substring
                DataTypeIterator it = dtm.getAllDataTypes();
                while (it.hasNext()) {
                    DataType d = it.next();
                    if (d.getName().contains(name)) { dt = d; break; }
                }
            }
            if (dt == null) { println("### STRUCT NOT FOUND: " + name); continue; }
            println("======================================================================");
            println("### TYPE: " + dt.getName() + "  (path=" + dt.getCategoryPath() + ", len=" + dt.getLength() + ")");
            println(dt.toString());
        }
    }
}
