#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
send_canet.py - Gui 15 frame BMS (VF3) qua ZLG CANET (Ethernet->CAN) bang TCP.
Dung chung frame tu bms_sim.py (cung thu muc).

Giao thuc ZLG CANET-2E-U (TCP, server mode, port 4001..4004):
  Gui CAN frame = 14 byte:
    [0]      FrameInfo: bit7=FF(1=29bit/Extended), bit6=RTR, bit[3:0]=DLC
    [1]      Channel (0/1)
    [2..5]   CAN ID (32-bit little-endian)
    [6..13]  Data (8 byte)

LUU Y: Day la format classic CAN (8 byte). Neu thiet bi la CANFDNET thi format
       khac (co them header FD) - can doi chieu ZCANPRO manual neu khong thay data.

Dung:
  python send_canet.py --ip 10.227.234.5 --port 4001 --channel 0
  python send_canet.py --ip 10.227.234.6 --port 4003 --channel 0   # kenh 2 (H/L rieng)
"""
import socket, time, sys, argparse
from bms_sim import FRAMES, build_frame, checksum, CRC8

FAST = {0x125, 0x126, 0x174, 0x205, 0x206, 0x209, 0x245}   # 20 ms
SLOW = {0x176, 0x177, 0x214, 0x215, 0x216, 0x218, 0x375, 0x5E0}  # 50 ms

def canet_send_frame(arb_id, data, channel=0, is_extended=True):
    """Dong goi frame CAN classic thanh 14 byte ZLG CANET-TCP."""
    dlc = len(data)
    frame_info = (0x80 if is_extended else 0x00) | dlc  # FF=1, RTR=0, DLC
    frame = bytearray(14)
    frame[0] = frame_info
    frame[1] = channel & 0x01
    frame[2:6] = (arb_id & 0xFFFFFFFF).to_bytes(4, "little")
    frame[6:14] = data[:8].ljust(8, b"\x00")
    return bytes(frame)

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--ip", default="10.227.234.5")
    ap.add_argument("--port", type=int, default=4001)
    ap.add_argument("--channel", type=int, default=0, choices=[0, 1])
    ap.add_argument("--duration", type=int, default=0, help="0 = chay vo han")
    args = ap.parse_args()

    # Dinh ky moi frame: fast 20ms, slow 50ms
    schedule = []
    for (name, mid, sigs) in FRAMES:
        period = 0.020 if mid in FAST else 0.050
        schedule.append((mid, period, name))

    # Tao khung (rolling counter tang dan)
    print(f"BMS-SIM -> CANET {args.ip}:{args.port} ch{args.channel}")
    print(f"checksum={'CRC8_J1850' if CRC8 else 'sum8'} | {len(schedule)} frame")

    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    s.settimeout(5)
    try:
        s.connect((args.ip, args.port))
    except Exception as e:
        print("KHONG ket noi duoc CANET:", e, file=sys.stderr)
        print("Kiem tra: canet da duoc cau hinh server mode + port dung?", file=sys.stderr)
        sys.exit(1)

    rolling = 0
    t0 = time.time()
    next_t = {mid: t0 for _, mid, _ in schedule}
    try:
        while True:
            now = time.time()
            for (_, mid, name) in schedule:
                if now >= next_t[mid]:
                    frame = next((f for f in FRAMES if f[1] == mid), None)
                    if frame:
                        _, _, payload = build_frame(frame, rolling)
                        raw = canet_send_frame(mid, payload, args.channel, True)
                        s.sendall(raw)
                        print(f"  {mid:#05X} {name:<28} {payload.hex().upper()}")
                    next_t[mid] += (0.020 if mid in FAST else 0.050)
            rolling = (rolling + 1) & 0x0F
            if args.duration and (now - t0) > args.duration:
                break
            time.sleep(0.005)
    except KeyboardInterrupt:
        print("\ndung.")
    finally:
        s.close()

if __name__ == "__main__":
    main()
