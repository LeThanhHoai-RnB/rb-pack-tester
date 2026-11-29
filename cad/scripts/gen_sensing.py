#!/usr/bin/env python3
"""
gen_sensing.py — Sinh PCB board SENSING (B6) bằng pcbnew (KiCad 10). CLEAN-ROOM (Red-Blue).
Chạy bằng Python CỦA KiCad: <KiCad>\\bin\\python.exe gen_sensing.py <out.kicad_pcb>

Board: đo V/I/T cách ly 1 kênh (phía control), xuất SPI lên controller.
  U1 = ADC cách ly (AMC1304/ADS131-class) SOIC-16
  U2 = digital isolator SOIC-16 (cách ly SPI HV<->control)
  U3,U4 = op-amp SOIC-8 (điều hoà tín hiệu áp & shunt)
  J1 = SPI tới controller PinHeader_1x08
  J2 = analog in PinHeader_1x06
  Caps 0402 decoupling + bulk; R0805 chia áp/gain.
Pin assignment là ĐẠI DIỆN (chưa phải pinout linh kiện cuối). Mục tiêu: tự sinh PCB + định tuyến.
"""
import sys, os, pcbnew

FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)
def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()

    # ---- nets ----
    net_names = [
        "GND", "ISO_GND", "+3V3", "ISO_VDD",
        "SPI_SCK", "SPI_MISO", "SPI_MOSI", "SPI_CS", "DRDY",
        # SPI phía cách ly (HV side) giữa ADC và isolator
        "ISO_SCK", "ISO_MISO", "ISO_MOSI", "ISO_CS", "ISO_DRDY",
        # analog
        "ANA_V", "ANA_I", "ANA_T",
        "V_IN_P", "V_IN_N", "ISH_P", "ISH_N", "TEMP_IN",
    ]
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

    # ---- U1 ADC cách ly SOIC-16 (phía HV đo shunt/áp, xuất SPI cách ly) ----
    # Quy ước pin (đại diện): 1=ISO_VDD 2=ISO_GND 3=AIN_V+ 4=AIN_V- 5=AIN_I+ 6=AIN_I-
    #   7=TEMP 8=ISO_GND  9=ISO_SCK 10=ISO_MOSI 11=ISO_MISO 12=ISO_CS 13=ISO_DRDY
    #   14=ISO_VDD 15=ISO_GND 16=ISO_VDD
    U1 = add_fp("Package_SO.pretty", "SOIC-16_3.9x9.9mm_P1.27mm", "U1", "AMC1304", 30, 30)
    connect(U1, 1, "ISO_VDD"); connect(U1, 2, "ISO_GND")
    connect(U1, 3, "ANA_V"); connect(U1, 4, "ISO_GND")
    connect(U1, 5, "ANA_I"); connect(U1, 6, "ISO_GND")
    connect(U1, 7, "ANA_T"); connect(U1, 8, "ISO_GND")
    connect(U1, 9, "ISO_SCK"); connect(U1, 10, "ISO_MOSI"); connect(U1, 11, "ISO_MISO")
    connect(U1, 12, "ISO_CS"); connect(U1, 13, "ISO_DRDY")
    connect(U1, 14, "ISO_VDD"); connect(U1, 15, "ISO_GND"); connect(U1, 16, "ISO_VDD")

    # ---- U2 digital isolator SOIC-16 (cách ly SPI: HV side <-> control side) ----
    # side A (control, pins 1-8): VDD/GND + SCK,MOSI,MISO,CS,DRDY
    #   1=+3V3 2=SPI_SCK 3=SPI_MOSI 4=SPI_MISO 5=SPI_CS 6=SPI_DRDY(=DRDY) 7=NC 8=GND
    # side B (ISO, pins 9-16): ISO_VDD/ISO_GND + ISO_*
    #   9=ISO_GND 10=ISO_DRDY 11=ISO_CS 12=ISO_MISO 13=ISO_MOSI 14=ISO_SCK 15=NC 16=ISO_VDD
    U2 = add_fp("Package_SO.pretty", "SOIC-16_3.9x9.9mm_P1.27mm", "U2", "ISO7741", 55, 30)
    connect(U2, 1, "+3V3"); connect(U2, 2, "SPI_SCK"); connect(U2, 3, "SPI_MOSI")
    connect(U2, 4, "SPI_MISO"); connect(U2, 5, "SPI_CS"); connect(U2, 6, "DRDY")
    connect(U2, 8, "GND")
    connect(U2, 9, "ISO_GND"); connect(U2, 10, "ISO_DRDY"); connect(U2, 11, "ISO_CS")
    connect(U2, 12, "ISO_MISO"); connect(U2, 13, "ISO_MOSI"); connect(U2, 14, "ISO_SCK")
    connect(U2, 16, "ISO_VDD")

    # ---- U3 op-amp SOIC-8: điều hoà tín hiệu ÁP (chia áp V_IN -> ANA_V) ----
    #   1=OUT(ANA_V) 2=IN- 3=IN+(V_IN qua chia áp) 4=ISO_GND 5=NC 6=NC 7=ISO_VDD 8=NC
    U3 = add_fp("Package_SO.pretty", "SOIC-8_3.9x4.9mm_P1.27mm", "U3", "OPA320", 25, 52)
    connect(U3, 1, "ANA_V"); connect(U3, 2, "ANA_V"); connect(U3, 3, "V_IN_P")
    connect(U3, 4, "ISO_GND"); connect(U3, 7, "ISO_VDD")

    # ---- U4 op-amp SOIC-8: khuếch đại SHUNT (ISH_P/ISH_N -> ANA_I) ----
    U4 = add_fp("Package_SO.pretty", "SOIC-8_3.9x4.9mm_P1.27mm", "U4", "OPA320", 45, 52)
    connect(U4, 1, "ANA_I"); connect(U4, 2, "ISH_N"); connect(U4, 3, "ISH_P")
    connect(U4, 4, "ISO_GND"); connect(U4, 7, "ISO_VDD")

    # ---- J1 SPI tới controller 1x08: SCK,MISO,MOSI,CS,+3V3,GND,DRDY,GND ----
    J1 = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_1x08_P2.54mm_Vertical", "J1", "SPI", 72, 20, 90)
    for num, net in ((1, "SPI_SCK"), (2, "SPI_MISO"), (3, "SPI_MOSI"), (4, "SPI_CS"),
                     (5, "+3V3"), (6, "GND"), (7, "DRDY"), (8, "GND")):
        connect(J1, num, net)

    # ---- J2 analog in 1x06: V+,V-,ISH+,ISH-,TEMP,GND ----
    J2 = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_1x06_P2.54mm_Vertical", "J2", "ANA_IN", 15, 42, 90)
    for num, net in ((1, "V_IN_P"), (2, "V_IN_N"), (3, "ISH_P"), (4, "ISH_N"),
                     (5, "TEMP_IN"), (6, "ISO_GND")):
        connect(J2, num, net)

    # V_IN_N và TEMP_IN -> ref sang ISO_GND / ANA_T qua op-amp network (đại diện)
    # TEMP_IN nối thẳng ANA_T qua R (xử lý ở resistor bên dưới)

    # ---- decoupling caps 0402 ----
    # control side (+3V3/GND)
    caps_ctrl = [("C1", 60, 22), ("C2", 66, 22), ("C3", 72, 34)]
    for ref, x, y in caps_ctrl:
        c = add_fp("Capacitor_SMD.pretty", "C_0402_1005Metric", ref, "100nF", x, y)
        connect(c, 1, "+3V3"); connect(c, 2, "GND")
    # ISO side (ISO_VDD/ISO_GND)
    caps_iso = [("C4", 24, 22), ("C5", 36, 22), ("C6", 49, 22), ("C7", 35, 46)]
    for ref, x, y in caps_iso:
        c = add_fp("Capacitor_SMD.pretty", "C_0402_1005Metric", ref, "100nF", x, y)
        connect(c, 1, "ISO_VDD"); connect(c, 2, "ISO_GND")
    # bulk caps (0402 làm đại diện)
    c = add_fp("Capacitor_SMD.pretty", "C_0402_1005Metric", "C8", "10uF", 62, 34)
    connect(c, 1, "+3V3"); connect(c, 2, "GND")
    c = add_fp("Capacitor_SMD.pretty", "C_0402_1005Metric", "C9", "10uF", 30, 46)
    connect(c, 1, "ISO_VDD"); connect(c, 2, "ISO_GND")

    # ---- resistors R0805: chia áp & gain ----
    # R1,R2 chia áp V_IN_P (V_IN_P -> ANA? ). R1: V_IN_P..V_IN_N (top), R2: V_IN_P..ISO_GND
    r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R1", "100k", 18, 55)
    connect(r, 1, "V_IN_P"); connect(r, 2, "V_IN_N")
    r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R2", "10k", 18, 60)
    connect(r, 1, "V_IN_P"); connect(r, 2, "ISO_GND")
    # R3 feedback op-amp áp (ANA_V -> V_IN_N)
    r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R3", "10k", 25, 60)
    connect(r, 1, "ANA_V"); connect(r, 2, "V_IN_N")
    # R4,R5 gain shunt op-amp
    r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R4", "1k", 45, 60)
    connect(r, 1, "ISH_N"); connect(r, 2, "ISO_GND")
    r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R5", "47k", 52, 60)
    connect(r, 1, "ANA_I"); connect(r, 2, "ISH_N")
    # R6 TEMP conditioning: TEMP_IN -> ANA_T
    r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R6", "10k", 55, 55)
    connect(r, 1, "TEMP_IN"); connect(r, 2, "ANA_T")
    # R7 pull TEMP_IN tới ISO_VDD
    r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", "R7", "10k", 60, 55)
    connect(r, 1, "TEMP_IN"); connect(r, 2, "ISO_VDD")

    # ---- board outline 80 x 60 mm ----
    def seg(x1, y1, x2, y2):
        s = pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1, y1)); s.SetEnd(P(x2, y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    X0, Y0, X1, Y1 = 10, 10, 90, 70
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
    out = sys.argv[1] if len(sys.argv) > 1 else r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\sensing\sensing.kicad_pcb"
    main(out)
