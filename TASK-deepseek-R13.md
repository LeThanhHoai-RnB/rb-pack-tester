# Việc giao DeepSeek — R13: phản hồi R09/R10/R11b + việc mới (BMS im lặng, review UI)

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB hiện tại: nhánh `cabinet-host-p0`, commit `1db65b3` (`D:\A9 Charger - Khảo Sát\rb-pack-tester\cabinet-host`).
> R12 (`TASK-deepseek-R12-dao-sau.md`) VẪN còn hiệu lực — R13 không thay R12.

## 0. Phản hồi các báo cáo đã nhận

### R09 — NHẬN, rất có giá trị
Đã đo lại độc lập trên 230 file `D:\SystemPlatform\CanDebug\Debug_*.log`: 16 ID, CRC-8 J1850 xorout trên byte 1..7, RC đếm 0..15 riêng từng ID, 0x1A9 và 0x43F không có CRC/RC — khớp báo cáo của bạn.
Bổ sung bạn chưa ghi: 0x217 bật (b1 = 0x4n) trong 15 s đầu rồi tắt; 0x199 bật HvReq (b2 = 04) sau ~26 s; 5 file ngày 08/04 dùng bộ 10 ID khác (có 0x2CA, 0x2F8, toàn chu kỳ 10 ms).

### R10 — kết quả kiểm từng mục
| Mục | Kết quả | RB |
|---|---|---|
| A3e FileStart 88 → 86 + 2N | ĐÚNG (`StartCmd.pack`, `NetConnectHelper.cs:21368-21378`) | đã sửa |
| A5 RC riêng từng ID | ĐÚNG cho `BmsSim`. Nhưng `--rig-bms-connect` (lệnh dùng để thử BMS thật) vốn ĐÃ đếm riêng từng khung; lỗi thật của nó là đếm 0..14 thay vì 0..15 | đã sửa cả hai |
| "Rest-bus phải từ 19_BA" | Một phần: 15/16 ID có trong VF3_Power; chỉ 0x217 phải lấy từ 19_BA | RB cho nạp nhiều DBC |
| C1 "SetLine không qua guard" | **SAI**: `Pci1734Do.SetLine` gọi `_guard.RequireWrite` cho TỪNG đường (`Pci1734Do.cs:26-30`) | không sửa |
| C2 "`*IDN?` là lệnh GHI" | **SAI**: đó là truy vấn SCPI. Phần "probe CANET có thể chiếm kết nối" là INF hợp lý | console chỉ dò khi người dùng bấm |
| A2a dừng bơm sớm khi Stop | chưa kiểm được | để nguyên |
| D1 trang alarm | nhận | chưa làm |

### R11b — kết quả kiểm
- §1 (CANET_TCP.dll = API VCI, 14 export): ĐÚNG. Và **không cần capture 4001-4004 nữa**: Claude đã nạp `CANET_TCP.dll` bằng ctypes, cho nó phát vào một máy chủ giả trên localhost. DLL phát đúng 13 byte `[info = 0x80·EFF | 0x40·RTR | DLC][ID big-endian ×4][data ×8]`, không có byte bắt tay; chiều nhận giải mã đúng khung RB tạo. `VCI_ReadCANStatus`/`VCI_ReadErrInfo` không gửi gì qua mạng. RB đã khoá bằng selftest.
- §3 (các trường của `MapDBCFileSingaleUnit`): khớp `BTS.cs:36385-36441`. Nhưng bạn mới liệt kê trường của CLASS, chưa chỉ BỘ ĐÓNG GÓI byte (thứ tự, kích thước, padding khi serialize) — xem việc 3 bên dưới.
- §4 (firmware trên D: chỉ có bo giám sát MP157): ĐÚNG.
- §2.1 **công thức khoá — SAI 2/3 thành phần** (ra đúng số 135173 nhưng do trùng hợp):

  Bạn ghi `key = (paramclassindex>>16 << 16) | (canaddr>>16 << 12) | (sn & 0xFFF)`, ghép từ 3 chỗ không cùng đường chạy. Dòng `WorkBuildEdit.cs:8923-8937` bạn dẫn là bảng `SystemParamMapTable`, chỉ cho `paramtype` 1/2, dùng `boxid << 24` và `pos`, không phải khoá cắt DBC.

  Code thật, `WorkBuildEdit.cs:9646-9648` (trong `SetDbcSeniorParam`, `:9541`):
  ```
  uint num4 = item2.Value.canaddr & 0xF;
  int  num5 = (item2.Value.ver != 0) ? 1 : 2;
  string vType = ((num4 << 12) + (num5 << 16) + item2.Value.id).ToString();
  ```
  ⇒ `0x1000` = `(canaddr & 0xF) << 12`; `0x2` = `ver == 0 ? 2 : 1`; `5` = `DBCSignals.id` (không phải `sn`). Điều này cũng bác luôn R11 §2.3 ("0x1000 = cờ multiplexer-master") — cờ đó thuộc trường `snAndMult` của lệnh 0x0118, không thuộc khoá cắt.

  Đây là lần thứ tư một kết luận ghi FACT được dựng bằng cách ghép các dòng không cùng đường chạy. Quy ước giữ nguyên: FACT = dòng code được GỌI trên đúng đường chạy; ghép công thức cho khớp một con số thì ghi INF.

## 1. Việc ưu tiên 1 — vì sao BMS không trả lời (chặn cả dự án)

Hiện trạng đo trên rig 03/12/2026, kênh 1, tủ AC→DC tắt:
- Crash-PWM Victor ON (đọc lại OUTP), BMS+ ON → 1,5 s → KL15 ON, phát đúng 16 khung rest-bus (khớp byte với log CanDebug).
- Quét cả 8 cổng CANET (`.5` và `.6`, 4001-4004): phát lần lượt trên từng cổng, nghe cả 8 → **0 khung nhận**, kể cả nghe thụ động trước khi phát.
- Anh Hoài xác nhận theo trí nhớ: BMS VinFast vẫn giao tiếp khi pack không có cell (Kuka từng test như vậy). Nên "pack không cell" không còn là lời giải thích chính.

Cần bạn tìm trong code/cấu hình Haosen (KHÔNG chạy phần cứng), mỗi mục kèm file:dòng hoặc đường dẫn tài liệu Mongo/ini:
1. **Baud CAN**: Haosen đặt baud cho CANET ở đâu? Tham số `VCI_InitCAN` (Timing0/Timing1) hay `VCI_SetReference` nào được gọi cho thiết bị loại 17, giá trị gì cho trạm này (MongoDB `Device`, file ini)? Có lệnh nào đổi baud của CANET lúc chạy không, hay baud nằm cố định trong thiết bị?
2. **Kênh test → cổng CANET**: bảng ánh xạ thật (CH1..CH4 → IP + cổng TCP + ChanN). RB đang giả định CH1 = `.5:4001` (bus 1) + `.5:4002` (bus 2).
3. **Điều kiện đánh thức đầy đủ** trong scheme VF3 (`Scheme 69cc8a6e…`), từ bước 1 tới lúc đọc được `Sys_STS`: mọi DO được đóng (tên + bit), mọi tín hiệu Victor (tần số, biên độ, offset, duty, kênh), mọi độ trễ, và mọi thứ khác RB có thể thiếu (ví dụ nguồn phụ, tín hiệu HVIL, chân wake riêng). So từng bước với `Program.cs` hàm `RigBmsConnect` và ghi rõ chỗ RB khác.
4. **Bằng chứng BMS từng trả lời trên trạm này**: tìm trong lịch sử HSBT (`D:\A9 Charger - Khảo Sát\OP1-lich-su-HSBT`, file `.his`/SQLite, log) một phiên có giá trị tín hiệu BMS thật (SOC, Sys_STS, điện áp cell). Nếu có: phiên đó chạy kênh nào, ngày nào, pack nào; có trùng ngày với file CanDebug nào không.
5. Log CanDebug chỉ có khung PHÁT. Haosen có ghi khung NHẬN ở đâu khác không (thư mục log khác, cờ bật log RX)?

## 2. Việc ưu tiên 2 — hoàn tất R12
Giữ nguyên toàn bộ R12 §1 (chuỗi lệnh `StartAction`: 0x0211, 0x010A/0x0109, 0x0118, 0x0203, điều kiện `if`, giá trị trả về). Đây là thứ chặn kế tiếp ngay khi BMS trả lời.

## 3. Việc ưu tiên 3 — sửa lại phần khoá tín hiệu và 0x0118
1. `DBCSignals.ver` và `DBCSignals.id` (`DBCAnalysis.cs:9718-9722`) được gán ở đâu khi nạp DBC; `ver == 0` nghĩa là gì; `id` có phải số thứ tự tín hiệu trong file không. Với `BMS_SocActual_EST` của DBC VF3 thì ra bao nhiêu, theo code.
2. `SetDbcSeniorParam` (`:9541`) được gọi từ đâu, khi nào `replace = true`. Lần ĐẦU người dùng chọn tín hiệu trong trình soạn thì khoá sinh ở dòng nào (có cùng công thức không).
3. Bộ đóng gói byte của `MapDBCFileStruct` cho 0x0118 (hàm chuyển struct → `byte[]`, file:dòng từng lần ghi, kích thước từng trường), kèm ví dụ byte cho 1 message 1 tín hiệu.

## 4. Việc mới — KIỂM TRA GIAO DIỆN của RB (anh Hoài yêu cầu)

Console web đã thêm đăng nhập, 3 vai trò, nhật ký, tiếng Anh. Chạy bản build sẵn (không chạm phần cứng):

```
cd "D:\A9 Charger - Khảo Sát\rb-pack-tester\cabinet-host\bin\Release\net8.0"
rb-cabinet-host.exe --console C:\Temp\rb-ui-review --port 8095
```
Mở `http://localhost:8095/`. Lần đầu sẽ hỏi tạo tài khoản quản trị — tự đặt (thư mục `C:\Temp\rb-ui-review` là của riêng bạn). Tạo thêm 1 Viewer và 1 Operator để thử phân quyền. Ảnh tham khảo: `cabinet-host\ui-screenshots\`.

**TUYỆT ĐỐI không chạy** `--rig-*`, `--canet-*`, `--estop-check`. Trên trang Thiết bị **không bấm "Kiểm kết nối"** (nút đó mở TCP thật tới CANET/Victor).

Kiểm và báo theo 5 nhóm, mỗi lỗi ghi: trang · thao tác tái hiện · kết quả thấy · kết quả mong đợi · mức (Chặn / Nên sửa / Gợi ý):
1. **Chức năng từng trang** (Tổng quan, Kênh, Quy trình, Lịch sử, Thiết bị, Nghiệm thu, Trạng thái, Tài khoản): chạy mô phỏng 4 kênh cùng lúc, dừng giữa chừng, soạn quy trình có Loop/CCCV/JumpTo, nhập dòng cắt sai, lưu/nạp/xoá, lọc lịch sử, tải CSV, in phiếu, đổi ngôn ngữ giữa lúc đang chạy.
2. **Phân quyền và bảo mật**: Viewer/Operator gọi thẳng API bị cấm (dùng curl với header `Authorization: Bearer <token>`); token sau đăng xuất / sau khi bị xoá; khoá sau 5 lần sai; tên người dùng và tên quy trình chứa ký tự lạ (`<script>`, `../`, dấu nháy); nội dung `users.json` và `audit.csv` có lộ mật khẩu không. Đọc `Console.cs` phần `AuthRoutes`, `Need`, `UserRoutes`.
3. **Tính đúng của số liệu**: KPI và bảng "Theo từng bước" trong chi tiết lần chạy so với file `samples.csv`; SOC/Ah/thời gian có khớp phép tính tay không.
4. **Tiếng Anh**: chỗ nào còn tiếng Việt khi chọn English (kể cả thông báo lỗi, ghi chú bước, nhật ký).
5. **So với phần mềm Haosen** (bạn đã đọc decompile UI của HSBT/BTS): người vận hành trạm cần màn hình/thông tin gì mà console RB chưa có, xếp theo mức cần cho một ca test pack thật. Không liệt kê tính năng Haosen mà trạm này không dùng.

Không sửa code RB (bạn không ghi được ổ D:); lỗi ghi vào báo cáo, Claude Code sửa.

## 5. Báo cáo
Ghi `R13-bao-cao.md` cạnh file này. Thứ tự: §1 trước (xong mục nào ghi mục đó), rồi §4, §3, §2. Mỗi FACT kèm file:dòng của đoạn code được gọi; điều chưa chắc ghi INF.
