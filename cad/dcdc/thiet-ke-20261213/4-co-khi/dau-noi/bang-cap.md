# Bảng cáp (sinh tự động bằng `gen_dau_noi.py` — không sửa tay)

Bản nháp 13/12/2026. Chiều dài ước ±30 % từ mô hình khối. Chưa kiểm chéo với schematic (phiên phần cứng chưa có).

## 1. Trong một mô-đun DC→DC (nhân 4)

| Mã | Từ | Tới | Loại dây | Số lõi | Mạng | Dài ước (mm) | Ghi chú |
|---|---|---|---|---|---|---|---|
| W101 | J1.DC+ | FB+.1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 1 | BUS_P_IN | 360 | coc M8 -> cau chi |
| W102 | FB+.2 | KB.1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 1 | BUS_P_F | 670 | dau KB: coc M5, 2 day (W102 + W106) |
| W103 | KB.2 | P.X1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 1 | DCP | 460 | 2 day o coc KB.2 (W103 + W108) |
| W104 | J1.DC- | FB-.1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 1 | BUS_N_IN | 400 |  |
| W105 | FB-.2 | P.X2 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 1 | DCN | 620 |  |
| W106 | KB.1 | KBP.1 | Day 2,5 mm2, 1,5 kV DC, cach dien kep (nhanh nap mem, xa) | 1 | BUS_P_F | 200 | nhanh nap mem, doan truoc dien tro: ngan, cach dien kep |
| W107 | KBP.2 | Rnm.1 | Day 2,5 mm2, 1,5 kV DC, cach dien kep (nhanh nap mem, xa) | 1 | PRE_1 | 640 |  |
| W108 | Rnm.2 | KB.2 | Day 2,5 mm2, 1,5 kV DC, cach dien kep (nhanh nap mem, xa) | 1 | DCP | 590 |  |
| W111 | P.X3 | LA.1 | Cap mem 50 mm2, 1,5 kV DC, 90 C (pack 150 A trong mo-dun, cuon cam) | 1 | SW_A | 560 | mang xung PWM: ngan, xa day tin hieu; luon qua Hall U1; qua oc siet M32 |
| W112 | LA.2 | P.X5 | Cap mem 50 mm2, 1,5 kV DC, 90 C (pack 150 A trong mo-dun, cuon cam) | 1 | OUT_A_L | 560 | qua oc siet M32 |
| W113 | P.X4 | LB.1 | Cap mem 50 mm2, 1,5 kV DC, 90 C (pack 150 A trong mo-dun, cuon cam) | 1 | SW_B | 560 | nhu W111, qua Hall U2 |
| W114 | LB.2 | P.X6 | Cap mem 50 mm2, 1,5 kV DC, 90 C (pack 150 A trong mo-dun, cuon cam) | 1 | OUT_B_L | 560 |  |
| W121 | P.X7 | FP+.1 | Cap mem 50 mm2, 1,5 kV DC, 90 C (pack 150 A trong mo-dun, cuon cam) | 1 | OUT_P | 550 | luon qua Hall U3 (dong pack) |
| TC1 | FP+.2 | KP+.1 | Thanh dong 25 x 4 mm ma thiec, boc co nhiet >= 2 kV (cau chi - contactor pack - coc J2) | 1 | OUT_P_F | 380 | thanh dong; kich thuoc coc contactor 250 A chua co |
| TC2 | KP+.2 | J2.PACK+ | Thanh dong 25 x 4 mm ma thiec, boc co nhiet >= 2 kV (cau chi - contactor pack - coc J2) | 1 | PACK_P | 380 | dau J2: lo M10 |
| W124 | P.X8 | FP-.1 | Cap mem 50 mm2, 1,5 kV DC, 90 C (pack 150 A trong mo-dun, cuon cam) | 1 | OUT_N | 590 |  |
| TC3 | FP-.2 | KP-.1 | Thanh dong 25 x 4 mm ma thiec, boc co nhiet >= 2 kV (cau chi - contactor pack - coc J2) | 1 | OUT_N_F | 300 |  |
| TC4 | KP-.2 | J2.PACK- | Thanh dong 25 x 4 mm ma thiec, boc co nhiet >= 2 kV (cau chi - contactor pack - coc J2) | 1 | PACK_N | 300 |  |
| W131 | P.X9 | Rxa.1 | Day 2,5 mm2, 1,5 kV DC, cach dien kep (nhanh nap mem, xa) | 1 | DIS_1 | 620 | nhanh xa tu (D-13): mach do phien phan cung chot |
| W132 | Rxa.2 | Kxa.1 | Day 2,5 mm2, 1,5 kV DC, cach dien kep (nhanh nap mem, xa) | 1 | DIS_2 | 290 |  |
| W133 | Kxa.2 | P.X10 | Day 2,5 mm2, 1,5 kV DC, cach dien kep (nhanh nap mem, xa) | 1 | DIS_3 | 470 |  |
| W141 | J1.DC+ | FS.1 | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 1 | S_BUS_P | 980 | ap bus truoc KB (VBusIn); doan truoc cau chi ngan, di rieng |
| W142 | J1.DC- | FS.2 | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 1 | S_BUS_N | 980 |  |
| W143 | J2.PACK+ | FS.3 | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 1 | S_PACK_P | 1260 | ap tai coc pack, do duoc khi KP mo (D-05) |
| W144 | J2.PACK- | FS.4 | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 1 | S_PACK_N | 1260 |  |
| W145 | FS.1-4 | S.X1 | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 4 | S_* | 1110 | sau cau chi 1 A |
| W146 | P.X11 | S.X2 | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 4 | DCP, M, DCN, OUT | 730 | ap tu vao / diem giua / tu ra (VOut) |
| W151 | PE | VO.tan nhiet, 2 san, nap | Day PE vang-xanh 4 mm2 | 4 | PE | 860 | moi tam kim loai mot day rieng ve coc PE |
| W201 | C.X31 | GA.X1 | Cap 6 doi xoan co boc (PWM + nguon driver) | 12 | PWM_A | 670 | noi 1-1 |
| W202 | C.X32 | GB.X1 | Cap 6 doi xoan co boc (PWM + nguon driver) | 12 | PWM_B | 760 |  |
| W203 | S.X3 | C.X30 | Cap 8 doi xoan co boc (do ap S -> C) | 16 | VSENSE | 930 | moi tin hieu vi sai mot doi |
| W204 | U1 | C.X34 | Cap 3 loi co boc (Hall) | 3 | I_LA | 700 |  |
| W205 | U2 | C.X35 | Cap 3 loi co boc (Hall) | 3 | I_LB | 880 |  |
| W206 | U3 | C.X36 | Cap 3 loi co boc (Hall) | 3 | I_PACK | 670 |  |
| W207 | NTC | C.X33 | Doi xoan co boc 0,25 mm2 (NTC, quat) | 4 | NTC1, NTC2 | 800 | 2 NTC tren de tan nhiet |
| W208 | C.X37/X38 | XT1 | Doi xoan 0,75 mm2 (cuon hut / tiep diem phu) | 12 | +24V_SAFE, cuon, tiep diem phu | 460 | nhu cach lam cua AC->DC |
| W209 | KB | XT1 | Doi xoan 0,75 mm2 (cuon hut / tiep diem phu) | 4 | KB_COIL, KB_AUX | 580 | day lien cua contactor dai 300 mm, noi dai ve XT1 |
| W210 | KBP | XT1 | Doi xoan 0,75 mm2 (cuon hut / tiep diem phu) | 4 | KBP_COIL, KBP_AUX | 630 |  |
| W211 | KP+ | XT1 | Doi xoan 0,75 mm2 (cuon hut / tiep diem phu) | 4 | KPP_COIL, KPP_AUX | 650 |  |
| W212 | KP- | XT1 | Doi xoan 0,75 mm2 (cuon hut / tiep diem phu) | 4 | KPN_COIL, KPN_AUX | 730 |  |
| W213 | Kxa | XT1 | Doi xoan 0,75 mm2 (cuon hut / tiep diem phu) | 2 | DIS_COIL | 320 |  |
| W214 | MT | C.X20 | Cap CAN 120 Ohm, 1 doi xoan + GND, co boc | 6 | CAN_H/L/GND x 2 | 540 | 2 giac CAN (vao, ra) noi thang tren bo; tro 120 Ohm bat bang cau nhay |
| W215 | MT | XT1 | 2 x 1,5 mm2 (24 V) | 2 | +24V, 0V | 430 | 24 V tu ngan dieu khien cua tu |
| W216 | MT | XT1 | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A, ESTOP_B | 430 | 2 kenh; cat nguon +24V_SAFE cua cuon hut va khoa xung |
| W217 | XT1 | QUAT | 2 x 1,5 mm2 (24 V) | 2 | +24V_FAN | 720 | 6 quat, qua cau chi 8 A |
| W218 | C.J8 | QUAT | Doi xoan co boc 0,25 mm2 (NTC, quat) | 4 | FAN_PWM, FAN_TACH | 600 |  |
| W219 | VO.cong tac nap mo-dun | XT1 | Doi xoan 0,75 mm2 (cuon hut / tiep diem phu) | 4 | ESTOP_A, ESTOP_B | 750 | cong tac nap 2 tiep diem, mac noi tiep trong vong dung khan cua mo-dun |
| W220 | P.X12 | MT.den bao dien ap | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 2 | DCP, DCN | 880 | den bao con dien ap o mat truoc: sang truc tiep tu tu vao, khong qua vi dieu khien (F-24); mach den do phien phan cung chot |

## 2. Cấp tủ (PA-1)

| Mã | Từ | Tới | Loại dây | Số lõi | Mạng | Dài ước (mm) | Ghi chú |
|---|---|---|---|---|---|---|---|
| C101 | Bien ap thu cap 1 | AC->DC 1 J1 | Cap 3 x 35 mm2 + PE 16, 0,6/1 kV (thu cap bien ap -> AC->DC) | 4 | L1 L2 L3 PE | 3300 | mang kim loai noi dat; <= 3 m theo de xuat cua ho so AC->DC |
| C201 | AC->DC 1 J2 | Thanh cai DC+ / DC- Tu 1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | duoc bao ve boi cau chi F5/F6 trong mo-dun AC->DC |
| C211 | Thanh cai DC+ / DC- Tu 2 | DC->DC 1 J1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | 2 cap song song, tam-tam 30-40 mm bang kep cap cach dien, <= 1 m, moi cap 2 lop cach dien, dau cot co chup (phan xu cua phien he thong, cho phan cung xac nhan dai 0,5-1 uH) |
| C301 | DC->DC 1 J2 | Ngan ra pack XP1+ / XP1- | Cap mem 70 mm2, 1,5 kV DC, 90 C (pack 150 A tu mo-dun ra coc XP) | 2 | PACK1+ PACK1- | 1520 | di mang rieng ben phai Tu 2, tach day dieu khien |
| C401 | AC->DC 1 PE | Thanh PE Tu 1 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C411 | DC->DC 1 PE | Thanh PE Tu 2 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C501 | Ngan dieu khien 24 V (cau chi rieng 6 A) | DC->DC 1 giac 24 V | 2 x 1,5 mm2 (24 V) | 2 | +24V 0V | 1500 | AC->DC co nguon phu rieng trong mo-dun |
| C511 | Ro-le an toan E-STOP ngo ra 1 | AC->DC 1 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 2500 | hinh sao: moi mo-dun mot cap |
| C521 | Ro-le an toan E-STOP ngo ra 5 | DC->DC 1 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 1500 |  |
| C102 | Bien ap thu cap 2 | AC->DC 2 J1 | Cap 3 x 35 mm2 + PE 16, 0,6/1 kV (thu cap bien ap -> AC->DC) | 4 | L1 L2 L3 PE | 3600 | mang kim loai noi dat; <= 3 m theo de xuat cua ho so AC->DC |
| C202 | AC->DC 2 J2 | Thanh cai DC+ / DC- Tu 1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | duoc bao ve boi cau chi F5/F6 trong mo-dun AC->DC |
| C212 | Thanh cai DC+ / DC- Tu 2 | DC->DC 2 J1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | 2 cap song song, tam-tam 30-40 mm bang kep cap cach dien, <= 1 m, moi cap 2 lop cach dien, dau cot co chup (phan xu cua phien he thong, cho phan cung xac nhan dai 0,5-1 uH) |
| C302 | DC->DC 2 J2 | Ngan ra pack XP2+ / XP2- | Cap mem 70 mm2, 1,5 kV DC, 90 C (pack 150 A tu mo-dun ra coc XP) | 2 | PACK2+ PACK2- | 1840 | di mang rieng ben phai Tu 2, tach day dieu khien |
| C402 | AC->DC 2 PE | Thanh PE Tu 1 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C412 | DC->DC 2 PE | Thanh PE Tu 2 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C502 | Ngan dieu khien 24 V (cau chi rieng 6 A) | DC->DC 2 giac 24 V | 2 x 1,5 mm2 (24 V) | 2 | +24V 0V | 1500 | AC->DC co nguon phu rieng trong mo-dun |
| C512 | Ro-le an toan E-STOP ngo ra 2 | AC->DC 2 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 2500 | hinh sao: moi mo-dun mot cap |
| C522 | Ro-le an toan E-STOP ngo ra 6 | DC->DC 2 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 1500 |  |
| C103 | Bien ap thu cap 3 | AC->DC 3 J1 | Cap 3 x 35 mm2 + PE 16, 0,6/1 kV (thu cap bien ap -> AC->DC) | 4 | L1 L2 L3 PE | 3900 | mang kim loai noi dat; <= 3 m theo de xuat cua ho so AC->DC |
| C203 | AC->DC 3 J2 | Thanh cai DC+ / DC- Tu 1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | duoc bao ve boi cau chi F5/F6 trong mo-dun AC->DC |
| C213 | Thanh cai DC+ / DC- Tu 2 | DC->DC 3 J1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | 2 cap song song, tam-tam 30-40 mm bang kep cap cach dien, <= 1 m, moi cap 2 lop cach dien, dau cot co chup (phan xu cua phien he thong, cho phan cung xac nhan dai 0,5-1 uH) |
| C303 | DC->DC 3 J2 | Ngan ra pack XP3+ / XP3- | Cap mem 70 mm2, 1,5 kV DC, 90 C (pack 150 A tu mo-dun ra coc XP) | 2 | PACK3+ PACK3- | 2160 | di mang rieng ben phai Tu 2, tach day dieu khien |
| C403 | AC->DC 3 PE | Thanh PE Tu 1 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C413 | DC->DC 3 PE | Thanh PE Tu 2 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C503 | Ngan dieu khien 24 V (cau chi rieng 6 A) | DC->DC 3 giac 24 V | 2 x 1,5 mm2 (24 V) | 2 | +24V 0V | 1500 | AC->DC co nguon phu rieng trong mo-dun |
| C513 | Ro-le an toan E-STOP ngo ra 3 | AC->DC 3 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 2500 | hinh sao: moi mo-dun mot cap |
| C523 | Ro-le an toan E-STOP ngo ra 7 | DC->DC 3 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 1500 |  |
| C104 | Bien ap thu cap 4 | AC->DC 4 J1 | Cap 3 x 35 mm2 + PE 16, 0,6/1 kV (thu cap bien ap -> AC->DC) | 4 | L1 L2 L3 PE | 4200 | mang kim loai noi dat; <= 3 m theo de xuat cua ho so AC->DC |
| C204 | AC->DC 4 J2 | Thanh cai DC+ / DC- Tu 1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | duoc bao ve boi cau chi F5/F6 trong mo-dun AC->DC |
| C214 | Thanh cai DC+ / DC- Tu 2 | DC->DC 4 J1 | Cap mem 16 mm2, 1,5 kV DC, 90 C (bus 60 A mot kenh) | 2 | DC+ DC- | 900 | 2 cap song song, tam-tam 30-40 mm bang kep cap cach dien, <= 1 m, moi cap 2 lop cach dien, dau cot co chup (phan xu cua phien he thong, cho phan cung xac nhan dai 0,5-1 uH) |
| C304 | DC->DC 4 J2 | Ngan ra pack XP4+ / XP4- | Cap mem 70 mm2, 1,5 kV DC, 90 C (pack 150 A tu mo-dun ra coc XP) | 2 | PACK4+ PACK4- | 2480 | di mang rieng ben phai Tu 2, tach day dieu khien |
| C404 | AC->DC 4 PE | Thanh PE Tu 1 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C414 | DC->DC 4 PE | Thanh PE Tu 2 | Day PE vang-xanh 16 mm2 | 1 | PE | 1200 |  |
| C504 | Ngan dieu khien 24 V (cau chi rieng 6 A) | DC->DC 4 giac 24 V | 2 x 1,5 mm2 (24 V) | 2 | +24V 0V | 1500 | AC->DC co nguon phu rieng trong mo-dun |
| C514 | Ro-le an toan E-STOP ngo ra 4 | AC->DC 4 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 2500 | hinh sao: moi mo-dun mot cap |
| C524 | Ro-le an toan E-STOP ngo ra 8 | DC->DC 4 giac E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 1500 |  |
| TCB1 | Thanh cai dung DC+ Tu 1 | (4 nhanh AC->DC) | Thanh dong 30 x 5 mm ma thiec, boc co nhiet >= 2 kV (bus chung) | 1 | DC+ | 1600 | 2 thanh dung + 2 thanh ngang: GC-D06 |
| TCB2 | Thanh cai dung DC- Tu 1 |  | Thanh dong 30 x 5 mm ma thiec, boc co nhiet >= 2 kV (bus chung) | 1 | DC- | 1600 |  |
| TCB3 | Thanh cai dung DC+ Tu 2 | (4 nhanh DC->DC) | Thanh dong 30 x 5 mm ma thiec, boc co nhiet >= 2 kV (bus chung) | 1 | DC+ | 1600 |  |
| TCB4 | Thanh cai dung DC- Tu 2 |  | Thanh dong 30 x 5 mm ma thiec, boc co nhiet >= 2 kV (bus chung) | 1 | DC- | 1600 |  |
| TCB5 | Thanh ngang DC+ | noi TCB1 - TCB3 | Thanh dong 30 x 5 mm ma thiec, boc co nhiet >= 2 kV (bus chung) | 1 | DC+ | 330 | ganh ca 240 A |
| TCB6 | Thanh ngang DC- | noi TCB2 - TCB4 | Thanh dong 30 x 5 mm ma thiec, boc co nhiet >= 2 kV (bus chung) | 1 | DC- | 220 |  |
| C420 | Thanh PE Tu 1 | Thanh PE Tu 2 | Day PE vang-xanh 35 mm2 | 1 | PE | 900 |  |
| C421 | Thanh PE Tu 1 | PE khoang bien ap / PE nha may | Day PE vang-xanh 35 mm2 | 1 | PE | 2500 | tiet dien day PE tong lay theo cap nguon tong - CHUA tinh |
| C422 | Thanh PE Tu 2 | Coc dang the do ga / vo pack (4 coc M8) | Day PE vang-xanh 16 mm2 | 4 | PE | 1500 | noi dang the vo pack va do ga (F-18) |
| C600 | Bo dieu khien tram CAN | AC->DC 1 CAN vao | Cap CAN 120 Ohm, 1 doi xoan + GND, co boc | 3 | CAN | 2500 | duong truc noi tiep 8 mo-dun, 120 Ohm o hai dau |
| C601 | AC->DC 1..4 CAN ra | mo-dun ke tiep CAN vao (7 doan) | Cap CAN 120 Ohm, 1 doi xoan + GND, co boc | 3 | CAN | 4900 | nhanh re <= 0,3 m; di mang mat truoc |
| C700 | Thanh cai DC+ / DC- (2 cau chi 1000 V dat SAT thanh cai) | Board giam sat cach dien RB (ngan ra pack) | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 2 | IMD_P IMD_N | 2000 | board do RB tu thiet ke (0-he-thong/imd/), moi o buoc nguyen ly, chua co kich thuoc |
| C701 | Board giam sat cach dien RB | Thanh PE Tu 2 (2 diem bat rieng) | Day PE vang-xanh 4 mm2 | 2 | IMD_PE1 IMD_PE2 | 800 | hai day noi vo DI RIENG, bat hai diem khac nhau |
| C702 | Ngan dieu khien 24 V | Board giam sat cach dien RB | 2 x 1,5 mm2 (24 V) | 2 | +24V 0V | 1800 |  |
| C703 | Duong truc CAN | Board giam sat cach dien RB | Cap CAN 120 Ohm, 1 doi xoan + GND, co boc | 3 | CAN | 1800 | them mot nut tren duong truc |
| C704 | Board giam sat cach dien RB (2 cap tiep diem bao) | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | IMD_WARN IMD_TRIP | 1800 |  |
| C530 | Nut dung khan mat truoc Tu 1 | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 2500 | 2 kenh; cac phan tu mac noi tiep tung kenh |
| C531 | Nut dung khan mat truoc Tu 2 | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 1500 |  |
| C532 | Cong tac cua truoc + cua sau Tu 1 (2 cai) | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 6000 | moi cua mot cong tac 2 tiep diem |
| C533 | Cong tac cua truoc + cua sau Tu 2 (2 cai) | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 5000 |  |
| C534 | Cong tac cua khoang bien ap | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 4000 |  |
| C535 | Cong tac nap che coc pack (ngan ra pack) | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 2000 | F-23: chi bao nap da dong |
| C536 | Nut dung khan / tin hieu tu ban thao tac ngoai tu (neu co) | Ro-le an toan E-STOP | Cap 4 x 0,75 mm2 co boc (vong dung khan 2 kenh) | 4 | ESTOP_A ESTOP_B | 5000 | cho san dau vao; vi tri ban thao tac chua biet |
| C710 | Coc pack XP1..XP4 (moi cap coc) | 4 den bao con dien ap tren mat truoc ngan ra pack | Day silicone 0,5 mm2 >= 3 kV, tung soi roi (lay mau ap) | 2 | PACKn+ PACKn- | 2000 | den sang truc tiep tu dien ap, khong qua vi dieu khien (F-24); loai den va cau chi chua chon |
