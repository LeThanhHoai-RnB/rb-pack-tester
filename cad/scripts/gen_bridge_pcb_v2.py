#!/usr/bin/env python3
"""
gen_bridge_pcb_v2.py — Bridge CAN-FD board với PLACEMENT HỢP LÝ (CLEAN-ROOM, Red-Blue).
Cải tiến so với v1: (1) đặt theo luồng tín hiệu trái->phải, (2) tụ decoupling SÁT chân nguồn IC,
(3) connector ra MÉP board, (4) GROUND PLANE lớp đáy (zone GND). Vẫn là PoC: pinout đại diện.
Chạy: <KiCad python> gen_bridge_pcb_v2.py <out.kicad_pcb>
"""
import sys, os, pcbnew
FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)
def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()
    names = ["GND","+3V3","SPI_SCK","SPI_MISO","SPI_MOSI","SPI_CS","STRAP0","STRAP1",
             "CAN1_TX","CAN1_RX","CAN1_H","CAN1_L","CAN2_TX","CAN2_RX","CAN2_H","CAN2_L",
             "CAN3_TX","CAN3_RX","CAN3_H","CAN3_L"]
    nets = {}
    for n in names:
        ni = pcbnew.NETINFO_ITEM(b, n); b.Add(ni); nets[n] = ni

    _cap = [0]
    def add(libdir, name, ref, val, x, y, rot=0):
        fp = pcbnew.FootprintLoad(lib(libdir), name)
        if fp is None: raise RuntimeError("footprint? %s/%s" % (libdir, name))
        b.Add(fp); fp.SetReference(ref); fp.SetValue(val); fp.SetPosition(P(x, y))
        if rot: fp.SetOrientationDegrees(rot)
        return fp
    def pad(fp, num):
        for p in fp.Pads():
            if p.GetNumber() == str(num): return p
    def conn(fp, num, net):
        pd = pad(fp, num)
        if pd is not None: pd.SetNet(nets[net])
    def decap_near(fp, pwr_net="+3V3"):
        """đặt 1 tụ 0402 SÁT 1 pad nguồn của fp."""
        pos = None
        for p in fp.Pads():
            if p.GetNet() and p.GetNet().GetNetname() == pwr_net:
                pos = p.GetPosition(); break
        if pos is None: pos = fp.GetPosition()
        _cap[0] += 1
        c = pcbnew.FootprintLoad(lib("Capacitor_SMD.pretty"), "C_0402_1005Metric")
        b.Add(c); c.SetReference("C%d" % _cap[0]); c.SetValue("100nF")
        c.SetPosition(pcbnew.VECTOR2I(pos.x + mm(1.8), pos.y + mm(1.2)))
        c.Pads()[0].SetNet(nets[pwr_net]); c.Pads()[1].SetNet(nets["GND"])

    # ===== PLACEMENT theo luồng: SPI(trái) -> MCU(giữa) -> xcvr(phải) -> CAN conn(mép phải) =====
    # J1 SPI header ở MÉP TRÁI
    J1 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x08_P2.54mm_Vertical","J1","SPI",8,45,90)
    for num,net in ((1,"SPI_SCK"),(2,"SPI_MISO"),(3,"SPI_MOSI"),(4,"SPI_CS"),(5,"STRAP0"),(6,"STRAP1"),(7,"+3V3"),(8,"GND")):
        conn(J1, num, net)
    # U1 MCU giữa
    U1 = add("Package_QFP.pretty","LQFP-64_10x10mm_P0.5mm","U1","STM32G474RET6",42,45)
    for p in (32,48,64,19): conn(U1,p,"+3V3")
    for p in (18,31,47,63,20): conn(U1,p,"GND")
    conn(U1,29,"SPI_SCK"); conn(U1,30,"SPI_MISO"); conn(U1,33,"SPI_MOSI"); conn(U1,28,"SPI_CS")
    conn(U1,2,"STRAP0"); conn(U1,3,"STRAP1")
    for sig,p in (("CAN1_TX",21),("CAN1_RX",22),("CAN2_TX",23),("CAN2_RX",24),("CAN3_TX",25),("CAN3_RX",26)):
        conn(U1,p,sig)
    decap_near(U1); decap_near(U1); decap_near(U1); decap_near(U1)   # 4 decap quanh MCU (sát pad 3V3)
    # xcvr phải, mỗi cái 1 decap sát + 120R terminator; CAN conn ra MÉP phải
    def chan(iref, jref, rref, y, tx, rx, h, l):
        U = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm",iref,"TJA1443",80,y)
        conn(U,1,tx); conn(U,2,"GND"); conn(U,3,"+3V3"); conn(U,4,rx); conn(U,6,l); conn(U,7,h)
        decap_near(U)
        R = add("Resistor_SMD.pretty","R_0805_2012Metric",rref,"120R",92,y)
        conn(R,1,h); conn(R,2,l)
        J = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x03_P2.54mm_Vertical",jref,"CAN",112,y)
        conn(J,1,h); conn(J,2,l); conn(J,3,"GND")
    chan("U2","J2","R1",22,"CAN1_TX","CAN1_RX","CAN1_H","CAN1_L")
    chan("U3","J3","R2",45,"CAN2_TX","CAN2_RX","CAN2_H","CAN2_L")
    chan("U4","J4","R3",68,"CAN3_TX","CAN3_RX","CAN3_H","CAN3_L")

    # ===== board outline =====
    X0,Y0,X1,Y1 = 2,8,120,82
    def seg(x1,y1,x2,y2):
        s=pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1,y1)); s.SetEnd(P(x2,y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    seg(X0,Y0,X1,Y0); seg(X1,Y0,X1,Y1); seg(X1,Y1,X0,Y1); seg(X0,Y1,X0,Y0)

    # ===== GROUND PLANE lớp đáy (zone GND) =====
    try:
        z = pcbnew.ZONE(b); z.SetLayer(pcbnew.B_Cu); z.SetNet(nets["GND"])
        poly = z.Outline(); poly.NewOutline()
        for (x,y) in [(X0+1,Y0+1),(X1-1,Y0+1),(X1-1,Y1-1),(X0+1,Y1-1)]:
            poly.Append(mm(x), mm(y))
        b.Add(z)
        pcbnew.ZONE_FILLER(b).Fill(b.Zones())
        print("ground plane: OK")
    except Exception as e:
        print("ground plane loi:", e)

    os.makedirs(os.path.dirname(out), exist_ok=True)
    pcbnew.SaveBoard(out, b)
    ok = pcbnew.ExportSpecctraDSN(b, out.replace(".kicad_pcb",".dsn"))
    print("saved:", out, "DSN ok=", ok, "| comps:", len(b.GetFootprints()), "nets:", b.GetNetCount())

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv)>1 else r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\bridge-v2\bridge-v2.kicad_pcb"
    main(out)
