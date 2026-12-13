# 09 — Làm mát, điều khiển quạt và cách điện

Bản nháp 13/12/2026. **Tính bằng mô hình giải tích, không phải mô phỏng luồng khí; thông số quạt, tản nhiệt và mô-đun là giả định điển hình.** Sai số ước ±30–40 %. Cần kỹ sư duyệt và phải đo trên mẫu thật. Các con số khoảng cách cách điện lấy theo trí nhớ về IEC 62477-1 / IEC 60664-1, chưa tra bảng gốc.

## 1. Kết luận

| Hạng mục | Kết luận |
|---|---|
| Tản nhiệt | Đạt yêu cầu ≤ 0,03 K/W **nếu dùng tản nhiệt cánh dày đặc** (98 cánh 1,5 mm, khe 3 mm, cao 90 mm, đế 440 × 140 × 15 mm): mô hình cho 0,023 K/W. Tản nhiệt đùn thông thường (khe 6 mm) chỉ được ~0,037 K/W, không đủ. Loại cánh dày đặc phải là cánh ghép hoặc cánh xẻ, không đùn được. |
| Nhiệt độ ở trường hợp xấu nhất (50 kW, lưới 342 V, môi trường 45 °C) | Đế tản nhiệt ~74 °C, mối nối IGBT ~102 °C (giới hạn thiết kế 125 °C). Nếu mô hình lạc quan 40 % thì đế ~86 °C, mối nối ~114 °C, vẫn trong giới hạn. |
| Quạt cho tản nhiệt | 4 quạt 120 × 38 mm là đủ và có dư: mô hình cho ~0,25 m³/s tại ~115 Pa. Hỏng 1 quạt chỉ làm mối nối nóng thêm ~2 K theo mô hình (chưa kể gió chạy ngược qua quạt chết). |
| **Tầng trên (giàn tụ bus, bo driver) chưa có gió** | Khoảng 200–250 W tỏa ra phía trên bo P1 mà chỉ có đối lưu tự nhiên trong khoang kín: ước nóng thêm hơn 50 K, không chấp nhận được với tụ điện phân. **Đề xuất thêm 2 quạt 80 × 25 mm ở mặt trước cho tầng trên** (đã đưa vào mô hình 3D, khối 34). |
| Mạch quạt trên bo C | **Không đủ cho 4–6 quạt**: MOSFET 3 A và cầu chì chung 5 A, trong khi các quạt ăn tổng ~5 A. Cách dùng được ngay mà không sửa bo C: quạt 4 dây lấy điện thẳng từ nguồn phụ, bo C chỉ điều tốc (mục 4). |
| Nguồn phụ 24 V | 150 W là thiếu: quạt ~125 W + cuộn contactor ~25 W + bo C và driver ~40 W ≈ 190 W. Đề xuất nguồn **240 W**. |
| Cách điện | Các khoảng cách trên PCB đủ cho điện áp tới đất ≤ 630 V. Nếu một cực bus có thể nằm ở 1100 V so với đất lâu dài thì khe 14 mm giữa cao áp và hạ áp **không đủ** cho cách điện tăng cường. Việc này phụ thuộc quyết định về vị trí cách ly với pack, hiện chưa chốt (mục 6). |

## 2. File

| File | Nội dung |
|---|---|
| `tinh_nhiet.py` | Mô hình tính: tản nhiệt cánh phẳng, điểm làm việc của quạt, độ nhạy, bảng theo tốc độ quạt |
| `ket-qua-nhiet.txt` | Kết quả in ra của mô hình |
| `bang-toc-do-quat.csv` | Lưu lượng, trở nhiệt, tải cho phép theo tốc độ quạt |

## 3. Tính nhiệt

Nguồn nhiệt (từ tài liệu 05): 3 mô-đun NPC 1057 W ở lưới 400 V, 1266 W ở lưới 342 V; cuộn cảm, tụ và phần còn lại 615–775 W.

**Quét khe cánh** (cánh 1,5 mm, cao 90 mm, 4 quạt 100 %):

| Khe cánh | Số cánh | Lưu lượng | Vận tốc trong khe | Trở nhiệt đế → gió |
|---|---|---|---|---|
| 2,0 mm | 126 | 0,206 m³/s | 7,8 m/s | 0,020 K/W |
| **3,0 mm** | **98** | **0,246 m³/s** | **8,0 m/s** | **0,023 K/W** |
| 4,0 mm | 80 | 0,257 m³/s | 7,7 m/s | 0,028 K/W |
| 6,0 mm | 59 | 0,267 m³/s | 7,2 m/s | 0,037 K/W |

Chọn khe 3 mm: gần tối ưu mà còn chỗ cho bụi. Hiệu suất cánh chỉ 0,63 vì cánh cao và mỏng; cánh dày 2 mm sẽ tốt hơn nếu nhà cung cấp làm được.

**Độ nhạy** (lưới 342 V, 45 °C, nhiệt độ mối nối IGBT):

| Trường hợp | Đế tản nhiệt | Mối nối IGBT |
|---|---|---|
| Cơ sở | 74 °C | 102 °C |
| Quạt yếu hơn giả định 20 % | 76 °C | 104 °C |
| Không có tấm dẫn gió (40 % gió đi vòng) | 78 °C | 106 °C |
| Lọc bụi bẩn (tổn thất ngoài tản nhiệt gấp đôi) | 76 °C | 104 °C |
| Hỏng 1 trong 4 quạt | 76 °C | 104 °C |

Kết quả ít nhạy với lưu lượng vì ở vận tốc này hệ số truyền nhiệt chỉ tăng theo căn bậc hai của vận tốc. Điều đó cũng có nghĩa: phần lớn thời gian quạt không cần chạy hết tốc độ.

**Chưa tính được:** phân bố gió không đều giữa ba mô-đun; nhiệt trải trong đế (tôi lấy cố định 0,004 K/W); lớp keo tản nhiệt thực tế; gió chạy ngược qua quạt chết; nhiệt độ cuộn cảm và tụ bus.

## 4. Quạt và mạch điều khiển quạt

**Phần cứng đề xuất (không phải sửa bo C):**

- Dùng **quạt 4 dây** (nguồn, mát, điều tốc PWM, báo tốc độ): 4 quạt 120 × 38 mm cho tản nhiệt, 2 quạt 80 × 25 mm cho tầng trên.
- Quạt lấy 24 V **thẳng từ nguồn phụ qua cầu chì riêng 8 A**, không qua bo C. Chân J8.1 để trống.
- Chân J8.2 (cực máng của MOSFET Q19) nối vào dây điều tốc của cả 6 quạt. MOSFET dẫn = dây bị kéo xuống = quạt chậm; MOSFET tắt hoặc đứt dây = quạt chạy 100 %. Như vậy **bo C chết thì quạt tự chạy hết tốc**.
- Chân J8.3 nhận xung báo tốc độ của quạt số 1. Năm quạt còn lại không được giám sát trực tiếp.

**Hệ quả cho firmware** (do phiên firmware quyết, tôi không sửa `5-firmware`): mức PWM bị đảo so với cách hiểu thông thường — tốc độ quạt = 1 − (độ rộng xung của Q19). Tần số 25 kHz đang dùng là đúng cho quạt 4 dây.

**Cần sửa ở bản bo C sau:** thêm đầu vào báo tốc độ cho từng quạt (ít nhất 4), và bỏ đường +24 V quạt khỏi cầu chì chung F6.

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

Theo mô hình, ở môi trường 30 °C quạt chỉ cần ~50 % để mang đủ tải, lúc đó 4 quạt ăn ~14 W thay vì ~112 W.

**Bảo vệ nhiệt:**

| Sự kiện | Ngưỡng | Hành động |
|---|---|---|
| Đế tản nhiệt nóng | 80 °C (giá trị firmware đang dùng) | Giảm dần công suất về 50 % |
| Đế tản nhiệt quá nóng | 90 °C trong 2 s | Cắt. Ở 90 °C mối nối ~118 °C |
| Quạt số 1 chậm | Dưới 60 % tốc độ mong đợi trong 5 s, khi lệnh ≥ 40 % | Cảnh báo, ép 100 %, giảm công suất còn 70 % |
| Lệch nhiệt giữa 3 NTC | Hơn 12 K trong 30 s | Cảnh báo "gió không đều" — cách gián tiếp để bắt quạt 2–4 hỏng |
| NTC hở hoặc chập | — | Quạt 100 %, báo lỗi |

Ngưỡng 80/90 °C đang đặt là an toàn. Mô hình dự báo đế ~74 °C ở trường hợp xấu nhất nên còn cách ngưỡng giảm công suất 6 K; nếu đo thật thấy đế nóng hơn thì máy sẽ tự giảm công suất ở góc xấu nhất chứ không hỏng. Chỉ nên nới ngưỡng sau khi đo.

## 5. Bố trí linh kiện nhìn từ phía làm mát

| Vùng | Nhận xét |
|---|---|
| Khoang gió dưới | Hợp lý: quạt → tản nhiệt (bán dẫn nhận gió mát nhất) → ba cuộn 300 µH → cửa thoát. **Bắt buộc có tấm dẫn gió** bịt khe giữa tản nhiệt và vách, nếu không ~40 % gió đi vòng. Cuộn cảm nhận gió ~50 °C: dùng cách điện cấp H. |
| Tầng trên (bo P1, tụ bus, bo driver) | **Chưa đạt.** ~200–250 W không có gió. Đề xuất 2 quạt 80 mm ở mặt trước thổi dọc mặt trên bo P1 ra cửa thoát phía sau; cần ~0,02 m³/s để giữ gió nóng thêm dưới 10 K. Tụ điện phân mất nửa tuổi thọ mỗi 10 K. |
| Khoang điều khiển | Bo C + nguồn phụ ~40–50 W, chưa có lỗ thông gió. Cần khe thoáng trên nắp hoặc lấy một phần gió tầng trên. Nếu nguồn phụ có quạt riêng thì phải có lối gió vào/ra cho nó. |
| Khoang sau | **Đã xử lý 13/12:** ba cuộn 50 µH đã bỏ (điện cảm rò biến áp thay thế), bo P2 không còn nằm trên nguồn nhiệt. Điện trở dập 3 × ~12 W bắt đáy vỏ: ổn. Điện trở xả và nạp chỉ làm việc vài giây. |
| Bo S | Tỏa ~3 W, đứng trên vách phía khoang lực: ổn. |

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
3. Đổi nguồn phụ lên 240 W (ảnh hưởng mô hình 3D và danh sách cáp).
4. Bản bo C sau: thêm đầu vào báo tốc độ cho từng quạt.
5. Quyết hệ nối đất / vị trí cách ly, rồi mới chốt khe cách điện cao áp–hạ áp.
6. Xét lại chỗ đặt bo P2 để tránh nhiệt cuộn cảm.

## Cập nhật 13/12/2026 — khung rack 19 inch

Tản nhiệt thu còn 380 × 140 (85 cánh, khe 3 mm), 3 quạt 120 × 38 thay vì 4. Chạy lại `tinh_nhiet.py` (cùng giả định quạt và mô-đun): lưu lượng 0,191 m³/s (trước 0,246), Rth 0,0272 K/W (trước 0,0232); lưới 342 V ở 45 °C: đế 79 °C, Tj IGBT 107 °C (trước 74 / 102). Hỏng một quạt: đế 83 °C, Tj 111 °C. Các con số phía trên tài liệu này là của bản 4 quạt. Chưa tính: khoang điều khiển tầng trên (không có gió cưỡng bức), 2 quạt 80 mm tầng giữa.
