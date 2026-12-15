"""driver_d1.py - hinh hoc CHUNG cua phuong an D-1 (bo driver up ngang tren mo-dun, cam bo-bo), dung boi gen_pcb.py (bo P1) va gen_pcb_g.py (bo G).
Toa do (u, v) tinh tu TAM mo-dun tren bo P1: u sang phai, v ve phia coc AC (cung chieu x, y cua bo P1). Bo driver: x = u - U0, y = v - V0."""
W, H = 116.0, 99.0          # bo driver; buoc mo-dun 122 mm -> hai bo ke nhau ho 6 mm
U0, V0 = -58.0, -37.0       # goc tren-trai bo driver so voi tam mo-dun; canh tren (v = -37) dung truoc than tu film (v <= -39.5)
STACK = 11.0                # khoang cach mat tren P1 -> mat duoi bo driver (hang chan 2.54 + o cam cao 8.5)
# cum chan cam: cuc -> 2 chan (cuc 9: 1 chan). Cuc 1..8 = G1 E1 G2 KE2 G3 E3 G4 KE4, cuc 9 = DS1 (anode diode DESAT kenh 1, diode nam tren P1)
PINS = {1: [(-30.5, 6.37), (-33.04, 6.37)], 2: [(-30.5, 3.83), (-33.04, 3.83)],
        3: [(-14.27, 7.27), (-11.73, 7.27)], 4: [(-14.27, 4.73), (-11.73, 4.73)],
        5: [(19.74, 2.0), (19.74, 4.54)], 6: [(17.2, 2.0), (17.2, 4.54)],
        7: [(39.73, 8.93), (42.27, 8.93)], 8: [(39.73, 11.47), (42.27, 11.47)],
        9: [(-38.0, 4.0)]}
PAD, DRILL = 1.7, 1.0
# tru do nhua M3 cao 11 mm: (u, v, ban kinh cam dong tren P1). 2 tru o dai ha ap (cam dong r = 5 de du duong ro doc tru), 1 tru trong dao 4
HOLES = [(-48.0, -32.5, 5.0), (54.5, -6.0, 3.5), (-50.0, 56.0, 5.0), (54.0, 56.0, 5.0)]
# Da thu them 2 lo thong 7 mm thang truc thap vit mo-dun (u = +-46,5) de siet lai vit ma khong rut bo: KHONG di day duoc (chan mat duong +15 V cua dao 1 va dao 4) -> bo; siet lai vit thi rut bo driver.
OX = [13.0, 40.0, 67.0, 94.0]; IW = 20.5      # 4 dao cao ap tren bo driver (mep trai, be rong); khe giua dao 6.5 mm
