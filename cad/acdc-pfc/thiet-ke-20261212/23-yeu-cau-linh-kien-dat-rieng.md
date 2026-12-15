# 23 — Yêu cầu kỹ thuật cho linh kiện đặt riêng (bản nháp để gửi nhà chế tạo)

> Bản nháp 13/12/2026. Chưa gửi cho ai. Cần kỹ sư điện tử công suất và kỹ sư cơ khí duyệt trước khi gửi. Các giá trị ghi "đề xuất" là do tôi đặt, chưa có tiêu chuẩn hay phép đo đứng sau.

Hai món trong mô-đun AC→DC 50 kW không có mã mua sẵn: cuộn cảm 300 µH và tản nhiệt. Biến áp cách ly 250 kVA nằm ngoài mô-đun, làm bản yêu cầu riêng khi tới tủ phân phối.

## 1. Cuộn cảm phía cầu L (3 cái mỗi mô-đun)

| Mục | Yêu cầu | Nguồn |
|---|---|---|
| Điện cảm | 300 µH ± 10 % ở 100 A | Tài liệu 02 mục 3 |
| Dòng hiệu dụng liên tục | 100 A, 50 Hz (dòng làm việc 72 A ở lưới 400 V, 84 A ở lưới 342 V) | Tính từ 50 kW |
| Dòng gợn | ≤ 29 A đỉnh–đỉnh, tần số 16 kHz và bội | Tài liệu 02 |
| Dòng bão hòa | Điện cảm còn ≥ 70 % (≥ 210 µH) ở 200 A đỉnh | Isat ≥ 200 A theo tài liệu 02; mức 70 % là đề xuất |
| Điện áp | Hai đầu cuộn nằm trên mạng nổi, bus 880 V DC danh định (tối đa khoảng 1000 V trước khi bảo vệ cắt); một đầu nhận xung bậc 440 V, 16 kHz, sườn tới khoảng 10 kV/µs | Thiết kế |
| Thử cách điện cuộn–lõi/vỏ | 4 kV AC, 1 phút (đề xuất, chờ kỹ sư đối chiếu tiêu chuẩn) | Đề xuất |
| Cấp cách điện | H (180 °C), tẩm chân không, phủ chống ẩm | Tài liệu 09 |
| Điện dung ký sinh | Càng thấp càng tốt; ưu tiên quấn một lớp hoặc chia ngăn. Nhà chế tạo báo tần số cộng hưởng riêng | Đề xuất |
| Tổn hao | ≤ 150 W mỗi cuộn ở 84 A + gợn (ngân sách đề xuất; nhà chế tạo báo số tính) | Đề xuất |
| Làm mát | Gió cưỡng bức khoảng 5 m/s, nhiệt độ gió tới 60 °C (gió đã qua tản nhiệt) | Tài liệu 09 |
| Độ tăng nhiệt | Điểm nóng nhất ≤ 150 °C ở điều kiện trên | Đề xuất |
| Kích thước bao | ≤ 150 × 150 × 120 mm (dài × rộng × cao), kể cả đầu dây | Mô hình 3D, khối 7 |
| Khối lượng | ≤ 10 kg | Mô hình 3D |
| Bắt giữ | 4 lỗ M6 ở đế, bước lỗ do nhà chế tạo đề xuất trong bao 150 × 150 | — |
| Đầu ra | 2 dây mềm 35 mm², dài 600 mm, cách điện ≥ 1,8 kV DC, đầu cốt M6 | Danh sách cáp |
| Lõi | Bột sắt-silic, amorphous hoặc nanocrystalline có khe; nhà chế tạo chọn và nêu lý do | — |
| Tiếng ồn | Không có tiếng rít rõ ở 16 kHz khi chạy định mức | Đề xuất |

Nhà chế tạo cần trả lại: đường cong L theo dòng tới 250 A, tổn hao lõi và đồng, bản vẽ kích thước, khối lượng, tần số cộng hưởng, biên bản thử cao áp.

## 2. Tản nhiệt (1 cái mỗi mô-đun)

| Mục | Yêu cầu | Nguồn |
|---|---|---|
| Đế | 380 × 170 × 15 mm, nhôm | Tài liệu 09, bản vẽ GC-07 |
| Cánh | 85 cánh, dày 1,5 mm, khe 3,0 mm, cao 90 mm, chạy dọc chiều 170 mm (chiều gió) | Tài liệu 09 |
| Nhiệt trở đế–không khí | ≤ 0,025 K/W ở 0,19 m³/s | Mô hình trong tài liệu 09, chưa đo |
| Nhiệt phải tản | 1266 W từ 3 mô-đun, mỗi mô-đun đế 107 × 47 mm, đặt cách nhau 122 mm theo chiều 380 | Tài liệu 05 và 09 |
| Sụt áp gió | Nhà chế tạo báo ở 0,19 m³/s (ước của tôi: khoảng 150–250 Pa cả kênh) | Ước lượng |
| Mặt lắp mô-đun | Phẳng ≤ 0,05 mm trên 100 mm, nhám Ra ≤ 1,6 µm; không anod ở vùng lắp mô-đun | Đề xuất; phải đối chiếu hướng dẫn lắp của hãng mô-đun |
| Lỗ ren | Theo GC-07: 2 lỗ ren cho mỗi mô-đun, bước 93 mm (lỗ trên mô-đun Ø5,5 theo bản vẽ hãng; **cỡ ren M4 hay M5 chưa chốt — theo hướng dẫn lắp của Vincotech, chưa đọc**), lỗ M4 cho 3 NTC, lỗ bắt vào thân vỏ | GC-07 |
| Công nghệ | Cánh ép (bonded), cắt gọt (skived) hoặc hàn; nhôm đùn thường không làm được khe 3 mm cao 90 mm | Nhận định của tôi |
| Khối lượng | Khoảng 9 kg | Mô hình 3D |

Nhà chế tạo cần trả lại: đường cong nhiệt trở và sụt áp theo lưu lượng, bản vẽ, vật liệu, độ phẳng đo được.

## 3. Biến áp cách ly 50 Hz (ngoài mô-đun)

Hai cách mua, anh Hoài chưa chốt: một biến áp 63 kVA cho mỗi mô-đun, hoặc một biến áp 250 kVA có 4 cuộn thứ cấp cho cụm 4 mô-đun. Bảng dưới ghi cho một cuộn thứ cấp.

| Mục | Yêu cầu | Nguồn |
|---|---|---|
| Loại | Biến áp cách ly 3 pha kiểu khô, sơ cấp và thứ cấp tách rời, không tự ngẫu | Tài liệu 02 mục 4 |
| Công suất | 63 kVA liên tục cho mỗi thứ cấp (mô-đun kéo tới 85 A ≈ 50,4 kVA lúc lưới thấp), làm việc hai chiều | Tài liệu 02 |
| Điện áp | Sơ cấp 380/400 V ±10 %, 50 Hz; thứ cấp 400 V | Tài liệu 02 |
| Điện áp ngắn mạch uk | 4–6 %; nhà chế tạo báo giá trị thật và điện cảm rò mỗi pha | Đã mô phỏng ổn định với 4, 6, 8 % |
| Thứ cấp | Để nổi, không nối đất trung tính (mạng IT); nếu nhiều thứ cấp thì tách rời nhau | Tài liệu 02 |
| Màn chắn tĩnh điện | Có, giữa sơ cấp và thứ cấp, nối đất | Tài liệu 02 |
| Cách điện thứ cấp–đất và thứ cấp–sơ cấp | Thứ cấp mang điện áp đồng pha của bus 880 V DC (tối đa khoảng 1000 V); mức thử do kỹ sư đối chiếu tiêu chuẩn | **Chưa chốt** |
| Sóng hài | Dòng có gợn 16 kHz nhỏ (THD dòng < 1 % theo mô phỏng); nhà chế tạo xác nhận không cần hệ số K | Mô phỏng tài liệu 03 |
| Cảm biến nhiệt | PT100 hoặc tiếp điểm nhiệt mỗi cuộn, đưa ra cầu đấu | Đề xuất |
| Tổn hao | Nhà chế tạo báo tổn hao không tải và có tải (ước của tôi: khoảng 2 % ở định mức) | Ước lượng |
| Vỏ, làm mát | IP23 hoặc đặt trong tủ; làm mát tự nhiên, môi trường tới 45 °C | Đề xuất |

Nhà chế tạo cần trả lại: uk và điện cảm rò đo được, tổn hao, kích thước, khối lượng (ước 300–400 kg cho 63 kVA), biên bản thử cao áp.

## 4. Thông tin kèm theo khi xin báo giá

| Mục | Cuộn cảm 300 µH | Tản nhiệt | Biến áp |
|---|---|---|---|
| Số lượng mẫu thử | 3 (một mô-đun) + 1 dự phòng | 1 + 1 dự phòng | 1 |
| Số lượng loạt đầu | 12 (bốn mô-đun) | 4 | 4 × 63 kVA hoặc 1 × 250 kVA |
| Bản vẽ gửi kèm | Bao kích thước ở mục 1 (chưa có bản vẽ riêng) | GC-07 (bản nháp) | Không có |
| Điều cần nhà chế tạo báo | Giá mẫu và giá loạt, thời gian giao, phí khuôn/gá nếu có, các số liệu "trả lại" ở từng mục | Như bên | Như bên |

Giá, hợp đồng và thanh toán do anh Hoài quyết. Chưa liên hệ nhà chế tạo nào: chưa có tên và địa chỉ.

## 5. Chưa đủ để gửi

- Chưa có kỹ sư duyệt các giá trị "đề xuất".
- Mức thử cao áp và khe cách điện của cuộn cảm phụ thuộc quyết định về tiêu chuẩn áp dụng cho mạng nổi (bus 880 V).
- Tổn hao cuộn cảm hiện chỉ có ngân sách gộp (cuộn cảm, tụ và phần còn lại 615–775 W); chưa tách riêng.
- Bản vẽ GC-07 là bản nháp từ mô hình khối.
