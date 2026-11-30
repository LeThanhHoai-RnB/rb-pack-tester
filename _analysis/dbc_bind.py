import sys, os, struct
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"
def rd(rel): return open(os.path.join(base, rel), "rb").read()

print("########## dbc_can_bind.dat ##########")
d = rd("conf\\dbc_can_bind.dat")
print("len", len(d))
# print nonzero i32 positions
nz = [(i, struct.unpack_from('<i', d, i)[0]) for i in range(0, len(d), 4) if struct.unpack_from('<i', d, i)[0] != 0]
print("nonzero i32 (off,val):")
for off, v in nz:
    print(f"  {off:5d}: {v}")
# also nonzero u16
nz16 = [(i, struct.unpack_from('<H', d, i)[0]) for i in range(0, len(d), 2) if struct.unpack_from('<H', d, i)[0] != 0]
print("nonzero u16 (off,val):")
for off, v in nz16[:60]:
    print(f"  {off:5d}: {v}")
