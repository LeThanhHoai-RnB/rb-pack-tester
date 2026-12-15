#!/usr/bin/env python3
"""
gen_acdc_pfc.py — B3 AC/DC PFC (hai chiều) placement framework (CLEAN-ROOM).
PoC: đặt linh kiện theo luồng AC-in -> EMI -> PFC (L+Q+D) -> DC-bus -> MCU/điều khiển.
Pinout ĐẠI DIỆN (EE chốt). Mạch công suất chỉ PLACEMENT khung, KHÔNG tự route.
Chạy: <KiCad python> gen_acdc_pfc.py <out.kicad_pcb>
"""
import sys, os, pcbnew
FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)
def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()
    nets = {}
    for n in ["GND","+3V3","+15V","HV_BUS+","HV_BUS-","AC_L1","AC_L2","AC_L3","AC_N",
              "PWM_Q","SENSE_V","SENSE_I","CAN_TX","CAN_RX","CAN_H","CAN_L"]:
        ni = pcbnew.NETINFO_ITEM(b, n); b.Add(ni); nets[n] = ni

    _cap = [0]; _missing = []
    def add(libdir, name, ref, val, x, y, rot=0):
        fp = pcbnew.FootprintLoad(lib(libdir), name)
        if fp is None:
            _missing.append("%s/%s" % (libdir, name)); return None
        b.Add(fp); fp.SetReference(ref); fp.SetValue(val); fp.SetPosition(P(x, y))
        if rot: fp.SetOrientationDegrees(rot)
        return fp
    def pad(fp, num):
        for p in fp.Pads():
            if p.GetNumber() == str(num): return p
    def conn(fp, num, net):
        pd = pad(fp, num)
        if pd is not None: pd.SetNet(nets[net])
    def decap_near(fp, pwr="+3V3"):
        pos = None
        for p in fp.Pads():
            if p.GetNet() and p.GetNet().GetNetname() == pwr: pos = p.GetPosition(); break
        if pos is None: pos = fp.GetPosition()
        _cap[0] += 1
        c = pcbnew.FootprintLoad(lib("Capacitor_SMD.pretty"), "C_0402_1005Metric")
        b.Add(c); c.SetReference("C%d" % _cap[0]); c.SetValue("100nF")
        c.SetPosition(pcbnew.VECTOR2I(pos.x + mm(1.8), pos.y + mm(1.2)))
        c.Pads()[0].SetNet(nets[pwr]); c.Pads()[1].SetNet(nets["GND"])

    # ===== PLACEMENT: AC-in(trái) -> EMI -> PFC -> DC-bus -> điều khiển(phải) =====
    J1 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x04_P2.54mm_Vertical","J1","AC-IN 3P+N",8,50,90)
    if J1:
        for num,net in ((1,"AC_L1"),(2,"AC_L2"),(3,"AC_L3"),(4,"AC_N")): conn(J1,num,net)
    # EMI filter (X/Y cap + choke)
    Cx = add("Capacitor_SMD.pretty","C_0805_2012Metric","C1","X2 1uF",16,60)
    Lf = add("Inductor_SMD.pretty","L_0805_2012Metric","L1","CMC",16,44)
    # PFC cuộn kháng + MOSFET + diode
    Lp = add("Inductor_SMD.pretty","L_0805_2012Metric","L2","PFC L",24,50)
    Q1 = add("Package_TO_SOT_SMD.pretty","TO-263-3_TabPin2","Q1","SiC MOSFET",32,58)
    D1 = add("Diode_SMD.pretty","D_SOD-123","D1","SiC Schottky",32,42)
    Rs = add("Resistor_SMD.pretty","R_0805_2012Metric","R1","shunt",32,50)
    if Q1: conn(Q1,1,"HV_BUS+"); conn(Q1,3,"HV_BUS-"); conn(Q1,2,"PWM_Q")
    # DC-link caps (bus)
    Cbus = add("Capacitor_SMD.pretty","C_0805_2012Metric","C2","DC-link",40,50)
    J2 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x02_P2.54mm_Vertical","J2","BUS DC+/-",48,50)
    if J2: conn(J2,1,"HV_BUS+"); conn(J2,2,"HV_BUS-")
    # ===== điều khiển (phải) =====
    U1 = add("Package_QFP.pretty","LQFP-64_10x10mm_P0.5mm","U1","STM32G474",72,50)
    if U1:
        for p in (32,48,64,19): conn(U1,p,"+3V3")
        for p in (18,31,47,63,20): conn(U1,p,"GND")
        conn(U1,21,"CAN_TX"); conn(U1,22,"CAN_RX"); conn(U1,10,"SENSE_V"); conn(U1,11,"SENSE_I"); conn(U1,12,"PWM_Q")
        decap_near(U1); decap_near(U1); decap_near(U1); decap_near(U1)
    U2 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U2","GateDriver",92,58)
    if U2: conn(U2,1,"PWM_Q"); conn(U2,2,"GND"); conn(U2,3,"+15V"); conn(U2,7,"HV_BUS+"); decap_near(U2,"+15V")
    U3 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U3","ADC AMC1304",92,42)
    if U3: conn(U3,3,"+3V3"); conn(U3,2,"GND"); conn(U3,6,"SENSE_V"); conn(U3,7,"SENSE_I"); decap_near(U3)
    U4 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U4","TJA1443",112,50)
    if U4: conn(U4,1,"CAN_TX"); conn(U4,2,"GND"); conn(U4,3,"+3V3"); conn(U4,4,"CAN_RX"); conn(U4,6,"CAN_L"); conn(U4,7,"CAN_H"); decap_near(U4)
    J3 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x03_P2.54mm_Vertical","J3","CAN",122,50)
    if J3: conn(J3,1,"CAN_H"); conn(J3,2,"CAN_L"); conn(J3,3,"GND")

    # board outline
    X0,Y0,X1,Y1 = 2,8,128,70
    def seg(x1,y1,x2,y2):
        s=pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1,y1)); s.SetEnd(P(x2,y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    seg(X0,Y0,X1,Y0); seg(X1,Y0,X1,Y1); seg(X1,Y1,X0,Y1); seg(X0,Y1,X0,Y0)
    # ground plane
    try:
        z = pcbnew.ZONE(b); z.SetLayer(pcbnew.B_Cu); z.SetNet(nets["GND"])
        poly = z.Outline(); poly.NewOutline()
        for (x,y) in [(X0+1,Y0+1),(X1-1,Y0+1),(X1-1,Y1-1),(X0+1,Y1-1)]: poly.Append(mm(x), mm(y))
        b.Add(z); pcbnew.ZONE_FILLER(b).Fill(b.Zones())
        print("ground plane: OK")
    except Exception as e:
        print("ground plane loi:", e)

    os.makedirs(os.path.dirname(out), exist_ok=True)
    pcbnew.SaveBoard(out, b)
    print("saved:", out, "| comps:", len(b.GetFootprints()), "nets:", b.GetNetCount())
    if _missing: print("MISSING footprints:", _missing)

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv)>1 else r"cad\acdc-pfc\acdc-pfc.kicad_pcb"
    main(out)
