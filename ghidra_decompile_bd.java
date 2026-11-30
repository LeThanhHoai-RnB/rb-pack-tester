// Ghidra script (Java): decompile battery_detect target functions (hardcoded).
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.util.task.ConsoleTaskMonitor;
import java.io.FileWriter;
import java.io.PrintWriter;

public class ghidra_decompile_bd extends GhidraScript {
    @Override
    public void run() throws Exception {
        String outPath = "C:\\Users\\h\\Desktop\\A9-KHAO-SAT-TONG-HOP\\decomp_battdetect.txt";
        String[] needles = new String[] {
            "MainWindow::record_alarms_states", "MainWindow::is_alarm_active",
            "MainWindow::controlOutDrycontact", "MainWindow::record_operate_steps",
            "MainWindow::handleLedBuzzer", "MainWindow::display_operate_steps",
            "MainWindow::display_history_states", "MainWindow::timer_100ms",
            "MainWindow::control_return_difference", "MainWindow::syncDeviceCfg",
            "DwinDisplay::step_Start", "DwinDisplay::dw_record_alarms_states",
            "DwinDisplay::dw_record_operate_steps", "DwinDisplay::Warning_Info",
            "DwinDisplay::setAlarmline", "DwinDisplay::dw_record_alarm_change",
            "DwinDisplay::setInternal", "GB_CHARGER_XH::start_Flag",
            "GB_CHARGER_XH::Process", "GB_CHARGER_XH::set_DCDC",
            "CanHandler::getBmsTimeout", "CanHandler::configRead",
            "CanHandler::process", "CanHandler::canDatadeal", "CanHandler::open",
            "CanHandler::init"
        };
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
