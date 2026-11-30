#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
host_client.py — host PC -> controller (TCP, giao thức nhị phân R&B).
Khung khớp với controller/src/protocol.c (magic 0xA5 0x5A + CRC16-CCITT).

Dùng:
  python host_client.py <host> status
  python host_client.py <host> start | stop | clear
  python host_client.py <host> setpoint --voltage 52.0 --current 10.0
"""
import argparse
import socket
import struct
import sys

MAGIC0, MAGIC1 = 0xA5, 0x5A
HDR_LEN = 6

CMD_STATUS_REQ = 0x01
CMD_STATUS_RSP = 0x02
CMD_START      = 0x10
CMD_STOP       = 0x11
CMD_CLEAR      = 0x12
CMD_ACK        = 0x13
CMD_SETPOINT   = 0x14

STATE_NAMES = {0: "BOOT", 1: "IDLE", 2: "READY", 3: "RUNNING", 4: "FAULT"}


def crc16(data: bytes) -> int:
    crc = 0xFFFF
    for b in data:
        crc ^= b << 8
        for _ in range(8):
            crc = ((crc << 1) ^ 0x1021) & 0xFFFF if crc & 0x8000 else (crc << 1) & 0xFFFF
    return crc


def build(cmd: int, seq: int, payload: bytes = b"") -> bytes:
    hdr = bytes([MAGIC0, MAGIC1, cmd, seq]) + struct.pack("<H", len(payload))
    crc = crc16(hdr[2:] + payload)
    return hdr + payload + struct.pack("<H", crc)


def parse(buf: bytes):
    if len(buf) < HDR_LEN + 2:
        return None
    if buf[0] != MAGIC0 or buf[1] != MAGIC1:
        return None
    cmd, seq = buf[2], buf[3]
    ln = struct.unpack("<H", buf[4:6])[0]
    total = HDR_LEN + ln + 2
    if len(buf) < total:
        return None
    crc = struct.unpack("<H", buf[HDR_LEN + ln:HDR_LEN + ln + 2])[0]
    if crc != crc16(buf[2:HDR_LEN + ln]):
        return None
    return cmd, seq, buf[HDR_LEN:HDR_LEN + ln]


def pack_status(payload: bytes):
    """Giải payload STATUS_RSP (9 byte) -> dict."""
    if len(payload) < 9:
        return None
    st, epo, bms, fault = payload[0], payload[1], payload[2], payload[3]
    volt = struct.unpack("<H", payload[4:6])[0] / 10.0
    curr = struct.unpack("<h", payload[6:8])[0] / 10.0
    soc = payload[8]
    return {"state": st, "epo": epo, "bms": bms, "fault": fault,
            "voltage": volt, "current": curr, "soc": soc}


def pack_setpoint(voltage: float, current: float) -> bytes:
    v = int(round(voltage * 10)) & 0xFFFF
    c = int(round(current * 10)) & 0xFFFF
    return struct.pack("<Hh", v, c)


def main() -> int:
    ap = argparse.ArgumentParser(description="host -> controller (TCP, R&B protocol)")
    ap.add_argument("host")
    ap.add_argument("command", choices=["start", "stop", "clear", "status", "setpoint"])
    ap.add_argument("--port", type=int, default=5000)
    ap.add_argument("--voltage", type=float, default=52.0)
    ap.add_argument("--current", type=float, default=10.0)
    args = ap.parse_args()

    if args.command == "setpoint":
        cmd, payload = CMD_SETPOINT, pack_setpoint(args.voltage, args.current)
    else:
        cmdmap = {"start": CMD_START, "stop": CMD_STOP,
                  "clear": CMD_CLEAR, "status": CMD_STATUS_REQ}
        cmd, payload = cmdmap[args.command], b""

    try:
        s = socket.create_connection((args.host, args.port), timeout=3)
    except OSError as e:
        print("connect failed:", e, file=sys.stderr)
        return 1

    with s:
        s.sendall(build(cmd, 0, payload))
        data = s.recv(256)
        r = parse(data)
        if r is None:
            print("no/invalid response", file=sys.stderr)
            return 1
        rcmd, _seq, rpayload = r

        if args.command == "status" and rcmd == CMD_STATUS_RSP:
            st = pack_status(rpayload)
            if st:
                print("state=%s epo_ok=%d bms_online=%d fault=%d  "
                      "V=%.1fV I=%.1fA SOC=%d%%"
                      % (STATE_NAMES.get(st["state"], "?"), st["epo"], st["bms"],
                         st["fault"], st["voltage"], st["current"], st["soc"]))
        elif rcmd == CMD_ACK:
            print("ACK")
        else:
            print("response cmd=0x%02X payload=%s" % (rcmd, rpayload.hex()))
    return 0


if __name__ == "__main__":
    sys.exit(main())
