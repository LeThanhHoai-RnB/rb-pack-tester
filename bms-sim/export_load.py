#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Xuat 15 frame BMS ra 2 file de nap vao tool CAN (ZCANPRO / CANTest / script)."""
import os
from bms_sim import FRAMES, build_frame

FAST = {0x125, 0x126, 0x174, 0x205, 0x206, 0x209, 0x245}
SLOW = {0x176, 0x177, 0x214, 0x215, 0x216, 0x218, 0x375, 0x5E0}
BASE = os.path.dirname(os.path.abspath(__file__))

# 1) Load file: id, cycle_ms, hex (de nap vao tool CAN)
load_lines = ["# id, cycle_ms, data_hex (8 byte classic CAN, 500K)"]
# 2) Signal value file (human-readable)
sig_lines = []

for (name, mid, sigs) in FRAMES:
    period = 20 if mid in FAST else 50
    _, payload = build_frame((name, mid, sigs), 0)
    load_lines.append(f"0x{mid:03X}, {period}, {payload.hex().upper()}")
    sig_lines.append(f"0x{mid:03X} {name} (cycle {period}ms)")
    for (sn, start, length, raw) in sigs:
        sig_lines.append(f"    {sn:<24} start={start:<3} len={length:<2} raw={raw}")

with open(os.path.join(BASE, "bms_load.txt"), "w", encoding="utf-8") as f:
    f.write("\n".join(load_lines) + "\n")
with open(os.path.join(BASE, "bms_signal_values.txt"), "w", encoding="utf-8") as f:
    f.write("\n".join(sig_lines) + "\n")

print("bms_load.txt          :", os.path.join(BASE, "bms_load.txt"))
print("bms_signal_values.txt :", os.path.join(BASE, "bms_signal_values.txt"))
print()
print("\n".join(load_lines))
