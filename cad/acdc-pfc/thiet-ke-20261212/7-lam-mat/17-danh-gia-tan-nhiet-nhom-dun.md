# 17 — Đánh giá phương án B: tản nhiệt nhôm đùn tiêu chuẩn

Bản nháp 13/12/2026, làm theo yêu cầu của anh Hoài ("Giữ A, cho đánh giá thêm B xong báo lại tôi, nếu B dùng được ưu tiên chọn B"). **Chỉ là đánh giá: mô hình 3D, bản vẽ GC-07 và BOM vẫn là phương án A.** Tính bằng cùng mô hình giải tích và cùng giả định như A (`tinh_nhiet.py`; sai số ước 30–40 %). Cần kỹ sư duyệt và đo trên mẫu thật.

## 1. Kết luận

**B không dùng được trong khung rack 8U hiện tại.** Tiêu chí tôi đặt: ở 50 kW, lưới 342 V, môi trường 45 °C, quạt bình thường, đế tản nhiệt phải dưới ngưỡng giảm công suất 80 °C (A đang ở 76 °C). Cấu hình nhôm đùn tốt nhất còn nằm lọt trong vỏ cho đế 86 °C; cấu hình nhôm đùn thông thường cho 104–109 °C.

Lý do: A có 85 cánh với khe 3 mm (tỉ lệ cao/khe 30:1), nhôm đùn chỉ làm được khoảng 10:1, tối đa khoảng 15:1, nên cùng bề rộng 380 mm chỉ còn 33–48 cánh, diện tích trao đổi nhiệt còn chừng một nửa. Bề rộng bị khóa bởi rack 19 inch nên không bù được bằng cách làm rộng ra.

Đề xuất: **giữ A.** Nếu muốn tránh loại đặt làm, hướng đáng tra tiếp là cụm tản nhiệt có quạt bán sẵn trong catalogue (mục 5), không phải thanh nhôm đùn trơn.

## 2. Nhôm đùn làm được hình học nào

| Thông số | Giá trị dùng để tính | Nguồn |
|---|---|---|
| Tỉ lệ cao cánh / khe | khoảng 10:1 là thông thường; tới khoảng 12:1; giới hạn nêu trong một tài liệu hãng là dưới 15:1 | Kết quả tìm kiếm web 13/12 (các bằng sáng chế về tản nhiệt đùn và một bảng thông số của hãng); **chưa đối chiếu với một nhà đùn cụ thể** |
| Bề dày cánh ở đỉnh | từ khoảng 1,3 mm; cánh cao 90 mm thực tế dày 2–3 mm ở gốc, vát dần | Như trên; con số 2–3 mm ở gốc là theo trí nhớ |
| Bề rộng profile | Catalogue Webra ghi có profile rộng 15–473 mm, cao 11–135 mm | Trang sản phẩm Webra trên shop.amstechnologies.com (qua tìm kiếm, chưa mở từng profile) |
| Profile cụ thể rộng ~380 mm, cánh ~90 mm | **Chưa tìm thấy mã nào**; các kết quả tìm được đều nhỏ hơn nhiều | — |

Với cánh cao 90 mm: tỉ lệ 10:1 cho khe 9 mm; 13:1 cho khe 7 mm; 15:1 cho khe 6 mm.

## 3. Kết quả tính (50 kW, lưới 342 V, 45 °C; đế rộng 380 mm, cánh cao 90 mm, 3 quạt)

| Cấu hình | Số cánh | Trở nhiệt | Đế / mối nối, bình thường | Đế / mối nối, hỏng 1 quạt | Tổn hao giữ được với đế ≤ 80 °C |
|---|---|---|---|---|---|
| **A — cánh ghép, khe 3, dày 1,5, đế dài 170** | 85 | 0,025 K/W | **76 / 104 °C** | 80 / 108 °C | 100 % |
| B1 — đùn thông thường 10:1 (khe 9, dày 2,5), dài 170 | 33 | 0,051 | 109 / 137 °C | 117 / 145 °C | ~55 % |
| B2 — đùn tỉ lệ cao 13:1 (khe 7, dày 2,5), dài 170 | 40 | 0,042 | 98 / 126 °C | 104 / 132 °C | ~66 % |
| B3 — đùn ở giới hạn 15:1 (khe 6, dày 2,0), dài 170 | 48 | 0,037 | 92 / 120 °C | 98 / 126 °C | ~74 % |
| B3, đế dài 195 (hết chỗ trong vỏ) | 48 | 0,035 | 89 / 117 °C | 94 / 122 °C | ~80 % |
| B3, dài 195, quạt áp cao hơn (0,10 m³/s, 450 Pa) | 48 | 0,033 | 86 / 114 °C | 91 / 119 °C | ~85 % |
| B2, dài 195, quạt áp cao hơn | 40 | 0,037 | 91 / 119 °C | 97 / 125 °C | ~76 % |
| B2, dài 195, cánh cao 110 (phải nâng tầng lực 20 mm) | 40 | 0,038 | 93 / 121 °C | 98 / 126 °C | ~73 % |
| B3, đế dài 300 (vỏ phải sâu thêm ~130 mm), quạt thường | 48 | 0,028 | 80 / 108 °C | 85 / 113 °C | ~100 % |
| B3, đế dài 300, quạt áp cao hơn | 48 | 0,026 | 78 / 106 °C | 82 / 110 °C | ~106 % |

Ghi chú cho bảng:

- Giới hạn thiết kế của mối nối là 125 °C; ngưỡng giảm công suất ở đế 80 °C, ngưỡng cắt 90 °C.
- Cột cuối là tổn hao mô-đun cho phép so với 1266 W cần ở góc xấu nhất, ước tuyến tính theo độ tăng nhiệt của đế. Tổn hao không tỉ lệ thẳng với công suất, nên công suất liên tục giữ được sẽ cao hơn tỉ lệ này một chút; chưa tính riêng.
- Hai dòng đế dài 300 mm là **lạc quan**: mô hình coi cả đế đồng nhiệt, trong khi ba mô-đun chỉ chiếm một dải 47 mm giữa đế; đế 15 mm không trải nhiệt đều được ra 300 mm.
- Ở lưới 400 V và 30 °C (điều kiện thường gặp) các cấu hình B2, B3 đều chạy được 50 kW; chỗ không đạt là góc xấu nhất mà yêu cầu thiết kế đang lấy.

## 4. Hệ quả nếu vẫn chọn B

| Hạng mục | Nhận xét |
|---|---|
| Kích thước | B1–B3 dài 170–195 lọt trong vỏ hiện tại, không chồng lấn mới. Đế 300 mm thì hai cuộn cảm phải lùi 130 mm, vỏ sâu khoảng 970 mm thay vì 840 |
| Khối lượng | Nhẹ hơn A khoảng 1–2 kg (ít cánh hơn) |
| Công suất | Trong vỏ hiện tại phải hạ công suất liên tục ở góc xấu nhất: còn khoảng 55–85 % tổn hao cho phép tuỳ cấu hình |
| Quạt | Quạt áp cao hơn chỉ lấy lại khoảng 3 °C; không cứu được B |
| Ghép nhiều thanh | Hai thanh 190 mm thì đường ghép nằm đúng dưới mô-đun giữa: không chấp nhận được. Phải là một thanh rộng 380 mm (máy đùn lớn) hoặc ba thanh ~127 mm, mỗi mô-đun một thanh |
| Gia công còn lại | Cắt theo chiều dài; **phay phẳng mặt lắp mô-đun** (mặt đùn thô thường không đạt 0,05 mm / 100 mm); khoan và ta-rô 6 lỗ M5 + 3 lỗ M4. Không cần khuôn nếu dùng profile có sẵn; profile riêng thì phải làm khuôn đùn |
| Tính "tiêu chuẩn" | B3 (15:1) đã ở sát giới hạn công nghệ và chưa tìm thấy mã có sẵn; thực chất cũng là hàng đặt |

## 5. So A với B và các hướng khác

| | A — cánh ghép / cánh xẻ (hiện hành) | B — nhôm đùn trong vỏ hiện tại | B′ — cụm tản nhiệt có quạt bán sẵn |
|---|---|---|---|
| Đạt 50 kW ở góc xấu nhất | Có, dư 4 °C | **Không** | Chưa biết |
| Nguồn hàng | Đặt theo bản vẽ ở xưởng tản nhiệt; không cần khuôn | Profile có sẵn hoặc đùn riêng | Mã catalogue |
| Gia công | Xưởng làm trọn | Cắt, phay mặt, khoan/ta-rô | Khoan/ta-rô |
| Rủi ro | Giá và thời gian giao chưa hỏi; chưa có nhà chế tạo | Phải hạ công suất hoặc làm vỏ sâu hơn | Chưa tra: có vừa bề rộng 380 mm và chiều cao tầng gió không |

Về câu hỏi gốc của anh: loại A **không phải đúc hay phay CNC nguyên khối**. Cánh ghép (ép hoặc dán cánh nhôm tấm vào đế có rãnh) và cánh xẻ (xẻ cánh từ phôi nhôm) là hai công nghệ thông dụng của các xưởng tản nhiệt, làm theo kích thước đặt mà không cần khuôn. Nó vẫn là hàng đặt, không có sẵn trên kệ.

B′ — một số hãng bán cụm tản nhiệt kèm quạt cho mô-đun công suất, bên trong dùng profile cánh rỗng hoặc cánh ép dày đặc, trở nhiệt ghi trong catalogue. Tôi **chưa tra mã cụ thể**; đây là theo trí nhớ. Nếu anh muốn tránh hàng đặt thì nên tra hướng này trước khi cân nhắc B.

## 6. Nguồn

- Tìm kiếm web 13/12/2026 về giới hạn hình học nhôm đùn: các bằng sáng chế Mỹ số 6009938, 6050332, 6671172 (qua image-ppubs.uspto.gov) và một bảng thông số hãng do công cụ tìm kiếm tóm tắt; tôi không mở từng văn bản.
- Trang Webra trên shop.amstechnologies.com: dải kích thước profile.
- Kết quả tính: chạy bản sao `tinh_nhiet.py` với khe, bề dày cánh, chiều dài đế và quạt thay đổi; file gốc và `ket-qua-nhiet.txt` vẫn là của A.
