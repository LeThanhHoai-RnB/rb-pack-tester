#!/usr/bin/env python3
"""
gen_relay_io.py — Sinh PCB board relay-io (B5) bằng pcbnew (KiCad 10). CLEAN-ROOM (Red-Blue).
Chạy bằng Python CỦA KiCad: <KiCad>\\bin\\python.exe gen_relay_io.py <out.kicad_pcb>

Board relay-io: driver relay/contactor 4 kênh x {C1,R1,BMS+,KL15} = 16 ngõ ra, qua 2 IC
driver array (ULN2803-class, SOIC-16). Đọc 8 aux feedback. Flyback diode cho mỗi kênh thấp.
Output: .kicad_pcb + .dsn (Specctra) cho Freerouting.
Pin assignment là ĐẠI DIỆN (PoC tự động sinh PCB + định tuyến), chưa phải netlist sản xuất.
"""
import sys, os, pcbnew

FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)
def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()

    # ---------- nets ----------
    net_names = ["GND", "+24V", "+3V3"]
    net_names += ["CTRL%d" % i for i in range(1, 17)]
    net_names += ["RLY%d" % i for i in range(1, 17)]
    net_names += ["FB%d" % i for i in range(1, 9)]
    nets = {}
    for n in net_names:
        ni = pcbnew.NETINFO_ITEM(b, n); b.Add(ni); nets[n] = ni

    def add_fp(libdir, name, ref, val, x, y, rot=0):
        fp = pcbnew.FootprintLoad(lib(libdir), name)
        if fp is None:
            raise RuntimeError("khong load duoc footprint: %s/%s" % (libdir, name))
        b.Add(fp); fp.SetReference(ref); fp.SetValue(val)
        fp.SetPosition(P(x, y))
        if rot: fp.SetOrientationDegrees(rot)
        return fp

    def pad(fp, num):
        for p in fp.Pads():
            if p.GetNumber() == str(num): return p
        return None
    def connect(fp, num, netname):
        pd = pad(fp, num)
        if pd is not None: pd.SetNet(nets[netname])

    # ---------- U1, U2 driver array SOIC-16 ----------
    # Quy ước: pad 1..8 = ngõ vào CTRL ; pad 9..16 = ngõ ra RLY (ULN-class input/output).
    def driver(ref, x, y, base):
        u = add_fp("Package_SO.pretty", "SOIC-16_3.9x9.9mm_P1.27mm", ref, "ULN2803A", x, y)
        for k in range(8):
            connect(u, 1 + k, "CTRL%d" % (base + k))   # inputs
            connect(u, 9 + k, "RLY%d" % (base + k))    # outputs
        return u
    U1 = driver("U1", 35, 35, 1)    # kênh 1..8
    U2 = driver("U2", 35, 55, 9)    # kênh 9..16

    # ---------- D1..D8 flyback (SOD-123): RLY <-> +24V ----------
    # pad1 = +24V (common), pad2 = RLYn (clamp)
    for i in range(8):
        d = add_fp("Diode_SMD.pretty", "D_SOD-123", "D%d" % (i + 1), "S4", 55, 30 + i * 4)
        connect(d, 1, "+24V"); connect(d, 2, "RLY%d" % (i + 1))

    # ---------- J1 header tới controller (2x14 = 28 chân) ----------
    # 16 CTRL + 8 FB + +24V + GND + +3V3 = 27 ; chân 28 = GND dự phòng.
    j1 = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_2x14_P2.54mm_Vertical", "J1", "CTRL_IO", 80, 45)
    j1map = {}
    pn = 1
    for i in range(1, 17): j1map[pn] = "CTRL%d" % i; pn += 1          # 1..16
    for i in range(1, 9):  j1map[pn] = "FB%d" % i;   pn += 1          # 17..24
    j1map[25] = "+24V"; j1map[26] = "GND"; j1map[27] = "+3V3"; j1map[28] = "GND"
    for num, net in j1map.items():
        connect(j1, num, net)

    # ---------- J2..J5 terminal ngõ relay (1x04) : C1/R1/BMS+/KL15 ----------
    # Mỗi connector = 1 kênh vật lý; 4 chân = 4 RLY nets cho {C1,R1,BMS+,KL15}.
    term_x = 100
    for ch in range(4):
        ref = "J%d" % (ch + 2)
        jt = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_1x04_P2.54mm_Vertical",
                    ref, "RLY_OUT", term_x, 25 + ch * 12, 90)
        for k in range(4):
            connect(jt, 1 + k, "RLY%d" % (ch * 4 + k + 1))

    # ---------- decoupling caps 0402 (gần IC) ----------
    caps = [("C1", 28, 30, "+3V3"), ("C2", 28, 50, "+3V3"),
            ("C3", 48, 48, "+24V"), ("C4", 48, 62, "+24V")]
    for ref, x, y, hi in caps:
        c = add_fp("Capacitor_SMD.pretty", "C_0402_1005Metric", ref, "100nF", x, y)
        connect(c, 1, hi); connect(c, 2, "GND")

    # ---------- pull resistors 0805 trên FB (pull-up +3V3) ----------
    for i in range(8):
        r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R%d" % (i + 1), "10k", 68, 25 + i * 3)
        connect(r, 1, "FB%d" % (i + 1)); connect(r, 2, "+3V3")

    # ---------- board outline 100 x 70 mm ----------
    def seg(x1, y1, x2, y2):
        s = pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1, y1)); s.SetEnd(P(x2, y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    X0, Y0, X1, Y1 = 10, 10, 110, 80
    seg(X0, Y0, X1, Y0); seg(X1, Y0, X1, Y1); seg(X1, Y1, X0, Y1); seg(X0, Y1, X0, Y0)

    ds = b.GetDesignSettings()
    ds.SetCopperLayerCount(2)

    os.makedirs(os.path.dirname(out), exist_ok=True)
    pcbnew.SaveBoard(out, b)
    dsn = out.replace(".kicad_pcb", ".dsn")
    ok = pcbnew.ExportSpecctraDSN(b, dsn)
    print("saved:", out)
    print("DSN:", dsn, "ok=", ok)
    print("components:", len(b.GetFootprints()), "nets:", b.GetNetCount())

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\relay-io\relay-io.kicad_pcb"
    main(out)
