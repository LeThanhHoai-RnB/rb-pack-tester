# R08-bao-cao.md — Đối chiếu RB cabinet-host vs Haosen/Sinexcel (decompile)

> NỘI BỘ Red-Blue. Lập 02/12/2026. Ghi kèm file R08 (bản giao việc).
> Nguồn: `D:\A9 Charger - Khảo Sát\decompiled\haosen\` (NetConnectHelper.cs / SqliteDataServer.cs / CommonLib.cs / BTS.cs) + `D:\test\` (test.flow, .asc, .dbc) + config `D:\HAOSEN\HSBT\HSBT\config\`.
> Quy ước: **FACT** = có file:line · **INF** = suy luận · **ĐỐI CHIẾU RIG** = cần capture/rig.

---

## 1. CÁC ĐIỂM RB ĐANG SAI (ưu tiên sửa trước)

### ❌ SAI-1 (nghiêm trọng): `FileStart` phải là **0x0309 (777)**, không phải 0x0301
- FACT: Haosen `FileStartCmd.cmd = 777` = **0x0309** (`NetConnectHelper.cs:7537, 3994-4008`; gọi ở `BTS.cs:189092`). `0x301` là `StartStep` riêng, **không dùng** cho flow file-start (`NetConnectHelper.cs:7529, switch :2937`).
- Firmware tủ (đã decompile trước): `0x309` = FileStart command=10, có **đuôi FileParaMeter (resume/breakpoint)** dài 0xf22 byte; `0x301` = command=1 (bản đơn giản, KHÔNG có resume).
- RB `SxWrite.FileStart` + enum `SxCmd.FileStart = 0x0301` → **SAI**. Cần đổi sang `0x0309` và thêm struct `FileParaMeter` (recordId/stepId/stepNum/recordtime/steptime/cycle/capacity — `NetConnectHelper.cs:10034+`, dựng ở `BTS.cs:189099-189205`).
- **Fix:** đổi `SxCmd.FileStart = 0x0309`, thêm `SxWrite.FileStart` bản `FileStartCmd` = `cmd + StartCmdData{StepGuid[40] + stepId i32 + hisPath[40] + chNumber i16} + chMap[] + filePara` (xem §4.1).

### ❌ SAI-2 (nghiêm trọng): `StepValueUnit.type` là **cờ mã-hoá (0/1/2/3)**, KHÔNG phải index DCDC
- FACT: `StepValueUnit` wire = `len(i4)+type(i4)+radio(f64)+values[len×(type&1 ? i64 : f64)]` (`NetConnectHelper.cs:23630-23649`).
  - `type=0` → giá trị ghi **double** (f64), `radio` ép 1.0 (dùng cho STEPPARAM phụ).
  - `type=1` → giá trị ghi **long** (i64), `radio` = hệ số tỷ lệ (dùng cho VALUEPARAM chính — `SqliteDataServer.cs:48784-48792`).
  - `type=2/3` → chỉ cho Condition (STEPNAME 51) third-device.
- RB `SxWrite.StepParamOf` dùng `type=8` (充电电流) / `7` (CV) / `4` (CP) → **SAI hoàn toàn**. `type` không phải index DCDC (8=充电电流), mà là cờ i64/f64.
- **Fix:** tham số chính (dòng/áp/công suất) ghi `type=1` (i64) + `radio` scale; tham số phụ ghi `type=0` (f64). Xem §4.2.

### ❌ SAI-3 (nghiêm trọng): Cắt-SOC `cutType` = **71** (composite), không phải `0x00040001`
- FACT: `CutofTypeValueSocCalculate = 71` (`NetConnectHelper.cs:9424`, `CommonLib.cs:10997`). Bước SOC được dựng bởi `SetWorkStepBMSExternParamItemEx/SetWorkStepDBCSignalParamItemEx` → `GetType()` trả **71** (`SqliteDataServer.cs:47991-48035, 49358-49362`).
- `cutType` là **composite**: `((tjType<<8 | typeByte) << 16) | (paramIndex & 0xFFFF)` — 16-bit cao mang **index tín hiệu DBC/BMS**, 16-bit thấp = 71 (`SqliteDataServer.cs:47996-48001`).
- Nhóm "tín hiệu ngoài/DBC" dùng `cutType>>16 ∈ {10,11,266,267}` với `sPara="…;byte;byte;short"` → mã-hoá `byte+byte+short+value` (`NetConnectHelper.cs:23703-23716`).
- RB `CutoffTypeCode(Soc) => 0x00040001` → **SAI**. (Giá trị `0x0004xxxx` tôi thấy trong firmware là "Cell cutoff" riêng, KHÔNG phải SOC.)
- **Fix:** SOC cutType = 71; tham chiếu tín hiệu qua `stepId` (= index vị trí) + `sPara` (raw index) + `cutType` high-16-bit. Xem §4.3.

### ⚠️ SAI-4: CANET 13-byte chỉ đúng cho classic-CAN; tủ cấu hình **CAN-FD**
- FACT: `CanChooseInfo.ini` → `ChoosFDCAN:true`, `CanBaudRate:500K`, `FdBaudRate:2M`, `ChooseCanFDIso:false` (NON-ISO).
- CANET classic = **13 byte** `[info][ID BE×4][data×8]`; CANFDNET (CAN-FD) = có **byte data-length riêng** (≥14 byte, FD dài hơn). RB vừa đổi 14→13 → chỉ đúng nếu tủ là classic-CAN, mà tủ đang CAN-FD → **cần xác minh lại**.
- ⚠️ Byte-layout chính xác nằm trong **native DLL** (`CANET_TCP.dll`/`CANFDNET.dll` — không có trong decompile C#). → **ĐỐI CHIẾU RIG** (bắt byte TCP thật lúc init/send).

---

## 2. CÁC SPEC ĐÃ CHỐT (FACT, dùng để viết bổ sung)

### 2.1 Bảng mã lệnh (Haosen `CMDTYPES` — `NetConnectHelper.cs:7474-7628`)
| dec | hex | lệnh | ghi chú |
|---|---|---|---|
| 513 | 0x201 | SendStepInfo (giới hạn bảo vệ bước) | |
| 514 | 0x202 | **SendStepData** (nạp bước) | |
| 515 | 0x203 | SendWorkstionData | step STEPNAME==51 |
| 518 | 0x206 | SendMatrixLimitTable | |
| 519 | 0x207 | **SeniorMatrixLimit** | |
| 520 | 0x208 | SendMultiWorkstion | step STEPNAME==70 |
| 521 | 0x209 | InitModelParam | |
| 529 | 0x211 | **SendAdvStepInfo** | |
| 261 | 0x105 | MapDBCFile | |
| 262 | 0x106 | MapDBCToCh | |
| 263 | 0x107 | MapCustomParam | |
| 265 | 0x109 | **MapValueParam** | |
| 266 | 0x10A | **MapConstParam** | |
| 267 | 0x10B | (last BMS data) | |
| 278 | 0x116 | (last BMS data) | |
| 280 | 0x118 | **SetDBCSignalInf** | |
| 769 | 0x301 | StartStep (đơn giản, KHÔNG dùng flow) | |
| 774 | 0x306 | ResetStep | |
| 775 | 0x307 | StartCmd (LoaderStep) | |
| 776 | 0x308 | QuickStart | |
| 777 | 0x309 | **FileStart** (flow) | |
| 1025 | 0x401 | BarcodeMap (SetBarcode) | |
| 1291 | 0x050B | DrycontactCmd (relay) | |

### 2.2 Trình tự Start đầy đủ (`BTS.cs` `SendCmdAdv` :188061)
Thứ tự thật (có điều kiện), **FileStart = 0x309**:
```
518(0x206) [nếu có matrix] → 519(0x207) [nếu có senior] → 529(0x211) [luôn]
→ 266(0x10A) [nếu CONSTPARAMS] → 265(0x109) [nếu VALUEPARAMS] → 280(0x118) [nếu DBC signals]
→ 514(0x202) [luôn] → 515(0x203)/520(0x208) [nếu STEPNAME 51/70]
→ 263(0x107) [nếu custom] → 267(0x10B)/278(0x116) [nếu BMS data]
→ 777(0x309) FileStart [luôn]
```
Trước đó (ngoài `SendCmdAdv`): **0x105/0x106 (map DBC) → 0x401 (barcode) → 0x050B (relay)**.

### 2.3 Wire 0x0202 SendStepData (đầy đủ — FACT)
**Header (54 byte):** `cmd(u16) + guid[40] + StepCount(i4) + startStepId(i4) + StepLen(i4)`. Chunk 357000 byte.
**Mỗi StepUnit:** `stepId(i4) + bodyLen(i4) + body`, body =
```
stepName(byte)                                   // 1=CC,2=CV,3=CP,4=CCCV,5=CCD,6=CVD,7=CPD,8=CCVD,9=CRD,18=CRC
4 × StepValueUnit { len(i4)+type(i4)+radio(f64)+values[len] }   // type&1→i64, else f64
condionts.number(byte) + number × StepCutValueUnit
cycNumber(u4)
records.number(byte) + number × { recordType(byte) + value(f64) }
advancedCount(i4) + advancedItems[]
```
**StepCutValueUnit:** `cutType(i4) + optType(byte) + jumpTpye(byte) + [bProID≥12 ? remark-list(byte+n×i4) : stepId(i4)] + value{len+type+radio+values} + [bProID≥12 ? 26-byte chiller : none]`.

### 2.4 BMS đánh thức + online (FACT)
- **Đánh thức bằng relay**, không phải CAN: (a) TCP DO board `08 00 AA 01 <addr> <mask>` SetCmdCode 5=ON/6=OFF (`TcpDevConfig.ini:13,24-25`), hoặc (b) `DrycontactCmd` cmd=1291 (`BTS.cs:186892-186898`).
- PC **chỉ nghe** CAN (trace `.asc`: 0 Tx, toàn Rx). Host-TX VCU (0x199) là tính năng "tripartite-equipment" **không kích hoạt** trong test.
- **Online** = frame đến liên tục trong **30s** (`Disconnect=30`, `BTS.cs:166758`).
- **BMS KHÔNG cần cell/áp pack để phát** (FACT: frame đầu trace có `HVPackVol=0.0V` nhưng vẫn broadcast).
- Checksum khung = **CRC-8/SAE-J1850 (0x1D, init 0xFF, xorout 0xFF) trên Byte1..7**, RC=Byte1[3:0] (đã chốt R06).
- Relay "BMS+ → wait → KL15" + thời gian cụ thể **nằm trong recipe .flow** (step Instruction + step Rest), không hardcode trong .cs.

---

## 3. BẢNG TỔNG (mục — RB thiếu/sai — bằng chứng — FACT/INF)

| # | Mục | RB hiện tại | Kết luận | Bằng chứng (file:line) |
|---|---|---|---|---|
| P0.1 | BMS đánh thức/online | có `CanetPump`/`BmsSim` (bơm BMS) | **Đủ**; bổ sung: đánh thức bằng relay (DO board/TCP 0x050B), online=30s, BMS không cần áp để phát | TcpDevConfig.ini:13,24-25 · BTS.cs:166758 · .asc |
| P0.2 | Khung CANET | đổi 14→13 byte | **SAI** — tủ CAN-FD (CANFDNET, có byte len); 13 byte chỉ đúng classic-CAN. Layout trong native DLL → ĐỐI CHIẾU RIG | CanChooseInfo.ini · kerneldlls\CANFDNET.dll |
| P0.3 | StepValueUnit.type | type=8/7/4 (index DCDC) | **SAI** — type=0(f64)/1(i64)/2,3(third-device). Chính=1(i64)+radio | NetConnectHelper.cs:23630-23649 |
| P0.4 | SOC cutType | 0x00040001 | **SAI** — cutType=71 (composite, index DBC ở 16-bit cao) | NetConnectHelper.cs:9424 · SqliteDataServer.cs:47996-48001 |
| P0.5 | bProID | (chưa chốt) | nhánh `<12` vs `≥12` khác nhau ở cut-unit; **giá trị VF3 chưa tìm thấy** → ĐỐI CHIẾU RIG/config | NetConnectHelper.cs:23663-23688 |
| P1.6 | Payload 0x0302/03-10/0401/050B | "CHƯA CHỐT" | **ĐÃ CHỐT**: Stop=`cmd+chNumber+chMap[]` (StopCmdPackage:24047) · 0x401 Barcode cmd=1025 · 0x050B Drycontact cmd=1291 (`chNumber+chMap[]+DrycontactID+Action`) | NetConnectHelper.cs:24047 · BTS.cs:196241,186893 |
| P1.7 | 0x0201 Adv (529) | — | packAdv = `cmd+stepGuid[40]+protectionItems+recordItems+advancedItems` | NetConnectHelper.cs:23962+ |
| P1.8 | 0x3010/12/15-19 + alarm | — | (chưa đào — phụ) | — |
| P1.9 | Trình tự Start | FileStart=0x0301 | **SAI** — full = 518→519→529→266→265→280→514→…→**777(0x309)** | BTS.cs:188061-189298 |
| P1.10 | Tính năng khác | — | tripartite-equipment (host-TX VCU), chiller, custom-param | BTS.cs:200574+ |

---

## 4. CODE BỔ SUNG CẦN VIẾT (clean-room, để Claude Code áp vào D:)

> Tôi không ghi được D: (sandbox). Code dưới đây là SPEC/giá trị để Claude Code dựng vào `cabinet-host/`. KHÔNG chép source Haosen.

### 4.1 `SxCmd.FileStart = 0x0309` + `FileStartCmd`
```csharp
// SxCmd: FileStart = 0x0309 (đổi từ 0x0301)
// SxWrite.FileStart: cmd(u16=0x309) + StepGuid[40] + stepId(i32) + hisPath[40]
//                    + chNumber(i16) + chMap[chNumber]×i16 + filePara(...)   // filePara = resume/breakpoint
```
### 4.2 `StepParamOf` — type = cờ mã-hoá
```csharp
// CC/CV/CP/CCCV (VALUEPARAM chính):  type = 1 (i64), radio = scale, values = [(long)val]
// STEPPARAM phụ (aux):               type = 0 (f64), radio = 1.0, values = [double]
// stepName: 1=CC 2=CV 3=CP 4=CCCV 5=CCD 6=CVD 7=CPD 8=CCVD 9=CRD 18=CRC  (ĐÚNG như RB đang có)
```
### 4.3 `CutoffTypeCode(Soc)` = 71
```csharp
// Soc → cutType = 71; signal index (BMS_SocActual_EST) → stepId + sPara(";dbc;box;index")
// hoặc composite: cutType = ((tjType<<8|typeByte)<<16) | (paramIndex&0xFFFF)
```

---

## 5. VIỆC CHƯA LÀM ĐƯỢC + CẦN GÌ THÊM
1. **bProID của tủ VF3 thật** — chưa tìm thấy trong decompile/config. Cần: đọc `BTS.ini`/`app.dat` (bProID) hoặc 1 capture 0x0202 thật để nhìn nhánh `<12`/`≥12`.
2. **Khung CANET/CANFD byte-exact** — nằm trong `CANET_TCP.dll`/`CANFDNET.dll` (native, không decompile). Cần: decompile 2 DLL đó HOẶC bắt byte TCP thật lúc init/send.
3. **Thứ tự relay "BMS+→KL15" + thời gian** — nằm trong recipe `.flow` (step Instruction + Rest), không có trong .cs. Cần: 1 file `.flow`/recipe thật có bước relay (test.flow hiện chỉ có CC/CV/Rest).
4. **0x3010/12/15-19 + bảng 65-bit alarm EN** — chưa đào (phụ, không chặn P0).

## Ghi chú
- Không thể `git branch deepseek-r08` + build vì D: bị chặn ghi trong sandbox này — cần Claude Code (có quyền D:) áp 4 sửa §4 + chạy `dotnet build`/selftest.
- Các sửa 1-3 (FileStart 0x309, type i64/f64, SOC=71) là **bắt buộc** để encode 0x0202/Start chạy thật trên tủ VF3.

---

# R08b — CHẠY PHẦN MỀM THẬT + SO SÁNH (bổ sung)

## 6.1 Môi trường đã khảo sát (FACT)
| Hạng mục | Trạng thái |
|---|---|
| Máy | **DESKTOP-ODJKQ30** (clone OP1) |
| PCI-1734 (32-ch DO) | **CÓ** (`Advantech PCI-1734, 32-ch isolated DO card`, OK) |
| COM5 | **CÓ** (Nuvoton Communications Port) + CH340 COM7/COM8/COM9 |
| Tủ 192.168.1.20 | **OFFLINE** (ping fail, TCP 3306/10001 fail) |
| CANET (ZLG) | **KHÔNG có** thiết bị trong PnP |
| MongoDB | **RUNNING** localhost:27017, TestDB đọc được |
| SystemPlatform.exe | .NET 6 web service (appsettings: MongoDB localhost, MySQL 192.168.1.20, **listen 10001**) |
| Debug.log cũ | toàn `发送失败` (send failed) — không có CAN device |
| HSBT/BTS | .NET Framework WinForms (DevExpress), `BTS.exe`/`HSBT.exe`/`WorkBuildEdit.exe` |

> ⚠️ **An toàn:** PCI-1734 CÓ THẬT → chạy HSBT/BTS/SystemPlatform có thể đóng relay (C1/R1/BMS+/KL15). Tôi **KHÔNG chạy** vì không xác nhận được "không có pack / E-STOP sẵn sàng / có người tại trạm". Chỉ đọc (MongoDB/config/log). Muốn chạy thật → cần người tại trạm + E-STOP + xác nhận no-pack.

## 6.2 Bảng DO/relay thật (FACT — từ MongoDB `Instruction`, `Category=PCI1734`)
Point = 1-based; DO bit = Point−1.

| Signal | CH1 | CH2 | CH3 | CH4 |
|---|---|---|---|---|
| **C1** (charging cap) | DO0 (pt1) | DO8 (pt9) | DO16 (pt17) | DO24 (pt25) |
| **R1** (resistance) | DO1 (pt2) | DO9 (pt10) | DO17 (pt18) | DO25 (pt26) |
| **BMS+** | DO2 (pt3) | DO10 (pt11) | DO18 (pt19) | DO26 (pt27) |
| **KL15** | DO3 (pt4) | DO11 (pt12) | DO19 (pt20) | DO27 (pt28) |
| Đèn đỏ/vàng/xanh + còi | DO4/5/6/7 (pt5-8) | — | — | — |

⇒ **Đúng như RB `ChLine` đang map** (BMS+/KL15/C1/R1 = DO2/3/0/1 cho CH1). ✔ Xác nhận.
Instruction name pattern: `IDO<pt-1>.CH<n>-<SIG> Close/Open`, `Area=132`, `PortNumber=1`, `IsPointOpen: true=Close/false=Open`.

## 6.3 VF3 scheme thật (FACT — MongoDB `Scheme._id=69cc8a6eaa244efbd7b6c761`, `SchemeName=VF3`, 16 bước)
| Bước | Tên | Hành động chính |
|---|---|---|
| 1 | Initialization | C1/R1/BMS+/KL15 **Open** (4 kênh) · Output off (Victor) · MountCanDevice |
| 2 | READ information | Test Info |
| 3 | **Crash signal** | Set pulse wave (Victor) + Output — **giả crash trước khi cấp nguồn** |
| 4 | Power supply on | **BMS+ Close → Wait → KL15 Close → Wait** |
| 5 | ReadStatus | HVIL · HVOnOff · Sys_STS |
| 6 | **Capacitive discharge** | InsuRes → CAN cycle → **0x217 On → Wait → InsuRes → HVOnOff/Sys_STS → 0x217 Off → Wait → R1 Close → Wait → R1 Open** |
| 7 | READ Before | BMS Info · QueryTemp · HVOnOff · Sys_STS |
| 8 | **RelayControl (Power On)** | **C1 Close → 0x199 On → Wait → HVOnOff → Wait → HVLinkVol → C1 Open** |
| 9 | Start charging(Debug) | HVIL before/after · EquipmentVoltageQuery · MessageBox |
| 10 | MessageBox | — |
| 11 | **Start charging** | TaskScheduler → **StartProcess (Charge&Discharge)** → ChargeCurrent/PackCurrent/HVIL |
| 12 | Power off | **0x199 Off → Wait → HVOnOff → Sys_STS** |
| 13 | READ After | BMS Info · QueryTemp · HVOnOff · Sys_STS |
| 14 | Resistance discharge | C1 Close → Wait → C1 Open |
| 15 | Power supply off | **KL15 Open → Sys_STS → BMS+ Open** → Output off → StopCycleMessage |
| 16 | End Testing | SaveCanLog · UnmountCanDevice · all Open · PostResult |

## 6.4 So sánh VF3 scheme vs RB `StartOrchestrator.csv` (RB THIẾU)
| # | VF3 scheme | RB StartOrchestrator | Kết luận |
|---|---|---|---|
| 3 | **Crash-PWM (Victor) trước power** | `_crash` optional, kiểm SAU (PrechargeC1/HvOn) | **RB thiếu bước bật crash-PWM trước khi cấp nguồn** |
| 6 | **0x217 On/Off (đo cách điện qua CAN) + R1 Close/Wait/Open** | Chờ `fb.InsulationKohm` từ "thiết bị ngoài"; **không gửi 0x217, không đụng R1** | **RB thiếu 0x217 + chu kỳ R1** |
| 8 | C1 Close → 0x199 On → check → **C1 Open** | C1 close rồi giữ; HvReq qua signal (`HvReqSignals`) | **RB giữ C1 (không mở lại); 0x199 dạng signal, không phải lệnh Control riêng** |
| 11 | `StartProcess` (Charge&Discharge category) | `FileStart 0x0301` | khác lớp — StartProcess là lệnh SystemPlatform, RB gọi thẳng FileStart; **cần xác định RB thay lớp nào** |
| 15 | KL15 Open → BMS+ Open | `Abort()` tắt DO trực tiếp | ✔ tương đương |
| — | **R1 (resistance relay) dùng ở bước 6 & 14** | RB không dùng R1 bao giờ | **RB thiếu R1** |

## 6.5 Device/port config thật (FACT — MongoDB `Device`)
- `PCI1734` (CommClass=3/type=3) · `DWST5` COM6@9600 (温湿度计) · `VICTOR 2015H-A` **10.227.234.3:8010** (COM7@115200) · `VICTOR 2015H-B` **10.227.234.4:8010**.
- `appsettings.json`: MongoDB `localhost:27017/TestDB`, MySQL `192.168.1.20:3306`, listen **10001**, charge service `20000`, `ChargeSeries: Sx`.
- `PN_CodeFilter`: PN `BAT69011000AA` → scheme **VF3** (69cc8a6e…).
- `ChargeScheme` collection = **rỗng** (bước CC/CV thật nằm ở `test.flow`, không phải MongoDB).

## 6.6 Chưa bắt được packet (BLOCKED — cần điều kiện)
| Cần | Trạng thái | Cần gì |
|---|---|---|
| TCP 10001/10004 (tủ) | tủ OFFLINE | cấp mạng 192.168.1.20 hoặc tủ thật |
| TCP 4001–4004 (CANET) | KHÔNG có CANET | cắm CANET-4E-U |
| UDP 10000 | tủ OFFLINE | như trên |
| Screenshot HSBT/BTS | chưa chạy (an toàn) | người tại trạm + E-STOP |

## 6.7 Việc còn lại cho R08b
1. **bProID**: đọc `D:\HAOSEN\HSBT\HSBT\BtsdaConfig.db` (SQLite/ini) hoặc capture 0x0202 — chưa làm.
2. **Chạy HSBT/BTS + bắt packet**: cần người tại trạm + E-STOP + no-pack → sau đó bắt pcap TCP 10001/10004 + 4001-4, đối chiếu encoder RB.
3. **0x3010/12/15-19 + alarm 65-bit**: chưa đào.

> File tạm `_mongoread\` (C# reader + DLL copy) để trong workspace; không commit.

---

# R08c — ĐÀO SÂU TIẾP: Sinexcel vs Haosen + payload đầy đủ + 65-slot alarm

> Nguồn: decompile GBK (Haosen + Sinexcel) + MongoDB TestDB + firmware libnet.so. FACT = file:line.

## 7.1 Sinexcel (SX_) vs Haosen — SHARED vs DIVERGENT (FACT)
**Frame/transport: HOÀN TOÀN GIỐNG** (cả 2 = `[0xEF×8][len u16=body+6][ver][flag=sn][number][index][body][0xEE×2]`, chunk 1400, trần 357000). ⇒ **RB frame codec ĐÚNG cho cả 2 hãng.**

| Lớp | SX_ | Haosen | Kết luận |
|---|---|---|---|
| Frame/transport | giống | giống | ✅ dùng chung |
| cmd codes 0x0201/202/211/301–305/401 | giống | giống | ✅ |
| **FileStart 0x0309 / Drycontact 0x050B** | KHÔNG có | **CÓ** | **Tủ A9 dùng Haosen** ⇒ RB đúng khi dùng 0x0309/0x050B |
| `StepUnit` param | `len + n×f64` | `len + type(i4) + radio(f64) + n×(i64 nếu type&1 else f64)` | **khác — RB dùng Haosen (đúng)** |
| `StepInfo` (0x0201) | **384 B** (có creator[32]+remark[32]) | **320 B** (không có) | **Haosen client gửi 320 B** — xem §7.2 |
| Barcode (0x0401) | 32 B | **128 B** | RB dùng 128 (đúng) |
| StartCmd (0x0301) | +DbcGuid[40] | không | RB không có DbcGuid (đúng) |

⇒ **RB phải dùng layout HAOSEN** (type/radio, 320-B StepInfo, 128-B barcode) — đúng hướng hiện tại.

## 7.2 Payload đầy đủ các lệnh GHI (FACT — `NetConnectHelper.cs`)

### 0x0201 SetStepInfo — **322 B** (cmd 2 + StepInfoStt **320**)
`cmd(s16) + stepGuid[40] + ProtectSwitch(i64)@42 + 15×f64 @50..162 (VoltLower..TempUpper) + RecordSwitch(i32)@170 + Record[3]@174 + AuxRecordSwitch@198 + AuxRecord[3]@202 + platformInfo[4]@226 + NetCapacityProtect×2@258/274 + CapDelta×2@290/306`.
⚠ RB đang dùng **384 B** (từ DWARF libnet — có creator[32]+remark[32]); **Haosen client gửi 320 B**. Ngoài ra: `ChargeCapUpper`/`DischargeCapUpper` **hoán vị** giữa 2 định nghĩa. → **ĐỐI CHIẾU RIG** (xem tủ nhận 320 hay 384).

### 0x0302 Stop — `cmd(2)+chNumber(2)+chMap[chNumber](2N)` = 4+2N

### 0x0303–0x0310
| cmd | layout |
|---|---|
| 0x0303 Pause | cmd+chNumber+chMap = 4+2N |
| 0x0304 Continue | cmd+chNumber+chMap = 4+2N |
| 0x0305 Jump | cmd + gotoInfo{guid[40],stepId(i32)}@+2 + chNumber + chMap = 46+2N |
| 0x0306 ResetStep | cmd + StepGuid[40]+stepId(i32)+action(u8)+hisPath[40]+chNumber+chMap = 89+2N |
| 0x0307/0x0308 Loader/QuickStart | cmd + StartCmdData(86) + chMap = 88+2N |
| 0x030A ClearVoiceLight | cmd + clearCmd(i32) = 6 |
| 0x030B SetInstruction | cmd + guid[40]+stepId(i32)+channelNum(i16)+channelList(i16[N]) |
| 0x030C JumpByStepId | cmd + iCurrentStepId(i32)+stepId(i32)+chNumber+chMap = 10+2N |
| 0x030D MarkComplete | cmd+chNumber+chMap = 4+2N |
| 0x0310 ClearFault | cmd+chNumber+chMap = 4+2N |

### 0x0401 SetBarcode — **4 + 130·N**
`cmd(2) + channelNumber(2) + N × { chId(s16) + barcode[128] }` — **barcode 128 B, không length-prefix, 1 item/kênh.**

### 0x050B Drycontact — **10 + 2·N** (RB GUESS SAI)
`cmd(2) + chNumber(s16) + chMap[chNumber](s16×N) + DrycontactID(s16) + Action(i32)` = **10+2N**.
⚠ RB hiện `channel(2) + action(1)` → **SAI**: phải có `chMap[]` (2N) + `DrycontactID` là i16 + `Action` là i32.

### 0x0309 FileStart — **88 + 2N + 727** (RB THIẾU 727 B tail)
`cmd(2) + StartCmdData{StepGuid[40]@2, stepId(i32)@42, hisPath[40]@46, chNumber(i16)@86}(86 B) + chMap[chNumber](2N)@88 + filePara(727 B)`.
`filePara` (727 B) gồm: channelNumber(2) + flag(i32) + actionValue(u8) + cycleid/cycStep1..5/cycNum1..5 + charge/discharge capacity/energy/time (i64×9) + stepId/stepNum(i32) + **recordtime/steptime(i64)** + capacity/energy(i32) + step×Cap/Enrgy(u32×4) + stepBeginVoltage/openVlot/platformVolt1-3... + barcoder[128] + cyc1..cyc5 blocks (70 B mỗi block).
⚠ RB `FileStart` = 88+2N → **thiếu hẳn 727 B resume/breakpoint** ⇒ tủ **khởi động file rỗng** (đúng như cảnh báo E52). Đây là **bug ưu tiên cao nhất** của lớp GHI.

## 7.3 Lệnh ĐỌC 0x3010/12/15–19 + 65-slot alarm (FACT)

| cmd | handler | record |
|---|---|---|
| 0x3010 | `sendSummaryInfo` | channel→module map 2 bank + u32 + module list (≤2104 B) |
| 0x3011 | `sendDcModuleInfo` | DcModuleInfo **224 B** (đã có) |
| 0x3012 | `sendDcChannelInfo` | **144 B**: ch(s16)+commStatus(i32)+workState(s16)+f64[17] (batVol/batCur/internalRes/capacity/chargeCap/dischargeCap/power/chargePower/dischargePower/debug1..8), 9 record/frame |
| 0x3013 | `sendAcModuleInfo` | **230 B** (analog[27]+alarm@222 — RB chưa decode alarm) |
| 0x3014 | `sendDcChannelPara` | **1202 B** (2+150·8) |
| 0x3015 | `sendDcModulePara` | **402 B** (2+50·8) |
| 0x3016 | `sendAcSystemPara` | flat `double[count]` |
| 0x3017 | `sendAcModulePara` | **UNRESOLVED** |
| 0x3018 | `sendChannelCfg` | `{i32 type, s16 number, SubChCfg[]}` |
| **0x3019** | **`sendDeviceCfg`** | **DeviceCfg 89 B** — ⚠ **RB đang gọi nhầm "GdbContinueMod"!** |
| 0x3020 | `sendVersionInfo` | **700 B** = 14×char[50] (dc/ac/ui/bg/tcp/aux/bms/net/summery/license/ext/rip/relay/led) — RB chưa decode |

**65-slot alarm** (FACT — `CommonLib.cs:19810-19879`): mask bit `b` → slot `b+2`. DC đầy đủ 64 slot (D0002..D0065), AC 31 slot, AC-CAN 27 slot, MD bits 41-63. Bảng đầy đủ (bit→中文→EN) đã trích trong agent-11; các mã quan trọng:
`bit6=D0008 电池未接入` · `bit17=D0019 启动失败` · `bit19=D0021 紧急停机` · `bit30=D0032 ID拨码错误` · `bit51=D0053 工步启动超时(E52)` · `bit52=D0054 串线告警` · `bit55=D0057 干接点断开` · `bit56=D0058 EPO` · `bit58=D0060 DBC离线` · `bit60=D0062 系统掉电` · `bit63=D0065 设备通讯故障`.
⚠ RB `ModuleAlarm.Dc[43]="串线"` **SAI** (bit43 = 温箱告警; 串线 = bit 52).

## 7.4 Môi trường CANET thật (FACT — MongoDB `Device`)
| Device | ZCAN | IP | Port | Kênh |
|---|---|---|---|---|
| 4E_U Chan1_1/_2 | 17 | 10.227.234.5 | 4001/4002 | CH1 (2 bus) |
| 4E_U Chan2_1/_2 | 17 | 10.227.234.5 | 4003/4004 | CH2 |
| 4E_U Chan3_1/_2 | 17 | 10.227.234.6 | 4001/4002 | CH3 |
| 4E_U Chan4_1/_2 | 17 | 10.227.234.6 | 4003/4004 | CH4 |

⇒ **CANET-4E-U, ZCAN_DEVICE=17 = CANET_TCP classic → khung 13 byte `[info][ID BE×4][data×8]`, 500 kbps.** Trace `.asc` cũng `d 8` (classic 8-byte). **⇒ RB đổi 14→13 byte là ĐÚNG.** E-STOP = COM5@9600.

## 7.5 TỔNG HỢP BUG RB (ưu tiên — bản cuối)
| # | Bug | Sửa |
|---|---|---|
| 1 | **FileStart thiếu 727 B filePara** | thêm tail; cmd 0x0309 |
| 2 | **Drycontact 0x050B sai** (`channel+action`) | `chNumber+chMap[2N]+DrycontactID(i16)+Action(i32)` |
| 3 | **0x3019 mislabel "GdbContinueMod"** | là `sendDeviceCfg`/DeviceCfg 89 B |
| 4 | StepValueUnit.type = 8/7/4 | `type=0(f64)/1(i64)` + radio |
| 5 | SOC cutType = 0x00040001 | `cutType=71` (composite) |
| 6 | StepInfo 384 B | verify 320 vs 384 trên tủ |
| 7 | Alarm hardcode sai (bit43) | dùng bảng 65-slot §7.3 |
| 8 | Thiếu decode 0x3012/3010/3015/3016/3018/3020, AC alarm@222 | thêm |
| 9 | Barcode 32 B (nếu copy SX_) | dùng 128 B (Haosen) |

> **Kết luận đào sâu:** Frame/transport RB **đúng**; payload **sai/thiếu ở 0x0309/0x050B/0x0201-type/0x3019-alarm**. Đã có đủ SPEC để Claude Code sửa (D: bị sandbox chặn ghi từ đây).
