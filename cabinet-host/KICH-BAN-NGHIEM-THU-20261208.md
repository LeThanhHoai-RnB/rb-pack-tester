# Kịch bản nghiệm thu RB Pack Tester với VinFast — 08/12/2026, 13:30

Phạm vi: phần mềm sạc RB Pack Tester điều khiển tủ A9, kênh **A9-1**, pack master VF3 CKD (mã `03HPB0CU0001BLE6C9000023`).
Tài liệu nội bộ của Red-Blue. Chỉ ghi những gì đã chạy thật và có bằng chứng; mục chưa có bằng chứng ghi rõ là chưa.

## 1. Trước 13:30 (15 phút)

1. Tắt hẳn phần mềm Haosen (HSBT / SystemPlatform / BTS). Hai phần mềm không được cùng nối tủ.
2. Tủ A9 đã bấm Start, 4 module DC sẵn sàng, bus khoảng 1095 V. Trang **Thiết bị** của console hiện đủ.
3. Nút E-STOP nhả, người đứng cạnh nút trong suốt buổi.
4. Pack master cắm kênh A9-1: đầu HV, đầu LV (CAN + 12 V).
5. Console mở ở `http://localhost:8088`, đăng nhập sẵn. Trang **Tổng quan** báo "đang nối".
6. SOC pack trước buổi khoảng 29,5 % để bước sạc 52 A chạy thật (nếu SOC đã ≥ 31 % thì quy trình bỏ qua cả xả lẫn sạc, chỉ còn nghỉ).

## 2. Trình tự trình diễn (khoảng 35 phút)

| # | Nội dung | Thao tác | Kết quả phải thấy | Bằng chứng đã có |
|---|---|---|---|---|
| 1 | Đăng nhập, phân quyền | Đăng nhập; mở trang Tài khoản | Chỉ người có quyền Vận hành mới gửi được lệnh | selftest |
| 2 | Đọc tủ | Trang Thiết bị, Tổng quan | 4 kênh, module DC, phiên bản firmware, lịch sử cảnh báo của tủ | chạy hằng ngày |
| 3 | Chặn sai điều kiện | Bấm Start khi thiếu mã sản xuất; chọn model M-Green (chưa duyệt) | Bị từ chối, không có lệnh nào xuống tủ | selftest + thử trên giao diện |
| 4 | **Chạy quy trình VF3 CKD** | Trang Kênh → A9-1: quy trình `vf3-ckd`, model `VF3 CKD`, nhập mã → Start → Xác nhận | BMS thức, cách điện khoảng 7000 kΩ, HV ON, sạc 52 A tới SOC 31 %, nghỉ 300 s, tủ Complete, kết quả **Đạt**. Khoảng 10 phút | Lịch sử `20261208-095943-092` |
| 5 | Theo dõi khi đang chạy | Trang Tổng quan | Áp, dòng, SOC, 112 cell, 14 đầu dò nhiệt, toàn bộ tín hiệu BMS, log từng bước | cùng lần chạy trên |
| 6 | Truy vết | Trang Lịch sử → bấm lần chạy | Đồ thị, cell, nội trở (DCIR), phiếu kết quả, tải CSV, báo cáo theo mã sản xuất | các lần chạy 07–08/12 |
| 7 | Dừng từ phần mềm | Chạy lại, khi đang có dòng bấm **Dừng lần chạy** | Dòng về dưới 1 A trong khoảng 0,1 s, HV tắt, BMS ngủ, kết quả "Đã dừng" | Lịch sử `20261208-092038-976` (79 ms) |
| 8 | E-STOP | Khi đang có dòng, nhấn nút E-STOP | Stop xuống tủ rồi mở rơ-le ngay; phải nhả nút mới chạy lại được | đã thử thật 07/12 khi đang có dòng; nên thử lại một lần trước buổi |
| 9 | Job từ RB-WMS | RB-WMS gửi job cho bin-19 (model `VF3 CKD`) | Job STARTED → COMPLETED, kết quả PASS trả về WMS | xem mục 3 |

Giữa hai lần chạy có sạc: chờ tủ về Complete/Stop và trang Tổng quan báo "đang nối" rồi mới bấm tiếp.

## 3. Điểm phải nói rõ với VinFast

- Mới chạy trên **một kênh (A9-1)** và **một model (VF3 CKD)** với pack master. Kênh A9-2…A9-4 chưa chạy có pack.
- **VF3 LC**: có model và quy trình, chưa chạy với pack thật.
- **VF6**: thiếu tiêu chí (cửa sổ áp/OCV, SOC cuối, chênh áp cell, nhiệt, DCIR) và thiếu DBC. **M-Green**: thiếu DBC, thiếu quy trình. Cần VinFast cung cấp.
- Job RB-WMS với quy trình có sạc/xả: xem kết quả chạy thử ở mục 5.
- Tủ báo cảnh báo "DBC offline" (bit 58) trong lúc chạy: RB tự đọc BMS qua CANET nên không dừng vì cảnh báo này (quyết định 08/12).
- Trong 30 s chờ BMS đo cách điện, BMS báo `FRMo_bErrVehCrashStExtMon`; lỗi này tự hết khi rest-bus chạy. Phiên của phần mềm cũ cũng có.
- Không dùng lệnh Reset quy trình (0x0306) và gán CAN/DBC (0x0106).

## 4. Nếu có sự cố trong buổi

- BMS không lên tiếng: kiểm đầu LV, 12 V, cổng CANET; không đổ cho pack.
- Tủ 4 kênh Disconnect, DC báo 0x9000…: tủ chưa bấm Start hoặc E-STOP tủ đang nhấn.
- Console báo "MẤT KẾT NỐI" khi đang chạy có pack là bình thường: console nhường kết nối tủ cho lần chạy.
- Bất kỳ điều gì lạ: bấm **Dừng lần chạy**; không dừng được thì E-STOP.

## 5. Chạy thử trước buổi (08/12 sáng)

(điền sau khi chạy)
