# -*- coding: utf-8 -*-
"""Parse VinFast VF3 DBC files and extract messages/signals."""
import re, sys, io, json

def read_any(path):
    for enc in ('utf-8', 'latin-1', 'cp1252'):
        try:
            with open(path, 'r', encoding=enc) as f:
                return f.read()
        except UnicodeDecodeError:
            continue
    with open(path, 'r', encoding='latin-1', errors='replace') as f:
        return f.read()

def parse_dbc(text, fname):
    messages = {}   # id -> dict
    order = []
    cur = None
    lines = text.splitlines()
    for ln in lines:
        s = ln.strip()
        if s.startswith('BO_ '):
            # BO_ <id> <name>: <dlc> <transmitter>
            m = re.match(r'^BO_\s+(\d+)\s+([^:]+):\s*(\d+)\s+(\S*)', s)
            if m:
                mid = int(m.group(1))
                name = m.group(2).strip()
                dlc = int(m.group(3))
                tx = m.group(4)
                msg = {'id': mid, 'hex': '0x%X' % mid, 'name': name, 'dlc': dlc, 'tx': tx, 'signals': [], 'comments': {}}
                messages[mid] = msg
                if mid not in order:
                    order.append(mid)
                cur = msg
        elif s.startswith('SG_ '):
            # SG_ <name> : <startbit>|<len>@<order><sign> (<factor>,<offset>) [min|max] "<unit>" <receivers>
            # receivers may contain commas; split on first two spaces after unit? Use regex.
            m = re.match(r'^SG_\s+([^\s]+)\s*:\s*(\d+)\|(\d+)@([01])([+-])\s*\(\s*([^,]+)\s*,\s*([^)]+)\s*\)\s*\[\s*([^|]+)\s*\|\s*([^\]]+)\s*\]\s*"([^"]*)"\s*(.*)$', s)
            if m and cur is not None:
                name = m.group(1)
                startbit = int(m.group(2))
                length = int(m.group(3))
                byteorder = 'intel' if m.group(4)=='1' else 'motorola'
                sign = m.group(5)
                factor = m.group(6).strip()
                offset = m.group(7).strip()
                mn = m.group(8).strip()
                mx = m.group(9).strip()
                unit = m.group(10)
                receivers = m.group(11).strip()
                sig = {'name': name, 'startbit': startbit, 'len': length,
                       'byteorder': byteorder, 'sign': sign,
                       'factor': factor, 'offset': offset, 'min': mn, 'max': mx,
                       'unit': unit, 'receivers': receivers}
                cur['signals'].append(sig)
        elif s.startswith('CM_ BO_ '):
            # CM_ BO_ <id> "comment";
            m = re.match(r'^CM_\s+BO_\s+(\d+)\s+"(.*)";\s*$', s)
            if m and int(m.group(1)) in messages:
                messages[int(m.group(1))]['comment'] = m.group(2)
    return messages, order

def main():
    files = [
        (r'D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc', 'VF3_Power'),
        (r'D:\test\19_BA_CAN_Matrix_V11.2.1.dbc', 'BA'),
    ]
    targets = [0x125,0x126,0x205,0x206,0x209,0x245,0x174,
               0x5E0,0x177,0x215,0x214,0x218,0x375,0x176,0x216]
    all_data = {}
    for path, tag in files:
        text = read_any(path)
        msgs, order = parse_dbc(text, tag)
        all_data[tag] = msgs
        print('='*100)
        print('FILE: %s  (%d messages)' % (tag, len(msgs)))
        print('='*100)
        for tid in targets:
            if tid in msgs:
                m = msgs[tid]
                print('\n[0x%X] %s  (dlc=%d, tx=%s)%s' % (tid, m['name'], m['dlc'], m['tx'], ('  // '+m['comment']) if m.get('comment') else ''))
                for s in m['signals']:
                    print('    %-40s %3d|%-2d @%s%s  (%s,%s) [%s|%s] "%s"' % (
                        s['name'], s['startbit'], s['len'], s['byteorder'][0], s['sign'],
                        s['factor'], s['offset'], s['min'], s['max'], s['unit']))
            else:
                print('\n[0x%X] *** NOT FOUND ***' % tid)

if __name__ == '__main__':
    main()
