# R11 — Phản hồi R08c + kết quả việc tiếp (DeepSeek)

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026. Trả lời `TASK-deepseek-R11-phan-hoi-R08c.md`.
> Quy ước R11 §4: mỗi FACT phải là dòng code ĐƯỢC GỌI trong đường chạy.

## 1. Nhận 3 điểm sửa (R08c sai — đã xác minh lại code)

### 1.1 FileStart 0x0309 = chạy-tiếp, KHÔNG phải start mới — NHẬN
Đúng. `StartAction` phát `startCmd.cmd = 769 (0x0301)` cho start mới (`BTS.cs:198983, 200271`); `FileStartAction` (`BTS.cs:187565`) phát 777 (0x0309) và đọc `HisStepDataReadFromFile` (`:188161`) = **chạy tiếp từ file lịch sử**. RB giữ 0x0301 cho start mới là đúng.
`bProID = pkgFrm.verson` (`BTS.cs:170868`); tủ này ver=8 → `FileStartCmd_Ver8`; đuôi 3874 B (`NetConnectHelper.cs:23083-23380`), không phải 727.

### 1.2 `StepValueUnit.type`: bước thường type=0 — NHẬN
Đúng. `StepValueToStruct` (`SqliteDataServer.cs:47244-47278`) **không set type/radio** → type=0, radio=0→1.0, f64. Chỉ nhánh `VALUEPARAM` mới type=1 (`:48784-48792`). File thật bước 2 `STEPPARAM1="52", VALUEPARAM="//"` → type=0.

### 1.3 SOC cutType = 135173 (0x21005), KHÔNG phải 71 — NHẬN
Đúng. `GetType(135173, 0)` trả nguyên `(2<<16)|0x1005 = 135173` (`SqliteDataServer.cs:47991-48035`). `optType = cmp | logic<<4` = **0x13** (`>=`+`或`) / **0x14** (`<=`+`或`) (`:48200`). value `{len=1,type=0,radio=1.0,40.0}` (`:48329-48340`).

---

## 2. Kết quả việc tiếp

### 2.1 `WorkTypeValueMapToProtocol` (câu 3) — FACT, đầy đủ
`CommonLib.cs:11115-11144`. **UI code → protocol stepName**:

| UI (WorkTypeValue) | protocol | nghĩa | | UI | protocol | nghĩa |
|---|---|---|---|---|---|---|
| 17 | **1** | CC sạc | | 33 | **5** | CC xả |
| 18 | 2 | CV sạc | | 34 | 6 | CV xả |
| 19 | 3 | CP sạc | | 35 | 7 | CP xả |
| 20 | 4 | CCCV sạc | | 36 | 8 | CCCV xả |
| 21 | 18 | CR sạc | | 37 | 9 | CR xả |
| 1 | 11 | Rest | | 2 | 12 | Cycle |
| 49 | 10 | Pulse | | 50 | 14 | Slope |
| 52 | 17 | DCIR | | 51 | 16 | Condition |
| 68 | 24 | CPVC | | 69 | 25 | CPVD |

⇒ **RB đang dùng CC+=1, CC−=5 là ĐÚNG.** (File thật: STEPNAME=17/33.)

### 2.2 `StepTimeValueToStruct("00:00:30.000")` (câu 5) — FACT
`SqliteDataServer.cs:47301-47335` gọi `WrokStepValueValidate.GetTimeValueString` (`CommonLib.cs:14785-14845`):
`result = ((0*60+0)*60+30)*1000 + 0.000 = 30000.0` (**mili-giây**), `{len=1, type=0, radio=1.0, values=[30000.0]}`.
⇒ Cutoff time gửi xuống tủ = **30000.0 (ms)**, f64, type=0.

### 2.3 Khoá `0x21005` (câu 2) — FACT một phần, còn 1 điểm INF
- **Công thức**: `item.cutType = GetType(result, tjType)` (`SqliteDataServer.cs:48167`), `result = int(array3[2]) = 135173`.
- `GetType` (`:47991-48035`): `num=(t>>16)&0xFF=2`, `num3=(tjType<<8)|2`, `t=(num3<<16)|(t&0xFFFF)`. Với `tjType=0` → **`(2<<16)|0x1005 = 0x21005`**.
- **Phân rã**: high16 = **0x0002** (byte `b` = mux/type, từ khoá đã lưu); low16 = **0x1005 = 0x1000 | 5**.
  - `5` = `DBCSignals.sn` của `BMS_SocActual_EST` (ID/sn=5, msg 0x215).
  - `0x1000` = cờ **multiplexer-master**: `snAndMult = sn | 0x1000` (`BTS.cs:36400`), slave `|0x2000` (`:36405`).
- **Code sinh khoá**: `BTS.cs:36385-36430` (`MapDBCFileUnit`: msgid/msgLen/sgnum + mỗi tín hiệu `snAndMult=sn|0x1000` + `Multiplexer` + `start_bit` + `sg_size`).
- **Lệnh nạp bảng tín hiệu**: **0x0118 (280) = `SetDBCSignalInf`** (`NetConnectHelper.cs:5181-5198`). Payload = **`cmd(s16) + guid[40] + lstTemp(byte[])`**; `lstTemp` = list `MapDBCFileUnit` (như trên).
- **Khoá có đổi không?**
  - Đổi DBC/tín hiệu (sn khác) → **CÓ đổi**.
  - Nạp lại 0x0118 với bảng khác (sn đánh lại) → **CÓ thể đổi**.
  - Đổi kênh → **KHÔNG** (kênh nằm ở chMap, không nằm trong khoá).
- ⚠ **INF**: — vì sao `BMS_SocActual_EST` (multiplexer=' ' trong test.flow) lại có bit 0x1000; và byte high `0x2` ứng với trường nào của `DBCSignals` (`paramclassindex`? `devAddr`? box?). → **ĐỐI CHIẾU RIG**: đọc lại bảng `DBCSignals` đã nạp thật (hoặc capture 0x0118) để chốt 0x2 + 0x1000.

### 2.4 CCCV slot (câu 4) — FACT cấu trúc, INF slot dòng/áp
`StepDataItemToStruct` (`SqliteDataServer.cs:48756-48905`):
- `paramTable = new StepValueUnit[4]` (`:48768`).
- `paramTable[0]` = `VALUEPARAM[0]` (`:48784-48792`, **type=1**, radio=RATIOPARAM1) nếu có; ngược lại `STEPPARAM1` (`:48821`, **type=0**).
- `paramTable[1]` = `VALUEPARAM[1]` (type=1) hoặc `STEPPARAM2` (type=0) (`:48823-48848`).
- `paramTable[2]`/`[3]` tương tự (`:48870+`).
- **Đơn vị** (`GetUnitType1`, `:46468-46491`): CC/CCD = **A**; CV/CCCV/CVD/CCVD/CPVC/CPVD = **V**; CP/CPD = **W**; CR/CRD = **mΩ** (÷1000 ở `:48799`).
- ⚠ **INF**: CCCV slot nào = dòng / slot nào = áp CV → cần **1 file flow có bước CCCV** (test.flow hiện không có bước CCCV). Theo cấu trúc: `paramTable[0]` = đại lượng chính (V theo GetUnitType1 cho CCVC), `paramTable[1]` = đại lượng phụ — nhưng phải xác nhận bằng file thật.

---

## 3. Trạng thái R09 / R10
- **R09 B1/B2** (chạy Haosen pn=BAT69011000AA, bắt gói CANET .5:4001): **chưa làm** — cần người tại trạm + E-STOP + no-pack; tôi không tự chạy (an toàn, như R08b §6.1).
- **R10** (review RB): **chưa làm trong lượt này** — cần đọc toàn bộ `cabinet-host\*.cs` (bản R10 nói commit `3d956cf`, 7 trang Console mới) và trả `R10-review.md`.

## 4. Đề nghị
- Xác nhận giúp: bảng `DBCSignals` **thật đã nạp** (cột `paramclassindex`/`devAddr`/`sn`) cho `BMS_SocActual_EST` — để chốt byte `0x2` + bit `0x1000` của khoá.
- Gửi 1 file `.flow` có bước **CCCV** — tôi chốt ngay slot dòng/áp.
- R09/R10 vẫn cần môi trường (trạm/rig). Tôi có thể làm **R10 review** ngay nếu anh muốn (chỉ đọc code RB).
