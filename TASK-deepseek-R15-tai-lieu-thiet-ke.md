# Việc giao DeepSeek — R15: bộ tài liệu tham chiếu Haosen + Sinexcel cho thiết kế phần mềm R&B

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code, theo yêu cầu anh Hoài.
> Đây là việc DÀI HẠN, chạy song song với R14. R14 (vì sao BMS im lặng) vẫn ưu tiên trước; R15 làm khi R14 xong hoặc đang chờ.
> Không chạy phần cứng, không chạy Haosen, không nạp firmware. Chỉ đọc.

## 1. Mục tiêu

R&B tự thiết kế phần mềm trạm test pack và, về sau, BESS. Cần một bộ tài liệu mô tả **phần mềm Haosen và Sinexcel LÀM GÌ và GIAO TIẾP THẾ NÀO**, đủ để một kỹ sư R&B thiết kế lại từ đầu mà không cần mở decompile.

Các báo cáo R02–R14 trả lời từng câu hỏi rời. R15 gom lại thành tài liệu có cấu trúc, lấp chỗ trống, và sửa những chỗ các báo cáo cũ đã bị bác.

## 2. Quy tắc clean-room (bắt buộc)

Tài liệu này sẽ được người thiết kế R&B đọc, nên:
- Mô tả **hành vi, định dạng, giao thức, trình tự, giá trị cấu hình** bằng lời, bảng, sơ đồ trạng thái, ví dụ byte.
- **Không chép code** decompile vào tài liệu. Trích tối đa 3 dòng khi cần chứng minh một công thức, kèm file:dòng. Không chép hàm, không chép class.
- Không chép nội dung DBC của VinFast (tên tín hiệu được nhắc; bảng bit đầy đủ thì không). Giới hạn pack (điện áp, dòng, nhiệt của VF3/VF6) không đưa vào.
- Không ghi mật khẩu, connection string có mật khẩu, khoá. Ghi "có mật khẩu" là đủ.

## 3. Quy tắc bằng chứng

- Mỗi khẳng định gắn nhãn **FACT** (file:dòng của code được GỌI trên đúng đường chạy, hoặc file cấu hình/collection + giá trị đọc được, hoặc log đo được) hoặc **INF** (suy luận, ghi rõ suy từ đâu) hoặc **CHƯA BIẾT**.
- Bốn lần trước một công thức ghi FACT đã sai vì ghép dòng không cùng đường chạy. Trước khi ghi FACT cho một công thức: lần từ nơi GỌI xuống tới dòng đó.
- Chỗ nào mâu thuẫn với báo cáo cũ thì ghi rõ "thay cho Rnn §x".
- Mỗi tài liệu kết thúc bằng mục **"Chưa biết / cần đo trên rig"** — danh sách này quan trọng ngang phần nội dung.

## 4. Nguồn

| Nguồn | Vị trí |
|---|---|
| Decompile Haosen (HSBT/BTS, NetConnectHelper, WorkBuildEdit, DBCAnalysis, HisDataAnalyze, MESManager, CommonLib…) | `D:\A9 Charger - Khảo Sát\decompiled\haosen\` |
| Decompile SystemPlatform (nền tảng test, scheme, WMS/PLC) | `_sp-decompiled\`, `SystemPlatform-WMS\` trong thư mục này; bản cài `D:\SystemPlatform\` |
| Decompile / firmware Sinexcel | `D:\A9 Charger - Khảo Sát\decompiled\sinexcel\`, `D:\A9 Charger - Khảo Sát\firmware\`, các file `asm_*`, `dis_*`, `_c28x_*`, `_ghidra_*` trong thư mục này |
| Cấu hình thật của trạm | MongoDB `TestDB` trên máy này (không mật khẩu, CHỈ ĐỌC): `Scheme`, `Instruction`, `Device`, `DBC`, `ChargeScheme`, `AlarmSignal`, `Signal_PLC`, `SystemConfig`…; `D:\HAOSEN\HSBT\HSBT\config\` |
| Log thật | `D:\SystemPlatform\CanDebug\`, `D:\A9 Charger - Khảo Sát\OP1-lich-su-HSBT\` |
| Báo cáo cũ | `R02…R13` trong thư mục này (đọc kèm phần phản hồi ở đầu các `TASK-deepseek-R1x.md` để biết mục nào đã bị bác) |
| Code RB hiện tại (để ghi chỗ RB khác) | `D:\A9 Charger - Khảo Sát\rb-pack-tester\cabinet-host\` |

## 5. Sản phẩm: 10 tài liệu

Ghi vào thư mục con **`TAI-LIEU-THIET-KE\`** của thư mục này, mỗi tài liệu một file. Làm theo thứ tự dưới; xong file nào báo file đó (không đợi đủ 10).

| # | File | Nội dung phải có |
|---|---|---|
| D01 | `D01-kien-truc-tong-the.md` | Các tiến trình/phần mềm trên PC trạm (SystemPlatform, HSBT/BTS, dịch vụ nền, MongoDB, SQLite, MES/WMS), mỗi cái làm gì, ai gọi ai, qua kênh nào (TCP cổng nào, file, DB, gRPC). Một sơ đồ khối. Trình tự khởi động. |
| D02 | `D02-giao-thuc-pc-tu-sinexcel.md` | Giao thức PC ↔ tủ (192.168.1.20): khung, header, checksum, đánh số, timeout, retry. Bảng ĐẦY ĐỦ mã lệnh (0x01xx, 0x02xx…): tên, hướng, payload từng trường (offset, kích thước, kiểu, đơn vị, hệ số), phản hồi, mã lỗi. Mỗi lệnh một ví dụ byte. Đánh dấu lệnh nào RB đã làm / làm sai / chưa làm. |
| D03 | `D03-trinh-tu-start-stop.md` | Máy trạng thái của một lần chạy phía Haosen: từ bấm Start tới Stop/kết thúc/lỗi. Chuỗi lệnh `StartAction` đúng thứ tự, điều kiện rẽ nhánh, xử lý giá trị trả về, thời gian chờ. Tạm dừng, tiếp tục, nhảy bước, dừng khẩn. (Gồm phần nợ từ R12.) |
| D04 | `D04-quy-trinh-buoc-va-dieu-kien-cat.md` | Mô hình quy trình (flow/recipe): các loại bước (CC, CV, CCCV, CP, nghỉ, lặp, nhảy…) với mã số, tham số, đơn vị; điều kiện cắt và bảo vệ; định dạng file `.flow` và cấu trúc gửi xuống tủ (StepInfo — chốt 320 hay 384 byte); điều kiện cắt theo tín hiệu BMS/DBC (khoá tín hiệu, lệnh 0x0118 kèm bộ đóng gói byte). |
| D05 | `D05-du-lieu-do-va-lich-su.md` | Dữ liệu thời gian thực từ tủ: bản ghi, trường, đơn vị, chu kỳ. Định dạng file lịch sử (`.data`/`.his`), SQLite, cách tính Ah/Wh/SOC/thời gian bước, sự kiện (`ev=`), cách ghi khi mất kết nối. |
| D06 | `D06-canh-bao-va-bao-ve.md` | Bảng cảnh báo/lỗi đầy đủ (DC, AC, hệ thống, BMS): mã, tên, mức, điều kiện sinh, hành vi của tủ và của phần mềm khi xảy ra, cách xoá. Bảo vệ cấu hình được (`MasterLimit`…). Chuỗi E-STOP. |
| D07 | `D07-nen-tang-test-scheme.md` | SystemPlatform: mô hình `Scheme → Step → Instruction → Command`; mọi `CommnuicationType`/`Category` và cách thực thi (DO, SCPI, CAN, lệnh tủ, SystemMethod); `LoopConditions`, `JumpConditions`, `JudgmentConditions`, công thức `[biến]`; chạy song song 4 kênh (`BindChannel`). Bảng đầy đủ scheme VF3 từng bước với thời gian chờ. |
| D08 | `D08-can-va-bms.md` | Tầng CAN: thiết bị CANET, API được gọi và tham số (baud, lọc), mount/unmount, khung chu kỳ (Append/Start/Control On-Off: đổi byte nào), CRC và bộ đếm, cách giải mã DBC thành biến, UDS nếu có, lưu log CAN. Cách tủ Sinexcel tự nói chuyện với BMS (nếu có đường riêng) so với đường PC → CANET. |
| D09 | `D09-mes-wms-plc.md` | Giao tiếp ra ngoài: MES (API, trường, thời điểm gọi), WMS/PLC (DB102, ánh xạ tín hiệu, bắt tay), mã vạch, báo cáo kết quả (`PostResult`, `EolDataReport`). |
| D10 | `D10-phan-mem-trong-tu-sinexcel.md` | Trong tủ: bo giám sát MP157 (các tiến trình, cổng, file cấu hình, console), bo điều khiển công suất (firmware G4/C28x), giao tiếp giữa chúng (CAN-FD/485, khung, chu kỳ), máy trạng thái công suất, bảo vệ thực hiện ở firmware. Ghi rõ phần nào đọc từ firmware thật, phần nào suy từ chú thích. |

## 6. Khuôn chung cho mỗi tài liệu

1. **Phạm vi** — 3–5 dòng: tài liệu trả lời câu hỏi gì, không trả lời gì.
2. **Tóm tắt cho người thiết kế** — tối đa 15 dòng, đọc riêng vẫn hiểu.
3. **Nội dung** — bảng, sơ đồ trạng thái (mermaid hoặc ASCII), ví dụ byte. Mỗi dòng bảng có cột "Bằng chứng" (FACT file:dòng / INF / CHƯA BIẾT).
4. **Khác biệt với RB hiện tại** — chỗ `cabinet-host` làm khác hoặc chưa làm, kèm file:dòng của RB.
5. **Gợi ý cho thiết kế R&B** — điều nên giữ, điều Haosen làm kém nên tránh (ví dụ: bật máy phát mà không đọc lại), điều có thể bỏ.
6. **Chưa biết / cần đo trên rig** — từng mục kèm phép đo hoặc phép thử cụ thể sẽ trả lời nó.

## 7. Tiêu chí nhận

Claude sẽ kiểm chéo mỗi tài liệu như các báo cáo trước: chọn ngẫu nhiên các dòng FACT, mở đúng file:dòng, lần đường gọi. Tài liệu được nhận khi:
- không có FACT nào sai trong mẫu kiểm;
- bảng lệnh/bảng trường không có ô trống không giải thích (trống thì ghi CHƯA BIẾT);
- không có đoạn code chép quá 3 dòng;
- mục 6 có nội dung thật, không phải "không có".

## 8. Báo tiến độ

Mỗi khi xong một tài liệu, thêm một dòng vào `R15-tien-do.md` (cạnh file này): ngày · file · số FACT / INF / CHƯA BIẾT · 3 phát hiện quan trọng nhất cho thiết kế R&B · câu hỏi cần anh Hoài hoặc Claude trả lời.
