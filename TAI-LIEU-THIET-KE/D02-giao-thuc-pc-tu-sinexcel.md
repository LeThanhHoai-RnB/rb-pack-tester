# D02 — Giao thức PC ↔ tủ Sinexcel (192.168.1.20:10001)

> NỘI BỘ Red-Blue. R15. Lập 03/12/2026. Nhãn FACT/INF/CHƯA BIẾT như D01.
> Nguồn chính: `decompiled\haosen\NetConnectHelper.cs` (khung + đóng gói), `SqliteDataServer.cs` (dựng payload từ flow), R03/R08c/agent-12 (đã kiểm), `_sp-decompiled\Communication.decompiled.cs` (đọc 0x30xx).

## 1. Phạm vi
Trả lời: khung TCP giữa PC và tủ, checksum, đánh số, timeout/retry; **bảng mã lệnh đầy đủ** (payload từng trường), phản hồi, mã lỗi, ví dụ byte; lệnh nào RB đã làm/sai/chưa làm.
Không trả lời: trình tự Start/Stop (D03), mô hình bước (D04), dữ liệu realtime (D05).

## 2. Tóm tắt cho người thiết kế
- Khung **TX** (PC→tủ): `[0xEF ×8][len u16 LE = body+6][ver][flag=sn][number][index][body][0xEE ×2]`.
- Khung **RX** (tủ→PC): `[ver][flag][number][index][body][0xEE ×2]` (không có EF header/len) — tách bằng `TakeOffPackgeFrameEx`.
- `body` bắt đầu bằng `cmd u16 LE` (kiểu `short`), phần còn lại là struct `Pack=1` (không padding) hoặc payload viết tay.
- Chunk tối đa **1400 B**, trần bộ đệm **357000 B**; `number` = số chunk, `index` = 1-based.
- `flag` = `sn` (id tương quan request/reply). Timeout mặc định ~1000 ms mỗi lệnh.
- Có **hai nhóm** lệnh: 0x01xx/0x02xx/0x03xx/0x04xx/0x05xx (điều khiển/quy trình) và 0x30xx (đọc cấu hình/thiết bị, dùng ở giao diện cấu hình).

## 3. Nội dung

### 3.1 Khung (FACT)
| Thành phần | Offset | Kích thước | Giá trị / ý nghĩa | Bằng chứng |
|---|---|---|---|---|
| Header | 0 | 8 | `EF EF EF EF EF EF EF EF` | FACT `NetConnectHelper.cs:20414` (`MadeInPackgeFrame`) |
| len | 8 | 2 (u16 LE) | `body.Length + 6` | FACT `:20439` |
| ver | 10 | 1 | phiên bản (0 khi PC gửi; tủ trả ver=8) | FACT `:20441`; R11 (ver=8) |
| flag | 11 | 1 | `sn` — id tương quan | FACT `:20442` |
| number | 12 | 1 | tổng số chunk = `ceil(len/1400)` | FACT `:20430,20443` |
| index | 13 | 1 | 1..number | FACT `:20444` |
| body | 14 | n | `cmd u16 LE` + payload | FACT `:20445` |
| trailer | 14+n | 2 | `EE EE` | FACT `:20446` |

RX (FACT `:20497-20508`): `[ver][flag][number][index][body][EE EE]` — bỏ 10 byte đầu (EF+len) khi tủ trả; tức tủ trả **cùng** `body` nhưng **không** có header/len.

### 3.2 Bảng lệnh GHI (PC → tủ)
| cmd | Tên | Payload (sau cmd) | Kích thước | Bằng chứng | RB |
|---|---|---|---|---|---|
| **0x0201** | SetStepInfo | `guid[40] + ProtectSwitch(i64) + 15×f64 + RecordSwitch(i32) + Record[3](f64) + AuxRecordSwitch(i32) + AuxRecord[3](f64) + platformInfo[4](f64) + NetCapProtect×2 + CapDelta×2` | **320** (+2 cmd = 322) | FACT agent-12 (NetConnectHelper:9279-9338, 23932-23938) | ⚠ RB gửi **384** — cần xác nhận tủ nhận 320 hay 384 |
| **0x0202** | AddStep (recipe) | `guid[40] + StepCount(i32) + startStepId(i32) + StepLen(i32) + [stepId(i32)+bodyLen(i32)+body]×N`; body = `stepName(1) + 4×StepValueUnit + conds.count(1) + conds + cycNumber(u32) + records(1) + advCount(i32)` | 54 + Σ | FACT R03/agent-12 (23826-23862) | ⚠ RB dùng `new[4]` (đúng), nhưng StepValueUnit.type/radio cần đúng (RB đã sửa type=0) |
| **0x0203** | Workstion | (chưa đọc kỹ) | ? | CHƯA BIẾT | ❌ |
| **0x0211** | AdvStepInfo | `guid[40] + protet/record/adv blocks` | ? | FACT agent-10/12 (23962-24045) | ❌ |
| **0x0106** | MapDBCToCh | `channelNumber(i32) + can.number(u8) + can[64]` | 69 | FACT R03 | ✅ RB `BindCanToChannel` |
| **0x0109** | MapValueParam (265) | (chưa đọc) | ? | CHƯA BIẾT | ❌ |
| **0x010A** | MapConstParam (266) | (chưa đọc) | ? | CHƯA BIẾT | ❌ |
| **0x0118** | SetDBCSignalInf (280) | `guid[40] + lstTemp(MapDBCFileStruct)` | ? | FACT `NetConnectHelper.cs:5184-5198` + `BTS.cs:36385-36467` (field) — **packer byte CHƯA BIẾT** | ❌ |
| **0x0301** | StartStep (start mới) | `StartCmdData(86){guid[40],stepId(i32),hisPath[40],chNum(i16)} + chMap(i16×N)` | 86+2N | FACT agent-12 (21368-21378) | ✅ RB (sau sửa 86) |
| **0x0302** | Stop | `chNumber(i16) + chMap(i16×N)` | 4+2N | FACT agent-12 (24049-24058) | ✅ RB `FileStop` |
| **0x0303** | Pause | `chNumber + chMap` | 4+2N | FACT agent-12 (24073) | ⚠ RB `ChannelOp` (ch+arg) |
| **0x0304** | Continue | `chNumber + chMap` | 4+2N | FACT (19801) | ⚠ |
| **0x0305** | Jump | `gotoInfo{guid[40],stepId(i32)} + chNumber + chMap` | 46+2N | FACT (20018) | ⚠ |
| **0x0306** | ResetStep | `StepGuid[40]+stepId(i32)+action(u8)+hisPath[40]+chNumber+chMap` | 89+2N | FACT (18580) | ⚠ |
| **0x0309** | FileStart (chạy tiếp từ file) | `StartCmdData(86) + chMap + filePara` | 86+2N+692/3874 (theo ver) | FACT R11 (bProID=8 → Ver8, đuôi 3874) | ✅ đúng là **không** dùng cho start mới |
| **0x0310** | ClearFault | `chNumber + chMap` | 4+2N | FACT (19777) | ❌ |
| **0x0401** | SetBarcode | `channelNumber(i16) + N×{chId(i16) + barcode[128]}` | 4+130N | FACT agent-12 (19760-19772) | ✅ RB (132) |
| **0x050B** | Drycontact | `chNumber(i16) + chMap(i16×N) + DrycontactID(i16) + Action(i32)` | 10+2N | FACT R11/agent-12 (17198) | ✅ RB đã sửa |

### 3.3 Bảng lệnh ĐỌC (0x30xx — dùng ở giao diện cấu hình)
| cmd | Tên | Request | Response record | Bằng chứng |
|---|---|---|---|---|
| 0x3010 | SummaryInfo | cmd | channel→module map 2 bank + u32 + module list (≤2104 B) | FACT R08c/agent-11 |
| 0x3011 | DcModuleInfo | cmd + `count(i16) + index[]` | **224 B**/record | FACT (R08c) |
| 0x3012 | DcChannelInfo | như trên | **144 B**/record (ch,status,workState,f64[17]) | FACT |
| 0x3013 | AcModuleInfo | như trên | **230 B** (analog[27]+alarm@222) | FACT |
| 0x3014 | DcChannelPara | như trên | **1202 B** (2+150·8) | FACT |
| 0x3015 | DcModulePara | như trên | **402 B** (2+50·8) | FACT |
| 0x3016 | AcSystemPara | cmd | `double[count]` | FACT |
| 0x3017 | AcModulePara | ? | **CHƯA BIẾT** | CHƯA BIẾT |
| 0x3018 | ChannelCfg | cmd | `{i32 type, i16 number, SubChCfg[]}` | FACT |
| 0x3019 | DeviceCfg | cmd | **89 B** | FACT (RB đã sửa tên) |
| 0x3020 | VersionInfo | cmd | **700 B** = 14×char[50] | FACT |

### 3.4 Giá trị trả về / mã lỗi
- Mọi lệnh ghi trả `ControlCmdReturnPackage`: `cmd(i16) + retValue(i32)` (+ optional `count(u8) + {chId(i16), errcode(i16)}`) — FACT agent-12 (19825-19842).
- `retValue` = 0 thành công; 901 = timeout (RB dùng) — FACT R03.

### 3.5 Ví dụ byte
- **SetBarcode** kênh 1, "ABC" → `04 01 | 01 00 | 01 00 | 41 42 43 00…(128)` (132 B payload).
- **Drycontact** kênh 1, id 7, on → `0B 05 | 01 00 | 01 00 | 07 00 | 01 00 00 00` (10 B payload).
- **Stop** kênh 1,2 → `02 03 | 02 00 | 01 00 02 00` (8 B payload).

## 4. Khác biệt với RB hiện tại
| # | RB | Đúng | Bằng chứng |
|---|---|---|---|
| 1 | `SxWrite.SetStepInfo` 384 B | Haosen client gửi 320 B | `SxWrite.cs:109`; agent-12 |
| 2 | `ChannelOp` = `ch(i16)+arg(i16)` | 0x0303/0304/030D/0310 = `chNumber+chMap`, không arg | `SxWrite.cs:88-94` |
| 3 | `FileStart` 86+2N (đã sửa) | ✅ | `SxWrite.cs:56-65` |
| 4 | 0x0211/0109/010A/0118/0203/0310 chưa có | cần bổ sung | `SxWrite.cs` |

## 5. Gợi ý cho thiết kế R&B
- **Nên giữ**: khung + chunking y hệt (đã kiểm với log thật), checksum không có ở lớp TCP (chỉ có CRC trong khung CAN).
- **Nên tránh**: gửi 384 B StepInfo nếu tủ chỉ nhận 320 — cần đo.
- **Nên bỏ**: các lệnh 0x30xx nếu R&B không có màn hình cấu hình thiết bị.
- **Nên thêm**: mã lỗi `retValue` → bảng tra (hiện chỉ có 901).

## 6. Chưa biết / cần đo trên rig
| # | Câu hỏi | Phép đo |
|---|---|---|
| Q1 | StepInfo tủ nhận 320 hay 384 B? | Gửi 320 rồi 384, xem tủ trả OK hay lỗi |
| Q2 | 0x0203/0211/0109/010A payload chính xác? | Capture TCP 10001 khi HSBT chạy |
| Q3 | Packer byte 0x0118? | Decompile `MapDBCFileStruct` packer / capture |
| Q4 | Bảng mã lỗi đầy đủ (`retValue`)? | Đọc hằng số `ErrCode` trong decompile |
| Q5 | Timeout/retry thực tế? | Đo thời gian phản hồi trong log |
