# Việc giao DeepSeek — R18: đường Start THẬT trong sản xuất + các bộ đóng gói còn thiếu

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB: nhánh `cabinet-host-p0`, commit `d597290`. Không chạy phần cứng, không chạy Haosen. MongoDB chỉ ĐỌC.

## 0. Phản hồi R17

**Nhận — §1 là phần tốt nhất từ đầu tới giờ.** Claude đã mở từng dòng:
- `SendCmdAdv` tại `BTS.cs:188061`, thứ tự 518 → 519 → 529 → 266 → 265 → 280 → 514 → 515 → 520 → 263 → 267 → 278 → 777: **đúng** (các dòng gán `.cmd` khớp).
- 0x0118 = `DBCSignalValueParamCmd`, payload `guid[40] + count(i16) + N × {iStepId i32, iSignalIndex i32, iDataType u8, iDataValue (i32 | f64 khi iDataType = 2), iSendinterval i32, iSendNumber i32, iSendRange u8}` (`BTS.cs:188537-188556`): **đúng**. Và đúng là nó KHÔNG mang `MapDBCFileStruct` — R11b/R16 sai, R17 sửa đúng.
- 0x0301 tại `BTS.cs:198981-198990`: **đúng**.

**Sai / thiếu:**
1. Bảng biến thể FileStart (dòng 13–22) gán tên theo TÊN BIẾN của trình dịch ngược, không phải tên class: dòng 189561 là biến `fileStartCmd_V8`, dòng 191228 là `fileStartCmd_V7`… Kết luận "VF3 → nhánh num2 = 10 → dòng 191226-191676" chưa có chứng cứ. Phải đọc `new <TênClass>()` ở từng nhánh và điều kiện `num2 == …` bao quanh.
2. Có **5** overload `SendCmdAdv` (`BTS.cs:163226`, `188061`, `195323`, `198774`, `199599`), bạn chỉ lập bảng 1 và nhắc 1. Claude đã đọc overload `198774` (đường có 0x0301):
   `529 (0x0211, luôn gửi) → 514 (0x0202) → 515 (0x0203, chỉ cho bước STEPNAME == 51 có GUID) → 266 (0x010A, chỉ khi CONSTPARAMS khác rỗng) → 265 (0x0109, chỉ khi VALUEPARAMS khác rỗng) → 769 (0x0301)`.
   **Không có 0x0201 trong đường này.** `.cmd = 513` chỉ xuất hiện ở `BTS.cs:195987` và `NetConnectHelper.cs:5426`.
3. §3 ghi "`StartProcess` CHƯA tìm thấy trong SystemServices". Nó nằm ở `Communication.decompiled.cs:4059` và `:4094` (class cạnh `SXChargeTcpClient`, `:4380`) — tìm bằng `grep -n StartProcess _sp-decompiled/*/*.cs` ra ngay. Lần sau grep cả thư mục trước khi ghi CHƯA BIẾT.
4. §2 (hồ sơ BMS): bản ghi đè chép lại số Claude đo; các mục 2–6 của đề bài (thêm 2 phiên PASS, rơ-le, `VAL_`, 16 phiên FAIL, BMS tắt, nơi ghi collection) đều "CHƯA làm". Chuyển nguyên sang R18 §3.
5. §4 (D01/D02): chưa sửa.

**Kết quả rig 03/12/2026 (Claude chạy lại sau các sửa):** `--rig-bms-connect` lần lượt kênh 1, 2, 3, 4 — crash-PWM đúng ngõ ra đọc lại ON, BMS+ → KL15, rest-bus trên `ChanN_1` — **0 khung nhận trên cả 4 kênh**. So với dữ liệu sản xuất (khung đầu sau 0,2 s) thì BMS trên rig không được cấp nguồn, hoặc dây CAN/baud CANET của rig khác OP1. Việc này chờ anh Hoài đo; không phải việc của R18.

## 1. Việc ưu tiên 1 — đường Start thật trong sản xuất (SystemPlatform → ? → tủ)

Dữ kiện Claude đã đọc (`Communication.decompiled.cs`):
- `StartProcess(Command, barcode)` (`:4059`): tạo `SxDeviceInfo { MasterIp, Addr, Chanel, StepFilePath = command.Content, BarCode, StartStep = 1 }` rồi `ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange { Cmd = "0301", Jstring = JSON([item]) })`.
- `SendMessage` (`:4817`): gửi qua TCP chuỗi UTF-8 `JSON(SxChargeDataExchange) + "end"`. Các `Cmd`: "0300" EquipmentInfo, "0402" StepInfo, "0301"…"0306".
- `ChargeServices` là `Dictionary<string, SXChargeTcpClient>` (`:3717`), kết nối `Connect(MasterIp, Port)` (`:3849`).
- Dịch vụ Windows `HSBT_Service` chạy chính `D:\SystemPlatform\SystemPlatform.exe`.

⇒ SystemPlatform **không** tự nói khung `EF…EE` với tủ. Nó gửi JSON cho một máy chủ TCP trung gian. Cần bạn trả lời, mỗi ý kèm file:dòng:

1. **Máy chủ đó là ai?** `MasterIp` và `Port` lấy từ trường nào của bản ghi `Device` "Charge ChanN" (`IP = 192.168.1.50`, `Port = 1…4`, `RemoteIP = 192.168.1.20`) hay từ `appsettings` (`ChargeServiceAddress :20000`)? Tiến trình nào LẮNG NGHE: tìm trong decompile Haosen (`D:\A9 Charger - Khảo Sát\decompiled\haosen\DLPACKInterface.cs`, `HSBT.cs`, `BTS.cs`, `grpcCommon.cs`, `AsyncSocket.cs`) nơi nhận chuỗi kết thúc bằng `"end"` và giải JSON có trường `Cmd`/`Jstring`.
2. **Giao thức JSON đầy đủ**: mọi trường của `SxChargeDataExchange`, `SxDeviceInfo`, `SxChargeScheme`, `SxGlobalCondition`; mọi `Cmd` và JSON trả về (trạng thái, lỗi); dữ liệu thời gian thực đi chiều ngược lại thế nào (luồng nhận ở `SXChargeTcpClient`, `:4380+`). Mỗi `Cmd` một ví dụ JSON.
3. **Phía máy chủ làm gì khi nhận "0301" với `StepFilePath`**: đường chạy tới `SendCmdAdv` nào trong 5 overload (hay tới `NetConnectHelper.cs:5426`), tức chuỗi lệnh `EF…EE` thật gửi xuống tủ cho một lần start sản xuất của VF3. Đây là câu trả lời RB cần để viết đúng chuỗi start.
4. `StartProcess(SxChargeScheme)` (`:4094`) dùng khi nào (quy trình sạc soạn trong SystemPlatform thay vì file `.flow`?), 6 điều kiện toàn cục của nó ánh xạ sang gì.
5. `ChargeMethod.StartProcess` trong `:4004` trả lỗi "Due to the need for safety control…" — chép nguyên câu, và chỉ ra đường nào thì được phép start (bước 11 của scheme gọi qua đâu).

## 2. Việc ưu tiên 2 — hoàn tất các bộ đóng gói

Với mỗi lệnh: file:dòng hàm `pack`, bảng offset · trường · kiểu · kích thước, một ví dụ byte. Quy ước kích thước: payload SAU `cmd`.
1. **0x0211 `SendAdvStepInfoCmd`** (`NetConnectHelper.cs:9757-9779` + hàm pack) và `StepLoader.StepAdvInfoToStruct` (tham số thứ ba = 1 ở đường start mới, = 2 ở đường `188061`: khác gì).
2. **0x0202 `SendStepDataCmd`** theo `StepLoader.StepDataToStruct` + `ApendBmsProtectDataToStruct` (`BTS.cs:198784-198785`): bảo vệ BMS được thêm vào bước thế nào.
3. 0x0203, 0x0208, 0x0206, 0x0207, 0x0107, 0x0109, 0x010A, 0x010B, 0x0116.
4. **0x0201** (`.cmd = 513`): hai nơi gửi (`BTS.cs:195987`, `NetConnectHelper.cs:5426`) thuộc hàm/hành động nào, khi nào chạy. RB đang gửi 0x0201 trước 0x0202 — cần biết đó có phải đường của bản cũ không.
5. 5 overload `SendCmdAdv`: mỗi overload thuộc class hành động nào (tên class bao ngoài), được gọi khi người dùng làm gì (Start / chạy tiếp / nhảy bước / nạp lại…), chuỗi lệnh của từng cái (bảng như R17 §1.1 nhưng có cột điều kiện đầy đủ).
6. Biến thể 0x0309: tên CLASS ở từng nhánh `num2`, và nhánh của `bProID = 8`.
7. `DBCSignals.id` / `ver`: `grep -n "\.ver = \|\.id = " DBCAnalysis.cs SqliteDataServer.cs WorkBuildEdit.cs`.

## 3. Việc ưu tiên 3 — hồ sơ BMS (nợ từ R17 §2)

Nguyên các mục 2–6 của `TASK-deepseek-R17.md` §2. Viết script Python (`pymongo` đã cài trên máy) để trong `_mongoread\`; Claude chạy lại. Thứ tự: (4) 16 phiên FAIL có khung → (2) hai phiên PASS còn lại + rơ-le/điện áp → (3) `VAL_` → (5) BMS tắt → (6) nơi ghi collection.

## 4. R15
Sửa D01 theo dữ kiện §1 lượt này (kiến trúc 3 tầng: SystemPlatform → máy chủ JSON → tủ), sửa D02 theo `R15-nhan-xet-D01-D02.md`. Viết D03 (trình tự start/stop) ngay khi §1 + §2 xong — hai mục đó chính là nội dung D03.

## 5. Báo cáo
`R18-bao-cao.md`, thứ tự §1 → §2 → §3 → §4. Mục nào chưa làm ghi "CHƯA LÀM" ở đầu mục, không viết đoạn mô tả thay thế.
