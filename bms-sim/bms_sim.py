#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
BMS-SIM cho tram sac/xa A9 (VinFast VF3) - tao khung CAN-FD BMS gia.
- Motorola big-endian encoder (da kiem chung voi DBC VF3).
- Checksum CRC8 SAE J1850 (poly 0x1D, init 0xFF) - UNG CU VIEN, can verify bang trace that.
- Rolling counter (0-14) o byte 1, nibble thap (bit 3..0) theo DBC.
- Xuat hex 15 frame chinh ra console + CSV.

LUU Y: Byte0 = checksum, Byte1 = rolling counter (bit 3..0) + cac flag.
       Neu trace that cho RC o nibble cao (bit 7..4) thi doi hang RC_BIT_HIGH_NIBBLE = True.
"""
import csv, os

RC_BIT_HIGH_NIBBLE = False   # True neu rolling counter nam o bit 7..4 (can verify)
CRC8 = True                  # True = CRC8 SAE J1850; False = sum-8 don gian

# ---- Motorola big-endian encoder (start bit = MSB) ----
def moto_set(payload, start, length, raw):
    raw &= (1 << length) - 1
    byte = start // 8
    bit = start % 8          # 7 = MSB, 0 = LSB
    for i in range(length):  # i=0 la MSB cua tin hieu
        if i <= bit:
            b, a = byte, bit - i
        else:
            rem = i - (bit + 1)
            b, a = byte + 1 + rem // 8, 7 - (rem % 8)
        if (raw >> (length - 1 - i)) & 1:
            payload[b] |= 1 << a

# ---- Checksum (candidate) ----
def crc8_j1850(data):
    crc = 0xFF
    for b in data:
        crc ^= b
        for _ in range(8):
            crc = ((crc << 1) ^ 0x1D) & 0xFF if (crc & 0x80) else (crc << 1) & 0xFF
    return crc

def sum8(data):
    return (sum(data) & 0xFF) ^ 0xFF

def checksum(payload_without_byte0):
    return crc8_j1850(payload_without_byte0) if CRC8 else sum8(payload_without_byte0)

# ---- Dinh nghia 15 frame chinh (ten, id, danh sach (signal, start, len, raw)) ----
# raw = gia tri da scale (theo re-dbc-vf3 "online hop le" - pack LFP ~345V, DC charge 50% SOC)
FRAMES = [
    # (hex_id, dec_id, [(name, start, len, raw), ...])
    ("0x125", 0x125, [("AllowDischargeCurr", 23, 16, 1000)]),
    ("0x126", 0x126, [("AllowChargeCurr",    23, 16, 1000)]),
    ("0x174", 0x174, [("PackCur_MEAS",       23, 16, 32768)]),          # 0 A (raw = (0+3276.8)/0.1)
    ("0x176", 0x176, [("HVPackVol_MEAS",     23, 16, 3450),              # 345.0 V
                      ("HVLinkVol_MEAS",     39, 16, 3450)]),
    ("0x177", 0x177, [("HVBusVol",           23, 16, 3450),
                      ("FuseVol",            39, 16, 0)]),
    ("0x205", 0x205, [("MinCellVol",         36, 13, 3300),              # 3.300 V (x0.001)
                      ("MaxCellVol",         52, 13, 3350),
                      ("CellNum",            23, 8, 96)]),
    ("0x206", 0x206, [("MaxMinDiffCellVol",  20, 13, 0)]),
    ("0x209", 0x209, [("PwrLimit",           23, 16, 0)]),
    ("0x214", 0x214, [("Display_SOC",        21, 10, 500)]),             # 50.0 %
    ("0x215", 0x215, [("BatBalance_ERR",     12, 1, 1),
                      ("Balance_STS",        13, 1, 0),
                      ("IGN_Sts",            14, 1, 1),
                      ("HWCrash_Sts",        15, 1, 0),
                      ("HVIL_STS",           17, 2, 0),
                      ("HVOnOff_STS",        19, 2, 2),                  # 2 = HV ON
                      ("ERR_LEV",            23, 4, 0),
                      ("SocActual_EST",      25, 10, 500),               # 50.0 %
                      ("Sys_STS",            29, 4, 2),
                      ("ISU_Status",         31, 2, 0),
                      ("SOH",                47, 8, 196),
                      ("SOE",                55, 8, 100),
                      ("HV_Sts",             63, 8, 3)]),                # 3 = DC Charging
    ("0x216", 0x216, [("ChgCurrent_REQ",     55, 16, 1000),              # 100 A
                      ("ChgVoltage_REQ",     37, 14, 3900)]),            # 390 V
    ("0x218", 0x218, [("DC_Charge_Req",      20, 1, 1),
                      ("DC_Charge_input",    16, 1, 1),
                      ("DC_ChargeRelay_Sts", 23, 3, 2)]),                # 2 = closed
    ("0x245", 0x245, [("MinCellTemp",        31, 8, 65),                 # 25 C (raw = 25 + 40)
                      ("PackTemp",           47, 8, 65),
                      ("MaxCellTemp",        55, 8, 65)]),
    ("0x5E0", 0x5E0, [("CellVol1",           23, 13, 3300),
                      ("CellVol2",           39, 13, 3350),
                      ("CellVol3",           55, 13, 3300)]),
]

def build_frame(frame, rolling):
    _, mid, sigs = frame
    payload = bytearray(8)
    for (name, start, length, raw) in sigs:
        moto_set(payload, start, length, raw)
    # rolling counter o byte 1
    if RC_BIT_HIGH_NIBBLE:
        payload[1] = (payload[1] & 0x0F) | ((rolling & 0x0F) << 4)
    else:
        payload[1] = (payload[1] & 0xF0) | (rolling & 0x0F)
    # checksum o byte 0 (tinh tren byte 1..7)
    payload[0] = checksum(payload[1:])
    return mid, payload

def main():
    out_csv = os.path.join(os.path.dirname(os.path.abspath(__file__)), "bms_frames.csv")
    rows = []
    print("=== BMS-SIM frames (CAN-FD, 8 byte classic) ===")
    print("checksum:", "CRC8_J1850" if CRC8 else "sum8")
    print("rolling counter nibble:", "HIGH(7:4)" if RC_BIT_HIGH_NIBBLE else "LOW(3:0)")
    print()
    for frame in FRAMES:
        mid, payload = build_frame(frame, 0)  # rolling = 0 o day
        hexs = payload.hex().upper()
        print(f"  {mid:#05X}  [{hexs}]  ({' '.join(hexs[i:i+2] for i in range(0,16,2))})")
        rows.append([f"0x{mid:03X}", hexs])
    with open(out_csv, "w", newline="") as f:
        w = csv.writer(f)
        w.writerow(["id", "payload_hex"])
        w.writerows(rows)
    print()
    print("CSV:", out_csv)

if __name__ == "__main__":
    main()
