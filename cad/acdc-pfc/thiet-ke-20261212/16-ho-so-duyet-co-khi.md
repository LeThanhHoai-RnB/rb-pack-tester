# 16 — Hồ sơ duyệt bước 4: bố trí cơ khí (bản 13/12/2026)

> Bản nháp do máy lập. Cần kỹ sư cơ khí và kỹ sư điện tử công suất duyệt, lắp thử với linh kiện thật trước khi gia công. Chưa có phép đo nào.

## 1. Hiện trạng (đã làm xong trên máy)

| Hạng mục | Kết quả | File |
|---|---|---|
| Bố trí vỏ 680 × 800 × 300 theo 9 bo mới | 91 khối, **0 cặp chồng lấn**; ước 101 kg | `4-vo/vo_data.py`, `4-vo/rb-acdc-50kw-vo.step`, `4-vo/ban-ve-3-hinh-chieu.png` |
| Danh sách cáp | 52 cáp + 3 chỗ cắm, 199 lõi, kiểm 130 mạng với schematic: **0 lỗi** | `6-dau-noi/` |
| Bản vẽ gia công nháp | 9 chi tiết (thêm giá Hall GC-08, tấm cách điện bo R GC-09) | `9-gia-cong/co-khi/` |

Thay đổi so với bản trước: bo P1 470 × 400 (mặt bo cao 137, mô-đun flow2 cách tản nhiệt 12 mm); bo G 156 × 82; P2 325 × 205; S 206 × 104; contactor K1 thay bằng bo rơ-le R 250 × 122 dựng sát vách trái; 4 contactor ECK100B, 2 cầu chì DC, cầu chì nhánh xả và 4 cảm biến Hall chuyển từ bo P1 ra khung; cầu chì dây đo FS1–3 nằm trên bo P2.

Kiểm chồng lấn là kiểm HỘP BAO. Chưa kiểm: khe cách điện giữa phần mang điện và vỏ, bán kính uốn cáp 35 mm², lối vặn vít, luồng gió thật.

## 2. Các điểm cần anh Hoài chọn

### 2.1 Đường cáp pha từ cuộn cảm tới bo P1 (quan trọng nhất)

Cọc AC X1 của P1 nằm ở mép TRƯỚC bo, còn 3 cuộn cảm nằm dưới giàn tụ phía sau tản nhiệt. Cáp pha 35 mm² (mang xung PWM 880 V) phải đi vòng dọc vách trái rồi lên mép trước, ước 0,8–1,2 m mỗi pha tuỳ pha (bảng cáp ghi 650 mm là đoạn dài hơn trong hai đoạn trước/sau cảm biến, không phải tổng).

- **A. Giữ như hiện nay** (đề xuất cho mẫu thử đầu): không sửa PCB; chấp nhận cáp dài, đo nhiễu khi chạy thử; cáp đi sát vỏ, xa dây tín hiệu.
- B. Sửa P1 lần sau để cọc AC ra mép sau/giữa bo, ngay trên cuộn cảm: cáp còn ~250 mm, nhiễu ít hơn; phải đi lại vùng pha của P1 và chia lại mặt DC.
- C. Dời 3 cuộn cảm lên phía trước (trước tản nhiệt): không đủ chỗ trong vỏ 800 sâu, phải tăng chiều sâu ~150 mm và chắn gió vào tản nhiệt. Không khuyên.

### 2.2 Vị trí 3 cảm biến Hall AC

- **A. Trên giá thép ở mép trước, phía trên bo P1, xen giữa 2 quạt 80 mm** (đang vẽ; đề xuất): không chắn gió tản nhiệt; thêm 1 chi tiết gia công (GC-08).
- B. Dưới sàn, khe giữa quạt và tản nhiệt: không cần giá, nhưng chắn khoảng 40 % cửa gió vào cánh tản nhiệt ở đoạn đó.
- C. Đưa Hall trở lại bo P1 (loại hàn bo): gọn nhất, nhưng phải sửa P1 và chọn lại cảm biến.

### 2.3 Bo rơ-le R

- **A. Dựng đứng sát vách trái, sau tấm cách điện 2 mm** (đang vẽ; đề xuất): chiếm ít diện tích sàn. Phải hỏi Omron hướng lắp cho phép của G9KA (rơ-le nằm ngang).
- B. Nằm ngang trên sàn: rơ-le đúng chiều thông thường, nhưng phải dời cuộn lọc đồng pha và giá cầu chì lưới; khoang sau AC không còn chỗ dự phòng.

### 2.4 Cầu chì DC F5, F6

Hai cầu chì NH1XL dài 192,5 mm không đặt cạnh nhau được mà vẫn cách contactor ≥ 30 mm, nên đang **xếp 2 tầng** trên sứ đỡ (đề xuất). Phương án khác: tăng bề rộng vỏ 40 mm, hoặc đổi sang cầu chì trụ 14×65/22×58 có đế (phải chọn lại mã, kiểm khả năng cắt DC).

## 3. Chưa làm / chưa xác minh

- Thanh cái: `4-vo/08-thanh-cai.md` và GC-06 mới đổi tên tuyến và chiều dài ước lượng; danh sách cáp hiện dùng dây mềm cho mọi tuyến lực. Cần chốt tuyến nào dùng thanh cái.
- Giá/sứ đỡ cầu chì DC, đế contactor, kẹp cáp, máng dây: chưa vẽ.
- Cọc OUT_P (X2.3) trên P1 thừa từ bản trước, để trống; bỏ ở lần sửa PCB sau.
- Bo S đứng cách vách thép 2 mm (hộp bao): cần tấm cách điện hoặc trụ cao hơn ở phía cao áp.
- Kích thước cầu chì lưới F1–F3, cuộn lọc đồng pha, cuộn cảm 300 µH, điện trở công suất, nguồn phụ vẫn là hộp giữ chỗ (chưa chọn mã).
- Tính nhiệt (`7-lam-mat/`) chưa chạy lại theo bố trí mới; quạt 80 mm tầng trên nay thổi qua giá Hall.
- Chiều cao tụ bus lấy 70 mm theo số liệu footprint; mã tụ chưa chốt.

## 4. Quyết định 13/12/2026

Anh Hoài duyệt cả 4 điểm ở mục 2 theo đề xuất (nguyên văn: "Duyệt theo đề xuất"): 2.1 giữ đường cáp pha như hiện nay cho mẫu thử đầu, đo nhiễu khi chạy thử; 2.2 Hall AC trên giá mép trước; 2.3 bo R dựng đứng sát vách trái (còn phải hỏi Omron hướng lắp G9KA); 2.4 cầu chì DC xếp 2 tầng.

## 5. Đổi sang khung rack 19 inch (anh Hoài chọn phương án C, 13/12/2026: "làm C đi")

Mục 1–3 ở trên mô tả vỏ 680 × 800 × 300 (bản trước). **Bản hiện hành là khung rack 440 × 840 × 355 mm (8U).** Bốn quyết định ở mục 4 vẫn giữ.

| Hạng mục | Bản 680 | Bản rack 19 inch |
|---|---|---|
| Kích thước bao | 680 × 800 × 300 | **440 × 840 × 355** (mặt trước 482,6 × 355,6 = 8U, có tai rack) |
| Bo P1 | 470 × 400 | **414 × 400**, bước mô-đun 140 → 122 mm; DRC 0 vi phạm, 0 chân hở; đã xuất lại file sản xuất |
| Tản nhiệt / quạt | 440 × 140, 4 quạt 120 | **380 × 170, 3 quạt 120** (đế dài 170 mm: anh Hoài duyệt 13/12) |
| Nhiệt (mô hình giải tích, lưới 342 V, 45 °C) | đế 74 °C, Tj IGBT 102 °C | **đế 76 °C, Tj 104 °C**; hỏng 1 quạt: 80 / 108 °C |
| Khoang điều khiển | bên phải vách ngăn | **tầng trên phía trước, trên sàn thép ở z = 245** (bo C nằm ngang, nguồn phụ, XT1) |
| Cuộn cảm 300 µH | 3 cuộn ngang hàng dưới P1 | 2 cuộn dưới P1 + **1 cuộn ở khoang sau** (3 cuộn rộng 450 > 437 lọt lòng) |
| Bo P2, bo S | P2 trên 4 trụ, S trên vách | **cả hai nằm trên sàn thép sau ở z = 175** |
| Kiểm | 91 khối, 0 chồng lấn, 101 kg | **91 khối, 0 chồng lấn, ước 101 kg**; đấu nối 52 cáp, 0 lỗi |
| Bản vẽ gia công nháp | 9 | **13** (thêm tai rack GC-10, sàn sau GC-11, tấm đỡ cầu chì DC GC-12, kẹp cáp pha GC-13; GC-03 nay là sàn điều khiển) |
| Thanh cái | 7 thanh dự kiến | **2 thanh** (P1 → cầu chì DC); còn lại dùng cáp vì phải xuyên sàn thép |

### Điểm yếu mới của bản rack — cần kỹ sư xem

1. **Biên nhiệt mỏng hơn 2 °C (sau khi kéo dài đế).** Tản nhiệt hẹp hơn 14 % và bớt một quạt. Đế chỉ còn cách ngưỡng giảm công suất (80 °C) 1 °C. Đã chạy thử ba cách: cánh cao 110 mm gần như không lợi (79 / 107 °C); **đế dài 170 mm thay vì 140 cho 76 / 104 °C** (đề xuất, còn đủ chỗ); quạt áp cao hơn cho 77 / 105 °C. **Anh Hoài duyệt đế 170 mm ("kéo dài lên 170 mm") — đã áp dụng:** mô hình 3D 0 chồng lấn, còn 25 mm tới cuộn cảm; bản vẽ GC-07 và BOM đã sửa.
2. **Khe hai bên P1 chỉ 11,5 mm tới vách thép**; cáp pha đi trong khe 26 mm bên trái tản nhiệt. Chưa kiểm khe cách điện thật.
3. **Ba cuộn cảm không còn đối xứng**: pha C (cuộn ở khoang sau) có đường cáp khác hai pha kia.
4. **Bo driver G-A/G-B/G-C chồng nhau 34 mm theo chiều dài**, hai mặt bo cách nhau 20 mm (trước là 16 mm chồng). Giữa hai pha có thể chênh 880 V: phải kiểm chiều cao linh kiện thật trên bo G, có thể cần tấm chắn cách điện.
5. **Khoang sau phía AC chật**: bo R – đế cầu chì – cuộn cảm thứ ba cách nhau 4 mm (hộp bao).
6. **Khoang điều khiển phía trên không có gió cưỡng bức**; nguồn phụ toả khoảng 25 W. Cần khe thoáng trên nắp hoặc trích gió.
7. **Khối lượng ~99 kg**: tai rack không chịu được, bắt buộc ray đỡ hoặc khay ≥ 150 kg. Bốn mô-đun = 32U, vừa tủ 42U.
8. Số liệu rack (lọt lòng 450, lỗ 6,35 / 22,225 / 38,1 trong mỗi U) **ghi theo trí nhớ về EIA-310, chưa đối chiếu tiêu chuẩn**.
9. Sàn thép khoang sau nằm trên cầu chì DC (khe 22 mm tới đầu cực F6) và trên cầu chì lưới (30 mm): cần tấm cách điện dưới sàn.

## 6. Cập nhật 13/12/2026 — PA-1 và G-1 đã chọn và dựng lại

Anh Hoài chọn PA-1 (kênh gió kín, cuộn cảm trong kênh) và G-1 (tấm chắn giữa các bo driver). Kết quả dựng lại và 8 điểm yếu còn lại: `18-ho-so-phuong-an-duong-gio-tach-lop.md` mục 7. Các điểm yếu ở mục 5 liên quan tới "gió lớn thổi qua khí cụ phía sau", "ba pha không đối xứng" và "cầu chì DC xếp 2 tầng" đã hết; các điểm về biên nhiệt, khe tới vách, khối lượng, kích thước rack theo trí nhớ vẫn còn.

## 7. Cập nhật 13/12/2026 — D-1 thay G-1

Bo driver úp ngang trên mô-đun (116 × 99, cách P1 11 mm). Điểm 4 ở mục 5 (ba bo driver chồng nhau 34 mm) và tấm chắn G-1 **không còn**. Thay vào đó có tấm cách điện 0,5 mm giữa bo driver và P1 (GC-14). Hồ sơ: `22-ho-so-phuong-an-driver-nam-ngang-va-gian-tu.md` mục 7.
