# R20 — Bố cục BYTE chuỗi Start VF3 (0x0211, 0x0118, 0x0202, 0x0206)

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:dòng. Kích thước = payload SAU `cmd` (2 byte).

## 0. Sửa R19 (nhận)
0x0211 **luôn gửi** — điều kiện `GlobalMatrix` chỉ quyết định nối `list8` vào `list`, không bao quanh `SendCmd(529)`. (Bài học: đếm ngoặc, không lấy `if` gần nhất.)
⇒ Chuỗi Start VF3 = **0x0211 → (0x0206 nếu list>0) → 0x0118 → 0x0202 → 0x0301**.

## §1.5 BẢNG TỔNG KẾT (đặt đầu báo cáo)
| Thứ tự | cmd | Gửi với test.flow? | Kích thước payload (byte) | Dòng `SendCmd` / `pack` |
|---|---|---|---|---|
| 1 | **0x0211 (529)** | ✅ **luôn** | `40 + 1 + (items) + 1 + (items) + 1 + (items)` — phụ thuộc số item | Send `BTS.cs:199836`; pack `NetConnectHelper.cs:23962` (`packAdv`) |
| 2 | 0x0206 (518) | ❌ **KHÔNG** | 0 | Send `BTS.cs:199857`; điều kiện `list.Count>0`; `MatrixLimitDataToStruct` lọc `OTHERADVANCEDSET` tiền tố "18" (`SqliteDataServer.cs:50574-50585`) — test.flow `OTHERADVANCEDSET` toàn "/" → **0 phần tử** |
| 3 | **0x0118 (280)** | ✅ (DBCSignals 8) | `40 + 2 + N×22` (N=8 → **218**) | Send `BTS.cs:200011`; pack `NetConnectHelper.cs:5184-5198`; nguồn `SqliteDataServer.cs` `DBCSianalDataToStruct` |
| 4 | **0x0202 (514)** | ✅ luôn | `40+4+4+4 + Σ(8 + bodyLen)` | Send `BTS.cs:200070`; class `NetConnectHelper.cs:9528`; struct `StepUnit` `:9491`; `StepDataToStruct` `SqliteDataServer.cs` |
| 5 | **0x0301 (769)** | ✅ luôn | `86 + 2N` | Send `BTS.cs:200278`; `StartCmd` (đã chốt D02) |

## §1.1 0x0211 `SendAdvStepInfoCmd`

### (a) Class + pack (FACT)
- `SendAdvStepInfoCmd : CommonCmd { public AdvStepInfoStt stepInfo; }` — `NetConnectHelper.cs:9779-9781`.
- `AdvStepInfoStt` — `NetConnectHelper.cs:9757-9777`:
```
byte[] stepGuid            // [MarshalAs(SizeConst=40)] → 40 B
byte   ProtetItemCount     // 1 B
StepInfoProtetItem[] StepInfoProtetItems
byte   RecordItemCount     // 1 B
StepInfoRecordItem[] StepInfoRecordItems
byte   advancedCount       // 1 B
StepInfoAdvancedItem[] StepInfoAdvancedItems
```
- `packAdv(SendAdvStepInfoCmd)` — `NetConnectHelper.cs:23962`:
```
list.AddRange(BitConverter.GetBytes(rData.cmd));      // cmd (2) — caller thêm, quy ước payload SAU cmd
list.AddRange(stepInfo.stepGuid);                     // 40
foreach ProtetItem: list2 = ProtetType(i32) + [b(u8) + values...]   // :23973-23996
...
```

### (b) Bảng offset (payload sau cmd) — phần ĐÃ CHỐT
| Offset | Trường | Kiểu | Kích thước | Nguồn |
|---|---|---|---|---|
| 0 | `stepGuid` | byte[40] | 40 | `info.GUID` (CHANNEL/STEP GUID) |
| 40 | `ProtetItemCount` | u8 | 1 | số `StepInfoProtetItem` |
| 41 | `StepInfoProtetItems` | mảng | biến đổi | `StepInfoProtetItem{ProtetType i32, ...}` |
| … | `RecordItemCount` | u8 | 1 | |
| … | `RecordItems` | mảng | biến đổi | |
| … | `advancedCount` | u8 | 1 | |
| … | `AdvancedItems` | mảng | biến đổi | |

### (c) Tổng — **CHƯA BIẾT đầy đủ**
Kích thước = `40 + 1 + Σ(protet) + 1 + Σ(record) + 1 + Σ(advanced)` — **cần đọc tiếp `packAdv` 23996-24045** + `StepInfoProtetItem`/`StepInfoRecordItem`/`StepInfoAdvancedItem` (Q1).

### (d) Dump hex — **CHƯA LÀM** (chờ Q1).

### `StepLoader.StepAdvInfoToStruct` (FACT vị trí, CHƯA đọc body)
`SqliteDataServer.cs:50963` `StepAdvInfoToStruct(CHANNEL info, bool dbcflag, int type, int version, List<STEP> stepList, ref TripartiteEquipmentProCmd tripartite)`.
- `type = 1` (đường 199599; `=2` ở overload 188061).
- `dbcflag = GLOBELPARAM ≠ ""` (test.flow: **true**).
- `version` — CHƯA rõ (bảng VERSION của file hay `SysVersion`) (Q2).

### `TripartiteEquipmentProCmd` (FACT vị trí)
`BTS.cs:199612` `new TripartiteEquipmentProCmd()` — **CHƯA đọc** mã lệnh + điều kiện gửi (Q3).

## §1.2 0x0118 `DBCSignalValueParamCmd`

### (a) Class + pack (FACT)
- `DBCSignalValueParamCmd : CommonCmd { byte[40] guid; List<byte> lstTemp; }` — `NetConnectHelper.cs:9258-9269`.
- Pack: `NetConnectHelper.cs:5184-5198` → `cmd + guid[40] + lstTemp`.
- `lstTemp` dựng `BTS.cs:188542-188558`: `count(i16)` + `N × { iStepId(i32) + iSignalIndex(i32) + iDataType(u8) + iDataValue(i32 nếu ≠2, f64 nếu =2) + iSendinterval(i32) + iSendNumber(i32) + iSendRange(u8) }`.

### (b) Bảng offset (payload sau cmd)
| Offset | Trường | Kiểu | Kích thước | Nguồn |
|---|---|---|---|---|
| 0 | `guid` | byte[40] | 40 | GUID phiên |
| 40 | `count` | i16 | 2 | `list.Count` (số tín hiệu) |
| 42 | `iStepId` | i32 | 4 | `Val_DBCSignal.iStepId` |
| 46 | `iSignalIndex` | i32 | 4 | `iSignalIndex` |
| 50 | `iDataType` | u8 | 1 | `iDataType` |
| 51 | `iDataValue` | i32 hoặc f64 | **4 hoặc 8** | `iDataValue` |
| 55/59 | `iSendinterval` | i32 | 4 | |
| 59/63 | `iSendNumber` | i32 | 4 | |
| 63/67 | `iSendRange` | u8 | 1 | |

### (c) Tổng
- Nếu mọi `iDataType ≠ 2` (i32): mỗi phần tử = `4+4+1+4+4+4+1 = 22` B → payload = `40 + 2 + 22N`.
- **Với `test.flow` N=8 → `40 + 2 + 176 = 218` B** (giả định iDataType≠2; nếu có iDataType=2 thì +4 B/phần tử).

### (d) Nguồn giá trị — **CHƯA đọc `DBCSianalDataToStruct`** (Q4)
Cần đọc `SqliteDataServer.cs` `public static List<Val_DBCSignal> DBCSianalDataToStruct(List<STEP> stepList)` (`:50840`) để biết lấy từ cột nào của STEP (có thể là `BMSADVANCEDSET`/`DBCSIGNAL`, không phải bảng `DBCSignals`).

### Dump hex — **CHƯA LÀM** (chờ Q4).

## §1.3 0x0202 `SendStepDataCmd`

### (a) Class + pack + struct (FACT)
- `SendStepDataCmd : CommonCmd { byte[40] guid; int StepCount; int startStepId; int StepLen; List<StepUnit> stepUnitData; }` — `NetConnectHelper.cs:9528-9544`.
- `StepUnit` — `NetConnectHelper.cs:9491-9511`:
```
int stepId; int len; byte stepName;
[MarshalAs(SizeConst=3)] StepValueUnit[] paramTable;   // 3 trong struct
StepCutValue condionts; uint cycNumber; StepRecordValue records;
StepAdvancedItem[] stepAdvancedItems; StepAdvancedTempItem[] stepAdvancedTempItem;
```
- Pack thủ công `NetConnectHelper.cs:23620-23824` (R08c/agent-12): header `guid[40]+StepCount(i4)+startStepId(i4)+StepLen(i4)`; mỗi bước `stepId(i4)+bodyLen(i4)+body`.

### (b) Bảng offset (header, payload sau cmd)
| Offset | Trường | Kiểu | Kích thước | Nguồn |
|---|---|---|---|---|
| 0 | `guid` | byte[40] | 40 | GUID phiên |
| 40 | `StepCount` | i32 | 4 | `stepList.Count` (test.flow: **6**) |
| 44 | `startStepId` | i32 | 4 | `startStepId` |
| 48 | `StepLen` | i32 | 4 | |
| 52 | bước 0 | | `8 + bodyLen` | `StepUnit` |

### (c) Tổng — **CHƯA BIẾT** (mỗi bước phụ thuộc `paramTable`/`condionts`; cần đọc `StepDataToStruct` + pack body).

### (d) Dump hex — **CHƯA LÀM** (Q5).

### `ApendBmsProtectDataToStruct` (FACT)
Được dẫn ở `BTS.cs:198784-198785` — thuộc **overload 198774** (đường `SeverStartAction`), **KHÔNG gọi trong 199599**. (Xác nhận: 199599 không có tên hàm này trong 199602-200770.)

## §1.4 0x0206 `SendMatrixLimitTableCmd` — **KHÔNG GỬI** (FACT)
`MatrixLimitDataToStruct` (`SqliteDataServer.cs:50565`):
- Duyệt từng `STEP.OTHERADVANCEDSET`, split `/`, chỉ lấy item có `Substring(0,2) == "18"` (`:50582-50585`), rồi split `*`, mỗi phần tử `array4.Length > 11`/`> 10` → JSON `array4[11]`/`[10]` → `MatrixLimitTable`.
- **test.flow**: `OTHERADVANCEDSET = " / / / / ... "` (toàn "/") → không có tiền tố "18" → **list.Count = 0** → `if (list != null && list.Count > 0)` (`BTS.cs:199846`) **false** → **0x0206 KHÔNG gửi**.

## §1.6 BMSADVANCEDSET — chuỗi đầy đủ + đường vào wire (trả lời bổ sung R20)

### Chuỗi thật trong `test.flow` (FACT, đọc SQLite `D:\test\test.flow`)
| STEPNUM | STEPNAME | STEPPARAM1 | BMSADVANCEDSET (full) |
|---|---|---|---|
| 1/3/5 | 1 (Standby) | ' ' | '' |
| **2** | **17 (CC sạc)** | **52** | `或|DBC_C1-BMS_SocActual_EST_1|135173|>=|40|percent|下一步| |0|0||1||` |
| **4** | **33 (CCD xả)** | **52** | `或|DBC_C1-BMS_SocActual_EST_1|135173|<=|38|percent|下一步| |0|0||1||` |
| 6 | 255 (End) | ' ' | `U+3000` (1 ký tự) |

### Đường vào wire 0x0202 (FACT — lần theo dòng)
```
StepDataToStruct (SqliteDataServer.cs:50276)
  → StepDataItemToStruct (gọi :50293)
    → :49358 SetWorkStepBMSExternParamItemEx(STEPNAME, BMSADVANCEDSET, …)
    → :48164 item.cutType = GetType(135173, tjType=0) = 0x21005
    → :48200 item.optType = (cmp & 0xF) | (logic<<4) = 0x13 (>=,或) / 0x14 (<=,或)
    → :48229.. item.jumpTpye = 0 (下一步)
    → item.value = { len=1, type=0, radio=1.0, values=[40] hoặc [38] }
    → gom vào List<StepCutValueUnit> → StepUnit.condionts
```
⇒ **BMSADVANCEDSET KHÔNG nằm ở cột CUTOFF* chuẩn, cũng KHÔNG phải bảng `DBCSignals`; nó đi vào `StepUnit.condionts` (mảng `StepCutValueUnit`) của lệnh 0x0202** — mỗi phần tử ~ `cutType(i32) + optType(u8) + jumpTpye(u8) + stepId(i32) + value{len(i32)+type(i32)+radio(f64)+values[f64]}`.
Với test.flow: bước 2 có 1 điều kiện `{cutType=0x21005, optType=0x13, jumpTpye=0, values=[40.0]}`, bước 4 có 1 điều kiện `{cutType=0x21005, optType=0x14, jumpTpye=0, values=[38.0]}`.

### `DBCSignals` 8 dòng (FACT) — id 135173 là dòng nào
| ID | sn | message | signal_name | ver | canaddr | paramclassindex |
|---|---|---|---|---|---|---|
| 1 | 1 | 0x176 | C1-BMS_HVLinkVol_MEAS | 0 | 65537 | 0 |
| 2 | 2 | 0x176 | C1-BMS_HVPackVol_MEAS | 0 | 65537 | 0 |
| 3 | 3 | 0x177 | C1-BMS_HVBusVol_MEAS | 0 | 65537 | 0 |
| 4 | 4 | 0x177 | C1-BMS_HVFuseVol_MEAS | 0 | 65537 | 0 |
| **5** | 5 | **0x215** | **C1-BMS_SocActual_EST** | 0 | 65537 | 0 |
| 6 | 6 | 0x215 | C1-BMS_ERR_LEV | 0 | 65537 | 0 |
| 7 | 7 | 0x215 | C1-BMS_SOH | 0 | 65537 | 0 |
| 8 | 8 | 0x215 | C1-BMS_HV_Sts | 0 | 65537 | 0 |

**Khoá 135173 = 0x21005** (FACT, `WorkBuildEdit.cs:9646-9648`):
`(ver==0 ? 2 : 1)<<16` + `(canaddr & 0xF)<<12` + `DBCSignals.id`
= `2<<16` (ver=0) + `1<<12` (canaddr 65537=0x10001 → &0xF = 1) + **5** (ID 5) = **0x21005 = 135173**.
⇒ **id 135173 = `DBCSignals.ID 5` = `C1-BMS_SocActual_EST` (message 0x215)**. `_1` trong tên = kênh 1 (canaddr).
⇒ RB: `Cutoff{Type=Soc, Cmp=Ge, Value=40}` (nạp) / `Cmp=Le, Value=38` (xả); wire `cutType=0x21005` (không phải 0x215 — 0x215 là CAN message ID, 135173 là signal key nội bộ Haosen). **RB đang dùng 0x00040001 → SAI, phải dùng 135173 (SignalKey).**

## §2 — CHƯA LÀM
0x0201, `SocketConfig`, hồ sơ BMS, D01/D02/D03.

## Chưa biết / cần đo
| # | Câu hỏi | Cách làm |
|---|---|---|
| Q1 | `packAdv` 23996-24045 + `StepInfoProtetItem/RecordItem/AdvancedItem` | đọc tiếp `NetConnectHelper.cs` |
| Q2 | `version` lấy từ đâu (`VERSION` hay `SysVersion`) + `StepAdvInfoToStruct` body | đọc `SqliteDataServer.cs:50963-51150` |
| Q3 | `TripartiteEquipmentProCmd` mã lệnh/điều kiện | đọc `BTS.cs:199612-199830` |
| Q4 | `DBCSianalDataToStruct` cột nguồn | đọc `SqliteDataServer.cs:50840` |
| Q5 | `StepDataToStruct` + pack body | đọc `SqliteDataServer.cs` + `NetConnectHelper.cs:23620-23824` |
