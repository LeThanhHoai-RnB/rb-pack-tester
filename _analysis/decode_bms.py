# decode_bms.py — giải mã khung BMS theo bms_28_id.csv (Motorola BE) + so sánh 4 unit
import csv, sys, json

CSV = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\bms-sim\bms_28_id.csv"

# raw frames captured per unit (ID -> 8 bytes)
UNITS = {
    "Bo1 ELE11007071AA (0003088)": {
        0x215: "02 1C 41 18 AA C8 22 00",
        0x5E0: "1B 0C 80 0C 80 0C 80 16",
        0x513: "13 00 00 00 00 00 00 00",
        0x125: "BA F8 FF FF FF FF FF FF",
        0x5E4: "CB 0D 00 2B 64 11 11 11",
    },
    "Bo2 MGreen (ELE11007097HA-01)": {
        0x215: "5E 19 40 1F FF 04 00 00",
        0x5E0: "19 00 00 00 00 00 00 38",
        0x513: "13 10 00 20 00 00 00 00",
        0x125: "03 F2 FF FF 80 00 80 00",
        0x5E4: "CC EB A2 80 00 00 00 FF",
    },
    "Bo3 VF3 (ELE11007107HA-01)": {
        0x215: "06 19 41 1C 00 00 00 00",
        0x5E0: "19 00 00 00 00 00 00 34",
        0x513: "13 10 00 20 00 00 00 00",
        0x125: "9C F2 00 00 00 00 FF FF",
        0x5E4: "CC EB A2 80 00 00 00 FF",
    },
    "Bo4 ELE11007071AA CKD (2100086)": {
        0x215: "DC 5C 41 18 AA C8 22 00",
        0x5E0: "1B 0C 80 0C 80 0C 80 16",
        0x513: "13 00 00 00 00 00 00 00",
        0x125: "BA F8 FF FF FF FF FF FF",
        0x5E4: "CB 0D 00 2B 64 11 11 11",
    },
}

rows = list(csv.DictReader(open(CSV, encoding="utf-8-sig", errors="replace")))
SIG = {}
for r in rows:
    mid = int(r["hex_id"], 16)
    SIG.setdefault(mid, []).append(r)


def motorola(data, start, length):
    """DBC @0 (Motorola): start = MSB; bit%8 0=LSB..7=MSB; after byte LSB -> next byte MSB."""
    val = 0
    bit = start
    for _ in range(length):
        byte = bit // 8
        pos = bit % 8
        if byte >= len(data):
            return None
        b = (data[byte] >> pos) & 1
        val = (val << 1) | b
        if pos == 0:
            bit = (byte + 1) * 8 + 7
        else:
            bit -= 1
    return val


def hexbytes(s):
    return bytes(int(x, 16) for x in s.split())


out = []
for unit, frames in UNITS.items():
    out.append("=" * 78)
    out.append("UNIT: " + unit)
    out.append("=" * 78)
    for mid, hs in frames.items():
        data = hexbytes(hs)
        out.append(f"\n0x{mid:X}  [{hs}]")
        for s in SIG.get(mid, []):
            name = s["signal"]
            st = int(s["startbit"]); ln = int(s["len"])
            fac = float(s["factor"]); off = float(s["offset"])
            raw = motorola(data, st, ln)
            if raw is None:
                out.append(f"   {name:<28} raw=-")
                continue
            val = raw * fac + off
            unit_s = s["unit"] or ""
            # crc / rolling counter are raw
            if name.lower().startswith(("checksum", "rolling")):
                out.append(f"   {name:<28} raw={raw}")
            else:
                out.append(f"   {name:<28} raw={raw:<6} val={val:g} {unit_s}")

txt = "\n".join(out)
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
print(txt)

with open(r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_analysis\bms_decode_4units.txt", "w", encoding="utf-8") as f:
    f.write(txt)
