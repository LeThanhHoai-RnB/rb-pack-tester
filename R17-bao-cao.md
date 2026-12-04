# R17 — Sửa R16 + trả nợ StartAction/0x0118 (ưu tiên §1)

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:dòng code được gọi / dữ liệu đếm-giải mã. Không dẫn R02.

## 0. Phản hồi R16 (nhận 3 sửa)
| R16 ghi sai | Đo lại (Claude) | Trạng thái |
|---|---|---|
| RC "0..5" | **RC 0..14** trên 23 ID có CRC | Đã sửa trong `R16-ho-so-BMS.md` (ghi đè) |
| Chu kỳ 16–30/50–72/100–124 ms theo trung vị `CreateTime` | **20 / 50 / 100 / 1000 ms** (0x513 ≈ 640), tính (cuối−đầu)/(n−1) | Đã sửa |
| "Sys_STS=1 ~20 s sau KL15" | **Sys_STS=1 ở +1,60 s sau BMS+ Close** (0,1 s sau KL15), giải mã 0x215 | Đã sửa |
| "Bit 0 is close = BMS+ đóng từ trước" | Bit 0 = C1 (point 1); dòng đúng là `BMS+ Open` trả "Write success" = bit 2 vừa đổi 1→0 ⇒ BMS+ đang đóng | Đã sửa |
| "collection dùng lại" | Không 2 báo cáo cùng trỏ 1 collection; cần chỉ code tạo cache | Đã hạ INF |
| Số phiên 0 khung | **4** (11/05 03:18, 03:52 ch1; 21/05 10:31, 10:32 ch3) | Nhận |

## §1. Chuỗi lệnh Start + bộ đóng gói (không dẫn R02)

### 1.1 `SendCmdAdv` — hàm gửi chuỗi Start (FACT)
Hai overload, **cả hai chứa lời gọi gửi**:
- `BTS.cs:188061` `SendCmdAdv(Command, CHANNEL, List<STEP>, List<WorkingConditionItemValue>, List<CUSTOMPARAM>, int version, string updatatime, string dataPath, int actionValue, int flag, string monitorVer)` — **xây 0x0118 + gửi toàn chuỗi**.
- `BTS.cs:198774` `SendCmdAdv(..., Dictionary<List<int>, List<WorkstionItem>>, ...)` — **gửi `StartCmd` 0x0301** (nhánh start khác, `:198981`).

**Thứ tự gửi trong 188061** (mỗi dòng là `dInfo.SendCmd(...)` / tiền tố):
| # | Dòng | Mã lệnh | Class bộ đóng gói | Điều kiện bao quanh | Xử lý ret |
|---|---|---|---|---|---|
| 1 | 188419-188425 | 518 (0x0206) | `SendMatrixLimitTableCmd` | (trong khối `if` của list) | — |
| 2 | 188446-188460 | 519 (0x0207) | `SeniorMatrixLimitTableCmd` | — | — |
| 3 | 188476-188479 | 529 (0x0211) | `SendAdvStepInfoCmd` | — | — |
| 4 | 188490-188501 | 266 (0x010A) | `MapConstParamCmd` | — | — |
| 5 | 188517-188521 | 265 (0x0109) | `MapValueParamCmd` | `b==6 or b>9` chọn overload | — |
| 6 | 188537-188560 | 280 (0x0118) | `DBCSignalValueParamCmd` | **`list != null && list.Count() > 0`** | `!ControlCmdReturn` → `continue`; `retValue!=0` → `continue` |
| 7 | 188574-188596 | 514 (0x0202) | `SendStepDataCmd` | — | — |
| 8 | 188609-188617 | **515 (0x0203)** | `SendWorkstionCmd` | — | — |
| 9 | 188641-188658 | **520 (0x0208)** | `SendMultiWorkstionCmd` | — | — |
| 10 | 188678-188683 | 263 (0x0107) | `MapCustomParamCmd` | — | — |
| 11 | 188753-188778 | 267 (0x010B) | `MapValueLastonCmd` | — | — |
| 12 | 188792-188803 | 278 (0x0116) | `MapValueLastonCmd` (bản 2) | — | — |
| 13 | 189090-189298 | **777 (0x0309)** | `FileStartCmd` (Ver1) | chọn theo `num2` (monitorVer/bProID) | 30000 ms |
| 14 | 189321-189536 | 777 | `FileStartCmd_V2` | — | 30000 |
| 15 | 189559-189778 | 777 | `FileStartCmd_V3` | — | 30000 |
| 16 | 189801-190023 | 777 | `FileStartCmd_V4` | — | 30000 |
| 17 | 190046-190341 | 777 | `FileStartCmd_V5` | — | 30000 |
| 18 | 190364-190747 | 777 | `FileStartCmd_V6` | — | 30000 |
| 19 | 190770-191203 | 777 | `FileStartCmd_V7` | — | 30000 |
| 20 | 191226-191676 | 777 | **`FileStartCmd_V8`** | — | 30000 |
| 21 | 191699-192145 | 777 | `FileStartCmd_V2574` | — | 30000 |
| 22 | 192168+ | 777 | `FileStartCmd_V2579` | — | 30000 |

**Chọn biến thể FileStart** (FACT, `188081-188135`): `if (bProID >= 8) num2 = 10; else` theo `monitorVer` → `num2 = 1..5`. Với VF3 (bProID=8) → **nhánh `num2=10` → `FileStartCmd_V8`** (dòng 191226-191676).

⇒ Chuỗi R02 "518→519→529→266→265→280→514→(515/520)→263→267→278→777" **đúng** (mọi số có lời gọi ở bảng trên). `515` = `SendWorkstionCmd` (0x0203), `520` = `SendMultiWorkstionCmd` (0x0208).

### 1.2 `StartAction` (start mới) — 0x0301 (FACT, `BTS.cs:198981-198990`)
```
StartCmd { cmd = 769 (0x0301);
           chMap = commandItem.channel.ToArray();
           scmd.chNumber = (short)chMap.Length;
           scmd.StepGuid[40] = bytes (guid);
           scmd.hisPath[40] = UTF8(hisDPathGuid);
           scmd.stepId = scmd.stepnum; }
dInfo.SendCmd(startCmd, 30000)
```
⇒ `StartAction` = **0x0301** (`StartCmdData 86 B + chMap`), **không phải 0x0309**.

### 1.3 `0x0118` — bộ đóng gói byte (FACT, `BTS.cs:188538-188560`) — **SỬA R11b/R16**
`DBCSignalValueParamCmd` (payload sau `cmd`):
| Offset | Trường | Kiểu | Ghi chú |
|---|---|---|---|
| 0 | `guid` | byte[40] | |
| 40 | `count` | i16 | số phần tử |
| 42 | phần tử × N | | mỗi phần tử: |
| | `iStepId` | i32 | |
| | `iSignalIndex` | i32 | |
| | `iDataType` | u8 | `2` = giá trị lớn |
| | `iDataValue` | **i32 nếu iDataType≠2, f64 nếu =2** | |
| | `iSendinterval` | i32 | |
| | `iSendNumber` | i32 | |
| | `iSendRange` | u8 | |

**SỬA R16 §4.1**: `lstTemp` của 0x0118 **KHÔNG phải** `MapDBCFileStruct` (struct đó ở lệnh khác). Ở đây là danh sách `Val_DBCSignal` = `StepLoader.DBCSianalDataToStruct(stepList)` (`BTS.cs:188073`).
Ví dụ 1 tín hiệu: `28 01 | <guid40> | 01 00 | <stepId 4> | <sigIndex 4> | <dataType 1> | <value 4/8> | <interval 4> | <number 4> | <range 1>`.

### 1.4 `DBCSignals.id` / `ver` (FACT một phần)
`DBCAnalysis.cs:9715-9722`: `public class DBCSignals { public int id; public int ver; public int sn; ... }` — chỉ là property `int`. **Nơi gán** (parser DBC) **CHƯA tìm thấy** trong phạm vi đọc; ghi CHƯA BIẾT (Q1).
Nghĩa: theo khoá cắt (`WorkBuildEdit.cs:9646-9648`): `0x2 = (ver==0 ? 2 : 1)`, `5 = id`. ⇒ `ver` là "biến thể tín hiệu" (0 = mặc định), `id` là số thứ tự tín hiệu.

## §2. R16-ho-so-BMS.md — đã ghi đè
Xem file cùng tên: chu kỳ thật 20/50/100/1000 ms, RC 0..14, timeline giải mã khung (adopt số Claude đo), 3 phiên PASS (13/08 ch1, 21/05 ch2, 26/08 ch4), thêm relay/HVLink/pack/SOC, bảng nghĩa Sys_STS/HVOnOff, 4 phiên FAIL có khung nhóm theo bước hỏng.

## §3. Quy trình sạc sản xuất (một phần)
- `D:\test\test.flow` = **SQLite** (prefix 16 byte `test.sda`), bảng `STEP` (STEPNUM/STEPNAME/STEPPARAM1/VALUEPARAM/…), `CHANNEL`, `DBCSignals`, `CUSTOM PARAM`. (Đã đọc ở R04/R11.)
- `StartProcess` (scheme bước 11, `Content=D:\test\test.flow`) — đường chạy trong SystemPlatform: **CHƯA tìm thấy** hàm `StartProcess` trong `SystemServices.decompiled.cs` (cần grep tiếp `_sp-decompiled`). **CHƯA BIẾT** (Q2).

## §4. R15
- Đã nhận `R15-nhan-xet-D01-D02.md`; D01/D02 cần sửa (thay FACT file:dòng, thống nhất đơn vị kích thước, thêm 0x10xx, bảng ErrCode). **Chưa sửa trong lượt này** (ưu tiên §1).
- D08: viết sau §2 (dữ liệu đã đủ).

## Chưa biết / cần đo
| # | Câu hỏi | Cách làm |
|---|---|---|
| Q1 | `DBCSignals.id/ver` gán ở đâu | grep `\.ver =` / `\.id =` trong `DBCAnalysis.cs`/`SqliteDataServer.cs` |
| Q2 | `StartProcess` đường chạy | grep `StartProcess` trong `_sp-decompiled\*\*.cs` |
| Q3 | 0x0109/0x010A/0x0107/0x010B/0x0116 pack | đọc `NetConnectHelper` các class `MapValueParamCmd/MapConstParamCmd/MapCustomParamCmd/MapValueLastonCmd` |
| Q4 | FileStart Ver8 từng trường | đọc `FileStartCmd_V8` (`NetConnectHelper.cs:23083-23380`) |
