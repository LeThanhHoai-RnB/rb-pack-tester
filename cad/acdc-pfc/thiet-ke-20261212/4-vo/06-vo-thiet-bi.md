# 06 — Vỏ và bố trí cơ khí mô-đun AC→DC 50 kW (bản rack 19 inch)

> Viết lại 13/12/2026 sau khi anh Hoài chọn ép về rack 19 inch. Bản nháp khái niệm, dựng bằng khối hộp bao. **Cần kỹ sư cơ khí duyệt** và làm bản vẽ chế tạo trước khi gia công. Thiết kế mới của Red-Blue. Các bản trước (680 × 800 × 300) xem lịch sử git; so sánh hai bản ở `16-ho-so-duyet-co-khi.md` mục 5.

> **Cập nhật 13/12/2026 — bản PA-1 (anh Hoài chọn):** tầng dưới nay là **kênh gió kín** chứa cánh tản nhiệt và 3 cuộn cảm thẳng hàng; toàn bộ khí cụ phía sau (bo R, cầu chì, cuộn lọc đồng pha, contactor, điện trở) dời lên trên nóc kênh (cao độ 131); sàn điều khiển và sàn sau cùng cao độ 245; cầu chì DC đặt cạnh nhau một tầng; thêm 2 quạt 80 × 38 và 1 quạt 60 có tấm lọc cho khoang điện tử; thêm tấm chắn giữa các bo driver (G-1). Vỏ vẫn 440 × 840 × 355, 108 khối, 0 chồng lấn, khoảng 105 kg. **Mô tả tầng và các khe ở các mục bên dưới là của bản trước khi có kênh kín; số liệu hiện hành xem `18-ho-so-phuong-an-duong-gio-tach-lop.md` mục 7 và `vo_data.py`.**

## 1. Tóm tắt

| Hạng mục | Giá trị |
|---|---|
| Kích thước thân vỏ | **440 × 840 × 355 mm** (rộng × sâu × cao) |
| Mặt trước | 482,6 × 355,6 mm (8U), hai tai rack thép 3 mm (GC-10) |
| Khối lượng ước tính | **~101 kg** (±15 %): 3 cuộn 300 µH 30 kg, vỏ thép 24 kg, tản nhiệt 9 kg |
| Vật liệu | Thép mạ kẽm; đáy và 4 vách 1,5 mm, nắp 1,2 mm, sàn điều khiển 1,5 mm, sàn sau 2 mm |
| Cấp bảo vệ mục tiêu | IP20 cho mô-đun (lỗ thông gió ≤ 5 mm); tủ ngoài lo chống bụi |
| Lắp tủ | Tủ rack 19 inch sâu ≥ 1000 mm. **Bắt buộc ray đỡ hoặc khay chịu ≥ 150 kg**; tai rack chỉ giữ, không chịu tải. Bốn mô-đun = 32U, vừa tủ 42U |
| Vận chuyển | Hai người không nâng tay được; cần xe nâng hoặc tay quay |

Số liệu rack (lọt lòng giữa hai trụ khoảng 450 mm, 1U = 44,45 mm, lỗ ở 6,35 / 22,225 / 38,1 mm trong mỗi U) **ghi theo trí nhớ về EIA-310, chưa đối chiếu tiêu chuẩn và tủ thật**.

## 2. File

| File | Nội dung |
|---|---|
| `ban-ve-3-hinh-chieu.png` / `.svg` | Hình chiếu bằng, đứng, cạnh, có kích thước bao và bảng khối |
| `rb-acdc-50kw-vo.step`, `.FCStd` | Mô hình 3D (các khối + vỏ) |
| `kiem-tra-va-cham.txt` | Kiểm chồng lấn giữa 91 khối: **0 cặp**; mọi khối nằm trong vỏ |
| `khoi-luong.csv` | Bảng khối lượng từng khối |
| `vo_data.py`, `gen_vo_step.py`, `gen_vo_banve.py` | Dữ liệu bố trí và hai bộ sinh |

Kiểm chồng lấn là kiểm hộp bao, không kiểm khe cách điện, bán kính uốn cáp hay lối vặn vít.

## 3. Chia tầng

Vỏ hẹp nên xếp theo tầng thay vì chia khoang trái/phải.

**Nửa trước (y 0–470):**

1. **Tầng gió (z 0–135):** 3 quạt 120 × 38 ở mặt trước → tản nhiệt 380 × 170 (3 mô-đun NPC bắt giữa đế; còn 25 mm tới cuộn cảm) → 2 cuộn 300 µH → khoang sau. Khe 26 mm hai bên tản nhiệt: bên trái đi 3 cáp pha (kẹp GC-13), cả hai bên phải bịt bằng tấm dẫn gió.
2. **Tầng lực (z 137–230):** bo P1 414 × 400 nằm ngang, cách vách mỗi bên 11,5 mm. Ba bo driver cắm đứng ở hàng chân mô-đun, giàn 24 tụ bus phía sau. Dưới giàn tụ có tấm cách điện 2 mm làm trần khoang gió. Hai quạt 80 mm ở mặt trước thổi dọc tầng này. Ba cảm biến Hall AC trên giá thép ở mép trước, phía trên P1.
3. **Tầng điều khiển (z 245–353):** sàn thép 1,5 mm (GC-03) đỡ bo C nằm ngang, nguồn phụ 24 V, cầu đấu XT1; giắc CAN, 24 V, E-STOP ở mặt trước. Sàn thép đồng thời là tấm chắn nhiễu giữa tầng lực và tầng điều khiển.

**Nửa sau (y 470–840):**

4. **Tầng dưới (z 0–170):** bên trái là phía lưới — bo rơ-le R dựng sát vách (sau tấm cách điện GC-09), đế cầu chì nhánh FB1–FB12, cuộn lọc đồng pha với cầu chì lưới F1–F3 trên giá (GC-04). Giữa là cuộn 300 µH thứ ba. Bên phải là phía DC — cầu chì F5/F6 xếp 2 tầng trên tấm GPO-3 (GC-12), 4 contactor ECK100B, Hall DC, cầu chì F4. Sát mặt sau là dải điện trở nạp, xả và dập bắt đáy vỏ.
5. **Tầng trên (z 175–353):** sàn thép 2 mm (GC-11) đỡ bo P2 và bo S nằm ngang. Cầu đấu lưới J1, cầu đấu DC J2, cọc PE và giắc 230 V phụ nằm trên mặt sau ở độ cao 250–320.

Bo P1 quay cạnh AC (cọc X1) về mặt trước, cạnh DC (cọc X2) về phía sau; hai thanh cái TC4/TC5 nối X2 thẳng ra cầu chì F5/F6.

## 4. Đường gió

Số liệu ở `7-lam-mat/09-lam-mat-quat-cach-dien.md`. Tóm tắt: 3 quạt cho khoảng 0,19 m³/s qua tản nhiệt; đế 76 °C và mối nối 104 °C ở góc xấu nhất (đế đã kéo dài 170 mm), nóng hơn bản 4 quạt 2 °C. Gió sau tản nhiệt chia cho 2 cuộn cảm phía trước rồi cuộn thứ ba, thoát qua cửa đục lỗ 320 × 130 ở mặt sau, phía dưới sàn sau. Tầng điều khiển và tầng trên phía sau **không có gió cưỡng bức**.

## 5. An toàn điện với vỏ

- Khoảng cách không khí thiết kế từ phần mang điện lực tới tôn: **≥ 20 mm**; chỗ hẹp hơn phải có tấm cách điện 2 mm. **Bản rack có ba chỗ hẹp hơn 20 mm, đều phải thêm tấm cách điện:** hai mép bo P1 cách vách 11,5 mm; mặt dưới sàn sau cách đầu cực cầu chì F6 khoảng 22 mm và cách cầu chì lưới 30 mm; đỉnh bo driver cách mặt dưới sàn điều khiển 19 mm.
- Ba bo driver chồng nhau 34 mm theo chiều dài, hai mặt bo cách nhau 20 mm, giữa hai pha có thể chênh 880 V: kiểm chiều cao linh kiện thật, có thể cần tấm chắn giữa các bo.
- Tản nhiệt, hai sàn thép, nắp, vỏ cuộn cảm nối về cọc PE M8 ở mặt sau bằng dây riêng hoặc vòng đệm răng; dây PE ≥ 16 mm².
- Nắp trên có công tắc liên động nối vào vòng E-STOP; nhãn cảnh báo điện áp cao và thời gian chờ xả tụ.

## 6. Chưa làm / chưa xác minh

1. Kích thước khối là giữ chỗ cho các linh kiện chưa chọn mã: cuộn cảm, cầu chì lưới và DC, điện trở công suất, cuộn lọc đồng pha, nguồn phụ. Nguồn phụ đã duyệt tăng lên 480 W nhưng khối trong mô hình vẫn cỡ 240 W; sàn điều khiển còn rộng chỗ.
2. Chưa có bản vẽ khai triển tôn hoàn chỉnh, vị trí lỗ theo linh kiện thật, đai ốc tán, tay nắm.
3. Chưa tính bền: đáy 1,5 mm đỡ 30 kg cuộn cảm, sàn sau, và cả khung khi nằm trên ray.
4. Chưa mô phỏng luồng khí; chưa kiểm tiếng ồn.
5. Thanh cái TC4/TC5, cáp lực và máng dây chưa có trong mô hình 3D. Lỗ luồn cáp qua hai sàn thép mới ghi chú, chưa định vị.
6. Ba pha không đối xứng: cáp của cuộn thứ ba (khoang sau) dài hơn và đi đường khác.
7. Khoảng 20 mm tới vỏ là giá trị thiết kế, chưa đối chiếu tiêu chuẩn.
8. Biến áp cách ly 50 Hz nằm ngoài vỏ này.

> **Cập nhật 13/12/2026 — D-1:** ba bo driver nay là 116 × 99 mm, **úp ngang** ngay trên từng mô-đun, cách mặt bo P1 11 mm, trên 4 trụ nhựa; không còn cắm đứng, không còn chồng nhau, không còn tấm chắn G-1. Giữa bo driver và P1 có tấm polycarbonate 0,5 mm (GC-14). Mô hình 118 khối, 0 chồng lấn. Các đoạn phía trên còn ghi "cắm đứng" hoặc "chồng nhau 34 mm" là bản cũ.
