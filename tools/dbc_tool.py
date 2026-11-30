#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
dbc_tool.py — CLI đọc/ghi khung CAN theo DBC (clean-room R&B).

  python dbc_tool.py list     <file.dbc>
  python dbc_tool.py decode   <file.dbc> <id> <hex>
  python dbc_tool.py encode   <file.dbc> <id> <name=value[,name=value...]>
  python dbc_tool.py gen-c    <file.dbc>      # sinh header C (bảng signal)
  python dbc_tool.py gen-py   <file.dbc>      # sinh bảng Python

Ví dụ:
  python dbc_tool.py decode example.dbc 0x101 cb20006400000000
  python dbc_tool.py encode example.dbc 0x101 pack_voltage=52.0,pack_current=10.0
"""
import sys
from dbc import (parse_dbc, decode_message, encode_message,
                 gen_c_table, gen_py_table)


def _parse_hex(s):
    return bytes.fromhex(s.replace(" ", "").replace("0x", ""))


def _fmt_hex(b):
    return " ".join("%02X" % x for x in b)


def cmd_list(db, args):
    for m in db.messages:
        print("0x%03X  %-24s dlc=%d  (%d signals)" % (m.can_id, m.name, m.dlc, len(m.signals)))
        for s in m.signals:
            o = "Motorola" if s.byte_order == 1 else "Intel"
            sign = "signed" if s.signed else "unsigned"
            print("        %-16s start=%-3d len=%-3d %-8s %-8s scale=%g off=%g [%g|%g] %s"
                  % (s.name, s.start_bit, s.length, o, sign,
                     s.scale, s.offset, s.min, s.max, s.unit))
    return 0


def cmd_decode(db, args):
    if len(args) < 2:
        print("usage: decode <file.dbc> <id> <hex>", file=sys.stderr)
        return 2
    can_id = int(args[0], 0)
    data = _parse_hex(args[1])
    msg = db.get(can_id)
    if msg is None:
        print("no message with id 0x%X" % can_id, file=sys.stderr)
        return 1
    vals = decode_message(msg, data)
    print("0x%03X %s  %s" % (msg.can_id, msg.name, _fmt_hex(data)))
    for s in msg.signals:
        print("  %-16s = %g %s" % (s.name, vals[s.name], s.unit))
    return 0


def cmd_encode(db, args):
    if len(args) < 2:
        print("usage: encode <file.dbc> <id> <name=value,...>", file=sys.stderr)
        return 2
    can_id = int(args[0], 0)
    msg = db.get(can_id)
    if msg is None:
        print("no message with id 0x%X" % can_id, file=sys.stderr)
        return 1
    values = {}
    for kv in args[1].split(","):
        k, _, v = kv.partition("=")
        values[k.strip()] = float(v.strip())
    data = encode_message(msg, values)
    print("0x%03X %s  %s" % (msg.can_id, msg.name, _fmt_hex(data)))
    return 0


def cmd_gen_c(db, args):
    sys.stdout.write(gen_c_table(db))
    return 0


def cmd_gen_py(db, args):
    sys.stdout.write(gen_py_table(db))
    return 0


COMMANDS = {
    "list": cmd_list,
    "decode": cmd_decode,
    "encode": cmd_encode,
    "gen-c": cmd_gen_c,
    "gen-py": cmd_gen_py,
}


def main(argv):
    if len(argv) < 2 or argv[0] not in COMMANDS:
        print(__doc__, file=sys.stderr)
        return 2
    cmd = argv[0]
    db = parse_dbc(argv[1])
    return COMMANDS[cmd](db, argv[2:])


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
