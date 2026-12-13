# 18 — Hồ sơ chọn phương án: đường gió, chống bụi ẩm và tách lớp

Bản nháp 13/12/2026, theo sáu yếu tố anh Hoài nêu và lệnh "Giao sửa". **Đây là bảng phương án ở mức khái niệm để anh chọn; chưa dựng lại 3D, bản vẽ, danh sách cáp.** Các con số là ước lượng bằng tay hoặc từ mô hình giải tích; cần kỹ sư cơ khí và kỹ sư điện tử công suất duyệt.

## 1. Hiện trạng so với ba yếu tố cấu trúc

| Yếu tố anh nêu | Bố trí hiện hành (rack 8U) | Đánh giá |
|---|---|---|
| 1. Gió lưu lượng lớn chỉ chạm nhôm tản nhiệt | Sau tản nhiệt, 0,19 m³/s thổi thẳng qua 3 cuộn cảm rồi khoang sau: bo rơ-le R, cầu chì, contactor, điện trở. Khe quanh bo P1 không kín nên một phần gió lọt lên tầng lực | **Chưa đạt** |
| 2. Bo mạch và mô-đun điều khiển chỉ nhận gió nhỏ | Tầng lực có 2 quạt 80 mm (chưa có lọc); tầng điều khiển và tầng trên phía sau (bo P2, bo S) chưa có gió | **Chưa đạt** |
| 3. Tách lớp: điều khiển → động lực → quạt và nhôm | Nửa trước đúng thứ tự (trên: điều khiển; giữa: bo P1; dưới: gió). Nửa sau trộn: khí cụ lực nằm trong đường gió ở tầng dưới | **Đạt một nửa** |

Tôi đồng ý với đánh giá của phiên chính ở cả ba điểm. Thêm một điểm tôi tự thấy: mô hình nhiệt hiện tại tính sức cản của cuộn cảm bằng một hệ số chung, trong khi hai cuộn 150 mm đặt ngang hàng chiếm khoảng hai phần ba tiết diện tầng gió; lưu lượng thật có thể thấp hơn 0,19 m³/s.

## 2. Phần chung cho mọi phương án

- **Kênh gió kín** bằng tôn từ mặt trước tới mặt sau: quạt 120 mm → cánh tản nhiệt → cửa thoát. Mặt trên kênh là đế tản nhiệt và một tấm tôn kín; các mối ghép dán gioăng. Bo mạch và khí cụ nằm ngoài kênh.
- **Khoang điện tử kín tương đối, áp dương nhẹ:** quạt nhỏ hút qua tấm lọc bụi thay được, thổi vào khoang; gió ra qua khe có lưới ở mặt sau. Bụi không vào qua khe hở vì áp trong cao hơn ngoài.
- **Lưu lượng nhỏ cần cho khoang điện tử:** tầng lực 200–250 W, khí cụ phía sau ước 100–150 W, tầng điều khiển 40–50 W, tổng khoảng 400–450 W. Để gió nóng thêm không quá 10 K cần khoảng 0,04 m³/s, tức một phần năm lưu lượng kênh chính. Ước 2 quạt 80 × 38 có lọc cho tầng lực và khoang sau, 1–2 quạt 60 mm có lọc cho tầng điều khiển. Lưu lượng quạt qua tấm lọc là theo trí nhớ, chưa có đường cong thật.
- **Tụ bus:** trước nay vốn không nằm trong gió lớn; nhiệt độ tụ phụ thuộc 2 quạt 80 mm. Thêm lọc làm lưu lượng giảm, nên phải đổi sang quạt dày 38 mm hoặc thêm một quạt. Chưa tính nhiệt độ vỏ tụ.
- **Nguồn 24 V:** thêm tối đa khoảng 10–15 W; nguồn 480 W đã duyệt là thừa.
- **Bo P1 và các bo khác: không đổi** trong cả ba phương án.

## 3. Ba phương án

| | PA-1 — Kênh kín, cuộn cảm nằm trong kênh | PA-2 — Kênh kín chỉ có nhôm, cuộn cảm đổ keo áp vách kênh | PA-3 — Cuộn cảm ra khay riêng ngoài mô-đun |
|---|---|---|---|
| Ý tưởng | Kênh kín chứa cánh tản nhiệt và 3 cuộn cảm; mọi bo mạch, contactor, cầu chì, điện trở ra ngoài kênh | Trong kênh chỉ có cánh nhôm. Cuộn cảm đổ keo trong hộp nhôm, bắt lên vách kênh; vách này có cánh phía trong kênh | Mô-đun chỉ còn kênh nhôm; 3 cuộn cảm và cuộn lọc đồng pha vào một khay 3U đặt dưới mô-đun, có quạt riêng |
| Yếu tố 1 | Đạt với bo mạch và khí cụ. **Cuộn cảm vẫn nằm trong gió lớn** | **Đạt đúng nguyên văn** | Đạt trong mô-đun; khay cuộn cảm vẫn là gió thổi qua cuộn |
| Yếu tố 2, 3 | Đạt | Đạt | Đạt |
| Kích thước | Ước vẫn 8U × 19 inch, sâu 840. Cuộn cảm thứ ba xuống kênh nên tầng khí cụ phía sau rộng chỗ hơn | 8U rất chật; **nhiều khả năng phải 9U** (400 mm) vì cả 3 cuộn cảm phải dời ra nửa sau, nằm trên kênh | Mô-đun 8U (có thể rút sâu còn khoảng 700) + khay 3U = 11U mỗi kênh; **4 kênh = 44U, không vừa tủ 42U** |
| Nhiệt cuộn cảm (ba cuộn ước 340–450 W) | Như hiện nay: gió 50 °C thổi trực tiếp. Cuộn phải tẩm chân không, cách điện cấp H, chịu bụi | Phải truyền 115–150 W mỗi cuộn qua keo xuống đế hộp; vách có cánh cần trở nhiệt khoảng 0,04 K/W, tức gần như một tản nhiệt đặt làm thứ hai. **Chưa kiểm được bằng số**; phụ thuộc nhà chế tạo cuộn cảm | Dễ: khay riêng, gió riêng |
| Nhiệt bán dẫn | Không đổi (đế 76 °C) | Kênh dài thêm và có thêm cánh: ước mất 5–8 % lưu lượng, đế nóng thêm khoảng 1 °C | Tốt hơn một chút (kênh thông thoáng) |
| Số quạt | 3 × 120 + 2 × 80 có lọc + 1–2 × 60 có lọc | Như PA-1 | Như PA-1, thêm 2 quạt trong khay |
| Khối lượng | Khoảng 100 kg, như hiện nay | Khoảng 110 kg (keo và hộp nhôm) | Mô-đun khoảng 65 kg + khay khoảng 40 kg |
| Đấu nối | 6 đầu dây cuộn cảm xuyên vách kênh qua ốc siết cáp kín. Cuộn lọc đồng pha, cầu chì lưới, điện trở phải dời: làm lại khoảng 15 cáp | Ba pha đối xứng trở lại; cáp pha vẫn dài 0,6–0,9 m. Làm lại phần lớn cáp lực | Cáp mang xung PWM 880 V chạy giữa khay và mô-đun, dài hơn 1 m: **nhiễu xấu hơn rõ**, phải dùng cáp bọc lưới |
| Hàng đặt riêng | Cuộn cảm kiểu thông thường (vốn đã phải đặt) | Cuộn cảm đổ keo hộp nhôm + vách có cánh: đắt hơn, ít nhà làm | Thêm một vỏ khay |
| Rủi ro chính | Bụi bám cuộn cảm làm cuộn nóng dần: cần vệ sinh định kỳ | Nhiệt cuộn cảm chưa chứng minh được; có thể không vừa 8U | Nhiễu, và số U trong tủ |

## 4. Đề xuất

**Chọn PA-1.** Lý do:

- Giải quyết phần chính của mối lo: bo mạch, tụ, contactor, cầu chì không còn nằm trong gió bẩn lưu lượng lớn.
- Giữ được 8U, không đổi bo mạch nào, không thêm rủi ro nhiệt mới.
- Cuộn cảm là linh kiện quấn dây tẩm vec-ni, chịu bụi tốt hơn nhiều so với bo mạch. Đặt cuộn cảm trong kênh gió cùng tản nhiệt là cách làm phổ biến ở biến tần công nghiệp (nhận định theo kinh nghiệm chung, không trích nguồn).

Điểm PA-1 **không** đáp ứng: yếu tố 1 đọc theo nguyên văn ("gió chỉ đi qua phần nhôm"). Nếu nơi lắp đặt nhiều bụi dẫn điện hoặc ẩm cao và anh muốn đúng nguyên văn thì chọn PA-2, chấp nhận khả năng lên 9U và phải làm việc với nhà chế tạo cuộn cảm trước khi chốt.

Không đề xuất PA-3.

## 5. Việc sẽ làm sau khi anh chọn

1. Dựng lại `4-vo/vo_data.py` và mô hình 3D theo phương án chọn; kiểm chồng lấn và chiều cao thật (8U hay 9U).
2. Thêm sức cản thật của cuộn cảm và của tấm lọc vào mô hình nhiệt; tính nhiệt độ gió khoang điện tử và ước nhiệt độ vỏ tụ.
3. Làm lại danh sách cáp, bản vẽ gia công (thêm vỏ kênh gió, khung lọc), BOM (quạt nhỏ, tấm lọc, ốc siết cáp).
4. Cập nhật hồ sơ 16 và các tài liệu vỏ, làm mát.

## 6. Câu hỏi cho anh

Chọn PA-1 (đề xuất), PA-2 hay PA-3?

## 7. Quyết định và kết quả dựng lại (13/12/2026)

**Anh Hoài chọn PA-1** ("Chọn PA-1 và G-1, làm tiếp đi"). Đã dựng lại mô hình khối, tính lại nhiệt, danh sách cáp, bản vẽ, BOM. Vẫn là thiết kế trên máy, cần kỹ sư cơ khí duyệt.

| Hạng mục | Kết quả |
|---|---|
| Kích thước vỏ | **Giữ nguyên 440 × 840 × 355 (8U)** |
| Kiểm chồng lấn (FreeCAD) | 108 khối, **0 cặp chồng lấn**, bao linh kiện nằm trong vỏ |
| Khối lượng ước | khoảng 105 kg (trước 101 kg) |
| Kênh gió | Tầng dưới z 0–129: lưới lọc thô → 3 quạt 120 → cánh tản nhiệt → 3 cuộn cảm **thẳng hàng** (x 145–295, hai bên còn 141 mm cho gió) → cửa sau. Nóc kênh thép 2 mm dán gioăng |
| Tầng lực (trước) | Không đổi: bo P1, driver, tụ; 2 quạt 80 × 38 có lọc G3 |
| Tầng khí cụ (sau, trên nóc kênh) | Bo R, đế cầu chì nhánh, cuộn lọc đồng pha, cầu chì lưới, cầu chì DC (nay **đặt cạnh nhau một tầng**, bỏ xếp chồng), 4 contactor, Hall DC, điện trở |
| Tầng trên | Sàn điều khiển và sàn sau cùng cao độ 245; bo C, nguồn, XT1 / bo P2, bo S; 1 quạt 60 có lọc |
| Nhiệt bán dẫn (342 V, 45 °C) | Lưu lượng 0,180 m³/s (trước 0,188); đế 77 °C, Tj 105 °C (trước 76 / 104). Một quạt hỏng: 80 / 108 °C. Hệ số cản của cuộn cảm và lưới lọc là **giả định** |
| Gió khoang điện tử | Cần khoảng 0,036 m³/s cho 400 W (tầng lực + khí cụ) để nóng thêm 10 K. Hai quạt 80 × 38 qua tấm lọc ước cho 0,03 m³/s → nóng thêm khoảng 12 K, tức khoảng 57 °C ở môi trường 45 °C. Lưu lượng quạt qua lọc là **theo trí nhớ, chưa có đường cong quạt** |
| Đấu nối | 52 cáp + 3 chỗ cắm, 199 lõi, 130 mạng: **0 lỗi**, 20 lưu ý |
| Bản vẽ gia công | 14 bản; mới: GC-04 nóc kênh gió, GC-14 tấm chắn bo driver; bỏ giá cầu chì lưới |
| BOM | 264 dòng; thêm quạt 60, tấm lọc G3, 6 ốc siết cáp M25, gioăng, sơn phủ bo |

Ba pha nay **đối xứng hơn** bản trước (ba cuộn cảm thẳng hàng trên trục giữa), nhưng dây từ cuộn sau cùng về mô-đun dài hơn cuộn đầu khoảng 330 mm.

### Điểm yếu còn lại của bản PA-1

1. Biên nhiệt vẫn mỏng: đế 77 °C so với ngưỡng giảm tải 80 °C; một quạt hỏng là chạm ngưỡng.
2. Cuộn cảm thứ hai và thứ ba nhận gió đã nóng bởi cuộn trước (ước 51 → 53 → 55 °C); nhiệt độ dây quấn chưa tính.
3. Tầng khí cụ phía sau chật: nhiều khe 3–5 mm giữa các khối (cuộn lọc đồng pha ↔ tấm đỡ cầu chì DC, cầu chì lưới ↔ điện trở). Phần AC (trái) và DC (phải) cách nhau chỉ bằng tấm GPO-3; cần kỹ sư kiểm khe cách điện thật.
4. Sàn sau cách đỉnh bo R ít, và che phía trên khí cụ: thao tác thay cầu chì phải tháo sàn sau hoặc làm sàn kiểu bản lề. Chưa thiết kế.
5. Bo S cách cầu đấu DC J2 chỉ 2 mm trên mô hình khối.
6. Nhiệt độ vỏ tụ bus chưa tính; phụ thuộc quạt 80 mm thật.
7. Bo C hiện chỉ có 1 đường tốc độ quạt; nay có 6 quạt. Chưa sửa bo.
8. Độ kín của kênh (gioăng, ốc siết cáp, khe quanh đế tản nhiệt) chỉ kiểm được trên mẫu thật.

**Bổ sung 13/12:** điểm yếu 6 (nhiệt tụ bus) đã tính, kết luận đạt khi có tấm hướng gió (anh Hoài quyết thêm): xem `7-lam-mat/09` mục 8. Mô hình nay 114 khối, 0 chồng lấn; 15 bản vẽ; BOM 268 dòng.

> **13/12/2026:** G-1 đã được thay bằng D-1 (bo driver úp ngang) — xem hồ sơ 22 mục 7. GC-14 nay là tấm cách điện giữa bo driver và P1. Tổng 16 bản vẽ.
