# R19 — Chuỗi Start nhánh CÓ FILE (`StartAction`) + bố cục byte

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:dòng (đã tự kiểm dòng nằm TRONG hàm).
> Sửa R18: VF3 đi nhánh **`StartAction`** (`BTS.cs:199078`), không phải `SeverStartAction`; `SendCmdAdv` = **overload `BTS.cs:199599`** (7 tham số), không phải 198774.

## §1. Chuỗi Start thật của VF3

### 1.1 `StartAction.OperationExcute` → `SendCmdAdv` (FACT)
- `BTS.cs:199078` `class StartAction : ActionBase`; `OperationExcute` đọc bảng `.sws` (`GetStepInfo`/`GetChannelInfo`/`GetWorkstionTables2`), tạo `Command`, rồi **`BTS.cs:199440` `if (SendCmdAdv(command, channelInfo, stepTable, customParamTable, version, updatatime, bookmarkTable))`** → **overload `BTS.cs:199599`**.
- Không có lệnh `SendCmd` nào TRƯỚC 199440 (đã quét 199077-199445).

### 1.2 `SendCmdAdv` overload **199599** — bảng 13 lệnh (FACT)
Chữ ký: `SendCmdAdv(Command, CHANNEL, List<STEP>, List<CUSTOMPARAM>, int version, string updatatime, List<Val_Bookmark>)` (`BTS.cs:199599`).
Đầu hàm (`199602-199645`): `dbcflag = GLOBELPARAM ≠ ""`; `AdvStepInfoStt = StepAdvInfoToStruct(info, dbcflag, 1, version, stepList, ref tripartite)` — **tham số 3 = 1** (đường này; = 2 ở overload 188061); `MatrixLimitDataToStruct`, `DBCSianalDataToStruct`, `SeniorMatrixLimitDataToStruct`, `StepDataToStruct`, `CustomParamStruct`.

| # | Dòng gửi | cmd | Class | Điều kiện bao quanh | Timeout | Khi ret lỗi |
|---|---|---|---|---|---|---|
| 1 | **199836** | **529 (0x0211)** | `SendAdvStepInfoCmd` | **`if (info.GlobalMatrix ≠ "") && list8.Count > 0`** (`:199811, :199825`) | 60000 | retValue≠0 → flag=true, ErrList, `continue` |
| 2 | 199857 | 518 (0x0206) | `SendMatrixLimitTableCmd` | `list != null && list.Count > 0` (`:199846`) | 60000 (overload `monitorType`) | retValue≠0 **và ≠26** → `continue` |
| 3 | 199893 | 519 (0x0207) | `SeniorMatrixLimitTableCmd` | `list3 != null && list3.Count > 0` (`:199874`) | 60000 | retValue≠0 và ≠26 → `continue` |
| 4 | 199923 | 266 (0x010A) | `MapConstParamCmd` | `info.CONSTPARAMS ≠ null && Trim() ≠ ""` (`:199910`) | 60000 | |
| 5 | 199944 | 265 (0x0109) | `MapValueParamCmd` | `info.VALUEPARAMS ≠ null && Trim() ≠ ""` (`:199938`) | 60000 | |
| 6 | 199972 | **276 (0x0114)** | `BookmarkValueParamCmd` | `lstBookmark != null && Count > 0` (`:199959`) | 60000 | |
| 7 | 200011 | 280 (0x0118) | `DBCSignalValueParamCmd` | `list2 != null && Count > 0` (`:199986`) | 60000 | |
| 8 | 200047 | 521 (0x0209) | `initModelParam` | `info.InitModelParam ≠ ""` (`:200025`) | 60000 (overload `b`) | |
| 9 | 200070 | **514 (0x0202)** | `SendStepDataCmd` | (luôn) | 60000 | |
| 10 | 200107 | 515 (0x0203) | `SendWorkstionCmd` | `step.STEPNAME == 51 && step.GUID != ""` (`:200082`) | 60000 | |
| 11 | 200177 | 520 (0x0208) | `SendMultiWorkstionCmd` | `step2.STEPNAME == 70 && step2.GUID != ""` (`:200128`) | 60000 | |
| 12 | 200203 | 263 (0x0107) | `MapCustomParamCmd` | `list5 != null && Count > 0` (`:200196`) | 60000 | |
| 13 | **200278** | **769 (0x0301)** | `StartCmd` | (luôn) | **30000** | retValue+100==100 → OK |

**Bổ sung so R18**: có **276 (0x0114) BookmarkValueParamCmd** trong chuỗi (R18 thiếu); 529 **chỉ gửi khi GlobalMatrix có giới hạn** (không phải "luôn").

### 1.3 Áp vào `D:\test\test.flow` (FACT)
`CHANNEL`: `GLOBELPARAM = "D|B|1|E7ACDC…"` (≠ rỗng → dbcflag=true); `CONSTPARAMS=" "`; `VALUEPARAMS=" "`; `InitModelParam=""`; `GlobelMatrix=""`.
`STEP` (6 dòng): num 1/3/5 = name 1 (Standby), num 2 = **17 (CC) p1=52**, num 4 = **33 (CCD) p1=52**, num 6 = 255 (End, GUID=' '); **không có name 51/70**.
`DBCSignals`: **8 dòng**; `CUSTOMPARAM`: **0**; `BOOKMARKTABLE`: **0**; `SENIORMARTIX` mọi bước = "".

**⇒ Danh sách lệnh THỰC SỰ gửi cho một lần start VF3 (test.flow):**
| cmd | Gửi? | Lý do |
|---|---|---|
| 529 | ❌ | `GlobelMatrix=""` → khối `:199811` bị bỏ |
| 518 | ? | `list = MatrixLimitDataToStruct(stepList)` — phụ thuộc BMSADVANCEDSET (bước 2/4 có SOC cutoff) → **cần đọc hàm** (Q1) |
| 519 | ❌ | `SENIORMARTIX=""` mọi bước |
| 266/265 | ❌ | CONSTPARAMS/VALUEPARAMS = " " |
| 276 | ❌ | BOOKMARKTABLE 0 |
| **280** | ✅ | DBCSignals 8 dòng |
| 521 | ❌ | InitModelParam="" |
| **514** | ✅ | luôn |
| 515/520 | ❌ | không có STEPNAME 51/70 |
| 263 | ❌ | CUSTOMPARAM 0 |
| **769** | ✅ | luôn |

**⇒ Chuỗi tối thiểu chắc chắn: `280 (0x0118) → 514 (0x0202) → 769 (0x0301)`** (cộng 518 nếu `MatrixLimitDataToStruct` trả >0 — Q1).

### 1.4 Cấu hình máy chủ trên máy này — **CHƯA LÀM**
Chưa tìm nơi deserialize `BAT.Framework.Config.SystemPara.SocketConfig` (file:dòng) và chưa đọc file cấu hình HSBT trên máy (Q2).

### 1.5 Hai mục nợ — **CHƯA LÀM**
6 điều kiện `StartProcess(SxChargeScheme)` (`Communication:4094-4160`) + câu lỗi `ChargeMethod.StartProcess` (`:3990-4050`): **CHƯA đọc** (Q3).

## §2. Bố cục byte

### 2.3 0x0301 `StartCmd` (FACT — `BTS.cs:200269-200278`) ✅
| Trường | Nguồn |
|---|---|
| `cmd = 769` | `:200271` |
| `chMap` | `commandItem.channel.ToArray()` `:200272` |
| `scmd.chNumber` | `(short)chMap.Length` `:200273` |
| `scmd.StepGuid[40]` | `bytes` (guid) `:200274` |
| `scmd.hisPath[40]` | `UTF8(text3)` `:200275-200276` |
| `scmd.stepId` | `scmd.stepnum` `:200277` |
| timeout | 30000 `:200278` |

Payload = `StartCmdData(86) + chMap(2N)` — khớp D02.

### 2.1 0x0211 / 2.2 0x0202 — **CHƯA LÀM**
Cần đọc `NetConnectHelper.cs:9757-9779` (class `SendAdvStepInfoCmd` + `pack`) + `StepLoader.StepAdvInfoToStruct`; và `StepDataToStruct` + `ApendBmsProtectDataToStruct` (`BTS.cs:198784-198785`).

### 2.5 0x0201 — **CHƯA LÀM** (cần đọc `BTS.cs:195987`, `NetConnectHelper.cs:5426`).

## §3. Nợ cũ — **CHƯA LÀM**
Hồ sơ BMS (2 phiên PASS còn lại, `VAL_`, 16 phiên FAIL, BMS tắt, nơi ghi collection) + R15 D01/D02/D03: **CHƯA LÀM** trong lượt này.

## Chưa biết / cần đo
| # | Câu hỏi | Cách làm |
|---|---|---|
| Q1 | `MatrixLimitDataToStruct` với test.flow có >0 không (quyết định 518) | đọc hàm `StepLoader.MatrixLimitDataToStruct` |
| Q2 | `SocketConfig` deserialize ở đâu + file cấu hình | grep `SocketConfig` trong `BAT.Framework`/`BTS.cs` |
| Q3 | 6 điều kiện StartProcess(SxChargeScheme) + câu lỗi ChargeMethod | đọc `Communication:3990-4160` |
| Q4 | 0x0211/0x0202 pack | đọc `NetConnectHelper.cs:9757-9779` + `StepDataToStruct` |
| Q5 | 0x0201 dùng ở đâu | đọc `BTS.cs:195987`, `NetConnectHelper.cs:5426` |
