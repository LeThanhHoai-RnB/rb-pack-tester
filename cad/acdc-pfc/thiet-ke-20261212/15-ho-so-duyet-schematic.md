# Hồ sơ duyệt schematic — mô-đun AC→DC 50 kW (bước 2)

Ngày 13/12/2026. Người duyệt: anh Hoài. Mỗi mục dưới đây là một điểm cần quyết, có phương án, ưu nhược và đề xuất. Sau khi anh chọn, tôi tự làm lại footprint và đi dây theo linh kiện thật (bước 3).

**Giới hạn của hồ sơ này**

- Đây là đề xuất để kỹ sư điện tử công suất xem lại, chưa phải quyết định mua. Chưa có phép đo nào trên phần cứng.
- Mã ghi "đã đối chiếu" nghĩa là thông số được đọc từ datasheet của hãng (đường dẫn nằm trong `BOM-TONG.csv`). Mã ghi "chưa đối chiếu" là chưa mở được datasheet, chưa được coi là đã chọn.
- Giá và tồn kho chưa tra.
- Bảng khe cách điện của tiêu chuẩn IEC 60664-1 chưa đọc được bản gốc; các con số theo tiêu chuẩn trong mục 2 là theo trí nhớ, phải đối chiếu lại.

**Hiện trạng schematic:** 569 linh kiện, 367 mạng, kiểm tra luật điện 0 lỗi, 108 mạng đi giữa các bo, 0 lỗi giao tiếp. BOM tổng `BOM-TONG.csv` có 242 dòng, trong đó 57 dòng đã có mã ứng viên (27 dòng đối chiếu đủ với datasheet, 30 dòng đối chiếu một phần), 1 dòng chưa tìm được mã phù hợp; phần còn lại là điện trở, tụ nhỏ, giắc, vật tư thông dụng chưa chọn mã.

---

## Bảng chọn nhanh

| Mục | Điểm cần quyết | Đề xuất |
|---|---|---|
| 1 | Mô-đun IGBT | A — Vincotech 200 A, chân hàn |
| 2 | Driver cổng và khe cách điện 1100 V | A — driver đủ bảo vệ, vỏ 8 mm, phay rãnh và phủ bo |
| 3 | Nguồn cách ly cho driver | A — Murata MGJ6, khe 14 mm |
| 4 | Cảm biến dòng | A — LEM LA 205-S, bắt vít ngoài bo |
| 5 | Đo điện áp cách ly | A — TI AMC1411 |
| 6 | Tụ bus DC | A — giữ tụ hóa 24 con, mã TDK |
| 7 | Tụ lọc AC 20 µF | A — một tụ 350 VAC mỗi pha |
| 8 | Quạt và nguồn phụ 24 V | B — quạt cỡ 2 A, nguồn tăng lên 480 W |
| 9 | Giữ nguồn khi lưới sụt | A — thêm mô-đun đệm 24 V |
| 10 | Cuộn cảm 300 µH và cuộn chặn nhiễu | A — đặt riêng, gửi yêu cầu báo giá |
| 11 | Contactor, cầu chì, rơ-le cao áp | Có 5 điểm phải quyết, xem mục 11 |
| 12 | Quy cách PCB | A — đồng 70 µm cho bo công suất, vật liệu chống rò cao |
| 13 | Các lỗi và điểm hở còn lại | sửa hết trong bước 3 |

---

## 1. Mô-đun IGBT ba mức (3 cái, mỗi pha một cái)

| | A (đề xuất) | B | C |
|---|---|---|---|
| Mã | Vincotech 30-FT12NIA200H7-LG00F18 | Infineon F3L225R12W3H3_B11 | Vincotech 30-FT12NIA150SH-LG09F08 |
| Dòng định mức | 200 A (149 A khi đế 80 °C) | 225 A (175 A khi tản nhiệt 65 °C) | 150 A (137 A khi đế 80 °C) |
| Tổn hao đóng cắt ở 600 V, 125 °C | 7,3 + 8,2 mJ (tại 200 A) | 20,7 + 15,9 mJ (tại 225 A) | 8,6 + 9,6 mJ (tại 150 A) |
| Đế | Đồng | Không có đế | Chưa đọc được |
| Chân | Hàn | Ép (cần máy ép) | Hàn |
| Kích thước | 107 × 47 × 13 mm | 110 × 62 × 12 mm | 107 × 47 × 13 mm |

- **Đề xuất A:** tổn hao thấp nhất, có đế đồng hợp với tản nhiệt gió, chân hàn nên xưởng lắp ráp thông thường làm được.
- **Nhược của A:** toàn bộ dòng 85–95 A đi qua chân hàn và đồng trên bo, không có cọc bắt vít. Kích thước khác hình giữ chỗ hiện tại (122 × 62 mm) nên bo công suất phải vẽ lại vùng mô-đun.
- **Chưa kiểm:** giới hạn ngắn mạch của mô-đun so với ngưỡng cắt 190 A; cỡ vít bắt tản nhiệt.

## 2. Driver cổng và khe cách điện cho mạng nổi 1100 V

Không tìm được IC nào vừa có khe cách điện từ 14 mm, vừa có bảo vệ quá dòng (DESAT), vừa đủ dòng 4 A. Phải chọn một trong ba hướng.

| | A (đề xuất) | B | C |
|---|---|---|---|
| Cách làm | Driver đủ chức năng, vỏ khe 8 mm; phay rãnh dưới IC, phủ lớp bảo vệ bo | Driver khe 15 mm, tự làm mạch bảo vệ rời | Hai hàng rào: thêm một tầng cách ly rộng phía trước driver 8 mm |
| Mã | TI UCC21750 (dự phòng: Infineon 1ED3491MC12M) | Broadcom ACNT-H343 | UCC21750 + bộ cách ly số vỏ rộng (chưa chọn mã) |
| Bảo vệ quá dòng, tắt mềm, kẹp Miller | Có sẵn trong IC | Tự thiết kế, thêm một đường báo lỗi cách ly riêng | Có sẵn |
| Điện áp làm việc ghi trong datasheet | 2121 V DC, cách điện tăng cường | 2262 V đỉnh | như A |
| Khe trên vỏ | 8 mm | 15 mm | 8 mm + hàng rào thứ hai |
| Công sửa bo driver | Ít | Nhiều, phải kiểm chứng mạch bảo vệ | Trung bình, thêm nguồn và linh kiện |

- **Đề xuất A:** với lần cấp điện đầu tiên, bảo vệ quá dòng tích hợp đã được hãng kiểm chứng quan trọng hơn. Hãng ghi rõ IC chịu 2121 V DC làm việc ở mức tăng cường.
- **Rủi ro của A:** khe 8 mm trên bề mặt vỏ có thể không đủ theo tiêu chuẩn ở môi trường bụi thông thường (theo trí nhớ cần khoảng 12,5 mm). Cách bù là phủ bo để hạ cấp ô nhiễm; cách này cần kỹ sư đối chiếu tiêu chuẩn và xác nhận.
- **Nếu kỹ sư không chấp nhận phủ bo:** chuyển sang C, không cần đổi mô-đun hay bo công suất.

## 3. Nguồn cách ly cấp cho driver (12 cái)

| | A (đề xuất) | B |
|---|---|---|
| Mã | Murata MGJ6D121510WMC | RECOM R12P21509D |
| Ra | +15 / −10 V, 6 W | +15 / −9 V, 2 W |
| Khe | 14 mm | 7 mm, cách điện cơ bản |
| Tụ ghép | 13 pF | 3 pF |

- **Đề xuất A:** là mã duy nhất tìm được có khe 14 mm.
- **Ba điều phải hỏi hãng trước khi đặt:** chứng nhận tăng cường chỉ ghi tới 690 V hiệu dụng, chưa phủ 1100 V DC; một nhà phân phối ghi dòng này sắp ngừng sản xuất; kích thước chưa đọc được.
- Điện áp âm là −10 V thay vì −8 V như thiết kế; mô-đun IGBT chịu được, không cần sửa mạch.

## 4. Cảm biến dòng (4 cái: 3 pha và 1 đường DC)

| | A (đề xuất) | B |
|---|---|---|
| Mã | LEM LA 205-S | LEM LF 210-S hoặc LA 150-P |
| Cách điện tăng cường ghi trong datasheet | 1250 V | 600 V |
| Lắp | Bắt vít, có giắc, thanh dẫn xuyên qua lỗ | LF 210-S bắt vít; LA 150-P hàn lên bo |
| Sai số | ±0,8 % | ±0,2 % đến ±0,5 % |

- **Đề xuất A:** là mã duy nhất đọc được có cách điện tăng cường trên 1100 V.
- **Hệ quả:** cảm biến rời khỏi bo công suất, bắt lên khung; thanh cái hoặc cáp pha đi xuyên qua lỗ 22,7 × 17,4 mm. Bo công suất bỏ được 4 vị trí cảm biến, thêm 4 giắc nhỏ. Phải sửa bản vẽ cơ khí và sơ đồ đấu nối.
- Nhiệt độ làm việc thấp nhất của mã này là −10 °C.

## 5. Đo điện áp cách ly (7 kênh)

| | A (đề xuất) | B |
|---|---|---|
| Mã | TI AMC1411 | Broadcom ACNT-H79B |
| Khe | 15,7 mm | 15 mm |
| Hệ số | 1, đầu vào 0–2 V | 8,2, đầu vào ±0,2 V |
| Chống nhiễu xung chung | 100 kV/µs | 15 kV/µs |

- **Đề xuất A:** khớp với giả định hệ số 1 mà firmware đang dùng, chống nhiễu tốt hơn nhiều.
- **Nguồn phía cao áp:** mã duy nhất đọc được ở mức tăng cường là RECOM RHV2-0505S/R20, kích thước 45 × 15 × 17 mm, lớn hơn nhiều so với chỗ đã dành, và phải thêm ổn áp 5 V phía sau. Bo đo áp vì vậy sẽ to ra.

## 6. Tụ bus DC

| | A (đề xuất) | B |
|---|---|---|
| Loại | Tụ hóa 1000 µF 400 V, 24 con như thiết kế | Tụ màng 320 µF 700 V |
| Mã | TDK B43544E9108M0 | Vishay MKP1848732704Y5 |
| Dòng gợn mỗi con | 10,6 A ở 60 °C (cần khoảng 8 A) | 54 A |
| Tuổi thọ | Trên 3000 giờ ở 105 °C; ở nhiệt độ thật chưa tính | Trên 100 000 giờ ở 70 °C |
| Kích thước | Ø35 × 70 mm | 130 × 65 × 57,5 mm |

- **Đề xuất A cho mẫu thử:** không đổi sơ đồ và bố trí bo công suất. Cùng thể tích, tụ màng chỉ cho khoảng một phần tư điện dung nên phải tính lại vòng điều khiển.
- **Chưa làm:** tính tuổi thọ tụ hóa ở tải thật (cần công cụ của hãng).

## 7. Tụ lọc AC 20 µF (3 cái)

| | A (đề xuất) | B |
|---|---|---|
| Cách làm | Một tụ 20 µF 350 VAC mỗi pha | Ba tụ 7 µF 480 VAC song song mỗi pha |
| Mã | Vishay MKP1847H62035 | Vishay MKP1847H57048 |
| Chỗ trên bo lọc | 1 vị trí mỗi pha | 3 vị trí mỗi pha |

- **Đề xuất A:** ba tụ đấu hình sao nên mỗi tụ chỉ chịu điện áp pha 231 V (277 V ở lưới 480 V), dưới mức 350 V.
- **Cần kỹ sư xác nhận** biên độ điện áp khi có gợn đóng cắt và khi lưới quá áp. Nếu không chắc thì chọn B, đổi lại bo lọc to hơn.

## 8. Quạt và nguồn phụ 24 V

| | A | B (đề xuất) | C |
|---|---|---|---|
| Quạt 120 mm | ebm-papst 4114 N/2H8P, 5 A mỗi cái | Loại khoảng 2 A mỗi cái (Delta PFB1224UHE bản PWM — chưa đối chiếu) | Như B |
| Lưu lượng | Gấp gần đôi mức cần | Đủ theo số liệu chưa đối chiếu | Như B |
| Nguồn 24 V | Phải 600 W trở lên | 480 W | Giữ 240 W, cho quạt chạy tối đa 80 % |

- **Đề xuất B:** bốn quạt 2 A cộng hai quạt nhỏ và mạch điều khiển cần khoảng 10,6 A, vượt nguồn 240 W (10 A). Tăng nguồn lên 480 W là cách đơn giản và có dư.
- **Việc phải làm trước khi chốt mã quạt:** đọc datasheet bản PWM của Delta, hoặc chọn bản tốc độ thấp hơn của ebm-papst.
- **Firmware phải sửa theo quạt:** quạt ebm-papst nhận tần số điều khiển 1–20 kHz và phát 3 xung mỗi vòng; firmware đang phát 25 kHz và tính 2 xung mỗi vòng.
- Mã nguồn 240 W đã đối chiếu: PULS CP10.241, Mean Well NDR-240-24. Mã 480 W chưa tra.

## 9. Giữ nguồn điều khiển khi lưới sụt

| | A (đề xuất) | B |
|---|---|---|
| Cách làm | Thêm mô-đun đệm 24 V trên ray | Nguồn phụ lấy điện từ bus DC |
| Mã | PULS UF20.241 (ít nhất 430 ms ở 10 A) | Chưa thiết kế |
| Công | Thêm một khối trên ray và dây | Thiết kế mạch mới, cách điện 1100 V |

- **Đề xuất A.** Các bộ nguồn đã đọc chỉ giữ được 20–37 ms, không đủ để vượt qua sụt áp lưới.
- Chỉ đệm cho mạch điều khiển, không đệm cho quạt, để thời gian giữ dài hơn.
- Mô-đun đệm chưa có chỗ trong mô hình 3D.

## 10. Cuộn cảm 300 µH và cuộn chặn nhiễu chung

- **Cuộn cảm 300 µH / 100 A (3 cái):** không có hàng catalogue; mã gần nhất đọc được chỉ 65 µH. Phải đặt riêng. Ước lượng mỗi cuộn 10–18 kg, cạnh 150–190 mm, tổn hao 60–120 W. Mô hình 3D đang giả định 12 kg là mức lạc quan; tôi sẽ để chỗ 180 × 160 × 200 mm cho tới khi có báo giá.
- **Cuộn chặn nhiễu chung 100 A:** mã đã đối chiếu (KEMET SCF76X-0800) chỉ 80 A, không đủ cho 85–95 A. Hai hướng: đặt riêng cùng nhà làm cuộn cảm, hoặc tìm bản 110 A cùng dòng (chưa đối chiếu).
- **Đề xuất:** soạn một bản yêu cầu báo giá chung cho cả hai, gửi nhà chế tạo cuộn dây ở bước 5.

## 11. Contactor, cầu chì, điện trở công suất

Nhóm này có nhiều chỗ linh kiện thật không khớp yêu cầu đã ghi trong schematic.

**11a. Contactor chính phía AC (K1)**

| | A (đề xuất) | B | C |
|---|---|---|---|
| Mã | ABB AF116-30-11-11 | Schneider LC1D80BD | Siemens 3RT2046-1NB30 |
| Dòng AC-1 ở 60 °C | 145 A | 125 A | 110 A (thiếu so với 115 A) |
| Cuộn hút | Giữ 2,5 W, hút 210 W trong chốc lát | 22 W liên tục | Giữ 1,8 W |
| Kích thước | 90 × 150 × 126 mm | 85 × 127 × 186 mm | 70 × 140 × 152 mm |

Đề xuất A: dư dòng nhiều nhất, cuộn giữ ít điện. Dòng hút 210 W lúc đóng phải tính vào nguồn 24 V.

**11b. Contactor DC (K3, K4)**

| | A (đề xuất) | B |
|---|---|---|
| Mã | Schaltbau C310A/150 | TE ECP150B |
| Cắt được | 50 A ở 1500 V, 400 A ở 900 V; không ghi ở 1100 V | 150 A ở 1500 V |
| Tình trạng | Có trong catalogue | Trang hãng ghi hiện không có hàng |
| Cọc | M8 | M6 |

Đề xuất A vì mua được. Hệ quả: contactor không cắt được dòng đầy ở 1100 V, nên trình tự phải hạ dòng về 0 trước khi mở, và ngắn mạch do cầu chì DC cắt. Quy tắc dừng khẩn "Stop rồi mở rơ-le ngay" áp dụng cho trạm test hiện tại; với mô-đun này cần kỹ sư xem lại riêng.

**11c. Cầu chì DC 80 A, 1500 V (F4, F5)**

Mã đọc được là Mersen 15NH1XLGBAT80: dài 192 mm, đế dài 273 mm, lớn hơn nhiều so với chỗ đã dành trong vỏ. Đây là loại cho mạch ắc quy (gBat), không phải loại bảo vệ bán dẫn như schematic ghi.

- A (đề xuất): dùng mã này, bắt bu-lông thẳng lên thanh cái (bản không cần đế), sửa bố trí cơ khí.
- B: tìm tiếp loại thân vuông ngắn hơn (chưa có mã đã đối chiếu).

**11d. Cầu chì nhánh 20 A và 25 A cỡ 10×38**

Không có loại gG 20–25 A chịu 690 V ở cỡ này (loại 690 V chỉ tới 16 A).

- A (đề xuất): loại gG 500 V (Mersen FR10GG50V20 / V25). 500 V vẫn cao hơn điện áp dây 400–480 V của lưới.
- B: loại gR 690 V (Mersen FR10GR69V25). Cắt nhanh hơn nhưng dễ đứt oan khi bộ chống sét làm việc.

**11e. Cầu chì dây đo 1 A phía DC 1500 V**

Không có cỡ 10×38; loại có thật là 10×85 mm (Littelfuse SPXV001), đế dài 155 mm. Kế hoạch đưa cầu chì dây đo lên bo mạch vì vậy phải đổi.

- A (đề xuất): phía DC giữ cầu chì trên ray trong khung, đặt sát điểm lấy mẫu; chỉ phía AC (cỡ 10×38, 1 A 690 V có sẵn) đưa lên bo.
- B: làm kẹp cầu chì 10×85 trên bo công suất, bo dài thêm.

**11f. Rơ-le cao áp cho mạch nạp và mạch xả phía DC (K5, K6)**

- **K5 (thường mở, 1500 V, 10 A):** chưa tìm được mã phù hợp. Omron G9KJ chỉ mang 5 A. Hướng đề xuất: tăng điện trở nạp để dòng nạp không quá 5 A rồi dùng G9KJ, hoặc tra tiếp mã 20 A của Littelfuse (chưa mở được trang).
- **K6 (thường đóng, 1500 V, 5 A):** Sensata Gigavac G41B chịu được điện áp và dòng nhưng cuộn 26,5 V và hãng không công bố khả năng đóng cắt tải DC; phải hỏi hãng.

**11g. Điện trở công suất**

Vishay RH và Arcol HS có đủ giá trị và điện áp, nhưng datasheet không ghi năng lượng xung đơn. Yêu cầu chịu 200 J (điện trở nạp) và 1 kJ (điện trở xả) vì vậy chưa được xác nhận; phải xin đường cong xung của hãng.

**11h. Chống sét**

Mã Siemens 5SD7463-1 dùng được ở phía sơ cấp biến áp (lưới thường). Cho phía thứ cấp nổi chưa có mã đã đối chiếu; đề xuất chỉ đặt chống sét ở sơ cấp và giữ varistor trên bo lọc cho phía thứ cấp.

## 12. Quy cách PCB

| Bo | Số lớp | Dày bo | Đồng | Ghi chú |
|---|---|---|---|---|
| Công suất (P1) | 4 | 2,4 mm | 70 µm cả 4 lớp | Ở 35 µm, đường DC chỉ chịu 66 A so với 76 A cần |
| Lọc (P2) | 2 | 1,6 mm | 70 µm | Đường AC rộng 4 mm |
| Đo áp (S), driver (G, 3 bo) | 4 | 1,6 mm | 35 µm | Có rãnh phay 3 mm ở khe cách ly |
| Điều khiển (C) | 4 | 1,6 mm | 35 µm | |

Phương án vật liệu và xử lý bề mặt:

- **A (đề xuất):** FR-4 chịu nhiệt cao (Tg 170), chỉ số chống rò CTI từ 600, mạ vàng hóa học, phủ lớp bảo vệ cho bo driver và bo đo áp sau khi lắp.
- **B:** FR-4 thường (CTI 175–250), không phủ. Rẻ hơn nhưng khe cách điện 14,5 mm hiện tại sẽ không đủ; phải nới lên khoảng 25 mm và các bo to ra.

Lý do đề xuất A: giữ được kích thước bo và hợp với phương án driver ở mục 2.

## 13. Lỗi và điểm hở còn lại trong schematic

Các việc tôi sẽ sửa luôn trong bước 3, trừ khi anh muốn khác:

1. Đưa cầu chì dây đo lên thẳng bo công suất và bo lọc (đã duyệt trước đây, chưa làm).
2. Thêm hai đường giám sát nguồn 15 V và 24 V về vi điều khiển.
3. Tăng nguồn ±15 V cho cảm biến dòng từ 6 W lên 10 W: với LA 205-S, dòng tính ra đúng bằng giới hạn 200 mA.
4. Sửa ghi chú chống sét trên bo lọc: mã đĩa 20 mm chịu 6,5 kA, không phải 10 kA.
5. Dây cảm biến nhiệt chọn bản dây dài 300 mm; tản nhiệt phải nối đất vì cảm biến chỉ chịu 1500 VAC.
6. Bo điều khiển: lần đi dây lại gần nhất còn 1 vi phạm khe hở 0,17 mm (yêu cầu 0,2 mm), đang chạy lại.

Các điểm cần anh quyết riêng, không nằm trong schematic của mô-đun này:

- Bộ giám sát cách điện, tầng DC/DC, lọc ở cổng ra pack, bus DC chung cho 4 mô-đun (đề xuất đã gửi, chưa có trả lời).
- Có đưa chế độ chạy độc lập tạo lưới và cấp nguồn cho động cơ vào phạm vi hay không.

---

## Sau khi anh chọn

Những phần của thiết kế hiện tại sẽ phải làm lại theo các đề xuất trên:

- **Bo công suất:** vùng mô-đun IGBT, bỏ 4 cảm biến dòng, thêm cầu chì dây đo, đồng 70 µm.
- **Ba bo driver:** IC driver mới, nguồn cách ly mới, rãnh phay.
- **Bo đo áp:** nguồn cách ly lớn hơn, bo to ra.
- **Bo lọc:** tụ lọc mới, cầu chì dây đo.
- **Bo điều khiển:** nguồn ±15 V 10 W, hai đường giám sát nguồn, footprint thật.
- **Cơ khí:** chỗ cho 4 cảm biến dòng, nguồn 480 W, mô-đun đệm, cuộn cảm lớn hơn.

File liên quan: `BOM-TONG.csv` (BOM tổng), `bom/chon-ma.csv` (mã ứng viên và nguồn datasheet), `1-schematic/` (schematic và netlist từng bo), `3-layout/13-cach-dien-be-rong-day-so-do-chan.md`.

**13/12 — anh Hoài duyệt: "Duyệt theo đề xuất"** — toàn bộ đề xuất trong bảng chọn nhanh (mục 1–13, gồm 11a–11h) được chọn. Bước 3 (làm lại footprint và đi dây theo linh kiện thật) bắt đầu.

---

## Bổ sung 13/12 (sau trả lời của anh Hoài)

**Đã đổi theo lời anh:** contactor DC K3, K4 dùng TE ECP150BHBADA (mã TE 2071568-2, cuộn 24 V) thay Schaltbau. Datasheet ghi cắt được 150 A ở 1500 V DC (2500 lần, chỉ cắt) và 100 A ở 1500 V đóng/cắt 6000 lần, nên trình tự dừng khẩn không còn buộc hạ dòng về 0 trước khi mở. Lưu ý của hãng: số liệu là tải thuần trở; tải cảm có L/R từ 1 ms phải có mạch hấp thụ xung. Cọc M6, siết 8–10 N·m; không lắp úp cọc xuống dưới.

**Số lượng ECP150B cần:** K3, K4 = 2 cái mỗi mô-đun (8 cái cho 4 mô-đun). Nếu dùng thêm cho K5 thì 3 cái (12 cái); thêm cả K6 thì 4 cái (16 cái).

### Câu hỏi: dùng ECP150B cho K5 và K6 được không?

Nguồn: datasheet TE "ECP150B Series" bản 12/24. Dòng này chỉ có tiếp điểm chính **thường mở**; mã đặt hàng không có bản thường đóng.

**K5 — rơ-le nạp, thường mở: dùng được.**

| | A (đề xuất) — ECP150B | B — Omron G9KJ (đang trong schematic) |
|---|---|---|
| Điện áp | 1500 V DC | 1500 V DC |
| Dòng | Mang 350 A; đóng/cắt 100 A ở 1500 V | Đóng 25 A, mang 5 A, không cắt được ở cao áp |
| Ràng buộc dòng nạp 5 A | Bỏ được | Có, đang sát giới hạn |
| Cuộn | Hút 50 W trong 0,2 s, giữ 5 W | 0,5 W |
| Lắp | Bắt khung, 104 × 75,5 × 108 mm, 1,3 kg | Hàn trên bo công suất, 37 × 17 × 25 mm |

- Đề xuất A: có dư rất lớn, anh có sẵn hàng, và bo công suất bỏ được một rơ-le cao áp.
- Giá phải trả: thêm một khối 1,3 kg trong vỏ và thêm dây lực.
- Datasheet không ghi gì về tải tụ hay dòng đóng tối đa; ở đây dòng đóng bị điện trở nạp giới hạn (5 A với 220 Ω) nên nằm trong mức tải trở đã ghi.
- Không đóng K3, K4, K5 cùng lúc: mỗi cuộn hút 50 W trong 0,2 s.

**K6 — rơ-le xả: ECP150B không thay được đúng chức năng, vì cần loại thường đóng để tự xả khi mất nguồn điều khiển.**

| | A — giữ rơ-le thường đóng | B (đề xuất cho mẫu thử) — ECP150B thường mở, điều khiển chủ động | C — như B, hạ điện trở cân bằng tụ |
|---|---|---|---|
| Khi dừng bình thường hoặc dừng khẩn | Tự xả qua 1 kΩ, khoảng 5 giây | Bộ điều khiển đóng rơ-le, xả khoảng 5 giây | Như B |
| Khi mất nguồn điều khiển | Vẫn tự xả | Không xả chủ động; tụ tự xả qua điện trở cân bằng, khoảng 7 phút xuống dưới 60 V | Khoảng 2–3 phút, đổi lại tổn hao thường trực khoảng 38 W |
| Linh kiện | Sensata G41B: cuộn 26,5 V, hãng không công bố khả năng đóng cắt tải DC | Có sẵn | Có sẵn |

- Thời gian 7 phút tính từ schematic hiện tại: bus 1500 µF, điện trở cân bằng tổng 100 kΩ.
- Đề xuất B cho mẫu thử, kèm ba điều kiện: mô-đun đệm 24 V giữ nguồn điều khiển đủ lâu để xả chủ động khi lưới mất; đèn báo điện áp bus độc lập với bộ điều khiển; nhãn cảnh báo thời gian chờ 10 phút trước khi mở vỏ.
- Nhược của B về an toàn: nếu bộ điều khiển hỏng hoặc mất nguồn 24 V thì chỉ còn đường xả chậm. Yêu cầu thời gian xả theo tiêu chuẩn tôi chưa đối chiếu; cần kỹ sư xác nhận trước khi dùng cho sản phẩm.
- Cho bản sản xuất nên quay lại A với một rơ-le thường đóng đã được hãng xác nhận.

**Điện trở nạp và xả:** giữ trạng thái "chờ hãng xác nhận năng lượng xung" trong BOM; câu hỏi về đường cong xung sẽ nằm trong hồ sơ gửi nhà cung cấp.

### Bổ sung cho phương án K6: kiểu hỏng khi 4 mô-đun chung bus DC

Kiểu hỏng (do bản rà soát độc lập nêu, tôi thấy đúng): một mô-đun mất nguồn điều khiển hoặc vào trạng thái lỗi trong khi tiếp điểm K3/K4 của nó bị dính. Với rơ-le xả **thường đóng** (phương án A), điện trở xả 1 kΩ khi đó nằm thường trực trên bus 1100 V do ba mô-đun còn lại giữ, tiêu khoảng 1,2 kW, trong khi điện trở chỉ được chọn theo xung ngắn. Hậu quả là cháy điện trở nếu không có phần tử cắt được DC 1100 V trong nhánh xả.

Ảnh hưởng tới ba phương án:

| | A — thường đóng | B — thường mở, điều khiển chủ động | C — như B, hạ điện trở cân bằng |
|---|---|---|---|
| Kiểu hỏng trên | Có. Cần cầu chì DC 1500 V trong nhánh xả, chọn sao cho đứt trước khi điện trở quá nhiệt | Không xảy ra: mất nguồn điều khiển thì nhánh xả hở | Không xảy ra |
| Mất nguồn điều khiển, bus riêng | Tự xả nhanh | Tự xả chậm, khoảng 7 phút | 2–3 phút |

- Cầu chì nhiệt thông thường không cắt được DC 1100 V; chỗ này phải là cầu chì gPV 1500 V (ví dụ loại 10×85, 1–2 A) cộng với kiểm tra bằng tính toán nhiệt của điện trở. Chưa chọn mã, chưa tính.
- Kiểu hỏng này nghiêng thêm về phương án B cho hệ chung bus. Đề xuất của tôi vẫn là B, và thêm cầu chì gPV vào nhánh xả ở cả ba phương án.
- Nếu chuyển sang rơ-le hàn bo không cắt được dưới tải (hướng mới), rơ-le xả cũng chỉ được nhả sau khi dòng xả đã về gần 0; phương án cụ thể sẽ nằm trong phần rơ-le.

### Bổ sung 13/12 (2): nguồn cách ly cho driver cổng — mã đã duyệt không còn sản xuất

Murata ghi MGJ6D121510WMC (và cả dòng MGJ6 vỏ 14 mm) là "Discontinued". Số liệu dưới đây đọc từ datasheet/trang sản phẩm của hãng ngày 13/12; chỗ nào chưa đọc được thì ghi rõ.

| | A — Murata MGJ1D241505TMC (dòng MGJ1T mới) | B — RECOM R24C2T25/R | C — TI UCC14241-Q1 |
|---|---|---|---|
| Tình trạng | "In Production" trên trang Murata | Chưa thấy trạng thái trên trang RECOM | "ACTIVE" trên ti.com |
| Vào / ra | 24 V ±10 % → +15 V / −5 V, 1 W | 21–27 V → tổng 15–25 V chỉnh được, 2,5 W (1,5 W tới 100 °C) | 21–27 V → tổng 15–25 V chỉnh được, 2 W tới 85 °C |
| Đường rò / khe hở | 14 mm / 14 mm | 8 mm / 8 mm | > 8 mm |
| Cách điện tăng cường, điện áp làm việc | 800 Vrms / 1131 V đỉnh (UL 62368-1) | 1000 Vrms / 1,4 kV DC | 1000 Vrms / 1414 V DC, nhưng chứng nhận VDE/UL mới ở mức "dự kiến" |
| Điện dung ghép | 2,5 pF | < 3,5 pF | < 3,5 pF |
| Điểm yếu | Chỉ 1 W; biên điện áp làm việc sát 1100 V; kích thước chân chưa đọc được (chỉ có hình vẽ) | Dòng nhánh âm chỉ 12 mA; toạ độ chân chưa đọc | Chứng nhận chưa có; vỏ 36 chân khó hàn tay |

Đề xuất của tôi: **A**, vì là mã duy nhất còn sản xuất giữ được đường rò 14 mm và điện dung ghép thấp nhất. Hai điều kiện phải kiểm trước khi chốt: (1) 1 W có đủ cho điện tích cổng của mô-đun Vincotech ở 16 kHz không — số điện tích cổng chưa đọc từ datasheet; (2) điện áp âm −5 V thay cho −10 V đã duyệt. Nếu 1 W không đủ thì dùng **B** (2,5 W, điện áp làm việc ghi rõ 1,4 kV DC) và chấp nhận đường rò 8 mm, bằng với chính IC driver UCC21750.

Cả ba phương án đều lấy nguồn 24 V (dòng 15 V vào của MGJ1T chỉ có bản +15/−3 V), nên phải đổi đường cấp cho driver từ 15 V sang 24 V trên bo điều khiển và giắc sang bo driver.

### Bổ sung 13/12 (3): đóng cắt bằng rơ-le hàn bo (hướng anh Hoài chọn 13/12, thay cho contactor)

Nguyên tắc lấy theo hướng anh chọn: rơ-le hàn bo, chỉ đóng/mở khi dòng đã về 0, sự cố do cầu chì cắt. Mã rơ-le, số lượng và cách đấu dưới đây là tự chọn theo datasheet hãng (đọc 13/12), không lấy từ ảnh bo của hãng khác.

**Kết quả đối chiếu datasheet**

| Vị trí | Yêu cầu của ta | Rơ-le hàn bo đạt yêu cầu | Số liệu đã đọc |
|---|---|---|---|
| K1, phía AC (3 pha) | 400–480 VAC, 85–95 A liên tục | Omron G9KA-1A | Mang 260 A ở 85 °C; 800 VAC; khe tiếp điểm ≥ 4 mm; điện trở tiếp điểm ≤ 0,2 mΩ; chịu 2 kVAC giữa tiếp điểm mở, 5 kVAC cuộn–tiếp điểm; khoảng 51 × 47 × 51 mm |
| K3, K4, phía DC | 1100 V DC mạng nổi, ~50 A, chung bus 4 mô-đun | Omron G9KD-1A (mã duy nhất tìm được) | Điện áp cách điện định mức 1500 V DC; khe tiếp điểm ≥ 6 mm; mang 100 A ở 85 °C; ≤ 4 mΩ; cắt được 50 A ở 1000 V DC 6000 lần; 60,5 × 43,5 × 56,5 mm, 265 g |
| K5, nạp DC | 1100 V DC, đóng vào ≤ 5 A | Omron G9KJ-1A (đã có trong thiết kế) | "1500 V DC, đóng 25 A, mang 5 A, cắt 0 A"; 37 × 17 × 25,5 mm |

**Trả lời câu hỏi rơ-le loại 250 VAC có dùng được ở 1100 V DC không: không có cơ sở từ datasheet.** Mọi rơ-le AC cỡ ≥ 100 A đã đọc (Omron G7EB, G9KA; Panasonic HE-N; Hongfa HF167F; Zettler AZSR) chỉ ghi điện áp cách điện 800–1000 V, không mã nào ghi dùng cho hệ DC 1000–1500 V, và không hãng nào đưa quy tắc nối tiếp nhiều rơ-le rời để nâng điện áp (chỉ có quy tắc nối tiếp hai cực trong cùng một rơ-le, tới 1000 V DC). Vì vậy phía DC chỉ có G9KD là rơ-le hàn bo dùng được; rơ-le kiểu AC chỉ dùng cho K1.

**Ba phương án**

| | A — toàn bộ rơ-le hàn bo | B — rơ-le hàn bo phía AC, contactor ECP150B phía DC | C — giữ contactor cả hai phía (thiết kế cũ) |
|---|---|---|---|
| K1 | 3 × G9KA-1A | 3 × G9KA-1A | ABB AF116 |
| K3, K4 | 2 × G9KD-1A | 2 × ECP150B (anh có sẵn) | 2 × ECP150B |
| Cắt được dưới tải khi sự cố | AC: không. DC: có giới hạn (50 A ở 1000 V) | AC: không. DC: có (150 A ở 1500 V) | Có cả hai phía |
| Kích thước, khối lượng | Nhỏ nhất, không còn khối bắt khung | Còn 2 khối 1,3 kg | Lớn nhất |
| Việc phải làm thêm | Bo rơ-le mang 95 A; mạch cuộn hút hai mức | Như A cho phía AC | Không |

Đề xuất của tôi: **A**, vì đúng hướng anh chọn và cả ba mã đều có điện áp định mức phủ yêu cầu theo datasheet. Nếu một trong các điểm chưa kiểm ở dưới không đạt thì lùi về B (ECP150B anh đã có).

**Hệ quả an toàn của A và B (phải được kỹ sư duyệt)**
1. Rơ-le AC không cắt được dòng tải. Dừng thường và dừng khẩn đều là: khoá xung IGBT → dòng về 0 → mở rơ-le. Dòng về 0 sau khi khoá xung là nhờ điện áp bus (1100 V) cao hơn đỉnh lưới (565 V); điều này không còn đúng khi bus đang thấp (lúc nạp) hoặc khi một IGBT/diode bị thủng.
2. IGBT hỏng hoặc bộ điều khiển treo: chỉ còn cầu chì (AC 125 A aR, DC 80 A gBat) và MCCB đầu vào. Rơ-le lúc đó có thể hàn dính tiếp điểm.
3. **Chưa kiểm được phối hợp cầu chì – rơ-le:** không datasheet nào đã đọc ghi khả năng chịu dòng ngắn mạch hay I²t của rơ-le. Phải hỏi Omron trước khi chốt.
4. Các mã trên đều là loại một trạng thái ổn định (không phải chốt từ): mất nguồn điều khiển thì rơ-le tự nhả. Không tìm thấy bản chốt từ nào, và tôi đề xuất không dùng loại chốt từ vì nó giữ nguyên vị trí khi mất điện. Đổi lại, nếu mất 24 V lúc đang mang tải thì rơ-le sẽ nhả dưới tải — mô-đun đệm 24 V và việc driver cổng mất nguồn trước (khoá xung) là lớp bảo vệ cho trường hợp này; trình tự thời gian chưa kiểm.
5. Cuộn hút phải giảm áp giữ: G9KA giữ ở 45 %, G9KD ở 35–50 % (bắt buộc, không được cấp đủ áp liên tục). Cần mạch cuộn hút hai mức trên bo điều khiển hoặc bo rơ-le; firmware phải biết.

**Chưa kiểm (đều cần trước khi vẽ bo):** G9KD có phân cực hay hai chiều (bộ biến đổi của ta chạy hai chiều); chứng nhận IEC 61810-10 của G9KD; bề rộng đồng/thanh dẫn hãng yêu cầu cho 95 A; hướng lắp của G9KD (hãng có giới hạn); giá và thời gian giao hàng; cuộn hút bản 24 V (datasheet đã đọc ghi bản 12 V).

**Số rơ-le AC mỗi pha.** Một cái mỗi pha là đủ để vận hành. Hai cái nối tiếp mỗi pha cho dự phòng khi một tiếp điểm dính, và quy định nối lưới cho thiết bị phát ngược lên lưới có thể đòi hỏi điều này — tôi chưa đối chiếu quy định. Đề xuất: vẽ bo có chỗ cho 6 cái, mẫu thử lắp 3 cái và 3 cầu nối.

**Ảnh hưởng tới K6 (xả).** Với hướng mới, phương án B của K6 nên dùng Omron G9KJ-1A (thường mở, hàn bo) thay cho ECP150B: đóng vào 1,1 A qua điện trở 1 kΩ nằm trong định mức đóng 25 A; chỉ được nhả khi bus đã dưới 40 V (giới hạn cắt 40 V DC 5 A của mã này). Đề xuất K6 của tôi vì vậy là: B với G9KJ-1A, kèm cầu chì gPV trong nhánh xả.

**Ảnh hưởng tới bo mạch.** Cần một bo rơ-le mới mang dòng chính (3–6 rơ-le AC + 2 rơ-le DC + rơ-le nạp), nối bằng thanh cái hoặc cọc bắt vít; bo công suất và bo lọc giữ nguyên phần còn lại. Tôi sẽ vẽ sau khi anh chọn phương án.

### Bổ sung 13/12 (4): anh Hoài chọn phương án B; câu hỏi "contactor DC có cần loại 1500 V không"

Anh Hoài, 13/12: "Chọn B, nhưng có cần dùng Relay DC 1500VDC không hay dùng loại có sẵn ở kho RB là được, tôi vừa kiểm tra không có sẵn loại 1500VDC, chỉ có loại 1000VDC." và "theo đề suất" cho rơ-le xả và nguồn cổng.

Đã đưa vào schematic (588 linh kiện, ERC 0, 0 lỗi giao tiếp): K1 = 3 × Omron G9KA-1A; K6 = Omron G9KJ-1A thường mở + cầu chì gPV trong nhánh xả; nguồn cổng Murata MGJ1D241505TMC lấy điện 24 V qua cầu chì riêng (bỏ bộ hạ áp 24→15 V); K3/K4 để "chưa chốt mã".

**Trả lời: với bus 1100 V thì cần loại 1500 V; loại 1000 V không đủ.** Lý do từ số của thiết kế:
- Mô-đun đang tắt trong khi bus chung còn điện: tiếp điểm mở phải chịu điện áp bus. Bus định mức 1100 V, dải quá độ 1058–1142 V, ngưỡng cắt quá áp cứng 1240 V.
- Mạng nổi: khi một cực chạm đất, **một** contactor phải chịu gần cả điện áp bus. Vì vậy không được coi K3 (cực +) và K4 (cực −) là hai tiếp điểm nối tiếp để chia đôi điện áp.
- Loại 1000 V vì thế bị vượt định mức ngay ở điện áp làm việc bình thường (1100 V), chưa kể quá độ.

| | (a) Mua loại 1500 V | (b) Hạ bus xuống mức loại 1000 V chịu được | (c) Chạy thử bằng loại 1000 V trong kho, bản đủ áp dùng loại 1500 V | (d) Nối tiếp hai contactor 1000 V trên một cực |
|---|---|---|---|---|
| Điện áp bus | 1100 V, giữ nguyên thiết kế | Khoảng 880 V định mức để ngưỡng quá áp cứng không quá 1000 V | Giai đoạn thử: firmware khoá trần bus ở khoảng 880 V; sau đó 1100 V | 1100 V |
| Phải làm lại | Không | Dải điện áp pack sạc được giảm theo (tầng DC/DC là hạ áp, pack phải thấp hơn bus); dòng DC tăng từ 45 A lên 57 A; mô phỏng, ngưỡng bảo vệ, đo áp phải tính lại; quyết định bus 1100 V ngày 12/12 phải đổi | Hai bộ thông số firmware (thử / đủ áp); chỗ lắp phải vừa cả hai cỡ | Thêm 2 contactor mỗi mô-đun |
| Cơ sở datasheet | ECP150B: 1500 V, cắt 150 A (đã đọc) | Phụ thuộc mã trong kho (chưa biết) | Như (b) cho giai đoạn thử | Không hãng nào đã đọc cho phép nối tiếp các contactor rời để nâng điện áp |
| Giới hạn dưới của bus | — | Lưới 400 V +10 % có đỉnh dây 622 V; bus phải trên khoảng 680–700 V, nên 880 V vẫn chạy được | Như (b) | — |

Đề xuất của tôi: **(c)** — dùng loại 1000 V trong kho để chạy thử ở bus bị khoá 880 V, đồng thời đặt mua loại 1500 V (TE ECP150B hoặc tương đương) cho bản chạy đủ 1100 V. Cách này không làm chậm việc chạy thử và không phải đổi quyết định bus 1100 V. Chỉ chọn (b) nếu mọi pack cần sạc đều thấp hơn khoảng 800 V — điều này tôi không có số để khẳng định. Không đề xuất (d).

Điều kiện cho (c): phải có mã in trên vỏ của loại trong kho để đọc datasheet (điện áp, dòng, chiều dòng, cuộn hút, kích thước) trước khi vẽ chỗ lắp; con số 880 V sẽ tính lại theo định mức thật của mã đó.

**Việc còn hở sau khi sửa schematic theo B**
- Bo rơ-le AC (3 × G9KA, mang 95 A) chưa vẽ; trong bảng chia bo, K1 tạm xếp vào nhóm "khung".
- G9KA-1A không có tiếp điểm phụ: tín hiệu K1_AUX hiện không có nguồn. Cần cách khác để biết K1 đã đóng/dính (ví dụ đo áp hai phía) — chưa thiết kế.
- Mạch cuộn hút hai mức cho G9KA (giữ 45 %) chưa thiết kế.
- Cầu chì gPV nhánh xả chưa chọn mã, chưa tính phối hợp với điện trở xả.
- Nguồn cổng 1 W: chưa kiểm với điện tích cổng của mô-đun IGBT.
- Các file PCB hiện có (bo điều khiển, driver, lọc, công suất) chưa cập nhật theo schematic mới này.

### Bổ sung 13/12 (5): contactor trong kho "ECK100B5AAA" cho K3/K4

Anh Hoài, 13/12: "ECK100B5AAA mã này dùng theo tôi là phù hợp. để an toàn có thể dùng hai con mắc song song để tăng độ an toàn cho thiết kế." Schematic CHƯA sửa theo ý này; dưới đây là đối chiếu datasheet và phương án.

**Hãng và mã.** TE Connectivity, dòng ECK100B (datasheet "High Voltage DC Contactor ECK100B Series", 11/24). Mã đặt hàng đầy đủ có thêm một chữ sau "ECK100B": **A** = không có tiếp điểm phụ (ECK100BA5AAA, TE 2071583-5), **H** = có tiếp điểm phụ thường mở (ECK100BH5AAA, TE 2071583-2). Mã anh đọc thiếu chữ này nên chưa biết là bản nào; nhìn trên vỏ: ngoài hai dây cuộn hút nếu có thêm hai dây nữa thì là bản H. "5" = cuộn 24 V DC; ba chữ A = dây ra sẵn, cọc ren trong, bắt đáy.

| Hạng mục | Datasheet ghi | So với vị trí K3/K4 |
|---|---|---|
| Điện áp đóng cắt tối đa | 1000 V DC | **Thiếu**: bus 1100 V, quá độ 1142 V, ngưỡng quá áp 1240 V |
| Thử điện môi giữa tiếp điểm mở | 4300 Vrms | Dư cho điện áp tĩnh; nhưng đây là phép thử, không phải điện áp làm việc cho phép |
| Dòng mang liên tục | 100 A ở 85 °C (dây 21 mm²); 150 A ở 40 °C | Đủ: mô-đun cần 45 A (57 A nếu bus 880 V) |
| Khả năng cắt (tải trở) | 100 A/1000 V: 1000 lần; 150 A/1000 V: 100 lần; 300 A/500 V: 5 lần | Đủ trong phạm vi ≤ 1000 V |
| Chiều dòng | Hai chiều, không phân cực | Đạt |
| Chịu ngắn mạch | 1500 A trong 30 ms; 1000 A trong 50 ms | Tương đương 67 kA²s, lớn hơn I²t cắt của cầu chì 80 A (khoảng 15 kA²s) — ước tính của tôi, chưa tính dòng đỉnh |
| Cuộn hút | 24 V, 0,25 A, 6 W liên tục, không cần mạch tiết kiệm; hút ở 18 V | Hợp nguồn 24 V. Hãng cảnh báo: mắc diode song song cuộn có thể làm giảm khả năng cắt → phải đổi mạch dập trên bo điều khiển |
| Tiếp điểm phụ | Chỉ bản H: thường mở, 2 A/30 V | Thiết kế đang dùng K3_AUX, K4_AUX → cần bản H |
| Kích thước | 55 × 35 × 58 mm, 0,18 kg, cọc M5, bắt đáy M4; không lắp úp cọc xuống | Nhỏ hơn nhiều so với chỗ đã dành cho ECP150B |
| Nối tiếp / song song | Datasheet đã đọc không nêu quy tắc nào | Không có cơ sở của hãng |

**Kết luận:** dùng được, với điều kiện điện áp bus và ngưỡng quá áp không vượt 1000 V. Ở bus 1100 V thì ngoài định mức của hãng.

| | (a) 1 cái mỗi cực, hạ bus | (b) 2 cái nối tiếp mỗi cực, bus 1100 V | (c) 2 cái song song mỗi cực (ý anh nêu) | (d) Mua loại 1500 V (TE ECP150B) |
|---|---|---|---|---|
| Điện áp | Bus định mức khoảng 880 V, ngưỡng quá áp cứng ≤ 1000 V | Mỗi cái vẫn có thể chịu cả 1100 V vì hai cái không mở cùng lúc và điện áp không tự chia đều | Không cải thiện: điện áp trên tiếp điểm mở vẫn là cả điện áp bus | Đạt 1100 V |
| Dòng | 57 A trên định mức 100 A | Như (a) | Mỗi cái mang một nửa, nhưng một cái đã dư gần gấp đôi; khi mở, cái mở sau gánh toàn bộ dòng | Đạt |
| Cơ sở từ hãng | Trong định mức | Không có | Không có | Trong định mức |
| Phải làm lại | Pack sạc được phải thấp hơn khoảng 800 V; tính lại ngưỡng bảo vệ, đo áp, mô phỏng; đổi quyết định bus 1100 V ngày 12/12 (hoặc chỉ áp dụng cho giai đoạn chạy thử) | Thêm chỗ lắp, thêm cuộn hút | Thêm chỗ lắp, thêm cuộn hút | Chỗ lắp lớn hơn (104 × 75,5 × 108 mm) |
| Số lượng: 1 mô-đun / 4 mô-đun | 2 / 8 | 4 / 16 | 4 / 16 | 2 / 8 |

Đề xuất của tôi: **(a) cho giai đoạn chạy thử** — dùng ECK100B trong kho, một cái mỗi cực, firmware khoá trần bus ở khoảng 880 V; **và (d) cho bản chạy đủ 1100 V**. Không đề xuất (c): mắc song song không tăng được điện áp, mà điện áp mới là chỗ thiếu. Không đề xuất (b) khi chưa có văn bản của TE. Nếu mọi pack cần sạc đều dưới khoảng 800 V thì có thể ở lại (a) lâu dài và không cần mua loại 1500 V — việc này cần anh xác nhận điện áp pack cao nhất.

Ghi chú: ECK100B cũng dùng được cho K5 (nạp DC) trong phạm vi ≤ 1000 V, khi đó cần thêm 1 cái mỗi mô-đun (3 / 12). Datasheet không nói gì về đóng vào tải tụ; ở đây dòng đóng bị điện trở 220 Ω giới hạn ở 5 A.

Chưa kiểm: bản A hay H; bản vẽ kích thước và khoảng cách lỗ bắt; điện áp cách điện định mức, cấp ô nhiễm; cách dập cuộn hút hãng khuyến nghị; số lượng trong kho.

### Bổ sung 13/12 (6): chọn lại điện áp bus khi pack cao nhất dưới 800 V

Anh Hoài, 13/12: pack cao nhất cần sạc "Dưới 800 V". Bus 1100 V trước đây được chọn vì giả định pack tới 1000 V. Chưa sửa schematic/layout; dưới đây là số tính tay của tôi, chưa mô phỏng lại.

Hai ràng buộc kẹp điện áp bus:
- **Trên:** contactor ECK100B chỉ 1000 V DC → ngưỡng quá áp cứng phải dưới 1000 V.
- **Dưới:** tầng DC/DC hạ áp cần bus cao hơn pack. Giả định của tôi: tỉ số điều chế tối đa 0,95, tức pack tối đa = 0,95 × bus thấp nhất trong quá độ. Con số 0,95 phải do người thiết kế DC/DC xác nhận.
- Giới hạn dưới của cầu NPC không phải là ràng buộc: lưới 400 V +10 % có đỉnh dây 622 V, bus cần trên khoảng 690 V.

| | 1 — Bus 850 V | 2 — Bus 880 V | 3 — Bus 900 V | 4 — Giữ 1100 V, mua contactor 1500 V |
|---|---|---|---|---|
| Dải quá độ (±4,5 %, gồm cả chia tải 4 mô-đun) | 812–888 V | 840–920 V | 860–940 V | 1050–1150 V |
| Ngưỡng quá áp phần mềm / cứng | 920 / 960 V (480 V mỗi nửa) | 950 / 980 V (490 V mỗi nửa) | 960 / 990 V (495 V mỗi nửa) | 1180 / 1240 V |
| Dự phòng so với 1000 V của contactor | 40 V | 20 V | 10 V | Không áp dụng |
| Pack cao nhất sạc được (0,95 × bus thấp nhất) | 771 V — **không phủ hết "dưới 800 V"** | 798 V — vừa đủ | 817 V | 997 V |
| Dòng DC ở 50 kW | 59 A | 57 A | 56 A | 45 A |
| Dùng được ECK100B trong kho | Có | Có | Có, nhưng dự phòng quá mỏng | Không |

Dòng pha phía lưới **không đổi** (72 A ở 400 V, 84 A ở 342 V) vì chỉ phụ thuộc công suất và điện áp lưới.

Đề xuất của tôi: **phương án 2 (880 V)**. Đây là mức duy nhất vừa phủ pack tới gần 800 V vừa giữ ngưỡng quá áp cứng dưới 1000 V. Nhưng cửa sổ rất hẹp: dự phòng phía contactor chỉ 20 V và phía pack gần như bằng 0. Nếu pack thật sự lên sát 800 V, hoặc tầng DC/DC cần dư áp nhiều hơn, thì phương án 4 (hoặc bus 950–1000 V với contactor 1500 V) sạch hơn. Nếu pack thực tế cao nhất chỉ khoảng 750 V thì phương án 1 cho dự phòng tốt nhất.

**Được lợi khi hạ bus (ước tính, chưa mô phỏng):** gợn dòng cuộn cảm và tổn hao đóng cắt IGBT giảm khoảng 20 %; mỗi tụ hoá chịu 220 V thay vì 275 V (tụ 400 V); nguồn cổng Murata MGJ1 (tăng cường tới 1131 V đỉnh) có dự phòng thật; yêu cầu khe cách điện giảm (phải tra lại bảng tiêu chuẩn, tôi chưa có số).

**Phải tính hoặc mô phỏng lại:** vòng điều khiển và quá độ ở bus mới (tỉ số điều chế tăng từ 0,60 lên khoảng 0,74–0,82); gợn điểm giữa (dòng DC tăng 25 %); ngưỡng so sánh quá áp cứng và hệ số đo áp trên bo đo áp và bo điều khiển (đổi trị số điện trở); cầu chì DC 80 A với dòng 57 A liên tục; điện trở nạp, xả, cân bằng và thời gian xả; nhiệt của tụ bus; khe cách điện; thông số firmware (điểm đặt bus, droop, ngưỡng bảo vệ, cửa sổ P/Q).

Chưa biết: mức droop phiên firmware đang dùng có nằm gọn trong dải ±4,5 % không; vọt áp thật khi cắt tải ở bus chung 4 mô-đun.

Cập nhật cho bổ sung (5), 13/12: anh Hoài xác nhận contactor trong kho "có 4 dây ra: 2 dây cho cuộn coil, 2 dây cho tín hiệu feedback trạng thái của contactor" → là bản H có tiếp điểm phụ (ECK100BH5AAA, TE 2071583-2), suy từ số dây, chưa đọc lại nhãn. Tín hiệu K3_AUX, K4_AUX của thiết kế dùng được. Số lượng trong kho chưa biết.

Cập nhật 13/12: anh Hoài cho biết "kho đang có 10K cái" ECK100B (hiểu là khoảng 10.000 cái). Số lượng không còn là ràng buộc. Hệ quả:
- Nếu chọn bus ≤ 900 V: dùng ECK100B cho K3, K4 và cả K5 (nạp DC) — 3 cái mỗi mô-đun, 12 cái cho 4 mô-đun. Dùng cho K5 thay rơ-le hàn bo Omron G9KJ thì bỏ được một mã phải mua; đổi lại K5 bắt khung thay vì hàn bo.
- K6 (xả) cũng nằm trong định mức của ECK100B ở bus ≤ 900 V; tôi vẫn đề xuất giữ G9KJ-1A hàn bo cho K6 vì nhỏ và nằm ngay cạnh điện trở xả, nhưng dùng ECK100B là phương án hợp lệ nếu muốn giảm số mã.
- Đánh giá kỹ thuật về mắc nối tiếp và song song không đổi: hàng sẵn nhiều không thay được việc hãng không có quy tắc cho hai cách này.

**13/12 — anh Hoài chốt: "Bus 880 V".** Đã đưa vào schematic (588 linh kiện, ERC 0, 0 lỗi giao tiếp): K3/K4 = TE ECK100BH5AAA; ngưỡng quá áp cứng 488 V mỗi nửa (điện trở 4,64 k thay 1,5 k); tiêu đề và ghi chú theo 880 V. Mô phỏng vòng kín ở 880 V ổn định (bảng cuối `2-mo-phong/03-ket-qua-mo-phong.md`); vọt áp xấu nhất 921 V khi đảo chiều không giới hạn dốc, 886 V khi có giới hạn dốc. K5 giữ Omron G9KJ-1A (anh chưa trả lời câu đổi K5 sang ECK100B). Việc còn lại do hạ bus: tra lại khe cách điện theo tiêu chuẩn, cầu chì DC ở 57 A, mạch dập cuộn hút của ECK100B (hãng cảnh báo không dùng diode song song), chỉnh thông số điều khiển.

### Bổ sung 13/12 (7): lỗ hổng ở nhánh xả (do phiên firmware phát hiện) — cần anh chọn

Tình huống: lệnh xả đã phát nhưng bus vẫn bị nuôi (K3/K4 hoặc K1 dính). Điện trở xả 1 kΩ khi đó chịu 880 V liên tục: 0,88 A, khoảng 774 W, trong khi nó chỉ được chọn theo xung.
- Cầu chì 2 A tôi đặt trong nhánh xả **không đứt** ở 0,88 A, nên không bảo vệ được điện trở. Đây là lỗi chọn cỡ của tôi.
- Firmware hiện nhả K6 sau 0,5 s nếu bus không tụt. Nhưng rơ-le Omron G9KJ-1A chỉ được cắt tới 40 V DC; nhả ở 880 V là ngoài định mức, hồ quang có thể không tắt.

| | A — Đổi K6 sang TE ECK100B (kho có sẵn) | B — Giữ G9KJ-1A, hạ cầu chì xuống khoảng 0,5 A | C — Giữ nguyên |
|---|---|---|---|
| Cắt 0,88 A ở 880 V | Trong định mức (100 A ở 1000 V DC) | Rơ-le không cắt; trông vào cầu chì | Ngoài định mức |
| Bảo vệ điện trở xả | Firmware nhả K6 sau 0,5 s | Cầu chì đứt sau hàng chục giây tới vài phút; có thể đứt nhầm sau nhiều lần xả bình thường (chưa tính) | Không có |
| Thay đổi | K6 bắt khung thay vì hàn bo; thêm 1 ECK100B mỗi mô-đun | Chọn và tính cầu chì | — |

Đề xuất của tôi: **A**, giữ cầu chì gPV làm lớp dự phòng thứ hai. Khi đó số ECK100B là 3 cái mỗi mô-đun (K3, K4, K6), 12 cái cho 4 mô-đun; nếu K5 cũng đổi thì 4 và 16.

Điểm hở liên quan: K1 (rơ-le hàn bo không có tiếp điểm phụ) nếu dính thì chỉ phát hiện gián tiếp qua điện áp bus; chưa có đo áp sau K1. Thời gian đóng/nhả của G9KA-1A chưa đọc từ datasheet.

**13/12 (tiếp):** K5 (nạp DC) đổi sang TE ECK100BH5AAA — tôi tự chọn theo uỷ quyền của anh qua phiên chính; lý do: trong định mức ở bus 880 V, có sẵn trong kho, cắt được dòng nếu việc nạp gặp sự cố, bỏ được một mã phải mua. Mạch lái cuộn hút: thay diode dập bằng TVS hai chiều 36 V song song cuộn và MOSFET 100 V (hãng TE cảnh báo diode đơn làm giảm khả năng cắt; cách dập hãng khuyến nghị cụ thể thì chưa đọc được). Schematic 588 linh kiện, ERC 0, 0 lỗi giao tiếp. Giắc cuộn K5 trên bo công suất nay thừa, sẽ bỏ khi vẽ lại bo. K6 vẫn là G9KJ-1A, chờ anh trả lời bổ sung (7).
Kết quả vọt/sụt áp ở 880 V và ba phương án giữ dự phòng: mục cuối `2-mo-phong/03-ket-qua-mo-phong.md`.

**13/12 — anh Hoài: "Đồng ý"** với phương án 1 giữ dự phòng quá áp (giữ 880 V, bù tải bắt buộc, tự hạ dốc 2,5 MW/s khi mất bù tải, ngưỡng quá áp cứng lấy từ điện áp chuẩn chính xác). Đã ghi yêu cầu 10c; schematic thêm IC chuẩn 2,5 V 0,1 % cho OV_REF (590 linh kiện, 375 mạng, ERC 0, 0 lỗi giao tiếp). Câu hỏi K6 ở bổ sung (7) chưa được trả lời riêng, K6 vẫn là G9KJ-1A.

**13/12 — anh Hoài: "1. phương án 1. 2. đổi sang ECK100B. 3. đẩy lên".** K6 (xả) đã đổi sang TE ECK100BH5AAA: schematic 590 linh kiện, ERC 0, 0 lỗi giao tiếp. Mỗi mô-đun nay dùng 4 cái ECK100B (K3, K4, K5, K6), 16 cái cho 4 mô-đun; rơ-le Omron G9KJ không còn trong thiết kế.

Lỗ hổng nhánh xả ở bổ sung (7) sau khi đổi:
- **Đã đóng:** việc firmware nhả K6 khi bus không tụt (0,88 A ở 880 V) nay nằm trong định mức cắt của ECK100B, nên điện trở xả được bảo vệ bằng firmware trong 0,5 s.
- **Còn lại:** (1) lớp bảo vệ này phụ thuộc firmware đang chạy — nếu bộ điều khiển treo đúng lúc đang xả vào bus bị nuôi thì điện trở vẫn quá tải; cầu chì 2 A không che được trường hợp đó. Một lớp độc lập (công tắc nhiệt gắn trên điện trở, cắt cuộn K6) chưa thiết kế. (2) Cầu chì gPV nhánh xả chưa chọn mã. (3) Tiếp điểm phụ của K5 và K6 hiện không nối về bộ điều khiển.

## Bổ sung 13/12 (8): rơ-le AC K1 — có bản kèm tiếp điểm phụ

Datasheet Omron G9KA (K335-E1-13) có mã **G9KA-1A1B-E**: cùng họ, mang 300 A, 1000 VAC, kèm một tiếp điểm phụ thường đóng kiểu "mirror contact" (IEC 60947-4-1). Điểm hở "K1 dính không phát hiện được" (K1 hiện là G9KA-1A, không có tiếp điểm phụ) có thể đóng bằng mã này.

| | A — đổi sang G9KA-1A1B-E | B — giữ G9KA-1A |
|---|---|---|
| Phát hiện K1 dính | Trực tiếp, từng pha, trước khi đóng lại | Chỉ gián tiếp qua áp bus |
| Thay đổi | 3 tín hiệu phụ về bo C (đã có mạng K1_AUX), cuộn 6 W thay 5 W, nhả 20 ms thay 10 ms, thân cao hơn 7 mm và rộng hơn 6 mm | Không |
| Chưa biết | Giá, thời gian giao | — |

Đề xuất của tôi: A. Chưa áp dụng, chờ anh Hoài chọn. Dù chọn mã nào, cuộn phải có mạch hạ áp giữ (100 % trong 0,1–3 s rồi 45–60 %) và diode + zener theo yêu cầu của hãng; mạch này chưa thiết kế. Bo rơ-le AC chưa vẽ được vì toạ độ lỗ chân chưa đọc được từ datasheet.

**13/12 — anh Hoài: "Đồng ý cả hai"** (dốc dự phòng 10c xuống 1 MW/s; K1 đổi sang G9KA-1A1B-E). Đã áp dụng:
- Yêu cầu 10c: SlewLimit khi mất bù tải = 1 MW/s, giữ droop.
- K1 = 3 × Omron G9KA-1A1B-E. Ba tiếp điểm phụ thường đóng mắc nối tiếp từ +24V về K1_AUX: **K1_AUX có điện = cả ba tiếp điểm chính đang mở** (ngược cực tính so với K3_AUX/K4_AUX là tiếp điểm thường mở).
- Mạch cuộn K1 (hút rồi giữ, theo yêu cầu của Omron): kênh giữ = MOSFET do K1_CMD lái, qua điện trở 100 Ω 5 W nối tiếp từng cuộn (cuộn còn khoảng 49 % điện áp, mỗi điện trở toả khoảng 1,5 W); kênh hút = MOSFET thứ hai mở một lần khoảng 0,3–1 s từ sườn lên của K1_CMD (tụ 10 µF + 100 kΩ), nối thẳng cuộn xuống đất. Không cần thêm chân vi điều khiển. Thời gian xung hút phụ thuộc ngưỡng MOSFET (ước 0,28–1,2 s, trong khoảng 0,1–3 s hãng cho phép); MOSFET hút làm việc ở vùng tuyến tính trong lúc tắt dần — **kỹ sư phải kiểm nhiệt và thử thực tế**. Kẹp quá áp cuộn: TVS hai chiều 36 V trên bo C (hãng yêu cầu diode + zener khoảng 2 lần áp cuộn hoặc varistor).
- Schematic 594 linh kiện, 377 mạng, ERC 0, 0 lỗi giao tiếp. Giắc cuộn trên bo C thành 9 chân (thêm COIL_K1H).
- Ràng buộc: sau khi hạ K1_CMD phải chờ ≥ 5 s mới đóng lại (tụ xung hút xả qua 100 kΩ). Cải tiến chưa làm: thêm diode từ GND lên cổng MOSFET hút để xả tức thì.

### Bổ sung 13/12 (9) — giới hạn của tiếp điểm phụ K1 (phiên firmware nêu)

Ba tiếp điểm phụ NC của K1 mắc nối tiếp: chuỗi có điện = cả ba rơ-le mở. Vì vậy phát hiện được rơ-le dính khi dừng (firmware báo K1_FB và không đóng K6), nhưng lúc ĐÓNG chỉ cần một rơ-le đóng là chuỗi đã hở, nên **không phát hiện được trường hợp một hoặc hai trong ba rơ-le không đóng**. Khi đó mô-đun chạy thiếu pha qua điện trở nạp. Cách bù chưa thiết kế: đưa riêng từng tiếp điểm phụ về bo C (thêm 2 dây, 2 chân vi điều khiển), hoặc để firmware nhận biết qua dòng ba pha lệch sau khi đóng K1. Cần kỹ sư chọn.

### Quyết định 13/12 (10) — vật liệu bo P1

Anh Hoài duyệt (qua phiên cha, nguyên văn: "Duyệt"): **bo P1 dùng phíp CTI ≥ 600, khoảng cách 3,2 mm (đến 630 V) và 5,0 mm (đến 1000 V).** Mã mong muốn Shengyi S1600 hoặc tương đương (đề xuất của phiên cha, anh không phản đối). Hai con số khoảng cách chờ kỹ sư đối chiếu bảng gốc IEC 60664-1. Câu hỏi về tồn kho, Tg và độ dày đồng gửi xưởng ở bước báo giá: `9-gia-cong/12-ban-ve-gia-cong.md` mục 2.

Cùng ngày, schematic: bo rơ-le AC thành bo riêng "R" (K1, điện trở giữ R33, X4/X5 = cọc M6, X6 = giắc 5 chân về bo C); ba điểm nối dây cũ của P1 (X4–X6 trước đây) đã bỏ. 594 linh kiện, 377 mạng, ERC 0, 0 lỗi giao tiếp; netlist các bo C, S, P2, G không đổi.

### Bổ sung 13/12 (11) — một mô-đun mất bù tải làm dừng cả trạm (phiên firmware nêu) — CHỜ ANH HOÀI QUYẾT

Số liệu ở cuối `2-mo-phong/03-ket-qua-mo-phong.md`. Hai việc phải bổ sung vào yêu cầu 10c: tầng DC/DC lấy SlewLimit nhỏ nhất trong các mô-đun (đề xuất ghi luôn, không đổi phần cứng); và khoảng hở 300 ms trước khi phát hiện. Phương án cho khoảng hở: A — chấp nhận, ghi là rủi ro còn lại (dừng trạm, không hỏng thiết bị vì ngưỡng cứng vẫn cắt); B — rút ngắn thời gian phát hiện (dễ báo nhầm khi quá độ); C — tầng DC/DC tự kiểm công suất của nó với tổng công suất các mô-đun báo qua CAN và tự hạ dốc. Đề xuất của tôi: A trước mắt, C khi thiết kế tầng DC/DC.

### Bổ sung 13/12 — Hall DC của một mô-đun hỏng (kết quả của phiên firmware, tôi không chạy lại)

Bốn mô-đun chung bus, tải 0 → 200 → −200 → 50 kW ở 10 MW/s, tầng DC/DC hạ xuống 1 MW/s sau khi nhận FfLost. Chi tiết: `5-firmware/TOM-TAT-FIRMWARE.md` mục 18.9.

| Kiểu hỏng | Phát hiện sau 300 ms, DC/DC phản ứng sau 100 ms (mặc định) | Phát hiện sau 50 ms, DC/DC phản ứng sau 20 ms |
|---|---|---|
| Đọc 0 | cả 4 mô-đun cắt quá áp, bus tới 968 V | chạy được, 845–940 V |
| Đọc một nửa | chạy (847–928 V) nhưng không phát hiện | chạy, 844–902 V |
| Kẹt giá trị cuối | cả 4 cắt quá áp (966 V) | **vẫn cả 4 cắt quá áp** |
| Kịch trần | mô-đun đó cắt quá dòng DC; 3 mô-đun còn lại không gánh nổi 200 kW, bus xuống 598 V | — |

Không báo nhầm trong 4 lượt đối chứng không hỏng. Hệ quả phiên firmware nêu, **chờ anh Hoài quyết**: (a) đổi thời gian phát hiện 300 → 50 ms; (b) tầng DC/DC phải phản ứng với FfLost trong khoảng 20 ms và lấy giới hạn dốc nhỏ nhất; (c) kiểu kẹt giá trị cần nguồn đối chiếu thứ hai, ví dụ công suất tầng DC/DC báo qua CAN. Phương án A ở mục (11) (chấp nhận khoảng hở 300 ms) theo kết quả này là không đủ.

### Quyết định 13/12 (12) — ngưỡng phát hiện mất bù tải = 50 ms

Anh Hoài trả lời "1. đổi sang 50 ms." (qua phiên chính). Yêu cầu 10c đã sửa 300 → 50 ms; phiên firmware đã đổi trong mã và đang chạy lại kịch bản tìm báo nhầm. Phương án A ở mục (11) (chấp nhận khoảng hở 300 ms) không còn áp dụng.

| Mục | Trạng thái |
|---|---|
| Ngưỡng phát hiện 50 ms | **Đã quyết** |
| Tầng DC/DC phản ứng với FfLost trong khoảng 20 ms | Đề xuất, chờ anh duyệt |
| Tầng DC/DC lấy SlewLimit nhỏ nhất trong các mô-đun | Đề xuất, chờ anh duyệt |
| Hall DC kẹt giá trị cuối | Rủi ro còn lại; cần nguồn đối chiếu thứ hai (ví dụ công suất DC/DC qua CAN), chưa thiết kế |

### Quyết định 13/12 (13) — hai ràng buộc cho tầng DC/DC

Anh Hoài trả lời "2. duyệt" (qua phiên chính). Hai dòng "đề xuất, chờ anh duyệt" ở bảng mục (12) nay là **đã duyệt 13/12**: tầng DC/DC phản ứng với FfLost trong khoảng 20 ms, và lấy SlewLimit nhỏ nhất trong các mô-đun chung bus. Hall DC kẹt giá trị cuối vẫn là rủi ro còn lại.

**Bổ sung 13/12 (phiên firmware, mô phỏng 4 mô-đun, Hall DC mô-đun 2 hỏng, ngưỡng phát hiện 50 ms):** tầng DC/DC hạ dốc trễ 20 hoặc 50 ms sau FfLost thì mọi trường hợp đều chạy (bus tối đa 940 V); trễ 100 ms có trường hợp cả 4 mô-đun cắt quá áp (968 V). Yêu cầu "khoảng 20 ms" trong 10c là hợp lý; không có ngưỡng trễ cố định an toàn tuyệt đối. Chi tiết: `5-firmware/TOM-TAT-FIRMWARE.md` mục 18.11.
