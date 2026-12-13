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

Kết luận: sau khi sửa, thiết kế ổn định với biến áp uk 4–8 %, chất lượng dòng còn tốt hơn trước; **có thể bỏ cuộn L2 50 µH** khi có biến áp (đã bỏ trong schematic từ 13/12/2026; điện cảm rò của biến áp thay vai trò L2). Việc sửa cũng cải thiện trường hợp không có biến áp.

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
| L1 / L2 / Cf / Rd / fsw | 300 µH / 50 µH / 20 µF / 0,5 Ω / 16 kHz | bỏ cuộn 50 µH từ 13/12/2026 (điện cảm rò biến áp 320–640 µH thay thế) | Số 5,4 kHz là của bộ lọc cũ; với biến áp, cộng hưởng khoảng 2,5–2,9 kHz. Rd đã mô phỏng lại 13/12 (0,5 Ω và 1 Ω đều ổn định, giữ 0,5 Ω — bảng cuối file) |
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

## Bổ sung 13/12/2026: điện trở dập Rd 0,5 Ω so với 1 Ω (sau khi bỏ cuộn 50 µH)

Lý do chạy: Rd = 0,5 Ω được tính theo cộng hưởng 5,4 kHz của bộ lọc cũ; với biến áp, cộng hưởng xuống khoảng 2,5–2,9 kHz và cùng công thức cho khoảng 1 Ω. Chạy mô hình vòng kín (`sim_afe.py bien-ap-6-bo-L2 Lg=… Rd=…`), không có cuộn L2, ba mức điện cảm rò.

| Điện cảm rò (uk) | Rd | THD 50 kW | THD 12,5 kW | Đỉnh dòng quá độ | Tổn hao Rd (3 pha) |
|---|---|---|---|---|---|
| 320 µH (4 %) | 0,5 Ω | 0,66 % | 3,47 % | 161 A | 11 W |
| 320 µH (4 %) | 1,0 Ω | 0,65 % | 3,43 % | 161 A | 22 W |
| 480 µH (6 %) | 0,5 Ω | 0,56 % | 2,91 % | 167 A | 11 W |
| 480 µH (6 %) | 1,0 Ω | 0,50 % | 3,37 % | 167 A | 22 W |
| 640 µH (8 %) | 0,5 Ω | 0,51 % | 3,10 % | 173 A | 11 W |
| 640 µH (8 %) | 1,0 Ω | 0,47 % | 3,22 % | 171 A | 22 W |

Kết luận: cả hai trị số đều ổn định ở cả ba mức; chênh lệch về méo và đỉnh dòng nằm trong sai số của mô hình, còn tổn hao tăng gấp đôi với 1 Ω. **Giữ Rd = 0,5 Ω.** Footprint điện trở trên bo lọc chịu được cả hai trị số, nên có thể đổi khi đo thật.

Chưa mô phỏng: (1) biến áp lõi chung cấp 4 mô-đun cùng lúc — mô hình hiện chỉ có một mô-đun; (2) mô hình không có khâu dập chủ động riêng nên không có phép thử "tắt dập chủ động"; (3) dung sai tụ lọc và điện cảm L1 theo dòng.

Ghi chú về năng lượng điện trở nạp AC: con số 112 J mỗi điện trở là từ ngspice (nguồn chỉnh lưu ba pha, có dòng qua tụ lọc AC). Phép tính tay "năng lượng tụ bus 224 J chia 3 ≈ 75 J" bỏ qua hai thành phần đó nên thấp hơn; dùng số ngspice để chọn điện trở.

## Bổ sung 13/12/2026: mô phỏng vòng kín ở bus 880 V

Anh Hoài chốt bus 880 V ngày 13/12. Chạy lại `sim_afe.py` với `Vdc_ref=880`, không có cuộn L2, các thông số điều khiển giữ nguyên (chưa chỉnh lại cho bus mới). File kết quả: `ket-qua/bus880-*.json`.

| Trường hợp | THD 50 kW chỉnh lưu / trả lưới | THD 12,5 kW | Gợn điểm giữa | Tổn hao ở 50 kW | Bus cao nhất cả lần chạy | Đỉnh dòng quá độ |
|---|---|---|---|---|---|---|
| Lưới 400 V, uk 6 % | 0,41 % / 0,45 % | 2,45 % | 6,7–7,2 V | 2,17 % (bus 1100 V: 2,41 %) | 914 V | 153 A |
| Lưới 440 V (+10 %), uk 6 % | 0,49 % / 0,51 % | 3,11 % | 6,7–7,1 V | 1,93 % | 917 V | 138 A |
| Lưới 400 V, uk 4 % | 0,47 % / 0,52 % | 2,91 % | 6,7–7,2 V | 2,17 % | 908 V | 151 A |
| Lưới 400 V, uk 8 % | 0,44 % / 0,42 % | 2,25 % | 6,7–7,2 V | 2,18 % | **921 V** | 156 A |
| Lưới 342 V + méo, uk 6 %, có giới hạn dốc 10 MW/s | 1,43 % / 0,62 % | 2,76 % | 6,9–7,4 V | 2,66 % | 886 V | 125 A |

Nhận xét:
- Ổn định ở mọi trường hợp, kể cả lưới +10 % (tỉ số điều chế cao nhất). Méo dòng và tổn hao tốt hơn bus 1100 V; tổn hao đóng cắt giảm khoảng 20 % (579 → 465 W).
- Gợn điểm giữa tăng nhẹ (6,0 → 6,7–7,2 V) như dự đoán; nửa bus cao nhất ở xác lập 442 V.
- **Vọt áp khi đảo chiều tải đột ngột (không giới hạn dốc) lên 908–921 V**, tức chạm mép trên dải 840–920 V ở trường hợp uk 8 %. Vẫn dưới ngưỡng quá áp phần mềm 950 V và ngưỡng cứng 977 V. Có giới hạn dốc 10 MW/s (yêu cầu 10b) thì chỉ 886 V.
- Chưa có số bus thấp nhất trong quá độ (kết quả chỉ in giá trị nhỏ nhất của cả lần chạy, là lúc khởi động); cần cho dự phòng điện áp của tầng DC/DC.
- Chưa mô phỏng: 4 mô-đun chung bus có chia tải; vọt áp khi tầng DC/DC cắt tải tức thời lúc đang trả lưới; thông số điều khiển chưa chỉnh lại cho bus 880 V.

### Bus 880 V: vọt và sụt áp khi tải nhảy bậc 0 ↔ 50 kW ↔ −50 kW (13/12/2026)

Kịch bản `khong-bu-tai` với `Vdc_ref=880`, uk 6 %, không cuộn L2. "Bù tải" = bộ AC/DC biết trước công suất tầng DC/DC (tín hiệu feed-forward). Số là của một mô-đun; 4 mô-đun chung bus chưa mô phỏng.

| Bù tải | Giới hạn dốc công suất | Bus thấp nhất | Bus cao nhất | So với ngưỡng phần mềm 950 V |
|---|---|---|---|---|
| Đủ (100 %) | không | 852 V | 895 V | Đạt |
| Một nửa (50 %) | không | 802 V | 918 V | Đạt |
| Không có | không | 728 V | **954 V** | **Vượt → ngắt** |
| Không có | 10 MW/s | 746 V | **951 V** | **Vượt → ngắt** |
| Không có | 2,5 MW/s | 826 V | 927 V | Đạt |
| Không có, vòng áp nhanh gấp đôi (120 Hz) | 10 MW/s | 830 V | 912 V | Đạt (chưa kiểm ổn định ở các trường hợp khác) |

Kết luận:
- Dự phòng tới 1000 V của contactor **giữ được khi có bù tải**. Khi mất bù tải, bus chạm ngưỡng phần mềm 950 V và mô-đun ngắt — an toàn nhưng là ngắt ngoài ý muốn, và đỉnh 954 V chỉ cách ngưỡng cứng danh định (977 V) 23 V.
- Bus thấp nhất 852 V khi có bù tải cho pack tối đa khoảng 809 V (tỉ số 0,95); không có bù tải thì bus sụt tới 728–746 V, tầng DC/DC mất dư áp với pack trên khoảng 690 V.
- Sai số ngưỡng quá áp cứng (ước tính của tôi): điện trở 0,1 %, khuếch đại cách ly khoảng ±0,3 %, nguồn chuẩn 3,3 V analog khoảng ±1 % → ngưỡng thật nằm trong khoảng 962–992 V. Vẫn dưới 1000 V nhưng mép trên chỉ còn 8 V. Dùng điện áp chuẩn chính xác (0,1 %) cho OV_REF sẽ thu hẹp về khoảng 973–981 V; chưa sửa.

Phương án giữ dự phòng (chưa áp dụng, cần chọn):
1. Giữ 880 V; firmware coi bù tải là bắt buộc và tự hạ giới hạn dốc xuống 2,5 MW/s khi tín hiệu bù tải mất hoặc không hợp lệ; lấy OV_REF từ điện áp chuẩn chính xác. **Đề xuất của tôi.**
2. Như 1 và tăng băng thông vòng áp lên khoảng 120 Hz (phải kiểm lại ổn định ở lưới yếu và biến áp 8 %).
3. Hạ điểm đặt xuống 860 V: thêm 20 V phía trên nhưng pack tối đa còn khoảng 790 V khi có bù tải.

### Số liệu của phiên firmware ở bus 880 V (13/12/2026) — mô hình của phiên đó, tôi chưa chạy lại độc lập

Mã C thật + mô hình mạch lực của phiên firmware. Droop 2 % = 17,6 V ở 50 kW (bus xác lập 862,4–897,6 V); lệnh đặt bus kẹp 840–895 V; quá áp phần mềm 950 V tổng / 475 V mỗi nửa; thấp áp 700 V.

| Trường hợp (bước tải 0 ↔ 50 ↔ −50 kW) | Bus thấp nhất – cao nhất |
|---|---|
| 1 mô-đun, có droop, bù tải lọc 1 ms, KHÔNG giới hạn dốc | 837–930 V (nửa bus cao nhất 466 V) |
| 4 mô-đun chung bus, 4 biến áp riêng, không giới hạn dốc | 838–930 V |
| 4 mô-đun, lõi chung 25 %, không giới hạn dốc | 832–937 V |
| 4 mô-đun, lưới 342 V, không giới hạn dốc | 828–938 V |
| Có giới hạn dốc 10 MW/s | 847–899 V |
| Không droop + lõi chung 25 % (không phải mặc định) | cả 4 mô-đun ngắt quá áp ở 964 V |

Nhận xét của tôi:
- Với giới hạn dốc 10 MW/s (yêu cầu 10b) bus nằm trong dải 840–920 V và cách 1000 V của contactor hơn 100 V. Không có giới hạn dốc thì vượt dải 920 V, còn khoảng 12 V tới ngưỡng phần mềm 950 V → giới hạn dốc ở tầng DC/DC là điều kiện bắt buộc, không phải tuỳ chọn.
- Nửa bus cao nhất 472 V (droop 1 %, lõi chung) chỉ cách ngưỡng phần mềm 475 V có 3 V: dễ ngắt nhầm. Chưa xử lý.
- Droop phải bật: biến thể không droop ngắt ở 964 V.
- Số của hai mô hình khác nhau (mô hình Python của tôi: có bù tải, không giới hạn dốc 852–895 V; firmware: 837–930 V). Khác biệt chưa được đối chiếu; lấy số xấu hơn (của firmware) để đánh giá.
- Ngưỡng quá áp cứng thống nhất: **488 V mỗi nửa (976 V tổng)**, ước 971–981 V. Số 490/980 V ở bảng cũ là làm tròn.

### Đối chiếu hai mô hình khi mất bù tải (13/12/2026)

Phiên firmware báo: mất bù tải, có droop 17,6 V → bước tức thì 787–952 V; 10 MW/s 790–951 V; **2,5 MW/s 814–949 V, nửa bus 475 V → vẫn ngắt quá áp**. Mô hình của tôi lúc đầu cho 826–927 V ở 2,5 MW/s vì không có droop và không kiểm ngưỡng nửa bus. Sau khi thêm droop (xấp xỉ, theo công suất đặt lọc 10 ms):

| Mất bù tải, droop 17,6 V | Bus | Nửa bus cao nhất |
|---|---|---|
| 2,5 MW/s | 817–935 V | 469 V |
| 1 MW/s | 844–915 V | 459 V |
| 2,5 MW/s + vòng áp 120 Hz | 857–903 V | 453 V |

Kết luận: con số 2,5 MW/s trong yêu cầu 10c **không đủ** khi có droop (mô hình firmware: ngắt; mô hình của tôi: còn 15 V). Phương án: hạ dốc dự phòng xuống 1 MW/s (đề xuất của tôi, chờ firmware kiểm bằng mã thật), hoặc tạm bỏ droop khi mất bù tải, hoặc tăng băng thông vòng áp. Chưa đổi yêu cầu 10c; cần anh Hoài quyết sau khi firmware có số.

**Firmware kiểm bằng mã thật (13/12), mất bù tải, một mô-đun:** 2,5 MW/s + droop → 814–949 V, nửa bus 475 V, ngắt; 2,5 MW/s không droop → 829–932 V; **1 MW/s + droop → 841–919 V, nửa bus 461 V, đạt**; 1 MW/s không droop → 857–902 V. Cả hai mô hình cùng kết luận: dốc dự phòng phải là 1 MW/s, giữ droop. Chưa thử 4 mô-đun chung bus khi mất bù tải. Yêu cầu 10c vẫn ghi 2,5 MW/s, chờ anh Hoài quyết.

### 13/12 — 4 mô-đun chung bus, cả bốn mất bù tải (số của phiên firmware, mô hình của họ; tôi chưa chạy lại độc lập)

| Dốc mỗi mô-đun | Bus | Nửa bus cao nhất | Kết quả |
|---|---|---|---|
| 1 MW/s, droop 17,6 V | 839–920 V | 461 V | Chạy (biến áp riêng và lõi chung 25 %) |
| 2,5 MW/s, droop 17,6 V | 811–966 V | — | Cả 4 cắt quá áp |

Một mô-đun, 1 MW/s: 841–919 V. Chưa thử: chỉ một trong bốn mô-đun mất bù tải. Nguồn: `5-firmware/TOM-TAT-FIRMWARE.md` mục 18.6–18.7.

### 13/12 — chỉ MỘT trong 4 mô-đun mất bù tải (số của phiên firmware, mô hình của họ; tôi chưa chạy lại độc lập)

4 mô-đun chung bus, droop 17,6 V, mô-đun 2 mất bù tải (ff_load = 0), tải 0 → 200 → −200 → 50 kW.

| Dốc tải | Bus | Nửa bus cao nhất | Kết quả |
|---|---|---|---|
| 1 MW/s mỗi mô-đun | 857–924 V | 463 V | Cả 4 chạy (vượt dải 920 V 3–4 V) |
| 10 MW/s | 840–966 V | 481 V | Cả 4 cắt quá áp |
| Bước tức thì | 827–970 V | 482 V | Cả 4 cắt quá áp; 970 V cách ngưỡng cứng 976 V chỉ 6 V (mép thấp ước 971 V: 1 V) |

Hệ quả cho yêu cầu 10c: (1) tầng DC/DC phải lấy SlewLimit NHỎ NHẤT trong các mô-đun; (2) firmware cần ~300 ms để phát hiện mất bù tải, nên một lần đảo tải lớn rơi vào khoảng đó vẫn làm dừng cả trạm. Giới hạn phép thử: đặt ff_load = 0, chưa mô phỏng cảm biến Hall DC hỏng thật. Nguồn: `5-firmware/TOM-TAT-FIRMWARE.md` mục 18.8.

### Bổ sung 13/12 — Hall DC của một mô-đun hỏng (kết quả của phiên firmware, tôi không chạy lại)

Bốn mô-đun chung bus, tải 0 → 200 → −200 → 50 kW ở 10 MW/s, tầng DC/DC hạ xuống 1 MW/s sau khi nhận FfLost. Chi tiết: `5-firmware/TOM-TAT-FIRMWARE.md` mục 18.9.

| Kiểu hỏng | Phát hiện sau 300 ms, DC/DC phản ứng sau 100 ms (mặc định) | Phát hiện sau 50 ms, DC/DC phản ứng sau 20 ms |
|---|---|---|
| Đọc 0 | cả 4 mô-đun cắt quá áp, bus tới 968 V | chạy được, 845–940 V |
| Đọc một nửa | chạy (847–928 V) nhưng không phát hiện | chạy, 844–902 V |
| Kẹt giá trị cuối | cả 4 cắt quá áp (966 V) | **vẫn cả 4 cắt quá áp** |
| Kịch trần | mô-đun đó cắt quá dòng DC; 3 mô-đun còn lại không gánh nổi 200 kW, bus xuống 598 V | — |

Không báo nhầm trong 4 lượt đối chứng không hỏng. Hệ quả phiên firmware nêu, **chờ anh Hoài quyết**: (a) đổi thời gian phát hiện 300 → 50 ms; (b) tầng DC/DC phải phản ứng với FfLost trong khoảng 20 ms và lấy giới hạn dốc nhỏ nhất; (c) kiểu kẹt giá trị cần nguồn đối chiếu thứ hai, ví dụ công suất tầng DC/DC báo qua CAN. Phương án A ở mục (11) (chấp nhận khoảng hở 300 ms) theo kết quả này là không đủ.
