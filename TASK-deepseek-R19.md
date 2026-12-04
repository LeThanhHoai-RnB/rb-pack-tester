# Việc giao DeepSeek — R19: chuỗi Start của nhánh CÓ FILE (`StartAction`) + bố cục byte 0x0211 / 0x0202

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB: nhánh `cabinet-host-p0`, commit `d597290`. Không chạy phần cứng, không chạy Haosen. MongoDB chỉ ĐỌC.
> Không chép giá trị mật khẩu / chuỗi kết nối / khoá vào báo cáo — chỉ ghi "có" hoặc "không có".

## 0. Phản hồi R18

**Nhận (Claude đã mở từng dòng):**
- Máy chủ JSON là HSBT/BTS: `MasterIp = dev.RemoteIP`, `Port = dev.Port.GetValueOrDefault(10020)` (`Communication.decompiled.cs:3837-3838`); bản ghi `Device` "Charge ChanN" không có trường `Port` ⇒ 10020. HSBT mở cổng ở `BTS.cs:97045-97068`, gắn `DataLink.OnReadSocket` ở `BTS.cs:18440-18446`.
- Giao thức: gom UTF-8 tới đuôi `"end"`, giải `CmdModel{Cmd, Jstring}`, rẽ theo `Cmd` (`BTS.cs:16218-16285`).
- Kiến trúc 3 tầng SystemPlatform → HSBT → tủ. Đây là kết quả tốt, đưa vào D01.

**Sai — kết luận chính của §1.3:**
1. Hàm `Start(DeviceInfoModel)` (`BTS.cs:17076`) có HAI nhánh. R18 chỉ đi theo nhánh cuối:
   - `if (device.StepFilePath != null && != "")` + `File.Exists` (`:17105` trở đi): `DeCompressMulti` → `GetChannelInfo` → `ResetBindDbcToCANID` → `GetStepTable` → đọc `.sws` → **`new StartAction(...)` → `startAction.doAction(list3, …)`** rồi `return`.
   - Không có file: mới tới `new SeverStartAction(...)` (`:17265`).
   Bước 11 của scheme VF3 gửi `StepFilePath = D:\test\test.flow` ⇒ VF3 đi nhánh **`StartAction`** (`class StartAction`, `BTS.cs:199078`), gọi `SendCmdAdv(command, channelInfo, stepTable, customParamTable, version, updatatime, bookmarkTable)` ở `:199440` = overload **`BTS.cs:199599`**, KHÔNG phải `198774`.
2. Bảng §1.3 dẫn các dòng 198479, 198501, 198521, 198596, 198617 cho một hàm bắt đầu ở dòng 198774 — các dòng đó nằm TRƯỚC hàm. Số dòng phải là dòng thật của lời gọi; Claude sẽ `sed -n` từng dòng.
3. "Ai listen 10020: HSBT" mới đúng về code. Trên MÁY NÀY cổng chỉ mở khi `SocketConfig.IsStart` bật — chưa đọc file cấu hình (xem §1.4).

**Chưa làm trong R18:** §1.4, §1.5, toàn bộ §2, §3, §4. Chuyển sang lượt này theo thứ tự ưu tiên bên dưới.

Dòng gán mã lệnh Claude đã thấy trong overload `199599` (CHƯA đọc điều kiện bao quanh — việc của bạn):

| cmd | Dòng `.cmd =` | Class |
|---|---|---|
| 529 (0x0211) | 199835 | `SendAdvStepInfoCmd` |
| 518 (0x0206) | 199856 | `SendMatrixLimitTableCmd` |
| 519 (0x0207) | 199884 | `SeniorMatrixLimitTableCmd` |
| 266 (0x010A) | 199914 | `MapConstParamCmd` |
| 265 (0x0109) | 199942 | `MapValueParamCmd` |
| 276 (0x0114) | 199963 | `BookmarkValueParamCmd` |
| 280 (0x0118) | 199991 | `DBCSignalValueParamCmd` |
| 521 (0x0209) | 200046 | `initModelParam` |
| 514 (0x0202) | 200069 | `SendStepDataCmd` |
| 515 (0x0203) | 200091 | `SendWorkstionCmd` |
| 520 (0x0208) | 200176 | `SendMultiWorkstionCmd` |
| 263 (0x0107) | 200202 | `MapCustomParamCmd` |
| 769 (0x0301) | 200271 | `StartCmd` |

## 1. Việc ưu tiên 1 — chuỗi Start thật của VF3 (nhánh `StartAction`)

1. **`StartAction.OperationExcute`** (`BTS.cs:199078` → lời gọi `:199440`): liệt kê mọi việc làm TRƯỚC `SendCmdAdv` (đọc bảng nào của file bước, `InitValueParam`, bookmark, kiểm tra trạng thái kênh, điều kiện trả về sớm). Mỗi ý một file:dòng.
2. **`SendCmdAdv` `BTS.cs:199599-200770`**: bảng theo đúng thứ tự dòng, mỗi lệnh một hàng:
   `dòng lời gọi SendCmd · cmd (thập phân + hex) · class · điều kiện bao quanh (chép biểu thức, kể cả điều kiện của khối ngoài: bProID, monitorVer, num4 == 252, TripartiteEquipmentProCmd…) · timeout · xử lý khi ret lỗi (return / continue / bỏ qua)`.
   Nêu rõ phần đầu hàm (`:199612-199830`): `TripartiteEquipmentProCmd` là lệnh gì (mã lệnh), gửi khi nào, `monitorVer` lấy từ đâu.
3. **Áp vào `D:\test\test.flow`** (đọc bằng SQLite, bỏ 16 byte đầu như R04/R11): với từng điều kiện ở mục 2, ghi giá trị thật của file — `CONSTPARAMS`, `VALUEPARAMS`, `GLOBELPARAM` rỗng hay không; có bước `STEPNAME == 51` / `== 70` có GUID không; bảng bookmark, `DBCSignals`, `CUSTOM PARAM` có dòng không; ma trận giới hạn (0x0206/0x0207) lấy từ bảng nào. Kết quả cuối: **danh sách lệnh THỰC SỰ được gửi cho một lần start VF3**, theo thứ tự. Lệnh nào phụ thuộc giá trị đọc từ tủ (`bProID`, `monitorVer`) thì ghi "phụ thuộc tủ" kèm điều kiện, không đoán.
4. **Cấu hình máy chủ trên máy này**: `SocketConfig` (`IsStart`, `WindowSeverStart`, `IsTcpSeverStart`, `Ip`, `TcpStepPath`) được nạp từ file nào (`BAT.Framework.Config.SystemPara` — tìm nơi deserialize, file:dòng), rồi đọc file đó trong thư mục cài HSBT trên máy và ghi giá trị từng trường. Nếu file không có / không đọc được: ghi CHƯA BIẾT kèm đường dẫn đã thử.
5. Hai mục nợ: `StartProcess(SxChargeScheme)` — đủ 6 điều kiện toàn cục (`Communication.decompiled.cs:4094-4160`); `ChargeMethod.StartProcess` — nguyên câu lỗi an toàn và điều kiện (`:3990-4050`).

## 2. Việc ưu tiên 2 — bố cục byte của hai lệnh RB phải viết lại

Quy ước kích thước: payload SAU `cmd`. Mỗi lệnh: file:dòng hàm `pack`, bảng offset · trường · kiểu · kích thước · nguồn giá trị (cột nào của bảng `STEP`/`CHANNEL`), và MỘT ví dụ byte đầy đủ dựng từ bước đầu tiên của `test.flow`.

1. **0x0211 `SendAdvStepInfoCmd`**: hàm `pack` trong `NetConnectHelper.cs` (class ở vùng `:9757-9779`), cách `BTS.cs:199833-199836` điền nó, và `StepLoader.StepAdvInfoToStruct` (nghĩa tham số thứ ba; giá trị ở đường `199599`).
2. **0x0202 `SendStepDataCmd`**: `BTS.cs:200062-200070` + `StepLoader.StepDataToStruct` + `ApendBmsProtectDataToStruct` (bảo vệ BMS được chèn vào bước thế nào, từ `GLOBELPARAM` hay bảng nào). Kích thước một bước; so với con số 320 / 384 byte đang tranh cãi ở D02 mục 7.
3. **0x0301 `StartCmd`** theo đường này (`:200269-200278`): từng trường, nguồn của `StepGuid`, `hisPath`, `stepId`.
4. Sau khi xong 1–3 mới làm các lệnh có điều kiện mà mục §1.3 cho thấy THỰC SỰ được gửi với `test.flow` (trong số 0x0206, 0x0207, 0x0209, 0x0114, 0x0118, 0x0107, 0x0109, 0x010A, 0x0203, 0x0208). Lệnh không được gửi thì bỏ qua lượt này.
5. **0x0201** (`.cmd = 513` tại `BTS.cs:195987`, `NetConnectHelper.cs:5426`): thuộc hàm/class nào, người dùng làm gì thì chạy. Một đoạn ngắn — RB cần biết có bỏ 0x0201 khỏi chuỗi start hay không.

## 3. Việc ưu tiên 3 — nợ cũ

1. Hồ sơ BMS: các mục 2–6 của `TASK-deepseek-R17.md` §2, theo thứ tự đã ghi ở R18 §3. Script để trong `_mongoread\`.
   Dữ kiện mới Claude đã giải mã (dùng lại, không cần đo lại): chỉ có pack VF3 với 2 PN — `BAT69011000AA` (byte `softwore_version` của 0x5E0 = 11; 0x513 = `13 00 30…`) và `BAT69011010AA` (= 22; `13 00 00…`); `BMS_PackCNom` = 18,6 kWh; 0x5E0 phát khung số 1…38 × 3 giá trị; 0x5E1 2 khung × 7 đầu dò. Việc thêm cho bạn: `BMS_sourceID`/`BMS_CBV`/`BMS_Data0` của 0x513 nghĩa gì theo DBC (`VAL_`, comment), và hai PN khác nhau ở khung nào nữa (so từng ID, bỏ CRC/RC).
2. R15: sửa D01 (kiến trúc 3 tầng, có file:dòng của lượt R18 + sửa ở §0 lượt này), sửa D02 theo `R15-nhan-xet-D01-D02.md`, viết D03 (trình tự start/stop) khi §1 + §2 xong.

## 4. Báo cáo

`R19-bao-cao.md`, thứ tự §1 → §2 → §3. Quy tắc:
- Mỗi FACT một file:dòng mà Claude `sed -n` ra đúng nội dung đó. Trước khi ghi số dòng, tự kiểm: dòng có nằm TRONG hàm đang nói tới không.
- Khi một hàm có nhiều nhánh `if`, ghi rõ nhánh nào ứng với dữ liệu thật (ở đây: `StepFilePath` có giá trị).
- Mục nào chưa làm ghi "CHƯA LÀM" ở đầu mục, không viết đoạn mô tả thay thế.
