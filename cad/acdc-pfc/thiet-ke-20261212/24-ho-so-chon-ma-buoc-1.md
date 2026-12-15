# 24 — Hồ sơ chọn mã, bước 1: linh kiện quyết định hình dạng bo và vỏ

> Bản trình duyệt 13/12/2026. Anh Hoài duyệt; mỗi dòng có 2–3 phương án và một đề xuất.
>
> **Độ tin cậy của số liệu:** các mã và thông số dưới đây lấy từ tra cứu web (trang hãng và nhà phân phối), phần lớn từ đoạn trích kết quả tìm kiếm, **chưa mở datasheet gốc**. Sau khi anh duyệt, bước 2 sẽ tải datasheet chính hãng của đúng các mã được chọn, đối chiếu lại từng kích thước rồi mới sửa footprint. Mã nào đối chiếu không khớp sẽ báo lại. Tồn kho là số tại lúc tra, có thể đã đổi. Chưa liên hệ nhà cung cấp nào.
>
> Không nằm trong bảng: điện trở, tụ gốm cỡ 0603/0805/1206 loại thông dụng; dây cáp; các mã đã duyệt trước (mô-đun NPC, driver UCC21750, nguồn cổng MGJ1, rơ-le G9KA, contactor ECK100B, Hall LEM, tụ bus, STM32G474…).

## A. Các điểm thiết kế phải sửa mà việc tra mã làm lộ ra

| # | Phát hiện | Hệ quả | Đề xuất |
|---|---|---|---|
| A1 | Không có trụ nhựa M3 dài 11 mm tiêu chuẩn (chỉ 10 và 12 mm) | Bo driver đang thiết kế cách P1 11 mm | Trụ 10 mm + vòng đệm nhựa 1 mm; hoặc đổi ổ cắm Samtec ESQ để chọn chiều cao ghép 12 mm. Chốt ở bước 2 sau khi có bản vẽ ổ cắm |
| A2 | Không tìm được MOSFET 100 V SOT-223 nào có thông số mở hẳn ở 3,3 V | 7 mạch lái cuộn hút trên bo C đang lái thẳng từ chân MCU 3,3 V | Thêm tầng đệm 5 V (IC đệm 74HCT hoặc driver cổng nhỏ) trước MOSFET; sửa schematic bo C ở bước 2 |
| A3 | IC chuẩn 1,65 V có thật (REF2033) nhưng phải cấp từ 5 V | Bo C cần đường 5 V sạch cho IC này | Đã có đường 5 V trên bo C; kiểm lại nguồn cấp ở bước 2 |
| A4 | Điện trở 400 kΩ không thuộc dãy chuẩn; loại 0,1 % chịu ≥ 500 V chưa xác nhận được mã | Mạch chia áp trên bo S | Đổi sang 402 kΩ (hệ số chia đổi 0,5 %, firmware chỉnh hệ số) hoặc tăng số điện trở nối tiếp để mỗi con chịu áp thấp hơn. Cần đọc datasheet Vishay TNPV trước khi chốt |
| A5 | Cầu đấu PCB cỡ nhỏ cho dây đo chỉ tới 1000 V, bước 9,52 mm; loại bước 15 mm là cỡ 35 mm², quá to | Giắc lấy mẫu áp bus trên P1 và S yêu cầu bước ≥ 12,5 mm | Dùng MKDS 5 HV loại 3 cực nhưng bỏ trống cực giữa (bước hiệu dụng 19 mm); kỹ sư đối chiếu bảng điện áp của hãng |
| A6 | NTC đầu cốt tiêu chuẩn có lỗ 3,7 mm (vít M3), không có M4 | Lỗ bắt NTC trên tản nhiệt (GC-07) đang là M4 | Đổi lỗ NTC thành M3 |
| A7 | Cầu đấu cầu chì 5×20 trên ray DIN: Phoenix chỉ 6,3 A; Wago 281-611 đạt 10 A | Nhánh quạt 8 A | Dùng Wago 281-611, hoặc chuyển sang cầu chì 10×38 |
| A8 | Không tìm được cọc xuyên vách M8 1500 V đúng nghĩa | Cổng DC ra của mô-đun | Dùng đầu nối Harting Han S 200 (200 A, 1500 V) thay cọc trần; đổi lỗ khoét mặt sau |
| A9 | Điện trở cân bằng: thân 15–19,5 mm tùy mã, bước chân trên P1 đang là 17,5 mm | Có thể phải nới bước chân lên 22,5 mm | Chốt mã trước rồi sửa footprint; dải mép sau P1 còn chỗ |
| A10 | Quạt 120 mm đạt 134 CFM ở 150–250 Pa: chỉ Sanyo 9GV1224 chắc đủ (361 Pa cực đại); Delta sát biên | Ồn 64 dB(A) mỗi quạt, 36 W mỗi quạt | Chấp nhận, hoặc giảm lưu lượng yêu cầu; cần đường cong P–Q từ datasheet |

## B. Bảng phương án

Cột "Đề xuất" in đậm. "DK" = Digi-Key.

### B1. Linh kiện công suất và bảo vệ

| Chức năng | Yêu cầu tối thiểu | Ứng viên | Kích thước chính | Mua được (lúc tra) | Đề xuất và lý do |
|---|---|---|---|---|---|
| Điện trở cân bằng tụ (24 cái, P1) | 150 kΩ, ≥ 3 W, ≥ 500 V | (1) Vishay PR03 150k — 750 V; (2) TE ROX3SJ150K; (3) Stackpole RSPF3JB150K | (1) Ø5,2 × 16,7 hoặc 19,5 (hai nguồn lệch); (2) Ø5,5 × 16; (3) Ø5,5 × 15 | (2) DK 14.583; (1) RS, Farnell | **(1) Vishay PR03**: mã duy nhất thấy ghi điện áp. (2), (3) chưa thấy điện áp làm việc |
| Diode DESAT (2 nối tiếp, 12 vị trí) | ≥ 1 kV, nhanh, điện dung thấp, SMD | (1) Vishay BYG23T — 1300 V, 75 ns, 9 pF; (2) ST STTH112A — 1200 V, 75 ns; (3) GeneSiC GAP3SLT33-214 — 3300 V SiC, một con | (1), (2) SMA; (3) SMB | (2) DK 86.968; (1) DK có | **(1) BYG23T**: có số điện dung, giữ nguyên footprint SMA. (3) chỉ cần một con nhưng đổi footprint và đắt |
| Tụ Y2 4,7 nF (P2) | 300 VAC, chân xuyên lỗ | (1) Vishay VY2472M49Y5US6TV7 — Y2 300 VAC; (2) Murata DE2E3SA472MA3BY02F | Bước 7,5 mm, đĩa Ø12,5, cao 16,5 | (1) DK 64.736 | **(1) Vishay VY2**: rõ điện áp. Murata phải chốt đúng hậu tố (250 hay 400 V) |
| Điện trở dập tụ Y 68 Ω 2 W (P2) | Chịu xung | (1) Bourns WS2M68R0J — dây quấn; (2) TE ROX2SJ68R; (3) TE CCR268RKB — gốm khối | (1) Ø5 × 11,5; (2) Ø5 × 12; (3) Ø7 × 19 | (1) DK 11.000; (2) DK 36.382 | **(1) Bourns WS2M**: dây quấn chịu năng lượng xung tốt hơn màng |
| Ống phóng khí (P2) | 600 V, 20 kA | (1) TDK A81-A600X (B88069X2990T502); (2) Littelfuse CG2600L; (3) Bourns 2049-60-BLF | Khoảng Ø8 × 6 (chưa đối chiếu) | (1) DK 3.744; (2) DK 530 | **(1) TDK A81-A600X**. (3) loại: hai nguồn ghi 15 và 20 kA |
| Điện trở chia áp cao áp (30 cái, S) | 400 kΩ 0,1 % 25 ppm, ≥ 500 V mỗi con | (1) Vishay TNPV1206 402 kΩ; (2) Susumu RGV; (3) Panasonic ERA-8X | 1206 | Chưa xác nhận mã cụ thể | **(1) Vishay TNPV, giá trị 402 kΩ** — xem A4; phải đọc datasheet trước khi chốt |
| Điện trở cổng 3,3 Ω và 2,2 Ω 2 W (24 cái, G) | Chịu xung, 2512 | (1) Bourns CRM2512-JW-3R3ELF / -2R2ELF; (2) Bourns CRS2512-FW-3R30ELF; (3) Yageo SR2512JK-7W2R2L | 2512, 6,4 × 3,2 | (2) DK 59.611; (3) DK 3.868; (1) chờ 18 tuần | **(2) CRS2512 cho 3,3 Ω + (3) Yageo SR2512 cho 2,2 Ω**: có hàng. (1) có cả hai giá trị nhưng chờ lâu |
| TVS cực cổng (12 cái) | 18 V hai chiều 600 W | Littelfuse SMBJ18CA; ST SMBJ18CA-TR | SMB | DK 180.895 | **Littelfuse SMBJ18CA** (một lựa chọn hợp lý, nhiều hãng thay được) |
| TVS cuộn hút (6 cái) | 36 V hai chiều 600 W | Littelfuse SMBJ36CA | SMB | DK 147.582 | **SMBJ36CA** |
| TVS đầu vào 24 V | 33 V 1,5 kW | Littelfuse SMCJ33A | SMC | DK 46.024 | **SMCJ33A** |
| Điện trở nạp DC 220 Ω | Xung ≥ 1 kJ, tới 1000 V | (1) Arcol HS300 220R — 2500 V; (2) Arcol HS200 — 1900 V; (3) Arcol HS100 — nhỏ nhất | (1), (2) rộng 72,5, cao 41,8, dài khoảng 121–146; (3) 65 × 27 × 24 | (1) RS; (3) DK 86 | **(1) HS300**: dư năng lượng xung và điện áp. Đường cong xung chưa đọc được; đổi khối 3D |
| Điện trở giữ K1 100 Ω 5 W (3 cái, R) | Dây quấn | (1) Yageo SQP500JB-100R; (2) TE SQMW5100RJ — đứng | (1) 9,5 × 9 × 22; (2) 25 × 13 × 9 | (1) DK 7.073 | **(1) Yageo SQP500** |
| Cầu chì nhánh xả 2 A 1500 V 10×85 | gPV | (1) Littelfuse SPXV002.L; (2) Phoenix 3062766 | Ø10,3 × 85 | (1) DK 48, chờ 15 tuần; (2) RS | **(2) Phoenix 3062766** nếu RS có hàng, không thì (1) |
| Đế cầu chì 10×85 | 1500 V, ray DIN | (1) Eaton CHPV15L85; (2) Mersen US15M1HEL; (3) Littelfuse LFPXV0001Z | (1) 22 × 129 × 69; (2) 22,4 × 143 × 69 | (1) chờ 5 tuần; (3) chờ 23 tuần | **(1) Eaton CHPV15L85**: thấp nhất, chờ ngắn nhất |
| Cầu chì nhánh quạt 8 A + đế | 24 V DC, ray DIN | (1) Wago 281-611 + cầu chì 5×20; (2) Eaton CHM1DU + cầu chì 10×38 PV-8A10F | (1) rộng 8; (2) 17,6 × 69 × 85 | Có | **(1) Wago 281-611**: nhỏ, đủ 10 A |
| Đế cầu chì 5×20 hàn bo (bo C, 2 cái) | 10 A | (1) Schurter OGN 0031.8201 + nắp; (2) Littelfuse 646 + nắp; (3) Keystone 3517 (kẹp) | (1) bước chân 22,5 | (1) Farnell 251; (3) DK 105.182 | **(1) Schurter OGN** |
| Cầu chì 5×20 trễ 5 A và 2 A | 250 V | Littelfuse 0218005.MXP, 0218002.MXP | 5 × 20 | Có | **Littelfuse 218**. Định mức DC chưa thấy: phải kiểm |

### B2. Giắc, cọc nối, chi tiết lắp

| Chức năng | Yêu cầu tối thiểu | Ứng viên | Kích thước chính | Mua được | Đề xuất và lý do |
|---|---|---|---|---|---|
| Cọc lực M6 hàn/ép bo (P1, R) | ≥ 100 A | Würth REDCUBE: (1) 7461097 ren trong 180 A; (2) 7461098 ren ngoài 250 A; (3) 7461084 ren trong 160 A | (1) 10 × 10, cao 10,5; (2) 13 × 13, cao 15,5 | DK, Farnell | **(1) 7461097**: thấp, đủ dòng. Sơ đồ chân ép chưa đọc được |
| Cọc M5 (ra cầu chì DC) | ≥ 100 A | Würth 7461147 (180 A); 7460305 (160 A) | 9 × 9, cao 7 | Có | **7461147** |
| Cọc đất M4 (P2) | — | Würth 7461096 (ren ngoài); 7461095 (ren trong) | 7 × 7, cao 9 | Có | **7461096** |
| Giắc dây đo cao áp 2/3 cực (P1, P2, S) | 1100 V DC | (1) Phoenix MKDS 5 HV/3-9,52 (1904150), bỏ cực giữa; (2) MKDS 5 HV/2-9,52 (1902547); (3) Phoenix MKDSP 25 bước 15 mm | (1) 28,6 × 16 × 21,5; (2) rộng 19 | RS | **(1)** — xem A5 |
| Cầu đấu 3 cực 400 VAC 16 A (P2, 4 cái) | ≥ 400 VAC, 2,5 mm² | Phoenix GMKDS 3/3-7,62 (1731734) — 630 V, 24 A | Chưa lấy được | RS, Farnell | **GMKDS 3/3-7,62** (một lựa chọn hợp lý) |
| Giắc cáp dẹt 2×6, 2×8 có khóa (C, G, S) | 2,54 mm | Würth WR-BHD 61201622821 (16 chân), bản 12 chân cùng họ + đầu IDC | Chưa lấy được | RS (16 chân) | **Würth WR-BHD**. Mã 12 chân và mã đầu IDC chưa xác nhận |
| Giắc dây–bo có khóa 2–9 cực (C, R, P2) | ≥ 3 A | (1) Molex Micro-Fit 3.0 (43650, 43045) — 8,5 A; (2) Würth WR-MPC3 — 5 A, đủ 2–12 cực một hàng; (3) JST VH | Bước 3,0 mm | Có | **(2) Würth WR-MPC3**: một họ phủ đủ 2, 3, 4, 5, 6, 9 cực; tương thích cơ khí với Micro-Fit |
| Chân cắm bo–bo P1 ↔ bo driver | 2,54 mm, ghép cao 11 mm | (1) Würth 61300421821 (ổ 2×2) + 61300421121 (chân 2×2); (2) Samtec SSQ-102-01 + TSW; (3) Samtec ESQ-102-12 (thân 11,05 mm) | Ổ dài 5,58 | Würth, RS | **(1) Würth**, kèm sửa A1. (3) nếu cần chọn chiều cao chính xác |
| Trụ nhựa bo driver (12 cái) | M3 đực–cái | Würth 971100365 (10 mm); 971120365 (12 mm) | Lục giác 6 mm | RS (10 mm tạm hết) | **10 mm + đệm 1 mm** — xem A1 |
| Cổng DC ra | 1500 V, ≥ 150 A | (1) Harting Han S 200 (09 93 001 0302 / 0328) — 200 A; (2) Dinkle DKM50 — cọc M8 trên ray DIN | Chưa có kích thước | RS, Bürklin | **(1) Han S 200** — xem A8. Chỉ IP40 khi cắm |
| Giắc 230 V có cầu chì | 10 A, C14 | Schurter KEA 4301.0521; Schurter 4304.6020; Schurter DD11 | Chưa có lỗ khoét | RS, Farnell | **Schurter 4304.6020** (ngăn cầu chì liền) |
| Giắc SWD, DIP 4, jumper | — | Samtec FTSH-103-01-L-DV; Würth 418121270804; Würth 60900213421 | FTSH 3,8 × 5,8 | Có | Như liệt kê (một lựa chọn hợp lý) |
| Ốc siết cáp M25 (6 cái) | Cáp Ø11–13 | Lapp SKINTOP ST-M 25 (53111030); Phoenix G-INB M25; Wiska ESKV M25 | Kẹp 9–17 mm | RS, Bürklin | **Lapp SKINTOP ST-M 25** |

### B3. IC và linh kiện có vỏ riêng trên bo C, bo S

| Chức năng | Yêu cầu tối thiểu | Ứng viên | Vỏ | Mua được | Đề xuất và lý do |
|---|---|---|---|---|---|
| Op-amp đôi (10 cái) | RRIO, ≥ 10 MHz, lệch ≤ 1 mV, 3,3 V | (1) TI OPA2320 — 20 MHz, 150 µV; (2) TI OPA2365 — 50 MHz; (3) TI OPA2388 — 10 MHz, không trôi | SOIC-8 (cả ba); (1), (3) có thêm VSSOP-8 | Không thấy số tồn | **(1) OPA2320**: đủ nhanh, có hai kiểu vỏ |
| Bộ so sánh đôi (4 cái) | < 100 ns, ra cực hở | (1) Microchip MCP6567 — 56 ns; (2) TI TLV9022 — 100 ns; (3) TI TLV3202 — 40 ns nhưng ra đẩy–kéo | SOIC-8 / MSOP-8 | (1) có lúc hết hàng | **(1) MCP6567**: mã duy nhất đạt cả hai điều kiện |
| Chuẩn áp 2,5 V | 0,1 %, 25 ppm | (1) TI REF3425 — 0,05 %, 6 ppm; (2) ADI ADR3425 — 0,1 %, 8 ppm | SOT-23-6 (không có loại 3 chân đạt yêu cầu) | DK có | **(1) REF3425**; đổi footprint sang 6 chân |
| Chuẩn áp 1,65 V | 0,1 % | (1) TI REF2033 — ra 3,3 V và 1,65 V, 0,05 %; (2) chuẩn 3,3 V + chia + đệm | SOT-23-5 mỏng | DK 5.391 | **(1) REF2033** — xem A3 |
| Cổng AND 8 ngõ vào | 3,3 V | (1) TI SN74LV21A (2 × AND 4) + 1 cổng AND 2; (2) CD4068B — chậm | SOIC-14 / TSSOP-14 | — | **(1) SN74LV21A** |
| Chốt có set/reset | 3,3 V | TI SN74LVC1G74; Nexperia 74LVC1G74 | VSSOP-8 (2,3 × 2,0) | — | **SN74LVC1G74 vỏ DCU** |
| Đệm Schmitt | 3,3 V | TI SN74LVC1G17 | SOT-23-5 | Bản Diodes Inc. 37.571 | **SN74LVC1G17 SOT-23-5** |
| 4 cổng AND 2 ngõ (3 cái) | < 10 ns | TI SN74LVC08A; Diodes 74LVC08A | TSSOP-14 / SOIC-14 | — | **SN74LVC08A TSSOP-14** |
| Thạch anh 8 MHz | 10 ppm | (1) Abracon ABM3B-8.000MHZ-10-1-U-T — 5032, ESR 200 Ω; (2) ECS-80-10-33-CHN — 3225, ESR 400 Ω; (3) Jauch J32SMX | 5,0 × 3,2 hoặc 3,2 × 2,5 | DK | **(1) Abracon 5032**: ESR thấp hơn, dễ khởi động dao động |
| MOSFET lái cuộn hút (7 cái) | 100 V, ≥ 3 A, SOT-223 | (1) Nexperia BUK98180-100A — 4,6 A, mở ở 4,5–5 V; (2) Diodes DMN10H220LE — 2,3 A; (3) Diodes ZXMN10A25G — cần 10 V | SOT-223 | (1) DK hết, LCSC có | **(1) BUK98180-100A + tầng đệm 5 V** — xem A2 |
| MOSFET quạt | 60 V, 3 A | (1) Toshiba SSM3K341R — 6 A; (2) Infineon IRLML0060 — 2,7 A | SOT-23F / SOT-23 | (1) DK có | **(1) SSM3K341R**; cũng nên lái 5 V |
| Optocoupler E-STOP | CTR ≥ 100 % | (1) Lite-On LTV-817S hạng C; (2) Everlight EL817S1(C); (3) Toshiba TLP291(GB) | (1), (2) SMD-4 bước 2,54; (3) SOP-4 bước 1,27 | DK, LCSC | **(1) LTV-817S-C**; (2) thay được cùng footprint |
| Schottky chống ngược cực | 5 A 60 V | Diodes B560C; SMC SK56 | SMC | DK | **B560C** |
| Tụ hóa 470 µF 50 V | 105 °C | (1) Panasonic EEU-FR1H471 — 10.000 h; (2) Rubycon 50ZLH470M | Ø12,5 × 20, bước 5 | RS, LCSC | **(1) Panasonic EEU-FR** |
| Nguồn 24 → 5 V | ≥ 1,5 A | (1) Recom R-78K5.0-2.0 — mô-đun 3 chân; (2) TI TPSM33625 — mô-đun QFN; (3) TI LMR51420 + cuộn cảm | (1) 11,5 × 8,5 × 17,5 | TME, RS | **(1) Recom R-78K5.0-2.0**: đơn giản nhất, ít rủi ro layout |
| Ổn áp 5 → 3,3 V 1 A | Nhiễu thấp | (1) ST LD39100PU33R; (2) TI TPS7A8101; (3) ADI ADP7158-3.3 | DFN/SON 3 × 3 | (1) DK 6.589 | **(1) LD39100PU33R** |
| Ổn áp 3,3 V phía cách ly (4 cái, S) | Vào ≥ 16 V, 150 mA | (1) TI TPS70933 — tới 30 V; (2) Microchip MCP1804T-3302 — tới 28 V; (3) TI LP2985-33 — đúng 16 V | SOT-23-5 | (2) DK | **(1) TPS70933** |
| Thu phát CAN | CAN-FD | (1) TI TCAN334G — 3,3 V; (2) TI TCAN1042HGV — 5 V; (3) Microchip MCP2562FD | SOIC-8 | — | **(1) TCAN334G**: một nguồn 3,3 V. (Mã hiện có trong schematic đã duyệt thì giữ; dòng này để dự phòng) |
| Bảo vệ đường CAN | 24 V | TI ESD2CAN24-Q1; onsemi NUP2105L | SOT-23 | — | **NUP2105L** |

### B4. Quạt, nguồn phụ, cơ khí

| Chức năng | Yêu cầu tối thiểu | Ứng viên | Kích thước | Mua được | Đề xuất và lý do |
|---|---|---|---|---|---|
| Quạt 120 × 38 (3 cái) | 24 V, PWM + tach, 134 CFM ở 150–250 Pa | (1) Sanyo Denki 9GV1224P1J01 — 224 CFM, 361 Pa, 36 W, 64 dB; (2) Delta PFB1224GHEP5 — 212 CFM, 258 Pa; (3) ebm-papst 4114 N/2H8P — 120 W, 78 dB | 119 × 119 × 38 | (1) DK 352; (2) DK 199 | **(1) Sanyo 9GV1224P1J01** — xem A10 |
| Quạt 80 mm (2 cái, hầm tụ) | 24 V, PWM + tach | (1) Sanyo 9GA0824P4J001 — 80 × 25, 73 CFM, 174 Pa, 48 dB; (2) Sanyo 9GV0824P1G031 — 80 × 38, 138 CFM, 65 dB | 80 × 80 × 25 / 38 | (1) DK 1.650; (2) DK 2.513 | **(1) 9GA0824P4J001**: đủ gió cho giàn tụ, êm |
| Quạt 60 × 25 (1 cái) | 24 V, PWM + tach | (1) Sanyo 9G0624P4H001 — 42,7 CFM, 224 Pa; (2) Delta AFB0624EH-SP50; (3) ebm-papst 624/2H3P — chờ 133 tuần | 60 × 60 × 25 | (1) DK 1.032 | **(1) Sanyo 9G0624P4H001** |
| Lọc + chắn quạt | 120, 80, 60 mm, bông thay được | Qualtek 09450-F/45, 09325-F/45, 09250-F/45 | 120: 122 × 122 × 11; tâm lỗ 104,8 / 71,4 / 50 | DK | **Qualtek** (một họ cho cả ba cỡ) |
| Nguồn phụ 24 V 480 W | 85–264 VAC, có tiếp điểm DC-OK | (1) Mean Well SDR-480-24 — 94 %; (2) TDK-Lambda DRF480-24-1; (3) Mean Well WDR-480-24 — vào 180–550 VAC | (1), (3) 85,5 × 125,2 × 128,5; (2) 82 × 123 × 115 | (1) DK 196; (2) DK 20 | **(1) SDR-480-24**; nếu sau này cấp từ 400 V thì (3) cùng kích thước. Tiếp điểm DC-OK phải xác nhận trong datasheet |
| Vật liệu dẫn nhiệt mô-đun | Đế 107 × 47 | (1) Bản mô-đun có lớp đổi pha bôi sẵn của hãng (mã có hậu tố /3/); (2) Bergquist Hi-Flow 300P; (3) Panasonic Soft-PGS | Tấm cắt | RS | **(1) đặt mô-đun bản bôi sẵn**: hãng đảm bảo độ dày; mã đặt hàng có trong datasheet mô-đun |
| NTC tản nhiệt (3 cái) | 10 kΩ, đầu cốt, cách điện | (1) Vishay NTCALUG01T — chịu tới 2,7 kV; (2) Vishay NTCALUG01A103F161L — 600 V | Lỗ cốt 3,7 mm | (2) DK 308 | **(1) NTCALUG01T** — xem A6; mã cụ thể chưa có |
| Ray / khay rack 150 kg | Tủ sâu 800–1000 | (1) Rittal DK 5501.480; (2) EFB 691653TS.80; (3) Schroff 23130-310 + khay | — | RS, hãng | **Chọn theo tủ rack thực tế của trạm**; chưa đề xuất mã |
| Gioăng kênh gió | 10 × 3, ≥ 100 °C | (1) Polymax silicone xốp — tới 200 °C; (2) Essentra EPDM — 101 °C | 10 × 3 | Có | **(1) silicone xốp** |
| Sơn phủ bo | UL 746E | HumiSeal 1B73; Dow DOWSIL 1-2577; MG 419E | — | Đại lý | **HumiSeal 1B73** (acrylic, dễ sửa bo) |
| Ray DIN | 35 × 7,5 | Phoenix NS 35/7,5 PERF (0801733) | — | DK | Như liệt kê |

## C. Linh kiện đặt riêng (không chọn mã)

Cuộn cảm 300 µH và tản nhiệt: bản yêu cầu kỹ thuật ở `23-yeu-cau-linh-kien-dat-rieng.md`.

## D. Datasheet sẽ tải ở bước 2 (từ trang chính hãng, sau khi anh duyệt mã)

Vishay (PR03, BYG23T, VY2, TNPV, NTCALUG), Bourns (WS2M, CRS2512), Yageo (SR2512, SQP), TDK (A81-A600X), Littelfuse (SMBJ, SMCJ, 218, SPXV), Arcol/Ohmite (HS), Eaton (CHPV15L85), Wago (281-611), Schurter (OGN, 4304), Würth (REDCUBE, WR-BHD, WR-MPC3, WR-PHD, trụ nhựa), Phoenix (MKDS 5 HV, GMKDS, 3062766), Harting (Han S 200), Lapp (SKINTOP), TI (OPA2320, REF3425, REF2033, SN74LV21A, LVC1G74, LVC1G17, LVC08A, TPS70933, TCAN334G), Microchip (MCP6567), ST (LD39100), Nexperia (BUK98180), Toshiba (SSM3K341R), Lite-On (LTV-817S), Diodes (B560C), Panasonic (EEU-FR), Recom (R-78K), Abracon (ABM3B), Sanyo Denki (9GV1224, 9GA0824, 9G0624), Qualtek, Mean Well (SDR-480-24).

Đã có một file do công cụ đọc web tự lưu trong lúc tra: datasheet Würth 61201425821, nằm ở thư mục tạm của phiên, chưa chuyển vào `tai-lieu-hang/`.

## E. Giới hạn

- Chưa có kỹ sư điện tử công suất và kỹ sư cơ khí duyệt.
- Mọi thông số trong bảng B là từ tra web; kích thước footprint chưa đủ để sửa bo cho tới khi đọc datasheet.
- Giá chưa thu thập có hệ thống; giá, hợp đồng, thanh toán do anh Hoài quyết.

## F. Quyết định

**13/12/2026 — anh Hoài duyệt theo đề xuất** ("Duyệt theo đề xuất"): mọi dòng in đậm ở mục B và 10 điểm sửa ở mục A. Mã nào đối chiếu datasheet không khớp sẽ được báo lại trước khi đổi.

## G. Bước 2 — kết quả đối chiếu datasheet và các chỗ phải đổi so với đề xuất (13/12/2026)

Đã tải 26 datasheet chính hãng vào `tai-lieu-hang/` (danh mục `DANH-MUC.csv`: URL, kích thước, SHA-256). Số liệu rút ra ghi ở `tai-lieu-hang/so-lieu-footprint.md`. Mười trang hãng chặn tải tự động (Würth, Phoenix, Nexperia, Toshiba, Lite-On, Littelfuse, Schurter, Eaton, TDK, Panasonic): số liệu của các mã này đọc trên trang hãng, kỹ sư cần mở lại bản vẽ.

Các chỗ **khác với đề xuất đã duyệt**, do datasheet hoặc do luật cách điện của bo:

| Mục | Đề xuất ở B | Thực hiện | Lý do |
|---|---|---|---|
| Điện trở cân bằng | Vishay PR03 | **Vishay PR02** (2 W, 500 V, thân 10 mm) | PR03 thân 16,7 mm cần bước chân 22,5: các điện trở kề nhau trên dải mép sau P1 chồng nhau. Mỗi điện trở chỉ tỏa 0,32 W ở 220 V |
| Điện trở chia áp | TNPV1206 402 kΩ | **giữ thân 2512**, mã TNPW2512 402 kΩ chưa đối chiếu | 5 thân 1206 chỉ cho khoảng 9 mm đường rò; chuỗi cần 12,5 mm cho 1100 V |
| Đầu dây 400 VAC (P2) | Phoenix GMKDS 3/3-7,62 | **MKDS 5 HV/3-9,52** | bước 7,62 chỉ còn khe 5 mm giữa hai pad, thiếu so với luật 6,3 mm của bo |
| Giắc cáp dẹt 2×6 | WR-BHD 12 cực | **14 cực** (thêm 1 đôi +24 V / GND) | Würth không có bản 12 cực |
| Nguồn 24 → 5 V | Recom R-78K5.0-2.0 | **giữ Recom RPMB5.0-3.0** | mã này đã duyệt và đối chiếu từ trước (3 A, footprint có sẵn); dòng trong bảng B là sót |
| NTC tản nhiệt | NTCALUG01T, lỗ M3 | **giữ NTCALUG91A103GL** đã duyệt trước; lỗ M4 giữ nguyên | như trên; điểm A6 không áp dụng |
| Op-amp | OPA2320 (đôi) | **OPA320 (đơn, SOT-23-5)** | schematic dùng 10 op-amp đơn |
| Cọc M6 | cọc bắt bu-lông | **REDCUBE ép 16 chân** | đúng mã đề xuất; cần nhà lắp ráp có máy ép |

Phát hiện thêm khi đọc datasheet chốt SN74LVC1G74: khi cả hai chân đặt và xóa cùng ở mức thấp thì cả hai ngõ ra lên mức cao, tức là nếu firmware xóa lỗi trong lúc lỗi còn tồn tại thì tín hiệu cho phép phát xung sẽ bật. Đã sửa schematic: tín hiệu cho phép phát xung phải qua thêm một cổng AND với tín hiệu "không còn lỗi".

Đã sửa schematic theo mục A: A2 (thêm SN74AHCT541 cấp 5 V đệm 6 kênh cuộn hút và kênh quạt, ngõ vào có điện trở kéo xuống), A3 (REF2033 cấp từ 5 V), A4 (402 kΩ), A5 (giắc cao áp bước 9,52). A1, A7, A8, A9, A10 là việc cơ khí/BOM. A6 không áp dụng.
