# 27 — Bảng đối chiếu hai khoảng cách cách điện trên bo P1 (để kỹ sư ký)

Bản nháp 13/12/2026. **Chưa đối chiếu được với bản gốc tiêu chuẩn: tôi không có IEC 60664-1 hay IEC 62477-1. Các giá trị "theo tiêu chuẩn" dưới đây ghi theo trí nhớ. Hồ sơ này không khẳng định bo đạt; kỹ sư phải mở bảng gốc và ký.**

## 1. Điều kiện áp dụng

| Thông số | Giá trị dùng | Nguồn |
|---|---|---|
| Điện áp làm việc giữa hai cực bus | 880 V DC danh định; 950 V ngưỡng mềm; tối đa 998 V trước khi chốt cứng cắt | Hồ sơ 25 mục 1 |
| Điện áp làm việc nửa bus | 440 V danh định; tối đa 499 V | Hồ sơ 25 |
| Loại cách điện | Chức năng (giữa các cực của cùng một mạch lực) | Thiết kế |
| Mức ô nhiễm | 2 (trong vỏ kín, có lọc bụi, bo phủ sơn bảo vệ ở vùng cao áp) | Giả định thiết kế; chưa có phép thử |
| Nhóm vật liệu | I (FR-4 CTI ≥ 600, anh Hoài duyệt 13/12) | Phải có chứng từ CTI của xưởng PCB |
| Độ cao lắp đặt | ≤ 2000 m | Giả định |
| Quá áp thoáng qua | Sau biến áp cách ly và chống sét trên bo P2; mức xung chịu đựng chưa xác định | **Chưa tính** |

## 2. Đường rò (creepage)

| Khe trên P1 | Điện áp | Giá trị trên bo | Giá trị theo tiêu chuẩn (trí nhớ, bảng đường rò của IEC 60664-1, ô nhiễm 2, nhóm I) | Kết luận |
|---|---|---|---|---|
| Giữa hai nhóm chân chênh nửa bus | ≤ 499 V, xếp vào bậc 630 V | 3,2 mm | 3,2 mm cho 630 V (500 V: 2,5 mm) | **Chưa đối chiếu bản gốc** |
| Giữa hai nhóm chân chênh cả bus | ≤ 998 V, xếp vào bậc 1000 V | 5,0 mm | 5,0 mm cho 1000 V (800 V: 4,0 mm) | **Chưa đối chiếu bản gốc**; biên tới bậc 1000 V chỉ 2 V ở góc xấu nhất |

Nếu xưởng không cấp được phíp nhóm I mà chỉ có nhóm IIIa (CTI 175–400), theo trí nhớ các giá trị tương ứng là 6,3 mm và 10 mm: bo P1 hiện tại không đạt.

## 3. Khe hở không khí (clearance)

Khe hở phụ thuộc mức xung chịu đựng, chưa xác định cho mạch sau biến áp cách ly. Theo trí nhớ (bảng khe hở của IEC 60664-1, trường không đều, ô nhiễm 2): 3,0 mm cho 4 kV; 5,5 mm cho 6 kV; 8,0 mm cho 8 kV. Hai khe 3,2 và 5,0 mm vì thế chỉ đủ nếu mức xung giữa các cực bus không quá 4 kV. **Kỹ sư phải xác định mức xung (hạng quá áp sau biến áp và chống sét) rồi mới kết luận.**

## 4. Việc kỹ sư cần làm

1. Mở bảng gốc, xác nhận hoặc sửa bốn con số ở mục 2 và ba con số ở mục 3.
2. Xác nhận loại cách điện là chức năng, và mức ô nhiễm 2 là đúng cho vỏ này.
3. Xác định mức xung chịu đựng giữa các cực bus.
4. Yêu cầu xưởng PCB cấp chứng từ CTI ≥ 600.
5. Ký: họ tên ................................ ngày ................ kết luận ................................

Các khe khác trên P1 (bus ↔ hạ áp, bus ↔ vỏ) là cách điện tăng cường, dùng 14 mm trở lên; không thuộc phạm vi hồ sơ này.
