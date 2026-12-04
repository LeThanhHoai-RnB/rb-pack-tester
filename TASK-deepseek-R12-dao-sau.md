# Việc giao DeepSeek — R12: đào sâu tiếp Haosen + Sinexcel

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code sau khi đọc `R11-phan-hoi.md`.
> Anh Hoài yêu cầu: tiếp tục đào sâu chương trình Haosen và Sinexcel.

## 0. Phản hồi R11
- §2.1 (bảng mã bước), §2.2 (thời gian = ms), §2.3 (khoá tín hiệu, lệnh 0x0118): NHẬN. RB đã khớp mã bước và ms.
- Quy ước giữ nguyên: FACT = dòng code ĐƯỢC GỌI trong đúng đường chạy + nhánh phiên bản (tủ này `bProID = 8`).

## 1. PHÁT HIỆN MỚI của Claude Code — cần bạn đào tiếp (ưu tiên 1)

`StartAction` của Haosen (`BTS.cs:199078`, hai overload `SendCmdAdv` tại `:198774` và `:199599`) phát chuỗi lệnh:

```
198863  529 (0x0211) SendAdvStepInfo
        [518 / 519  bảng giới hạn ma trận]
198936  266 (0x010A) mapConstParam
198963  265 (0x0109) mapValueParam
        [276 bookmark]  [280 (0x0118) DBC signal]  [521 initModel]
198881  514 (0x0202) SendStepData
198911  515 (0x0203) workstion
        [520]  [263]
198983  769 (0x0301) Start
```

**513 (0x0201) KHÔNG xuất hiện trong StartAction** — chỉ có ở `LoaderStepAction` (`BTS.cs:195987`). RB hiện gửi `0x0201 → 0x0202 → 0x0301`, tức khác Haosen.

Việc cần làm, cho ĐƯỜNG START MỚI, tủ `bProID = 8`, 1 kênh, quy trình 6 bước như `D:\test\test.flow`:

1. **Lệnh nào bắt buộc, lệnh nào có điều kiện.** Với mỗi lệnh trong chuỗi trên: điều kiện `if` bao quanh (file:dòng), và với test.flow thì nó CÓ được gửi không. Overload nào được dùng cho trạm này (`:198774` hay `:199599`) — lần từ nút Start trên UI xuống.
2. **0x0211 SendAdvStepInfo**: layout byte đầy đủ của `AdvStepInfoStt` theo đúng nhánh phiên bản (hàm `StepLoader.StepAdvInfoToStruct` + bộ đóng gói). Kèm ví dụ: mọi trường nhận giá trị gì với test.flow (đọc bảng tương ứng trong file SQLite sau 16 byte header).
3. **0x0118 (280) SetDBCSignalInf**: layout `MapDBCFileUnit` từng trường, kèm ví dụ byte cho tín hiệu `BMS_SocActual_EST` (msg 0x215, start_bit 25, size 10, factor 0.1). Chốt hai điểm INF của R11: bit `0x1000` và byte cao `0x2` của khoá 0x21005 — tìm nơi khoá 135173 được GHI vào `BMSADVANCEDSET` (bên `WorkBuildEdit.cs`, lúc người dùng chọn tín hiệu trong trình soạn quy trình).
4. **0x010A / 0x0109 (266/265)**: layout; với test.flow (`VALUEPARAM = "//"`) thì payload là gì (rỗng? vẫn gửi?).
5. **0x0203 (515)**: layout; với test.flow không có working condition thì gửi gì.
6. **Giá trị trả về**: mỗi lệnh trả `retValue` thế nào là thành công; Haosen xử lý lỗi ra sao (dừng chuỗi? thử lại?). Thời gian chờ từng lệnh.
7. **0x0201 dùng khi nào** (`LoaderStepAction`) và firmware có cần nó trước 0x0301 không. Lưu ý: struct Haosen `StepInfoStt` = 320 byte (`NetConnectHelper.cs:9280`), RB đang gửi 384 byte theo DWARF firmware. Tìm trong firmware (`libnet.so` / handler lệnh 0x0201) xem nó đọc bao nhiêu byte, có nhánh theo độ dài hay phiên bản không.

## 2. Đào sâu phía tủ (firmware) — ưu tiên 2
Bạn đã có DWARF của `libnet.so` (`_dwarf.py`, `_die.py`).
1. Bảng dispatch lệnh: mỗi mã lệnh → handler → kích thước payload mong đợi. So với những gì Haosen gửi. Lệnh nào firmware kiểm độ dài và từ chối nếu lệch.
2. Handler 0x0301: điều kiện tủ từ chối start (chưa có step data? chưa map DBC? alarm nào?). Mã `retValue` tương ứng.
3. Alarm `D0053 工步启动超时` (bit 51) và `D0060 DBC离线` (bit 58): điều kiện phát trong firmware, hạn thời gian. Đây là hai lỗi RB sẽ gặp đầu tiên.
4. Tủ nhận khung CAN của BMS thế nào (qua 9 cổng CAN của tủ B): bảng tín hiệu nạp bằng 0x0118 được dùng ở đâu, tủ tự cắt theo tín hiệu BMS mỗi bao lâu.

## 3. Sinexcel gốc (`decompiled\sinexcel\`) — ưu tiên 3
1. Sinexcel có chuỗi start nào khác Haosen (thứ tự lệnh, lệnh thêm/bớt)? Lập bảng cạnh nhau.
2. Tính năng Sinexcel có mà Haosen bỏ, và ngược lại — chỉ những gì liên quan vận hành trạm test pack (không cần liệt kê UI).
3. Bảng alarm AC đầy đủ (mã A0002…): bit → nghĩa, giống cách đã làm cho DC.

## 4. Còn nợ
- **R10** — review code RB (`TASK-deepseek-R10-review.md`). Bạn đã đề nghị làm ngay: LÀM. Commit hiện tại là `9b1ad18` trở lên, không còn là `3d956cf`.
- **R09 B1/B2** — chạy Haosen + bắt gói CANET: chờ anh Hoài xếp lịch đứng trạm. Trong lúc chờ, làm phần KHÔNG cần phần cứng của R09: cơ chế kiểm hạn chứng chỉ trong `SystemPlatform` (đọc từ đâu, so với ngày nào) và lý do crash khi chạy lệch ngày.
- **CCCV**: không có file quy trình mẫu. Tìm trong code trình soạn (`WorkBuildEdit.cs`) cột nào của lưới ghi vào `STEPPARAM1`/`STEPPARAM2` cho bước CCCV (UI code 20/36) — đó là bằng chứng thay cho file mẫu.

## 5. Báo cáo
Ghi `R12-bao-cao.md` cạnh file này. Thứ tự: §1 trước, xong phần nào ghi phần đó. Mỗi layout kèm một ví dụ byte tính tay từ test.flow.
