# Số liệu footprint đọc từ datasheet hãng (13/12/2026)

Do các tác tử tra cứu đọc từ PDF của hãng. Mục ghi "CHƯA ĐỌC" là chưa có số, không điền theo trí nhớ.

## Vincotech 30-FT12NIA200H7-LG00F18 (flowNPC 2) — datasheet D2-14 Rev 2, 04/03/2024, trang 33–34
Gốc toạ độ = chân 23, đơn vị mm. Chân Ø1 ±0,05; chiều cao mặt tản nhiệt → đầu chân 17,2 ±0,5. Tâm mô-đun X = 35,45; đường tâm lỗ bắt tản nhiệt Y = 18,45. Vít tản nhiệt M5 (4–6 N·m); 4 vít bắt bo BN82428 Ø2,5 × 6, 0,4 N·m, bắt TRƯỚC khi hàn.

| Chức năng | Chân: X / Y |
|---|---|
| DC+1 | 1: 70,9/3 · 2: 70,9/0 · 3: 68,4/0 · 4: 65,9/0 |
| GND1 (trung tính) | 5: 58,2/0 · 6: 55,7/0 · 7: 53,2/0 · 8: 50,7/0 |
| DC−1 | 9: 43/0 · 10: 40,5/0 · 11: 38/0 · 12: 38/3 |
| DC−2 | 13: 32,9/3 · 14: 32,9/0 · 15: 30,4/0 · 16: 27,9/0 |
| GND2 | 17: 20,35/0 · 18: 17,85/0 · 19: 15,35/0 · 20: 12,85/0 |
| DC+2 | 21: 5/0 · 22: 2,5/0 · 23: 0/0 · 24: 0/3 |
| Ph2 | 26: 4,6/36,9 · 27: 7,1/36,9 · 28: 9,6/36,9 · 29: 12,1/36,9 |
| Ph1 | 32: 43/36,9 · 33: 45,5/36,9 · 34: 48/36,9 · 35: 50,5/36,9 |
| Cổng / emitter phụ | G11 38: 61,65/25,05 · S11 39: 60,65/22,05 · G12 30: 29,9/36,9 · S12 31: 33/36,8 · G13 42: 47,2/33,9 · S13 41: 46,2/30,9 · G14 46: 15,95/13,7 · S14 45: 18,95/13,7 |
| Điểm giữa | TM11 40: 54,35/14,6 · TM12 44: 29,2/13,3 · TM14 25: 0/16,35 · TM15 43: 44,15/17,7 |
| NTC | 36: 64,1/36,9 · 37: 70,9/36,9 |

Mô-đun gồm HAI nửa mạch, phải nối trên bo: Ph1+Ph2, DC+1+DC+2, GND1+GND2, DC−1+DC−2.
- Nửa trên: DC+1 → T11 (ngoài) → TM11 → T13 (trong) → Ph1; D11 kẹp GND1 → TM11. D13, D15 nối tiếp từ DC−1 tới Ph1 (TM15 ở giữa); D45 giữa GND1 và TM15.
- Nửa dưới: DC+2 → D14 → TM14 → D16 → Ph2 → T14 (trong) → TM12 → T12 (ngoài) → DC−2; D12 kẹp TM12 → GND2; D46 giữa GND2 và TM14.
- Ánh xạ sang schematic của ta: S1 = T11 (G11/S11), S2 = T13 (G13/S13), S3 = T14 (G14/S14), S4 = T12 (G12/S12). E1 = TM11 (= S11), E3 = TM12... **PHẢI KIỂM LẠI chiều từng diode ở trang 34 trước khi chốt.**
- CHƯA ĐỌC: kích thước bao, vị trí và đường kính lỗ tản nhiệt, vị trí 4 trụ bắt bo, lỗ khoan/pad khuyến nghị, dòng tối đa mỗi chân, khả năng chịu ngắn mạch, I²t diode.

## TI UCC21750 (DW SOIC-16) — SLUSD78C
1 AIN, 2 DESAT, 3 COM, 4 OUTH, 5 VDD, 6 OUTL, 7 CLMPI, 8 VEE | 9 GND, 10 IN+, 11 IN−, 12 RDY, 13 FLT, 14 RST/EN, 15 VCC, 16 APWM. VCC 3–5,5 V; VDD–COM 13–33 V; VDD–VEE ≤ 33 V. DESAT 9,15 V, 500 µA. Land thường: 16 × (2,0 × 0,6), bước 1,27, tâm hàng 9,3 (đường rò 7,3). Land cao áp: 16 × (1,65 × 0,6), tâm hàng 9,75 (đường rò 8,1). AIN không dùng nối COM.

## TI AMC1411 (DWL) — SBASAA7A
1 VDD1, 2 IN, 3 SHTDN (tích cực cao, có kéo lên trong → nối GND1), 4 GND1, 5 GND2, 6 OUTN, 7 OUTP, 8 VDD2. Land tối ưu đường rò: 8 × (1,875 × 0,6), bước 1,27, tâm hàng 16,475. Ra vi sai, hệ số 1, điện áp chung 1,44 V.

## Murata MGJ6D121510WMC — ĐÃ NGỪNG SẢN XUẤT (trang tìm sản phẩm Murata)
SMD 7 pad 3,38 × 2,41; hai cột cách 42,82; thân 45,98 × 27,81 × 9,15.

## RECOM RHV2-0505S/R20 — REV 1/2022
SIP16 45 × 15 × 17; chân 1 +Vin (x=0), 2 −Vin (2,54), 14 −Vout (33,02), 16 +Vout (38,10); hàng chân cách đầu thân 3,45 và cách mép dài 1,5; chân 0,5 × 0,25. Lỗ khoan CHƯA ĐỌC.

## LEM LA 205-S — Version 9
Giắc Molex 5046 4 chân bước 2,5: 1 = +Vc, 2 = M, 3 = −Vc, 4 = NC. Bao 66 × 56,5 × 56,3; lỗ luồn 22,7 × 17,4, tâm cao 23,2 trên đế; 2 lỗ Ø5,5 (M5) chéo nhau 50 × 44,5.

## Bo điều khiển
- RECOM RPMB-3.0: LGA 25 pad 1,06, lưới 5×5 bước 2,29. A1,A2 Vin; A5,B5 Vout; C5 Sense; C1 CTRL; D1 PGood; E5 Trim; E1,E2 NC; còn lại GND. Tụ vào 4,7 µF 50 V bắt buộc.
- Traco THD 10-2423N: DIP-24 31,8 × 20,3 × 10,2; bước 2,54, hàng cách 15,22; 1 Remote; 2,3 −Vin; 9,16 Common; 11 −Vout; 14 +Vout; 22,23 +Vin.
- RECOM R1SX-0505/H: pad 1,27 × 2,54, bước 2,54, tâm hàng 9,53; 1 −Vin, 2 +Vin, 4 −Vout, 5 +Vout, 8 NC.
- TI ISO1042 DW-16: 1 VCC1; 2,8 GND1; 3 TXD; 5 RXD; 9,10,15 GND2; 11,16 VCC2; 12 CANL; 13 CANH; 4,6,7,14 NC.
- STM32G474 LQFP100: pad 1,2 × 0,3, bước 0,5, tâm hàng 15,5.

## Bo lọc / công suất
- TDK B43544E9108M0 (Ø35 × 70): 2 chân bước 10 ±0,1, lỗ Ø2 ±0,1.
- Vishay MKP1847H62035 (20 µF 350 VAC): thân 35 × 50 × 57,5 (57,5 dọc theo bước 52,5); bản 4 chân: (±26,25, ±10,15), lỗ Ø1,7, chân Ø1,2.
- TDK S20K510: bước chân 10, chân Ø1,0, rộng 21,5, dày 7,1.
- Tụ snubber: B32656S là loại chân lá bắt vít, KHÔNG hợp mô-đun chân hàn. Thay: TDK B32674D8225K000, 2,2 µF, 875 V DC ở 85 °C (1050 V ở 70 °C), 18 × 33 × 31,5, bước 27,5, chân Ø0,8 — đặt giữa DC+ và N, giữa N và DC− (mỗi nửa 550 V).
- Kẹp cầu chì 10×38 hàn bo: Schurter CSO 0751.0505…0508, 1500 V, 32 A; mỗi kẹp 2 chân Ø2,35 cách 15, lỗ định vị Ø3,4 ở giữa; hai kẹp cách tâm 30. Toạ độ lỗ dọc trục cầu chì: −7,5; 0; 7,5; 22,5; 30; 37,5.
- Mersen 15NH1XLGBAT80B: thân 125,5 × 39,5 × 52,5, dài tổng 192,5, lưỡi dày 6; khoảng cách lỗ bu-lông CHƯA ĐỌC.

## TE ECP150BHBADA — datasheet 12/24
Chỉ có bản thường mở. 1500 V DC, 350 A; cắt 150 A/1500 V 2500 lần; cuộn 24 V hút 50 W (0,2 s), giữ 5 W; 104 × 75,5 × 108, 1,3 kg; cọc M6.
