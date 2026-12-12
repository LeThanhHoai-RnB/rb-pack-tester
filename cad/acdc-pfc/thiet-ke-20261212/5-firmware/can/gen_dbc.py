"""gen_dbc.py - sinh file DBC va bang ban tin Markdown cho mo-dun AC/DC cua Red-Blue tu MOT bang dinh nghia.
Chay:  python gen_dbc.py [so_mo_dun=4]   -> rb_acdc.dbc, bang-ban-tin.md
Bang MESSAGES cung duoc test/ nap de doi chieu voi ma C (afe_can.c).
Tat ca tin hieu: Intel (byte thap truoc), khung chuan 11 bit, 8 byte."""
import os, sys

STATES = {0: "INIT", 1: "STANDBY", 2: "PRECHG_AC", 3: "CLOSE_K1", 4: "BUS_RAMP", 5: "PRECHG_DC", 6: "CLOSE_DC",
          7: "RUN", 8: "STOPPING", 9: "DISCHARGE", 10: "FAULT"}
MODES = {0: "BIDIR", 1: "RECT_ONLY", 2: "REGEN_ONLY"}
FAULTS = {0: "NONE", 1: "EPO", 2: "HW_TRIP", 3: "SW_OC", 4: "AC_OVERLOAD", 5: "GRID_OV", 6: "GRID_UV", 7: "GRID_OF",
          8: "GRID_UF", 9: "GRID_UNBAL", 10: "PHASE_LOSS", 11: "PHASE_SEQ", 12: "PLL_UNLOCK", 13: "ISLAND", 14: "BUS_OV",
          15: "BUS_UV", 16: "NP_IMBAL", 17: "OVERTEMP", 18: "NTC", 19: "FAN", 20: "K1_FB", 21: "KDC_FB", 22: "SS_AC",
          23: "BUS_RAMP", 24: "SS_DC", 25: "DISCHARGE", 26: "CAN_TIMEOUT", 27: "SELFTEST", 28: "ADDR",
          29: "TASK_OVERRUN", 30: "DC_OC", 31: "GRID_OV_FAST"}
FAULT_VI = {1: "Mat EPO_OK", 2: "Chot cung cat (qua dong +-190 A / qua ap 620 V nua bus / DESAT / driver)",
            3: "Qua dong tuc thoi phan mem", 4: "Qua tai dong hieu dung", 5: "Qua ap luoi", 6: "Thap ap luoi",
            7: "Qua tan", 8: "Thap tan", 9: "Mat can bang pha", 10: "Mat pha", 11: "Nguoc thu tu pha", 12: "Mat khoa pha",
            13: "Tach dao (ROCOF / nhay goc pha)", 14: "Qua ap bus", 15: "Thap ap bus", 16: "Lech diem giua",
            17: "Qua nhiet", 18: "NTC ho/chap", 19: "Quat hong", 20: "Tiep diem phu K1 sai", 21: "Tiep diem phu K3/K4 sai",
            22: "Nap mem AC loi", 23: "Nang bus loi", 24: "Nap mem DC loi", 25: "Xa bus loi", 26: "Mat lenh CAN",
            27: "Tu kiem / offset ADC loi", 28: "Dia chi DIP = 0", 29: "Tac vu treo", 30: "Qua dong DC",
            31: "Qua ap luoi tuc thoi"}
WARNS = {0: "TEMP_DERATE", 1: "GRID_NOT_OK", 2: "START_INHIBIT", 3: "LOAD_SLEW", 4: "CMD_RANGE", 5: "RESTART_WAIT",
         6: "I_LIMIT", 7: "HW_TRIP_GUESS_OC", 8: "HW_TRIP_GUESS_OV"}

# (ten, bit dau, do dai, co dau, he so, offset, don vi, ghi chu, bang gia tri)
def S(name, start, length, signed=False, factor=1, offset=0, unit="", note="", vt=None):
    return dict(name=name, start=start, len=length, signed=signed, factor=factor, offset=offset, unit=unit, note=note, vt=vt)

# (ten, ID goc, nguoi gui, chu ky ms, ghi chu, tin hieu)
MESSAGES = [
    ("Cmd", 0x100, "RB_STATION", 100, "Lenh tu bo dieu khien tram. Mat > 500 ms khi dang chay -> loi CAN_TIMEOUT.", [
        S("Run", 0, 1, note="1 = chay (khoi dong / giu chay), 0 = dung co xa"),
        S("FaultReset", 1, 1, note="suon len 0->1 xoa loi; chi co tac dung khi Run = 0"),
        S("Mode", 2, 2, note="chieu cong suat cho phep", vt=MODES),
        S("AliveCounter", 8, 4, note="phai doi sau moi ban tin"),
        S("VbusSet", 16, 16, factor=0.1, unit="V", note="0 = mac dinh 1100 V; kep trong 1050..1120 V"),
        S("PLimRect", 32, 16, factor=0.1, unit="kW", note="gioi han chinh luu; 0xFFFF = dinh muc"),
        S("PLimRegen", 48, 16, factor=0.1, unit="kW", note="gioi han tra luoi; 0xFFFF = dinh muc"),
    ]),
    ("Status", 0x180, "RB_ACDC", 50, "Trang thai mo-dun.", [
        S("State", 0, 8, vt=STATES),
        S("Ready", 8, 1, note="1 = tang DC/DC duoc phep mang tai"),
        S("PwmOn", 9, 1), S("GridOk", 10, 1), S("PllLock", 11, 1), S("EpoOk", 12, 1),
        S("HwTrip", 13, 1, note="chot bao ve cung dang cat"),
        S("Derating", 14, 1), S("StartInhibit", 15, 1, note="co lenh Run nhung chua du dieu kien / dang cho nguoi dien tro"),
        S("K1Cmd", 16, 1), S("K2Cmd", 17, 1), S("K3Cmd", 18, 1), S("K4Cmd", 19, 1), S("K5Cmd", 20, 1),
        S("K6Cmd", 21, 1, note="1 = ro-le xa hut = KHONG xa"),
        S("K1Aux", 22, 1), S("K3Aux", 23, 1), S("K4Aux", 24, 1),
        S("ModeAct", 25, 2, vt=MODES), S("CurLimit", 27, 1), S("WarnAny", 28, 1),
        S("LoadSlewWarn", 29, 1, note="tai DC doi nhanh hon 10 MW/s"),
        S("FirstFault", 32, 8, vt=FAULTS),
        S("AliveCounter", 40, 4), S("Addr", 44, 4),
        S("PAvail", 48, 16, factor=0.1, unit="kW", note="cong suat kha dung sau giam theo nhiet"),
    ]),
    ("MeasAC", 0x200, "RB_ACDC", 100, "So do phia luoi.", [
        S("Vll", 0, 16, factor=0.1, unit="V", note="ap day hieu dung trung binh 3 pha"),
        S("Irms", 16, 16, factor=0.1, unit="A", note="dong hieu dung trung binh 3 pha"),
        S("Freq", 32, 16, factor=0.01, unit="Hz"),
        S("Pac", 48, 16, signed=True, factor=0.01, unit="kW", note="duong = luoi -> bus (chinh luu)"),
    ]),
    ("MeasDC", 0x280, "RB_ACDC", 50, "So do phia DC.", [
        S("Vbus", 0, 16, factor=0.1, unit="V"),
        S("Vnp", 16, 16, signed=True, factor=0.1, unit="V", note="nua tren - nua duoi"),
        S("Vout", 32, 16, factor=0.1, unit="V", note="ap cong DC sau K3/K4"),
        S("Idc", 48, 16, signed=True, factor=0.1, unit="A", note="duong = ra tang DC/DC"),
    ]),
    ("MeasAux", 0x300, "RB_ACDC", 500, "Nhiet do, quat, cong suat phan khang.", [
        S("T1", 0, 8, offset=-40, unit="degC"), S("T2", 8, 8, offset=-40, unit="degC"), S("T3", 16, 8, offset=-40, unit="degC"),
        S("FanDuty", 24, 8, unit="%"),
        S("Qac", 32, 16, signed=True, factor=0.01, unit="kvar", note="duong = phat ra luoi"),
        S("Unbal", 48, 8, factor=0.5, unit="%", note="thanh phan thu tu nghich / thuan"),
        S("LoadSlewMax", 56, 8, unit="MW/s", note="doc cong suat tai cho phep (yeu cau 10b)"),
    ]),
    ("Fault", 0x380, "RB_ACDC", 200, "Bitmap loi (bit n = ma loi n) va canh bao. Gui ngay khi bitmap doi.", [
        S("FaultBits", 0, 32), S("WarnBits", 32, 16), S("FaultCount", 48, 8),
        S("StateAtFault", 56, 8, vt=STATES),
    ]),
    ("Vph", 0x400, "RB_ACDC", 200, "Ap tung pha.", [
        S("Va", 0, 16, factor=0.1, unit="V"), S("Vb", 16, 16, factor=0.1, unit="V"), S("Vc", 32, 16, factor=0.1, unit="V"),
        S("Rocof", 48, 16, signed=True, factor=0.01, unit="Hz/s"),
    ]),
    ("Iph", 0x480, "RB_ACDC", 200, "Dong tung pha.", [
        S("Ia", 0, 16, factor=0.1, unit="A"), S("Ib", 16, 16, factor=0.1, unit="A"), S("Ic", 32, 16, factor=0.1, unit="A"),
        S("IpkHold", 48, 16, factor=0.1, unit="A", note="dinh dong lon nhat tu lan xoa loi gan nhat"),
    ]),
    ("Info", 0x500, "RB_ACDC", 1000, "Phien ban va dinh muc.", [
        S("FwMajor", 0, 8), S("FwMinor", 8, 8), S("ProtoVer", 16, 8), S("AddrEcho", 24, 8),
        S("PRated", 32, 16, factor=0.1, unit="kW"), S("VbusNom", 48, 16, factor=0.1, unit="V"),
    ]),
]

def decode(msg_name, data):
    """Giai ma 8 byte theo bang (dung cho test)."""
    raw = int.from_bytes(bytes(data), "little")
    for (name, _id, _tx, _cyc, _note, sigs) in MESSAGES:
        if name == msg_name:
            out = {}
            for s in sigs:
                v = (raw >> s["start"]) & ((1 << s["len"]) - 1)
                if s["signed"] and v >> (s["len"] - 1): v -= 1 << s["len"]
                out[s["name"]] = v * s["factor"] + s["offset"]
            return out
    raise KeyError(msg_name)

def encode(msg_name, **vals):
    raw = 0
    for (name, _id, _tx, _cyc, _note, sigs) in MESSAGES:
        if name == msg_name:
            for s in sigs:
                if s["name"] in vals:
                    v = int(round((vals[s["name"]] - s["offset"]) / s["factor"])) & ((1 << s["len"]) - 1)
                    raw |= v << s["start"]
            return list(raw.to_bytes(8, "little"))
    raise KeyError(msg_name)

def msg_id(msg_name, addr):
    for m in MESSAGES:
        if m[0] == msg_name: return m[1] + addr
    raise KeyError(msg_name)

def gen_dbc(n_mod):
    L = ['VERSION "RB_ACDC 0.1"', "", "NS_ :", "", "BS_:", "", "BU_: RB_STATION " + " ".join("RB_ACDC_M%02d" % a for a in range(1, n_mod + 1)), ""]
    vals, cms, cyc = [], [], []
    for a in range(1, n_mod + 1):
        node = "RB_ACDC_M%02d" % a
        for (name, base, tx, cycle, note, sigs) in MESSAGES:
            mid = base + a
            sender = node if tx == "RB_ACDC" else tx
            recv = "RB_STATION" if tx == "RB_ACDC" else node
            L.append("BO_ %d RB_ACDC_%s_M%02d: 8 %s" % (mid, name, a, sender))
            for s in sigs:
                raw_max = (1 << s["len"]) - 1
                lo = (-(1 << (s["len"] - 1)) if s["signed"] else 0) * s["factor"] + s["offset"]
                hi = ((1 << (s["len"] - 1)) - 1 if s["signed"] else raw_max) * s["factor"] + s["offset"]
                L.append(' SG_ %s : %d|%d@1%s (%g,%g) [%g|%g] "%s" %s' % (
                    s["name"], s["start"], s["len"], "-" if s["signed"] else "+", s["factor"], s["offset"], lo, hi, s["unit"], recv))
                if s["vt"]:
                    vals.append("VAL_ %d %s %s ;" % (mid, s["name"], " ".join('%d "%s"' % (k, v) for k, v in sorted(s["vt"].items(), reverse=True))))
                if s["note"]:
                    cms.append('CM_ SG_ %d %s "%s";' % (mid, s["name"], s["note"]))
            L.append("")
            cms.append('CM_ BO_ %d "%s";' % (mid, note))
            cyc.append("BA_ \"GenMsgCycleTime\" BO_ %d %d;" % (mid, cycle))
    L += cms + [""]
    L += ['BA_DEF_ BO_ "GenMsgCycleTime" INT 0 10000;', 'BA_DEF_DEF_ "GenMsgCycleTime" 0;'] + cyc + [""] + vals + [""]
    return "\n".join(L)

def gen_md():
    L = ["# Bảng bản tin CAN — mô-đun AC/DC Red-Blue (giao thức v1)", "",
         "Sinh tự động từ `gen_dbc.py` — không sửa tay. Khung chuẩn 11 bit, 8 byte, Intel (byte thấp trước), tốc độ đề xuất 500 kbit/s.",
         "`n` = địa chỉ mô-đun đặt bằng DIP (1…15). Địa chỉ 0 (chưa đặt) không hợp lệ: mô-đun báo lỗi ADDR và không phát bản tin.", ""]
    for (name, base, tx, cycle, note, sigs) in MESSAGES:
        L += ["## RB_ACDC_%s — ID 0x%03X + n — %s, chu kỳ %d ms" % (name, base, "trạm → mô-đun" if tx != "RB_ACDC" else "mô-đun → trạm", cycle), "", note, "",
              "| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |", "|---|---|---|---|---|---|---|---|"]
        for s in sigs:
            n = s["note"]
            if s["vt"] and len(s["vt"]) <= 12: n = (n + "; " if n else "") + ", ".join("%d=%s" % kv for kv in sorted(s["vt"].items()))
            elif s["vt"]: n = (n + "; " if n else "") + "xem bảng mã lỗi"
            L.append("| %s | %d | %d | %s | %g | %g | %s | %s |" % (s["name"], s["start"], s["len"], "có" if s["signed"] else "không", s["factor"], s["offset"], s["unit"], n))
        L.append("")
    L += ["## Mã lỗi (FirstFault; bit n của FaultBits)", "", "| Mã | Tên | Ý nghĩa |", "|---|---|---|"]
    L += ["| %d | %s | %s |" % (k, FAULTS[k], FAULT_VI[k]) for k in sorted(FAULT_VI)]
    L += ["", "## Bit cảnh báo (WarnBits)", "", "| Bit | Tên |", "|---|---|"] + ["| %d | %s |" % kv for kv in sorted(WARNS.items())] + [""]
    return "\n".join(L)

if __name__ == "__main__":
    n = int(sys.argv[1]) if len(sys.argv) > 1 else 4
    here = os.path.dirname(os.path.abspath(__file__))
    open(os.path.join(here, "rb_acdc.dbc"), "w", encoding="utf-8", newline="\n").write(gen_dbc(n))
    open(os.path.join(here, "bang-ban-tin.md"), "w", encoding="utf-8", newline="\n").write(gen_md())
    print("da sinh rb_acdc.dbc (%d mo-dun) va bang-ban-tin.md" % n)
