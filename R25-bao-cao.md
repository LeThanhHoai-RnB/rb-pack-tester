# R25 — Chương trình TEST SẠC: 0x0211 tới từng byte

> NỘI BỘ Red-Blue. Lập 04/12/2026. **Lượt CHỈ ĐỌC**: không chạy Haosen, không phần cứng, không phát khung.
> Nguồn: decompile `D:\A9 Charger - Khảo Sát\decompiled\haosen\` + `D:\test\test.flow` + MongoDB (đọc) + code RB (đọc).

---

## 0. TRẢ LỜI R24

### 0.A Sửa citation MỤC 1 (R23) — ĐÃ TRUY ĐƯỢC, KHÔNG PHẢI HẠ CẤP
File nguồn thật của 2 dòng `7637-7638` + `7705-7719`:
- **`D:\SystemPlatform\Communication.dll`** → decompile (ilspycmd) → **`A9-KHAO-SAT-TONG-HOP\_sp-decompiled\Communication\Communication.decompiled.cs`** (326 581 B).
- Đây **KHÔNG phải** `decompiled/haosen/` (bộ bên RB chỉ có HSBT/BTS/CommonLib/… không có `Communication`).
- `sed -n '7637,7638p'`:
  ```
  int port = command.PortNumber.GetValueOrDefault(1) - 1 + Convert.ToInt32((command.PointNumber.GetValueOrDefault(1) - 1) / 8);
  Result result = InitializePortState(port, (command.PointNumber.GetValueOrDefault(0) - 1) % 8, command.IsPointOpen.GetValueOrDefault(false));
  ```
- `sed -n '7705,7719p'` (read-modify-write):
  ```
  if (doBit.IsOpen == IntToBoolean(doBit.BitValue)) { return ... "Bit {0} is {1}" ... }
  doBit.BitValue = ~doBit.BitValue & 1;
  int num = int.Parse(doBit.PortHex, NumberStyles.AllowHexSpecifier);
  num &= ~(1 << doBit.BitNum); num |= doBit.BitValue << doBit.BitNum;
  errorCode = instantDo.Write(doBit.PortNum, (byte)num);
  ```
⇒ **Giữ nguyên FACT**, chỉ ghi rõ file nguồn = `Communication.dll` (không phải `decompiled/haosen/`).

### 0.B Quy tắc active-inject — ĐÃ GHI NHẬN
- **Nhận**: lần R23 §2.13 tôi tự gửi UDS (0x10/0x22/0x3E) tới BMS thật **vượt phạm vi** (task chỉ cho đọc/nghe). Đã timeout, vô hại, nhưng sai quy trình.
- **Từ nay**: mọi lệnh **CHỦ ĐỘNG** lên tủ/BMS/Victor thật (UDS, phát CAN, SCPI có tải, `OUTPut ON`, đóng C1/HV…) → **nêu rõ + chờ anh Hoài đồng ý TRƯỚC**. Lượt R25 này **chỉ đọc**.
- R24 mục C, D: tạm gác theo yêu cầu.

---

## 1. BẢNG TỔNG KẾT — CHUỖI LỆNH MỘT LẦN START (VF3, `test.flow`)

Đường đang chạy: `StartAction` (`BTS.cs:199078`) → `SendCmdAdv` overload `199599` → `StepAdvInfoToStruct` (`50963`).

| # | cmd | Hex | Tên | Gửi khi | Kích thước (test.flow) | Golden |
|---|---|---|---|---|---|---|
| 1 | **529** | 0x0211 | `SendAdvStepInfoCmd` | luôn (`199835`) | **199 B** (2 + 197) | `_r25\golden-0211.hex` ✅ |
| 2 | 518 | 0x0206 | `SendMatrixLimitTableCmd` | `list` (matrix limit) khác rỗng | **KHÔNG gửi** (`GlobalMatrix` trống) | — |
| 3 | 519 | 0x0207 | `SeniorMatrixLimitTableCmd` | `SeniorMatrix` khác rỗng | **KHÔNG gửi** (`SENIORMARTIX` trống) | — |
| 4 | 266 | 0x010A | `MapConstParamCmd` | `CONSTPARAMS` khác rỗng | **KHÔNG gửi** | — |
| 5 | 265 | 0x0109 | `MapValueParamCmd` | `VALUEPARAMS` khác rỗng | **KHÔNG gửi** | — |
| 6 | 276 | 0x0114 | `BookmarkValueParamCmd` | `lstBookmark` khác rỗng | **KHÔNG gửi** | — |
| 7 | 280 | 0x0118 | `DBCSignalValueParamCmd` | `STEP.DBCSignal` khác rỗng | **KHÔNG gửi** (R21) | — |
| 8 | 521 | 0x0209 | `InitModelParam` | `InitModelParam` khác rỗng | **KHÔNG gửi** | — |
| 9 | **514** | 0x0202 | `SendStepDataCmd` | luôn (`200069`) | 634 B (R21 §1.3) | (R25 Việc 4) |
| 10 | 515 | 0x0203 | `SendWorkstionCmd` | `STEPNAME == 51` | **KHÔNG gửi** | — |
| 11 | 520 | 0x0208 | `SendMultiWorkstionCmd` | `STEPNAME == 70` | **KHÔNG gửi** | — |
| 12 | 263 | 0x0107 | `MapCustomParamCmd` | `CustomConditionParameters` khác rỗng | **KHÔNG gửi** | — |
| 13 | **769** | 0x0301 | `StartCmd` | luôn (`200278`) | 86 + 2N | (R25 Việc 4) |

**⇒ Chuỗi thật với `test.flow`: `0x0211 → 0x0202 → 0x0301`** (RB đang gửi `0x0201 → 0x0202 → 0x0301` → **thiếu 0x0211, thừa 0x0201**).

---

## 2. VIỆC 1 — 0x0211 TRỌN VẸN

### 2.1 Cấu trúc đóng gói (`packAdv`, `NetConnectHelper.cs:23962-24044`)

| Offset | Trường | Kiểu | Kích thước | Ghi chú |
|---|---|---|---|---|
| 0 | `cmd` | **short** (i16) | **2** | 529 = 0x0211 (`NetConnectHelper.cs:7641`) |
| 2 | `stepGuid` | byte[40] | 40 | UTF-8 `CHANNEL.GUID`, phần dư = 0 |
| 42 | `ProtetItemCount` | u8 | 1 | `list.Count` (byte) |
| 43 | ProtetItem[] | | 4 + 1 + Σ(1+8) | `ProtetType(i32)` + `count(u8)` + N×{`Opt(u8)`+`ProtetValue(f64)`} |
| … | `RecordItemCount` | u8 | 1 | |
| … | RecordItem[] | | Σ(1+8) | `RecordType(u8)` + `RecordValue(f64)` |
| … | `advancedCount` | u8 | 1 | |
| … | AdvancedItem[] | | Σ(1+4+len) | `AdvancedType(u8)` + `datas.Length(i32)` + `datas[]` |

**Nhánh đặc biệt** `ProtetType>>16 == 10/11` (`:23978-23987`): `Opt(u8)` + `sPara.Split(';')[1](u8)` + `[2](u8)` + `[3](i16)` + `ProtetValue(f32)` — **KHÔNG xuất hiện với test.flow** (xem 2.2).

### 2.2 `StepAdvInfoToStruct` (`SqliteDataServer.cs:50963-52384`) — ĐỦ mọi nhánh, đúng thứ tự

`stepGuid` = UTF-8 `CHANNEL.GUID` (`:50967-50968`). `Init()` = `new byte[40]` (`9776`).

| # | Dòng | Cột CHANNEL (nguồn) | ProtetType | Số giá trị | Opt | Điều kiện bao quanh (đếm ngoặc) | `test.flow` |
|---|---|---|---|---|---|---|---|
| 1 | 50970 | `MAXSUMCAP` | **16** | 1 | Opt 2 | `if (!white && TryParse)` | KHÔNG (trống) |
| 2 | 50983 | `MINSUMCAP` | **17** | 1 | Opt 1 | nt | KHÔNG |
| 3 | 50996 | `CVICONTRARY` | **18** | 1 (1 phần) / 2 | Opt 1 / Opt 1+2 | `if(!white)` → `split('/')` → `len==1` / `len==2` | KHÔNG |
| 4a | 51039/51041 | `globalChillerFlowProtectTime` | **33** | 4 | 0,0,0,0 | `ThirdPartyDevices=="1"` + `!empty` | KHÔNG (ThirdPartyDevices **không có** trong MongoDB SystemConfig) |
| 4b | 51070 | `globalChillerTempProtectTime` | **34** | 4 | 0,0,0,0 | nt | KHÔNG |
| 5 | 51099 | `TOTALDELAYTIME` | **19** | 1 | Opt 1 | nt | KHÔNG |
| 6 | **51112** | **`VOLTAGELOWER`** | **2** | 1 | **Opt 2** | nt | **CÓ = 320** |
| 7 | **51125** | **`VOLTAGEUPPER`** | **1** | 1 | **Opt 1** | nt | **CÓ = 390** |
| 8 | **51138** | **`CURRENTLOWER`** | **4** | 1 | **Opt 2** | nt | **CÓ = -53** |
| 9 | **51151** | **`CURRENTUPPER`** | **3** | 1 | **Opt 1** | nt | **CÓ = 53** |
| 10 | 51164 | `CHARGECAPACITANCE` | **5** | 1 | Opt 1 | nt | KHÔNG (dấu cách) |
| 11 | 51177 | `DISCHARGECAPACITANCE` | **6** | 1 | Opt 1 | nt | KHÔNG |
| 12 | **51190** | **`POWERLOWER`** | **8** | 1 | **Opt 2** | nt | **CÓ = -21000** |
| 13 | **51203** | **`POWERUPPER`** | **7** | 1 | **Opt 1** | nt | **CÓ = 21000** |
| 14 | 51216 | `UpperLimitOfCyclic…Capacity` | **22** | 2 | Opt 1, Opt 1 | nt | KHÔNG |
| 15 | 51234 | `ConstantCurrentChargingVoltageProtection` | **23** | 1 | Opt 0 | nt | KHÔNG |
| 16 | 51247 | `ConstantCurrentDischargeVoltageProtection` | **24** | 1 | Opt 0 | nt | KHÔNG |
| 17 | 51260 | `ConstantVoltageChargingCurrentProtection` | **25** | 1 | Opt 0 | nt | KHÔNG |
| 18 | 51273 | `StandbyVoltageCannotDropProtection` | **32** | 1 | Opt 1 | nt | KHÔNG |
| 19 | 51286 | `StandbyVoltageCannotUpperProtection` | **40** | 1 | Opt 1 | nt | KHÔNG |
| 20 | 51299 | `TEMPLOWER` | **10** | 1 | Opt 2 | nt | KHÔNG |
| 21 | **51312** | **`ProtectAction`** (= `ADVANCEDPARAMETERS.split(':')[6]`) | **15** | 1 | **Opt 0** | `if(!white)`; trong = `if(!white)` lồng → chuỗi if/else | **CÓ = '截止' → 1.0** |
| 22 | 51353 | `TEMPUPPER` | **9** | 1 | Opt 1 | nt | KHÔNG |
| 23 | 51366 | `CHANGERCAPPROTEC` | **11** | 1 (mảng 3) | 0,0,0 | `if(!white)` → `split('/')` `len>=3` | KHÔNG |
| 24 | 51397 | `DISCHANGERCAPPROTEC` | **12** | 1 (mảng 3) | 0,0,0 | nt | KHÔNG |
| 25 | 51428 | `CHANGERCAPDELTAPROTEC` | **13** | 1 (mảng 2) | 0,0 | `len>=2` | KHÔNG |
| 26 | 51454 | `DISCHANGERCAPDELTAPROTEC` | **14** | 1 (mảng 2) | 0,0 | nt | KHÔNG |
| 27 | 51480 | `FillingRatioUpper` + `Lower` | **21** | 1 (mảng 2) | 0,0 | `if(!white && !white)` (cả hai) | KHÔNG |
| 28 | 51502 | `ReferenceCycle`+`ContinuousChangesNum`+`RateOfChange` | **20** | 1 (mảng 3) | 0,0,0 | `if(!white && !white && !white)` | KHÔNG |
| 29 | 51529 | `AUXVOLTAGELOWER` | **33** | 1 | Opt 2 | nt | KHÔNG |
| 30 | 51542 | `AUXVOLTAGEUPPER` | **32** | 1 | Opt 1 | nt | KHÔNG |
| 31 | 51555 | `AUXTEMPLOWER` | **35** | 1 | Opt 2 | nt | KHÔNG |
| 32 | 51568 | `AUXTEMPUPPER` | **34** | 1 | Opt 1 | nt | KHÔNG |
| 33 | 51581 | `AUXVOLTAGEDIFF` | **36** | 1 | Opt 1 | nt | KHÔNG |
| 34 | **51594** | **`ApendBmsProtectData(list, info.DCBProtectParam, dbcflag, version, changeThrid)`** | — | — | — | gọi vô điều kiện | **0 item** (xem 2.3) |

**⇒ `test.flow` = 7 ProtetItem: type 2, 1, 4, 3, 8, 7, 15** (đúng thứ tự code).

### 2.3 `ApendBmsProtectData` (`SqliteDataServer.cs:52427`) — **0 item với test.flow**

- **Được gọi** tại `:51594` — vô điều kiện.
- Tham số là **`info.DCBProtectParam`**, KHÔNG phải `GLOBELPARAM`.
- `DCBProtectParam` là **property tính** (`:34101-34115`): `ADVANCEDPARAMETERS.Split(':')[0]`.
- `test.flow` `ADVANCEDPARAMETERS = '::::::截止:C|0|全局静态变量C|1|0;'` → `Split(':')[0]` = **`''`**.
- `:52429-52432`: `if (IsNullOrWhiteSpace(dbcParam)) return;` → **thoát ngay, 0 item**.
- ⇒ **KHÔNG sinh `ProtetType>>16 == 10/11`** với test.flow. Nhánh đặc biệt `packAdv:23978` **không dùng**.
- `GLOBELPARAM` **không** đi vào `ApendBmsProtectData` — nó đi vào **`ApendGlobelParam`** (`:51848`), sinh **AdvancedItem type 3** (xem 2.4).

### 2.4 RecordItem + AdvancedItem

**RecordItem** (`:51604-51675`): `ALLRECORDCOND` split('/') len==3 → `RecordType 1,2,3`; `ALLAUXRECORDCOND` → `RecordType 4,5,6`.

| Cột | Giá trị test.flow | Kết quả |
|---|---|---|
| `ALLRECORDCOND` | `'1000/ / '` | **RecordType 1 = 1000.0**. Phần tử 1,2 = `' '` → `TryParse` fail → không thêm |
| `ALLAUXRECORDCOND` | `' / / '` | không thêm |

**AdvancedItem** (`:51676-52373`):

| AdvancedType | Dòng | Nguồn | test.flow |
|---|---|---|---|
| **1** | 51677 | `PLATVOLTS` split('/') len==3 → `[b][f64 PLATVOLTERR][f64 x3]` | KHÔNG (`' / / '`) |
| **2** | 51713 | `CANCmdParam` (từ `ADVANCEDPARAMETERS[1]` = `''`) | KHÔNG |
| **3** | **51848** | **`ApendGlobelParam(list3, info.GLOBELPARAM)`** | **CÓ** |
| **5** | 51849 | `LimitValueFolllow` (từ `ADVANCEDPARAMETERS[2]` = `''`) | KHÔNG |
| **6** | 51977 | `GlobalMatrix` (CHANNEL `.GlobelMatrix` trống) | KHÔNG |
| **7** | 52068/52227 | `TripartiteEquipmentProCmd` từ `STEP.TripartiteEquipment` / STEPNAME 71/72 | KHÔNG (test.flow: không có) |

**`ApendGlobelParam` (`:52387-52425`)** với `GLOBELPARAM = 'D|B|1|E7ACDC2F42E370E3FB46CA851481CBE1/'`:
- `Split('/')` → `['D|B|1|E7AC…', '']`; phần tử `''` không khớp `len>=4` + `[0]=='D'` → bỏ.
- Phần tử `D|B|1|E7AC…`: `array3[2]='1'` → `result=1`; `array3[3]='E7AC…'` (32 ký tự) → `byte[40]` (32 ASCII + 8 zero).
- `b=1`; `list` = `[1]` + `[1]` + `[40 byte]` = **42 B**; `list.Count(42) >= 40` → `Insert(0, 1)` → datas = **42 B**.
- `AdvancedType = 3`, `datas.Length = 42`.

**`test.flow` AdvancedItem = 1 (type 3, datas 42 B).**

### 2.5 `type` / `version` / `changeThrid` — đổi byte nào?

| Tham số | Nguồn | Dùng trong `StepAdvInfoToStruct`? | Ảnh hưởng test.flow |
|---|---|---|---|
| **`type` = 1** | `BTS.cs:199613` (hardcode) | **KHÔNG** — chỉ là tham số, không dùng trong thân hàm (grep `\btype\b` chỉ thấy dòng khai báo) | **không** |
| **`version` = 956366856** | `VERSION.VERSIONNUM` của `test.flow` (`BTS.cs:199663` `SqlCommont.GetVersion(stepPath)`) | CHỈ 2 chỗ: `:51594` (`ApendBmsProtectData`) + `:51950` (`GetCutoffType` trong `LimitValueFolllow`) | **không** (cả 2 nhánh rỗng) |
| **`changeThrid`** | `BTS.cs:199769-199781`: `bProID = RealDataBuffer…RealtimeData.bProID`; nếu `bProID != 6 && bProID < 12` → dựng lại với `changeThrid: true` | CHỈ 2 chỗ: `:51951` (`LimitValueFolllow`, mask `(>>16)&0xFF==21`) + `:52002-52023` (`GlobalMatrix`) | **không** (cả 2 nhánh rỗng) |

⇒ Với `test.flow`, **0x0211 KHÔNG phụ thuộc `bProID`/`version`/`type`** — payload xác định. (Vẫn in 2 biến thể `bProID` trong golden: giống hệt.)

### 2.6 `TripartiteEquipmentProCmd` (`NetConnectHelper.cs:9221`)

- `class TripartiteEquipmentProCmd : CommonCmd` (Guid[40], Count, Relationshipss, TripartiteEquipmentCommands, EquipmentCommands).
- **Không có `cmd` được gán** — không phải lệnh riêng.
- `StepAdvInfoToStruct` nhét nó vào **AdvancedItem type 7** (`:52068-52373`), chỉ khi `ThirdPartyDevices=="1"` (nhánh `if`) hoặc `else` (khi `STEP.TripartiteEquipment` / STEPNAME 71/72 có dữ liệu).
- **test.flow**: `ThirdPartyDevices` không có trong MongoDB (→ `""`), các STEP không có `TripartiteEquipment`, không có STEPNAME 71/72 → **không gửi, không có AdvancedItem type 7**.

### 2.7 SẢN PHẨM: `_r25\build_0211.py` + `_r25\golden-0211.hex`

Script đọc thẳng `D:\test\test.flow` (bỏ 16 byte `test.sda`), dựng đúng thứ tự code, in hex có chú thích + tổng bằng phép cộng. Kết quả:

```
cmd                        2B  11 02
stepGuid[40]              40B  35 63 65 64 ... 34 00 00 00 00
ProtetItemCount            1B  07
P[0] type=2  Opt=2  320.0
P[1] type=1  Opt=1  390.0
P[2] type=4  Opt=2  -53.0
P[3] type=3  Opt=1  53.0
P[4] type=8  Opt=2  -21000.0
P[5] type=7  Opt=1  21000.0
P[6] type=15 Opt=0  1.0        (ProtectAction='截止')
RecordItemCount            1B  01
R[0] RecordType=1  value=1000.0
AdvancedItemCount          1B  01
A[0] type=3  len=42  datas = 01 01 'E7ACDC2F42E370E3FB46CA851481CBE1' 00×8
```

**Tổng**: `40 + 1 + 7×14 + 1 + 9 + 1 + (1+4+42)` = **197 B** sau cmd; **199 B** cả cmd.
(Khớp độ dài file `golden-0211.hex`.)

**Chưa chắc**: `ProtectAction='截止'` → 1.0 — chuỗi Trung bị mangle `??` trong decompile; nhưng `LanguageType=0` (`SystemEnvConfig.ini`) → `GetString` trả nguyên `'截止'`; 3 lựa chọn 2-chữ (0/1) + 4-chữ (2) → '截止' là 2 chữ ⇒ 1.0 (INF, cần xác nhận khi chạy thật).

---

## 3. VIỆC 2 — CHƯA LÀM
Theo yêu cầu "Việc 1 xong trọn trước khi sang việc khác". Điểm vào đã ghi nhận: `ResetBindDbcToCANID` (`BTS.cs:17302`), `MapDBCFileCmd` (`NetConnectHelper.cs:9153`), `:17703`, `:6714`.

## 4. VIỆC 3 — CHƯA LÀM
## 5. VIỆC 4 — CHƯA LÀM
