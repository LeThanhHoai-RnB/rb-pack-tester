# 03 — Hồ sơ chọn mã linh kiện chính tầng DC→DC

Bản trình duyệt 13/12/2026, phiên `dcdc-phan-cung`.

> **Quyết định 13/12/2026 — anh Hoài: "Duyệt theo đề xuất".** Cả 7 câu ở mục 1 theo cột Đề xuất: (1) Infineon FF450R12ME7_B11; (2) TE ECK250B, mỗi cực một cái; (3) ECK100B kho cho KB và nạp mềm; (4) Mersen D100QS250-4; (5) TDK B32778G8107; (6) LEM IN 200-S; (7) được tải datasheet chính hãng của các mã này.
>
> Sau quyết định: đã tải 4 datasheet (Infineon, Mersen, TDK, LEM) vào `tai-lieu-hang/` trên máy, **không đưa PDF lên repo** (bản quyền của hãng; `.gitignore` trong thư mục này chặn, chỉ giữ `DANH-MUC.csv` có URL và SHA-256). Datasheet TE ECK250B tải không được (lỗi 403).
>
> **Phát sinh sau khi đọc datasheet mô-đun:** nguồn cổng MGJ1 1 W đã duyệt ở AC→DC không đủ cho FF450 ở 16 kHz (cần khoảng 2,1 W mỗi van). Câu hỏi mới ở `TOM-TAT.md` và `04-schematic-layout-bom.md` mục 5.

**Độ tin của số liệu.** Số trong mục 2 do tác tử tra cứu đọc ngày 13/12/2026. Phần lớn đọc trong chính datasheet của hãng qua công cụ đọc web; một số cột bị xáo khi trích văn bản và được ghi "cần đối chiếu". Giá và tồn kho là của Digi-Key lúc tra, có thể đã đổi. **Chưa tải datasheet nào vào repo** (cần anh cho phép), chưa liên hệ nhà cung cấp nào. Giá, hợp đồng, thanh toán do anh quyết.

Không nằm trong bảng vì dùng lại mã đã duyệt ở AC→DC: driver UCC21750, nguồn cổng MGJ1, Hall LEM LA 205-S (cho vòng dòng), STM32G474 và bo điều khiển C, khuếch đại cách ly AMC1411, cọc REDCUBE, quạt, NTC.

## 1. Bảng xin quyết định

| # | Linh kiện (mỗi kênh) | Phương án | Đề xuất |
|---|---|---|---|
| 1 | Mô-đun bán dẫn (2 cái) | **A** IGBT Infineon FF450R12ME7_B11 · **B** SiC Infineon FF2MR12KM1H (62 mm) · **C** SiC Wolfspeed CAB450M12XM3 · **D** 4 mô-đun Vincotech NPC đã duyệt, mỗi nửa 2 nhánh xen kẽ | **A** |
| 2 | Contactor phía pack (2 cực) | **A** TE ECK250B, 1 cái mỗi cực · **B** 2 × ECK100B (kho) song song mỗi cực · **C** TE ECK150B, 1 cái mỗi cực | **A** |
| 3 | Contactor phía bus + nạp mềm (nếu anh chọn O-11 phương án B của phiên hệ thống) | **A** ECK100B (kho): 1 chính + 1 nạp mềm · **B** không có contactor phía bus, chỉ cầu chì | **A** |
| 4 | Cầu chì pack (2 cái) | **A** Mersen D100QS250-4 (250 A) · **B** Mersen D100QS200-4 (200 A) · **C** loại EV 1000 V của Eaton/Littelfuse (chưa đọc được datasheet) | **A**, kèm điều kiện ở mục 2.3 |
| 5 | Tụ film (10 cái: 6 vào + 4 ra) | **A** TDK B32778G8107 (100 µF, 800 V) · **B** Vishay MKP1848C 100 µF 1000 V · **C** TDK B32778G5137 (130 µF, 575 V) | **A** |
| 6 | Cảm biến đo dòng pack (1 cái, cho số đo báo về trạm) | **A** LEM IN 200-S · **B** LEM LF 210-S · **C** không lắp, dùng luôn hai Hall LA 205-S | **A nếu giữ mục tiêu ±0,2 %** (O-05 chưa chốt); B nếu chấp nhận khoảng ±0,3 % |
| 7 | Cho phép tải datasheet chính hãng của các mã được chọn vào `1-phan-cung/tai-lieu-hang/` | Có · Không | **Có** — cần bản vẽ chân và kích thước để vẽ footprint thật |

Cuộn cảm 230 µH / 150 A là linh kiện đặt riêng, không chọn mã; bản yêu cầu kỹ thuật viết ở bước 4.

## 2. Số liệu và lý do

### 2.1 Mô-đun bán dẫn

Mỗi nửa bus cần một nửa cầu 1200 V, dẫn 150 A liên tục, đỉnh 166 A, cắt cứng 200 A.

| | A: FF450R12ME7_B11 | B: FF2MR12KM1H | C: CAB450M12XM3 | D: 4 × Vincotech 30-FT12NIA200H7 |
|---|---|---|---|---|
| Loại | IGBT7, EconoDUAL 3 | SiC, 62 mm | SiC, XM3 | IGBT NPC (đã duyệt cho AC→DC) |
| Định mức | 1200 V, 450 A ở vỏ 90 °C | 1200 V, 290 A ở vỏ 115 °C | 1200 V, 450 A | 1200 V, 200 A |
| Dẫn | Vce(sat) 1,65 V ở 450 A, 125 °C | 2,36 mΩ ở cổng 15 V, 25 °C; 3,17 mΩ ở 125 °C (cổng 18 V) | 2,6 mΩ ở 25 °C; 4,7 mΩ ở 175 °C | Vce(sat) 1,78 V ở 200 A; hai linh kiện nối tiếp luôn dẫn |
| Đóng cắt (600 V, dòng danh định, 125 °C) | Eon 43 + Eoff 57 + Erec 27,5 mJ | Eon 16,8 + Eoff 8 mJ ở 420 A | Eon 24 + Eoff 8,1 mJ | Eon 7,3 + Eoff 8,2 mJ ở 200 A |
| Tổn hao ước ở 333 V / 150 A, 16 kHz (cả kênh) | **1,33 kW** | **0,38 kW** | 0,45 kW | ~1,1 kW |
| Hiệu suất bán dẫn ở điểm đó | 97,3 % | 99,2 % | 99,1 % | 97,8 % |
| Điện áp cổng | ±15 V | bật 15–18 V, tắt −5…0 V | tĩnh −4 / +15 V | ±15 V |
| Dùng nguồn cổng MGJ1 (+15 / −5 V) đã duyệt | Được | Được (điện trở dẫn cao hơn ~20 % so với 18 V) | **Không**: −5 V vượt giới hạn tĩnh −4 V | Được |
| Chịu ngắn mạch | 8 µs ở 150 °C | Datasheet không nêu | Datasheet không nêu | Chưa đọc |
| Nhiệt trở mối nối–vỏ | 0,0875 K/W (IGBT), 0,164 (diode) | 0,113 K/W | 0,094 K/W | 0,35 K/W tới tản nhiệt |
| Vỏ, lắp | 152 × 62,5 × 17 mm, đế đồng, cực lực vít M6, chân điều khiển ép (PressFIT) | 62 mm, đế đồng, vít M6; kích thước chưa đọc | 80 × 53 × 19 mm, vít M5 | 107,2 × 47 mm, toàn bộ chân hàn |
| Số driver / kênh PWM mỗi kênh | 4 | 4 | 4 | 16 |
| Giá và tồn (Digi-Key lúc tra) | 141,83 USD; 21 cái; chờ 24 tuần nếu hết | Không hiện giá và tồn | 962,50 USD; 161 cái | Đã có trong BOM AC→DC |
| Trạng thái datasheet | Rev 1.30 | Bản "Preliminary" 2023, cần tìm bản mới | Rev 3, 2024 | Đã có ở AC→DC |

Đề xuất **A** vì: rẻ nhất, có hàng, chịu ngắn mạch 8 µs nên mạch DESAT đã thiết kế cho AC→DC dùng lại được, lái bằng đúng driver và nguồn cổng đã duyệt, cực lực bắt vít nên bo lực không phải dẫn 150 A qua chân hàn.

Cái giá của A: tổn hao bán dẫn 1,33 kW ở điểm xấu nhất, nên **hiệu suất cả kênh ở 333 V / 150 A khoảng 96,7 %**, không đạt mục tiêu 98 % mà phiên hệ thống đề xuất (từ 500 V trở lên thì đạt). Tản nhiệt phải cùng cỡ với AC→DC.

B cho tổn hao bằng một phần ba và đạt 98 % ở mọi điểm, nhưng chưa có giá, chưa có tồn, datasheet là bản sơ bộ, và không công bố khả năng chịu ngắn mạch nên mạch bảo vệ phải nhanh hơn nhiều. Nếu anh ưu tiên hiệu suất, tôi đề nghị chọn A cho mẫu đầu và để B làm bước nâng cấp: cả hai là nửa cầu cực vít, khác kích thước vỏ nên bo lực phải vẽ lại.

D dùng lại trọn mô-đun và bo driver đã duyệt nhưng cần 4 mô-đun, 16 driver, 4 cuộn cảm; tôi không đề xuất ở 150 A.

Chưa đọc được: FF300R12KT4, Semikron, Fuji, onsemi; mã SiC mới FF3MR12KM1H (thấy trên Digi-Key 233,96 USD, 1 cái).

### 2.2 Contactor

Số datasheet TE (tải trở):

| | ECK100B (kho) | ECK150B | ECK250B | ECP150B |
|---|---|---|---|---|
| Mang liên tục | **150 A ở 40 °C; 100 A ở 85 °C** | 200 A ở 85 °C | 250–300 A ở 85 °C (bảng và đồ thị ghi khác nhau, cần đối chiếu) | 350 A ở 85 °C |
| Điện áp | 1000 V | 1000 V | 1000 V | 1500 V |
| Đóng cắt | 100 A / 1000 V: 1000 lần; 150 A / 1000 V: 100 lần; 300 A / 500 V: 5 lần | 150 A / 1000 V: 1000 lần | 200 A / 1000 V: 1000 lần; 300 A / 1000 V chỉ cắt: 100 lần | 350 A / 1000 V chỉ cắt: 800 lần |
| Chịu / cắt sự cố | Chịu 1500 A trong 30 ms | Cắt tối đa 1500 A | Đường cong tới 2500 A / 50 ms | 1000 V / 2000 A: 1 lần |
| Hai chiều | Có | Có | Có | Có |
| Nhả | ≤ 10 ms | ≤ 10 ms | ≤ 10 ms | ≤ 20 ms |
| Cuộn hút 24 V | 6 W, không tiết kiệm điện | Khởi động 27,7 W (3,6 A), giữ 1,7 W | Như ECK150B | Khởi động 50 W, giữ 5 W |
| Khối lượng | 0,18 kg | ~0,4 kg | ~0,4 kg | ~1,3 kg |
| Giá và tồn (Digi-Key) | 58,14 USD; 531 cái | 186,09 USD; 31 cái | 225,87 USD; 22 cái | 383,13 USD; 24 cái |

- Tủ 45 °C, trong vỏ có thể 55–60 °C: một ECK100B mỗi cực không đủ cho 150 A liên tục.
- **B (2 × ECK100B song song)** dùng được hàng trong kho, nhưng datasheet TE không có chữ nào về mắc song song: chia dòng phụ thuộc điện trở tiếp xúc từng cái, và khi mở thì cái nhả sau gánh cả dòng. Tôi không có căn cứ để bảo đảm.
- **A (ECK250B)** có định mức cắt 300 A / 1000 V, gần với dòng sự cố 300–410 A khi van chập (mô phỏng); là loại duy nhất trong họ 1000 V có số cho vùng này. Đắt hơn ECK150B khoảng 40 USD mỗi cái.
- Cuộn hút ECK150B/250B khởi động 3,6 A: mạch lái cuộn hút trên bo C của AC→DC (thiết kế cho 0,25 A) phải kiểm lại.
- Mọi định mức là tải trở; vòng sự cố của ta có cuộn cảm (xem `02`, mục 9.3). Kỹ sư phải duyệt.

Phía bus dòng 61 A và nhánh nạp mềm: ECK100B trong kho đủ về dòng mang.

### 2.3 Cầu chì

| | Mersen D100QS250-4 | Mersen D100QS200-4 |
|---|---|---|
| Loại | aR, 1000 V DC, cắt 100 kA | như bên trái |
| Điều kiện của định mức DC | hằng số thời gian mạch ≤ 1 ms | như bên trái |
| Dòng cắt nhỏ nhất | 2430 A | 1510 A |
| Tổn hao | 23 W ở 0,8 dòng định mức; 42 W ở dòng định mức | 22 W; 41 W |
| Kích thước | Dài 129 mm, lỗ bắt cách 106 mm, 0,3 kg | Dài 111 mm, lỗ cách 93,6 mm, 0,19 kg |
| Giá và tồn | 338,66 USD (mua 5); không giữ tồn; chờ 35 tuần | 288,07 USD; tồn không hiển thị |

- 150 A liên tục trên cầu chì 200 A là 75 % tải, chưa kể giảm tải theo nhiệt độ; vì vậy đề xuất 250 A. Đổi lại dòng cắt nhỏ nhất lên 2430 A.
- **Điều kiện đi kèm:** cầu chì chỉ bảo vệ ngắn mạch lớn do pack đổ ra (4–16 kA giả định). Vùng 200 A–2,4 kA phải do mạch điện tử và contactor xử lý. Nếu anh hoặc kỹ sư không chấp nhận khoảng trống này thì phải tìm loại cầu chì dải rộng (gR/gPV) 1000 V DC — chưa tra được.
- Thời gian chờ 35 tuần và giá cao: nên tìm thêm nguồn. Loại EV của Eaton và Littelfuse tôi chưa đọc được datasheet (trang chặn).
- Cầu chì bus 100 A cùng họ: chưa tra mã cụ thể.

### 2.4 Tụ film

| | A: TDK B32778G8107 | B: Vishay MKP1848C71010JY5 | C: TDK B32778G5137 |
|---|---|---|---|
| Điện dung | 100 µF | 100 µF | 130 µF |
| Điện áp | 800 V ở 70 °C; 700 V ở 85 °C | 1000 V ở 85 °C | 575 V ở 70 °C; **500 V ở 85 °C** |
| Dòng gợn | 34,5 A (70 °C, 10 kHz) | 25 A (85 °C, 10 kHz) | 36,5 A |
| Điện trở nối tiếp | 3,2 mΩ (đã đối chiếu datasheet 06/2026; bản trước ghi ~5,1 là sai) | 3,5 mΩ | 2,8 mΩ |
| Kích thước, chân | 60 × 45 × 57,5 mm, 4 chân, bước 52,5 mm | 65,5 × 65 × 57,5 mm, 6 chân | 60 × 45 × 57,5 mm, 4 chân |
| Quá áp ngắn hạn | 1,5 × định mức trong 30 ms, 1000 lần | chưa đọc | như A |
| Tuổi thọ | 100.000 h ở định mức, 70 °C | > 100.000 h ở định mức, 70 °C | như A |
| Tồn Digi-Key | Không có (có 2 mã thay thế) | chưa đọc | chưa đọc |

Đề xuất **A**: 3 tụ mỗi nửa chịu 74 A rms ở 72 % định mức; 700 V ở 85 °C dư so với 488 V; chịu được mức 710–870 V thoáng qua khi van chập nhờ khoản quá áp ngắn hạn. C không được chọn vì ở 85 °C chỉ còn 500 V, cách ngưỡng quá áp 488 V có 12 V. B dư điện áp nhưng dòng gợn thấp hơn nên cần 4 tụ mỗi nửa và to hơn. Tồn kho của A phải kiểm ở nhà phân phối khác.

### 2.5 Cảm biến đo dòng pack

| | A: LEM IN 200-S | B: LEM LF 210-S | LEM LA 205-S (đã có, để so) | LEM IT 200-S |
|---|---|---|---|---|
| Nguyên lý | Fluxgate vòng kín | Hall vòng kín | Hall vòng kín | Fluxgate |
| Sai số | Tuyến tính và offset cỡ ppm (cần đối chiếu) | ±0,2 % của 200 A = ±0,4 A; offset từ ±0,2 A sau quá tải | ±0,8 %; offset ±0,3 A | cỡ ppm |
| Nhiệt độ làm việc | −40…85 °C | −40…85 °C | −10…85 °C | **10…50 °C** — loại |
| Nguồn | ±15 V, tới 0,32 A | ±15 V, 35 mA + dòng đo | ±15 V | ±15 V |
| Giá | chưa đọc | 87,18 USD | — | chưa đọc |

Phương án shunt + bộ biến đổi cách ly (Isabellenhütte BAS + TI AMC1306M05) cũng đã tra: dung sai shunt 5 %, trôi ±50 ppm/K cộng trôi của IC ±40 ppm/K, tức cần hiệu chuẩn từng kênh và bù nhiệt mới đạt ±0,2 %. Không đề xuất.

## 3. Sau khi anh chọn

1. Tải datasheet chính hãng của các mã được chọn (nếu anh cho phép ở câu 7), đối chiếu lại từng số "cần đối chiếu".
2. Chạy lại mô phỏng vòng kín với tụ ra 200 µF và thông số mô-đun thật.
3. Vẽ schematic theo bo, ERC; layout, DRC; BOM có cột trạng thái chọn mã.
