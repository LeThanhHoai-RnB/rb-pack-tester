# R21 — Byte-exact 3 lệnh + đối chiếu GO/NO-GO

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:dòng. Kích thước = payload SAU `cmd`.

## 0. SỬA LỚN R20 (phát hiện lượt này)
**0x0118 KHÔNG được gửi với `test.flow`.** R20 §1.5 ghi "gửi (DBCSignals 8)" là SAI.
`DBCSianalDataToStruct` (`SqliteDataServer.cs:50840-50853`) lấy phần tử từ **`STEP.DBCSignal`** (JSON), KHÔNG phải bảng `DBCSignals`.
`test.flow` 6 bước: **`DBCSIGNAL = ''` ở CẢ 6 bước** (đọc SQLite) ⇒ `list.Count = 0` ⇒ `if (list2 != null && list2.Count() > 0)` (`BTS.cs:199986`) false ⇒ **0x0118 KHÔNG gửi**.
Bảng `DBCSignals` 8 dòng là ĐỊNH NGHĨA tín hiệu (gửi ở đường gán DBC/kênh, không phải 0x0118).

**Chuỗi Start VF3 (test.flow) THẬT = `0x0211 → 0x0202 → 0x0301`** (0x0206, 0x0118 KHÔNG gửi).

## §1. Byte-exact

### 1.1 0x0211 `SendAdvStepInfoCmd`

**(a) Pack + struct (FACT)**
- `SendAdvStepInfoCmd : CommonCmd { AdvStepInfoStt stepInfo; }` — `NetConnectHelper.cs:9779-9781`.
- `AdvStepInfoStt` — `:9757-9777`: `stepGuid[40]`, `ProtetItemCount(u8)`, `StepInfoProtetItem[]`, `RecordItemCount(u8)`, `StepInfoRecordItem[]`, `advancedCount(u8)`, `StepInfoAdvancedItem[]`.
- `packAdv` — `:23962`: `cmd(2) + stepGuid(40) + [ProtetItems] + ...` (items theo `ProtetItemCount`/`RecordItemCount`/`advancedCount`).

**(b) Bảng offset (payload sau cmd)**
| Offset | Trường | Kiểu | Kích thước | Nguồn |
|---|---|---|---|---|
| 0 | `stepGuid` | byte[40] | 40 | `info.GUID` (CHANNEL) |
| 40 | `ProtetItemCount` | u8 | 1 | số protet item (từ `StepAdvInfoToStruct`) |
| 41 | `ProtetItems` | mảng | biến đổi | `{ProtetType i32 + (b u8 + [Opt u8 + ProtetValue f64]×b)}` (`:23973-23996`) |
| … | `RecordItemCount` | u8 | 1 | |
| … | `RecordItems` | mảng | biến đổi | |
| … | `advancedCount` | u8 | 1 | |
| … | `AdvancedItems` | mảng | biến đổi | |

**(c) Tổng**: `40 + 1 + Σprotet + 1 + Σrecord + 1 + Σadvanced`. Với test.flow (không có GLOBELPARAM protect?) — **CHƯA BIẾT số item** (cần đọc `StepAdvInfoToStruct` body).

**(d) Dump hex**: **CHƯA LÀM đầy đủ** — phụ thuộc (c) (Q1).

### 1.2 0x0118 `DBCSignalValueParamCmd` — **KHÔNG GỬI**
- `DBCSianalDataToStruct` (`:50840-50853`): `if (!string.IsNullOrEmpty(step.DBCSignal))` → deserialize JSON.
- `test.flow` `STEP.DBCSIGNAL = ''` (6/6) ⇒ **0 phần tử** ⇒ 0x0118 không gửi.
- (Bố cục nếu có: `guid[40] + count(i16) + N×{iStepId(i32)+iSignalIndex(i32)+iDataType(u8)+iDataValue(i32|f64)+iSendinterval(i32)+iSendNumber(i32)+iSendRange(u8)}` — giữ nguyên R20 §1.2.)

### 1.3 0x0202 `SendStepDataCmd`

**(a) Pack + struct (FACT)**
- `SendStepDataCmd : CommonCmd { guid[40]; StepCount(i32); startStepId(i32); StepLen(i32); List<StepUnit>; }` — `:9528-9544`.
- `StepUnit` — `:9491-9511`: `stepId(i32)`, `len(i32)`, `stepName(u8)`, `paramTable[3]`, `condionts(StepCutValue)`, `cycNumber(u32)`, `records(StepRecordValue)`, `stepAdvancedItems[]`, `stepAdvancedTempItem[]`.
- Pack thủ công `:23620-23824`: header `guid[40]+StepCount(i4)+startStepId(i4)+StepLen(i4)`; mỗi bước `stepId(i4)+bodyLen(i4)+body`.

**(b) Bảng offset (header + body)**
| Offset | Trường | Kiểu | Kích thước | Nguồn |
|---|---|---|---|---|
| 0 | `guid` | byte[40] | 40 | GUID phiên |
| 40 | `StepCount` | i32 | 4 | 6 (test.flow) |
| 44 | `startStepId` | i32 | 4 | 1 |
| 48 | `StepLen` | i32 | 4 | 6 |
| 52 | bước 1..6 | | `8 + bodyLen` | `StepUnit` |

**Body một bước** (`StepDataItemToStruct`, `:48756-48960`):
| Offset (trong body) | Trường | Kiểu | Kích thước | Nguồn (test.flow) |
|---|---|---|---|---|
| 0 | `stepName` | u8 | 1 | `WorkTypeValueMapToProtocol[STEPNAME]`: 1→11, 17→1, 33→5, 255→255 |
| 1 | `paramTable[0]` | len(i4)+type(i4)+radio(f64)+values(f64) | 24 nếu có value, 16 nếu rỗng | bước 17/33: `STEPPARAM1=52` → {len=1, type=0, radio=1.0, 52.0} |
| 25/17 | `paramTable[1]` | | 16 (rỗng) | `STEPPARAM2=' '` |
| 41/33 | `paramTable[2]` | | 16 (rỗng) | `STEPPARAM3=' '` |
| 57/49 | `paramTable[3]` | | 16 (rỗng) | `STEPPARAM4=' '` |
| 73/65 | `conds.count` | u8 | 1 | 1 (bước 2/4) / 0 |
| 74/66 | `cond` | cutType(i4)+optType(u8)+jumpTpye(u8)+stepId(i4)+len(i4)+type(i4)+radio(f64)+value(f64) | 34 | bước 2: {0x21005, 0x13, 0, 0, 1, 0, 1.0, 40.0}; bước 4: {0x21005, 0x14, 0, 0, 1, 0, 1.0, 38.0} |
| 108/100 | `cycNumber` | u32 | 4 | 0 |
| 112/104 | `records.number` | u8 | 1 | 0 |
| 113/105 | `advCount` | i32 | 4 | 0 |

**(c) Tổng body**
- Bước 1/3/5 (Standby, không param, không cutoff): `1 + 16×4 + 1 + 0 + 4 + 1 + 4 = 75` B.
- Bước 2/4 (CC/CCD 52A + 1 cutoff): `1 + 24 + 16×3 + 1 + 34 + 4 + 1 + 4 = 117` B.
- Bước 6 (End): `1 + 16×4 + 1 + 4 + 1 + 4 = 75` B.
- Tổng payload 0x0202 = `40+4+4+4` + Σ(`8+body`) = 52 + (8+75)+(8+117)+(8+75)+(8+117)+(8+75)+(8+75) = 52 + 83+125+83+125+83+83 = **634 B**.

**(d) Dump hex bước 2 (CC 52A + SOC≥40)** — dựng theo layout trên (GUID để `00…`):
```
# body bước 2 (117 B)
01                                    # stepName = 1 (CC+)
01 00 00 00  00 00 00 00  00 00 00 00 00 00 F0 3F  00 00 00 00 00 00 4A 40   # param[0] len=1,type=0,radio=1.0,52.0
00 00 00 00  00 00 00 00  00 00 00 00 00 00 F0 3F                              # param[1] rỗng
00 00 00 00  00 00 00 00  00 00 00 00 00 00 F0 3F                              # param[2] rỗng
00 00 00 00  00 00 00 00  00 00 00 00 00 00 F0 3F                              # param[3] rỗng
01                                                                             # conds.count = 1
05 10 02 00  13 00  00 00 00 00  01 00 00 00  00 00 00 00  00 00 00 00 00 00 F0 3F  00 00 00 00 00 00 44 40  # cond: cutType=0x21005, opt=0x13, jump=0, stepId=0, len=1, type=0, radio=1.0, val=40.0
00 00 00 00                                                                   # cycNumber
00                                                                             # records.number
00 00 00 00                                                                   # advCount
```
`StepUnit` = `02 00 00 00` (stepId=2) + `75 00 00 00` (bodyLen=117=0x75) + body.

- Bước 1/3/5 (Standby): body 75 B = `0B` (stepName=11) + 4×param rỗng (16×4) + `00` (conds) + `00000000` + `00` + `00000000`.
- Bước 6 (End): body 75 B = `FF` (stepName=255) + 4×param rỗng + `00` + `00000000` + `00` + `00000000`.
- Bước 4 (CCD): giống bước 2 nhưng stepName=`05`, cutoff `{optType=0x14, val=38.0}`.

## §2. Đối chiếu GO/NO-GO

### 2.1 Nguồn tham chiếu khung thật
- **Không có capture TCP 10020** (0x0211/0x0118/0x0202/0x0301) trong: `D:\SystemPlatform\CanDebug\` (chỉ CAN Tx/Rx), collection GUID (chỉ CAN Rx), `.asc` (CAN). **"Không có"** — nguồn thay thế: bắt gói TCP 10020 lúc chạy Haosen (việc vận hành).
- Có thể đối chiếu **gián tiếp**: `EolTestInfoLog.Messages` ghi chuỗi `Transmit()`/`Receive bytes(...)` (ví dụ "Bit 0 is close") — đó là phản hồi của lệnh DO, không phải payload 0x0211/0x0202.

### 2.2 Bảng so khớp
**CHƯA LÀM** — không có payload Haosen thật để so; chỉ có dump dựng từ code (mục §1.(d)).

### 2.3 `SocketConfig`
**CHƯA LÀM** — chưa tìm nơi deserialize `BAT.Framework.Config.SystemPara.SocketConfig` + chưa đọc file cấu hình HSBT trên máy.

## §3. Nợ cũ — **CHƯA LÀM**
0x0201, 6 điều kiện StartProcess, hồ sơ BMS, D01/D02/D03.

## Chưa biết / cần đo
| # | Câu hỏi | Cách làm |
|---|---|---|
| Q1 | 0x0211 số ProtetItem/RecordItem/AdvancedItem + `StepAdvInfoToStruct` mapping | đọc `SqliteDataServer.cs:50963-51150` + `packAdv:23996-24045` |
| Q2 | `version` nguồn (bảng VERSION vs SysVersion) | đọc `GetChannelInfo`/`VERSION` |
| Q3 | `TripartiteEquipmentProCmd` mã lệnh/điều kiện | đọc `BTS.cs:199612-199830` |
| Q4 | Xác nhận byte thật 0x0202 khi chạy Haosen | capture TCP 10020 |
