# 21 — Yêu cầu lắp ráp (bản đầu)

Bản nháp 13/12/2026. Anh Hoài quyết đưa ba việc "làm được ngay" vào hồ sơ ("đưa vào"). Các ý này rút từ so sánh bố trí với hai máy tham khảo (tài liệu 20), chỉ ở mức cách làm chung. Cần kỹ sư xem lại trước khi dùng cho sản xuất.

## 1. Cố định linh kiện bằng keo

| Chỗ | Yêu cầu |
|---|---|
| Giàn tụ bus (24 tụ) | Chấm keo silicone trung tính giữa các thân tụ kề nhau và ở chân tụ, sau khi hàn và thử điện xong. Không bít van an toàn trên đỉnh tụ; không để keo lấp khe gió giữa các tụ quá một phần ba chiều cao |
| Tụ film, tụ hộp lọc, rơ-le trên bo R, cuộn chặn trên bo | Chấm keo ở chân đế |
| Đầu cắm tín hiệu có khóa | Chấm keo khóa sau khi thử xong; loại bóc được |
| Loại keo | Silicone đóng rắn trung tính (không axit axetic), chịu ≥ 150 °C, UL 94 V-0 |

## 2. Đánh dấu vít lực và nhãn dây

- Mọi vít, đai ốc mạch lực (cọc bo P1, cầu chì, contactor, cầu đấu, thanh cái, bo R) siết đúng mô-men theo datasheet linh kiện rồi kẻ **vạch sơn** liền từ đầu vít sang chi tiết. Vạch lệch là dấu hiệu lỏng.
- Mỗi cáp có **ống nhãn ở cả hai đầu**, ghi mã cáp và điểm đấu theo `6-dau-noi/danh-sach-cap.csv` (ví dụ `W04 · R-X5 → L2`).
- Dây cổng và dây đo đi xoắn đôi, buộc vào tai đỡ, không đi chung bó với cáp lực.

## 3. Điện trở công suất

- Điện trở tỏa nhiệt **liên tục** (ba điện trở dập Rd của bộ lọc) bắt trực tiếp lên nóc kênh gió bằng thép, có keo tản nhiệt; nóc kênh được gió lớn làm mát từ phía dưới.
- Điện trở làm việc **ngắn hạn** (nạp AC, nạp DC, xả) đặt trên giá ở tầng trên các điện trở dập.
- Lỗ bắt điện trở trên nóc kênh dùng đai ốc tán kín để không thủng kênh gió.

## 4. Tấm lót cách điện

| Bo | Tấm lót | Bản vẽ |
|---|---|---|
| Bo P1 | Tấm 2 mm trên nóc kênh | GC-05 |
| Bo R | Tấm 2 mm giữa bo và vách trái | GC-09 |
| Bo P2, bo S | Tấm 1 mm trên sàn sau, rộng hơn mép bo 4 mm | **GC-16 (mới)** |
| Cầu chì DC | Tấm GPO-3 6 mm | GC-12 |
| Lỗ xuyên nóc kênh | Ốc siết cáp nhựa, không để cáp chạm mép thép | — |

## 5. Phủ bảo vệ bo

Theo tài liệu 09 mục 6b: phủ bo G, S, R, vùng cao áp bo P2 và vùng chân mô-đun bo P1; che giắc và điểm đo.

## 6. Chưa có trong tài liệu này

Trình tự lắp, mô-men từng loại vít, quy trình thử sau lắp, tài liệu bảo trì.

## 7. Bo driver úp ngang (D-1, thêm 13/12)

- Thứ tự: siết mô-đun lên tản nhiệt và hàn bo P1 xong mới lắp bo driver. Bo driver che hai vít tháp của mô-đun; muốn siết lại phải rút bo driver ra.
- Mỗi bo driver đứng trên 4 trụ **nhựa** M3 × 11 mm. Không dùng trụ kim loại.
- Luồn tấm cách điện polycarbonate 0,5 mm (GC-14) vào giữa bo driver và bo P1 trước khi cắm.
- Ba bo G-A, G-B, G-C khác nhau về tên mạng nhưng cùng hình dạng: dán nhãn pha lên bo và lên P1 để không cắm nhầm.
- 24 điện trở cân bằng nằm ở mép sau bo P1, ngoài hầm gió giàn tụ: không chấm keo dính điện trở vào tụ.
