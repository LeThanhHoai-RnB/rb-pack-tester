#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Parse DBC VF3 -> bang 28 ID BMS + tin hieu -> CSV (khong dung thu vien ngoai)."""
import re, csv, json, os

DBC = r"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc"
OUT_CSV = os.path.join(os.path.dirname(os.path.abspath(__file__)), "bms_28_id.csv")
OUT_JSON = os.path.join(os.path.dirname(os.path.abspath(__file__)), "bms_signals.json")

# 15 ID chinh (fast + slow) theo khao sat
KEY_IDS = {0x125, 0x126, 0x174, 0x205, 0x206, 0x209, 0x245,
           0x176, 0x177, 0x214, 0x215, 0x216, 0x218, 0x375, 0x5E0}
# cac ID bo tro (100-1000ms)
AUX_IDS = {0x225, 0x248, 0x249, 0x305, 0x330, 0x332, 0x455, 0x493, 0x513,
           0x5E1, 0x5E2, 0x5E3, 0x5E4, 0x613, 0x693}

msgs = {}   # id -> {name, dlc, tx, signals:[...]}
cur = None
with open(DBC, "r", encoding="utf-8", errors="replace") as f:
    for line in f:
        line = line.rstrip("\n")
        m = re.match(r'BO_\s+(\d+)\s+(\S+)\s*:\s*(\d+)\s+(\S+)', line)
        if m:
            mid = int(m.group(1))
            cur = {"id": mid, "name": m.group(2), "dlc": int(m.group(3)),
                   "tx": m.group(4), "signals": []}
            msgs[mid] = cur
            continue
        m = re.match(r'\s*SG_\s+(\S+)\s*:\s*(\d+)\|(\d+)@([01])([+-])\s*\(([^,]+),([^)]+)\)\s*\[([^|]*)\|([^\]]*)\]\s*"([^"]*)"\s*(.*)', line)
        if m and cur is not None:
            cur["signals"].append({
                "name": m.group(1), "startbit": int(m.group(2)), "len": int(m.group(3)),
                "byteorder": "BE" if m.group(4) == "0" else "LE",
                "sign": m.group(5), "factor": float(m.group(6)), "offset": float(m.group(7)),
                "min": m.group(8).strip(), "max": m.group(9).strip(), "unit": m.group(10)
            })

# viet CSV (chi KEY_IDS de gon, AUX_IDS them vao muc rieng)
rows = []
for mid in sorted(KEY_IDS):
    if mid not in msgs:
        continue
    mg = msgs[mid]
    for s in mg["signals"]:
        rows.append([f"0x{mid:X}", mid, mg["name"], mg["dlc"],
                     s["name"], s["startbit"], s["len"], s["byteorder"], s["sign"],
                     s["factor"], s["offset"], s["min"], s["max"], s["unit"]])

with open(OUT_CSV, "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f)
    w.writerow(["hex_id","dec_id","msg_name","dlc","signal","startbit","len",
                "byteorder","sign","factor","offset","min","max","unit"])
    w.writerows(rows)

# JSON full (KEY + AUX)
out = {"key": {}, "aux": {}}
for mid in sorted(KEY_IDS):
    if mid in msgs:
        out["key"][f"0x{mid:X}"] = msgs[mid]
for mid in sorted(AUX_IDS):
    if mid in msgs:
        out["aux"][f"0x{mid:X}"] = msgs[mid]
with open(OUT_JSON, "w", encoding="utf-8") as f:
    json.dump(out, f, ensure_ascii=False, indent=2)

print("CSV  :", OUT_CSV, f"({len(rows)} dong)")
print("JSON :", OUT_JSON)
print("key ids:", len(out["key"]), "| aux ids:", len(out["aux"]))
for mid in sorted(KEY_IDS):
    if mid in msgs:
        print(f"  0x{mid:X} {msgs[mid]['name']:<28} dlc={msgs[mid]['dlc']} sigs={len(msgs[mid]['signals'])}")
