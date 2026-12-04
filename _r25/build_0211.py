#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
build_0211.py — dựng payload 0x0211 (SendAdvStepInfoCmd, cmd=529) từ D:\\test\\test.flow
theo đúng StepAdvInfoToStruct (SqliteDataServer.cs:50963-52384) + packAdv (NetConnectHelper.cs:23962-24044).

Quy ước: in payload SAU `cmd` (cmd 2 byte in riêng), kèm chú thích từng trường và tổng = phép cộng.
Lưu: _r25\\golden-0211.hex
"""
import sqlite3, struct, tempfile, os, sys, json

sys.stdout.reconfigure(encoding="utf-8", errors="replace")

SRC = r"D:\test\test.flow"
OUT_DIR = os.path.dirname(os.path.abspath(__file__))
OUT_HEX = os.path.join(OUT_DIR, "golden-0211.hex")

# ---------- 1. đọc test.flow (bỏ 16 byte đầu: 'test.sda' + header) ----------
raw = open(SRC, "rb").read()
assert raw[4:12] == b"test.sda", "prefix la"
tmp = os.path.join(tempfile.gettempdir(), "r25_testflow.db")
open(tmp, "wb").write(raw[16:])
con = sqlite3.connect(tmp)
con.row_factory = sqlite3.Row
cur = con.cursor()

ch = dict(cur.execute("SELECT * FROM CHANNEL LIMIT 1").fetchone())
ver_row = cur.execute("SELECT VERSIONNUM, BTSVER FROM VERSION LIMIT 1").fetchone()
version = int(ver_row["VERSIONNUM"]) if ver_row and ver_row["VERSIONNUM"] is not None else -1
btsver = ver_row["BTSVER"] if ver_row else "?"
steps = [dict(r) for r in cur.execute("SELECT * FROM STEP ORDER BY STEPNUM").fetchall()]
dbcsig = [dict(r) for r in cur.execute("SELECT * FROM DBCSignals").fetchall()]
con.close()

GUID = ch["GUID"]
ADV = ch.get("ADVANCEDPARAMETERS") or ""
GLOB = ch.get("GLOBELPARAM") or ""


def adv_part(idx):
    """ADVANCEDPARAMETERS.Split(':')[idx] — CHANNEL property getters (34101-34227)."""
    parts = ADV.split(":")
    return parts[idx] if len(parts) > idx else ""


DCB_PROTECT = adv_part(0)          # DCBProtectParam  -> ApendBmsProtectData
CAN_CMD = adv_part(1)              # CANCmdParam      -> AdvancedItem type 2
LIMIT_FOLLOW = adv_part(2)         # LimitValueFolllow-> AdvancedItem type 5
PROTECT_ACTION = adv_part(6)       # ProtectAction    -> ProtetItem type 15
EX_CONST = adv_part(7)             # ExConstVariablePara (không dùng trong StepAdvInfoToStruct)

# ThirdPartyDevices: không có trong MongoDB SystemConfig -> SystemConfigParam default ("")
THIRD_PARTY = ""

def num(v):
    try:
        return float(v)
    except Exception:
        return None

# ---------- 2. ProtetItems, đúng thứ tự list.Add(...) trong StepAdvInfoToStruct ----------
protet = []   # (ProtetType, Opt, value, nguồn cột, ghi chú)

def add_if(col, ptype, opt, label=None):
    """if (!IsNullOrWhiteSpace(col) && double.TryParse(col)) -> 1 item."""
    v = ch.get(col)
    if v is not None and str(v).strip() != "":
        f = num(str(v).strip())
        if f is not None:
            protet.append((ptype, opt, f, col, label or ""))

# thứ tự code:
# MAXSUMCAP 16 Opt2 | MINSUMCAP 17 Opt1 | CVICONTRARY 18 | ThirdParty 33/34 | TOTALDELAYTIME 19
add_if("MAXSUMCAP", 16, 2)
add_if("MINSUMCAP", 17, 1)
# CVICONTRARY: split '/' -> 1 hoặc 2 giá trị (Opt 1 / Opt 1+2)
cvi = (ch.get("CVICONTRARY") or "")
if cvi.strip() != "":
    parts = cvi.split("/")
    if len(parts) == 1:
        f = num(parts[0])
        if f is not None:
            protet.append((18, 1, f, "CVICONTRARY", "1 giá trị"))
    elif len(parts) == 2:
        a, b = num(parts[0]), num(parts[1])
        if a is not None and b is not None:
            protet.append((18, 1, a, "CVICONTRARY", "2 giá trị[0]"))
            protet.append((18, 2, b, "CVICONTRARY", "2 giá trị[1]"))
# ThirdPartyDevices=="1": globalChillerFlowProtectTime -> 33 (4 giá trị), globalChillerTempProtectTime -> 34
if THIRD_PARTY == "1":
    if (ch.get("globalChillerFlowProtectTime") or "").strip():
        protet.append((33, 0, 1376774.0, "globalChillerFlowProtectTime", "hardcode"))
        protet.append((33, 0, 1376770.0, "globalChillerFlowProtectTime", "hardcode"))
        protet.append((33, 0, 0.03, "BTS.ini flowrange", "default 0.03"))
        protet.append((33, 0, num(ch["globalChillerFlowProtectTime"]) or 0.0, "globalChillerFlowProtectTime", ""))
    if (ch.get("globalChillerTempProtectTime") or "").strip():
        protet.append((34, 0, 1376773.0, "globalChillerTempProtectTime", "hardcode"))
        protet.append((34, 0, 1376777.0, "globalChillerTempProtectTime", "hardcode"))
        protet.append((34, 0, 1.0, "BTS.ini temprange", "default 1"))
        protet.append((34, 0, num(ch["globalChillerTempProtectTime"]) or 0.0, "globalChillerTempProtectTime", ""))
add_if("TOTALDELAYTIME", 19, 1)
# --- 6 giới hạn chính ---
add_if("VOLTAGELOWER", 2, 2, "<= ")
add_if("VOLTAGEUPPER", 1, 1, ">= ")
add_if("CURRENTLOWER", 4, 2, "<= ")
add_if("CURRENTUPPER", 3, 1, ">= ")
add_if("CHARGECAPACITANCE", 5, 1)
add_if("DISCHARGECAPACITANCE", 6, 1)
add_if("POWERLOWER", 8, 2, "<= ")
add_if("POWERUPPER", 7, 1, ">= ")
# UpperLimitOfCyclic... -> 22, 2 giá trị (Opt 1, Opt 1)
ulp = ch.get("UpperLimitOfCyclicChargeAndDischargeCapacity") or ""
if ulp.strip() != "":
    f = num(ulp)
    if f is not None:
        protet.append((22, 1, f, "UpperLimitOfCyclic...", "2 giá trị"))
        protet.append((22, 1, f, "UpperLimitOfCyclic...", "2 giá trị (lặp)"))
add_if("ConstantCurrentChargingVoltageProtection", 23, 0)
add_if("ConstantCurrentDischargeVoltageProtection", 24, 0)
add_if("ConstantVoltageChargingCurrentProtection", 25, 0)
add_if("StandbyVoltageCannotDropProtection", 32, 1)
add_if("StandbyVoltageCannotUpperProtection", 40, 1)
add_if("TEMPLOWER", 10, 2, "<= ")
# ProtectAction -> 15 Opt 0, value 0/1/2 (LanguageType=0 -> '截止' không dịch; nhánh 2-Chinese = 1.0)
if PROTECT_ACTION.strip() != "":
    pa = PROTECT_ACTION.strip()
    if pa in ("保护", "Protect"):
        pv = 0.0
    elif pa in ("截止", "End"):
        pv = 1.0
    elif pa in ("不保护", "Unprotected board"):
        pv = 2.0
    else:
        pv = 2.0
    protet.append((15, 0, pv, "ADVANCEDPARAMETERS[6]", f"ProtectAction={pa!r}"))
add_if("TEMPUPPER", 9, 1)
# CHANGERCAPPROTEC/DISCHANGERCAPPROTEC 11/12 (3 giá trị), CHANGERCAPDELTAPROTEC/DISCHANGERCAPDELTAPROTEC 13/14 (2)
for col, ptype, n in (("CHANGERCAPPROTEC", 11, 3), ("DISCHANGERCAPPROTEC", 12, 3),
                      ("CHANGERCAPDELTAPROTEC", 13, 2), ("DISCHANGERCAPDELTAPROTEC", 14, 2)):
    v = ch.get(col) or ""
    if v.strip() != "":
        parts = v.split("/")
        if len(parts) >= n:
            fs = [num(x) for x in parts[:n]]
            if all(f is not None for f in fs):
                for k, f in enumerate(fs):
                    protet.append((ptype, 0, f, col, f"phần tử {k}"))
# FillingRatioUpper/Lower -> 21 (2 giá trị, cả hai phải có)
fu, fl = (ch.get("FillingRatioUpper") or ""), (ch.get("FillingRatioLower") or "")
if fu.strip() != "" and fl.strip() != "":
    a, b = num(fu), num(fl)
    if a is not None and b is not None:
        protet.append((21, 0, a, "FillingRatioUpper", ""))
        protet.append((21, 0, b, "FillingRatioLower", ""))
# ReferenceCycle/ContinuousChangesNum/RateOfChange -> 20 (3 giá trị)
rc, cn, rv = (ch.get("ReferenceCycle") or ""), (ch.get("ContinuousChangesNum") or ""), (ch.get("RateOfChange") or "")
if rc.strip() != "" and cn.strip() != "" and rv.strip() != "":
    a, b, c = num(rc), num(cn), num(rv)
    if a is not None and b is not None and c is not None:
        protet.append((20, 0, a, "ReferenceCycle", ""))
        protet.append((20, 0, b, "ContinuousChangesNum", ""))
        protet.append((20, 0, c, "RateOfChange", ""))
# AUX*
add_if("AUXVOLTAGELOWER", 33, 2)
add_if("AUXVOLTAGEUPPER", 32, 1)
add_if("AUXTEMPLOWER", 35, 2)
add_if("AUXTEMPUPPER", 34, 1)
add_if("AUXVOLTAGEDIFF", 36, 1)
# ApendBmsProtectData(list, info.DCBProtectParam, ...): DCBProtectParam = ADVANCEDPARAMETERS.split(':')[0]
bms_items = []
if DCB_PROTECT.strip() != "":
    for seg in DCB_PROTECT.split("/"):
        f = seg.split("|")
        if len(f) >= 5:
            bms_items.append({"raw": seg, "fields": f})

# ---------- 3. RecordItems ----------
records = []
def add_records(col, base_type):
    v = ch.get(col) or ""
    if v.strip() == "":
        return
    parts = v.split("/")
    if len(parts) != 3:
        return
    for k in range(3):
        f = num(parts[k])
        if f is not None and parts[k].strip() != "":
            records.append((base_type + k, f, col, f"phần tử {k}"))
add_records("ALLRECORDCOND", 1)       # 1,2,3
add_records("ALLAUXRECORDCOND", 4)    # 4,5,6

# ---------- 4. AdvancedItems ----------
advanced = []   # (AdvancedType, datas bytes, nguồn)
# (a) PLATVOLTS -> type 1
plat = (ch.get("PLATVOLTS") or "")
if plat.strip() != "":
    parts = plat.split("/")
    if len(parts) == 3:
        datas = bytearray()
        err = num(ch.get("PLATVOLTERR") or "0") or 0.0
        datas += struct.pack("<d", err)
        cnt = 0
        for p in parts:
            f = num(p)
            if f is not None:
                datas += struct.pack("<d", f)
                cnt += 1
        if cnt > 0:
            advanced.append((1, bytes([cnt]) + bytes(datas), "PLATVOLTS"))

# (b) CANCmdParam -> type 2 (bỏ qua nếu rỗng; test.flow rỗng)
if CAN_CMD.strip() != "":
    advanced.append((2, b"", f"CANCmdParam={CAN_CMD!r} (CHƯA dựng chi tiết)"))

# (c) ApendGlobelParam(list3, info.GLOBELPARAM) -> type 3
def apend_globel_param(glob):
    if glob.strip() == "":
        return None
    parts = glob.split("/")
    lst = bytearray()
    b = 0
    for text in parts:
        a3 = text.split("|")
        if len(a3) >= 4 and a3[0] == "D":
            r = 0
            try:
                r = int(a3[2])
            except Exception:
                r = 0
            lst.append(r)
            arr4 = bytearray(40)
            bb = a3[3].encode("utf-8", errors="replace")
            arr4[: min(len(bb), 40)] = bb[:40]
            lst += arr4
            b += 1
    if len(lst) >= 40:
        return bytes([b]) + bytes(lst)
    return None

gp = apend_globel_param(GLOB)
if gp:
    advanced.append((3, gp, f"GLOBELPARAM={GLOB!r}"))

# (d) LimitValueFolllow -> type 5 (rỗng)
# (e) GlobalMatrix -> type 6 (rỗng)
# (f) TripartiteEquipment -> type 7 (ThirdPartyDevices!="1" -> vẫn chạy nhánh else; chỉ có nếu STEP.TripartiteEquipment/STEPNAME 71/72 có dữ liệu)
tri_steps = [s for s in steps if (s.get("TripartiteEquipment") or "").strip() or s.get("STEPNAME") in (71, 72)]
if tri_steps:
    advanced.append((7, b"", f"TripartiteEquipment: {len(tri_steps)} bước (CHƯA dựng chi tiết)"))

# ---------- 5. đóng gói (packAdv) ----------
out = bytearray()
log = []

def emit(name, data, note=""):
    out.extend(data)
    log.append((name, len(data), bytes(data), note))

emit("cmd", struct.pack("<h", 529), "short 529 = 0x0211")
guid_b = GUID.encode("utf-8")
g40 = bytearray(40); g40[: min(len(guid_b), 40)] = guid_b[:40]
emit("stepGuid[40]", g40, f"UTF-8 '{GUID}' + {40-len(guid_b)} zero")
emit("ProtetItemCount", bytes([len(protet)]), "")
for i, (ptype, opt, val, col, note) in enumerate(protet):
    emit(f"P[{i}] ProtetType", struct.pack("<i", ptype), f"{col} {note}")
    emit(f"  P[{i}] count", b"\x01", "")
    emit(f"  P[{i}] Opt", bytes([opt]), "")
    emit(f"  P[{i}] value(f64)", struct.pack("<d", val), f"{val}")
emit("RecordItemCount", bytes([len(records)]), "")
for i, (rtype, val, col, note) in enumerate(records):
    emit(f"R[{i}] RecordType", bytes([rtype]), f"{col} {note}")
    emit(f"  R[{i}] value(f64)", struct.pack("<d", val), f"{val}")
emit("AdvancedItemCount", bytes([len(advanced)]), "")
for i, (atype, datas, note) in enumerate(advanced):
    emit(f"A[{i}] AdvancedType", bytes([atype]), note)
    emit(f"  A[{i}] len(i32)", struct.pack("<i", len(datas)), "")
    emit(f"  A[{i}] datas", datas, "")

total = len(out)
print(f"# build_0211.py — test.flow GUID={GUID} version={version} ADV={ADV!r} GLOB={GLOB!r}")
print(f"# DCBProtectParam={DCB_PROTECT!r} -> ApendBmsProtectData: {len(bms_items)} item")
print()
for name, n, data, note in log:
    h = data.hex(" ").upper()
    print(f"{name:<26} {n:>3}B  {h}" + (f"   ; {note}" if note else ""))
print()
print(f"# TỔNG payload sau cmd = {' + '.join(str(n) for _, n, _, _ in log[1:])} = {total - 2} B")
print(f"# TỔNG cả cmd           = 2 + {total - 2} = {total} B")
print(f"# ProtetItems={len(protet)} RecordItems={len(records)} AdvancedItems={len(advanced)}")

with open(OUT_HEX, "w", encoding="utf-8") as f:
    f.write(f"# golden-0211.hex — payload 0x0211 (cmd=529) từ {SRC}\n")
    f.write(f"# GUID={GUID}\n")
    f.write(f"# payload sau cmd = {total - 2} B ; cả cmd = {total} B\n")
    f.write("# cmd riêng: 11 02\n")
    f.write("\n".join(f"{name:<26}|{n:>3}|{data.hex(' ').upper()}|{note}" for name, n, data, note in log) + "\n")
print(f"\n# saved: {OUT_HEX}")
