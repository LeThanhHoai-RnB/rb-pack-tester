#!/usr/bin/env python3
"""
gen_controller_pcb.py — Board B1 Controller (SBC carrier) PoC v2 (CLEAN-ROOM, Red-Blue).
SoM Linux = 2 board-to-board connector 2x20 (P1/P2, như SoM thật) + MCU an toàn phụ STM32G0.
CẢI TIẾN: (1) outline TỰ bám bounding-box toàn bộ linh kiện + lề -> không còn linh kiện ngoài board;
(2) placement dãn theo 3 băng (trái nguồn/SPI, giữa SoM, phải xcvr/connector); (3) ground plane;
(4) TỰ KIỂM mọi pad nằm trong outline, in PASS/FAIL. Pinout ĐẠI DIỆN (chốt cuối bằng CubeMX).
Chạy: <KiCad python> gen_controller_pcb.py <out.kicad_pcb>
"""
import sys, os, pcbnew
FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
MARGIN = 8.0  # lề board quanh linh kiện (mm)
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
    _seen = {}
    def decap_near(fp, pwr_net="+3V3"):
        """đặt 1 tụ 0402 gần IC, TRẢI ngang để NHIỀU tụ cùng IC không chồng nhau.
        Đặt BÊN DƯỚI thân IC (ngoài ruộng pad), không dùng cho header nhiều chân."""
        bb = fp.GetBoundingBox()
        base_x = pcbnew.ToMM(bb.GetLeft()); base_y = pcbnew.ToMM(bb.GetBottom())
        ref = fp.GetReference(); k = _seen.get(ref, 0); _seen[ref] = k + 1
        _cap[0] += 1
        c = pcbnew.FootprintLoad(lib("Capacitor_SMD.pretty"), "C_0402_1005Metric")
        b.Add(c); c.SetReference("C%d" % _cap[0]); c.SetValue("100nF")
        c.SetPosition(P(base_x + 1.0 + 2.2*k, base_y + 1.4))   # xếp hàng dưới IC
        c.Pads()[0].SetNet(nets[pwr_net]); c.Pads()[1].SetNet(nets["GND"])

    # ===== BĂNG TRÁI: nguồn + SPI + mezzanine =====
    J11 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x02_P2.54mm_Vertical","J11","5V_IN",16,16)
    conn(J11,1,"+5V"); conn(J11,2,"GND")
    U5 = add("Package_TO_SOT_SMD.pretty","SOT-223-3_TabPin2","U5","AMS1117-3V3",34,16)
    conn(U5,1,"+5V"); conn(U5,2,"GND"); conn(U5,3,"+3V3")
    decap_near(U5,"+3V3"); decap_near(U5,"+5V")
    J1 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x08_P2.54mm_Vertical","J1","SPI",16,48,90)
    for num,net in ((1,"SPI_SCK"),(2,"SPI_MISO"),(3,"SPI_MOSI"),(4,"SPI_CS"),
                    (5,"STRAP0"),(6,"STRAP1"),(7,"+3V3"),(8,"GND")):
        conn(J1,num,net)
    J10 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_2x10_P2.54mm_Vertical","J10","MEZZ",26,82)
    for num,net in ((1,"+3V3"),(2,"GND"),(3,"SPI_SCK"),(4,"SPI_MISO"),(5,"SPI_MOSI"),
                    (6,"SPI_CS"),(7,"CAN_TX"),(8,"CAN_RX"),(9,"+5V"),(10,"GND")):
        conn(J10,num,net)

    # ===== BĂNG GIỮA: SoM = 2 connector 2x20 (P1 nguồn/điều khiển, P2 truyền thông) =====
    P1 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_2x20_P2.54mm_Vertical","P1","SoM_B2B_A",64,58,90)
    for p in (1,2): conn(P1,p,"+5V")
    for p in (3,4): conn(P1,p,"+3V3")
    for p in (19,20,39,40): conn(P1,p,"GND")
    for p,net in ((5,"SPI_SCK"),(6,"SPI_MISO"),(7,"SPI_MOSI"),(8,"SPI_CS"),(9,"STRAP0"),(10,"STRAP1"),
                  (11,"EPO_IN"),(12,"ILOCK_IN"),(13,"LAMP_OUT"),(14,"RELAY_CMD"),(15,"WDOG")):
        conn(P1,p,net)
    P2 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_2x20_P2.54mm_Vertical","P2","SoM_B2B_B",86,58,90)
    for p in (1,2): conn(P2,p,"+3V3")
    for p in (19,20,39,40): conn(P2,p,"GND")
    for p,net in ((3,"CAN_TX"),(4,"CAN_RX"),(5,"RS485_RO"),(6,"RS485_DI"),(7,"UART_TX"),(8,"UART_RX"),
                  (9,"AIN1"),(10,"AIN2"),(11,"AIN3"),(12,"AIN4")):
        conn(P2,p,net)

    # ===== BĂNG PHẢI: xcvr + connector + safety MCU (SÁT P2 để dây ngắn) =====
    U3 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U3","TJA1443",102,30)
    conn(U3,1,"CAN_TX"); conn(U3,2,"GND"); conn(U3,3,"+3V3"); conn(U3,4,"CAN_RX")
    conn(U3,6,"CAN_L"); conn(U3,7,"CAN_H"); decap_near(U3,"+3V3")
    R1 = add("Resistor_SMD.pretty","R_0805_2012Metric","R1","120R",112,30)
    conn(R1,1,"CAN_H"); conn(R1,2,"CAN_L")
    J2 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x03_P2.54mm_Vertical","J2","CAN",124,30)
    conn(J2,1,"CAN_H"); conn(J2,2,"CAN_L"); conn(J2,3,"GND")
    U4 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U4","MAX3485",102,52)
    conn(U4,1,"RS485_RO"); conn(U4,4,"RS485_DI"); conn(U4,5,"GND"); conn(U4,8,"+3V3")
    conn(U4,6,"RS485_A"); conn(U4,7,"RS485_B"); decap_near(U4,"+3V3")
    J3 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x03_P2.54mm_Vertical","J3","RS485",124,52)
    conn(J3,1,"RS485_A"); conn(J3,2,"RS485_B"); conn(J3,3,"GND")
    J4 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x04_P2.54mm_Vertical","J4","UART",124,66)
    conn(J4,1,"UART_TX"); conn(J4,2,"UART_RX"); conn(J4,3,"+5V"); conn(J4,4,"GND")
    U2 = add("Package_QFP.pretty","LQFP-48_7x7mm_P0.5mm","U2","STM32G031",104,86)
    conn(U2,1,"+3V3"); conn(U2,24,"GND"); conn(U2,36,"GND")
    conn(U2,12,"WDOG"); conn(U2,13,"EPO_IN"); conn(U2,14,"RELAY_CMD"); conn(U2,15,"LAMP_OUT")
    decap_near(U2,"+3V3"); decap_near(U2,"+3V3")
    J8 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_2x08_P2.54mm_Vertical","J8","SAFE_IO",122,86)
    conn(J8,1,"EPO_IN"); conn(J8,2,"GND"); conn(J8,3,"ILOCK_IN"); conn(J8,4,"GND")
    conn(J8,5,"LAMP_OUT"); conn(J8,6,"GND"); conn(J8,7,"RELAY_CMD"); conn(J8,8,"GND")
    J9 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x06_P2.54mm_Vertical","J9","AIN",116,66,90)
    conn(J9,1,"AIN1"); conn(J9,2,"AIN2"); conn(J9,3,"AIN3"); conn(J9,4,"AIN4"); conn(J9,6,"GND")

    # ===== BĂNG DƯỚI: Ethernet x2 + USB (cơ khí) =====
    add("Connector_RJ.pretty","RJ45_Amphenol_RJHSE5380","J5","ETH0",40,112)
    add("Connector_RJ.pretty","RJ45_Amphenol_RJHSE5380","J6","ETH1",62,112)
    J7 = add("Connector_USB.pretty","USB_A_Molex_105057_Vertical","J7","USB",84,112)
    conn(J7,1,"+5V"); conn(J7,4,"GND")

    # ===== TỰ GIÃN CHỐNG CHỒNG LẤN (courtyard theo pad + khe) =====
    GAP = mm(2.4)   # khe ~ courtyard thân linh kiện, không chỉ ruộng pad
    def fpbox(fp):
        xs=[p.GetPosition().x for p in fp.Pads()]; ys=[p.GetPosition().y for p in fp.Pads()]
        return [min(xs),min(ys),max(xs),max(ys)]
    def overlap(a,c):
        return not (a[2]+GAP < c[0] or c[2]+GAP < a[0] or a[3]+GAP < c[1] or c[3]+GAP < a[1])
    fps = [f for f in b.GetFootprints()]
    for it in range(400):
        moved = False
        for i in range(len(fps)):
            for j in range(i+1, len(fps)):
                a=fpbox(fps[i]); c=fpbox(fps[j])
                if overlap(a,c):
                    shift = (a[3]-c[1]) + GAP + mm(0.5)      # đẩy fps[j] xuống dưới
                    po=fps[j].GetPosition(); fps[j].SetPosition(pcbnew.VECTOR2I(po.x, po.y+shift))
                    moved = True
        if not moved: break
    # kiểm còn chồng không
    rem=0
    for i in range(len(fps)):
        for j in range(i+1,len(fps)):
            if overlap(fpbox(fps[i]),fpbox(fps[j])): rem+=1
    print("SELF-CHECK overlap:", "PASS" if rem==0 else "FAIL pairs=%d"%rem)

    # ===== OUTLINE TỰ BÁM BBOX (mọi pad + lề) =====
    xs=[]; ys=[]
    for fp in b.GetFootprints():
        for p in fp.Pads():
            po=p.GetPosition(); xs.append(po.x); ys.append(po.y)
    X0=pcbnew.ToMM(min(xs))-MARGIN; Y0=pcbnew.ToMM(min(ys))-MARGIN
    X1=pcbnew.ToMM(max(xs))+MARGIN; Y1=pcbnew.ToMM(max(ys))+MARGIN
    def seg(x1,y1,x2,y2):
        s=pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1,y1)); s.SetEnd(P(x2,y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    seg(X0,Y0,X1,Y0); seg(X1,Y0,X1,Y1); seg(X1,Y1,X0,Y1); seg(X0,Y1,X0,Y0)

    # ===== GROUND PLANE: KHÔNG đổ ở đây — để Freerouting có 2 lớp trống.
    # Plane được thêm SAU khi import SES bằng add_gndplane.py (chuẩn nghề: pour sau route).

    # ===== TỰ KIỂM: mọi pad trong outline? =====
    outside=[]
    for fp in b.GetFootprints():
        for p in fp.Pads():
            px=pcbnew.ToMM(p.GetPosition().x); py=pcbnew.ToMM(p.GetPosition().y)
            if not (X0<=px<=X1 and Y0<=py<=Y1):
                outside.append("%s.%s" % (fp.GetReference(), p.GetNumber()))
    print("SELF-CHECK pad-in-board:", "PASS" if not outside else "FAIL "+",".join(outside[:10]))
    print("board outline mm: [%.1f,%.1f] -> [%.1f,%.1f]  (%.0fx%.0f)" % (X0,Y0,X1,Y1,X1-X0,Y1-Y0))

    os.makedirs(os.path.dirname(out), exist_ok=True)
    pcbnew.SaveBoard(out, b)
    ok = pcbnew.ExportSpecctraDSN(b, out.replace(".kicad_pcb",".dsn"))
    print("saved:", out, "DSN ok=", ok, "| comps:", len(b.GetFootprints()), "nets:", b.GetNetCount())

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv)>1 else r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\controller\controller.kicad_pcb"
    main(out)
