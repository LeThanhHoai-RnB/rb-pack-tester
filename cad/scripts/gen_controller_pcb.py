#!/usr/bin/env python3
"""
gen_controller_pcb.py — Board B1 Controller (SBC carrier) PoC (CLEAN-ROOM, Red-Blue).
Carrier mang SoM Linux (đại diện header 2x40) + MCU an toàn phụ STM32G0, lo nguồn/IO/connector.
Placement theo luồng: PWR/SPI (trái) -> SoM (giữa) -> xcvr + connector (phải/mép).
Pinout ĐẠI DIỆN cho PoC (chốt cuối bằng CubeMX/datasheet SoM). Freerouting chỉ cho tín hiệu.
Chạy: <KiCad python> gen_controller_pcb.py <out.kicad_pcb>
"""
import sys, os, pcbnew
FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)
def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()
    names = ["GND","+5V","+3V3","SPI_SCK","SPI_MISO","SPI_MOSI","SPI_CS","STRAP0","STRAP1",
             "CAN_TX","CAN_RX","CAN_H","CAN_L","RS485_RO","RS485_DI","RS485_A","RS485_B",
             "UART_TX","UART_RX","EPO_IN","ILOCK_IN","LAMP_OUT","RELAY_CMD","WDOG",
             "AIN1","AIN2","AIN3","AIN4"]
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
        if pd is not None and net in nets: pd.SetNet(nets[net])
    def decap_near(fp, pwr_net="+3V3"):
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

    # ===== NGUỒN (trái-trên) =====
    J11 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x02_P2.54mm_Vertical","J11","5V_IN",12,100)
    conn(J11,1,"+5V"); conn(J11,2,"GND")
    U5 = add("Package_TO_SOT_SMD.pretty","SOT-223-3_TabPin2","U5","AMS1117-3V3",30,100)
    conn(U5,1,"+5V"); conn(U5,2,"GND"); conn(U5,3,"+3V3")
    decap_near(U5,"+3V3"); decap_near(U5,"+5V")

    # ===== SPI header (mép trái) khớp J1 bridge =====
    J1 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x08_P2.54mm_Vertical","J1","SPI",12,55,90)
    for num,net in ((1,"SPI_SCK"),(2,"SPI_MISO"),(3,"SPI_MOSI"),(4,"SPI_CS"),
                    (5,"STRAP0"),(6,"STRAP1"),(7,"+3V3"),(8,"GND")):
        conn(J1,num,net)
    # mezzanine stack (trái-dưới)
    J10 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_2x10_P2.54mm_Vertical","J10","MEZZ",14,22)
    for num,net in ((1,"+3V3"),(2,"GND"),(3,"SPI_SCK"),(4,"SPI_MISO"),(5,"SPI_MOSI"),
                    (6,"SPI_CS"),(7,"CAN_TX"),(8,"CAN_RX"),(9,"+5V"),(10,"GND")):
        conn(J10,num,net)

    # ===== SoM socket (giữa) — header 2x40 đại diện =====
    U1 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_2x40_P2.54mm_Vertical","U1","SoM_LinuxA7",70,60,90)
    for p in (1,2): conn(U1,p,"+5V")
    for p in (3,4): conn(U1,p,"+3V3")
    for p in (5,6,39,40,79,80): conn(U1,p,"GND")
    for p,net in ((10,"SPI_SCK"),(11,"SPI_MISO"),(12,"SPI_MOSI"),(13,"SPI_CS"),
                  (14,"STRAP0"),(15,"STRAP1"),(20,"CAN_TX"),(21,"CAN_RX"),
                  (24,"RS485_RO"),(25,"RS485_DI"),(30,"UART_TX"),(31,"UART_RX"),
                  (34,"EPO_IN"),(35,"ILOCK_IN"),(36,"LAMP_OUT"),(37,"RELAY_CMD"),(38,"WDOG"),
                  (60,"AIN1"),(61,"AIN2"),(62,"AIN3"),(63,"AIN4")):
        conn(U1,p,net)
    decap_near(U1,"+3V3"); decap_near(U1,"+3V3"); decap_near(U1,"+5V"); decap_near(U1,"+5V")

    # ===== MCU an toàn phụ STM32G0 (phải-trên) =====
    U2 = add("Package_QFP.pretty","LQFP-48_7x7mm_P0.5mm","U2","STM32G031",108,95)
    conn(U2,1,"+3V3"); conn(U2,24,"GND"); conn(U2,36,"GND")
    conn(U2,12,"WDOG"); conn(U2,13,"EPO_IN"); conn(U2,14,"RELAY_CMD"); conn(U2,15,"LAMP_OUT")
    decap_near(U2,"+3V3"); decap_near(U2,"+3V3")

    # ===== CAN xcvr + terminator + connector (phải) =====
    U3 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U3","TJA1443",100,35)
    conn(U3,1,"CAN_TX"); conn(U3,2,"GND"); conn(U3,3,"+3V3"); conn(U3,4,"CAN_RX")
    conn(U3,6,"CAN_L"); conn(U3,7,"CAN_H"); decap_near(U3,"+3V3")
    R1 = add("Resistor_SMD.pretty","R_0805_2012Metric","R1","120R",112,35)
    conn(R1,1,"CAN_H"); conn(R1,2,"CAN_L")
    J2 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x03_P2.54mm_Vertical","J2","CAN",128,35)
    conn(J2,1,"CAN_H"); conn(J2,2,"CAN_L"); conn(J2,3,"GND")

    # ===== RS485 xcvr + connector (phải) =====
    U4 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U4","MAX3485",100,55)
    conn(U4,1,"RS485_RO"); conn(U4,4,"RS485_DI"); conn(U4,5,"GND"); conn(U4,8,"+3V3")
    conn(U4,6,"RS485_A"); conn(U4,7,"RS485_B"); decap_near(U4,"+3V3")
    J3 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x03_P2.54mm_Vertical","J3","RS485",128,55)
    conn(J3,1,"RS485_A"); conn(J3,2,"RS485_B"); conn(J3,3,"GND")

    # ===== UART HMI =====
    J4 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x04_P2.54mm_Vertical","J4","UART",128,70)
    conn(J4,1,"UART_TX"); conn(J4,2,"UART_RX"); conn(J4,3,"+5V"); conn(J4,4,"GND")

    # ===== GPIO an toàn =====
    J8 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_2x08_P2.54mm_Vertical","J8","SAFE_IO",108,72)
    conn(J8,1,"EPO_IN"); conn(J8,2,"GND"); conn(J8,3,"ILOCK_IN"); conn(J8,4,"GND")
    conn(J8,5,"LAMP_OUT"); conn(J8,6,"GND"); conn(J8,7,"RELAY_CMD"); conn(J8,8,"GND")

    # ===== Analog-in từ B6 =====
    J9 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x06_P2.54mm_Vertical","J9","AIN",128,88)
    conn(J9,1,"AIN1"); conn(J9,2,"AIN2"); conn(J9,3,"AIN3"); conn(J9,4,"AIN4"); conn(J9,6,"GND")

    # ===== Ethernet x2 + USB (mép trên/phải) — chủ yếu cơ khí =====
    add("Connector_RJ.pretty","RJ45_Amphenol_RJHSE5380","J5","ETH0",95,108)
    add("Connector_RJ.pretty","RJ45_Amphenol_RJHSE5380","J6","ETH1",120,108)
    J7 = add("Connector_USB.pretty","USB_A_Molex_105057_Vertical","J7","USB",148,80)
    conn(J7,1,"+5V"); conn(J7,4,"GND")

    # ===== board outline =====
    X0,Y0,X1,Y1 = 2,6,160,116
    def seg(x1,y1,x2,y2):
        s=pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1,y1)); s.SetEnd(P(x2,y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    seg(X0,Y0,X1,Y0); seg(X1,Y0,X1,Y1); seg(X1,Y1,X0,Y1); seg(X0,Y1,X0,Y0)

    # ===== GROUND PLANE lớp đáy =====
    try:
        z = pcbnew.ZONE(b); z.SetLayer(pcbnew.B_Cu); z.SetNet(nets["GND"])
        poly = z.Outline(); poly.NewOutline()
        for (x,y) in [(X0+1,Y0+1),(X1-1,Y0+1),(X1-1,Y1-1),(X0+1,Y1-1)]:
            poly.Append(mm(x), mm(y))
        b.Add(z); pcbnew.ZONE_FILLER(b).Fill(b.Zones())
        print("ground plane: OK")
    except Exception as e:
        print("ground plane loi:", e)

    os.makedirs(os.path.dirname(out), exist_ok=True)
    pcbnew.SaveBoard(out, b)
    ok = pcbnew.ExportSpecctraDSN(b, out.replace(".kicad_pcb",".dsn"))
    print("saved:", out, "DSN ok=", ok, "| comps:", len(b.GetFootprints()), "nets:", b.GetNetCount())

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv)>1 else r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\controller\controller.kicad_pcb"
    main(out)
