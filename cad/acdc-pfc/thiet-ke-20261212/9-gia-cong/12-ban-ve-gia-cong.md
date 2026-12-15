# 12 — Bộ file gia công (mức nháp)

Bản nháp 13/12/2026. **Không phát hành cho xưởng.** Đây là bộ file để kỹ sư cơ khí và kỹ sư điện soát, và để xin báo giá sơ bộ. Lý do chưa dùng sản xuất được: footprint trên PCB là hình giữ chỗ, chưa chọn mã linh kiện; kích thước contactor, cuộn cảm, cầu chì, mô-đun trong vỏ là ước lượng.

## 1. Có gì trong thư mục này

| Thư mục / file | Nội dung |
|---|---|
| `pcb/<tên bo>/` | Cho từng bo trong 7 bo: Gerber các lớp, file khoan (lỗ mạ và không mạ riêng) kèm bản đồ khoan PDF, file tọa độ linh kiện, thống kê bo |
| `co-khi/GC-01 … GC-09` | 9 bản vẽ chi tiết (GC-08 giá Hall AC, GC-09 tấm cách điện bo R thêm 13/12), mỗi bản có PNG (xem), SVG và DXF (lớp CAT = cắt, GAP = đường gấp, THAM_KHAO = không gia công) |
| `co-khi/danh-muc-chi-tiet.csv` | Danh mục chi tiết, vật liệu, số lượng |

Sinh lại bản vẽ cơ khí: `python tools/gen_gia_cong.py` (lấy kích thước từ `4-vo/vo_data.py`).

## 2. PCB

| Bo | Kích thước | Lớp đồng | Dày | Ghi chú đặt hàng |
|---|---|---|---|---|
| P1 công suất | **414 × 400** (bản hẹp cho rack 19 inch) | 4 | 2,4 mm | **FR-4 CTI ≥ 600 (PLC 0) — anh Hoài duyệt 13/12.** Mã mong muốn: Shengyi S1600 hoặc tương đương (S1151G; KB-6160C là ứng viên, CHƯA xác nhận số CTI). Đồng 105 µm cả 4 lớp. Tg mong muốn ≥ 170 — xem câu hỏi cho xưởng bên dưới |
| R rơ-le AC | 250 × 122 | 4 | 2,4 mm | Đồng 105 µm cả 4 lớp; lỗ rãnh mạ (chân dẹt rơ-le); CTI ≥ 400 |
| P2 lọc lưới | 325 × 205 | 2 | 1,6 mm | Đồng 70 µm; CTI ≥ 400 |
| S đo áp | 206 × 104 | 4 | 1,6 mm | CTI ≥ 400; phủ bảo vệ phía cao áp |
| G-A, G-B, G-C driver | 116 × 99 | 4 | 1,6 mm | Ba bo giống nhau về mạch, khác file; có rãnh phay cách ly |
| C điều khiển | 220 × 160 | 4 | 1,6 mm | Dây nhỏ nhất 0,18 mm, khoảng cách nhỏ nhất 0,2 mm |

Trạng thái 13/12: cả 9 bo qua kiểm luật (DRC) 0 vi phạm, 0 chân chưa nối, khớp schematic 594 linh kiện. File trong `pcb/<tên bo>/`, xuất bằng `tools/xuat_san_xuat.sh`.

### Câu hỏi phải gửi xưởng PCB kèm hồ sơ báo giá (bước 5)

1. Phíp CTI ≥ 600 (Shengyi S1600 / S1151G hoặc tương đương) cho bo P1 dày 2,4 mm: có tồn kho không, thời gian chờ vật liệu bao lâu? (Có xưởng ghi vật liệu ít dùng phải chờ 7–20 ngày.)
2. Tg thực của loại phíp CTI 600 xưởng đề xuất là bao nhiêu? Hồ sơ mong muốn Tg ≥ 170; chưa xác nhận được S1600 đạt mức này. **Nếu không có loại vừa CTI 600 vừa Tg 170 thì phải trình anh Hoài chọn** (ưu tiên CTI hay Tg).
3. Trên loại phíp đó xưởng làm được đồng 105 µm (3 oz) cả lớp trong lẫn lớp ngoài không? Khoảng cách/bề rộng dây nhỏ nhất ở 105 µm là bao nhiêu (P1 đang dùng dây 0,5 mm, khoảng cách ≥ 0,5 mm)?
4. Xưởng xác nhận số CTI bằng chứng từ nào (datasheet vật liệu, chứng chỉ UL)?

Điều kiện kèm quyết định CTI ≥ 600: hai khoảng cách 3,2 mm (đến 630 V) và 5,0 mm (đến 1000 V) trên P1 **chờ kỹ sư đối chiếu với bảng gốc của IEC 60664-1** (hiện ghi theo trí nhớ, chưa có nguồn).

## 3. Chi tiết cơ khí

| Bản vẽ | Chi tiết | Vật liệu | Đã vẽ | Chưa vẽ |
|---|---|---|---|---|
| GC-01 | Thân vỏ (đáy + 4 thành), trải phẳng | Thép mạ kẽm 1,5 mm | Biên dạng, lỗ quạt 4 × 120 và 2 × 80, lỗ giắc mặt trước, cửa thoát gió, lỗ cầu đấu J1/J2, cọc PE, giắc 230 V, lỗ trụ P2, lỗ chân giá cầu chì | Lỗ bắt contactor, cuộn cảm, điện trở, tản nhiệt, ray DIN; bù gấp; kiểu ghép góc |
| GC-02 | Nắp trên | Thép mạ kẽm 1,2 mm | Biên dạng, mép gấp, lỗ vít mép, cọc nối đất | Gân tăng cứng, khóa liên động nắp |
| GC-03 | Vách ngăn | Thép mạ kẽm 1,5 mm | Biên dạng, mép gấp, 3 lỗ luồn cáp | Lỗ trụ bo C và bo S (lấy theo file PCB) |
| GC-04 | Giá đỡ cầu chì lưới | Thép mạ kẽm 3 mm | Trải phẳng 318 × 114, 4 đường gấp, 4 lỗ chân | Lỗ bắt đế cầu chì |
| GC-05 | Tấm cách điện dưới giàn tụ | FR-4 hoặc PC chống cháy 2 mm | Biên dạng, 6 lỗ trụ nhựa | — |
| GC-06 | Thanh cái TC4, TC5 (xem mục 9) | Đồng tấm 3 mm mạ thiếc | Hình trải chữ L, hai nếp bẻ bậc, bán kính trong 3 mm, lỗ đầu | Kích thước lấy từ mô hình khối: phải đo lại trên mẫu lắp thật; lỗ Ø9 phía cầu chì chưa đối chiếu bản vẽ Mersen |
| GC-07 | Tản nhiệt | Nhôm 6063 | Đế, mặt cắt cánh, 3 lỗ NTC | Lỗ ren bắt mô-đun |

## 4. Hai xung đột bố trí phát hiện khi vẽ, đã sửa trong mô hình 3D

1. **Cọc nối đất PE trùng mép dưới cửa thoát gió** ở mặt sau. Đã dời cọc sang trái, giữa cầu đấu lưới J1 và cửa thoát gió.
2. **Chân phải của giá đỡ cầu chì đè lên chỗ đặt điện trở nạp AC.** Đã dời ba điện trở sang phải 10 mm.

Sau khi sửa: 89 khối, 0 chồng lấn; danh sách cáp 0 lỗi. Hai lỗi này mô hình 3D trước đó không bắt được vì chân giá và lỗ khoét không có trong danh sách khối — tức phép kiểm va chạm chỉ đáng tin với những gì đã được vẽ thành khối.

## 5. Việc còn lại trước khi phát hành cho xưởng

1. Chọn mã thật cho contactor, cuộn cảm, cầu chì, mô-đun, quạt, cầu đấu; cập nhật kích thước và lỗ bắt.
2. Kỹ sư cơ khí: bù gấp, ghép góc, gân tăng cứng, điểm treo/tay cầm cho khối ~102 kg, bản vẽ lắp.
3. Lắp thử bằng mẫu in 3D hoặc bìa cho thanh cái và đường cáp 35 mm².
4. Sơn, nhãn cảnh báo, điểm nối đất từng tấm.

## 6. Cập nhật 13/12/2026 (lần 3)

Bản vẽ cơ khí đã sinh lại theo bố trí mới (`16-ho-so-duyet-co-khi.md`): thân vỏ có thêm 8 lỗ Ø4,5 cho 4 contactor ECK100B và vị trí mới của trụ P2, chân giá cầu chì; tản nhiệt có 6 lỗ M5 bắt mô-đun flow2 (2 lỗ/mô-đun, cách 93 mm — đối chiếu bản vẽ hãng trước khi khoan); thêm GC-08, GC-09. Chữ ở mục 3–5 phía trên còn theo bản cũ ở vài chỗ (số bản vẽ, tên K1).

## 7. Cập nhật 13/12/2026 (lần 4) — khung rack 19 inch

Vỏ đổi sang 440 × 840 × 355 (8U). Bản vẽ cơ khí nay gồm 13 chi tiết (thêm GC-12 tấm đỡ cầu chì DC, GC-13 thanh kẹp cáp pha; GC-06 chỉ còn 2 thanh cái TC4, TC5): GC-01 thân vỏ, GC-02 nắp, GC-03 sàn khoang điều khiển (thay vách ngăn), GC-04 giá cầu chì lưới, GC-05 tấm cách điện dưới tụ, GC-06 thanh cái, GC-07 tản nhiệt 380 × 170 (85 cánh), GC-08 giá Hall, GC-09 tấm cách điện bo R, GC-10 tai rack 8U, GC-11 sàn sau. Lỗ rack trên GC-10 ghi theo trí nhớ về EIA-310 — phải đối chiếu trước khi gia công.

## 8. Cập nhật 13/12/2026 — bản PA-1 (14 bản vẽ)

- **GC-04** nay là nóc kênh gió (tấm sau, đỡ tầng khí cụ); bản giá cầu chì lưới đã bỏ (cầu chì lưới bắt thẳng lên nóc kênh).
- **GC-12** còn 1 tấm đỡ cho 2 cầu chì DC cạnh nhau. **GC-06** hai thanh cái TC4, TC5 tính lại theo vị trí cầu chì mới (cùng dài 310 mm).
- **GC-14** mới: tấm chắn cách điện giữa các bo driver.
- **GC-01** thêm lỗ quạt 60, cửa thoát khoang điện tử ở mặt sau; đáy vỏ là đáy kênh gió nên không khoan lỗ thừa.
- Chưa vẽ: vách dẫn gió hai bên tản nhiệt, ba tấm nóc nhỏ, khung tấm lọc, sàn sau kiểu bản lề.

- **GC-15** (13/12): tấm hướng gió giàn tụ bus — vách chắn có cửa sổ và hầm chữ U trải phẳng, polycarbonate V-0 2 mm. Tổng 15 bản vẽ.

- **GC-16** (13/12): tấm lót cách điện dưới bo P2 và bo S. Tổng 16 bản vẽ. Yêu cầu lắp ráp: `21-yeu-cau-lap-rap.md`.

- **13/12 — D-1:** bo G-A/B/C nay **116 × 99 mm** (dòng 156 × 82 ở bảng trên là bản cũ), 4 lớp, 1,6 mm, hai hàng rãnh phay cách ly. **GC-14** đổi thành tấm cách điện polycarbonate 0,5 mm giữa bo driver và P1 (3 tấm). Bo P1 thêm 12 lỗ trụ nhựa M3 cho bo driver, 5 lỗ đỡ giàn tụ và hầm gió. File sản xuất của bo G và P1 phải xuất lại từ bản mới.
- File sản xuất của bo P1 và ba bo G đã xuất lại từ bản D-1 (13/12).

## 9. Cập nhật 13/12/2026 — hoàn thiện phần thiếu

- **GC-06** vẽ lại: hai thanh cái cắt từ đồng tấm 3 mm theo hình chữ L (TC4: 128,2 × 190,4; TC5: 84,2 × 235,4), mỗi thanh có 2 nếp 90° ngược chiều tạo bậc cao 18,2 mm, nếp ở 40 và 55,8 mm tính từ tâm lỗ Ø6,6. Bán kính trong 3 mm, hệ số K 0,4 là giả định; xưởng chỉnh theo máy. Các số "dài 310 mm" ở mục 8 và trong tài liệu 08 không còn dùng.
- **Chưa vẽ được:** lỗ khoét cổng DC (chưa có bản vẽ Harting Han S 200; trang hãng không cho tải tự động); lỗ bắt linh kiện mua ngoài trên các tấm vỏ.
- **PCB:** hết footprint giữ chỗ trên P1, ba bo driver và bo C (diode DESAT = 2 thân SMA nối tiếp theo datasheet Vishay BYG23T; công tắc địa chỉ = DIP-8 xuyên lỗ chuẩn). Bo P2 không còn rơ-le K2 (K2 ra ray DIN, anh Hoài duyệt 13/12) nên hết footprint giữ chỗ.
- **GC-17 (mới)**: khung giữ tấm lọc bụi chung cho 3 quạt 120; bước lỗ quạt 105 mm và cửa Ø116 là kích thước thông dụng, chưa đối chiếu bản vẽ Sanyo Denki. Bộ bản vẽ nay 17 chi tiết.
- Thứ tự lắp tổng: tài liệu 21 mục 8. Mô-men siết: `bom/oc-vit-lap-rap.csv`. BOM từng bo: `bom/BOM-bo-*.csv`.
- **GC-08 giá đỡ Hall AC nâng 18 mm** (cao độ 161 → 179): khi thêm khối 3D cho 6 cọc bắt cáp trên bo P1 thì thấy đỉnh cọc AC cộng đầu cốt (ước cao 24 mm, chưa có bản vẽ hãng) chỉ cách giá thép nối đất khoảng 2 mm. Sau khi nâng còn khoảng 15 mm; cảm biến Hall cách sàn điều khiển 5,7 mm. Phải đo lại khi có cọc thật; nên bọc chụp cách điện cho đầu cốt.
- Thêm ray DIN 70 mm và contactor K2 trên nóc kênh gió, cạnh giá điện trở (khối 54, 55).

## 10. Lỗ bắt linh kiện mua ngoài trên vỏ: hiện trạng nguồn số liệu (13/12)

Chưa vẽ lỗ nào trong nhóm này, vì chưa có bản vẽ hãng; không vẽ theo trí nhớ để tránh khoan sai.

| Linh kiện | Tấm mang | Cần số liệu gì | Nguồn hiện có |
|---|---|---|---|
| Quạt 80 × 38 và 60 × 25 (Sanyo Denki) | Mặt trước, vách | Bước lỗ, Ø lỗ, Ø cửa gió | Trang hãng không tải được; bước 71,5 / 50 mm là giá trị thông dụng, CHƯA ĐỐI CHIẾU |
| Cổng DC Harting Han S 200 | Mặt sau | Lỗ khoét, 4 lỗ bắt | Chưa có bản vẽ |
| Giắc 230 V Schurter 4304.6020 | Mặt sau | Lỗ khoét | Chưa có bản vẽ |
| Ốc siết cáp M25 | Mặt sau, nóc kênh | Lỗ Ø25,4 (ren M25 × 1,5) | Kích thước ren tiêu chuẩn |
| Điện trở vỏ nhôm HS300 / HS50 | Vách, sàn | Bước 2 hoặc 4 lỗ bắt | Trang Ohmite/Arcol từ chối tải tự động |
| Contactor DC K3/K4, rơ-le xả K6 | Sàn sau | Bước lỗ chân đế | Chưa có bản vẽ |
| Cảm biến Hall LEM LA 205-S | Giá Hall | Bước lỗ chân đế | Có số trong so-lieu-footprint.md, chưa đưa vào bản vẽ GC |
| Đế cầu chì NH / cỡ 30 | Giá cầu chì | Bước bu-lông | Mersen cỡ 30: có datasheet; NH1: chưa |
| Ray DIN 35 × 7,5 | Sàn sau | Lỗ M5 bước tự chọn | Không cần bản vẽ hãng |

Cách làm đề xuất: mua mẫu từng loại, đo trên mẫu, rồi mới khoan (hoặc gia công tấm vỏ sau khi có linh kiện trong tay).
