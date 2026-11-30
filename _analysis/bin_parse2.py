import sys, os, struct, re
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"

print("############ GUID.DAT precise scan ############")
data = open(os.path.join(base, "step\\guid.dat"), "rb").read()
for m in re.finditer(rb'[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}', data):
    s = m.start()
    pre = data[max(0,s-8):s]
    pre = pre.rjust(8, b'\x00')
    print(f"GUID at {s:5d}, 8 bytes before: {pre.hex(' ')}  | ints:", struct.unpack('<8B', pre))
print("tail 16 bytes:", data[-16:].hex(' '))

print("\n############ BTSTEP001.DAT nonzero scan ############")
d = open(os.path.join(base, "conf\\btstep001.dat"), "rb").read()
# dump all int32 as compact lines
vals = [struct.unpack_from('<i', d, i)[0] for i in range(0, len(d), 4)]
# find indices of nonzero int32
nz = [(i*4, v) for i, v in enumerate(vals) if v != 0]
print("nonzero i32 (offset, value):")
for off, v in nz[:80]:
    print(f"  {off:5d}: {v}")
print("total nonzero i32:", len(nz))
# doubles
dvals = [struct.unpack_from('<d', d, i)[0] for i in range(0, len(d)-7, 8)]
nzd = [(i*8, v) for i, v in enumerate(dvals) if v != 0]
print("nonzero f64 (offset, value):")
for off, v in nzd[:80]:
    print(f"  {off:5d}: {v}")
print("total nonzero f64:", len(nzd))
