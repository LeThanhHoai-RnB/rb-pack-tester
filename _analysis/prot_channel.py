import sys, os, struct
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"
def rd(rel): return open(os.path.join(base, rel), "rb").read()

def dump_mixed(name, rel, n=400):
    d = rd(rel)
    print("\n" + "="*90)
    print(f"{name}  len={len(d)}")
    print("magic/head:", d[:16].hex(' '))
    # nonzero i32 and f32
    for i in range(0, min(len(d), n), 4):
        iv = struct.unpack_from('<i', d, i)[0]
        fv = struct.unpack_from('<f', d, i)[0]
        if iv != 0 and fv != 0.0:
            print(f"  off{i:4d}: i32={iv:>12d}  f32={fv}")
        elif iv != 0:
            print(f"  off{i:4d}: i32={iv}")
        elif fv != 0.0:
            print(f"  off{i:4d}: f32={fv}")

dump_mixed("btprotection001.dat", "conf\\btprotection001.dat")
dump_mixed("btGlobalMatrixVar001.dat", "conf\\btGlobalMatrixVar001.dat")
dump_mixed("btbrownout001.dat", "conf\\btbrownout001.dat", 400)

print("\n########## ChannelCfg.ini ##########")
d = rd("conf-dcdc\\ChannelCfg.ini")
print("len", len(d), "magic:", d[:32].hex(' '))
# nonzero i32 first 2000
cnt=0
for i in range(0, len(d), 4):
    v = struct.unpack_from('<i', d, i)[0]
    if v != 0 and cnt < 120:
        print(f"  off{i:6d}: i32={v}")
        cnt+=1
