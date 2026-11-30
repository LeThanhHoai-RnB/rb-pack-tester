#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
bms_sim.py — Bộ mô phỏng BMS giả (clean-room R&B)
==================================================
Phát khung CAN-FD giả lập một pack pin để test trạm/test module cầu KHÔNG cần
pack thật (đúng "chế độ mô phỏng BMS" trong kiến trúc tham chiếu).

DBC ở đây là CỦA R&B tự định nghĩa (không phải DBC khách/hãng). Logic encode
Intel/Motorola khớp với `src/dbc_engine.c` của firmware module cầu.

Chạy:
  python bms_sim.py --dry-run                 # in khung ra màn hình (không cần HW)
  python bms_sim.py --host 10.227.234.5 --port 4001   # gửi qua socket (ZLG CANET)
  python bms_sim.py --voltage 52.0 --current 10.0 --soc 80

Chỉ dùng thư viện chuẩn Python (không cần pip).
"""
import argparse
import socket
import struct
import time

# ---------------------------------------------------------------------------
# 1. DBC engine (encode) — khớp dbc_engine.c
# ---------------------------------------------------------------------------
INTEL = 0
MOTOROLA = 1


def _motorola_byte_bit(start_bit, length, i_lsb):
    """Vị trí (byte, bit) của signal bit i_lsb (0 = LSB) cho Motorola MSB.
    Sawtooth đúng theo DBC: byte chứa MSB giảm dần tới bit 0, rồi sang byte cao
    hơn (bit 7 -> 0), big-endian.
      start_bit=7,  len=16 -> value=(data[0]<<8)|data[1]
      start_bit=23, len=16 -> value=(data[2]<<8)|data[3]   (byte2=MSB, byte3=LSB)"""
    start_byte = start_bit // 8
    start_bit_in_byte = start_bit % 8
    first_byte_bits = start_bit_in_byte + 1
    msb_idx = length - 1 - i_lsb           # 0 = MSB
    if msb_idx < first_byte_bits:
        return start_byte, start_bit_in_byte - msb_idx
    k = msb_idx - first_byte_bits
    return start_byte + k // 8 + 1, 7 - (k % 8)


def _set_bit(buf, byte_idx, bit_idx, val):
    if val:
        buf[byte_idx] |= (1 << bit_idx)
    else:
        buf[byte_idx] &= ~(1 << bit_idx)


def encode_signal(raw, start_bit, length, byte_order, buf):
    """Ghi `raw` (length bit) vào buf[] theo byte_order. raw coi như unsigned."""
    mask = (1 << length) - 1
    raw &= mask
    for i in range(length):
        bit = (raw >> i) & 1
        if byte_order == INTEL:
            bp = start_bit + i
            byte, biti = bp // 8, bp % 8
        else:
            byte, biti = _motorola_byte_bit(start_bit, length, i)
        _set_bit(buf, byte, biti, bit)


def phys_to_raw(value, scale, offset):
    return int(round((value - offset) / scale))


# ---------------------------------------------------------------------------
# 2. DBC message table (R&B tự định nghĩa)
# ---------------------------------------------------------------------------
# signal: (name, start_bit, length, byte_order, signed, scale, offset)
MESSAGES = [
    # 0x100 : trạng thái + heartbeat
    {
        "id": 0x100, "dlc": 8,
        "signals": [
            ("heartbeat",   0,  8, INTEL, 0, 1, 0),
            ("status",      8,  8, INTEL, 0, 1, 0),   # 0=OK, 1=fault, 2=charge...
            ("soc",        16, 16, INTEL, 0, 0.1, 0), # %
        ],
    },
    # 0x101 : áp/dòng pack (Motorola để demo big-endian)
    {
        "id": 0x101, "dlc": 8,
        "signals": [
            ("pack_voltage", 7, 16, MOTOROLA, 0, 0.001, 0),   # V
            ("pack_current", 23, 16, MOTOROLA, 1, 0.1, 0),     # A (có dấu)
        ],
    },
    # 0x102 : nhiệt độ
    {
        "id": 0x102, "dlc": 8,
        "signals": [
            ("pack_temp",   0,  8, INTEL, 1, 1, -40),  # degC (offset -40)
            ("temp_min",    8,  8, INTEL, 1, 1, -40),
            ("temp_max",   16,  8, INTEL, 1, 1, -40),
        ],
    },
    # 0x110..0x113 : điện áp cell (4 cell/message, 16 cell tổng)
    {
        "id": 0x110, "dlc": 8,
        "signals": [
            ("cell_00", 0,  16, INTEL, 0, 0.0001, 0),  # mV -> V qua scale
            ("cell_01", 16, 16, INTEL, 0, 0.0001, 0),
            ("cell_02", 32, 16, INTEL, 0, 0.0001, 0),
            ("cell_03", 48, 16, INTEL, 0, 0.0001, 0),
        ],
    },
    {
        "id": 0x111, "dlc": 8,
        "signals": [("cell_04", 0, 16, INTEL, 0, 0.0001, 0),
                    ("cell_05", 16, 16, INTEL, 0, 0.0001, 0),
                    ("cell_06", 32, 16, INTEL, 0, 0.0001, 0),
                    ("cell_07", 48, 16, INTEL, 0, 0.0001, 0)],
    },
    {
        "id": 0x112, "dlc": 8,
        "signals": [("cell_08", 0, 16, INTEL, 0, 0.0001, 0),
                    ("cell_09", 16, 16, INTEL, 0, 0.0001, 0),
                    ("cell_10", 32, 16, INTEL, 0, 0.0001, 0),
                    ("cell_11", 48, 16, INTEL, 0, 0.0001, 0)],
    },
    {
        "id": 0x113, "dlc": 8,
        "signals": [("cell_12", 0, 16, INTEL, 0, 0.0001, 0),
                    ("cell_13", 16, 16, INTEL, 0, 0.0001, 0),
                    ("cell_14", 32, 16, INTEL, 0, 0.0001, 0),
                    ("cell_15", 48, 16, INTEL, 0, 0.0001, 0)],
    },
]


# ---------------------------------------------------------------------------
# 3. BMS state (giả lập)
# ---------------------------------------------------------------------------
class BMS:
    def __init__(self, voltage=52.0, current=0.0, soc=80.0, temp=25.0, n_cells=16):
        self.voltage = voltage
        self.current = current
        self.soc = soc
        self.temp = temp
        self.n_cells = n_cells
        self.heartbeat = 0
        self.cell_v = [voltage / n_cells] * n_cells

    def tick(self, dt=0.1):
        self.heartbeat = (self.heartbeat + 1) & 0xFF
        # giả lập nhẹ: dòng làm trôi SOC
        self.soc = max(0.0, min(100.0, self.soc + self.current * dt / 3600.0 * 0.1))
        for i in range(self.n_cells):
            self.cell_v[i] = self.voltage / self.n_cells + (i % 3 - 1) * 0.002


def get_value(bms, name):
    if name == "heartbeat": return bms.heartbeat
    if name == "status": return 0
    if name == "soc": return bms.soc
    if name == "pack_voltage": return bms.voltage
    if name == "pack_current": return bms.current
    if name == "pack_temp": return bms.temp
    if name == "temp_min": return bms.temp - 1.0
    if name == "temp_max": return bms.temp + 1.0
    if name.startswith("cell_"):
        return bms.cell_v[int(name.split("_")[1])]
    return 0.0


def build_frame(msg, bms):
    buf = bytearray(msg["dlc"])
    for (name, start, length, order, signed, scale, offset) in msg["signals"]:
        raw = phys_to_raw(get_value(bms, name), scale, offset)
        encode_signal(raw, start, length, order, buf)
    return bytes(buf)


# ---------------------------------------------------------------------------
# 4. Transport + loop
# ---------------------------------------------------------------------------
def make_sender(args):
    if args.dry_run:
        def sender(frames):
            for fid, data in frames:
                print("[%06X] %s" % (fid, data.hex(" ")))
        return sender
    # ZLG CANET: TCP, mỗi khung gói theo giao thức riêng — đây là khung socket
    # thô để người dùng ráp với SDK ZLG. TODO: thay bằng giao thức ZNetCom thật.
    sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    sock.connect((args.host, args.port))
    def sender(frames):
        for fid, data in frames:
            # [len][id(4)][data] — định dạng demo, thay bằng giao thức thật
            pkt = struct.pack(">BI", len(data), fid) + data
            sock.sendall(pkt)
    return sender


def main():
    ap = argparse.ArgumentParser(description="BMS simulator (clean-room R&B)")
    ap.add_argument("--dry-run", action="store_true", help="in khung ra stdout, không cần HW")
    ap.add_argument("--host", default="10.227.234.5")
    ap.add_argument("--port", type=int, default=4001)
    ap.add_argument("--voltage", type=float, default=52.0)
    ap.add_argument("--current", type=float, default=0.0)
    ap.add_argument("--soc", type=float, default=80.0)
    ap.add_argument("--temp", type=float, default=25.0)
    ap.add_argument("--period", type=float, default=0.1, help="chu kỳ phát (s)")
    ap.add_argument("--count", type=int, default=0, help="số chu kỳ (0 = vô hạn)")
    args = ap.parse_args()

    bms = BMS(voltage=args.voltage, current=args.current,
              soc=args.soc, temp=args.temp)
    sender = make_sender(args)

    n = 0
    try:
        while args.count == 0 or n < args.count:
            bms.tick()
            frames = [(m["id"], build_frame(m, bms)) for m in MESSAGES]
            sender(frames)
            n += 1
            time.sleep(args.period)
    except KeyboardInterrupt:
        print("\nstopped.")


if __name__ == "__main__":
    main()
