#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
dbc.py — Thư viện DBC (clean-room R&B): parse file .dbc + encode/decode khung.
Thuật toán Intel/Motorola(sawtooth) KHỚP với `src/dbc_engine.c` của firmware.
Chỉ dùng stdlib.
"""
import re

INTEL = 0
MOTOROLA = 1


# ---------------------------------------------------------------------------
# Data model
# ---------------------------------------------------------------------------
class Signal:
    def __init__(self, name, start_bit, length, byte_order, signed,
                 scale, offset, min_v, max_v, unit=""):
        self.name = name
        self.start_bit = int(start_bit)
        self.length = int(length)
        self.byte_order = byte_order          # INTEL / MOTOROLA
        self.signed = signed                  # 0/1
        self.scale = float(scale)
        self.offset = float(offset)
        self.min = float(min_v)
        self.max = float(max_v)
        self.unit = unit

    def __repr__(self):
        o = "MOT" if self.byte_order == MOTOROLA else "INT"
        s = "-" if self.signed else "+"
        return (f"Signal({self.name}, start={self.start_bit}, len={self.length}, "
                f"{o}{s}, scale={self.scale}, offset={self.offset}, "
                f"[{self.min}|{self.max}] {self.unit})")


class Message:
    def __init__(self, can_id, name, dlc, transmitter=""):
        self.can_id = int(can_id)
        self.name = name
        self.dlc = int(dlc)
        self.transmitter = transmitter
        self.signals = []

    def __repr__(self):
        return (f"Message(0x{self.can_id:X} {self.name}, dlc={self.dlc}, "
                f"{len(self.signals)} signals)")


class Database:
    def __init__(self):
        self.messages = []
        self._by_id = {}

    def add(self, msg):
        self.messages.append(msg)
        self._by_id[msg.can_id] = msg

    def get(self, can_id):
        return self._by_id.get(can_id)


# ---------------------------------------------------------------------------
# Bit engine (khớp dbc_engine.c)
# ---------------------------------------------------------------------------
def _motorola_byte_bit(start_bit, length, i_lsb):
    """(byte, bit) của signal bit i_lsb (0 = LSB) cho Motorola MSB (sawtooth)."""
    start_byte = start_bit // 8
    start_bit_in_byte = start_bit % 8
    first_byte_bits = start_bit_in_byte + 1
    msb_idx = length - 1 - i_lsb               # 0 = MSB
    if msb_idx < first_byte_bits:
        return start_byte, start_bit_in_byte - msb_idx
    k = msb_idx - first_byte_bits
    return start_byte + k // 8 + 1, 7 - (k % 8)


def _bit_pos(start_bit, length, order, i_lsb):
    if order == INTEL:
        bp = start_bit + i_lsb
        return bp // 8, bp % 8
    return _motorola_byte_bit(start_bit, length, i_lsb)


def decode_raw(data, start_bit, length, order):
    v = 0
    for i in range(length):
        byte, bit = _bit_pos(start_bit, length, order, i)
        if byte < len(data) and (data[byte] & (1 << bit)):
            v |= (1 << i)
    return v


def encode_raw(raw, start_bit, length, order, buf):
    mask = (1 << length) - 1
    raw &= mask
    for i in range(length):
        byte, bit = _bit_pos(start_bit, length, order, i)
        if (raw >> i) & 1:
            buf[byte] |= (1 << bit)
        else:
            buf[byte] &= ~(1 << bit)


# ---------------------------------------------------------------------------
# Signal / message level
# ---------------------------------------------------------------------------
def decode_signal(sig, data):
    raw = decode_raw(data, sig.start_bit, sig.length, sig.byte_order)
    if sig.signed and sig.length < 64:
        sign_bit = 1 << (sig.length - 1)
        if raw & sign_bit:
            raw |= ~((1 << sig.length) - 1)
    phys = raw * sig.scale + sig.offset
    return min(max(phys, sig.min), sig.max)


def encode_signal_value(sig, phys, buf):
    raw = int(round((phys - sig.offset) / sig.scale))
    encode_raw(raw, sig.start_bit, sig.length, sig.byte_order, buf)


def decode_message(msg, data):
    return {s.name: decode_signal(s, data) for s in msg.signals}


def encode_message(msg, values, dlc=None):
    buf = bytearray(dlc if dlc is not None else msg.dlc)
    for s in msg.signals:
        if s.name in values:
            encode_signal_value(s, values[s.name], buf)
    return bytes(buf)


# ---------------------------------------------------------------------------
# DBC parser
# ---------------------------------------------------------------------------
_BO_RE = re.compile(r'^BO_\s+(\d+)\s+(\S+)\s*:\s*(\d+)\s+(\S*)')
_SG_RE = re.compile(
    r'^(\S+)\s*:\s*(\d+)\|(\d+)@([01])([+-])\s*'
    r'\(([^,()]+),([^()]+)\)\s*'
    r'\[([^|\[\]]+)\|([^|\[\]]+)\]\s*'
    r'"([^"]*)"(.*)$'
)


def _parse_sg(text):
    m = _SG_RE.match(text.strip())
    if not m:
        raise ValueError("cannot parse SG_ line: %r" % text)
    name, start, length = m.group(1), m.group(2), m.group(3)
    byte_order = MOTOROLA if m.group(4) == '0' else INTEL
    signed = 1 if m.group(5) == '-' else 0
    scale, offset = m.group(6).strip(), m.group(7).strip()
    min_v, max_v = m.group(8).strip(), m.group(9).strip()
    unit = m.group(10)
    return Signal(name, start, length, byte_order, signed,
                  scale, offset, min_v, max_v, unit)


def parse_dbc(path):
    db = Database()
    cur = None
    with open(path, 'r', encoding='utf-8', errors='replace') as f:
        for line in f:
            s = line.strip()
            if s.startswith('BO_ '):
                m = _BO_RE.match(s)
                if m:
                    cur = Message(m.group(1), m.group(2), m.group(3), m.group(4))
                    db.add(cur)
            elif s.startswith('SG_ ') and cur is not None:
                cur.signals.append(_parse_sg(s[3:]))
    return db


# ---------------------------------------------------------------------------
# Code generation (signal table)
# ---------------------------------------------------------------------------
def gen_c_table(db):
    out = []
    out.append("/* Auto-generated from DBC (clean-room R&B) - DO NOT EDIT. */")
    out.append("#ifndef RB_DBC_TABLE_H")
    out.append("#define RB_DBC_TABLE_H")
    out.append('#include "dbc_engine.h"')
    out.append("")
    for m in db.messages:
        out.append("static const rb_dbc_signal_t s_sig_%s[] = {" % m.name)
        for s in m.signals:
            order = "RB_DBC_MOTOROLA" if s.byte_order == MOTOROLA else "RB_DBC_INTEL"
            out.append('    {"%s", %d, %d, %s, %d, %s, %s, %s, %s},'
                       % (s.name, s.start_bit, s.length, order, s.signed,
                          repr(s.scale), repr(s.offset), repr(s.min), repr(s.max)))
        out.append("};")
        out.append("static const rb_dbc_message_t s_msg_%s = {\"%s\", 0x%Xu, %d, s_sig_%s, %d};"
                   % (m.name, m.name, m.can_id, m.dlc, m.name, len(m.signals)))
        out.append("")
    out.append("static const rb_dbc_message_t *const s_dbc_table[] = {")
    for m in db.messages:
        out.append("    &s_msg_%s," % m.name)
    out.append("};")
    out.append("static const int s_dbc_table_size = %d;" % len(db.messages))
    out.append("")
    out.append("#endif /* RB_DBC_TABLE_H */")
    return "\n".join(out) + "\n"


def gen_py_table(db):
    out = ["MESSAGES = ["]
    for m in db.messages:
        out.append("    {")
        out.append("        \"id\": 0x%X, \"dlc\": %d," % (m.can_id, m.dlc))
        out.append("        \"signals\": [")
        for s in m.signals:
            order = "MOTOROLA" if s.byte_order == MOTOROLA else "INTEL"
            out.append("            (\"%s\", %d, %d, %s, %d, %s, %s),"
                       % (s.name, s.start_bit, s.length, order, s.signed,
                          repr(s.scale), repr(s.offset)))
        out.append("        ],")
        out.append("    },")
    out.append("]")
    return "\n".join(out) + "\n"
