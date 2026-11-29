#!/usr/bin/env python3
"""
bms_sim.py — Bộ mô phỏng BMS pack trên CAN-FD (CLEAN-ROOM, Red-Blue).
Phát khung 0x100 (trạng thái pack) + 0x101 (lỗi/heartbeat) để test module cầu
mà KHÔNG cần pack thật. Khớp bảng dbc_table_example.c.

Yêu cầu: python-can (pip install python-can) + 1 giao tiếp CAN-FD
  (USB-CAN-FD: PCAN, Kvaser, canable/candleLight, ZLG; hoặc socketcan trên Linux).

Ví dụ chạy:
  # Linux socketcan (can0 đã up, fd on):
  python bms_sim.py --channel can0 --interface socketcan
  # PCAN:
  python bms_sim.py --interface pcan --channel PCAN_USBBUS1
"""
import argparse, struct, time, math, sys

def build_pack_frame(voltage_v, current_a, soc_pct, maxtemp_c, mincell_mv):
    # khớp layout LE trong dbc_table_example.c
    v   = int(round(voltage_v / 0.1)) & 0xFFFF          # 16b
    i   = int(round(current_a / 0.1)) & 0xFFFF          # 16b signed (two's comp)
    soc = int(round(soc_pct / 0.5)) & 0xFF              # 8b
    t   = int(round(maxtemp_c)) & 0xFF                  # 8b signed
    mv  = int(round(mincell_mv)) & 0x0FFF               # 12b
    data = bytearray(8)
    data[0] = v & 0xFF;        data[1] = (v >> 8) & 0xFF
    data[2] = i & 0xFF;        data[3] = (i >> 8) & 0xFF
    data[4] = soc
    data[5] = t
    data[6] = mv & 0xFF;       data[7] = (mv >> 8) & 0x0F
    return bytes(data)

def build_fault_frame(fault_flags, hv_status, heartbeat):
    data = bytearray(8)
    data[0] = fault_flags & 0xFF; data[1] = (fault_flags >> 8) & 0xFF
    data[2] = hv_status & 0x03
    data[3] = heartbeat & 0xFF
    return bytes(data)

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--interface", default="socketcan")
    ap.add_argument("--channel",   default="can0")
    ap.add_argument("--bitrate",     type=int, default=500000)
    ap.add_argument("--data-bitrate",type=int, default=2000000)
    ap.add_argument("--period-ms",   type=int, default=10)
    args = ap.parse_args()

    try:
        import can
    except ImportError:
        print("Cần: pip install python-can", file=sys.stderr); sys.exit(1)

    bus = can.Bus(interface=args.interface, channel=args.channel,
                  fd=True, bitrate=args.bitrate, data_bitrate=args.data_bitrate)
    print(f"BMS-SIM: phát CAN-FD trên {args.interface}:{args.channel} "
          f"(arb {args.bitrate}, data {args.data_bitrate})")
    hb = 0; t0 = time.time()
    try:
        while True:
            t = time.time() - t0
            voltage = 700 + 50*math.sin(t/5)      # 650..750 V
            current = 100*math.sin(t/3)           # -100..100 A
            soc     = 50 + 40*math.sin(t/20)       # 10..90 %
            maxtemp = 30 + 5*math.sin(t/7)
            mincell = 3600 + 100*math.sin(t/4)
            hb = (hb + 1) & 0xFF
            for arb_id, data in (
                (0x100, build_pack_frame(voltage, current, soc, maxtemp, mincell)),
                (0x101, build_fault_frame(0x0000, 1, hb)),
            ):
                msg = can.Message(arbitration_id=arb_id, is_extended_id=True,
                                  is_fd=True, bitrate_switch=True, data=data)
                bus.send(msg)
            time.sleep(args.period_ms/1000.0)
    except KeyboardInterrupt:
        print("\ndừng.")
    finally:
        bus.shutdown()

if __name__ == "__main__":
    main()
