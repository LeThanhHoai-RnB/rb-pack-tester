# Giắc nối giữa các bo (sinh tự động từ netlist — không sửa tay)

Cột "Nối tới" liệt kê các bo khác (hoặc KHUNG) có chân trên cùng net.

## Bo PD - tu film + thanh cai

**X10 — Vao tu bus (sau KB): DCP2, DCN2** (Lo M6 bat dau cot truc tiep len mat dong (pad 14 mm), 100 A. Kieu coc / dem CHUA CHON MA)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | DCP2 | KHUNG |
| 2 | DCN2 | KHUNG |

**X11 — Bat len cuc DC mo-dun QU (vit M6): 4 = DCP2, 3 = M** (Lo bat vit M6 cuc luc EconoDUAL 3, cach nhau 22 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | DCP2 | KHUNG |
| 2 | M | KHUNG |

**X12 — Bat len cuc DC mo-dun QL (vit M6): 4 = M, 3 = DCN2** (Lo bat vit M6 cuc luc EconoDUAL 3, cach nhau 22 mm)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | M | KHUNG |
| 2 | DCN2 | KHUNG |

**X13 — Tu ra: VO1, VO2 (nhanh re tu cuon cam)** (Lo M6 bat dau cot truc tiep len mat dong (pad 14 mm), 100 A. Kieu coc / dem CHUA CHON MA)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | VO1 | KHUNG |
| 2 | VO2 | KHUNG |

**X14 — Lay mau ap sang cau chi day do -> bo SD** (3 lo han day cao ap roi (lo 1,3 mm), moi lo nam trong mat dong cua net do)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | DCP2 | KHUNG |
| 2 | M | KHUNG |
| 3 | DCN2 | KHUNG |

**X15 — Diem do can bang (khong noi)** (2 diem do roi cach xa nhau (chenh 488 V - KHONG dung header))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | BAL_U | — |
| 2 | BAL_L | — |

## Bo GD-U - driver cong mo-dun tren

**X1 — 7 chan phu mo-dun QU (PressFIT)** (7 lo ep chan phu EconoDUAL 3 theo ban ve datasheet FF450R12ME7_B11 (lo theo AN2006-05 cua Infineon - CHUA doc))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G2_U | KHUNG |
| 2 | E2_U | KHUNG |
| 5 | NTCM_UB | KHUNG |
| 6 | NTCM_UA | KHUNG |
| 7 | G1_U | KHUNG |
| 8 | E1_U | KHUNG |
| 9 | C1_U | KHUNG |

**X2 — Tin hieu + nguon tu bo C** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | GD-L, C |
| 2 | GND | GD-L, SD, C, KHUNG |
| 3 | +3V3 | GD-L, C |
| 4 | GND | GD-L, SD, C, KHUNG |
| 5 | PWM_1A | C |
| 6 | unconnected-(X2-Pad6) | — |
| 7 | PWM_3A | C |
| 8 | unconnected-(X2-Pad8) | — |
| 9 | DRV_FLT_A# | C |
| 10 | DRV_RDY | GD-L, C |
| 11 | DRV_RST# | GD-L, C |
| 12 | GND | GD-L, SD, C, KHUNG |
| 13 | +24V_DRV | GD-L, C |
| 14 | GND | GD-L, SD, C, KHUNG |

## Bo GD-L - driver cong mo-dun duoi

**X3 — 7 chan phu mo-dun QL (PressFIT)** (7 lo ep chan phu EconoDUAL 3 theo ban ve datasheet FF450R12ME7_B11 (lo theo AN2006-05 cua Infineon - CHUA doc))

| Chân | Net | Nối tới |
|---|---|---|
| 1 | G2_L | KHUNG |
| 2 | E2_L | KHUNG |
| 5 | NTCM_LB | KHUNG |
| 6 | NTCM_LA | KHUNG |
| 7 | G1_L | KHUNG |
| 8 | E1_L | KHUNG |
| 9 | C1_L | KHUNG |

**X4 — Tin hieu + nguon tu bo C** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | GD-U, C |
| 2 | GND | GD-U, SD, C, KHUNG |
| 3 | +3V3 | GD-U, C |
| 4 | GND | GD-U, SD, C, KHUNG |
| 5 | PWM_1B | C |
| 6 | unconnected-(X4-Pad6) | — |
| 7 | PWM_3B | C |
| 8 | unconnected-(X4-Pad8) | — |
| 9 | DRV_FLT_B# | C |
| 10 | DRV_RDY | GD-U, C |
| 11 | DRV_RST# | GD-U, C |
| 12 | GND | GD-U, SD, C, KHUNG |
| 13 | +24V_DRV | GD-U, C |
| 14 | GND | GD-U, SD, C, KHUNG |

## Bo SD - do ap cach ly

**X5 — Mien M: DCP2, VO1, tham chieu M** (Dau day cao ap han truc tiep (lo 1,3 mm, day 1000 V co cau chi 1 A o dau nguon), moi kenh mot lo theo cot)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_DCP2 | KHUNG |
| 2 | S_VO1 | KHUNG |
| 3 | S_M | KHUNG |

**X6 — Mien N: M (day rieng), BUSF, tham chieu DCN2** (Dau day cao ap han truc tiep (lo 1,3 mm, day 1000 V co cau chi 1 A o dau nguon), moi kenh mot lo theo cot)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_ML | KHUNG |
| 2 | S_BUSF | KHUNG |
| 3 | S_DCN2 | KHUNG |

**X7 — Mien O2: M (day rieng), tham chieu VO2** (Dau day cao ap han truc tiep (lo 1,3 mm, day 1000 V co cau chi 1 A o dau nguon), moi kenh mot lo theo cot)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_MO | KHUNG |
| 2 | S_VO2 | KHUNG |

**X8 — Mien PK: PKP, tham chieu PKN** (Dau day cao ap han truc tiep (lo 1,3 mm, day 1000 V co cau chi 1 A o dau nguon), moi kenh mot lo theo cot)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | S_PKP | KHUNG |
| 2 | S_PKN | KHUNG |

**X9 — Tin hieu do ap ve bo C** (Giac 2x8 chan 2.54 mm co khoa (cap det xoan doi))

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
| 16 | GND | GD-U, GD-L, C, KHUNG |

## Bo C - dieu khien (bo rb-acdc-c dung lai)

**X16 — Tin hieu do ap tu bo SD** (Giac 2x8 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | VS_VGA_P | SD |
| 2 | VS_VGA_N | SD |
| 3 | VS_VGB_P | SD |
| 4 | VS_VGB_N | SD |
| 5 | VS_VGC_P | SD |
| 6 | VS_VGC_N | SD |
| 7 | VS_VDCP_P | SD |
| 8 | VS_VDCP_N | SD |
| 9 | VS_VDCN_P | SD |
| 10 | VS_VDCN_N | SD |
| 11 | VS_VOUT_P | SD |
| 12 | VS_VOUT_N | SD |
| 13 | +3V3A | SD |
| 14 | AGND | SD, KHUNG |
| 15 | +5V | SD |
| 16 | GND | GD-U, GD-L, SD, KHUNG |

**X17 — Ra bo driver GD-U (giac driver pha A cua bo C)** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | GD-U, GD-L |
| 2 | GND | GD-U, GD-L, SD, KHUNG |
| 3 | +3V3 | GD-U, GD-L |
| 4 | GND | GD-U, GD-L, SD, KHUNG |
| 5 | PWM_1A | GD-U |
| 6 | unconnected-(X17-Pad6) | — |
| 7 | PWM_3A | GD-U |
| 8 | unconnected-(X17-Pad8) | — |
| 9 | DRV_FLT_A# | GD-U |
| 10 | DRV_RDY | GD-U, GD-L |
| 11 | DRV_RST# | GD-U, GD-L |
| 12 | GND | GD-U, GD-L, SD, KHUNG |
| 13 | +24V_DRV | GD-U, GD-L |
| 14 | GND | GD-U, GD-L, SD, KHUNG |

**X18 — Ra bo driver GD-L (giac driver pha B cua bo C)** (Giac 2x7 chan 2.54 mm co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_DRV | GD-U, GD-L |
| 2 | GND | GD-U, GD-L, SD, KHUNG |
| 3 | +3V3 | GD-U, GD-L |
| 4 | GND | GD-U, GD-L, SD, KHUNG |
| 5 | PWM_1B | GD-L |
| 6 | unconnected-(X18-Pad6) | — |
| 7 | PWM_3B | GD-L |
| 8 | unconnected-(X18-Pad8) | — |
| 9 | DRV_FLT_B# | GD-L |
| 10 | DRV_RDY | GD-U, GD-L |
| 11 | DRV_RST# | GD-U, GD-L |
| 12 | GND | GD-U, GD-L, SD, KHUNG |
| 13 | +24V_DRV | GD-U, GD-L |
| 14 | GND | GD-U, GD-L, SD, KHUNG |

**X19 — Cam bien Hall iLA (giac Hall A)** (Giac 3 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +15V_H | KHUNG |
| 2 | IHALL_A | KHUNG |
| 3 | -15V_H | KHUNG |

**X20 — Cam bien Hall iLB (giac Hall B)** (Giac 3 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +15V_H | KHUNG |
| 2 | IHALL_B | KHUNG |
| 3 | -15V_H | KHUNG |

**X21 — Do dong pack IN 200-S (giac Hall DC; chi day tin hieu M + AGND)** (Giac 3 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | unconnected-(X21-Pad1) | — |
| 2 | IHALL_DC | KHUNG |
| 3 | unconnected-(X21-Pad3) | — |

**X22 — Cuon hut (giac cuon K1..K6 cua bo C)** (Giac 9 chan co khoa 3 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V_SAFE | KHUNG |
| 2 | +24V_SAFE | KHUNG |
| 3 | unconnected-(X22-Pad3) | — |
| 4 | COIL_K2 | KHUNG |
| 5 | COIL_K3 | KHUNG |
| 6 | COIL_K4 | KHUNG |
| 7 | unconnected-(X22-Pad7) | — |
| 8 | COIL_K6 | KHUNG |
| 9 | COIL_K1H | KHUNG |

**X23 — Tiep diem phu KB, KP+, KP-** (Giac 4 chan co khoa)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V | KHUNG |
| 2 | K1_AUX | KHUNG |
| 3 | K3_AUX | KHUNG |
| 4 | K4_AUX | KHUNG |

**X24 — Nguon 24 V / AGND ra khung (nguon +-15 V cua IN 200-S)** (Giac nguon 2 chan 5 A)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | +24V | KHUNG |
| 2 | GND | GD-U, GD-L, SD, KHUNG |

**X25 — AGND ra nguon +-15 V cua IN 200-S** (Header 2.54 mm 2 chan)

| Chân | Net | Nối tới |
|---|---|---|
| 1 | AGND | SD, KHUNG |
| 2 | AGND | SD, KHUNG |
