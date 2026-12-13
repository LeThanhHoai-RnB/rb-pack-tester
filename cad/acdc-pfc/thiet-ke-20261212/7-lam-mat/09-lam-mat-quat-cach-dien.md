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

**Cập nhật 13/12/2026:** anh Hoài xác nhận cách ly bằng biến áp 50 Hz phía lưới. Khi đó toàn bộ phần lực sau biến áp, bus 880 V (ngưỡng quá áp 950 V) và pack là một mạng nổi (sơ đồ nối đất ở `02`, mục 4). Một cực có thể lên 880 V so với đất (tới 950 V), xem đoạn "Hệ nối đất" bên dưới.

| Ranh giới | Điện áp làm việc | Loại cách điện cần | Thực hiện bằng | Khoảng cách / vật liệu trong thiết kế | Trạng thái |
|---|---|---|---|---|---|
| Mạch lực ↔ vỏ, tản nhiệt (PE) | Tới 950 V DC | Cơ bản | Không khí, tấm ngăn, đế cách điện của mô-đun | ≥ 20 mm không khí; chỗ hẹp có tấm 2 mm | Đế mô-đun phải kiểm theo datasheet |
| Mặt dưới bo P1 ↔ tấm ngăn khoang gió | Tới 950 V DC | Cơ bản | Tấm cách điện 2 mm (FR-4 hoặc polycarbonate chống cháy) | Khe 10 mm + tấm | Chưa chọn vật liệu; phải chịu ~70 °C lâu dài |
| Mạch lực ↔ mạch điều khiển 24 V, CAN | Tới 950 V DC | **Tăng cường** | Linh kiện cách ly + khe trên PCB | Theo từng bo: xem `3-layout/04-layout-va-quy-tac.md` và các quyết định ở hồ sơ 15 (con số 14 mm của bản đầu không còn áp dụng) | Chờ kỹ sư đối chiếu tiêu chuẩn |
| – qua driver cổng và nguồn cách ly driver | 440 V lặp lại, xung PWM | Tăng cường | Bộ cách ly driver, DC/DC cách ly ≥ 5 kV | Theo linh kiện | Chưa chọn mã |
| – qua khuếch đại cách ly bo S | Tới 950 V | Tăng cường | Khuếch đại cách ly, DC/DC cách ly | Theo linh kiện | Chưa chọn mã |
| – qua cảm biến Hall | Tới 950 V | Tăng cường | Cảm biến vòng kín | Theo linh kiện | Chưa chọn mã |
| – qua cuộn/tiếp điểm K1…K6 | 400 V AC hoặc tới 950 V DC | Tăng cường | Contactor, rơ-le | Theo linh kiện | K5, K6 phải là rơ-le cao áp có cách điện cuộn–tiếp điểm tăng cường |
| Giữa các cực bus, giữa các pha | 440–950 V | Chức năng | Khe trên PCB | Bo P1: 3,2 mm (≤ 630 V) và 5,0 mm (≤ 1000 V) với FR-4 CTI ≥ 600 (anh Hoài duyệt 13/12) | DRC 0 vi phạm; số liệu chờ kỹ sư đối chiếu tiêu chuẩn |
| Dây tín hiệu ↔ dây lực | Tới 950 V | Tăng cường (dây tín hiệu là mạch chạm được) | Đi tách đường, máng riêng | Ba tuyến riêng (tài liệu 07) | Chưa có máng dây trong 3D |
| NTC ↔ đế tản nhiệt | Đế nối đất | — | NTC đầu cốt cách điện | — | Ổn |

**Hệ nối đất.** Đã chốt mạng nổi sau biến áp cách ly, bus 880 V. Khi một cực chạm đất, cực kia nằm ở 880 V so với đất (tới 950 V trước khi bảo vệ quá áp tác động), nên cách điện giữa mạch lực và mạch điều khiển phải tính theo mức này, loại tăng cường, và cần thiết bị giám sát cách điện (chưa thiết kế). Khe trên từng bo và cách xử lý (rãnh phay, phủ bảo vệ, chọn linh kiện cách ly) ghi ở hồ sơ 15 và tài liệu layout; các nhận định cũ về "bus 1100 V" và "khe 14 mm" đã bỏ khỏi mục này.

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

## 6a. Số liệu nhiệt bản PA-1 (13/12/2026)

Kênh gió kín, có lưới lọc thô và 3 cuộn cảm thẳng hàng trong kênh (hệ số cản ngoài tản nhiệt nâng từ 6 lên 9, **giả định**). Lưới 342 V, 50 kW, môi trường 45 °C:

| Trường hợp | Lưu lượng (m³/s) | Đế (°C) | Tj IGBT (°C) |
|---|---|---|---|
| Cơ sở | 0,180 | 77 | 105 |
| Quạt yếu 20 % | 0,157 | 78 | 106 |
| Lọc bẩn (cản gấp đôi) | 0,173 | 77 | 105 |
| Một quạt hỏng | 0,139 | 80 | 108 |

Lưới 400 V: đế 72 °C, Tj 95 °C. Các bảng ở mục 3 là của bản trước kênh kín (0,188 m³/s, 76 / 104 °C).

Khoang điện tử: 2 quạt 80 × 38 + 1 quạt 60 × 25, đều qua tấm lọc G3; ước gió khoang nóng thêm khoảng 12 K so với môi trường. Chưa có đường cong quạt thật nên đây là ước lượng.

## 6b. Bụi, ẩm và bảo trì (bổ sung 13/12/2026)

Bố trí hiện hành **chưa đạt** yêu cầu "gió lớn chỉ chạm nhôm"; phương án sửa ở `18-ho-so-phuong-an-duong-gio-tach-lop.md`, chờ anh Hoài chọn. Các yêu cầu dưới đây áp dụng cho mọi phương án:

| Hạng mục | Yêu cầu |
|---|---|
| Lọc bụi kênh chính | Lưới kim loại hoặc tấm lọc thô trước 3 quạt 120 mm, **tháo được từ mặt trước không cần dụng cụ**. Không dùng lọc mịn ở kênh chính vì mất lưu lượng |
| Lọc bụi khoang điện tử | Tấm lọc cấp G3 hoặc tương đương trước từng quạt nhỏ; khoang giữ áp dương nhẹ |
| Phủ bảo vệ bo | Phủ conformal coating bo G, bo S, vùng cao áp bo P2 và bo R; che giắc và điểm đo khi phủ. Bo P1 phủ vùng chân mô-đun và hàng chân driver |
| Ngưng tụ | Không cấp điện lực khi nhiệt độ đế thấp hơn điểm sương; nếu trạm đặt nơi ẩm, thêm điện trở sấy 20–30 W trong khoang điện tử, chạy khi máy nghỉ. Chưa có trong thiết kế |
| Giám sát quạt | Hiện chỉ đọc tốc độ 1 quạt. Cần đọc đủ 3 quạt 120 mm và các quạt nhỏ: phải sửa bo C hoặc thêm bo gom tín hiệu. Tạm thời dùng lệch nhiệt giữa 3 NTC |
| Báo lọc bẩn | Suy ra từ tốc độ quạt và nhiệt độ đế ở cùng tải; chưa có cảm biến chênh áp |
| Cuộn cảm | Tẩm chân không, cách điện cấp H; nếu nằm trong kênh gió thì thêm lớp phủ chống ẩm |
| Bảo trì định kỳ (đề xuất) | Hàng tháng: xem và giũ lọc. 6 tháng: thay tấm lọc, thổi cánh tản nhiệt và cuộn cảm bằng khí nén khô khi đã cắt điện và xả tụ. Hàng năm: siết lại đầu cốt lực, kiểm quạt, đo cách điện 1000 V |
| Tài liệu bảo trì | Chưa viết |

## 7. Việc phát sinh

1. Chọn nhà cung cấp tản nhiệt cánh ghép/cánh xẻ và lấy đường cong trở nhiệt thật.
2. Chọn quạt thật, lấy đường cong áp–lưu lượng, chạy lại `tinh_nhiet.py`.
4. Thiết kế lối gió cho tầng điều khiển.
5. Bản bo C sau: thêm đầu vào báo tốc độ cho từng quạt.

## 8. Tụ bus: tấm hướng gió, tổn hao, nhiệt độ và tuổi thọ (13/12/2026, thay bản ước đầu)

**Anh Hoài quyết 13/12: thêm tấm hướng gió ngay** ("thêm tấm hướng gió ngay").

### 8.1. Vì sao cần, và tấm hướng gió là gì

Khi dựng tấm này tôi thấy một điểm bản ước đầu bỏ sót: ba bo driver cắm đứng **chắn ngang** đường gió của hai quạt 80 mm, gần hết bề rộng. Gió chỉ lọt qua khe 19 mm giữa đỉnh bo driver và sàn điều khiển, rồi đi tiếp ở độ cao đó, tức **trượt phía trên đỉnh tụ** (đỉnh tụ thấp hơn 36 mm).

Tấm hướng gió (khối 52 trong 3D, bản vẽ GC-15, polycarbonate V-0 2 mm) gồm hai phần:

- **Vách chắn** dựng ngang toàn bề rộng ở ngay trước giàn tụ, từ sát mặt bo lên sát sàn điều khiển, có một cửa sổ 292 × 69 mm ở giữa.
- **Hầm chữ U** úp trên 24 tụ, nối với cửa sổ: nóc cách đỉnh tụ 3,6 mm, hai vách bên cách thân tụ 13,5 mm.

Gió buộc phải chui qua cửa sổ và len giữa các tụ. Kiểm chồng lấn: 114 khối, 0 cặp chồng lấn. Tấm bằng nhựa cách điện nên khe 3,6 mm tới đỉnh tụ không phải khe cách điện; **khe tới các linh kiện cao khác trên bo P1 (tụ film, điện trở cân bằng) chưa kiểm được vì chúng không có trong mô hình khối.**

> **Các mục 8.2–8.4 dưới đây là bản tính đầu (ESR 80 / 24 mΩ từ một bản trích cũ, dòng gợn lấy từ mô phỏng 1100 V). Số chốt nằm ở mục 8.5.**

### 8.2. Số liệu tụ lấy từ datasheet TDK B43544 (dòng 1000 µF 400 V, Ø35 × 70)

| Thông số | Giá trị | Điều kiện |
|---|---|---|
| ESR điển hình | 80 mΩ | 100 Hz, 20 °C |
| ESR điển hình | **24 mΩ** | 300 Hz, 60 °C |
| Tổng trở lớn nhất | 100 mΩ | 10 kHz, 20 °C |
| Dòng gợn cho phép | 10,6 A / 7,91 A / 4,33 A | 100 Hz, ở 60 / 85 / 105 °C |
| Tuổi thọ | > 3000 giờ | 105 °C, điện áp định mức, 4,33 A |

Đường cong ESR theo tần số và hệ số dòng gợn theo tần số trong datasheet là **đồ thị, tôi chưa đọc được thành số**; file PDF không có trên máy và tôi không tải về. Tôi dùng 24 mΩ (300 Hz, 60 °C) làm giá trị khi tụ đã nóng; ESR tụ hóa thường không tăng khi tần số tăng lên 16 kHz, nhưng đây là nhận định chung, chưa đối chiếu đồ thị.

Ghi chú của phiên chính (80 mΩ → khoảng 5 W mỗi tụ) đúng về phép tính nhưng dùng ESR lúc tụ **nguội 20 °C**; khi tụ ấm lên ESR giảm còn khoảng một phần ba. Con số ước cũ 150–200 W cho cả giàn (tài liệu 05) cũng dựa trên ESR nguội và là quá cao.

### 8.3. Kết quả (môi trường 45 °C, có tấm hướng gió, giả định 60 % gió quạt đi qua hầm)

| Trường hợp | Dòng mỗi tụ | ESR | Tổn hao mỗi tụ | Vỏ | Lõi | Tuổi thọ ước |
|---|---|---|---|---|---|---|
| Bình thường | 7,9 A | 24 mΩ | 1,5 W | 55 °C | 58 °C | khoảng 110 000 giờ |
| Dòng gợn cao hơn 25 % | 10 A | 24 mΩ | 2,4 W | 58 °C | 64 °C | khoảng 77 000 giờ |
| Thêm ESR xấu hơn 1,5 lần | 10 A | 36 mΩ | 3,6 W | 62 °C | 71 °C | khoảng 46 000 giờ |
| Như trên, lọc bẩn hoặc quạt yếu | 10 A | 36 mΩ | 3,6 W | 70 °C | 79 °C | khoảng 26 000 giờ |
| Như trên, một quạt 80 hỏng | 10 A | 36 mΩ | 3,6 W | 74 °C | 83 °C | khoảng 20 000 giờ |
| Cận trên: ESR nguội 80 mΩ, một quạt hỏng | 7,9 A | 80 mΩ | 5,0 W | 82 °C | 95 °C | khoảng 9 000 giờ |
| *Không có tấm hướng gió*, trường hợp xấu 10 A / 36 mΩ | 10 A | 36 mΩ | 3,6 W | 75 °C | 84 °C | khoảng 20 000 giờ |

Tổn hao cả giàn tụ: khoảng 36 W (bình thường) tới 86 W (trường hợp xấu), không phải 150–200 W.

### 8.4. Kết luận: **ĐẠT**, có điều kiện

- Lõi tụ 58–71 °C khi quạt bình thường, dưới 85 °C trong mọi trường hợp xấu hợp lý; giới hạn là 105 °C. Dòng gợn 7,9–10 A nằm trong mức datasheet cho phép ở nhiệt độ gió quanh tụ (10,6 A ở 60 °C).
- Tấm hướng gió giảm lõi khoảng 13 °C ở trường hợp xấu và tăng tuổi thọ ước hơn hai lần.
- Không cần các phương án dự phòng (thêm quạt, bo tụ riêng, tăng số chuỗi, tụ màng) về mặt nhiệt.

Điều kiện và phần chưa xác minh:

1. **Dòng gợn 7,9 A mỗi tụ là từ mô phỏng ở bus 1100 V**; ở bus 880 V dòng DC tăng 25 % nên tôi tính thêm mức 10 A, nhưng chưa trích lại từ mô phỏng 880 V.
2. ESR ở 16 kHz chưa đọc từ đồ thị; trở nhiệt lõi–vỏ 2,5 K/W là giả định.
3. Tuổi thọ tính bằng quy tắc "giảm 10 K thì gấp đôi", **không phải công cụ AlCap của TDK**; chưa tính phần lợi do tụ chỉ chịu 220 V trên định mức 400 V.
4. Tỉ lệ 60 % gió qua hầm và lưu lượng quạt 80 × 38 qua tấm lọc là ước lượng; sụt áp qua hầm ước 15 Pa.
5. Mô hình không tính nhiệt truyền qua chân tụ xuống mặt phẳng đồng (có lợi) và nhiệt bức xạ từ sàn điều khiển.

### 8.5. Bản chốt: số datasheet thật + mô phỏng lại ở bus 880 V (13/12/2026)

Anh Hoài cho tải datasheet ("Cho tải"); file ở `tai-lieu-hang/tdk-b43544/B43544.pdf` (23 trang, không đưa lên git).

**Đọc từ datasheet, mã B43544E9108M0:**

| Thông số | Giá trị | Trang |
|---|---|---|
| ESR điển hình, 100 Hz, 20 °C | **65 mΩ** | 12 |
| ESR điển hình, 300 Hz, 60 °C | **20 mΩ** | 12 |
| Tổng trở lớn nhất, 10 kHz, 20 °C | 100 mΩ | 12 |
| Dòng gợn cho phép, 100 Hz | 10,6 A (60 °C) / 7,91 A (85 °C) / 4,33 A (105 °C, định mức) | 12 |
| Tuổi thọ | > 3000 giờ ở 105 °C, điện áp định mức, 4,33 A | 3 |
| ESR theo tần số (đồ thị, tỉ số so với 100 Hz) ở 16 kHz | khoảng 0,67 (20 °C) / 0,51 (40 °C) / 0,38 (60 °C) / 0,23 (105 °C) | 16 |

- Con số 24 mΩ tôi dùng trước đây **sai nhẹ**: bản hiện hành ghi 20 mΩ (và 65 mΩ thay cho 80 mΩ). Sai về phía an toàn.
- Từ đồ thị trang 16 (đọc bằng mắt, sai số khoảng ±10 %): ESR ở 16 kHz khoảng 44 mΩ lúc 20 °C, 23 mΩ lúc 40 °C, **12 mΩ lúc 60 °C**.
- Datasheet **không có** bảng hệ số dòng gợn theo tần số và **không có** công thức tuổi thọ; hãng chỉ sang công cụ web AlCap. Tôi chưa dùng công cụ đó (phải nhập dữ liệu trên trang của hãng). Vì vậy tôi quy đổi dòng gợn về 100 Hz theo nguyên tắc cùng tổn hao, và tính tuổi thọ bằng quy tắc "giảm 10 K thì gấp đôi" với giả định bảo thủ: lõi ở điểm định mức lấy đúng 105 °C, không tính lợi do tụ chỉ chịu 220 V trên 400 V.

**Dòng gợn từ mô phỏng 880 V, 50 kW, biến áp 6 %** (`2-mo-phong/tu_bus_gon.py`, kết quả `ket-qua/tu-bus-gon-880.json`):

| Lưới | Chế độ | Mỗi nửa bus (A rms) | Mỗi tụ (A rms) | Phần tần số thấp mỗi tụ | Phần đóng cắt mỗi tụ |
|---|---|---|---|---|---|
| 400 V | nạp pack | 46,7 | 7,8 | 0,5 | 7,8 |
| 400 V | trả lưới | 45,0 | 7,5 | 0,5 | 7,5 |
| 342 V | nạp pack | **56,2** | **9,4** | 0,7 | 9,3 |
| 342 V | trả lưới | 53,9 | 9,0 | 0,6 | 9,0 |

Gần như toàn bộ dòng gợn là thành phần đóng cắt (16 kHz và bội); thành phần 150 Hz của điểm giữa chỉ khoảng 2,7 A mỗi nửa bus. Đây là điều có lợi: tụ chịu dòng tần số cao tốt hơn nhiều so với 100 Hz.

**Nhiệt độ và tuổi thọ** (có tấm hướng gió, chạy 24/7 đầy tải, dòng xấu nhất 9,4 A trừ dòng đầu):

| Trường hợp | Tổn hao mỗi tụ | Lõi | Dòng quy về 100 Hz / cho phép | Tuổi thọ ước |
|---|---|---|---|---|
| Lưới 400 V, môi trường trung bình năm 40 °C | 1,0 W | 50 °C | 4,8 / 10,6 A | 133 000 giờ (15 năm) |
| Lưới 342 V, 40 °C | 1,4 W | 52 °C | 5,8 / 10,6 A | **114 000 giờ (13 năm)** |
| Lưới 342 V, 40 °C, một quạt 80 hỏng suốt | 1,2 W | 58 °C | 5,8 / 10,6 A | 80 000 giờ (9 năm) |
| Lưới 342 V, 40 °C, dòng +15 %, ESR +30 % | 2,1 W | 57 °C | 6,7 / 10,6 A | 85 000 giờ (10 năm) |
| Như trên, thêm một quạt hỏng suốt | 1,9 W | 63 °C | 6,7 / 10,6 A | 54 000 giờ (6 năm) |
| Lưới 342 V, môi trường 45 °C liên tục | 1,2 W | 56 °C | 5,8 / 10,6 A | 87 000 giờ (10 năm) |
| 45 °C, dòng +15 %, ESR +30 %, một quạt hỏng suốt | 1,9 W | 68 °C | 6,7 / 10,6 A | 38 000 giờ (4 năm) |

Tổn hao cả giàn 24 tụ: khoảng 25–33 W.

**Kết luận: 24 tụ ĐẠT** tiêu chí phiên chính đề xuất (≥ 10 năm ở môi trường trung bình năm 40 °C, dòng gợn ≤ định mức quy đổi):

- Tuổi thọ ước 13 năm ở lưới thấp nhất chạy liên tục, 15 năm ở lưới danh định; dòng gợn quy đổi bằng khoảng 55 % mức cho phép.
- Biên tuổi thọ khoảng 1,3 lần, không rộng. Nó bị ăn hết nếu một quạt 80 hỏng mà không ai biết, hoặc nếu cả dòng và ESR cùng xấu hơn giả định.
- Vì vậy **điều kiện đi kèm**: phải giám sát được hai quạt 80 mm (bo C hiện chỉ đọc 1 quạt), và phải kiểm lại bằng công cụ AlCap của hãng hoặc đo nhiệt vỏ tụ trên mẫu thật.
- Không cần tăng lên 32 tụ hay đổi dòng tụ để đạt tiêu chí.

**Nếu anh muốn biên rộng hơn** (không bắt buộc):

| Phương án | Thay đổi | Lợi | Giá phải trả |
|---|---|---|---|
| A — giữ 24 tụ (đề xuất) | Thêm giám sát quạt 80; kiểm bằng AlCap và đo trên mẫu | Đạt tiêu chí, không đổi bo | Biên 1,3 lần |
| B — 32 tụ (8 chuỗi mỗi nửa) | Bo P1 dài thêm khoảng 80 mm | Dòng mỗi tụ còn 75 %, tổn hao còn 56 %; tuổi thọ ước tăng khoảng 1,3 lần | Sửa P1, vỏ sâu thêm hoặc dồn chỗ; thêm 8 tụ |
| C — dòng tụ 105 °C tuổi thọ dài hơn (5000–10 000 giờ) cùng kích thước | Đổi mã, không đổi bo | Tuổi thọ tăng 1,7–3 lần | Phải tìm và đối chiếu mã; giá cao hơn |

Nếu cần thêm biên thì C rẻ hơn B. Tôi chưa tra mã cụ thể cho C.

**Chưa xác minh:** tỉ số ESR đọc bằng mắt từ đồ thị; trở nhiệt lõi–vỏ 2,5 K/W và tỉ lệ 60 % gió qua hầm là giả định; mô hình cho toàn bộ dòng đóng cắt đi qua tụ hóa (thực tế tụ film gánh một phần nhỏ, có lợi); chưa tính lệch dòng giữa các chuỗi tụ do đường mạch không đều (bất lợi).

### 8.6. Cập nhật 13/12/2026 sau khi bo driver nằm ngang (D-1, T-1)

Ba bo driver nay nằm ngang ngay trên mô-đun, thấp hơn đỉnh tụ, không còn chắn đường gió của hai quạt 80 mm. Gió có lọc chỉ nhận khoảng 30 W (cảm biến dòng và driver) trước khi vào hầm tụ; tôi lấy 2 K thay cho 4 K trước đây. 24 điện trở cân bằng (khoảng 0,3 W mỗi chiếc) đã dời ra mép sau bo P1, ở cửa ra của hầm, không còn tỏa nhiệt vào tụ.

| Trường hợp (chạy 24/7 đầy tải) | Lõi tụ | Tuổi thọ ước |
|---|---|---|
| Lưới 400 V, trung bình năm 40 °C | 49 °C | 17,0 năm (trước 15,2) |
| Lưới 342 V, 40 °C | 51 °C | 14,5 năm (trước 13,1) |
| 40 °C, một quạt 80 hỏng | 55 °C | 11,2 năm |
| 40 °C, dòng +15 %, ESR +30 % | 55 °C | 10,8 năm |
| Xấu chồng: 45 °C, +15 %/+30 %, một quạt hỏng kéo dài | 64 °C | 5,7 năm |

Kết luận không đổi: 24 tụ đạt tiêu chí 10 năm ở điều kiện chuẩn; phải giám sát hai quạt 80 mm. Số liệu: `ket-qua-nhiet-tu.txt`. Vẫn là ước lượng, chưa đo.
