# 12 — Bộ file gia công (mức nháp)

Bản nháp 13/12/2026. **Không phát hành cho xưởng.** Đây là bộ file để kỹ sư cơ khí và kỹ sư điện soát, và để xin báo giá sơ bộ. Lý do chưa dùng sản xuất được: footprint trên PCB là hình giữ chỗ, chưa chọn mã linh kiện; kích thước contactor, cuộn cảm, cầu chì, mô-đun trong vỏ là ước lượng.

## 1. Có gì trong thư mục này

| Thư mục / file | Nội dung |
|---|---|
| `pcb/<tên bo>/` | Cho từng bo trong 7 bo: Gerber các lớp, file khoan (lỗ mạ và không mạ riêng) kèm bản đồ khoan PDF, file tọa độ linh kiện, thống kê bo |
| `co-khi/GC-01 … GC-07` | 7 bản vẽ chi tiết, mỗi bản có PNG (xem), SVG và DXF (lớp CAT = cắt, GAP = đường gấp, THAM_KHAO = không gia công) |
| `co-khi/danh-muc-chi-tiet.csv` | Danh mục chi tiết, vật liệu, số lượng |

Sinh lại bản vẽ cơ khí: `python tools/gen_gia_cong.py` (lấy kích thước từ `4-vo/vo_data.py`).

## 2. PCB

| Bo | Kích thước | Lớp đồng | Dày | Ghi chú đặt hàng (đề xuất) |
|---|---|---|---|---|
| P1 công suất | 460 × 385 | 4 | 2,4 mm | Đồng dày (đề xuất 105 µm lớp ngoài); FR-4 Tg ≥ 170, CTI ≥ 400 (đề xuất, vì 1100 V) |
| P2 lọc lưới | 325 × 170 | 2 | 1,6 mm | Đồng 70 µm; CTI ≥ 400 |
| S đo áp | 170 × 104 | 4 | 1,6 mm | CTI ≥ 400; phủ bảo vệ phía cao áp |
| G-A, G-B, G-C driver | 120 × 82 | 4 | 1,6 mm | Ba bo giống nhau về mạch, khác file |
| C điều khiển | 220 × 160 | 4 | 1,6 mm | Tiêu chuẩn |

Trạng thái: cả 7 bo qua kiểm luật (DRC) 0 vi phạm, 0 chân chưa nối tại thời điểm xuất. Trước khi đặt PCB thật còn phải: thay footprint giữ chỗ bằng footprint theo datasheet, tính bề rộng dây theo dòng, nới khe cách điện cao áp–hạ áp (xem `7-lam-mat/09`, mục 6), đưa cầu chì dây đo lên bo P1/P2, và soát lại độ dày đồng. Số lớp và độ dày đồng của P1 cần kiểm trong file trước khi báo giá.

## 3. Chi tiết cơ khí

| Bản vẽ | Chi tiết | Vật liệu | Đã vẽ | Chưa vẽ |
|---|---|---|---|---|
| GC-01 | Thân vỏ (đáy + 4 thành), trải phẳng | Thép mạ kẽm 1,5 mm | Biên dạng, lỗ quạt 4 × 120 và 2 × 80, lỗ giắc mặt trước, cửa thoát gió, lỗ cầu đấu J1/J2, cọc PE, giắc 230 V, lỗ trụ P2, lỗ chân giá cầu chì | Lỗ bắt contactor, cuộn cảm, điện trở, tản nhiệt, ray DIN; bù gấp; kiểu ghép góc |
| GC-02 | Nắp trên | Thép mạ kẽm 1,2 mm | Biên dạng, mép gấp, lỗ vít mép, cọc nối đất | Gân tăng cứng, khóa liên động nắp |
| GC-03 | Vách ngăn | Thép mạ kẽm 1,5 mm | Biên dạng, mép gấp, 3 lỗ luồn cáp | Lỗ trụ bo C và bo S (lấy theo file PCB) |
| GC-04 | Giá đỡ cầu chì lưới | Thép mạ kẽm 3 mm | Trải phẳng 318 × 114, 4 đường gấp, 4 lỗ chân | Lỗ bắt đế cầu chì |
| GC-05 | Tấm cách điện dưới giàn tụ | FR-4 hoặc PC chống cháy 2 mm | Biên dạng, 6 lỗ trụ nhựa | — |
| GC-06 | Thanh cái TC1–TC7 | Đồng 3 mm mạ thiếc | Chiều dài trải ước lượng, bề rộng, lỗ đầu | **Vị trí uốn và chiều dài chính xác** — phải đo khi lắp thử |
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
