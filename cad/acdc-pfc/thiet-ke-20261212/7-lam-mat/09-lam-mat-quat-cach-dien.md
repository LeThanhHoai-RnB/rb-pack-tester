# 09 — Làm mát, điều khiển quạt và cách điện

Bản nháp 13/12/2026. **Tính bằng mô hình giải tích, không phải mô phỏng luồng khí; thông số quạt, tản nhiệt và mô-đun là giả định điển hình.** Sai số ước ±30–40 %. Cần kỹ sư duyệt và phải đo trên mẫu thật. Các con số khoảng cách cách điện lấy theo trí nhớ về IEC 62477-1 / IEC 60664-1, chưa tra bảng gốc.

## 1. Kết luận

Viết lại 13/12/2026 cho bản rack 19 inch (tản nhiệt 380 mm, 3 quạt). Số của bản 4 quạt để trong ngoặc khi cần so.

| Hạng mục | Kết luận |
|---|---|
| Tản nhiệt | Đế **380 × 170** × 15 (dài 170 mm theo chiều gió — anh Hoài duyệt 13/12), 85 cánh 1,5 mm, khe 3 mm, cao 90 mm: mô hình cho **0,025 K/W** (đế 140 mm: 0,027). Phải là cánh ghép hoặc cánh xẻ. |
| Nhiệt độ ở trường hợp xấu nhất (50 kW, lưới 342 V, môi trường 45 °C) | Đế ~76 °C, mối nối IGBT ~104 °C (giới hạn thiết kế 125 °C); cách ngưỡng giảm công suất 80 °C là 4 °C. Nếu mô hình lạc quan 40 % thì đế ~88 °C, mối nối ~116 °C: máy giảm công suất nhưng chưa tới ngưỡng cắt 90 °C. |
| Quạt cho tản nhiệt | 3 quạt 120 × 38 cho ~0,19 m³/s tại ~110 Pa. Hỏng 1 quạt: đế 80 °C, mối nối 108 °C — đúng ngưỡng giảm công suất (chưa kể gió chạy ngược qua quạt chết). |
| Tầng lực (giàn tụ bus, bo driver) | 2 quạt 80 × 25 mm ở mặt trước, như bản trước. |
| Tầng điều khiển và tầng trên phía sau | **Chưa có gió cưỡng bức.** Nguồn phụ và bo C ~40–50 W trên sàn điều khiển; bo P2 và bo S trên sàn sau. Cần khe thoáng trên nắp hoặc trích gió. |
| Mạch quạt trên bo C | Quạt 4 dây lấy điện thẳng từ nguồn phụ, bo C chỉ điều tốc (mục 4). |
| Nguồn phụ 24 V | Đã duyệt 480 W (hồ sơ 15 mục 8). Bớt một quạt 120 mm thì tải giảm khoảng 2 A. |
| Cách điện | Xem mục 6 và các quyết định khe cách điện ở hồ sơ 15. |

## 2. File

| File | Nội dung |
|---|---|
| `tinh_nhiet.py` | Mô hình tính: tản nhiệt cánh phẳng, điểm làm việc của quạt, độ nhạy, bảng theo tốc độ quạt |
| `ket-qua-nhiet.txt` | Kết quả in ra của mô hình |
| `bang-toc-do-quat.csv` | Lưu lượng, trở nhiệt, tải cho phép theo tốc độ quạt |

## 3. Tính nhiệt

Nguồn nhiệt (từ tài liệu 05): 3 mô-đun NPC 1057 W ở lưới 400 V, 1266 W ở lưới 342 V; cuộn cảm, tụ và phần còn lại 615–775 W.

**Quét khe cánh** (đế 380 × 170, cánh 1,5 mm, cao 90 mm, 3 quạt 100 %):

| Khe cánh | Số cánh | Lưu lượng | Vận tốc trong khe | Trở nhiệt đế → gió |
|---|---|---|---|---|
| 2,0 mm | 109 | 0,162 m³/s | 7,1 m/s | 0,021 K/W |
| **3,0 mm** | **85** | **0,188 m³/s** | **7,0 m/s** | **0,025 K/W** |
| 4,0 mm | 69 | 0,203 m³/s | 7,1 m/s | 0,029 K/W |
| 6,0 mm | 51 | 0,211 m³/s | 6,6 m/s | 0,038 K/W |

Giữ khe 3 mm để còn chỗ cho bụi. Hiệu suất cánh 0,66.

**Độ nhạy** (lưới 342 V, 45 °C):

| Trường hợp | Đế tản nhiệt | Mối nối IGBT |
|---|---|---|
| Cơ sở | 76 °C | 104 °C |
| Quạt yếu hơn giả định 20 % | 78 °C | 106 °C |
| Không có tấm dẫn gió (40 % gió đi vòng) | 80 °C | 108 °C |
| Lọc bụi bẩn (tổn thất ngoài tản nhiệt gấp đôi) | 77 °C | 105 °C |
| Hỏng 1 trong 3 quạt | 80 °C | 108 °C |

**Các phương án đã so trước khi chọn** (cùng giả định): đế 140 mm cho 79 / 107 °C; cánh cao 110 mm gần như không lợi; quạt áp cao hơn (0,10 m³/s, 450 Pa) với đế 140 mm cho 77 / 105 °C. Đã chọn đế dài 170 mm. Quạt áp cao hơn vẫn là dự phòng nếu đo thật thấy thiếu.

**Chưa tính được:** phân bố gió không đều giữa ba mô-đun; nhiệt trải trong đế (lấy cố định 0,004 K/W); lớp keo tản nhiệt thực tế; gió chạy ngược qua quạt chết; nhiệt độ cuộn cảm (nay 2 cuộn nối tiếp 1 cuộn theo chiều gió) và tụ bus.

## 4. Quạt và mạch điều khiển quạt

**Phần cứng đề xuất (không phải sửa bo C):**

- Dùng **quạt 4 dây** (nguồn, mát, điều tốc PWM, báo tốc độ): 3 quạt 120 × 38 mm cho tản nhiệt, 2 quạt 80 × 25 mm cho tầng trên.
- Quạt lấy 24 V **thẳng từ nguồn phụ qua cầu chì riêng 8 A**, không qua bo C. Chân J8.1 để trống.
- Chân J8.2 (cực máng của MOSFET Q19) nối vào dây điều tốc của cả 5 quạt. MOSFET dẫn = dây bị kéo xuống = quạt chậm; MOSFET tắt hoặc đứt dây = quạt chạy 100 %. Như vậy **bo C chết thì quạt tự chạy hết tốc**.
- Chân J8.3 nhận xung báo tốc độ của quạt số 1. Bốn quạt còn lại không được giám sát trực tiếp.

**Hệ quả cho firmware** (do phiên firmware quyết, tôi không sửa `5-firmware`): mức PWM bị đảo so với cách hiểu thông thường — tốc độ quạt = 1 − (độ rộng xung của Q19). Tần số 25 kHz đang dùng là đúng cho quạt 4 dây.

**Cần sửa ở bản bo C sau:** thêm đầu vào báo tốc độ cho từng quạt (ít nhất 3), và bỏ đường +24 V quạt khỏi cầu chì chung F6.

**Luật điều khiển đề xuất** (T = nhiệt độ cao nhất trong 3 NTC trên đế tản nhiệt):

| Điều kiện | Tốc độ quạt |
|---|---|
| Không chạy và T < 40 °C | Tắt |
| Vừa bật | 100 % trong 2 s để quạt khởi động chắc chắn |
| T ≤ 45 °C | 30 % |
| 45 °C < T < 65 °C | Tăng tuyến tính từ 30 % lên 100 % |
| T ≥ 65 °C | 100 % |
| Dòng lưới > 70 % định mức | Không thấp hơn 60 %, bất kể T (đón trước khi tải tăng) |
| Sau khi dừng | Chạy tiếp tới khi T < 45 °C, ít nhất 60 s |

Thêm: trễ 3 K khi giảm tốc; tốc độ đổi không quá 10 %/s để tránh tiếng rú.

Theo mô hình, ở môi trường 30 °C quạt chỉ cần ~50 % để mang đủ tải, lúc đó 3 quạt ăn ~10 W thay vì ~84 W.

**Bảo vệ nhiệt:**

| Sự kiện | Ngưỡng | Hành động |
|---|---|---|
| Đế tản nhiệt nóng | 80 °C (giá trị firmware đang dùng) | Giảm dần công suất về 50 % |
| Đế tản nhiệt quá nóng | 90 °C trong 2 s | Cắt. Ở 90 °C mối nối ~118 °C |
| Quạt số 1 chậm | Dưới 60 % tốc độ mong đợi trong 5 s, khi lệnh ≥ 40 % | Cảnh báo, ép 100 %, giảm công suất còn 70 % |
| Lệch nhiệt giữa 3 NTC | Hơn 12 K trong 30 s | Cảnh báo "gió không đều" — cách gián tiếp để bắt quạt 2–3 hỏng |
| NTC hở hoặc chập | — | Quạt 100 %, báo lỗi |

Ngưỡng 80/90 °C đang đặt là an toàn. Mô hình dự báo đế ~76 °C ở trường hợp xấu nhất, cách ngưỡng giảm công suất 4 K. Hỏng một quạt hoặc thiếu tấm dẫn gió thì chạm ngưỡng 80 °C: máy tự giảm công suất chứ không hỏng. Chỉ nên nới ngưỡng sau khi đo.

## 5. Bố trí linh kiện nhìn từ phía làm mát

| Vùng | Nhận xét |
|---|---|
| Tầng gió | Quạt → tản nhiệt → 2 cuộn 300 µH → cuộn thứ ba → cửa thoát. **Bắt buộc có tấm dẫn gió** bịt khe 26 mm hai bên tản nhiệt (bên trái có 3 cáp pha đi qua). Cuộn thứ ba nhận gió đã qua hai cuộn trước, nóng nhất trong ba cuộn: dùng cách điện cấp H và kiểm khi thử. |
| Tầng lực (bo P1, tụ bus, bo driver) | 2 quạt 80 mm thổi dọc mặt trên bo P1. Sàn điều khiển nằm ngay trên nên gió bị kẹp trong khe cao khoảng 100 mm, có lợi cho vận tốc; lối thoát về phía sau đi dưới sàn sau. Chưa tính. |
| Tầng điều khiển | Bo C + nguồn phụ ~40–50 W trong khoang kín phía trên. **Chưa có lối gió.** Cần khe thoáng trên nắp hoặc lỗ trích gió ở mặt trước. |
| Tầng trên phía sau (bo P2, bo S) | P2 tỏa ít; nằm trên sàn thép, phía dưới là cầu chì và cuộn cảm thứ ba. Sàn thép che bớt nhiệt bốc lên. Chưa tính. |
| Khoang sau tầng dưới | Điện trở dập 3 × ~12 W bắt đáy vỏ: ổn. Điện trở xả và nạp chỉ làm việc vài giây. Khoang này chật, gió đi qua bị cản nhiều hơn bản trước; hệ số tổn thất trong mô hình chưa chỉnh theo. |

## 6. Cách điện

**Cập nhật 13/12/2026:** anh Hoài xác nhận cách ly bằng biến áp 50 Hz phía lưới. Khi đó toàn bộ phần lực sau biến áp, bus 1100 V và pack là một mạng nổi (sơ đồ nối đất ở `02`, mục 4). Áp dụng **trường hợp thứ hai** bên dưới: một cực có thể lên 1100 V so với đất, nên khe 14 mm cao áp–hạ áp không đủ cho cách điện tăng cường và phải xử lý ở lần sửa PCB sau (nới khe lên ~25 mm, hoặc phay rãnh kết hợp phủ bảo vệ). Con số 25 mm là theo trí nhớ, phải tra bảng tiêu chuẩn.

| Ranh giới | Điện áp làm việc | Loại cách điện cần | Thực hiện bằng | Khoảng cách / vật liệu trong thiết kế | Trạng thái |
|---|---|---|---|---|---|
| Mạch lực ↔ vỏ, tản nhiệt (PE) | Tới 1100 V DC | Cơ bản | Không khí, tấm ngăn, đế cách điện của mô-đun | ≥ 20 mm không khí; chỗ hẹp có tấm 2 mm | Đế mô-đun phải kiểm theo datasheet |
| Mặt dưới bo P1 ↔ tấm ngăn khoang gió | 1100 V DC | Cơ bản | Tấm cách điện 2 mm (FR-4 hoặc polycarbonate chống cháy) | Khe 10 mm + tấm | Chưa chọn vật liệu; phải chịu ~70 °C lâu dài |
| Mạch lực ↔ mạch điều khiển 24 V, CAN | Tới 1100 V DC | **Tăng cường** | Linh kiện cách ly + khe trên PCB | Khe 14 mm trên bo G, S, P2 | **Phụ thuộc hệ nối đất** — xem dưới |
| – qua driver cổng và nguồn cách ly driver | 550 V lặp lại, xung PWM | Tăng cường | Bộ cách ly driver, DC/DC cách ly ≥ 5 kV | Theo linh kiện | Chưa chọn mã |
| – qua khuếch đại cách ly bo S | Tới 1100 V | Tăng cường | Khuếch đại cách ly, DC/DC cách ly | Theo linh kiện | Chưa chọn mã |
| – qua cảm biến Hall | Tới 1100 V | Tăng cường | Cảm biến vòng kín | Theo linh kiện | Chưa chọn mã |
| – qua cuộn/tiếp điểm K1…K6 | 400 V AC hoặc 1100 V DC | Tăng cường | Contactor, rơ-le | Theo linh kiện | K5, K6 phải là rơ-le cao áp có cách điện cuộn–tiếp điểm tăng cường |
| Giữa các cực bus, giữa các pha | 550–1100 V | Chức năng | Khe trên PCB | 4 / 6,3 / 12,5 mm theo cặp điện áp | DRC 0 vi phạm theo các luật này |
| Dây tín hiệu ↔ dây lực | Tới 1100 V | Tăng cường (dây tín hiệu là mạch chạm được) | Đi tách đường, máng riêng | Ba tuyến riêng (tài liệu 07) | Chưa có máng dây trong 3D |
| NTC ↔ đế tản nhiệt | Đế nối đất | — | NTC đầu cốt cách điện | — | Ổn |

**Điểm phụ thuộc hệ nối đất.** Đường rò cho cách điện tăng cường ước bằng hai lần cách điện cơ bản. Với mức bẩn 2 và vật liệu PCB thông thường, cơ bản khoảng 6,3 mm cho 630 V và 12,5 mm cho 1250 V. Vì vậy:

- Nếu điểm giữa bus luôn gần điện thế đất (mỗi cực ±550 V so với đất): tăng cường cần ~12,6 mm → **khe 14 mm hiện có là đủ**.
- Nếu hệ lực nổi so với đất và một cực có thể chạm đất lâu dài (cực kia lên 1100 V so với đất): tăng cường cần ~25 mm → **khe 14 mm không đủ**. Khi đó phải nới khe, phay rãnh, hoặc phủ bảo vệ để hạ mức bẩn, và cần thiết bị giám sát cách điện.

**Vật liệu:**

| Chỗ dùng | Yêu cầu |
|---|---|
| Tấm ngăn dưới bo P1, tấm chắn cạnh vỏ | Dày 2 mm, chống cháy UL 94 V-0, chịu ≥ 105 °C, chỉ số phóng điện bề mặt CTI ≥ 175 (nên ≥ 400) |
| Trụ đỡ phía cao áp của bo S, P1 | Nhựa hoặc sứ, không dùng trụ kim loại trong vùng cao áp |
| Ống bọc thanh cái, dây cao áp | Định mức ≥ 2 kV; dây lấy mẫu silicone ≥ 3 kV |
| Phủ bảo vệ | Phủ phía cao áp của bo S và bo G để chống bụi ẩm |
| Keo tản nhiệt dưới mô-đun | Loại không dẫn điện; đế mô-đun đã cách điện bên trong |

**Thử nghiệm đề xuất** (mức điện áp phải tra lại tiêu chuẩn trước khi thử):

1. Đo điện trở cách điện mạch lực ↔ vỏ ở 1000 V DC, mong đợi ≥ 10 MΩ.
2. Thử chịu điện áp mạch lực ↔ vỏ (cách điện cơ bản) và mạch lực ↔ mạch 24 V (tăng cường), 60 s. Trước khi thử phải tháo MOV, ống phóng khí và tụ Y trên bo P2, nối tắt các cực lực với nhau.
3. Kiểm liên tục nối đất: mọi phần kim loại chạm được ↔ cọc PE ≤ 0,1 Ω.
4. Kiểm xả tụ: bus xuống dưới 60 V trong 5 s sau khi cắt.

## 7. Việc phát sinh

1. Chọn nhà cung cấp tản nhiệt cánh ghép/cánh xẻ và lấy đường cong trở nhiệt thật.
2. Chọn quạt thật, lấy đường cong áp–lưu lượng, chạy lại `tinh_nhiet.py`.
4. Thiết kế lối gió cho tầng điều khiển.
5. Bản bo C sau: thêm đầu vào báo tốc độ cho từng quạt.
