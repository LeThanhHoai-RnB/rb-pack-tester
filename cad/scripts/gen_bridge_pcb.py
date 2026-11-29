#!/usr/bin/env python3
"""
gen_bridge_pcb.py — Sinh PCB board Bridge CAN-FD (B2) bằng pcbnew (KiCad 10). CLEAN-ROOM (Red-Blue).
Chạy bằng Python CỦA KiCad: <KiCad>\bin\python.exe gen_bridge_pcb.py <out.kicad_pcb>
PoC pipeline: tạo footprint + net + placement + outline + DSN. Pin assignment là ĐẠI DIỆN
(chưa phải pinout STM32 cuối — cần CubeMX). Mục tiêu: chứng minh tự động sinh PCB + định tuyến.
"""
import sys, os, pcbnew

FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)

def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()

    # ---- nets ----
    net_names = ["GND","+3V3","SPI_SCK","SPI_MISO","SPI_MOSI","SPI_CS","STRAP0","STRAP1",
                 "CAN1_TX","CAN1_RX","CAN1_H","CAN1_L",
                 "CAN2_TX","CAN2_RX","CAN2_H","CAN2_L",
                 "CAN3_TX","CAN3_RX","CAN3_H","CAN3_L"]
    nets = {}
    for n in net_names:
        ni = pcbnew.NETINFO_ITEM(b, n); b.Add(ni); nets[n] = ni

    def add_fp(libdir, name, ref, val, x, y, rot=0):
        fp = pcbnew.FootprintLoad(lib(libdir), name)
        if fp is None: raise RuntimeError("khong load duoc footprint: %s/%s" % (libdir, name))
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

    # ---- MCU STM32G474 LQFP-64 ----
    U1 = add_fp("Package_QFP.pretty", "LQFP-64_10x10mm_P0.5mm", "U1", "STM32G474RET6", 60, 45)
    # power pads (VDD/VSS LQFP64 STM32G4 — đại diện) + VDDA
    for p in (32, 48, 64, 19): connect(U1, p, "+3V3")
    for p in (18, 31, 47, 63, 20): connect(U1, p, "GND")
    # SPI1 (đại diện: PA5/6/7 + PA4) -> chọn pad plausibly
    connect(U1, 29, "SPI_SCK"); connect(U1, 30, "SPI_MISO"); connect(U1, 33, "SPI_MOSI"); connect(U1, 28, "SPI_CS")
    # strap
    connect(U1, 2, "STRAP0"); connect(U1, 3, "STRAP1")
    # FDCAN1/2/3 TX/RX (đại diện)
    for sig,p in (("CAN1_TX",21),("CAN1_RX",22),("CAN2_TX",23),("CAN2_RX",24),("CAN3_TX",25),("CAN3_RX",26)):
        connect(U1, p, sig)

    # ---- 3x CAN transceiver SOIC-8 ----
    # chân SOIC-8 transceiver điển hình: 1=TXD 2=GND 3=VCC 4=RXD 5=Vio/STB 6=CANL 7=CANH 8=STB/EN
    def can_xcvr(ref, x, y, txd, rxd, canh, canl):
        u = add_fp("Package_SO.pretty", "SOIC-8_3.9x4.9mm_P1.27mm", ref, "TJA1443", x, y)
        connect(u,1,txd); connect(u,2,"GND"); connect(u,3,"+3V3"); connect(u,4,rxd)
        connect(u,6,canl); connect(u,7,canh)
        return u
    can_xcvr("U2", 85, 25, "CAN1_TX","CAN1_RX","CAN1_H","CAN1_L")
    can_xcvr("U3", 85, 45, "CAN2_TX","CAN2_RX","CAN2_H","CAN2_L")
    can_xcvr("U4", 85, 65, "CAN3_TX","CAN3_RX","CAN3_H","CAN3_L")

    # ---- connectors ----
    # SPI tới controller 1x08: SCK,MISO,MOSI,CS,STRAP0,STRAP1,3V3,GND
    j1 = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_1x08_P2.54mm_Vertical", "J1", "SPI", 20, 20, 90)
    for num,net in ((1,"SPI_SCK"),(2,"SPI_MISO"),(3,"SPI_MOSI"),(4,"SPI_CS"),(5,"STRAP0"),(6,"STRAP1"),(7,"+3V3"),(8,"GND")):
        connect(j1, num, net)
    # 3x CAN out 1x03: H,L,GND
    for i,(ref,yy,h,l) in enumerate([("J2",25,"CAN1_H","CAN1_L"),("J3",45,"CAN2_H","CAN2_L"),("J4",65,"CAN3_H","CAN3_L")]):
        jc = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_1x03_P2.54mm_Vertical", ref, "CAN", 108, yy)
        connect(jc,1,h); connect(jc,2,l); connect(jc,3,"GND")

    # ---- decoupling caps 0402 gần mỗi IC (3V3-GND) ----
    caps = [("C1",50,33),("C2",70,33),("C3",60,58),("C4",78,25),("C5",78,45),("C6",78,65)]
    for ref,x,y in caps:
        c = add_fp("Capacitor_SMD.pretty", "C_0402_1005Metric", ref, "100nF", x, y)
        connect(c,1,"+3V3"); connect(c,2,"GND")

    # ---- 120R terminator (R0805) mỗi CAN ----
    for i,(ref,yy,h,l) in enumerate([("R1",28,"CAN1_H","CAN1_L"),("R2",48,"CAN2_H","CAN2_L"),("R3",68,"CAN3_H","CAN3_L")]):
        r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", ref, "120R", 98, yy)
        connect(r,1,h); connect(r,2,l)

    # ---- board outline 115 x 80 mm ----
    def seg(x1,y1,x2,y2):
        s=pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1,y1)); s.SetEnd(P(x2,y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    X0,Y0,X1,Y1 = 10,10,120,85
    seg(X0,Y0,X1,Y0); seg(X1,Y0,X1,Y1); seg(X1,Y1,X0,Y1); seg(X0,Y1,X0,Y0)

    # ---- design rules cơ bản (cho Freerouting qua DSN) ----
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
    out = sys.argv[1] if len(sys.argv) > 1 else r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\bridge\bridge.kicad_pcb"
    main(out)
