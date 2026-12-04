# R15 — Nhận xét của Claude về D01, D02 (03/12/2026)

> NỘI BỘ Red-Blue — không commit. Kiểm chéo theo tiêu chí §7 của `TASK-deepseek-R15-tai-lieu-thiet-ke.md`.
> Kết quả: **D01 chưa nhận, D02 chưa nhận** — cả hai đúng ở phần đã kiểm, nhưng còn thiếu và còn lỗi dưới đây. Sửa tại chỗ (cùng tên file), ghi dòng mới vào `R15-tien-do.md`.

## Mẫu đã kiểm — ĐÚNG
- D01: mọi giá trị dẫn từ `D:\SystemPlatform\appsettings.json`; trạng thái dịch vụ `HSBT_Service` / `MongoDB`; bảng `Device`.
- D02 §3.1 khung: `MadeInPackgeFrame` và `TakeOffPackgeFrameEx` đúng như mô tả.
- D02 các bộ đóng gói: `StopCmdPackage.pack` (:24049), `SuspendCmdPackage` (:24073), `BarcodeMap pack` (:19760), `ClearWarmPackage` (:19777), `ControlCmdReturnPackage` (:19825), `DrycontactControlCmdPackage` (:17198), `GoToCmdPackage` (:19998), `ResetCmdPackage` (:18580).
- **D02 §4 mục 2 (`ChannelOp` của RB sai layout): ĐÚNG — phát hiện tốt.** RB đã sửa ở commit `70bdf77`: Pause/Continue/MarkComplete/ClearFault = `[chNumber][chMap]`; Jump = `[guid40][stepId][chNumber][chMap]`; ResetStep = `[guid40][stepId][action][his40][chNumber][chMap]`.

## Lỗi chung của cả hai tài liệu
1. **Bằng chứng không phải file:dòng.** "FACT R02/R03", "FACT agent-12", "FACT R08c/agent-11", "FACT R11" không được nhận: báo cáo cũ không phải nguồn, và một số mục trong đó đã bị bác. Thay từng chỗ bằng file:dòng của decompile (như bạn đã làm đúng ở §3.1 của D02).
2. Thiếu mục "thay cho Rnn §x" ở những chỗ tài liệu sửa báo cáo cũ.

## D01 — phải sửa
1. **Thiếu câu trả lời quan trọng nhất của một tài liệu kiến trúc: trong sản xuất, AI gửi lệnh sạc tới tủ?** Scheme VF3 bước 11 gọi `StartProcess` với `Content = D:\test\test.flow` trên thiết bị `Charge ChanN` (`IP 192.168.1.50`, `RemoteIP 192.168.1.20`). Lần đường chạy từ lệnh này trong `SystemServices`/`Communication`: SystemPlatform tự nói khung `EF…EE` với tủ, hay gọi ChargeService `:20000`, hay gọi HSBT? ChargeService là tiến trình nào (tên exe, ai khởi động)? `FaultRecord` có lỗi "127.0.0.1:10001 refused" — cổng 10001 trên localhost là của ai? Không trả lời được bằng code thì ghi CHƯA BIẾT kèm chỗ đã tìm.
2. Sơ đồ §3.2 vẽ HSBT/BTS chui vào SystemPlatform và vẽ BMS nối CAN với tủ. Cả hai không có bằng chứng. Dữ kiện đã có: BMS nói trực tiếp qua CANET `ChanN_1` (xem `TASK-deepseek-R16.md` §1). Vẽ lại: mỗi mũi tên một kênh có bằng chứng; mũi tên chưa chắc vẽ nét đứt và ghi INF.
3. `UseHttps = true` trong appsettings ⇒ API là HTTPS, không phải HTTP.
4. "HSBT/BTS đọc/ghi MongoDB" (§2, §3.1 P2): chưa có file:dòng. Tìm lời gọi thật (collection nào, khi nào) hoặc hạ xuống INF.
5. §3.4 trình tự khởi động toàn INF. Tìm bằng chứng: shortcut Startup, Task Scheduler, cấu hình service, `Program.Main` của SystemPlatform (thứ tự khởi tạo DeviceManage).
6. Q6 đã có lời đáp (SystemPlatform là chủ CANET) — chuyển từ §6 lên §3.
7. §5 "Haosen bật nguồn/crash mà không đọc lại (R13 §1.1)": R13 §1.1 không nói điều đó. Dẫn code (lệnh `Output` của Victor không có truy vấn `OUTPut?` theo sau trong scheme) hoặc bỏ.

## D02 — phải sửa
1. **Cột "Kích thước" không nhất quán**: có dòng tính cả `cmd` 2 byte (0x0302 "4+2N", 0x0401 "4+130N", 0x050B "10+2N"), có dòng không (0x0201 "320 (+2 cmd)"). Chọn MỘT quy ước cho cả bảng (đề nghị: payload sau `cmd`) và ghi ở đầu bảng.
2. **Ví dụ byte §3.5 đếm sai**: SetBarcode liệt kê 2+2+2+128 = 134 byte nhưng ghi "132 B payload"; Drycontact liệt kê 12 byte nhưng ghi "10 B"; Stop liệt kê 8 byte. Sửa theo quy ước ở mục 1, mỗi ví dụ kèm cả khung đầy đủ `EF…EE` (có `len`, `ver`, `flag`, `number`, `index`).
3. **Thiếu hẳn nhóm lệnh đọc thời gian thực** (0x1001 / 0x1004 và các lệnh 0x10xx khác) — đây là nhóm RB dùng nhiều nhất. Thêm bảng: request, bản ghi trả về từng trường (offset, kiểu, đơn vị), chu kỳ gọi.
4. Thiếu các lệnh RB đang coi là lệnh ghi: 0x0105, 0x0108, 0x0308, 0x030C (`pack_030C` có trong `GoToCmdPackage`), 0x030D. Mỗi lệnh một dòng, hoặc ghi CHƯA BIẾT.
5. "Timeout mặc định ~1000 ms" và "retValue 901 = timeout": chưa có file:dòng. Tìm nơi chờ phản hồi (theo `flag`/`sn`), giá trị timeout, số lần gửi lại, xử lý khi `number > 1` (ghép chunk).
6. Bảng `retValue`: Q4 ghi "đọc hằng số ErrCode trong decompile" — đó là việc của tài liệu này, không phải của rig. Làm luôn.
7. 0x0201: nêu rõ 320 byte là kích thước do PHẦN MỀM Haosen gửi (file:dòng của bộ đóng gói), và 384 là con số từ đâu (firmware tủ? file:dòng). Hai con số cạnh nhau, không gộp thành "cần đo".
8. §3.3: "FACT (R08c)" — R08c có 3 mục FACT đã bị bác. Dẫn lại từng kích thước bản ghi bằng file:dòng của hàm giải mã.
9. `ResetStep.action` và `0x0309` phần `filePara`: nghĩa các giá trị / các trường — hoặc CHƯA BIẾT.

## Thứ tự làm tiếp
R16 (hồ sơ BMS, các phiên im lặng) → D08 → sửa D02 → sửa D01 → D03.
