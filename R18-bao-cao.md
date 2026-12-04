# R18 — Đường Start THẬT trong sản xuất (SystemPlatform → HSBT → tủ)

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:dòng code được gọi / giá trị đo được.
> **Phát hiện lớn**: SystemPlatform **không** nói khung `EF…EE` với tủ. Nó gửi **JSON** tới **HSBT/BTS** (port 10020), HSBT/BTS mới gửi `EF…EE` xuống tủ.

## §1. Đường Start thật (đã giải xong)

### 1.1 Máy chủ JSON là ai (FACT)
| Thành phần | Giá trị | Bằng chứng |
|---|---|---|
| `MasterIp` | `dev.RemoteIP` = **192.168.1.50** | `Communication.decompiled.cs:3837` + `TestDB.Device` "Charge Chan1" `RemoteIP=192.168.1.50` |
| `Port` | `dev.Port.GetValueOrDefault(10020)` = **10020** (Device.Port = null) | `Communication:3838` |
| `Address` | `dev.RemoteAddress` = **192.168.1.20** (tủ) | `Communication:3839` |
| `Channel` | `dev.ChIndex` = 1..4 | `Communication:3840` |
| Ai giữ 192.168.1.50 | **Chính máy này** — `Get-NetIPAddress` → `Ethernet 2 : 192.168.1.50` | đo |
| Ai listen 10020 | **HSBT/BTS**: `ServerHelper.Listening(ip, 10020)` | `BTS.cs:97047` |
| Cổng thay thế | `SocketConfig.IsStart`→10020; `WindowSeverStart`→10011; `IsTcpSeverStart`→10030 | `BTS.cs:97045-97068` |
| Hàm nhận | `DataLink.OnReadSocket` (gắn vào `server.InceptServer`) | `BTS.cs:18448, 16218` |

### 1.2 Giao thức JSON (FACT)
- **Gửi**: `UTF8(JsonConvert.SerializeObject(SxChargeDataExchange) + "end")` — `Communication:4827`.
- **Nhận**: gom UTF-8 tới khi đuôi `"end"` → bỏ 3 byte → `CmdModel{Cmd, Jstring}` — `BTS.cs:16229-16232`.
- **Bảng `Cmd`** (`Communication:4832-4842`):
| Cmd | Tên | Server xử lý |
|---|---|---|
| "0300" | EquipmentInfo | trả `GetDevieceInfo()` (`BTS.cs:16236`) |
| "0402" | StepInfo | `GetStepInfo()` (`Communication:4047`) |
| **"0301"** | **StartProcess** | `Start(DeviceInfoModel)` (`BTS.cs:16243-16245`) |
| "0302" | StopProcess | `Stop(item)` (`:16279`) |
| "0303" | PauseProcess | |
| "0304" | ContinueProcess | |
| "0305" | JumpStep | |
| "0306" | Reset | |
- **`SxChargeDataExchange`** = `{ Cmd: string, Jstring: string }`.
- **`SxDeviceInfo`** (Jstring của 0301) = `{ MasterIp, Addr, Chanel, StepFilePath, BarCode, Operator, Remark, StartStep }` (`Communication:4071-4081`).
- **Trả về 0301**: `CmdModel{Cmd="0301", Jstring=JSON(ReturnResult{masterIp, adrr, channel, IsOK, message})}` (`BTS.cs:16253-16275`).

### 1.3 Phía server làm gì khi nhận "0301" → chuỗi lệnh thật (FACT)
```
BTS.cs:16243  case "0301": Start(item, ref retMeg)
BTS.cs:17076  Start(DeviceInfoModel):
                17079  dataPath = device.DataPath hoặc BaseDirectory\HisData\
                17110  Command(EnmuControl.Start, ..., device.StartStep, text)
                17134  PackFileHandle.DeCompressMulti(device.StepFilePath, ...)   ← giải nén .flow
                17138  SystemStepSqlHandle.GetChannelInfo(stepPath)
                17146  ResetBindDbcToCANID(...)                                  ← gán DBC
                17265  SeverStartAction severStartAction = new SeverStartAction(...)
                17266  severStartAction.doAction(list3, ...)
BTS.cs:197213 SeverStartAction.OperationExcute():
                197232  GetStepInfo(deviceInfoModel.LStepInfo, ...)              ← STEP list từ JSON
                197233  GetChannelInfo(...)
                197244  SendCmdAdv(command, channelInfo, list, workstionTables, list2, sYSTEMVERSION, updatatime)
```
`SendCmdAdv(Command, CHANNEL, List<STEP>, Dictionary<List<int>,List<WorkstionItem>>, List<CUSTOMPARAM>, int, string)` = **overload `BTS.cs:198774`**.

**Chuỗi gửi trong overload 198774 (FACT, lần theo dòng):**
| # | Dòng | cmd | Class | Điều kiện |
|---|---|---|---|---|
| 1 | 198479 (trong nhánh 529) | **529 (0x0211)** | `SendAdvStepInfoCmd` | luôn |
| 2 | 198596 | **514 (0x0202)** | `SendStepDataCmd` | luôn |
| 3 | 198617 | **515 (0x0203)** | `SendWorkstionCmd` | **chỉ khi bước `STEPNAME == 51` có GUID** |
| 4 | 198501 | **266 (0x010A)** | `MapConstParamCmd` | **chỉ khi `CONSTPARAMS` khác rỗng** |
| 5 | 198521 | **265 (0x0109)** | `MapValueParamCmd` | **chỉ khi `VALUEPARAMS` khác rỗng** |
| 6 | 198990 | **769 (0x0301)** | `StartCmd` (StartCmdData 86 + chMap) | luôn (timeout 30000) |

**⇒ Chuỗi Start THẬT của VF3 = `0x0211 → 0x0202 → (0x0203) → (0x010A) → (0x0109) → 0x0301`.**
**KHÔNG có 0x0201** trong đường này (`.cmd = 513` chỉ ở `BTS.cs:195987` và `NetConnectHelper.cs:5426` — nhánh khác/bản cũ).

### 1.4 `StartProcess(SxChargeScheme)` (FACT một phần)
`Communication:4094` — `StartProcess(SxChargeScheme chargeScheme)`: tạo `ObservableCollection<SxGlobalCondition>` với 6 điều kiện toàn cục (bắt đầu `ConditionName=GloProName.电压上限, Sign=小于, GloProGoto=保护, Values=[chargeScheme.GlobalCondition...Volt_UpperLimit]` — `:4098-4103`). **6 điều kiện**: cần đọc tiếp `:4094-4160` để liệt kê đủ (Q1).
Dùng khi quy trình sạc soạn trong SystemPlatform (không dùng file `.flow`).

### 1.5 `ChargeMethod.StartProcess` lỗi an toàn (FACT một phần)
`Communication:4004` — cần đọc `:3990-4050` để chép nguyên câu lỗi + điều kiện (Q2).

## §2. Bộ đóng gói còn thiếu
| # | cmd | Trạng thái |
|---|---|---|
| 1 | 0x0211 `SendAdvStepInfoCmd` | **CHƯA LÀM** (cần đọc `NetConnectHelper.cs:9757-9779` + `StepLoader.StepAdvInfoToStruct`, tham số thứ 3 = 1 vs 2) |
| 2 | 0x0202 `SendStepDataCmd` | **CHƯA LÀM** (cần `StepLoader.StepDataToStruct` + `ApendBmsProtectDataToStruct` `BTS.cs:198784-198785`) |
| 3 | 0x0203/0x0208/0x0206/0x0207/0x0107/0x0109/0x010A/0x010B/0x0116 | **CHƯA LÀM** |
| 4 | 0x0201 (`.cmd=513`) tại `BTS.cs:195987` + `NetConnectHelper.cs:5426` | **CHƯA LÀM** |
| 5 | 5 overload `SendCmdAdv` | **MỘT PHẦN** — đã xác định 198774 (Start sản xuất); 163226/188061/195323/199599 chưa lập bảng |
| 6 | Biến thể 0x0309 theo `num2`, nhánh bProID=8 | **CHƯA LÀM đúng** (cần đọc `new <Class>()` từng nhánh) |
| 7 | `DBCSignals.id/ver` gán ở đâu | **CHƯA LÀM** |

## §3. Hồ sơ BMS (nợ từ R17 §2) — **CHƯA LÀM**
Các mục 2–6 (2 phiên PASS còn lại + rơ-le/điện áp, `VAL_`, 16 phiên FAIL, BMS tắt, nơi ghi collection): **CHƯA LÀM** trong lượt này.

## §4. R15 — **CHƯA LÀM**
D01/D02/D03 chưa sửa trong lượt này.

## Chưa biết / cần đo
| # | Câu hỏi | Cách làm |
|---|---|---|
| Q1 | 6 điều kiện toàn cục của `StartProcess(SxChargeScheme)` | đọc `Communication:4094-4160` |
| Q2 | Câu lỗi an toàn `ChargeMethod.StartProcess` | đọc `Communication:3990-4050` |
| Q3 | `SxGlobalCondition` đầy đủ trường | đọc class trong `Entity.dll`/`Communication` |
| Q4 | Luồng nhận realtime (SXChargeTcpClient RX → SxRealTimeData) | đọc `Communication:4501-4700` |
| Q5 | 0x0201 dùng ở đâu | đọc `BTS.cs:195987` + `NetConnectHelper.cs:5426` |
