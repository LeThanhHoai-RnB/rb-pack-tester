# 03 — Kết quả mô phỏng điện tử công suất

> Kết quả mô phỏng trên máy với mô hình lý tưởng hóa. **Chưa thay được phép thử phần cứng; cần kỹ sư điện tử công suất duyệt.**

## 1. Công cụ và mô hình

| Việc | Công cụ | Ghi chú |
|---|---|---|
| Soft start AC, soft start DC, xả tụ | **ngspice** (bản đi kèm KiCad 10, gọi qua `tools/ngspice_run.py`) | Mạch thật: lưới, LCL, diode của cầu, tụ bus, tiếp điểm |
| Vòng kín (PLL + vòng dòng + vòng áp), bước tải, THD, PF, gợn, ứng suất van, tổn hao | Mô hình chuyển mạch tự viết bằng Python (`sim_afe.py`), bước 0,49 µs | Van lý tưởng có dead-time; bộ điều khiển rời rạc 32 kHz giống firmware sẽ viết |
| Kiểm chéo | Vòng hở (`ngspice/npc_vongho.cir`) và vòng kín (`ngspice/npc_vongkin.cir`) trên ngspice so với Python | Mục 4 và 4b |

Giới hạn của mô hình: van lý tưởng (không có đuôi dòng, không điện cảm ký sinh, không quá áp lúc cắt); cuộn cảm tuyến tính, không bão hòa, không tổn hao lõi; tổn hao bán dẫn tính từ thông số **giả định** (Vce0 0,9 V, 4,5 mΩ, Eon+Eoff 30 mJ ở 200 A/600 V); đo lường không nhiễu; lưới là nguồn lý tưởng sau một điện cảm.

## 2. So với mục tiêu

| Chỉ tiêu | Mục tiêu | Mô phỏng | Đạt |
|---|---|---|---|
| PF ở 50 kW | ≥ 0,99 | 0,9998 (cả nạp và trả lưới) | Có |
| THD dòng ở 50 kW | ≤ 5 % | 0,64 % nạp / 0,71 % trả lưới | Có |
| THD dòng ở 25 % tải | ≤ 8 % | 3,4 % | Có |
| THD khi lưới thấp 342 V và méo sẵn (bậc 5: 3 %, bậc 7: 2 %) | ≤ 5 % | 1,4 % nạp / 0,9 % trả lưới (trước khi sửa bù áp lưới: 4,0 / 3,5 %) | Có |
| Gợn áp bus | ≤ 1 % | 0,4 V đỉnh-đỉnh (toàn bus); điểm giữa 5,8 V | Có |
| Sụt/vọt bus khi bước tải 0→50 kW và đảo chiều +50→−50 kW (có bù tải) | trong 1050–1150 V | 1091–1112 V | Có |
| Như trên, không bù tải | dưới ngưỡng cắt 1240 V | 980–1160 V | Có |
| Dòng đỉnh quá độ | dưới ngưỡng cắt ±190 A | 137 A (lưới cứng), 158 A (lưới yếu 300 µH), **182 A** (biến áp uk 6 % + lưới thấp, lúc đảo chiều tức thời 100 kW) | Có, **nhưng sát** |
| Hiệu suất ước tính ở 50 kW | ≥ 97 % | **~96,6 %** khi cộng đủ các khoản (mục 2a); riêng 4 khoản mô phỏng được là 2,47 % | **Chưa đạt chắc chắn** |
| Điện áp trên mỗi van | ≤ 80 % của 1200 V | nửa bus lớn nhất 552 V (chưa tính vọt áp do điện cảm ký sinh) | Có trên mô hình |
| Soft start AC | bus > 90 % đỉnh lưới trước khi đóng K1, dòng đóng nhỏ | 555 V sau 1 s; dòng đỉnh nạp 13 A; lúc đóng K1 dòng đỉnh 18 A | Có |

### 2b. Mô phỏng lại với biến áp cách ly 50 Hz (điện cảm rò)

Biến áp 63 kVA được mô hình bằng điện cảm rò nối tiếp phía lưới: uk 4 % ≈ 320 µH, uk 6 % ≈ 480 µH, thêm ~40 mΩ mỗi pha (ước lượng; chưa có số của nhà cung cấp). Chưa mô hình bão hòa lõi và dòng xung kích.

**Phát hiện:** với bộ điều khiển ban đầu, biến áp uk 6 % làm chế độ **nạp 50 kW dao động liên tục ở ~550 Hz** (THD 39 %, PF 0,91, đỉnh dòng 157 A); uk 4 % và chế độ trả lưới thì không. Nguyên nhân: bộ điều khiển đổi công suất sang dòng bằng cách chia cho điện áp lưới đo tức thời. Khi lưới "mềm" vì điện cảm rò, áp sụt làm dòng đặt tăng, dòng tăng làm áp sụt thêm — một vòng hồi tiếp dương, chỉ xuất hiện ở chiều nạp.

**Sửa (chỉ trong thuật toán, không đổi phần cứng):** dùng điện áp lưới đã lọc chậm 20 ms cho phép chia này, và lọc tín hiệu bù áp lưới xuống ~260 Hz (trước là ~1,5 kHz).

| Kịch bản (sau khi sửa) | THD nạp 50 kW | THD trả lưới 50 kW | THD nạp 12,5 kW | PF ở 50 kW | Bus min–max | Đỉnh dòng quá độ |
|---|---|---|---|---|---|---|
| Không biến áp (lưới 50 µH) | 0,64 % | 0,71 % | 3,4 % | 0,9998 | 1091–1112 V | 137 A |
| Biến áp uk 4 % (320 µH) | 0,54 % | 0,52 % | 2,9 % | 0,9998 | 1088–1117 V | 159 A |
| Biến áp uk 6 % (480 µH) | 0,46 % | 0,44 % | 2,5 % | 0,9997 | 1086–1120 V | 164 A |
| uk 6 %, bỏ cuộn L2 | 0,47 % | 0,53 % | 2,7 % | 0,9997 | 1086–1119 V | 167 A |
| uk 6 % + lưới thấp 342 V + méo sẵn | 1,41 % | 0,70 % | 3,0 % | 0,9988 | 1084–1122 V | **182 A** |
| uk 8 % (640 µH, thử biên) | 0,43 % | 0,41 % | 2,3 % | 0,9997 | đến 1123 V | 169 A |

Kết luận: sau khi sửa, thiết kế ổn định với biến áp uk 4–8 %, chất lượng dòng còn tốt hơn trước; **có thể bỏ cuộn L2 50 µH** khi có biến áp (chưa bỏ trong schematic, chờ số thật của biến áp). Việc sửa cũng cải thiện trường hợp không có biến áp.

Điểm còn sát: đỉnh dòng 182 A khi đảo chiều tức thời +50 → −50 kW lúc lưới thấp, chỉ cách ngưỡng cắt cứng 190 A có 8 A và cách mức bão hòa yêu cầu của L1 (200 A) 18 A. Đảo chiều tức thời 100 kW là trường hợp khắc nghiệt hơn thực tế (tầng DC/DC đổi chiều có dốc). **Anh Hoài chốt 12/12/2026: giới hạn dốc công suất**, không đổi phần cứng. Thử trên trường hợp xấu nhất (uk 6 % + lưới thấp + méo sẵn, đảo +50 → −50 kW):

| Dốc công suất cho phép | Thời gian đảo chiều 100 kW | Đỉnh dòng cuộn L1 | Bus lớn nhất |
|---|---|---|---|
| Không giới hạn (bước tức thời) | 0 | 182 A | 1122 V |
| 20 MW/s | 5 ms | 127 A | 1108 V |
| **10 MW/s (chọn)** | **10 ms** | **127 A** | **1106 V** |
| 5 MW/s | 20 ms | 133 A | 1106 V |
| 2,5 MW/s | 40 ms | 128 A | 1106 V |

Với dốc 10 MW/s, đỉnh dòng quá độ gần bằng đỉnh xác lập lúc lưới thấp (126 A), cách ngưỡng cắt 190 A khoảng 60 A. Ngưỡng cắt ±190 A và Isat ≥ 200 A của cuộn L1 giữ nguyên.

Điều kiện để kết quả này đúng: giới hạn dốc phải nằm ở **nguồn gây ra thay đổi công suất**, tức lệnh dòng của tầng DC/DC phía sau, và mô-đun AC/DC nhận được công suất tải qua Hall DC để bù. Mô-đun AC/DC không tự hãm được một bước tải mà tầng sau áp lên bus. Trường hợp tải đổi đột ngột ngoài ý muốn (ví dụ contactor pack nhả khi đang mang tải) vẫn cho đỉnh tới 182 A; vẫn dưới ngưỡng cắt nhưng biên mỏng.

### 2a. Bảng tổn hao đầy đủ ở 50 kW (nạp)

| Khoản | W | Nguồn số liệu |
|---|---|---|
| Bán dẫn: dẫn + đóng cắt | 484 + 573 | mô phỏng, thông số IGBT giả định |
| Điện trở dập Rd | 12 | mô phỏng |
| Đồng cuộn cảm L1 + L2 | 174 | mô phỏng (8 mΩ + 3 mΩ mỗi pha) |
| Lõi L1 (3 cuộn) | ~120 | ước lượng, chưa thiết kế từ |
| Lõi L2 + cuộn lọc đồng pha | ~45 | ước lượng |
| ESR tụ bus (47 A rms mỗi nửa, ~33 mΩ mỗi nửa) | ~150 | ước lượng, phụ thuộc mã tụ |
| Điện trở cân bằng | 12 | tính |
| Quạt (3 × 12 W) | 36 | ước lượng |
| Nguồn phụ, driver, điều khiển | ~40 | ước lượng |
| Cuộn contactor/rơ-le | ~20 | ước lượng |
| Cầu chì, tiếp điểm, thanh cái | ~40 | ước lượng |
| **Tổng** | **~1,7 kW = 3,4 %** | → hiệu suất **~96,6 %** (khoảng 96,3–97,0 %) |

Mục tiêu 97 % chưa được bảo đảm. Hướng cải thiện: chọn mô-đun có tổn hao đóng cắt thấp hơn giả định, giảm tần số xuống 12 kHz, hoặc thay một phần tụ điện phân bằng tụ film để giảm tổn hao ESR. Biến áp cách ly 50 Hz đã được chốt (tài liệu 02, mục 4) lấy thêm khoảng 2 %, nên cả cụm ước còn 94,5–95 %.

Bảng số đầy đủ (kể cả dòng trung bình/hiệu dụng qua từng van): `ket-qua/bang-ket-qua.md`.

## 3. Thông số đã chỉnh qua mô phỏng

| Thông số | Ban đầu | Sau khi chỉnh | Vì sao |
|---|---|---|---|
| Điện trở nạp AC | 47 Ω | **22 Ω** | 47 Ω chỉ lên 531 V sau 1 s; 22 Ω lên 555 V, dòng vẫn chỉ 13 A |
| Băng thông vòng áp bus | 30 Hz | **60 Hz + bù tải từ Hall DC** | Không bù, đảo chiều 100 kW làm bus vọt tới 1335 V |
| Bù dead-time | không | **có** | THD ở 25 % tải giảm từ 8,8 % xuống dưới 4 % |
| Bộ cộng hưởng bậc 6 trong khung dq | không | **có (Kr = 600)** | Lưới méo: THD giảm từ 5,5 % xuống 4,0 % |
| Ngưỡng quá dòng cứng | ±162 A | **±190 A** | Lưới yếu cho đỉnh quá độ 165 A, ngưỡng cũ sẽ cắt nhầm |
| Vòng dòng | — | Kp 1,54 Ω, Ki 677 Ω/s, giới hạn 135 A | |
| Lọc tín hiệu bù áp lưới | ~1,5 kHz | **~260 Hz** | Chống dao động khi có biến áp; giảm THD lúc lưới méo |
| Điện áp dùng để đổi công suất → dòng đặt | áp lưới tức thời | **áp lưới lọc 20 ms** | Bỏ vòng hồi tiếp dương gây dao động 550 Hz ở chế độ nạp với biến áp uk 6 % |
| L1 / L2 / Cf / Rd / fsw | 300 µH / 50 µH / 20 µF / 0,5 Ω / 16 kHz | giữ nguyên | Đạt chỉ tiêu, cộng hưởng 5,4 kHz được dập tốt |
| Tụ bus | 2 × 3000 µF | giữ nguyên về điện dung | Nhưng dòng gợn 47 A rms mỗi nửa (~7,9 A mỗi tụ) là **điểm phải xem lại khi chọn tụ** |

Các giá trị 22 Ω và ±190 A đã được cập nhật vào schematic (ERC lại: 0 lỗi).

## 4. Kiểm chéo Python ↔ ngspice (vòng hở)

Dòng cơ bản lệch 0,7 %; gợn 16 kHz và 32 kHz lệch dưới 1 %. Hai mô hình độc lập cho cùng kết quả ở phần mạch lực.

Giải thích hai chỗ lệch còn lại:

- **Góc pha dòng 2,45° so với 4,40°.** Ở vòng hở, dòng bằng hiệu hai điện áp gần bằng nhau chia cho trở kháng rất nhỏ (0,126 Ω), nên cực nhạy. Lệch 2° ở 90 A ứng với 3,1 A thành phần vuông góc, tức ~0,4 V, bằng **0,12 % biên độ điện áp** bộ biến đổi tạo ra. Thử dịch góc điều chế đi 0,84° thì dòng đổi từ 90 A xuống 52 A (khoảng 45 A mỗi độ). Vậy 2° lệch góc dòng là sai khác rất nhỏ về điện áp giữa hai cách điều chế, không phải sai mô hình.
- **Hài bậc thấp 0,65 A so với 0,56 A.** Cả hai đều đặt dead-time bằng 0 trong phép đối chiếu này. Khác biệt đến từ cách lấy mẫu: Python cập nhật tham chiếu 2 lần mỗi chu kỳ như vi điều khiển thật, ngspice so sánh liên tục. Từng hài riêng lẻ ở cả hai bên đều ≤ 0,55 % thành phần cơ bản.

### 4b. Kiểm chéo vòng kín bằng ngspice (bổ sung)

`ngspice/npc_vongkin.cir` là một mô hình vòng kín dựng độc lập trên ngspice: cùng mạch lực (lưới, LCL, cầu NPC lý tưởng, hai nửa tụ bus thật, tải công suất không đổi) và cùng hệ số điều khiển, nhưng bộ điều khiển viết lại dưới dạng **liên tục** bằng nguồn hành vi (PLL, vòng dòng dq, vòng áp bus có bù tải). Kịch bản: 0 → +50 kW lúc 0,05 s, đảo sang −50 kW lúc 0,20 s.

| Đại lượng | Python (rời rạc 32 kHz) | ngspice (liên tục) |
|---|---|---|
| Dòng lưới, nạp 50 kW | 72,6 A rms | 72,6 A rms |
| Dòng lưới, trả lưới 50 kW | 71,7 A rms | 71,8 A rms |
| Đỉnh dòng cuộn L1 xác lập (nạp / trả) | 105 / 104 A | 105 / 103 A |
| THD dòng (nạp / trả) | 0,64 / 0,71 % | 0,79 / 0,88 % |
| PF (nạp / trả) | 0,9998 / 0,9998 | 0,9998 / 0,9998 |
| Gợn áp bus đỉnh-đỉnh | 0,4 V | 0,4 V |
| Bus khi bước 0 → +50 kW | 1091,2 – 1103,2 V | 1092,9 – 1101,1 V |
| Bus khi đảo +50 → −50 kW | 1096,0 – 1112,0 V | 1097,7 – 1111,5 V |
| Đỉnh dòng quá độ (bước / đảo) | 127 / 137 A | 116 / 124 A |
| Gợn điểm giữa đỉnh-đỉnh | 5,8 V | 3,2 V |

Hai mô hình khớp nhau trong khoảng 1 % ở xác lập và trong 1–2 V ở đáp ứng bus. Chỗ khác: đỉnh dòng quá độ ở ngspice thấp hơn 7–9 A vì bộ điều khiển liên tục không có trễ lấy mẫu và bản ngspice vẫn dùng cách bù áp lưới ban đầu (chạy trước khi sửa ở mục 2b); gợn điểm giữa khác vì bản ngspice không có khâu cân bằng điểm giữa và dùng cách điều chế so sánh liên tục.

Giới hạn của phép kiểm này: bản ngspice **không có** lấy mẫu rời rạc, dead-time, bộ cộng hưởng bậc 6 và khâu cân bằng điểm giữa; để ngspice hội tụ phải thêm lọc 20 µs trên phép đo áp lưới, điện trở dập song song cuộn cảm và làm mềm bộ so sánh. Nó xác nhận mạch lực, cấu trúc vòng điều khiển và các hệ số; nó không xác nhận phần rời rạc hóa, phần đó chỉ có trên mô hình Python.

## 5. Hình

`ket-qua/01-toan-canh.png` (toàn bộ kịch bản), `02`/`03` (dạng sóng nạp / trả lưới), `04` (gợn dòng), `05-pho-hai-*.png`, `06-buoc-tai.png`, `07-nang-bus.png`, `08-doi-chieu-ngspice.png`, `09-softstart-ac.png`, `10-softstart-dc-va-xa.png`.

## 6. Chạy lại

Dùng Python đi kèm KiCad (`%LOCALAPPDATA%\Programs\KiCad\10.0\bin\python.exe`), đứng trong thư mục `2-mo-phong`:

- `python sim_afe.py chinh` (và `khong-bu-tai`, `khong-bu-deadtime`, `luoi-yeu`, `luoi-thap-meo`, `vong-ho`, `bien-ap-4`, `bien-ap-6`, `bien-ap-6-bo-L2`, `bien-ap-6-thap-meo`), mỗi kịch bản ~7 giây.
- `python ../tools/ngspice_run.py softstart_ac.cir` trong thư mục `ngspice` (tương tự cho `softstart_dc_xa.cir`, `npc_vongho.cir`).
- `python post.py` để vẽ lại hình và bảng.

## 7. Chưa mô phỏng

Ngắn mạch và phối hợp cầu chì; sụt áp/mất pha lưới và chống tách đảo; vọt áp lúc cắt do điện cảm ký sinh; nhiệt; EMI; nhiều mô-đun chạy song song (dòng vòng); khởi động khi bus DC chung đã có điện.
