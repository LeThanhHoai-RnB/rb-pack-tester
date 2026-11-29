#!/usr/bin/env python3
"""
gen_safety_io.py - Sinh PCB board safety-io (B7, phia logic) bang pcbnew (KiCad 10). CLEAN-ROOM (Red-Blue).
Chay bang Python CUA KiCad: <KiCad>\\bin\\python.exe gen_safety_io.py <out.kicad_pcb>

Chuc nang: opto input E-STOP/interlock (U1) + driver array ULN2803-class (U2) + relay cat cung (K1)
+ driver den thap/coi. Pin assignment la DAI DIEN (chua phai pinout cuoi). Muc tieu: tu dong sinh PCB + DSN.
"""
import sys, os, pcbnew

FP = r"C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints"
def lib(p): return os.path.join(FP, p)
def mm(v): return pcbnew.FromMM(v)
def P(x, y): return pcbnew.VECTOR2I(mm(x), mm(y))

def main(out):
    b = pcbnew.CreateEmptyBoard()

    # ---- nets ----
    net_names = ["+24V","GND","+3V3",
                 "EPO","DOOR","FUSE","IMD",
                 "LAMP_R","LAMP_Y","LAMP_G","BUZZER",
                 "CUT_RELAY","CUT_COM","CUT_NO"]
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

    # ================= U1 = opto input array SOIC-16 (4 kenh: EPO,DOOR,FUSE,IMD) =================
    # Side vao (anode qua R tu J2) - cathode ve GND ; side ra (collector = tin hieu logic, emitter GND)
    U1 = add_fp("Package_SO.pretty", "SOIC-16_3.9x9.9mm_P1.27mm", "U1", "PC847-OPTO4", 32, 20)
    # input anodes (1,3,5,7) se noi qua R1..R4 toi EPO/DOOR/FUSE/IMD_IN ; cathodes (2,4,6,8) -> GND
    for p in (2,4,6,8): connect(U1, p, "GND")
    # output collectors -> net logic ; emitters -> GND
    connect(U1,16,"EPO"); connect(U1,15,"DOOR"); connect(U1,14,"FUSE"); connect(U1,13,"IMD")
    for p in (9,10,11,12): connect(U1, p, "GND")

    # ================= U2 = driver array ULN2803-class SOIC-16 =================
    # inputs (1..5) tu logic controller ; outputs (11..15) sink tai ; pin8 GND, pin16 COM=+24V
    U2 = add_fp("Package_SO.pretty", "SOIC-16_3.9x9.9mm_P1.27mm", "U2", "ULN2803", 62, 18)
    connect(U2,1,"LAMP_R"); connect(U2,2,"LAMP_Y"); connect(U2,3,"LAMP_G"); connect(U2,4,"BUZZER"); connect(U2,5,"CUT_RELAY")
    connect(U2,8,"GND"); connect(U2,16,"+24V")
    connect(U2,15,"LAMP_R"); connect(U2,14,"LAMP_Y"); connect(U2,13,"LAMP_G"); connect(U2,12,"BUZZER"); connect(U2,11,"CUT_RELAY")

    # ================= K1 = relay cat cung (Finder 36.11 SPDT) =================
    # coil A1=CUT_RELAY (driver sink), A2=+24V ; tiep diem 11=COM, 14=NO, 12=NC(khong dung)
    K1 = add_fp("Relay_THT.pretty", "Relay_SPDT_Finder_36.11", "K1", "RELAY-CUT", 60, 52)
    connect(K1,"A1","CUT_RELAY"); connect(K1,"A2","+24V")
    connect(K1,"11","CUT_COM"); connect(K1,"14","CUT_NO")

    # ================= Connectors =================
    # J1 = header controller 2x08
    J1 = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_2x08_P2.54mm_Vertical", "J1", "CTRL", 20, 50)
    j1map = {1:"EPO",2:"DOOR",3:"FUSE",4:"IMD",5:"LAMP_R",6:"LAMP_Y",7:"LAMP_G",8:"BUZZER",
             9:"CUT_RELAY",10:"+3V3",11:"GND",12:"+24V",13:"GND",14:"+3V3",15:"CUT_COM",16:"CUT_NO"}
    for num,net in j1map.items(): connect(J1, num, net)

    # J2 = input terminal 1x05: EPO,DOOR,FUSE,IMD,GND
    J2 = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_1x05_P2.54mm_Vertical", "J2", "IN", 9, 38, 90)
    for num,net in ((1,"EPO"),(2,"DOOR"),(3,"FUSE"),(4,"IMD"),(5,"GND")): connect(J2, num, net)

    # J3 = output terminal 1x06: LAMP_R,LAMP_Y,LAMP_G,BUZZER,CUT_COM,CUT_NO
    J3 = add_fp("Connector_PinHeader_2.54mm.pretty", "PinHeader_1x06_P2.54mm_Vertical", "J3", "OUT", 78, 52, 90)
    for num,net in ((1,"LAMP_R"),(2,"LAMP_Y"),(3,"LAMP_G"),(4,"BUZZER"),(5,"CUT_COM"),(6,"CUT_NO")): connect(J3, num, net)

    # ================= Opto input series R (R0805) + pull-up R toi +3V3 =================
    # R1..R4 series: J2_in (EPO/DOOR/FUSE/IMD) -> anode opto (U1 pin 1/3/5/7)
    rin = [("R1","EPO",1),("R2","DOOR",3),("R3","FUSE",5),("R4","IMD",7)]
    for i,(ref,net,opto_pin) in enumerate(rin):
        r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", ref, "4k7", 20, 12+i*5)
        connect(r,1,net)              # tu J2 / J1 net vao
        pd = pad(U1, opto_pin)
        if pd is not None: pd.SetNet(nets[net])  # anode opto chung net voi dau vao (qua R dai dien)
        connect(r,2,net)
    # R5..R8 pull-up collector opto -> +3V3
    for i,(ref,net) in enumerate([("R5","EPO"),("R6","DOOR"),("R7","FUSE"),("R8","IMD")]):
        r = add_fp("Resistor_SMD.pretty", "R_0805_2012Metric", ref, "10k", 46, 12+i*5)
        connect(r,1,"+3V3"); connect(r,2,net)

    # ================= Flyback diodes D_SOD-123 (cuon relay + cac tai cam den/coi) =================
    # D1 cuon relay: cathode(1)=+24V, anode(2)=CUT_RELAY
    diodes = [("D1","+24V","CUT_RELAY"),("D2","+24V","LAMP_R"),("D3","+24V","LAMP_Y"),
              ("D4","+24V","LAMP_G"),("D5","+24V","BUZZER")]
    for i,(ref,k,a) in enumerate(diodes):
        d = add_fp("Diode_SMD.pretty", "D_SOD-123", ref, "1N4148", 36+i*7, 38)
        connect(d,1,k); connect(d,2,a)

    # ================= Decoupling / bulk caps 0402 =================
    caps = [("C1","+3V3","GND",30,30),("C2","+3V3","GND",60,30),("C3","+24V","GND",40,62),("C4","+24V","GND",74,10)]
    for ref,a,bn,x,y in caps:
        c = add_fp("Capacitor_SMD.pretty", "C_0402_1005Metric", ref, "100nF", x, y)
        connect(c,1,a); connect(c,2,bn)

    # ================= Board outline 90 x 65 mm =================
    def seg(x1,y1,x2,y2):
        s=pcbnew.PCB_SHAPE(b); s.SetShape(pcbnew.SHAPE_T_SEGMENT)
        s.SetStart(P(x1,y1)); s.SetEnd(P(x2,y2)); s.SetLayer(pcbnew.Edge_Cuts); b.Add(s)
    X0,Y0,X1,Y1 = 5,5,95,70
    seg(X0,Y0,X1,Y0); seg(X1,Y0,X1,Y1); seg(X1,Y1,X0,Y1); seg(X0,Y1,X0,Y0)

    ds = b.GetDesignSettings(); ds.SetCopperLayerCount(2)

    os.makedirs(os.path.dirname(out), exist_ok=True)
    pcbnew.SaveBoard(out, b)
    dsn = out.replace(".kicad_pcb", ".dsn")
    ok = pcbnew.ExportSpecctraDSN(b, dsn)
    print("saved:", out)
    print("DSN:", dsn, "ok=", ok)
    print("components:", len(b.GetFootprints()), "nets:", b.GetNetCount())

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\safety-io\safety-io.kicad_pcb"
    main(out)
