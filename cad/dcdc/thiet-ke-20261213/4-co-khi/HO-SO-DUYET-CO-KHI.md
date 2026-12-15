# Hồ sơ duyệt cơ khí — tầng DC→DC ±150 A và tủ PA-1 (việc 6)

Bản 3, 13/12/2026, phiên `dcdc-co-khi`. Thay bản 2. Mới ở bản 3: bên trong mô-đun bố trí lại theo `1-phan-cung/giao-cho-co-khi.md` bản 2 (đã có layout bo thật); nhiệt tính lại và **không còn đạt ở 150 A**.

**Chưa gia công được.** Điều kiện để gia công: (1) kỹ sư cơ khí duyệt hồ sơ này, (2) kỹ sư điện duyệt khe hở, tiết diện và cầu chì, (3) anh Hoài duyệt mã linh kiện ở `1-phan-cung/03-ho-so-chon-ma.md` và phiên phần cứng có kích thước thật, (4) lắp thử một mô-đun không điện.

## 1. Đã quyết (anh Hoài, 13/12/2026)

| # | Việc | Quyết định | Lời anh |
|---|---|---|---|
| 1 | Đóng gói tầng DC→DC | PA-1: mỗi kênh một mô-đun rack 19 inch riêng | "PA-1, theo đề xuất" |
| 2 | Cầu chì, contactor phía pack | Trong từng mô-đun DC→DC | như trên |
| 3 | Biến áp cách ly | Khoang riêng đặt sàn, sát Tủ 1 | như trên |
| 4 | Cổng ra pack | Cọc bu-lông sau nắp có khóa liên động, cho mẫu đầu | như trên |
| 5 | Tản nhiệt DC→DC | Dùng lại tản nhiệt cánh ghép của AC→DC | "Dùng lại cánh ghép" |
| 6 | Dòng mỗi kênh | ±150 A, làm lại hồ sơ cơ khí | "±150 A, làm lại" |

Phiên hệ thống báo đã sửa O-02 thành ±150 A ở soát chéo lượt 2.

## 2. Thay đổi so với bản 1

| Hạng mục | Bản 1 (±100 A) | Bản 2 (±150 A) |
|---|---|---|
| Vỏ mô-đun | 440 × 700 × 311 (7U), 69 kg | **440 × 840 × 355 (8U), 87 kg** — cùng bao ngoài với mô-đun AC→DC |
| Kênh gió | Cao 120 suốt chiều sâu | Cao 120 ở nửa trước, nâng bậc lên 187 ở nửa sau cho cuộn cảm cao 180 |
| Cuộn cảm | 130 × 130 × 115, 7 kg | 150 × 200 × 180, 12 kg (ước của phiên phần cứng) |
| Bán dẫn, bo lực, tụ | 2 mô-đun 107 × 47; bo 330 × 250; 9 tụ | 2 mô-đun 152 × 62,5; bo 360 × 300 (bản 3: bo PD 146 × 362 theo layout); 10 tụ 60 × 45 × 57,5 |
| Contactor pack | ECK100B | Loại 250 A (đề xuất), kích thước chưa có |
| Cáp pack | 35 mm² | 50 mm² trong mô-đun, 70 mm² ra cọc pack |
| Tủ 2 | Còn dư 4U | **Đầy 42U, không còn chỗ dự phòng** |

### Thay đổi ở bản 3 (theo layout thật của phiên phần cứng)

- Bo lực nay là bo PD 146 × 362 mm, bắt lên cực của hai mô-đun bán dẫn và vươn 362 mm về phía trước. Vì vậy tản nhiệt lùi về giữa vỏ (cách mặt trước 380 mm), hai cuộn cảm đặt cạnh nhau phía sau thay vì nối đuôi.
- Hai mô-đun bán dẫn đặt sát nhau, cách tâm 90 mm, trục dài dọc chiều gió.
- Phía pack phải theo định mức 1000 V DC (D-18): cáp đã là loại 1,5 kV; cọc pack M10, tấm đỡ cọc và khoảng cách hai cọc chưa kiểm theo 1000 V.
- Toạ độ lỗ bắt mô-đun trên tản nhiệt (GD-08) lấy từ số phiên phần cứng đọc ở ảnh bản vẽ datasheet, chưa ai đo lại.
- Contactor bus, nạp mềm, điện trở, rơ-le xả, cảm biến dòng pack, 10 đế cầu chì dây đo chuyển lên nửa trước, hai bên bo PD. Tầng sau còn Hall, 4 cầu chì, 2 contactor pack, bo đo áp 230 × 104.
- Điện trở xả đổi sang 5,6 kΩ cỡ 300 W theo phiên hệ thống, chuyển xuống bắt dưới nóc kênh gió trước để có gió (kích thước giả định, chưa có mã).
- Thêm nguồn ±15 V (chỗ giữ) ở khoang điều khiển. Vỏ ngoài không đổi: 440 × 840 × 355, ước 88 kg.

## 3. Đã kiểm

| Việc | Cách kiểm | Kết quả |
|---|---|---|
| Chồng lấn trong mô-đun | FreeCAD, từng cặp khối, thể tích chung > 1 mm³ | 70 khối, 0 cặp chồng lấn, 0 khối ngoài vỏ |
| Chồng lấn trong tủ | Như trên | 57 khối, 0 cặp chồng lấn |
| Phép kiểm có bắt được lỗi không | Chèn cố ý một khối đè | Mô-đun báo 1 cặp, tủ báo 1 cặp: bắt được |
| Bản vẽ khớp mô hình | Cùng đọc `vo_data.py`, `tu_data.py` | Kích thước bao khớp theo cách sinh; sau bản 3 mới xem bằng mắt 3 hình chiếu mô-đun, chưa xem lại từng bản GD |
| Nhiệt | Mô hình giải tích, 4 mức tổn hao, hỏng 1 quạt, có kể lan tỏa nhiệt theo vị trí mô-đun thật | **Không đạt ở 333 V / 150 A: đế khoảng 84 °C** (ngưỡng 80 °C); đạt ở 100 A và 62,5 A (`lam-mat/03-lam-mat.md`) |
| Danh sách cáp | Tự kiểm trùng mã, đầu cực bỏ trống | 48 + 60 cáp, 0 lỗi; chưa đối chiếu schematic (phiên phần cứng nay đã có netlist khung — việc còn nợ) |

Tủ 2800 × 1200 × 2000 mm gồm khoang biến áp, ước 2,3 tấn, trong đó biến áp 1 tấn là số theo trí nhớ.

## 4. Chưa kiểm

1. **Khe hở không khí và đường rò** giữa phần mang điện 880 V với vỏ và giữa hai cực: chưa tra tiêu chuẩn, chưa đo trong mô hình. Phép kiểm chồng lấn chỉ cho biết các khối không đè nhau.
2. **Bán kính uốn cáp** 50 và 70 mm²: dây và thanh đồng trong mô-đun chưa vẽ 3D.
3. **Lối vặn vít và lối đưa dụng cụ**: chưa kiểm.
4. Rung, vận chuyển, độ võng sàn và ray đỡ dưới tải 87 kg: chưa tính.
5. Dòng khí thật (CFD), ảnh hưởng của bậc kênh gió, nhiệt độ cuộn cảm: chưa tính.
6. Điện cảm vòng cáp bus tới kênh: phiên hệ thống tính tay khoảng 1,1–1,2 µH (chưa kiểm); tôi chưa tính lại và chưa có chiều dài cáp thật.
7. Tải sàn nhà xưởng cho 2,3 tấn: chưa xét.
8. Hình phối cảnh của mô-đun và của tủ đã sinh lại nhưng tôi chưa xem lại bằng mắt sau khi đổi sang 8U (3 hình chiếu thì đã xem).

## 5. Trả lời danh sách kiểm của phiên hệ thống (`0-he-thong/03-ke-hoach-kiem-chung.md` mục 3.3)

| # | Câu hỏi | Trả lời |
|---|---|---|
| 1 | Cơ sở chọn tiết diện cáp | Theo trí nhớ về bảng dòng cho phép, chưa tra tiêu chuẩn. Bảng ở `dau-noi/04-day-va-dau-noi.md` mục 2 |
| 2 | Khe hở cho 880 V với đất | Chưa kiểm. Cơ sở điện áp theo phiên hệ thống là 976–1000 V so với vỏ (mạng nổi). Sau soát chéo lượt 2 tôi đã dịch cầu chì, cảm biến dòng, điện trở, cầu chì dây đo ra xa vách: hộp bao linh kiện mang điện nay cách vách bên ít nhất 30 mm (trước là 10–14 mm), cách nắp 50 mm; 30 mm giữa hai thân cầu chì, 20 mm từ mép bo lực tới vách bậc kênh gió, cọc pack cách nhau 90 mm. Các con số này là khoảng cách hộp bao, **chưa đối chiếu tiêu chuẩn**; khoảng cách xuống sàn thép bên dưới chỉ là bề dày tấm cách điện |
| 3 | Cầu chì, contactor, điện trở có trong mô hình 3D | Có: 4 cầu chì, 2 ECK100B (bus, nạp mềm), 2 contactor pack 250 A, điện trở nạp mềm, điện trở xả, rơ-le xả. Trừ ECK100B, kích thước đều là chỗ giữ |
| 4 | Chân liên động giắc pack (F-23) | Đáp ứng một phần: công tắc nắp che cọc pack. Không biết cáp đã bắt chặt phía pack hay chưa |
| 5 | Lưu lượng gió so với tổn hao | Ở 1,7 kW mỗi mô-đun (150 A): đế dưới mô-đun khoảng 84 °C, **không đạt**; 100 A: 71 °C, đạt |
| 6 | Khóa liên động cửa, nhãn, đèn báo điện áp (F-24) | Công tắc cửa và nắp có trong vòng dừng khẩn; nhãn cảnh báo và thời gian chờ xả có trong yêu cầu. Đèn báo còn điện áp: một đèn ở mặt trước mỗi mô-đun (trong cụm giắc mặt trước, cáp W220) và một đèn cho mỗi cặp cọc pack ở ngăn ra pack (cáp C710), sáng trực tiếp từ điện áp. Lỗ lắp đèn chưa vẽ; nhãn chờ xả ghi "chờ 2 phút" (đề xuất của phiên hệ thống, chờ kỹ sư an toàn duyệt) |
| 7 | Nối đất, tách CAN và 24 V khỏi cáp lực | Lực ở mặt sau, điều khiển ở mặt trước; trong mô-đun đi hai tầng khác nhau. Dây chưa vẽ 3D nên chưa kiểm được chỗ giao nhau |
| 8 | Số nào đo, số nào ước | Từ datasheet (do phiên phần cứng đọc): mô-đun bán dẫn, tụ film, ECK100B, chiều dài cầu chì pack. Ước: cuộn cảm, bo lực, bo driver. Chưa có: contactor pack, cảm biến dòng pack, cầu chì bus, điện trở. Biến áp và chiều dài cáp là ước của tôi |
| 9 | Không dùng ảnh khảo sát, không chép kích thước | Đúng. Không có ảnh khảo sát trong thư mục; kích thước tự đặt hoặc lấy từ hồ sơ của Red-Blue và datasheet linh kiện mua ngoài |
| 10 | Số khối, số chồng lấn, ngày | Mô-đun 70 khối / 0; tủ 57 khối / 0; ngày 13/12/2026 |

## 6. Điểm yếu cần kỹ sư xem trước

1. **Nhiệt không đạt ở 150 A.** Với vị trí mô-đun theo layout thật, đế dưới mô-đun khoảng 84 °C ở 333 V / 150 A (ngưỡng 80 °C); công thức lan tỏa ghi theo trí nhớ, chưa kiểm. Quyết định hiện có (giữ tản nhiệt, firmware giảm dòng khi đế > 75 °C) được đưa ra khi con số là 78 °C; với số mới, ước dòng liên tục ở 333 V chỉ còn khoảng 115–120 A khi phòng 45 °C. Cần anh Hoài xét lại. 150 A liên tục chỉ bảo đảm sau khi đo trên mẫu. Phiên phần cứng ghi: 80 °C là mục tiêu họ tự đặt; giới hạn mô-đun ứng với tản nhiệt khoảng 100 °C, ở 84 °C mối nối ước 133 °C (giới hạn 150 °C), dự phòng mỏng.
   Đường lực trong mô-đun cũng dài hơn: đầu ra của bo PD nằm ở phía trước, cọc pack ở mặt sau, nên cáp 50 mm² từ cuộn cảm về bo PD và từ bo PD ra cầu chì pack mỗi đoạn khoảng 0,5–0,8 m. Phiên phần cứng chấp nhận độ dài này về mạch (lập luận theo sơ đồ, chưa mô phỏng), yêu cầu hai cực đi sát nhau; đoạn phải ngắn là cực AC của mô-đun → cuộn cảm qua Hall (xung 440 V, 16 kHz), đi xa dây tín hiệu, bo SD, bo C.
2. **Tủ 2 đầy 42U.** Thêm bất kỳ thiết bị nào (bộ giám sát cách điện lớn hơn dự kiến, nguồn 24 V lớn) thì phải chuyển ngăn điều khiển sang Tủ 1 (còn dư 6U) hoặc dùng tủ cao hơn.
3. **Kích thước chưa có:** contactor pack 250 A, cảm biến dòng pack, cầu chì bus, điện trở. Cuộn cảm mới là ước thô (phiên phần cứng ghi độ tin thấp). Cuộn cảm lớn hơn 150 × 200 × 180 thì phải sửa kênh gió.
4. **Mô-đun 87 kg**, nặng hơn mục tiêu bảo trì ban đầu (65 kg) nhưng vẫn nhẹ hơn mô-đun AC→DC (105 kg). Phải có xe nâng hoặc bàn nâng.
5. **Cầu chì pack:** phiên phần cứng ghi loại đề xuất chưa có căn cứ cắt được dòng sự cố qua cuộn cảm. Bốn cầu chì đặt trên một tấm GPO-3, hai cái kề nhau có thể chênh 880 V.
6. **Contactor:** định mức cắt của hãng là tải trở; dừng khẩn mở rơ-le ngay khi đang mang dòng qua cuộn cảm chưa có căn cứ (phiên phần cứng nêu).
7. **Cáp 50 mm² cho 150 A** là sát theo trí nhớ; có thể phải lên 70 mm², khi đó bán kính uốn trong mô-đun là vấn đề.
8. **Cáp bus tới kênh:** phiên hệ thống chấp nhận không đặt cầu chì nhánh ở thanh cái, có điều kiện (cáp ≤ 1 m, hai cực đi riêng, cách điện kép) và còn chờ phiên phần cứng kiểm I²t. Cách đi cáp đã được phiên hệ thống phân xử: hai cáp song song cách tâm 30–40 mm, ≤ 1 m; chờ phiên phần cứng xác nhận. Contactor bus một cực: phiên hệ thống xác nhận giữ nguyên.
9. Rơ-le an toàn, nguồn 24 V, bộ điều khiển trạm: chưa có mã, chỉ để ngăn. Board giám sát cách điện RB chưa có kích thước.
11. **Soát chéo lượt 2 của phiên hệ thống** (`0-he-thong/04-soat-cheo.md` bảng 2.3): M-2 đã dịch linh kiện xa vách nhưng chưa tra tiêu chuẩn; M-3 đã thêm cáp đầu vào vòng dừng khẩn; M-4 đã thêm cáp cho board giám sát; M-7 đã định vị trí đèn, chưa vẽ lỗ, chưa có số giây chờ xả; M-1 (nhiệt), M-6 (số theo trí nhớ), M-9 (kiểm hộp bao) vẫn còn nguyên.
10. Khung tủ, khoang biến áp, cửa, quạt hút nóc tủ: mới là khối bao. Kích thước rack EIA-310 ghi theo trí nhớ.

## 7. Việc kỹ sư cơ khí cần làm

- Soát GD-01 đến GD-14, thêm bù gấp, dung sai, lỗ linh kiện thật.
- Dựng dây và thanh đồng trong 3D, kiểm khe hở, bán kính uốn, lối vặn vít.
- Tính ray đỡ và sàn cho 87 kg và 105 kg; tính tải sàn.
- Chọn tủ rack thật và sửa cao độ lỗ thanh cái theo tủ đó.
- Xét dùng chung thân vỏ và tai rack giữa mô-đun DC→DC và AC→DC (cùng bao ngoài 440 × 840 × 355).
