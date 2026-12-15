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

## 8. Thứ tự lắp tổng (thêm 13/12, bản nháp cho kỹ sư cơ khí soát)

Chưa có bản vẽ lắp tổng dạng hình chiếu nổ: mô hình 3D mới ở mức khối. Thứ tự dưới đây thay tạm; hình tham chiếu là ba hình chiếu trong `4-vo/` và các bản vẽ GC. Mô-men siết lấy ở `bom/oc-vit-lap-rap.csv` (cột nguồn ghi rõ số nào đã có datasheet, số nào là giá trị chung).

| Bước | Việc | Chi tiết, bản vẽ | Kiểm trước khi sang bước sau |
|---|---|---|---|
| 1 | Thân vỏ: tán đai ốc, bắt tai rack, cọc nối đất | GC-01, GC-10 | Đo thông mạch các tấm vỏ về cọc PE |
| 2 | Tản nhiệt vào đáy kênh gió | GC-07 | Mặt lắp mô-đun sạch, không xước |
| 3 | Ba mô-đun NPC lên tản nhiệt, keo tản nhiệt | Hướng dẫn lắp của Vincotech (**chưa đọc**) | Siết hai bước, đúng mô-men của hãng |
| 4 | Ba NTC đầu cốt lên đế tản nhiệt | GC-07 | Đo điện trở NTC ở nhiệt độ phòng |
| 5 | Tấm cách điện, rồi bo P1 đặt lên chân mô-đun; hàn chân mô-đun | GC-05 | Bo nằm phẳng trên 14 trụ M4 trước khi hàn |
| 6 | Cuộn cảm, cuộn chặn đồng pha vào kênh gió; nóc kênh | GC-04, GC-13 | Cáp pha kẹp chắc, không chạm cánh tản nhiệt |
| 7 | Điện trở vỏ nhôm lên nóc kênh và giá điện trở | Mục 3 | Có keo tản nhiệt; đai ốc tán kín |
| 8 | Cầu chì DC, contactor, cầu chì lưới, cảm biến Hall | GC-08, GC-12 | Chiều mũi tên trên Hall đúng chiều dòng quy ước |
| 9 | Thanh cái TC4, TC5 | GC-06 | Đo lại chiều dài và vị trí uốn trên mẫu đầu tiên |
| 10 | Sàn sau: bo P2, bo S, bo R với tấm lót | GC-09, GC-11, GC-16 | Khe tới vỏ đúng theo mục 4 |
| 11 | Ba bo driver cắm lên P1, tấm cách điện dưới driver | GC-14, mục 7 | Cắm hết hành trình, trụ nhựa siết tay |
| 12 | Sàn điều khiển: bo C, nguồn 24 V | GC-03 | — |
| 13 | Quạt, tấm hướng gió, lưới lọc | GC-15 | Chiều gió đúng mũi tên trên quạt |
| 14 | Đi dây theo bảng cáp, gắn ống nhãn hai đầu | `6-dau-noi/bang-cap.md`, `bang-dau-day-theo-giac.md` | Soát từng dây theo bảng; kẻ vạch sơn sau khi siết |
| 15 | Thử trước khi đóng nắp | — | Thông mạch PE; đo cách điện mạch lực–vỏ; cấp 24 V riêng, kiểm bo C trước khi cấp lưới |
| 16 | Nắp | GC-02 | — |

Bảng bó dây (từ–đến, tiết diện, chiều dài, đầu cốt) đã có ở `6-dau-noi/bang-cap.md` (52 cáp) và `bom/BOM-bo-day.csv`; chiều dài là ước lượng ±30 %.

## 9. Nhãn cảnh báo điện áp dư (thêm 13/12, theo hồ sơ 29 phương án A)

| Nhãn | Vị trí | Nội dung |
|---|---|---|
| N1 | Mặt ngoài nắp, cạnh vít nắp | "NGUY HIỂM — ĐIỆN ÁP DC TỚI 1000 V. Sau khi cắt điện phải chờ ít nhất 10 phút. Đo điện áp bus trước khi chạm." |
| N2 | Trên sàn khoang điều khiển, cạnh lỗ nhìn Ø12 | "ĐÈN ĐỎ SÁNG = BUS CÒN ĐIỆN. Đèn tắt KHÔNG có nghĩa là an toàn: phải đo." |
| N3 | Trên tấm hướng gió giàn tụ | "TỤ BUS 880 V — đo DCP–DCN và từng nửa bus tại giắc X7 trước khi thao tác." |

Nhãn nền vàng chữ đen, vật liệu chịu 85 °C. Nắp bắt bằng vít cần dụng cụ. Lỗ nhìn gắn nắp nhựa trong để không lọt vật lạ xuống bo P1.
