// Ghidra script (Java): decompile libmodbus.so target functions (hardcoded).
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.util.task.ConsoleTaskMonitor;
import java.io.FileWriter;
import java.io.PrintWriter;

public class ghidra_decompile_lm extends GhidraScript {
    @Override
    public void run() throws Exception {
        String outPath = "C:\\Users\\h\\Desktop\\A9-KHAO-SAT-TONG-HOP\\decomp_libmodbus.txt";
        String[] needles = new String[] {
            "BtProcess::start", "BtProcess::process", "BtProcess::setStepStartInfo",
            "BtProcess::startPreparation", "BtProcess::statusMonitoring",
            "BtProcess::processProtection", "BtProcess::recoveryProcess",
            "BtProcess::startFailedRecover", "BtProcess::resetStepHandle",
            "BtProcess::checkBmsConnect", "BtProcess::checkStartCmdState",
            "BtProcess::manualStartup", "BtProcess::control", "BtProcess::peripherProcess",
            "BtProcess::checkPeripheralState", "BtProcess::setBtProtectionEx",
            "BtProcessAlarm", "BtProcessHandler::setStep", "BtProcessHandler::process",
            "BtProcessHandler::setStepInfo", "BtProcessHandler::getStepStartHisData",
            "BtProcessHandler::isDbcConfigReady", "BtProcessHandler::getBrownoutState",
            "BtProcessHandler::checkStopVolLimit", "BtProcessHandler::dbcConfigOk",
            "BtProcess::getProcessState", "BtProcess::setProcessState",
            "BtProcess::setPeripheralAlarm", "BtProcess::cutoffCondition",
            "BtProcess::setFaultRecordType", "BtProcess::checkFaultIdleSet",
            "BtProcess::gatherBtData", "BtProcess::task_1s", "BtProcess::setStep",
            "BtProcess::advancedCutoffCondition", "BtProcess::processProtectionRecover",
            "BtProcess::advancedProtection", "BtProcess::sendContCtrlCmd",
            "BtProcess::checkCrossedProtect", "BtProcess::setDeviceCtrl",
            "BtProcess::checkDeviceEnable", "BtProcess::dcSetting",
            "BtProcess::controlEx", "BtProcess::addBtStep", "BtProcess::getBtData"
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
