# TÓM TẮT — phiên `dcdc-he-thong` (hệ thống, yêu cầu, giao diện, kiểm chứng tầng DC→DC)

Cập nhật 13/12/2026. Toàn bộ là tài liệu trên giấy: **chưa có gì được mô phỏng, chạy thử hay đo**. Không commit.

## Đã làm

| File | Nội dung |
|---|---|
| `00-yeu-cau-dcdc.md` | 12 yêu cầu đã chốt (C-01…C-12, có nguồn file:dòng); 16 yêu cầu hệ quả (D-01…D-16, do tôi suy ra, chưa ai duyệt); 16 mục O-01…O-16 **đã duyệt theo đề xuất 13/12/2026**; 3 câu hỏi Q1–Q3 |
| `01-giao-dien.md` | Giao diện với bus / AC→DC (điện, dốc công suất, thứ tự khởi động, dừng, dừng khẩn), với trạm (khung bản tin CAN, ID = gốc AC→DC + 0x10 + m), với pack (hai kiểu tiền nạp, đo áp trước khi đóng). Tất cả là đề xuất |
| `02-fmea-va-an-toan.md` | 26 kiểu lỗi cấp hệ thống: phát hiện, phản ứng, ai chịu trách nhiệm; 6 điểm chưa có lớp bảo vệ hoặc thiếu số |
| `03-ke-hoach-kiem-chung.md` | Ma trận yêu cầu ↔ 4 mức kiểm; danh sách soát xét cho phần cứng, firmware, cơ khí |
| `04-soat-cheo.md` | Lượt 1: 10 chỗ lệch, 5 số cũ còn sót, 9 yêu cầu chưa ai nhận |
| `05-contactor-eck100b.md` | Số liệu datasheet TE ECK100B (anh Hoài cho mở 13/12) và 9 hệ quả; bảng đóng cắt có tải cần kỹ sư nhìn lại cột |
| `06-giam-sat-cach-dien.md` | Giám sát cách điện cấp trạm (anh Hoài giao 13/12): yêu cầu, trình tự theo pha, 6 mục G-01…G-06 **đã duyệt theo đề xuất 13/12/2026**, 6 điểm hở. Chưa chọn thiết bị |

## Đã chốt 13/12/2026 (anh Hoài: "Theo đề xuất" cho O-01…O-16)

4 kênh × 50 kW; **±150 A** (anh Hoài đổi sau, ghi ở phiên phần cứng và cơ khí; trước đó duyệt ±100 A ở phiên này); mạch lực phương án B (xếp chồng); pack 50–800 V; CC / CV / CP trong mô-đun; áp ±0,1 %, dòng ±0,2 % thang đo; gợn dòng ≤ 1 %; cho ghép song song bằng lệnh trạm; đáp ứng ≤ 10 ms; cầu chì và contactor hai cực phía pack; tiền nạp không điện trở; mỗi kênh có contactor + nạp mềm phía bus; gió cưỡng bức; hiệu suất ≥ 98 %; một bộ giám sát cách điện cấp trạm; CAN 500 kbit/s chung đường với AC→DC.

## Đã chốt thêm 13/12/2026 (anh Hoài: "Theo đề xuất")

- Q2-1: pack đủ công suất tới khoảng 770 V (số ước, phần cứng tính lại), trên đó tới 800 V giảm công suất. Q2-2: hiệu suất ≥ 98 % từ 500 V, ≥ 96,5 % toàn dải. Q2-3: rơ-le xả loại thường đóng, áp dụng cả AC→DC. Q2-4: firmware giảm dòng khi đế > 75 °C hoặc mất quạt; 150 A liên tục chỉ bảo đảm sau khi đo trên mẫu. Q2-5: giữ giảm dốc theo số mô-đun AC→DC sẵn sàng.
- IM-01…IM-05 (board giám sát cách điện RB): xem `imd/TOM-TAT.md`. Bước 2 (thuật toán chịu BMS + phân tích hỏng hóc) đã làm: không BMS đạt; **có BMS chưa đạt**, cần số liệu đo cách điện của BMS thật.

## Câu hỏi chờ anh Hoài

0. **Q3-3 (bản sửa) và Q3-4** ở `04-soat-cheo.md` mục 2.10 — Q3-4: chưa có watchdog cứng và khoá cứng chống ngược cực. Q3-3 gốc (mục 2.8): số nhiệt mới của cơ khí là 84 °C ở 333 V / 150 A, không đạt — 150 A liên tục ở áp thấp chưa có cơ sở.
1. Bảng **Q3-1, Q3-2** trong `04-soat-cheo.md` mục 2.7: cáp bus tới mô-đun không có cầu chì nhánh (chưa kiểm được); lỗi cách điện phía pack không thấy khi khoá xung.
2. Số liệu về cách và nhịp BMS đo cách điện (cho board IMD; hồ sơ pack bảo mật, không ghi vào repo).

## Soát chéo lượt 2 (13/12/2026, trên giấy, ba thư mục còn đang đổi)

Chi tiết: `04-soat-cheo.md` mục "Lượt 2". Đã nhắn cả ba phiên. Nặng nhất: phần cứng thiếu cầu chì bus cực âm, chưa có khoá cứng ngược cực và watchdog cứng, xả tụ 81 s khi mất 24 V; firmware còn chạy 100 A (chưa test 150 A), nhiều đường khoá xung tức thì không qua dốc; cơ khí nhiệt sát ngưỡng, chưa tra khe hở, vòng dừng khẩn thiếu cáp từ cửa / nắp / nút. Trước khi đẩy repo công khai: bỏ đường dẫn máy trong `1-phan-cung/tools/pcblib.py` và file nhị phân trong `5-firmware/build/`.

## Điểm còn hở

1. Ba con số quan trọng là **tính tay, chưa mô phỏng**: bus tăng 38–150 V/ms khi AC→DC ngừng nhận lúc đang xả (D-02); tải đường CAN khoảng 26 %; dòng phía bus khoảng 60 A.
2. Dừng khẩn của DC→DC là bước tải tức thì với AC→DC; chưa biết AC→DC có cắt quá áp không (H2).
3. Chưa có số dòng ngắn mạch cả cụm → phối hợp cầu chì–contactor chưa làm được. ECK100B không cắt được sự cố (300 A chỉ 5 lần ở 500 V): cầu chì phải cắt trước.
4. Giám sát cách điện mới ở mức yêu cầu và phương án; chưa biết điện dung xuống vỏ của cả mạng nên chưa chọn được thiết bị. Nếu phần cứng chọn mạch xếp chồng, bộ giám sát ở bus có thể không thấy lỗi phía pack khi khoá xung (I2).
5. Mục tiêu hiệu suất 98 % không khớp ước lượng của phương án mạch mà phần cứng đề xuất ở vùng áp thấp (xem `04-soat-cheo.md`, L3).
6. Khung bản tin CAN ở `01` chưa có bố trí bit; chưa đối chiếu với firmware DC→DC vì phiên đó chưa có bảng bản tin.
7. Cấu hình mạch lực chưa chốt; các tài liệu ở đây viết trung lập với cả ba phương án của phần cứng.
