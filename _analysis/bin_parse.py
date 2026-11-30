import sys, os, struct
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"

print("############ GUID.DAT ############")
data = open(os.path.join(base, "step\\guid.dat"), "rb").read()
print("len", len(data))
# Print first 8 bytes as ints
print("header bytes:", data[:8].hex())
# Scan for GUID-like ASCII strings
import re
guids = re.findall(rb'[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}', data)
print("num GUIDs found:", len(guids), "unique:", len(set(guids)))
for g in sorted(set(guids)):
    print("  ", g.decode())

# Try to find record structure: dump first 600 bytes with offsets and interpretation
print("\n--- record attempt: each record = u32 idx? + guid + null, but header 4 bytes ---")
# Hypothesis: header 4 bytes, then records of [4 bytes idx][36 guid][1 null] = 41 bytes
off = 0
print("byte0-3:", struct.unpack('<4B', data[0:4]))
print("byte4-40 guid:", data[4:40])
print("byte40 null:", data[40])
# check record 1
print("byte41-44:", struct.unpack('<4B', data[41:45]))
print("byte45-81 guid:", data[45:81])
print("byte81:", data[81])

print("\n############ BTSTEP001.DAT ############")
d = open(os.path.join(base, "conf\\btstep001.dat"), "rb").read()
print("len", len(d))
print("magic:", d[:4].hex(), repr(d[:4]))
# Interpret first 128 bytes as sequence of int32
for i in range(0, 128, 4):
    v = struct.unpack_from('<i', d, i)[0]
    print(f"  i32[{i:4d}] = {v}")
print("--- first 128 bytes as doubles ---")
for i in range(0, 128, 8):
    v = struct.unpack_from('<d', d, i)[0]
    print(f"  f64[{i:4d}] = {v}")
