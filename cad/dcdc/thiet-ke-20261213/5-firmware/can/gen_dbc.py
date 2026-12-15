"""gen_dbc.py - sinh file DBC va bang ban tin Markdown cho kenh DC/DC cua Red-Blue tu MOT bang dinh nghia.
Chay:  python gen_dbc.py [so_kenh=4]   -> rb_dcdc.dbc, bang-ban-tin.md
Bang MESSAGES cung duoc test/ nap de doi chieu voi ma C (dcd_can.c).
DE XUAT - cho anh Hoai duyet. ID = goc cua AC->DC + 0x10 + m (m = dia chi kenh 1..15), theo 0-he-thong/01-giao-dien.md.
Tat ca tin hieu: Intel (byte thap truoc), khung chuan 11 bit, 8 byte, 500 kbit/s, chung duong voi AC->DC."""
import os, sys

STATES = {0: "INIT", 1: "STANDBY", 2: "PRECHG_BUS", 3: "STANDBY_BUS", 4: "PRECHG_PACK", 5: "CONNECTED", 6: "RUN",
          7: "STOPPING", 8: "DISCONNECT", 9: "DISCHARGE", 10: "FAULT"}
MODES = {0: "IDLE", 1: "CC", 2: "CV", 3: "CP"}
FAULTS = {0: "NONE", 1: "EPO", 2: "HW_TRIP", 3: "SW_OC", 4: "OUT_OC", 5: "PACK_SHORT", 6: "PACK_OV", 7: "PACK_UV",
          8: "REVERSE", 9: "BUS_OV", 10: "BUS_UV", 11: "NP_IMBAL", 12: "OVERTEMP", 13: "NTC", 14: "INTERLOCK", 15: "KPOS_FB",
          16: "KNEG_FB", 17: "PRECHG", 18: "PACK_WINDOW", 19: "CAN_TIMEOUT", 20: "SENSOR_I", 21: "SENSOR_V",
          22: "PH_IMBAL", 23: "SELFTEST", 24: "I_NOT_OFF", 25: "TASK_OVERRUN", 26: "WELD", 27: "OVERLOAD", 28: "DISCHARGE",
          29: "BUS_NOT_READY", 30: "KB_FB", 31: "PRECHG_BUS"}
FAULT_VI = {1: "Mất EPO_OK (dừng khẩn): khoá xung rồi mở rơ-le ngay", 2: "Chốt cứng cắt (quá dòng / quá áp / driver)",
            3: "Quá dòng cuộn cảm tức thời (phần mềm)", 4: "Quá dòng ra pack", 5: "Ngắn mạch phía pack (áp ra sụp)",
            6: "Quá áp pack", 7: "Thấp áp pack", 8: "Pack ngược cực", 9: "Quá áp bus", 10: "Thấp áp bus / bus không còn cao hơn pack",
            11: "Lệch điểm giữa (hai nửa bus hoặc hai nửa tụ ra)", 12: "Quá nhiệt", 13: "NTC hở/chập", 14: "Khoá liên động đầu nối pack hở khi đang nối",
            15: "Tiếp điểm phụ KP+ sai", 16: "Tiếp điểm phụ KP− sai", 17: "Tiền nạp phía pack lỗi", 18: "Áp pack ngoài cửa sổ Lim trước khi đóng",
            19: "Mất lệnh CAN", 20: "Cảm biến dòng không khớp nhau", 21: "Cảm biến áp không khớp", 22: "Lệch dòng giữa các nhánh",
            23: "Tự kiểm / offset ADC lỗi, hoặc địa chỉ DIP = 0", 24: "Đã khoá xung mà dòng không tắt (nghi van chập): mở contactor ngay, cấm chạy lại", 25: "Tác vụ treo", 26: "Nghi dính tiếp điểm (kiểm bằng điện áp)",
            27: "Quá tải kéo dài", 28: "Xả tụ lỗi", 29: "Không còn mô-đun AC→DC nào Ready khi đang nối pack",
            30: "Tiếp điểm phụ KB sai", 31: "Nạp mềm tụ vào lỗi"}
WARNS = {0: "TEMP_DERATE", 1: "BUS_NOT_READY", 2: "START_INHIBIT", 3: "NO_LIMITS", 4: "CMD_RANGE", 5: "RESTART_WAIT",
         6: "FAN_FAIL", 7: "FF_LOST_SEEN", 8: "ACDC_LOST", 9: "BUS_DERATE", 10: "OPEN_LOADED", 11: "SENSOR_BUS",
         12: "SHARE_MISMATCH", 13: "HW_OC", 14: "HW_OV", 15: "HW_DRV"}


def S(name, start, length, signed=False, factor=1, offset=0, unit="", note="", vt=None):
    return dict(name=name, start=start, length=length, signed=signed, factor=factor, offset=offset, unit=unit, note=note, vt=vt)


def B(name, bit, note=""):
    return S(name, bit, 1, note=note)

# (ten, ID goc, nut phat, chu ky ms, mo ta, tin hieu)
MESSAGES = [
    ("Cmd", 0x110, "STATION", 20, "Lệnh của trạm. Mất hoặc AliveCounter đứng yên > 200 ms khi đang nối pack → hạ dòng về 0, khoá xung, mở KP, lỗi CAN_TIMEOUT.", [
        B("Run", 0, "1 = nạp mềm tụ vào, đóng KB; 0 = dừng hẳn, mở KB"),
        B("FaultReset", 1, "sườn lên, chỉ nhận khi Run = 0"),
        B("Connect", 2, "1 = nối pack (đóng KP−, KP+)"),
        B("PrechgMode", 3, "0 = mô-đun tự khớp áp rồi đóng; 1 = pack tự tiền nạp (đóng ở 0 V)"),
        S("Mode", 4, 3, vt=MODES, note="0 = nghỉ (khoá xung). Mọi giới hạn I / V / P luôn hiệu lực ở cả 3 chế độ"),
        B("EnergyClr", 7, "sườn lên: xoá bộ đếm Ah / kWh"),
        S("AliveCounter", 8, 4, note="trạm tăng mỗi khung"),
        S("ISet", 16, 16, True, 0.01, 0, "A", "dương = sạc. CC / CV: dòng đích; CP: trần |dòng| (0 = không giới hạn thêm)"),
        S("VSet", 32, 16, False, 0.1, 0, "V", "áp đích CV của chiều đang chạy (0 = chỉ dùng cửa sổ Lim)"),
        S("PSet", 48, 16, True, 0.01, 0, "kW", "CP: công suất đích có dấu; CC / CV: trần |công suất| (0 = định mức)"),
    ]),
    ("Status", 0x190, "RB_DCDC", 50, "Trạng thái kênh.", [
        S("State", 0, 4, vt=STATES), S("AliveCounter", 4, 4),
        B("Ready", 8, "1 = đang RUN, nhận lệnh dòng"), B("PwmOn", 9), B("EpoOk", 10), B("HwTrip", 11),
        B("Derating", 12, "đang giảm theo nhiệt hoặc theo áp bus"), B("SlewLow", 13, "1 = đang dùng dốc thấp hơn 10 MW/s"),
        B("LimValid", 14, "đã nhận bản tin Lim"), B("BusReady", 15, "bus đủ áp và có mô-đun AC→DC Ready"),
        B("LimCV", 16, "khâu đang giới hạn: áp"), B("LimCP", 17, "công suất"), B("LimI", 18, "dòng (Lim / định mức / nhiệt / áp bus)"),
        B("LimSlew", 19, "dốc công suất"), B("LimBus", 20, "dự trữ"), B("LimZero", 21, "đang ép về 0"), B("LimTemp", 22, "giảm theo nhiệt hoặc mất quạt"),
        B("Lockout", 23, "1 = có lỗi cấm chạy lại (dính tiếp điểm / dòng không tắt): FaultReset không xoá, phải tắt nguồn điều khiển sau khi sửa"),
        B("KbCmd", 24), B("KbpCmd", 25), B("KpPosCmd", 26), B("KpNegCmd", 27), B("KbAux", 28), B("KpPosAux", 29), B("KpNegAux", 30),
        S("FirstFault", 32, 8, vt=FAULTS, note="mã lỗi đầu tiên"),
        S("Addr", 40, 4), S("ModeAct", 44, 3, vt=MODES),
        S("PAvail", 48, 16, False, 0.01, 0, "kW", "công suất khả dụng sau giảm theo nhiệt"),
    ]),
    ("Meas", 0x210, "RB_DCDC", 20, "Số đo chính. PBus là số đối chiếu cho cảm biến dòng DC của AC→DC (D-10).", [
        S("VPack", 0, 16, True, 0.1, 0, "V", "áp tại cọc pack (phía pack của KP), có dấu"),
        S("IPack", 16, 16, True, 0.01, 0, "A", "dương = sạc"),
        S("VBus", 32, 16, False, 0.1, 0, "V", "áp tụ vào (sau KB)"),
        S("PBus", 48, 16, True, 0.01, 0, "kW", "công suất lấy từ bus, dương = sạc pack"),
    ]),
    ("Meas2", 0x290, "RB_DCDC", 100, "Số đo phụ.", [
        S("VOut", 0, 16, False, 0.1, 0, "V", "áp tụ ra (phía bộ biến đổi của KP)"),
        S("VBusIn", 16, 16, False, 0.1, 0, "V", "áp bus trước KB (kênh đo riêng, hoặc số AC→DC báo)"),
        S("IL1", 32, 8, True, 2, 0, "A", "dòng cuộn cảm LA, 2 A / bước (±254 A)"), S("IL2", 40, 8, True, 2, 0, "A", "dòng cuộn cảm LB"),
        S("IL3", 48, 8, True, 2, 0, "A", "dự trữ"), S("IL4", 56, 8, True, 2, 0, "A", "dự trữ"),
    ]),
    ("MeasAux", 0x310, "RB_DCDC", 500, "Nhiệt độ, quạt.", [
        S("T1", 0, 8, False, 1, -40, "degC"), S("T2", 8, 8, False, 1, -40, "degC"), S("T3", 16, 8, False, 1, -40, "degC"),
        S("TMax", 24, 8, False, 1, -40, "degC"), S("FanDuty", 32, 8, False, 1, 0, "%"), S("FanRpm", 40, 16, False, 1, 0, "rpm"),
    ]),
    ("Fault", 0x390, "RB_DCDC", 200, "Lỗi và cảnh báo. Gửi ngay khi có thay đổi.", [
        S("FaultBits", 0, 32, note="bit n = mã lỗi n; gồm cả lỗi không khẩn cấp đang hạ dòng theo dốc (chưa khoá xung)"), S("WarnBits", 32, 16, note="bit n = cảnh báo n"),
        S("FaultCount", 48, 8), S("StateAtFault", 56, 8, vt=STATES),
    ]),
    ("Lim", 0x410, "STATION", 100, "Ngưỡng theo pack đang test (trạm đặt từ hồ sơ pack / BMS). Đang nối pack: chỉ nhận giá trị chặt hơn. Mất > 1 s: giữ ngưỡng cuối + cảnh báo.", [
        S("VMax", 0, 16, False, 0.1, 0, "V"), S("VMin", 16, 16, False, 0.1, 0, "V"),
        S("IChgMax", 32, 16, False, 0.1, 0, "A"), S("IDisMax", 48, 16, False, 0.1, 0, "A"),
    ]),
    ("Energy", 0x490, "RB_DCDC", 100, "Ah và kWh tích luỹ từ lần xoá gần nhất (bão hoà ở 655,35).", [
        S("AhChg", 0, 16, False, 0.01, 0, "Ah"), S("AhDis", 16, 16, False, 0.01, 0, "Ah"),
        S("KWhChg", 32, 16, False, 0.01, 0, "kWh"), S("KWhDis", 48, 16, False, 0.01, 0, "kWh"),
    ]),
    ("Info", 0x510, "RB_DCDC", 1000, "Phiên bản và định mức.", [
        S("FwMajor", 0, 8), S("FwMinor", 8, 8), S("ProtoVer", 16, 8), S("NPh", 24, 4, note="số cuộn cảm"),
        S("Topo", 28, 4, vt={0: "PAR", 1: "STK"}), S("IRated", 32, 16, False, 0.1, 0, "A"),
        S("PRated", 48, 8, False, 1, 0, "kW"), S("VPackMax", 56, 8, False, 10, 0, "V"),
    ]),
    ("Diag", 0x710, "RB_DCDC", 100, "Chẩn đoán. Gửi ngay khi SlewLimit đổi.", [
        S("SlewLimit", 0, 16, False, 0.01, 0, "MW/s", "dốc công suất kênh đang áp dụng"),
        S("NReady", 16, 4, note="số mô-đun AC→DC kênh này đang thấy Ready"), B("FfLostAny", 20), B("DiagLostAny", 21),
        S("OpenLoadedCnt", 24, 8, note="số lần mở KP khi dòng chưa về 0"),
        S("VMidBus", 32, 8, True, 1, 0, "V", "nửa bus trên − nửa dưới"), S("VMidOut", 40, 8, True, 1, 0, "V", "nửa tụ ra trên − dưới"),
        S("IPeakHold", 48, 8, False, 1, 0, "A", "đỉnh dòng cuộn cảm từ lần xoá lỗi gần nhất"), S("SeqPhase", 56, 8),
    ]),
]
RESERVED = [("ParReq", 0x590, "trạm → kênh: đọc / ghi / lưu tham số (CHƯA làm)"), ("ParRsp", 0x610, "kênh → trạm (CHƯA làm)")]

# ban tin cua mo-dun AC->DC ma kenh DC/DC NGHE (khong phat). Phai khop cad/acdc-pfc/.../5-firmware/can/gen_dbc.py
ACDC_RX = [
    ("Status", 0x180, [S("Ready", 8, 1), S("PAvail", 48, 16, False, 0.1, 0, "kW")]),
    ("MeasDC", 0x280, [S("Vbus", 0, 16, False, 0.1, 0, "V")]),
    ("Diag", 0x700, [S("SlewLimit", 32, 16, False, 0.1, 0, "MW/s"), S("FfLost", 48, 1)]),
]


def _find(name, table=None):
    for m in (table or MESSAGES):
        if m[0] == name: return m
    raise KeyError(name)


def _dec(sigs, data):
    raw64 = int.from_bytes(bytes(data), "little"); out = {}
    for s in sigs:
        r = (raw64 >> s["start"]) & ((1 << s["length"]) - 1)
        if s["signed"] and r >= 1 << (s["length"] - 1): r -= 1 << s["length"]
        out[s["name"]] = r * s["factor"] + s["offset"]
    return out


def _enc(sigs, vals):
    raw64 = 0
    for s in sigs:
        if s["name"] not in vals: continue
        r = int(round((vals[s["name"]] - s["offset"]) / s["factor"]))
        lo, hi = (-(1 << (s["length"] - 1)), (1 << (s["length"] - 1)) - 1) if s["signed"] else (0, (1 << s["length"]) - 1)
        r = max(lo, min(hi, r))
        raw64 |= (r & ((1 << s["length"]) - 1)) << s["start"]
    return raw64.to_bytes(8, "little")


def decode(msg_name, data): return _dec(_find(msg_name)[5], data)
def encode(msg_name, **vals): return _enc(_find(msg_name)[5], vals)
def msg_id(msg_name, addr): return _find(msg_name)[1] + addr
def acdc_encode(msg_name, **vals): return _enc(_find(msg_name, ACDC_RX)[2], vals)
def acdc_id(msg_name, n): return _find(msg_name, ACDC_RX)[1] + n


def gen_dbc(n_ch):
    L = ['VERSION ""', "", "NS_ :", "", "BS_:", "", "BU_: STATION " + " ".join("RB_DCDC_%d" % m for m in range(1, n_ch + 1)), ""]
    vals = []
    for m in range(1, n_ch + 1):
        for name, base, tx, cyc, desc, sigs in MESSAGES:
            node = "STATION" if tx == "STATION" else "RB_DCDC_%d" % m
            rx = "RB_DCDC_%d" % m if tx == "STATION" else "STATION"
            L.append("BO_ %d RB_DCDC%d_%s: 8 %s" % (base + m, m, name, node))
            for s in sigs:
                L.append(' SG_ %s : %d|%d@1%s (%g,%g) [0|0] "%s" %s' % (s["name"], s["start"], s["length"], "-" if s["signed"] else "+",
                                                                         s["factor"], s["offset"], s["unit"], rx))
                if s["vt"]: vals.append("VAL_ %d %s %s ;" % (base + m, s["name"], " ".join('%d "%s"' % kv for kv in sorted(s["vt"].items()))))
            L.append("")
    for m in range(1, n_ch + 1):
        for name, base, tx, cyc, desc, sigs in MESSAGES:
            L.append('BA_ "GenMsgCycleTime" BO_ %d %d;' % (base + m, cyc))
    L = L[:-0 or None]
    hdr = ['BA_DEF_ BO_ "GenMsgCycleTime" INT 0 10000;', 'BA_DEF_DEF_ "GenMsgCycleTime" 0;']
    i = next(k for k, x in enumerate(L) if x.startswith("BA_ "))
    return "\n".join(L[:i] + hdr + L[i:] + vals) + "\n"


def gen_md():
    L = ["# Bảng bản tin CAN của kênh DC→DC (giao thức v1) — ĐỀ XUẤT, chờ anh Hoài duyệt", "",
         "Tự sinh bởi `gen_dbc.py` — không sửa tay. Mã C tương ứng: `src/core/dcd_can.c`; test đối chiếu: `test/test_can.py`.", "",
         "- CAN chuẩn 11 bit, 8 byte, Intel (byte thấp trước), 500 kbit/s, **chung đường với mô-đun AC→DC**.",
         "- ID = gốc + m, với m = địa chỉ kênh 1…15 (công tắc DIP; m = 0 không hợp lệ: báo lỗi, không phát). Gốc = gốc của AC→DC + 0x10 nên không trùng AC→DC (gốc + n).",
         "- Kênh **nghe** trực tiếp (không phát) ba bản tin của mọi mô-đun AC→DC: `Status` 0x180 + n (`Ready`, `PAvail`), `MeasDC` 0x280 + n (`Vbus`), `Diag` 0x700 + n (`SlewLimit`, `FfLost`).",
         "- Không dùng ID hay tên tín hiệu của hãng nào khác.", ""]
    L += ["| Bản tin | ID | Chiều | Chu kỳ | Nội dung |", "|---|---|---|---|---|"]
    for name, base, tx, cyc, desc, sigs in MESSAGES:
        L.append("| `RB_DCDC_%s` | 0x%03X + m | %s | %d ms | %s |" % (name, base, "trạm → kênh" if tx == "STATION" else "kênh → trạm", cyc, desc))
    for name, base, desc in RESERVED:
        L.append("| `RB_DCDC_%s` | 0x%03X + m | — | — | Để dành: %s |" % (name, base, desc))
    for name, base, tx, cyc, desc, sigs in MESSAGES:
        L += ["", "## RB_DCDC_%s (0x%03X + m, %d ms)" % (name, base, cyc), "", desc, "",
              "| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |", "|---|---|---|---|---|---|---|---|"]
        for s in sigs:
            note = s["note"]
            if s["vt"] and len(s["vt"]) <= 12: note = (note + " — " if note else "") + ", ".join("%d = %s" % kv for kv in sorted(s["vt"].items()))
            elif s["vt"]: note = (note + " — " if note else "") + "xem bảng mã lỗi"
            L.append("| %s | %d | %d | %s | %g | %g | %s | %s |" % (s["name"], s["start"], s["length"], "có" if s["signed"] else "không",
                                                                 s["factor"], s["offset"], s["unit"], note))
    L += ["", "## Mã lỗi (FaultBits bit n, FirstFault = n)", "", "| n | Tên | Ý nghĩa |", "|---|---|---|"]
    L += ["| %d | %s | %s |" % (k, FAULTS[k], FAULT_VI[k]) for k in sorted(FAULT_VI)]
    L += ["", "## Cảnh báo (WarnBits bit n)", "", ", ".join("%d = %s" % kv for kv in sorted(WARNS.items())), ""]
    return "\n".join(L)


if __name__ == "__main__":
    n = int(sys.argv[1]) if len(sys.argv) > 1 else 4
    here = os.path.dirname(os.path.abspath(__file__))
    open(os.path.join(here, "rb_dcdc.dbc"), "w", encoding="utf-8", newline="\n").write(gen_dbc(n))
    open(os.path.join(here, "bang-ban-tin.md"), "w", encoding="utf-8", newline="\n").write(gen_md())
    print("da sinh rb_dcdc.dbc (%d kenh) va bang-ban-tin.md" % n)
