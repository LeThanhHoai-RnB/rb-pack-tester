#!/usr/bin/env python3
"""
gen_dcdc.py — B4 DC/DC hai chiều (PSFB/DAB) placement framework (CLEAN-ROOM).
PoC: BUS-DC -> full-bridge (4 MOSFET + 2 gate driver) -> transformer -> SR -> output filter -> PACK.
Pinout ĐẠI DIỆN (EE chốt). Mạch công suất chỉ PLACEMENT khung, KHÔNG tự route.
Chạy: <KiCad python> gen_dcdc.py <out.kicad_pcb>
"""
import sys, os, pcbnew
FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)
def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()
    nets = {}
    for n in ["GND","+3V3","+15V","BUS+","BUS-","PACK+","PACK-",
              "GATE_Q1","GATE_Q2","GATE_Q3","GATE_Q4","SR_A","SR_B",
              "SENSE_V","SENSE_I","CAN_TX","CAN_RX","CAN_H","CAN_L"]:
        ni = pcbnew.NETINFO_ITEM(b, n); b.Add(ni); nets[n] = ni

    _cap=[0]; _missing=[]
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
        pos=None
        for p in fp.Pads():
            if p.GetNet() and p.GetNet().GetNetname()==pwr: pos=p.GetPosition(); break
        if pos is None: pos=fp.GetPosition()
        _cap[0]+=1
        c=pcbnew.FootprintLoad(lib("Capacitor_SMD.pretty"),"C_0402_1005Metric")
        b.Add(c); c.SetReference("C%d"%_cap[0]); c.SetValue("100nF")
        c.SetPosition(pcbnew.VECTOR2I(pos.x+mm(1.8), pos.y+mm(1.2)))
        c.Pads()[0].SetNet(nets[pwr]); c.Pads()[1].SetNet(nets["GND"])

    # ===== PLACEMENT: BUS(trái) -> cầu H -> biến áp -> SR -> lọc -> PACK -> điều khiển =====
    J1 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x02_P2.54mm_Vertical","J1","BUS DC+/-",8,50)
    if J1: conn(J1,1,"BUS+"); conn(J1,2,"BUS-")
    # cầu H 4 MOSFET (D2PAK)
    qs = [("Q1",24,58,"GATE_Q1"),("Q2",24,42,"GATE_Q2"),("Q3",36,58,"GATE_Q3"),("Q4",36,42,"GATE_Q4")]
    for ref,x,y,g in qs:
        Q = add("Package_TO_SOT_SMD.pretty","TO-263-3_TabPin2",ref,"SiC MOS",x,y)
        if Q:
            conn(Q,2,"BUS+"); conn(Q,3,"BUS-"); conn(Q,1,g)
    # biến áp
    T1 = add("Transformer_THT.pretty","Transformer_37x44","T1","PSFB/DAB",48,50)
    # chỉnh lưu đồng bộ SR
    Q5 = add("Package_TO_SOT_SMD.pretty","TO-263-3_TabPin2","Q5","SR MOS",60,58)
    Q6 = add("Package_TO_SOT_SMD.pretty","TO-263-3_TabPin2","Q6","SR MOS",60,42)
    if Q5: conn(Q5,2,"PACK+"); conn(Q5,1,"SR_A")
    if Q6: conn(Q6,2,"PACK+"); conn(Q6,1,"SR_B")
    # lọc ra + connector PACK
    L1 = add("Inductor_SMD.pretty","L_0805_2012Metric","L1","filter",68,50)
    C1 = add("Capacitor_SMD.pretty","C_0805_2012Metric","C1","out",76,50)
    J2 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x02_P2.54mm_Vertical","J2","PACK+/-",84,50)
    if J2: conn(J2,1,"PACK+"); conn(J2,2,"PACK-")
    # ===== điều khiển =====
    U1 = add("Package_QFP.pretty","LQFP-64_10x10mm_P0.5mm","U1","STM32G474",104,50)
    if U1:
        for p in (32,48,64,19): conn(U1,p,"+3V3")
        for p in (18,31,47,63,20): conn(U1,p,"GND")
        for g,p in (("GATE_Q1",21),("GATE_Q2",22),("GATE_Q3",23),("GATE_Q4",24),("SR_A",25),("SR_B",26)): conn(U1,p,g)
        conn(U1,10,"SENSE_V"); conn(U1,11,"SENSE_I"); conn(U1,27,"CAN_TX"); conn(U1,28,"CAN_RX")
        decap_near(U1); decap_near(U1); decap_near(U1); decap_near(U1)
    # 2 gate driver (mỗi cái 2 kênh)
    U2 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U2","GateDriver",120,60)
    U3 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U3","GateDriver",120,40)
    if U2: conn(U2,1,"GATE_Q1"); conn(U2,2,"GND"); conn(U2,3,"+15V"); conn(U2,7,"BUS+"); decap_near(U2,"+15V")
    if U3: conn(U3,1,"GATE_Q3"); conn(U3,2,"GND"); conn(U3,3,"+15V"); conn(U3,7,"BUS+"); decap_near(U3,"+15V")
    # sense + CAN
    U4 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U4","ADC AMC1304",136,50)
    if U4: conn(U4,3,"+3V3"); conn(U4,2,"GND"); conn(U4,6,"SENSE_V"); conn(U4,7,"SENSE_I"); decap_near(U4)
    U5 = add("Package_SO.pretty","SOIC-8_3.9x4.9mm_P1.27mm","U5","TJA1443",150,50)
    if U5: conn(U5,1,"CAN_TX"); conn(U5,2,"GND"); conn(U5,3,"+3V3"); conn(U5,4,"CAN_RX"); conn(U5,6,"CAN_L"); conn(U5,7,"CAN_H"); decap_near(U5)
    J3 = add("Connector_PinHeader_2.54mm.pretty","PinHeader_1x03_P2.54mm_Vertical","J3","CAN",158,50)
    if J3: conn(J3,1,"CAN_H"); conn(J3,2,"CAN_L"); conn(J3,3,"GND")

    # board outline
    X0,Y0,X1,Y1 = 2,8,164,70
    def seg(x1,y1,x2,y2):
        s=pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1,y1)); s.SetEnd(P(x2,y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    seg(X0,Y0,X1,Y0); seg(X1,Y0,X1,Y1); seg(X1,Y1,X0,Y1); seg(X0,Y1,X0,Y0)
    try:
        z=pcbnew.ZONE(b); z.SetLayer(pcbnew.B_Cu); z.SetNet(nets["GND"])
        poly=z.Outline(); poly.NewOutline()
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
    out = sys.argv[1] if len(sys.argv)>1 else r"cad\dcdc\dcdc.kicad_pcb"
    main(out)
