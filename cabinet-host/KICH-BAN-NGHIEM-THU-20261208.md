# Kịch bản nghiệm thu RB Pack Tester với VinFast — 08/12/2026, 13:30

Phạm vi: phần mềm sạc RB Pack Tester điều khiển tủ A9, kênh **A9-1**, pack master VF3 CKD (mã `03HPB0CU0001BLE6C9000023`).
Tài liệu nội bộ của Red-Blue. Chỉ ghi những gì đã chạy thật và có bằng chứng; mục chưa có bằng chứng ghi rõ là chưa.

## 1. Trước 13:30 (15 phút)

1. Tắt hẳn phần mềm Haosen (HSBT / SystemPlatform / BTS). Hai phần mềm không được cùng nối tủ.
2. Tủ A9 đã bấm Start, 4 module DC sẵn sàng, bus khoảng 1095 V. Trang **Thiết bị** của console hiện đủ.
3. Nút E-STOP nhả, người đứng cạnh nút trong suốt buổi.
4. Pack master cắm kênh A9-1: đầu HV, đầu LV (CAN + 12 V).
5. Console mở ở `http://localhost:8088`, đăng nhập sẵn. Trang **Tổng quan** báo "đang nối".
6. Pack đang ở SOC 31 % (kết thúc lần chạy thử 11:15). Quy trình nghiệm thu bắt đầu từ mức này: xả xuống 29,5 % rồi sạc lên 31 %, nên chạy lặp lại được ngay, không cần chỉnh SOC.
7. Nhiệt pack sau các lần thử sáng nay là 32 °C. Để pack nghỉ tới 13:30; nếu chạy nhiều lần liên tiếp thì theo dõi nhiệt so với giới hạn của model.

## 2. Trình tự trình diễn (khoảng 35 phút)

| # | Nội dung | Thao tác | Kết quả phải thấy | Bằng chứng đã có |
|---|---|---|---|---|
| 1 | Đăng nhập, phân quyền | Đăng nhập; mở trang Tài khoản | Chỉ người có quyền Vận hành mới gửi được lệnh | selftest |
| 2 | Đọc tủ | Trang Thiết bị, Tổng quan | 4 kênh, module DC, phiên bản firmware, lịch sử cảnh báo của tủ | chạy hằng ngày |
| 3 | Chặn sai điều kiện | Bấm Start khi thiếu mã sản xuất; chọn model M-Green (chưa duyệt) | Bị từ chối, không có lệnh nào xuống tủ | selftest + thử trên giao diện |
| 4 | **Chạy trọn quy trình xả → sạc → nghỉ** | Trang Kênh → A9-1: quy trình `vf3-ckd-nghiem-thu`, model `VF3 CKD NGHIEM THU`, nhập mã → Start → Xác nhận | BMS thức, cách điện khoảng 7000 kΩ, HV ON, xả 52 A xuống SOC 29,5 %, sạc 52 A lên SOC 31 %, nghỉ 300 s, tủ Complete, kết quả **Đạt**. Khoảng 14,5 phút | Lịch sử `20261208-110128-796`, báo cáo PDF đã gửi anh Thành |
| 5 | Theo dõi khi đang chạy | Trang Tổng quan | Áp, dòng, SOC, 112 cell, 14 đầu dò nhiệt, toàn bộ tín hiệu BMS, log từng bước | cùng lần chạy trên |
| 6 | Truy vết | Trang Lịch sử → bấm lần chạy | Đồ thị, cell, nội trở (DCIR), phiếu kết quả, tải CSV, báo cáo theo mã sản xuất | các lần chạy 07–08/12 |
| 7 | Dừng từ phần mềm | Chạy lại, khi đang có dòng bấm **Dừng lần chạy** | Dòng về dưới 1 A trong khoảng 0,1 s, HV tắt, BMS ngủ, kết quả "Đã dừng" | Lịch sử `20261208-092038-976` (79 ms) |
| 8 | E-STOP | Khi đang có dòng, nhấn nút E-STOP | Stop xuống tủ rồi mở rơ-le ngay; phải nhả nút mới chạy lại được | đã thử thật 07/12 khi đang có dòng; nên thử lại một lần trước buổi |
| 9 | Job từ RB-WMS | RB-WMS gửi job cho bin-19 (model `VF3 CKD`) | Job STARTED → COMPLETED, kết quả PASS trả về WMS | đã thử bằng job gửi thẳng vào cổng WMS của console (Lịch sử `20261208-104610-269`); chưa thử từ chính RB-WMS |
| 10 | Xuất báo cáo | Sau lần chạy: `tools/bao_cao_lan_chay.py` rồi in PDF | Báo cáo PDF: quy trình, diễn biến từng bước, kiểm tra trước/sau, đồ thị, DCIR, sự kiện, ảnh giao diện | báo cáo lần chạy 11:01 |

Giữa hai lần chạy có sạc: chờ tủ về Complete/Stop và trang Tổng quan báo "đang nối" rồi mới bấm tiếp.

## 3. Điểm phải nói rõ với VinFast

- Mới chạy trên **một kênh (A9-1)** và **một model (VF3 CKD)** với pack master. Kênh A9-2…A9-4 chưa chạy có pack.
- **VF3 LC**: có model và quy trình, chưa chạy với pack thật.
- **VF6**: thiếu tiêu chí (cửa sổ áp/OCV, SOC cuối, chênh áp cell, nhiệt, DCIR) và thiếu DBC. **M-Green**: thiếu DBC, thiếu quy trình. Cần VinFast cung cấp.
- Quy trình `vf3-ckd` gốc chỉ đi một hướng mỗi lần (pack dưới 31 % thì sạc, trên 31 % thì xả). Quy trình nghiệm thu `vf3-ckd-nghiem-thu` (anh Hoài duyệt 08/12) thêm ngưỡng xả 29,5 % để một lần chạy có cả xả và sạc; tiêu chí Đạt/Không đạt giữ như VF3 CKD.
- Job RB-WMS với quy trình có sạc/xả: đã chạy Đạt bằng job gửi thẳng vào cổng WMS; job WMS dùng model `VF3 CKD` (quy trình gốc), không phải quy trình nghiệm thu.
- Tủ báo cảnh báo "DBC offline" (bit 58) trong lúc chạy: RB tự đọc BMS qua CANET nên không dừng vì cảnh báo này (quyết định 08/12).
- Trong 30 s chờ BMS đo cách điện, BMS báo `FRMo_bErrVehCrashStExtMon`; lỗi này tự hết khi rest-bus chạy. Phiên của phần mềm cũ cũng có.
- Không dùng lệnh Reset quy trình (0x0306) và gán CAN/DBC (0x0106).

## 4. Nếu có sự cố trong buổi

- BMS không lên tiếng: kiểm đầu LV, 12 V, cổng CANET; không đổ cho pack.
- Tủ 4 kênh Disconnect, DC báo 0x9000…: tủ chưa bấm Start hoặc E-STOP tủ đang nhấn.
- Console báo "MẤT KẾT NỐI" khi đang chạy có pack là bình thường: console nhường kết nối tủ cho lần chạy.
- Bất kỳ điều gì lạ: bấm **Dừng lần chạy**; không dừng được thì E-STOP.

## 5. Chạy thử trước buổi (08/12 sáng)

| Giờ | Nội dung | Kết quả |
|---|---|---|
| 09:59 | `vf3-ckd` bấm Start từ giao diện (pack 29,5 %) | Đạt — sạc 3,780 Ah, `20261208-095943-092` |
| 10:33 | Xả trả 3,78 Ah ở 20 A (đưa pack về 29,5 %) | dừng đúng theo đếm Ah |
| 10:46 | `vf3-ckd` qua job cổng WMS | Job COMPLETED / PASS — sạc 3,769 Ah, `20261208-104610-269` |
| 10:57 | `vf3-ckd-nghiem-thu` lần 1 | **Không đạt** — dừng bảo vệ sau 70 s, chưa có dòng: PC lấy số bước cũ "2/2" của lần chạy trước, nhảy nhầm sang bước nghỉ. Đã sửa (chỉ xét số bước khi kênh đang Charge/Discharge/Shelve), selftest PASS |
| 11:01 | `vf3-ckd-nghiem-thu` lần 2, sau khi sửa | **Đạt** — xả 3,667 Ah (4:10), sạc 3,657 Ah (4:12), nghỉ 5:00; `20261208-110128-796` |

Sau 11:18 console chạy bản có thêm hai thay đổi giao diện: nhãn nút Start, và dòng "lần chạy có pack đang giữ kết nối tủ" thay cho chữ đỏ "MẤT KẾT NỐI" khi đang chạy có pack. Hai thay đổi này chưa qua một lần chạy có pack nào.
