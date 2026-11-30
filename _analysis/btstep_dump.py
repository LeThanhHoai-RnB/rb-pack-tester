import sys, os, struct
sys.stdout.reconfigure(encoding='utf-8', errors='replace')
base = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\opt\BatteryDetect"

d = open(os.path.join(base, "conf\\btstep001.dat"), "rb").read()
magic = d[:4]
count = struct.unpack_from('<i', d, 4)[0]
print("magic", repr(magic), "count", count, "len", len(d))
STEP = 2120
HDR = 8
# step records start at offset 8
for si in range(count):
    base_off = HDR + si*STEP
    rec = d[base_off:base_off+STEP]
    print("\n" + "="*100)
    print(f"STEP {si} (type_idx @rel0), base offset {base_off}")
    # print rel 0..140 as mixed
    print(f"  rel0   u16type={struct.unpack_from('<H',rec,0)[0]} u16idx={struct.unpack_from('<H',rec,2)[0]}")
    # dump every 4 bytes rel 0..200 with int and float32
    for rel in range(0, 200, 4):
        i = struct.unpack_from('<i', rec, rel)[0]
        f = struct.unpack_from('<f', rec, rel)[0]
        # double at even rel
        dd = ""
        if rel + 8 <= STEP:
            dd = struct.unpack_from('<d', rec, rel)[0]
        if i == 0 and f == 0.0:
            continue
        print(f"  rel{rel:4d}  i32={i:>12d}  f32={f:>12.4f}  f64={dd}")
