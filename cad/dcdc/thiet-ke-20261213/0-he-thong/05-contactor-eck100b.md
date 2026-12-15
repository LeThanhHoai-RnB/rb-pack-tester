# 05 — Số liệu contactor TE ECK100B và hệ quả cho tầng DC→DC

Bản 13/12/2026, phiên `dcdc-he-thong`. Anh Hoài cho phép mở datasheet ngày 13/12/2026.

Nguồn: datasheet TE "High Voltage DC Contactor ECK100B Series", bản 11/24, 5 trang, đọc từ bản do nhà phân phối đăng ([SOS electronic](https://media.soselectronic.com/KatList/TE-Conn/ENG_DS_ECK100B_Datasheet_6.pdf)). Tôi trích chữ bằng `pdftotext`; file PDF không lưu vào repo. **Mức tin:** các ô đơn lẻ đọc rõ; riêng bảng "Contact ratings" bị xô cột khi trích chữ, tôi ghép 5 dòng tải với 5 số chu kỳ theo đúng thứ tự in — kỹ sư cần mở PDF nhìn lại bảng này. Hai đồ thị (dòng–thời gian và tuổi thọ–dòng) tôi không đọc được số.

## 1. Số liệu đọc được

| Hạng mục | Giá trị trong datasheet |
|---|---|
| Dòng mang liên tục | 150 A ở 40 °C (dây khuyến nghị 33,6 mm²); 100 A ở 85 °C (dây 21,2 mm²) |
| Điện áp đóng cắt lớn nhất | 1000 V DC |
| Tiếp điểm chính | 1 thường mở, hai chiều (không phân cực), kín khí, vỏ gốm |
| Sụt áp tiếp điểm ban đầu | 80 mV (ở 100 A, sau 1 phút) |
| Dòng ngắn mạch chịu được | 1500 A trong 30 ms; 1000 A trong 50 ms |
| Thời gian hút / nhả lớn nhất (23 °C) | 30 ms / 10 ms |
| Tuổi thọ cơ | 300.000 lần |
| Đóng/cắt có tải, **tải thuần trở** (bảng cần kiểm lại cột) | 100 A / 450 V: 6.000 lần · 100 A / 800 V: 1.000 lần · 100 A / 1000 V: 1.000 lần · 150 A / 1000 V: 100 lần · 300 A / 500 V: 5 lần |
| Khai báo CE (IEC 60947-4-1) | 50 A, loại DC-1, 6.050 lần |
| Cuộn 24 V | 0,249 A, 6 W; hút ở 18 V; tối đa 26,4 V; nhả ở 2,4 V. Không thấy ghi mạch tiết kiệm điện |
| Tiếp điểm phụ | 1 thường mở, 2 A / 30 V DC, tối thiểu 10 mA / 24 V. **Không ghi** là tiếp điểm gương hay dẫn hướng cưỡng bức |
| Chịu áp | 4300 Vrms giữa tiếp điểm chính hở, giữa tiếp điểm chính với cuộn và với tiếp điểm phụ; 750 Vrms giữa tiếp điểm phụ hở |
| Điện trở cách điện ban đầu | > 1 GΩ ở 1000 V; hết tuổi thọ khi < 50 MΩ |
| Nhiệt độ môi trường, cấp bảo vệ | −40 … 85 °C; IP67 |
| Lưu ý của hãng | Không lắp cọc chính quay xuống; cấp điện cuộn bằng sườn lên nhanh; **mắc diode cho cuộn có thể làm giảm khả năng đóng cắt**; đồ thị tuổi thọ là ngoại suy, tải thuần trở, nhiệt độ phòng |
| Không có trong datasheet | Số liệu cho tải cảm (hằng số thời gian L/R); dòng cắt lớn nhất một lần ngoài bảng trên; cầu chì khuyến nghị; độ cao |

## 2. Hệ quả cho thiết kế

| # | Hệ quả | Liên quan |
|---|---|---|
| 1 | **Dòng kênh nay là ±150 A (anh Hoài đổi O-02 ngày 13/12/2026).** Một ECK100B chỉ mang 150 A ở 40 °C, 100 A ở 85 °C; trong tủ không giữ được 40 °C → **một cái mỗi cực không đủ**. Phải mắc đôi (cần kỹ sư duyệt việc chia dòng), đổi loại (hồ sơ AC→DC ghi anh có TE ECP150B), hoặc hạ dòng liên tục theo nhiệt độ. Chưa ai quyết | O-02, `dcdc-phan-cung` |
| 2 | Dừng khẩn "mở rơ-le ngay" ở ≤ 100 A, ≤ 1000 V nằm trong bảng đóng cắt (1.000 lần, tải thuần trở); **ở 150 A / 1000 V chỉ còn 100 lần**. Thực tế sau khi khoá xung, dòng cuộn cảm tắt qua diode trước khi tiếp điểm nhả (≤ 10 ms), nên contactor thường cắt ở dòng gần 0. Số lần dừng khẩn có tải nên được đếm và báo khi gần 1.000 | C-10, F-16 |
| 3 | **Contactor không phải thiết bị cắt sự cố.** Trên 150 A chỉ còn 100 lần, ở 300 A chỉ 5 lần và chỉ tới 500 V. Khi van chập (F-03), dòng tăng theo (áp bus − áp pack) / điện cảm, tức cỡ kA mỗi ms; trong 10 ms nhả tiếp điểm dòng đã vượt xa khả năng cắt. **Cầu chì phải cắt trước**, và phải giữ dòng dưới mức chịu 1500 A / 30 ms hoặc 1000 A / 50 ms | F-03, F-04, D-11 |
| 4 | Vùng hở cần phần cứng xử lý: dòng quá tải 150–300 A kéo dài (cầu chì chưa kịp chảy, contactor cắt được rất ít lần). Hướng xử lý: mạch quá dòng cứng khoá xung ở khoảng 1,3–1,5 lần định mức để dòng không ở lại vùng này; nếu khoá xung mà dòng không tắt thì là van chập, khi đó chờ cầu chì chứ không trông vào contactor | `dcdc-phan-cung` |
| 5 | Datasheet chỉ cho tải thuần trở. Phía pack có điện cảm cáp; phía trong có cuộn cảm lọc. Cần mạch hấp thụ hoặc bảo đảm dòng đã tắt trước khi nhả — phần cứng đánh giá | `dcdc-phan-cung` |
| 6 | Tiếp điểm phụ không được hãng công bố là tiếp điểm gương. Phát hiện tiếp điểm dính không được chỉ dựa vào tiếp điểm phụ; phải so áp hai phía (đã có ở F-10, F-12) | F-10, F-12, `dcdc-firmware` |
| 7 | Cuộn hút không dùng diode song song trực tiếp; dùng kẹp áp cao hơn (AC→DC đã chọn TVS hai chiều 36 V + MOSFET) để giữ thời gian nhả | `dcdc-phan-cung` |
| 8 | Nhả ≤ 10 ms, hút ≤ 30 ms: firmware lấy các số này làm thời gian chờ tối thiểu khi kiểm tiếp điểm phụ | `dcdc-firmware` |
| 9 | Dây nối khuyến nghị 21,2 mm² cho 100 A ở 85 °C: cho nhánh mang 100 A. **Sửa 13/12/2026:** nhánh bus chỉ khoảng 61 A nên 16 mm² chấp nhận được nếu cơ khí tra bảng tải dòng ở nhiệt độ trong tủ; nhánh pack 150 A nay dùng ECK250B (phần cứng chọn) | `dcdc-co-khi` |
