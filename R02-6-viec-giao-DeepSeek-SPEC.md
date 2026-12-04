# R02 — SPEC 6 việc (Red-Blue cabinet-host clean-room)

> Nối tiếp bộ đào sâu A9 + `SPEC-offset-3-viec-DCAC-BMS-START.md`. Lập 02/12/2026.
> Quy ước: **FACT** = đọc từ DWARF/disasm/config · **INF** = suy luận · **UNKNOWN** = chưa có bằng chứng.
> Endian **little-endian**. Không chép source; chỉ offset/thuật toán/thứ tự/bitmask.

---

## 1. ⚠️ CHỐT CHECKSUM KHUNG BMS (ưu tiên 1) — 2 SỬA LỚN

### 1.1 Rolling Counter nằm SAI vị trí trong giả định cũ
**FACT (từ DBC gốc `01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc`, `BO_ 533 BMS_Sts_0x215`):**

| Signal | start|len | vị trí byte thật |
|---|---|---|---|
| `Checksum` | 7\|8 | **Byte0** (cả 8 bit) |
| `Rolling_Counter` | 11\|4 | **Byte1[3:0] — NIBBLE THẤP** (0–14, 15=invalid) |
| `BMS_BatBalance_ERR` | 12\|1 | Byte1 bit4 (0x10) |
| `BMS_Balance_STS` | 13\|1 | Byte1 bit5 (0x20) |
| `BMS_IGN_Sts` | 14\|1 | Byte1 bit6 (0x40) |
| `BMS_HWCrash_Sts` | 15\|1 | Byte1 bit7 (0x80) |

⇒ **Byte1 = `(HWCrash<<7)|(IGN<<6)|(Balance_STS<<5)|(BatBalance_ERR<<4)|RC`** — **KHÔNG phải** `(RC<<4)|…` như ghi trong `VF3_BMS_DBC_report.md` §5.4. Ví dụ "DC charging 50%": `B1=0x50` (IGN+BatBalErr ở nibble cao, RC=0 ở nibble thấp), **không phải `0x0A`**. (`bms_sim.py` của Red-Blue vốn encode đúng theo DBC — chỉ tài liệu bị ghi nhầm.)

### 1.2 Thuật toán checksum KHÔNG nằm trong firmware tủ
**FACT:** tủ A9 là **bên nhận** và **KHÔNG kiểm Byte0**. Đã rà toàn bộ `battery_detect`, `libcan.so`, `lib_dbc.so`, `libmodbus.so`, M4 (`CH-D7_CM4.elf`/`stm32_code.bin`): mọi symbol `checkSum/CRC` đều là **CRC16-Modbus** hoặc **Intel-HEX line checksum** — không có CRC8/XOR-8bit/sum-8bit nào cho khung BMS. Bằng chứng:
- `aiocharger::CanHandler::canDatadeal` @0x43110 → `getInfoData` @0x42f48 là **bit-extract thuần** (`ands/asr`), không so Byte0.
- `BtProcess::checkBmsConnect` @0x43d88 → `dbc::DbcHandler::getStatus` @0x7e80 chỉ đọc cờ shm + đảo bit (`eor r0,r0,#1`) = **online theo frame-arrival/timeout**, không theo checksum.
- M4 `FDCAN_CopyMessageToRAM` @0x10004160 chỉ forward ID+data, không checksum.

⇒ **Kết luận:** thuật toán checksum nằm ở **firmware của pack BMS (VF3)** — không có trong bộ file này. Ứng viên hiện tại giữ nguyên, nhưng **chưa thể chốt từ binary**:

| Thuật toán (poly/init/xorout) | chuẩn | check("123456789") |
|---|---|---|
| **0x1D / 0xFF / không xorout** (đang dùng) | CRC-8 poly J1850, bỏ xorout | **0xB4** |
| 0x1D / 0xFF / 0xFF | **CRC-8/SAE-J1850** (chuẩn đủ) | **0x4B** |
| 0x2F / 0xFF / 0xFF | CRC-8/AUTOSAR | 0xDF |
| XOR Byte1..7 / sum8 / ~sum8 | — | phụ thuộc frame |

### 1.3 Cách CHỐT bằng 1 trace thật (quy trình)
1. Bắt 2–3 frame cùng ID có payload KHÁC nhau (ghi đủ 8 byte).
2. Xác định RC: tìm nibble tăng 0,1,2,…,14,0 → kỳ vọng **Byte1[3:0]** (nếu là Byte1[7:4] thì sửa encoder).
3. Tính các ứng viên trên **Byte1..7** (bỏ Byte0), so với Byte0. Thuật toán nào khớp **mọi** frame = đáp án. Thứ tự thử: CRC8(0x1D,0xFF,no-xor) → CRC8(0x1D,0xFF,xor0xFF) → XOR → sum8 → CRC khác.
4. Self-test CRC bằng `"123456789"` (0xB4 nếu no-xorout; 0x4B nếu đủ SAE-J1850).

> Ghi chú hệ quả: vì tủ không kiểm Byte0, E52 "BMS offline" do **thiếu/sai nhịp frame (timeout 5s)** chứ không do checksum sai — vẫn nên checksum đúng cho pack thật/production.

---

## 2. BYTE-EXACT CHUỖI START (lớp GHI)

`requestBuffer[0..1] = command (u16 LE)`; **payload = requestBuffer+2** (offset 0 = requestBuffer[2]).

### 2.1 `0x0301` FileStart — `deviceCtrlHandler` (FACT, từ decomp `net_dispatch`)
| offset | field | kiểu | size |
|---|---|---|---|
| 0 | stepguid | char[40] | 40 |
| 40 | stepnum | int | 4 |
| 44 | historydb | char[40] | 40 |
| 84 | channelnumber | short | 2 |
| 86 | channel[] | short[channelnumber] | 2N |

Tổng = 88+2N. (Sửa giả định cũ: guid là 40 byte, thứ tự **stepguid→stepnum→historydb**.)

### 2.2 `0x0401` BarCode — `setBatBarcode` @0x183ec (FACT)
| offset | field | kiểu | size |
|---|---|---|---|
| 0 | number | short | 2 (≤256) |
| 2 | info[number] | BatBarcodeInfo | 130·number |

`BatBarcodeInfo` = `{channel:short@0, batbarcode:char[128]@2}`. **Biến-length theo `number`, KHÔNG cố định 256** (decomp `1849e lsls r2,r2,#1` = ×130).

### 2.3 `0x0211` mở bước nâng cao — `setStepInfoAd` @0x2845c (FACT — format tagged-section)
Fixed header rồi chuỗi "section" đánh nhãn 1–7:
```
guid[40]
protectionNumber(uchar) + protection[..]          ; mỗi entry = 4B(union index/value) + number(uchar) + data[number]×{type:uchar,value:double}
recordNumber(uchar) + record[..]                  ; mỗi = {type:uchar, value:double} (9B)
sectionCount(uchar)                               ; 0 → OK
rồi sectionCount lần, mỗi section = tag(1B) + 4B(log, không lưu) + data:
  tag1 platformVol   : number(uchar)+error(double)+voltage[number]double
  tag2 ctrlCmd       : order(uchar)+interval(uint)+number(uchar)+cmd[number]×(17+len)
  tag3 dbcGuid       : dbcNumber(uchar)+dbcGuid[..]×{index:uchar,guid:char[40]}
  tag4 limitFollow   : limitNumber(uchar)+limitFollow[..]×86B
  tag5 tracking      : number(uchar 1..8)+track[..]×26B {limit:int,fixedEnable,fixedValue:double,trackEnable,index:int,factor:double}
  tag6 matrixTagStep : globalMatrixNum(int)+matrix[..]×29B {id:int,time:double,ratioType,bool,ratioSet:double,union ratioIndex/ratioValue}
  tag7 protocol+ins  : protocolNum(uchar)+protocolRelation[..]×9B + instructionNum(short)+instructions[..]×(25+13·signalNum)
```
Chi tiết trường con (có addr disasm) ở `scratchpad-re-protocol\disasm\start_ghidump.txt`.

### 2.4 `0x0202` TransportStepData — `addStep` @0x29280 (FACT header, tail UNKNOWN)
| offset | field | kiểu | size |
|---|---|---|---|
| 0 | guid | char[40] | 40 |
| 40 | stepnum | int | 4 |
| 44 | stepname | int | 4 |
| 48 | count | int | 4 |
| 52+ | per-step fields | (Step 9706B mỗi) | … |

Tail (StepParam.value / Cutoff.value 256B / Extended.matrixLimit/contControl) **nằm ngoài dải dump** (`>0x2941e`) → UNKNOWN. Struct con (DWARF): `StepParam`{number,type,ratio:double,value:double*}, `Cutoff`(283B){type,comparison,number,valueType,valueratio,value:double[32]@21,jump,step,relate}, `Record`(9B){type:char,value:double}, `Extended`(412B){…matrixNumber,matrixLimit*,contNumber,contControl*,forceChannelSharing}.

### 2.5 `0x0105` MapDBCFile — `writeDbcConfig` @0x1d18c (FACT header, tail UNKNOWN)
| offset | field | kiểu | size |
|---|---|---|---|
| 0 | channelNumber | schar | 1 (≤64) |
| 1 | channel | uchar | 1 |
| 2 | dbcType | schar | 1 |
| 3 | dbcNumber | schar | 1 (≤4) |
| 4 | info[] | DbcGuid_tag[dbcNumber] | 41·n (`{index:uchar,guid:char[40]}`) |
| 4+41n | baudrate | int | 4 |
| … | nội dung DBC | var | (cắt ngang `0x1d5fe` → UNKNOWN chi tiết) |

### 2.6 `0x0106` MapDBCToCh — `bindCanToChannel` @0x17f80 (FACT)
| offset | field | kiểu | size |
|---|---|---|---|
| 0 | channelNumber | short | 2 |
| 2 | entry[..] | ×channelNumber | `{channel:short + number:uchar(≤64) + can[number]:uchar}` (stride 3+number) |

### 2.7 Điều kiện tiền-0x0301 (đã rõ — FACT từ config/lịch sử)
`StartCheckRelayDev=1` (kiểm relay trước) + `updateBmsAndDbc=1` (nạp DBC+BMS trước) + `EnableLifeProtect=1` (gate BMS/DCB, đòi mật khẩu). Thứ tự VF3: đóng BMS+ → chờ ~1.5s → KL15 → chờ HVIL=0/Sys_STS=1 → đo cách điện → C1 + HvReq → chờ HVOnOff=2 → so OCV → **0x0301 Start**. Gate vào bước ở bo = **AND(BMS tươi ≤5s, DBC ready, relay ready, brownout)** → trượt = bit 51 (E52).

---

## 3. Map 0x3011 (DC) + 0x3013 (AC)
**ĐÃ XONG** — xem [SPEC-offset-3-viec-DCAC-BMS-START.md](C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\SPEC-offset-3-viec-DCAC-BMS-START.md) §1. Tóm tắt:
- **0x3011 `DcModuleInfo` (224B):** module:s16@0 · commStatus:s32@2 · workState:s16@6 (=ModuleStatus) · versionVol/Cur/CPLD/DSP:double@8/16/24/32 (**là version, KHÔNG phải VRating/IRating**) · temperature:double@40 · busVol:double@48 · batSoftVol:double@56 · batCur:double@64 · batVol:double@72 · mainbusVol:double@80 · inducCurA/B/C@88/96/104 · **alarm:int64@144 (48 bit)** · portVol:double@152.
- **0x3013 `AcModuleInfo` (230B):** module:s16@0 · commStatus:s32@2 · **analog:double[27]@6** · **alarm:int64@222 (30 bit)**. KHÔNG có workState riêng; TempC(35)/母线电压(27-28)/version(39-40) nằm NGOÀI analog[27].
- Bảng bit alarm DC(48)/AC(30) đầy đủ trong SPEC đó.

---

## 4. 0x1004 khi CÓ pack — layout per-cell
**ĐÃ XONG (struct) + 1 khoảng trống bắt buộc.** Xem SPEC §3. Tóm tắt:
- `BmsSummery_tag`(12B)={type:u32,value:double} · `BmsSummeryData`={number:s16, data[1024]}.
- `BmsCellData_tag`(8B)={enable:u8,caseNumber:u8,caseIndex:u16,value:float} · `BmsCellData`={number:s16, data[1024]}.
- V và T là **2 khối riêng** (FACT); **−1.0 = no-pack** (FACT); số cell từ `Analog_Bms_VolCellNum/TempCellNum` + byte caseCount @`0xc34c0`.
- ⚠️ Thứ tự 3 khối (summary→V→T) + scale (V/°C đã scale hay mV thô) = **INFERENCE**; **KHÔNG có capture 0x1004 pack-thật trong workspace** → phải chụp trên tủ có pack (mở TCP realtime).

---

## 5. Drycontact 0x050B + Instructions.ins + 0x217/0x199

### 5.1 `0x050B` DrycontactCmd — `setContControl` @0x19a54 (FACT)
| offset | field | kiểu | size |
|---|---|---|---|
| 0 | count | short | 2 (số kênh) |
| 2 | channels[] | short[count] | 2·count |
| 2+2·count | control | short | 2 |
| 4+2·count | time/index | int | 4 |

Luồng (disasm): mỗi `channels[i]` → **DrycontactID = channel + 0x100** (`19adc add r6,r5,#256`), gọi check qua vtable slot5 (mode 0 rồi 1), rồi `aux::ContData::control(channel, control, time)` @`19b44`. → khớp R04: `cmd + chNumber + chMap[] + DrycontactID(+0x100) + Action`.

### 5.2 Ánh xạ relay (FACT từ khảo sát phần cứng)
- **PCI-1734 DO (PC, 32 ch):** CH1 **DO0=C1, DO1=R1, DO2=BMS+, DO3=KL15** · CH2 DO8–11 · CH3 DO16–19 · CH4 DO24–27 (DO4–7 đèn/còi).
- **`Instructions.ins`** (map "IDO0.CH1-C1 Close" → portNumber/pointNumber/area/db + DrycontactID↔C1/R1/BMS+/KL15) **KHÔNG có trong workspace** — chỉ ở trạm thật/gói PLC. Phải đọc file này trên tủ để chốt bảng DrycontactID.

### 5.3 `0x217` (cách điện) & `0x199` (VCU HvReq) — **KHÔNG nằm trong DBC VF3_Power**
- 28 ID BMS broadcast + 2 diag **không có 0x199/0x217**. Cách điện thật = **0x305 `BMS_Insulation`**; nhiệt VCU = **0x248 `BMS_VCU_THMReq`**.
- Trong `battery_detect`, `0x199`(=409) chỉ là **index analog DCDC** (`getAnalog(0,0x199,…)` trả số kênh), `0x217`(=535) là byte offset struct — **không phải CAN ID**. ⇒ `0x199 HvReq`/`0x217 cách điện` cần **DBC phía xe/VCU** (chưa có) hoặc 1 trace CAN thật để chốt ID.

---

## 6. Dump firmware AC/DC M114 — NGOÀI KHẢ NĂNG CỦA TÔI (HW)
Đây là thao tác **phần cứng** (JTAG **XDS100V2/XDS110** + **UniFlash**, nối trực tiếp bo M114) — không làm được từ workspace. Khi có ảnh firmware M114, tôi map tiếp `0x3013` analog[27] index→tên + alarm bit AC (đang INFERENCE từ `interface_485.txt`). Việc này chặn "map 0x3013 đầy đủ" như bạn nêu — cần người cầm phần cứng dump.

---

## TÓM TẮT
| Việc | Kết quả |
|---|---|
| 1 Checksum | **2 sửa lớn**: RC=Byte1[3:0] (KHÔNG [7:4]); thuật toán **không có trong firmware tủ** (nằm ở pack BMS). Ứng viên CRC8(0x1D,0xFF,no-xor)=0xB4 · đủ SAE-J1850=0x4B. Kèm quy trình chốt bằng 1 trace. |
| 2 Start | 0x0301/0x0106/0x0401 **byte-exact**; 0x0211 **đủ format tagged-section**; 0x0105 + 0x0202 **header đủ, tail UNKNOWN** (cắt dải disasm). |
| 3 0x3011/13 | ✅ (SPEC trước) — VRating/IRating = version, không phải định mức. |
| 4 0x1004 | ✅ struct + −1.0 + số cell; **cần capture pack thật**. |
| 5 0x050B | ✅ payload + PCI-1734 DO map; **Instructions.ins & 0x199/0x217 cần đọc trên tủ/DBC xe**. |
| 6 Dump M114 | ❌ HW — ngoài khả năng; cần người cầm XDS110. |
