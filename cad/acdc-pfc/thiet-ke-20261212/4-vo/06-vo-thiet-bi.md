# 06 — Vỏ và bố trí cơ khí mô-đun AC→DC 50 kW (giai đoạn 4)

> Bản nháp khái niệm, dựng bằng khối hộp bao. **Cần kỹ sư cơ khí duyệt** và làm bản vẽ chế tạo (khai triển tôn, lỗ, mối ghép) trước khi gia công. Thiết kế mới của Red-Blue; ảnh A9 chỉ dùng để tham khảo cách người ta chia khoang.

## 1. Tóm tắt

| Hạng mục | Giá trị |
|---|---|
| Kích thước bao | **680 × 800 × 300 mm** (rộng × sâu × cao) |
| Khối lượng ước tính | **~102 kg** (±15 %); nặng nhất: 3 cuộn 300 µH 30 kg, vỏ thép 26 kg, tản nhiệt 8,7 kg |
| Vật liệu | Thép mạ kẽm; đáy và 4 vách 1,5 mm, vách ngăn 1,5 mm, nắp 1,2 mm |
| Cấp bảo vệ mục tiêu | IP20 cho mô-đun (lỗ thông gió ≤ 5 mm); tủ ngoài lo chống bụi |
| Lắp tủ | Đặt trên ray hoặc khay chịu ≥ 150 kg trong tủ rộng 800 mm, sâu ≥ 1000 mm. **Không phải khổ rack 19 inch** (bo P1 rộng 460 mm). Chồng được 4 mô-đun trong tủ cao 2000 mm, chừa 50 mm giữa các tầng |
| Vận chuyển | Hai người không nâng tay được; cần xe nâng hoặc tay quay, có 4 điểm móc ở góc |

## 2. File

| File | Nội dung |
|---|---|
| `ban-ve-3-hinh-chieu.png` / `.svg` | Hình chiếu bằng, đứng, cạnh, có kích thước bao và bảng khối |
| `rb-acdc-50kw-vo.step` | Mô hình 3D (các khối + vỏ), mở được bằng mọi phần mềm CAD |
| `rb-acdc-50kw-vo.FCStd` | File FreeCAD |
| `kiem-tra-va-cham.txt` | Kiểm tra chồng lấn giữa 89 khối: **0 cặp va chạm**; mọi khối nằm trong vỏ |
| `khoi-luong.csv` | Bảng khối lượng từng khối |
| `vo_data.py`, `gen_vo_step.py`, `gen_vo_banve.py` | Dữ liệu bố trí và hai bộ sinh |

Dựng bằng FreeCAD 1.1 có sẵn trên máy (chạy không giao diện); không cài thêm gì.

## 3. Chia khoang

1. **Khoang gió dưới (z 0–135 mm, phía trước):** 4 quạt 120 × 38 mm ở mặt trước → tản nhiệt nhôm 440 × 140 mm (3 mô-đun NPC bắt trên đế) → 3 cuộn L1 → thoát ra mặt sau.
2. **Tầng trên (z 145 mm trở lên):** bo P1 nằm ngang, bắt lên chân mô-đun. Giàn tụ bus nằm phía sau tản nhiệt, ngăn với luồng gió nóng bên dưới bằng tấm cách điện 2 mm.
3. **Khoang điều khiển (bên phải, sau vách thép):** bo điều khiển, nguồn 24 V, cầu đấu, rơ-le an toàn. Giắc CAN, 24 V, E-STOP ở mặt trước.
4. **Khoang sau:** bên trái là phía lưới (contactor K1, cuộn lọc đồng pha, bo P2, cuộn L2, cầu đấu lưới); bên phải là phía DC (contactor K3/K4, cầu đấu DC); giữa là điện trở nạp/xả bắt xuống đáy vỏ để tản nhiệt và cửa thoát gió. *(13/12/2026: ba cuộn 50 µH đã bỏ, xem mục 8.)*

Bo P1 được xoay để cạnh AC (cọc ra cuộn L1) hướng về mặt trước, cạnh giàn tụ hướng về sau.

## 4. Đường gió — đối chiếu với tính nhiệt (tài liệu 05)

| Hạng mục | Cần | Có trong bố trí | Nhận xét |
|---|---|---|---|
| Lưu lượng | ~0,15 m³/s (320 CFM) | 4 quạt 120 × 38 loại áp cao, ước 320–400 CFM tại điểm làm việc | Đủ trên giấy; đã sửa từ 3 lên 4 quạt |
| Vận tốc qua cánh tản nhiệt | ≥ 5 m/s | Tiết diện hở qua cánh ~0,02 m²; nếu 60 % gió đi qua cánh thì ~4,5 m/s | **Sát**; cần tấm dẫn gió ép gió vào cánh |
| Cửa thoát | vận tốc ≤ 5 m/s | 300 × 230 mm, tôn đục lỗ hở 50 % → 0,035 m² → ~4,3 m/s | Đủ |
| Nhiệt độ gió tới cuộn L1 | — | Gió đã qua tản nhiệt, nóng hơn môi trường ~7–10 K | Cuộn L1 phải dùng cách điện cấp H. Thứ tự này đổi so với bản đầu của tài liệu 05 để bán dẫn nhận gió mát nhất |
| Tụ bus | không nhận gió nóng | Nằm trên tấm ngăn, ngoài luồng gió chính | Chỉ có đối lưu tự nhiên; cần kiểm tra nhiệt độ vỏ tụ khi thử |

Chưa mô phỏng luồng khí và chưa có đường cong quạt/tản nhiệt thật. Các số trên là ước lượng.

## 5. An toàn điện với vỏ

- Khoảng cách không khí thiết kế từ mọi phần mang điện lực tới tôn vỏ: **≥ 20 mm**; chỗ nào hẹp hơn phải có tấm cách điện 2 mm (polycarbonate hoặc FR-4).
- Mép trái bo P1 cách vách 28,5 mm; đỉnh bo driver (phần cao nhất mang điện lực) cách nắp ~80 mm; mặt dưới bo P1 cách tấm ngăn 10 mm, vì vậy tấm ngăn phải là vật liệu cách điện, không phải tôn.
- Tản nhiệt nối đất; cách điện giữa chip và đế mô-đun do mô-đun bảo đảm (cần kiểm theo datasheet khi chọn mã).
- Nối đất: cọc PE M8 ở mặt sau; nắp, vách ngăn, tản nhiệt, vỏ cuộn cảm nối về cọc này bằng dây riêng hoặc vòng đệm răng. Dây PE ≥ 16 mm² (dây pha dự kiến 25–35 mm² cho 85 A).
- Nắp trên có công tắc liên động nối vào vòng E-STOP; nhãn cảnh báo điện áp cao và "chờ 5 phút sau khi cắt điện".
- Vách thép giữa khoang lực và khoang điều khiển vừa che chắn nhiễu vừa ngăn chạm.

## 6. Chưa làm / chưa xác minh

1. Kích thước các khối là ước lượng giữ chỗ (đặc biệt cuộn L1, L2, tản nhiệt, contactor); chưa có linh kiện thật. *(13/12/2026: ba cuộn 50 µH đã bỏ, xem mục 8.)*
2. Chưa có bản vẽ khai triển tôn, vị trí lỗ, đai ốc tán, bản lề, tay nắm, ray trượt.
3. Chưa tính bền kết cấu: đáy 1,5 mm đỡ 30 kg cuộn cảm có thể cần gân tăng cứng hoặc khung.
4. Chưa mô phỏng luồng khí; chưa kiểm tiếng ồn 4 quạt.
5. Chưa đi dây lực: đường cáp từ cuộn L1 (phía sau, tầng dưới) lên cọc AC của bo P1 (phía trước, tầng trên) dài và phải vòng qua vách trái. Cần kỹ sư xem lại; có thể phải xoay lại bo P1.
6. Khoảng cách 20 mm tới vỏ là giá trị thiết kế, chưa đối chiếu tiêu chuẩn.
7. Tấm ngăn cách điện phải chịu được nhiệt độ gió sau tản nhiệt (~60–70 °C) lâu dài; chưa chọn vật liệu cụ thể.
8. Biến áp cách ly 50 Hz (đã chốt, tài liệu 02) nằm ngoài vỏ này: 63 kVA, ước 300–400 kg, cần chỗ đặt riêng trong tủ hoặc cạnh tủ.

## 7. Cập nhật 13/12/2026 — sau khi có PCB thật của 7 bo và thêm cầu chì

Tên cuộn cảm: trong các mục trên, "cuộn L1" là ba cuộn 300 µH phía bộ biến đổi và "cuộn L2" là ba cuộn 50 µH phía lưới. Schematic đánh số ngược lại (L1/L3/L5 = 50 µH, L2/L4/L6 = 300 µH); bản vẽ và mô hình 3D nay ghi theo giá trị để khỏi nhầm. *(13/12/2026: ba cuộn 50 µH đã bỏ, xem mục 8.)*

| Thay đổi | Trước | Nay |
|---|---|---|
| Bo P2 | 240 × 150, đứng | **325 × 170, nằm ngang trên giá đỡ ở z = 205 mm**, phía trên ba cuộn 50 µH và điện trở dập (bo dài hơn chiều sâu khoang sau nên không đứng được) *(13/12/2026: ba cuộn 50 µH đã bỏ, xem mục 8.)* |
| Bo C | 160 × 120 | 220 × 160, vẫn đứng trên vách ngăn phía khoang điều khiển |
| Bo driver G (3 bo) | 80 × 70 | 120 × 82, cắm đứng trên P1; đỉnh bo cách nắp ~65 mm |
| Bo S (mới) | chưa có | 170 × 104, đứng trên vách ngăn **phía khoang lực** để dây cao áp không phải xuyên vách; chỉ cáp tín hiệu W30 xuyên vách |
| Cầu chì lưới F1–F3 (mới trong mô hình) | chưa có | Trên giá đỡ phía trên cuộn lọc đồng pha, ngay dưới cầu đấu lưới J1 |
| Đế cầu chì nhánh FB1–FB9 (mới) | chưa có | 3 đế 3 cực trên thanh DIN, chỗ cũ của bo P2 |
| Cầu chì dây đo FS1–FS8 (mới) | chưa có | Kiểu gắn trên dây, kẹp cạnh điểm lấy mẫu: cạnh X7 của P1, cạnh X17 của P2, cạnh J2 |
| Điện trở dập Rd (mới trong mô hình) | chưa có | Bắt đáy vỏ, chỗ cũ của điện trở nạp AC |
| Điện trở nạp AC | bắt đáy, giữa khoang sau | Xếp chồng 3 cái cạnh K1 để đoạn dây về K1 ngắn |

Kết quả: 81 khối, **0 cặp chồng lấn**, vẫn nằm trong vỏ 680 × 800 × 300 mm, khối lượng ước ~109 kg.

Điểm mới cần kỹ sư cơ khí xem:

1. Bo P2 nằm ngay trên ba cuộn 50 µH: nhận nhiệt bốc lên từ cuộn cảm và che lối thao tác xuống dây bên dưới. Giá đỡ P2 chưa thiết kế. *(13/12/2026: ba cuộn 50 µH đã bỏ, xem mục 8.)*
2. Giá đỡ cầu chì F1–F3 phía trên cuộn lọc đồng pha chưa thiết kế.
3. Điện trở nạp AC xếp chồng 3 tầng thì hai cái trên không tản nhiệt được qua đáy vỏ; chấp nhận được vì chỉ làm việc 0,5 s mỗi lần nạp, nhưng phải giới hạn số lần nạp liên tiếp.
4. Khoang sau đã gần kín chỗ; chưa chừa máng dây.
5. Thanh cái (tài liệu `08-thanh-cai.md`) chưa có trong mô hình 3D.
6. Thêm 2 quạt 80 × 25 mm ở mặt trước cho tầng trên (khối 34, đề xuất của tài liệu `7-lam-mat/09`); mô hình nay có 83 khối, 0 chồng lấn. Lỗ gió mặt trước cho hai quạt này và khe thoáng khoang điều khiển chưa vẽ.


## 8. Cập nhật 13/12/2026 (lần 2)

- **Bỏ ba cuộn 50 µH phía lưới** (điện cảm rò của biến áp cách ly thay thế). Điểm 1 ở mục 7 không còn: dưới bo P2 không còn nguồn nhiệt đáng kể.
- **Bo P2** hạ xuống z = 150 mm, đỡ bằng 4 trụ cách điện M5 dài 145 mm bắt thẳng xuống đáy, không cần giá đỡ riêng. Còn 65 mm phía trên đế cầu chì để thay cầu chì.
- Đế cầu chì FB1–FB9 chuyển sang chỗ cuộn 50 µH cũ; thêm đế FB10–FB12 sát contactor K1.
- Nguồn phụ ghi lại là 240 W; kích thước khối giữ nguyên, phải kiểm khi chọn mã.
- Nguồn phụ đổi sang khối kiểu ray DIN 63 × 125 × 114 mm (ứng viên ở tài liệu `10`), ray bắt đáy khoang điều khiển.
- Thêm giá đỡ cầu chì lưới F1–F3 (tôn gấp 3 mm: một mặt 128 × 114 và hai chân cao 75 mm, bắc qua cuộn lọc đồng pha) và giắc 230 V phụ ở mặt sau. Cả hai ở mức khối giữ chỗ, chưa có bản vẽ gia công.
- Kết quả: **89 khối, 0 cặp chồng lấn**, vẫn trong vỏ 680 × 800 × 300 mm, ~102 kg.
- Biến áp và bộ chống sét nằm ngoài mô-đun, không vẽ.

## 9. Cập nhật 13/12/2026 (lần 3) — bố trí theo 9 bo mới

Các mục 1–8 ở trên mô tả bản cũ (P1 460 × 385, K1 contactor, Hall và cầu chì DC trên P1). Bản hiện hành: xem `16-ho-so-duyet-co-khi.md` (gốc thư mục thiết kế). Tóm tắt: P1 470 × 400 ở z = 137; bo R dựng sát vách trái; 3 Hall AC trên giá mép trước (khối 40); 4 contactor ECK100B, cầu chì DC 2 tầng, Hall DC, cầu chì F4 ở khoang sau bên phải; P2 dời sang x = 210…535. 91 khối, 0 chồng lấn, ước 101 kg.

## 10. Cập nhật 13/12/2026 (lần 4) — đổi sang khung rack 19 inch

Anh Hoài chọn ép về rack 19 inch. Vỏ hiện hành: **440 × 840 × 355 mm (8U)**, 87 khối, 0 chồng lấn, ước 99 kg. Toàn bộ mô tả và so sánh với bản 680: `16-ho-so-duyet-co-khi.md` mục 5. Bảng ở mục 1 (680 × 800 × 300, "không phải khổ rack 19 inch") không còn đúng.
