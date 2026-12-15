# 28 — Bộ hồ sơ cho kỹ sư điện tử công suất và kỹ sư cơ khí duyệt

Bản nháp 13/12/2026. **Chưa ai duyệt.** Toàn bộ thiết kế làm trên máy, chưa có phép đo nào trên phần cứng. Hồ sơ này chỉ nói đọc gì, kiểm gì và ký ở đâu.

## 1. Thứ tự đọc

| # | Tài liệu | Nội dung | Ai đọc |
|---|---|---|---|
| 1 | `TOM-TAT.md` | Hiện trạng và mọi quyết định đã chốt | Cả hai |
| 2 | `00-yeu-cau.md`, `02-thong-so-va-tinh-toan.md` | Yêu cầu, tính toán mạch lực | Điện |
| 3 | `2-mo-phong/03-ket-qua-mo-phong.md` | Mô phỏng vòng kín (Python và ngspice) | Điện |
| 4 | `1-schematic/rb-acdc-schematic.pdf`, `1-schematic/theo-bo/` | Schematic 605 linh kiện, chia 8 bo | Điện |
| 5 | `3-layout/04-layout-va-quy-tac.md`, `9-gia-cong/pcb/` | Quy tắc layout, Gerber 8 bo | Điện |
| 6 | `27-bang-khoang-cach-cach-dien-P1.md` | Hai khoảng cách 3,2 và 5,0 mm cần ký | Điện |
| 7 | `25-ho-so-bon-diem-du-phong-thap.md` | Bốn điểm dự phòng thấp | Điện |
| 8 | `8-emc/` | Ước lượng nhiễu dẫn, kế hoạch đo | Điện |
| 9 | `7-lam-mat/09-lam-mat-quat-cach-dien.md` | Nhiệt, quạt, cách điện | Cả hai |
| 10 | `4-vo/06-vo-thiet-bi.md`, mô hình STEP, `9-gia-cong/co-khi/` | Vỏ 8U, 17 bản vẽ nháp | Cơ khí |
| 11 | `21-yeu-cau-lap-rap.md`, `bom/oc-vit-lap-rap.csv` | Thứ tự lắp, mô-men siết | Cơ khí |
| 12 | `6-dau-noi/` | Sơ đồ đấu nối, 52 cáp | Cả hai |
| 13 | `BOM-TONG.csv`, `bom/BOM-bo-*.csv`, `26-ho-so-phuong-an-hoan-thien-BOM.md` | BOM và các lựa chọn còn mở | Cả hai |
| 14 | `23-yeu-cau-linh-kien-dat-rieng.md` | Cuộn cảm, tản nhiệt, biến áp | Cả hai |
| 15 | `5-firmware/` (phiên khác làm) | Phần mềm điều khiển, chưa chạy trên phần cứng | Điện |

## 2. Danh mục kiểm — kỹ sư điện tử công suất

| # | Việc kiểm | Đạt / Không / Ghi chú |
|---|---|---|
| E1 | Tổn hao và nhiệt độ mối nối mô-đun ở 50 kW, lưới 342 V, môi trường 45 °C (hiện: đế 77 °C, mô hình ±10–13 K) | |
| E2 | Điện áp bus 880 V, ngưỡng mềm 950 V, chốt cứng 977 V (961–992 V); mô-đun 1200 V hai khóa nối tiếp | |
| E3 | Mạch driver: điện trở cổng, DESAT (2 diode 1 kV nối tiếp, thời gian che), nguồn cách ly MGJ1 (0,62 W của 1 W) | |
| E4 | Khóa liên động cứng: PWM_EN_OUTER / INNER, thứ tự tắt khóa ngoài trước khóa trong | |
| E5 | Bộ lọc: 300 µH, tụ lọc, điện trở dập, cộng hưởng với điện cảm rò biến áp 4–8 % | |
| E6 | Nạp mềm AC và DC, xả bus (đang chờ chọn 750 Ω), cầu chì các nhánh | |
| E7 | Cầu chì lưới 125 A hay 160 A; phối hợp với mô-đun khi ngắn mạch (I²t) | |
| E8 | Cách điện: bảng ở hồ sơ 27; khe tăng cường 14 mm; mức thử cao áp | |
| E9 | Mạch đo áp, đo dòng: thang đo, sai số, lọc, bảo vệ đầu vào ADC | |
| E10 | Bo C: nguồn, chân vi điều khiển (đối chiếu với `5-firmware/.../board_config.h`; chân rơ-le, tiếp điểm phụ, LED chưa so từng chân) | |
| E11 | Yêu cầu 15 "mất nguồn điều khiển" **chưa đạt**: K6 là tiếp điểm thường mở nên bus không tự xả khi mất 24 V; phương án ở hồ sơ 29, chờ anh Hoài chọn | |
| E12 | EMC: tụ Y phía lưới có điện trở dập; lọc cổng DC chưa thiết kế | |
| E13 | Bề rộng đường và lớp đồng trên P1 theo dòng (105 µm), độ tăng nhiệt | |
| E14 | Footprint: so từng mã với datasheet (cột "Trạng thái" trong BOM từng bo ghi mã nào đã đối chiếu) | |

## 3. Danh mục kiểm — kỹ sư cơ khí

| # | Việc kiểm | Đạt / Không / Ghi chú |
|---|---|---|
| M1 | Vỏ 440 × 840 × 355 (8U): độ cứng với khối lượng khoảng 106 kg, ray đỡ rack (chưa chọn) | |
| M2 | 17 bản vẽ GC: bù gấp, dung sai, lỗ bắt linh kiện mua ngoài (phần lớn **chưa vẽ**, chờ linh kiện thật) | |
| M3 | Tản nhiệt GC-07: công nghệ cánh, độ phẳng, cỡ ren bắt mô-đun (M4 hay M5 chưa chốt) | |
| M4 | Đường gió kín: lưu lượng 0,19 m³/s, sụt áp, điểm làm việc của 3 quạt 120 | |
| M5 | Thanh cái GC-06: vị trí uốn, bán kính 3 mm, khoảng cách tới vỏ | |
| M6 | Khe cách điện cơ khí: bo P1 tới nóc kênh (tấm 2 mm), bo R, P2, S tới vỏ | |
| M7 | Cổng DC Harting Han S 200: **chưa có bản vẽ hãng**, khối 3D và lỗ khoét là giữ chỗ | |
| M8 | Khung lọc bụi chung GC-17: bước lỗ quạt 105 mm, cửa Ø116 chưa đối chiếu bản vẽ quạt | |
| M9 | Mô-men siết: các dòng ghi "giá trị chung" trong bảng ốc vít | |
| M10 | Thứ tự lắp ở tài liệu 21 mục 8: có lắp được và bảo trì được không | |

## 4. Điểm còn mở

1. Hồ sơ 25 và 26 anh Hoài đã duyệt 13/12 (còn mở: ray rack). Chờ anh chọn: hồ sơ 29 (xả khi mất nguồn điều khiển).
2. Chưa thiết kế: bộ giám sát cách điện, tầng DC/DC, lọc cổng ra pack, bus chung 4 mô-đun.
3. Chưa có nguồn gốc: bảng tiêu chuẩn cách điện (hồ sơ 27); hướng dẫn lắp mô-đun Vincotech; bản vẽ Harting, Würth WR-MPC3 (trang hãng chặn tải tự động).
4. Số liệu theo trí nhớ: nêu ở cuối hồ sơ 26 và cột nguồn trong bảng ốc vít.
5. 85 dòng BOM là mã thông dụng chưa đối chiếu datasheet.
6. Firmware chưa biên dịch cho vi điều khiển thật (chưa được cài trình biên dịch) và chưa chạy trên phần cứng.

## 5. Chữ ký

| Vai trò | Họ tên | Ngày | Kết luận (duyệt / duyệt có điều kiện / không duyệt) |
|---|---|---|---|
| Kỹ sư điện tử công suất | | | |
| Kỹ sư cơ khí | | | |
