# Giắc nối giữa các bo (sinh tự động từ netlist — không sửa tay)

Cột "Nối tới" liệt kê các bo khác (hoặc KHUNG) có chân trên cùng net.

## Bo P1 - cong suat + DC-link

**X1 — Coc AC ra cuon L1 (3 x M6)** (Coc dong M6 han len PCB, 100 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | PHA_SW | G-A, KHUNG |
| 2 | PHB_SW | G-B, KHUNG |
| 3 | PHC_SW | G-C, KHUNG |

**X2 — Coc DC ra cau chi F4, F5 (M6) va OUT_P (M5)** (Coc dong M6/M5 han len PCB)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | DCP | KHUNG |
| 2 | DCN | G-A, G-B, G-C, KHUNG |
| 3 | OUT_P | KHUNG |

**X3 — Dau day dien tro xa (gan khung)** (Dau day 2 cuc cao ap, buoc >= 12.5 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | DCP | KHUNG |
| 2 | DIS_R | KHUNG |

**X7 — Lay mau ap bus sang bo S** (Giac cao ap 3 cuc, buoc >= 12.5 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | DCP | KHUNG |
| 2 | NP | KHUNG |
| 3 | DCN | G-A, G-B, G-C, KHUNG |

**X8 — Giac bo driver G-A** (Cum chan cam bo-bo 9 cuc, 2 chan moi cuc, dat sat chan cong mo-dun (bo driver up ngang; cuc 9 = anode diode DESAT kenh 1))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G1A | G-A |
| 2 | E1A | G-A |
| 3 | G2A | G-A |
| 4 | PHA_SW | G-A, KHUNG |
| 5 | G3A | G-A |
| 6 | E3A | G-A |
| 7 | G4A | G-A |
| 8 | DCN | G-A, G-B, G-C, KHUNG |
| 9 | DS1A | G-A |

**X9 — Giac bo driver G-B** (Cum chan cam bo-bo 9 cuc, 2 chan moi cuc, dat sat chan cong mo-dun (bo driver up ngang; cuc 9 = anode diode DESAT kenh 1))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G1B | G-B |
| 2 | E1B | G-B |
| 3 | G2B | G-B |
| 4 | PHB_SW | G-B, KHUNG |
| 5 | G3B | G-B |
| 6 | E3B | G-B |
| 7 | G4B | G-B |
| 8 | DCN | G-A, G-B, G-C, KHUNG |
| 9 | DS1B | G-B |

**X10 — Giac bo driver G-C** (Cum chan cam bo-bo 9 cuc, 2 chan moi cuc, dat sat chan cong mo-dun (bo driver up ngang; cuc 9 = anode diode DESAT kenh 1))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G1C | G-C |
| 2 | E1C | G-C |
| 3 | G2C | G-C |
| 4 | PHC_SW | G-C, KHUNG |
| 5 | G3C | G-C |
| 6 | E3C | G-C |
| 7 | G4C | G-C |
| 8 | DCN | G-A, G-B, G-C, KHUNG |
| 9 | DS1C | G-C |

## Bo P2 - loc luoi + nap mem AC

**X11 — Luoi sau cau chi nhanh (3 day)** (Dau day 3 cuc 400 VAC 16 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | FVG_A | KHUNG |
| 2 | FVG_B | KHUNG |
| 3 | FVG_C | KHUNG |

**X12 — Sau cuon chan CM / truoc K1, qua cau chi nhanh (3 day)** (Dau day 3 cuc 400 VAC 16 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | FVC_A | KHUNG |
| 2 | FVC_B | KHUNG |
| 3 | FVC_C | KHUNG |

**X14 — Tu 3 dien tro dap Rd ve tu loc Cf** (Dau day 3 cuc 400 VAC 16 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | CFT_A | KHUNG |
| 2 | CFT_B | KHUNG |
| 3 | CFT_C | KHUNG |

**X15 — PE** (Coc M4 noi dat)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | PE | KHUNG |

**X17 — Lay mau ap luoi sang bo S (sau cau chi 1 A tren bo)** (Giac cao ap 3 cuc, buoc >= 6.3 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_VG_A | S |
| 2 | S_VG_B | S |
| 3 | S_VG_C | S |

## Bo S - do ap cach ly

**X18 — Ap luoi tu bo P2** (Giac cao ap 3 cuc, buoc >= 6.3 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_VG_A | P2 |
| 2 | S_VG_B | P2 |
| 3 | S_VG_C | P2 |

**X19 — Ap bus tu bo P1** (Giac cao ap 3 cuc, buoc >= 12.5 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_DCP | KHUNG |
| 2 | S_NP | KHUNG |
| 3 | S_DCN | KHUNG |

**X20 — Ap cong DC (sau K3/K4)** (Giac cao ap 2 cuc, buoc >= 12.5 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_OUT_P | KHUNG |
| 2 | S_OUT_N | KHUNG |

**X21 — Tin hieu do ap ve bo C** (Giac 2x8 chan 2.54 mm co khoa (cap det xoan doi))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | VS_VGA_P | C |
| 2 | VS_VGA_N | C |
| 3 | VS_VGB_P | C |
| 4 | VS_VGB_N | C |
| 5 | VS_VGC_P | C |
| 6 | VS_VGC_N | C |
| 7 | VS_VDCP_P | C |
| 8 | VS_VDCP_N | C |
| 9 | VS_VDCN_P | C |
| 10 | VS_VDCN_N | C |
| 11 | VS_VOUT_P | C |
| 12 | VS_VOUT_N | C |
| 13 | +3V3A | C |
| 14 | AGND | C, KHUNG |
| 15 | +5V | C |
| 16 | GND | G-A, G-B, G-C, C |

## Bo G-A - driver cong pha A

**X22 — Cam len bo P1 (chan phu mo-dun)** (O cam bo-bo 9 cuc, 2 chan moi cuc, cao 11 mm (bo driver up ngang tren mo-dun))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G1A | P1 |
| 2 | E1A | P1 |
| 3 | G2A | P1 |
| 4 | PHA_SW | P1, KHUNG |
| 5 | G3A | P1 |
| 6 | E3A | P1 |
| 7 | G4A | P1 |
| 8 | DCN | P1, G-B, G-C, KHUNG |
| 9 | DS1A | P1 |

**X23 — Tin hieu + nguon tu bo C** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | G-B, G-C, C |
| 2 | GND | S, G-B, G-C, C |
| 3 | +3V3 | G-B, G-C, C |
| 4 | GND | S, G-B, G-C, C |
| 5 | PWM_1A | C |
| 6 | PWM_2A | C |
| 7 | PWM_3A | C |
| 8 | PWM_4A | C |
| 9 | DRV_FLT_A# | C |
| 10 | DRV_RDY | G-B, G-C, C |
| 11 | DRV_RST# | G-B, G-C, C |
| 12 | GND | S, G-B, G-C, C |
| 13 | +24V_DRV | G-B, G-C, C |
| 14 | GND | S, G-B, G-C, C |

## Bo G-B - driver cong pha B

**X24 — Cam len bo P1 (chan phu mo-dun)** (O cam bo-bo 9 cuc, 2 chan moi cuc, cao 11 mm (bo driver up ngang tren mo-dun))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G1B | P1 |
| 2 | E1B | P1 |
| 3 | G2B | P1 |
| 4 | PHB_SW | P1, KHUNG |
| 5 | G3B | P1 |
| 6 | E3B | P1 |
| 7 | G4B | P1 |
| 8 | DCN | P1, G-A, G-C, KHUNG |
| 9 | DS1B | P1 |

**X25 — Tin hieu + nguon tu bo C** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | G-A, G-C, C |
| 2 | GND | S, G-A, G-C, C |
| 3 | +3V3 | G-A, G-C, C |
| 4 | GND | S, G-A, G-C, C |
| 5 | PWM_1B | C |
| 6 | PWM_2B | C |
| 7 | PWM_3B | C |
| 8 | PWM_4B | C |
| 9 | DRV_FLT_B# | C |
| 10 | DRV_RDY | G-A, G-C, C |
| 11 | DRV_RST# | G-A, G-C, C |
| 12 | GND | S, G-A, G-C, C |
| 13 | +24V_DRV | G-A, G-C, C |
| 14 | GND | S, G-A, G-C, C |

## Bo G-C - driver cong pha C

**X26 — Cam len bo P1 (chan phu mo-dun)** (O cam bo-bo 9 cuc, 2 chan moi cuc, cao 11 mm (bo driver up ngang tren mo-dun))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G1C | P1 |
| 2 | E1C | P1 |
| 3 | G2C | P1 |
| 4 | PHC_SW | P1, KHUNG |
| 5 | G3C | P1 |
| 6 | E3C | P1 |
| 7 | G4C | P1 |
| 8 | DCN | P1, G-A, G-B, KHUNG |
| 9 | DS1C | P1 |

**X27 — Tin hieu + nguon tu bo C** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | G-A, G-B, C |
| 2 | GND | S, G-A, G-B, C |
| 3 | +3V3 | G-A, G-B, C |
| 4 | GND | S, G-A, G-B, C |
| 5 | PWM_1C | C |
| 6 | PWM_2C | C |
| 7 | PWM_3C | C |
| 8 | PWM_4C | C |
| 9 | DRV_FLT_C# | C |
| 10 | DRV_RDY | G-A, G-B, C |
| 11 | DRV_RST# | G-A, G-B, C |
| 12 | GND | S, G-A, G-B, C |
| 13 | +24V_DRV | G-A, G-B, C |
| 14 | GND | S, G-A, G-B, C |

## Bo R - ro-le AC K1

**X4 — BO R: coc luoi vao K1 (3 x M6, tu cuon chan CM)** (Coc dong M6 han len PCB, 100 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | VC_A | KHUNG |
| 2 | VC_B | KHUNG |
| 3 | VC_C | KHUNG |

**X5 — BO R: coc ra cuon cam L (3 x M6)** (Coc dong M6 han len PCB, 100 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | LM_A | KHUNG |
| 2 | LM_B | KHUNG |
| 3 | LM_C | KHUNG |

**X6 — BO R: cuon + tiep diem phu K1 (ve bo C)** (Giac 5 chan 5.08 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_SAFE | C, KHUNG |
| 2 | COIL_K1 | C |
| 3 | COIL_K1H | C |
| 4 | +24V | C, KHUNG |
| 5 | K1_AUX | C |

## Bo C - dieu khien

**J3 — SWD 6 chan** (Header 1.27 mm 6 chan)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +3V3 | G-A, G-B, G-C |
| 2 | SWDIO | — |
| 3 | SWCLK | — |
| 4 | SWO | — |
| 5 | NRST | — |
| 6 | GND | S, G-A, G-B, G-C |

**J4 — UART debug** (Header 2.54 mm 3 chan)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | UART_TX | — |
| 2 | UART_RX | — |
| 3 | GND | S, G-A, G-B, G-C |

**J5 — CAN (vao/ra noi chuoi)** (Jack 4 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | CAN_H | — |
| 2 | CAN_L | — |
| 3 | GND_CAN | — |
| 4 | +5V_CAN | — |

**J6 — EPO (tiep diem NC ngoai)** (Jack 2 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V | R, KHUNG |
| 2 | +24V_SAFE | R, KHUNG |

**J7 — 24V vao** (Jack nguon 2 chan 5 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_IN | — |
| 2 | GND | S, G-A, G-B, G-C |

**J8 — Quat 24V PWM** (Jack 3 chan)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V | R, KHUNG |
| 2 | FAN_SW | — |
| 3 | FAN_TACH | — |

**JP1 — Jumper dau cuoi** (Jumper 2.54 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | CAN_TERM | — |
| 2 | CAN_L | — |

**X28 — Tin hieu do ap tu bo S** (Giac 2x8 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | VS_VGA_P | S |
| 2 | VS_VGA_N | S |
| 3 | VS_VGB_P | S |
| 4 | VS_VGB_N | S |
| 5 | VS_VGC_P | S |
| 6 | VS_VGC_N | S |
| 7 | VS_VDCP_P | S |
| 8 | VS_VDCP_N | S |
| 9 | VS_VDCN_P | S |
| 10 | VS_VDCN_N | S |
| 11 | VS_VOUT_P | S |
| 12 | VS_VOUT_N | S |
| 13 | +3V3A | S |
| 14 | AGND | S, KHUNG |
| 15 | +5V | S |
| 16 | GND | S, G-A, G-B, G-C |

**X29 — Ra bo driver G-A** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | G-A, G-B, G-C |
| 2 | GND | S, G-A, G-B, G-C |
| 3 | +3V3 | G-A, G-B, G-C |
| 4 | GND | S, G-A, G-B, G-C |
| 5 | PWM_1A | G-A |
| 6 | PWM_2A | G-A |
| 7 | PWM_3A | G-A |
| 8 | PWM_4A | G-A |
| 9 | DRV_FLT_A# | G-A |
| 10 | DRV_RDY | G-A, G-B, G-C |
| 11 | DRV_RST# | G-A, G-B, G-C |
| 12 | GND | S, G-A, G-B, G-C |
| 13 | +24V_DRV | G-A, G-B, G-C |
| 14 | GND | S, G-A, G-B, G-C |

**X30 — Ra bo driver G-B** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | G-A, G-B, G-C |
| 2 | GND | S, G-A, G-B, G-C |
| 3 | +3V3 | G-A, G-B, G-C |
| 4 | GND | S, G-A, G-B, G-C |
| 5 | PWM_1B | G-B |
| 6 | PWM_2B | G-B |
| 7 | PWM_3B | G-B |
| 8 | PWM_4B | G-B |
| 9 | DRV_FLT_B# | G-B |
| 10 | DRV_RDY | G-A, G-B, G-C |
| 11 | DRV_RST# | G-A, G-B, G-C |
| 12 | GND | S, G-A, G-B, G-C |
| 13 | +24V_DRV | G-A, G-B, G-C |
| 14 | GND | S, G-A, G-B, G-C |

**X31 — Ra bo driver G-C** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | G-A, G-B, G-C |
| 2 | GND | S, G-A, G-B, G-C |
| 3 | +3V3 | G-A, G-B, G-C |
| 4 | GND | S, G-A, G-B, G-C |
| 5 | PWM_1C | G-C |
| 6 | PWM_2C | G-C |
| 7 | PWM_3C | G-C |
| 8 | PWM_4C | G-C |
| 9 | DRV_FLT_C# | G-C |
| 10 | DRV_RDY | G-A, G-B, G-C |
| 11 | DRV_RST# | G-A, G-B, G-C |
| 12 | GND | S, G-A, G-B, G-C |
| 13 | +24V_DRV | G-A, G-B, G-C |
| 14 | GND | S, G-A, G-B, G-C |

**X32 — Cam bien Hall A** (Giac 3 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +15V_H | KHUNG |
| 2 | IHALL_A | KHUNG |
| 3 | -15V_H | KHUNG |

**X33 — Cam bien Hall B** (Giac 3 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +15V_H | KHUNG |
| 2 | IHALL_B | KHUNG |
| 3 | -15V_H | KHUNG |

**X34 — Cam bien Hall C** (Giac 3 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +15V_H | KHUNG |
| 2 | IHALL_C | KHUNG |
| 3 | -15V_H | KHUNG |

**X35 — Cam bien Hall DC** (Giac 3 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +15V_H | KHUNG |
| 2 | IHALL_DC | KHUNG |
| 3 | -15V_H | KHUNG |

**X36 — 3 NTC tan nhiet** (Giac 6 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | NTC1 | KHUNG |
| 2 | AGND | S, KHUNG |
| 3 | NTC2 | KHUNG |
| 4 | AGND | S, KHUNG |
| 5 | NTC3 | KHUNG |
| 6 | AGND | S, KHUNG |

**X37 — Cuon contactor / ro-le K1..K6** (Giac 9 chan co khoa 3 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_SAFE | R, KHUNG |
| 2 | +24V_SAFE | R, KHUNG |
| 3 | COIL_K1 | R |
| 4 | COIL_K2 | KHUNG |
| 5 | COIL_K3 | KHUNG |
| 6 | COIL_K4 | KHUNG |
| 7 | COIL_K5 | KHUNG |
| 8 | COIL_K6 | KHUNG |
| 9 | COIL_K1H | R |

**X38 — Tiep diem phu K1, K3, K4** (Giac 4 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V | R, KHUNG |
| 2 | K1_AUX | R |
| 3 | K3_AUX | KHUNG |
| 4 | K4_AUX | KHUNG |
