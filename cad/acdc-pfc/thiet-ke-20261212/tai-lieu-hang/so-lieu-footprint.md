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

## TI UCC21750 (driver cổng) — đọc từ SLUSD78C ngày 13/12
- Vỏ DW SOIC-16: thân 7,4–7,6 × 10,1–10,5 mm, bước chân 1,27 mm, chân rộng 0,31–0,51 mm.
- Pad kiểu "HV / isolation": 0,6 × 1,65 mm, hai hàng cách 9,75 mm (suy ra là tâm–tâm vì 9,75 − 1,65 = 8,1 mm đường rò ghi trên bản vẽ). Kiểu IPC: pad dài 2 mm, hàng 9,3 mm, đường rò 7,3 mm.
- Chân: 1 AIN (không dùng → nối COM), 2 DESAT, 3 COM, 4 OUTH, 5 VDD, 6 OUTL, 7 CLMPI, 8 VEE | 9 GND, 10 IN+, 11 IN−, 12 RDY, 13 FLT, 14 RST/EN, 15 VCC, 16 APWM (để hở).
- Cách điện: tăng cường, khe/đường rò > 8 mm, CTI > 600 (nhóm vật liệu I), VIOWM 1500 Vrms / 2121 VDC, VIMP 8 kV.
- Nguồn: VCC 3,0–5,5 V; VDD–COM 13–33 V; VDD–VEE ≤ 33 V; UVLO VDD bật 12,0 V điển hình. Dòng tĩnh VDD 4 mA điển hình (5,9 mA tối đa).
- DESAT 9,15 V điển hình, dòng nạp 500 µA; tắt mềm 400 mA; đỉnh 10 A; RST/EN có điện trở kéo xuống 50 kΩ bên trong.

## Murata MGJ1D241505 (nguồn cổng) — đọc từ KDC_MGJ1_C01 trang 17, ngày 13/12
- Mã bản dán trong datasheet này là **MGJ1D241505MPC** (không thấy hậu tố "TMC" tôi ghi trước đó → phải kiểm lại mã đặt hàng).
- 8 chân dán, hai hàng; pad khuyến nghị 1,00 × 2,30 mm, bước 2,54 mm; chân 2 → chân 3 cách 10,92 mm (qua vạch cách ly). Khoảng cách hai hàng 13,97 mm là SUY RA từ bố cục chữ của bản vẽ, chưa xem được hình → phải kiểm trước khi đặt bo.
- Chân: 1 −Vin, 2 NA (không nối), 3 và 4 −Vout, 5 +Vout, 6 0V, 7 NC, 8 +Vin. (Bảng chân tôi ghi ở lần trước khác bảng này → bảng cũ bỏ.)
- Thân khoảng 19,94 × 14,99 × 4,41 mm, 2,3 g. Đường rò/khe hở ghi 9 mm (không phải 14 mm như tôi ghi trước); thử cách ly 5,7 kVDC.
- Ra +15 V 50 mA và −5 V 50 mA; vào 21,6–26,4 V; tải tối thiểu 10 % (dưới 5 % điện áp ra có thể lên 1,25 lần).

## Vincotech 30-FT12NIA200H7-LG00F18 — bổ sung 13/12
- Điện tích cổng Qg = 1428 nC điển hình (VGE 0/15 V, 960 V, 200 A) cho cả hai nhóm van; không có điện trở cổng trong; bảng tổn hao dùng Rg 2 Ω.
- Ước tính của tôi: ở 16 kHz dòng trung bình mỗi cổng ≈ 1428 nC × 16 kHz ≈ 23 mA (khoảng 30 mA nếu tính biên −5/+15 V) + 4–6 mA dòng tĩnh driver → 27–36 mA trên 50 mA của MGJ1: đủ, dư khoảng 30 %.
- Chân hàn Ø1 mm; 46 chân, toạ độ X 0–70,9, Y 0–36,9 (bảng trang 33). Vít tản nhiệt M5, 3–6 N·m; đáy PCB cách mặt tản nhiệt 12 hoặc 13 mm.
- Kích thước bao và vị trí lỗ bắt vít: CHƯA ĐỌC ĐƯỢC (bản vẽ chỉ có số 107,2 / 93 / 82 / 47 / Ø5,5 không gắn được với chi tiết).

## Omron G9KA (rơ-le AC K1) — đọc từ K335-E1-13 (bản sao của nhà phân phối), ngày 13/12
- Đóng ≤ 30 ms; nhả ≤ 10 ms (1A, 1A-E), ≤ 20 ms (1A1B-E).
- Cuộn 24 VDC: 208 mA, 115,2 Ω, khoảng 5 W (1A, 1A-E); 250 mA, 96 Ω, khoảng 6 W (1A1B-E). Hút ≤ 75 %, nhả 5–35 %.
- Bắt buộc hạ áp giữ: cấp 100–120 % định mức trong 0,1–3 s rồi giữ ở 45–60 % (41–55 % với 1A1B-E); công suất giữ khoảng 1 W.
- Cuộn phải có diode + zener (hoặc varistor): zener khoảng 2 lần áp cuộn, diode chịu ngược ≥ 10 lần áp cuộn.
- Tiếp điểm 1A: mang 260 A ở 85 °C, 800 VAC; cắt 50 A 30.000 lần; khe 4,0 mm; ≤ 0,2 mΩ. Cuộn–tiếp điểm: 5 kVAC, xung 10 kV, đường rò 12,5 mm / khe 10,32 mm (cách điện cơ bản).
- **G9KA-1A1B-E có tiếp điểm phụ thường đóng kiểu "mirror contact" (IEC 60947-4-1 phụ lục F), 1 A 30 VDC** → dùng được để phát hiện tiếp điểm chính bị dính.
- Kích thước: 1A 51 × 51 × 47,2 mm; 1A-E/1A1B-E 51 × 56,7 × 54,5 mm (số nào là chiều cao: theo thứ tự bản vẽ, chưa chắc).
- Lỗ PCB: 1A có 2 rãnh 4,0 × 16,0 và 2 rãnh 1,8 × 3,0; 1A-E có 2 rãnh 3,8 × 26,0 và 2 rãnh 1,8 × 3,0. **Toạ độ từng lỗ và chân nào là cuộn/tiếp điểm: CHƯA ĐỌC ĐƯỢC** (bản vẽ là hình). Chịu ngắn mạch và tiết diện đồng khuyến nghị: không có trong datasheet.

## Đọc từ HÌNH bản vẽ ngày 13/12 (sau khi cài Poppler)
- **Murata MGJ1 (trang 17):** xác nhận hàng trên chân 1, 2 | 3, 4; hàng dưới 8, 7 | 6, 5; chân 2 → 3 cách 10,92; hai hàng cách 13,97; pad 1,00 × 2,30. Footprint đã vẽ khớp.
- **Omron G9KA-1A1B-E (trang 5, nhìn từ ĐÁY):** 2 rãnh tiếp điểm 3,8 × 26,0, tâm cách nhau 31,7 (chân 2, 3); 2 lỗ cuộn 1,8 × 3,0 cách nhau 31, thấp hơn hàng tiếp điểm 34,3 (chân 1, 4, cuộn không phân cực); 2 lỗ tiếp điểm phụ 1,4 × 2,0 cách nhau 10,7, thấp hơn hàng tiếp điểm 17,7 + 22,1 = 39,8 (chân 6) và 17,7 + 24,3 = 42,0 (chân 5). Vị trí ngang của cặp lỗ phụ (đối xứng qua tâm) là đo trên hình, không có kích thước ghi. Thân 51 × 56,7, cao 58,4 (kể cả chân 61).
- **Vincotech flow2 (Flow2-4T13-PD + datasheet trang 33):** bao 107,2 × 47; 2 lỗ bắt tản nhiệt Ø5,5 cách nhau 93 trên đường tâm dài (vùng đầu vít Ø10,7); 4 trụ bắt bo (lỗ Ø2,2) theo lưới 82 ± 0,2 × 39 ± 0,2; vùng chân 76 × 44,6; đáy PCB cách mặt tản nhiệt 12 (13) mm. Bảng toạ độ chân là hình chiếu nhìn từ phía chân (phía PCB): chân 23 ở góc dưới trái, X sang phải, Y lên trên → đặt lên bo KHÔNG lật gương.
- Sơ đồ trang 34 xác nhận: T11 (G11/S11) giữa DC+1 và TM11; T13 (G13/S13) giữa TM11 và Ph1; T14 (G14/S14) giữa Ph2 và TM12; T12 (G12/S12) giữa TM12 và DC−2. S1 = T11, S2 = T13, S3 = T14, S4 = T12.

## TE ECK100BH5AAA — datasheet "High Voltage DC Contactor ECK100B Series" trang 3 (đọc từ hình 13/12)
Thân trụ Ø39,5 (phần dưới Ø35); tai bắt 55,1 rộng, 2 lỗ Ø4,4 cách nhau 46,3 (vít M4, 1,8–2,5 N·m; lỗ khoan trên khung 2 × Ø4,5). Cao tổng 57,8 (thân 52,7). 2 cọc chính M5 ở mặt trên, cách nhau 17,8 (3,5–4,4 N·m). Dây cuộn và dây tiếp điểm phụ là dây mềm 20 AWG dài 300 mm (không có giắc). Nặng 0,18 kg. Không lắp cọc chính quay xuống dưới.

## Bước 2 (13/12/2026) — số liệu đối chiếu cho các mã đã duyệt ở hồ sơ 24

Nguồn "PDF" = datasheet đã tải, có trong DANH-MUC.csv. Nguồn "web" = đọc trên trang/PDF chính hãng qua công cụ đọc web (file không lưu vào đây vì trang chặn tải tự động) — độ tin thấp hơn, kỹ sư cần mở lại.

| Mã | Số liệu | Nguồn |
|---|---|---|
| TI OPA320 DBV (SOT-23-5) | 1 OUT, 2 V−, 3 +IN, 4 −IN, 5 V+ | PDF |
| Microchip MCP6567 SOIC-8 | 1 OUTA, 2 −INA, 3 +INA, 4 VSS, 5 +INB, 6 −INB, 7 OUTB, 8 VDD; tPHL 56 ns điển hình | PDF |
| TI SN74LVC1G74 DCU | 1 CLK, 2 D, 3 Q#, 4 GND, 5 Q, 6 CLR#, 7 PRE#, 8 VCC | PDF |
| TI SN74LVC1G17 DBV | 1 NC, 2 A, 3 GND, 4 Y, 5 VCC | PDF |
| TI SN74LV21A | 1 1A, 2 1B, 3 NC, 4 1C, 5 1D, 6 1Y, 7 GND, 8 2Y, 9 2A, 10 2B, 11 NC, 12 2C, 13 2D, 14 VCC | PDF |
| TI REF3425 DBV-6 | 1 GND_F, 2 GND_S, 3 EN, 4 IN, 5 OUT_S, 6 OUT_F | PDF |
| TI REF2033 DDC-5 | 1 VBIAS (1,65 V), 2 GND, 3 EN, 4 VIN, 5 VREF (3,3 V) | PDF |
| TI TPS70933 DBV | 1 IN, 2 GND, 3 EN, 4 NC, 5 OUT | PDF |
| ST LD39100PU33R DFN6 3×3 | 1 EN, 2 GND, 3 PG, 4 VOUT, 5 NC, 6 VIN, đế tản nhiệt; bước 0,95 | PDF |
| Recom R-78K5.0-2.0 | SIP3 bước 2,54: 1 +Vin, 2 GND, 3 +Vout; 11,5 × 8,5 × 17,5 | PDF |
| Vishay PR03 / PR02 | PR03: Ø5,2 × 16,7 (19,5 cả đoạn sơn), 750 V. PR02: Ø3,9 × 10 (12), 500 V | PDF |
| Vishay TNPV1206 | 700 V, 160 k–2 M, 0,1 % 25 ppm có E96 (402 k) | PDF |
| Vishay BYG23T | 1300 V, 75 ns, SMA | PDF |
| Vishay NTCALUG01T103F | 10 k 1 %, B 3984; lỗ cốt Ø3,7 (M3); 2700 VAC cực–cốt | PDF |
| Mean Well SDR-480-24 | Rơ-le DC-OK 30 V / 1 A; 85,5 × 125,2 × 128,5 | PDF |
| Würth 7461097 (M6) | thân 10 × 10, cao 10,5; chân bước 2,54 trong khung 7,62 × 7,62 (16 chân); lỗ hoàn thiện Ø1,475; 180 A | web |
| Würth 7461147 (M5) | thân 9 × 9, cao 7; chân như trên; 180 A | web |
| Würth 7461096 (M4 ren ngoài) | thân 7 × 7; khung chân 5,08 × 5,08; 130 A | web |
| Würth 61300421821 + 61300421121 | ổ 2×2 thân cao 8,5; chân cắm nhựa 2,54; ghép ≈ 11,04 mm (tính, hãng không ghi); lỗ Ø1,02 / Ø1,1 | web |
| Würth WR-BHD 16 cực 61201622821 | dài tổng 39,82 (cần gạt dài); chân 2 × 8 bước 2,54; lỗ Ø1,02. **Không có bản 12 cực** → dùng 14 cực | web |
| Würth WR-MPC3 662 0xx 111 22 | bước 3,0; dài 3(n−1)+6,65; lỗ chân Ø1,02; chốt định vị Ø1,27; 5 A | web |
| Würth 971100365 | trụ M3 thân 10,0, lục giác 6 | web |
| Phoenix MKDS 5 HV/3-9,52 | 28,56 × 16 × 21,5; chân 0,9 vuông, lỗ Ø1,3; 1000 V ở III/2, 800 V ở III/3 | web |
| Phoenix MKDS 5 HV/2-9,52 | rộng 19,04 | web |
| Phoenix GMKDS 3/3-7,62 | 22,86 × 11,2 × 18; lỗ Ø1,3; 630 V III/2 | web |
| Lapp SKINTOP ST-M 25 | kẹp Ø8–17 (bản cũ 9–17); ren dài 10 | web |
| Sanyo 9GV1224P1J01 | 36 W, 6,35 m³/min, 360 Pa, 64 dB(A); đường cong P–Q dạng số chưa có | web |
| Qualtek 09450 / 09325 / 09250 | ngoài 125,2 / 83,3 / 60; tâm lỗ 104,7 / 71,37 / 50 | web |
| Harting Han S 200 | 200 A, 1500 V, M8; **bản vẽ lỗ khoét chưa lấy được** | web |

Chưa lấy được datasheet (trang chặn tải tự động hoặc không có link PDF cố định): Nexperia BUK98180, Toshiba SSM3K341R, Lite-On LTV-817S, Panasonic EEU-FR, TDK A81-A600X, Eaton CHPV15L85, Schurter OGN / 4304, Wago 281-611, Arcol HS300, Littelfuse (SMBJ, SMCJ, 218, SPXV).

## TDK B32656A0225K (tụ film DC-link) — datasheet B3265*A/G/J/T, bản 6/26 (đọc 13/12)
2,2 µF, 1000 V DC / 500 V AC; thân tối đa 30 (rộng) × 45 (cao) × 42 (dài); 2 chân cách 37,5 ±0,4, dây chân Ø1,0; 16,0 A rms (100 kHz, 85 °C); ESR 4,4 mΩ. Bản 4 chân B32656G0225: cùng thân, 20,0 A, 2,9 mΩ, dây Ø1,2. Dòng 27,5 mm (B32654) chỉ tới 1,5 µF ở 1000 V. **Footprint P1 cũ (27,5 mm, thân 32 × 15) sai; đã sửa thành 37,5 mm, thân 42 × 30, lỗ 1,3.**

## Vishay PR02 (điện trở cân bằng) — datasheet PR01/02/03 (đọc 13/12)
Thân tối đa Ø3,9 × 12,0 (L2), dây Ø0,78 hoặc 0,58. Footprint P1: bước 17,5, lỗ 1,1 → **khớp** (uốn chân tay, mỗi bên dư 2,75 mm). Tên footprint còn ghi "3W" là tên cũ.

## Samtec FTSH-103-01-L-DV — catalog ftsh_smt.pdf (đọc 13/12)
Xác nhận bước 1,27 mm, 3,4 A/chân, 280 VAC. Catalog **không có** land pattern; footprint vẫn theo trí nhớ, cần bản vẽ footprint riêng của Samtec.
