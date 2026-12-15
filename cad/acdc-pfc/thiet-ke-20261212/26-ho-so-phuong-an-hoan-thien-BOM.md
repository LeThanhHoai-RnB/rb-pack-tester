# 26 — Các lựa chọn cần anh Hoài duyệt khi hoàn thiện BOM

Bản nháp 13/12/2026. Sau lượt này BOM-TONG không còn dòng "CHUA CHON" (trước: 147). Phần lớn là mã thông dụng tôi tự chọn, ghi "tương đương được" và **chưa đối chiếu datasheet**. Tám mục dưới đây ảnh hưởng thiết kế nên chưa tự chốt.

| # | Mục | Phương án | Đề xuất và lý do |
|---|---|---|---|
| 1 | Rơ-le nạp mềm K2 | **1-A** dùng contactor Siemens 3RT2018-1BB41 gắn ray DIN (mã đã duyệt, đã đối chiếu datasheet); bo P2 bỏ vị trí rơ-le, thêm 2 cầu đấu 3 cực · **1-B** giữ K2 trên bo P2, chọn 3 rơ-le hàn bo 1 cực 16 A / 440 VAC (chưa có mã) | **1-A.** Hiện BOM ghi contactor ray DIN nhưng bo P2 vẫn vẽ một rơ-le hàn bo giữ chỗ: hai thứ không khớp nhau. 1-A dùng mã đã kiểm, chỉ phải sửa bo P2 |
| 2 | Giắc dây–bo có khóa bước 3,0 mm (11 vị trí trên bo C, 1 trên P2) | **2-A** Würth WR-MPC3 (đã duyệt ở hồ sơ 24; trang hãng chặn tải nên chưa có bản vẽ) · **2-B** Molex Micro-Fit 3.0 họ 43650 (8,5 A), cùng bước chân | **2-B nếu tải được bản vẽ Molex**, vì cần bản vẽ gốc để chốt footprint. Hai họ ghép cơ khí được với nhau theo hãng Würth |
| 3 | Cáp dẹt bo C ↔ ba bo driver và bo S (đầu IDC) | **3-A** cáp dẹt thường bước 1,27 mm · **3-B** cáp dẹt xoắn đôi, mỗi tín hiệu xoắn với dây đất · **3-C** cáp dẹt có bọc | **3-B.** Danh sách cáp cũ ghi "cáp đôi xoắn có bọc" nhưng đầu IDC chỉ bấm được cáp dẹt; 3-B giữ được việc xoắn đôi. Dài không quá 0,5 m |
| 4 | Dây đo cao áp (9 m) | **4-A** dây silicone cao áp ≥ 3 kV, 0,5 mm² (chưa có mã) · **4-B** cáp H1Z2Z2-K 1 × 1,5 mm² (1,5 kV DC, cách điện kép, tiêu chuẩn EN 50618) | **4-B.** Có tiêu chuẩn rõ, dễ mua, giắc MKDS 5 HV nhận được. To hơn mức cần về dòng nhưng không sao |
| 5 | Điện trở tải Hall 10 Ω 0,1 % | **5-A** Vishay TNPW1210, 0,33 W, giữ footprint · **5-B** cỡ 2512, 0,5–1 W, đổi footprint | **5-A.** Tiêu tán thật 56 mW ở 150 A, 0,23 W ở 300 A (chỉ thoáng qua) |
| 6 | Tụ 22 µF 25 V trên bo C (5 cái) | **6-A** X5R cỡ 1206, giữ footprint · **6-B** X7R cỡ 1210, đổi footprint | **6-A.** Khoang điều khiển dưới 85 °C |
| 7 | Công tắc địa chỉ DIP 4 | **7-A** loại xuyên lỗ chân DIP-8 chuẩn (Grayhill 76SB04T hoặc tương đương) · **7-B** giữ Würth 418121270804 dán bề mặt (chưa có bản vẽ) | **7-A.** Đã vẽ footprint DIP-8 chuẩn trên bo C để hết footprint giữ chỗ; đổi lại được nếu anh chọn 7-B |
| 8 | Ray đỡ rack | Chưa đề xuất mã | Cần anh cho biết hãng và độ sâu tủ rack của trạm |

## Chưa chọn được, và vì sao

- **Bộ giám sát cách điện, thanh cái bus DC chung:** nằm ngoài mô-đun, chưa thiết kế.
- **Lõi lọc đồng pha ở cổng DC:** phụ thuộc tầng DC/DC phía sau, chưa tính.
- **Biến áp, cuộn cảm, tản nhiệt:** hàng đặt riêng, chưa có nhà chế tạo (hồ sơ 23).

## Mã ghi theo trí nhớ, phải kiểm khi đặt hàng

Mã đặt hàng đầy đủ của điện trở Vishay PR02 và TNPW, tụ Murata GRM, điện trở Panasonic ERA / Yageo RC, phích Phoenix MSTB, đầu cốt Klauke, keo Dow, lõi ferit kẹp Würth. Các mã này đúng họ và đúng giá trị nhưng tôi chưa mở datasheet để kiểm hậu tố đóng gói.


## Quyết định (13/12/2026)

Anh Hoài duyệt theo đề xuất (nguyên văn: "Duyệt theo đề xuất"): 1-A, 2-B, 3-B, 4-B, 5-A, 6-A, 7-A. Mục 8 (ray rack) vẫn mở, cần hãng và độ sâu tủ rack.

- **1-A đã làm:** K2 là contactor Siemens 3RT2018-1BB41 trên ray DIN (khối 54, 55 trong mô hình 3D, 0 va chạm). Bo P2 bỏ rơ-le, bỏ giắc X13 và X16 (giữ số các giắc khác), còn 27 linh kiện, DRC 0/0, hết footprint giữ chỗ. Dây: W15 K2 → điện trở nạp, W15B cầu chì nhánh → K2, W45 cuộn K2 từ cầu đấu XT1.
- **2-B có điều kiện:** BOM ghi Molex Micro-Fit 3.0 họ 43650, Würth WR-MPC3 là tương đương. **Chưa lấy được bản vẽ Molex** (trang hãng không trả file khi tải tự động) nên footprint trên bo vẫn vẽ theo bước 3,0 mm, chưa đối chiếu bản vẽ hãng.
- **3-B, 4-B, 5-A, 6-A, 7-A:** đã ghi vào BOM. Mã cáp dẹt xoắn đôi 3M họ 1700 ghi theo trí nhớ, phải kiểm khi đặt.
- **Thời gian tác động của K2** (datasheet Siemens 3RT2018-1BB41): đóng 30–100 ms, nhả 7–13 ms, hồ quang 10–15 ms. Đã báo phiên firmware để đặt thời gian chờ.
- **Bản vẽ Molex và Harting:** thử lại 13/12, trang Molex ngắt kết nối với công cụ tải tự động, địa chỉ Harting không tồn tại. Không vòng qua. Cần người tải tay từ trang hãng, hoặc dùng mẫu thật để đo.
