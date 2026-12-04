# SPEC — 3 việc (chỉ offset · tên · kiểu, KHÔNG chép source)

> Nguồn: DWARF `scratchpad-re-protocol\dwarf\libnet.dwarf.txt` (struct đầy đủ, có byte offset) +
> decomp Ghidra (`decomp\*.txt`) + disasm + bảng cấu hình runtime `controller-full\opt\BatteryDetect\...` (interface_485.txt / interface_CAN.txt).
> Quy ước: **FACT** = đọc trực tiếp từ DWARF/disasm/cấu hình · **INF** = suy luận · **UNKNOWN** = chưa có bằng chứng.
> Endian: **little-endian** (ARM32). `double` = 8 byte IEEE754, `float` = 4 byte, `int` = 4, `short` = 2, `long long` = 8.

---

## 1. BẢN ĐỒ BYTE-EXACT 0x3011 (DC) & 0x3013 (AC)

Dispatch (FACT, `netdebug_onread.decomp.txt`): `0x3011 → sendDcModuleInfo`, `0x3013 → sendAcModuleInfo` (khi `acMode==0`; `acMode!=0` thì là `sendPvModuleInfo`).
Struct trả lời là `modbus::DcModuleInfo` / `modbus::AcModuleInfo` — serialized nguyên khối (wire = layout struct, packed, không padding).

### 1.1 `DcModuleInfo` — 0x3011 (FACT, byte_size = 224)

| offset | tên field | kiểu C | kích thước | ý nghĩa (đối chiếu interface_CAN/485) |
|---|---|---|---|---|
| 0 | `module` | `short` (int16) | 2 | số module 1..4 (DIP) |
| 2 | `commStatus` | `int` (int32) | 4 | **CommStatus**: 0 = 通讯正常, ≠0 = 通讯失败 |
| 6 | `workState` | `short` (int16) | 2 | **ModuleStatus**: 0 待机, 1 恒压, 2 恒流, 3 恒功率, 6 恒阻, 7 搁置, 8 恒流恒压, 9 脉冲, 10 斜坡, 11 直流内阻测试, 12 工况模拟, 14 恒功率恒压, 16 自定义, 17 告警 |
| 8 | `versionVol` | `double` | 8 | **KHÔNG phải VRating** — là "电压版本" (firmware version áp) |
| 16 | `versionCur` | `double` | 8 | **KHÔNG phải IRating** — là "电流版本" (firmware version dòng) |
| 24 | `versionCPLD` | `double` | 8 | CPLD version |
| 32 | `versionDSP` | `double` | 8 | DSP version |
| 40 | `temperature` | `double` | 8 | **TempC** — 模块温度 (°C) |
| 48 | `busVol` | `double` | 8 | **BusVolt** — BUS电压 |
| 56 | `batSoftVol` | `double` | 8 | BUS/电池软启电压 |
| 64 | `batCur` | `double` | 8 | **Current** — 电池电流 (充放电流) |
| 72 | `batVol` | `double` | 8 | **BatteryVolt** — 电池电压 |
| 80 | `mainbusVol` | `double` | 8 | 母线电压 |
| 88 | `inducCurA` | `double` | 8 | A相电感电流 |
| 96 | `inducCurB` | `double` | 8 | B相电感电流 |
| 104 | `inducCurC` | `double` | 8 | C相电感电流 |
| 112 | `debugValue1` | `double` | 8 | debug |
| 120 | `debugValue2` | `double` | 8 | debug |
| 128 | `debugValue3` | `double` | 8 | debug |
| 136 | `debugValue4` | `double` | 8 | debug |
| **144** | **`alarm`** | `long long` (int64) | 8 | **Alarm bitmask** — xem bảng bit §1.4 |
| 152 | `portVol` | `double` | 8 | 端口电压 |
| 160..216 | `debugValue5..12` | `double`×8 | 8 mỗi | debug |

> ⚠️ **Về `VRating/IRating` trong gdb-info.json (chỗ bạn đánh INFERENCE):** trong struct 0x3011 **KHÔNG có field định mức áp/dòng**. `versionVol`/`versionCur` là **số phiên bản firmware**, không phải 1000 V / 150 A. Định mức (1000 V/150 A) đến từ cấu hình module (`conf-dcdc/param_%d.ini`, `can_dsp_*.cfg` 5 dải áp, mục "系统类型" 600V/60V/5V/120V/5VHP) chứ không từ record 0x3011.

### 1.2 `AcModuleInfo` — 0x3013 (FACT, byte_size = 230)

| offset | tên field | kiểu C | kích thước | ý nghĩa |
|---|---|---|---|---|
| 0 | `module` | `short` (int16) | 2 | số module 1..4 (DIP) |
| 2 | `commStatus` | `int` (int32) | 4 | **CommStatus/ModuleStatus gộp**: 0 通讯成功 / 1 通讯失败; thiết bị 0 正常, 1 告警, 2 故障 |
| 6 | `analog[27]` | `double[27]` | 216 | 27 analog — xem bảng §1.3 |
| **222** | **`alarm`** | `long long` (int64) | 8 | **Alarm bitmask** — xem bảng §1.4 |

> ⚠️ Khác DC: AC **KHÔNG có field `workState` riêng** — trạng thái module AC nằm trong `commStatus`. Và **KHÔNG có TempC/BusVolt riêng** trong struct: `analog[27]` chỉ chứa index 0..26, còn 温度 (35), 母线电压 (27/28), 告警码 (32-34), DSP/CPLD版本 (39/40) nằm **NGOÀI** mảng 27 → **không có trong record 0x3013**.

### 1.3 `analog[27]` của AC — index → tên (INF, từ `interface_485.txt` trang "模块信息")

| index | tên (数据索引) | đơn vị |
|---|---|---|
| 0 | 直流功率 (DC power) | kW |
| 1 | 输出功率 (output power) | kW |
| 2 | (không hiển thị trên UI — dự trữ) | — |
| 3 | (không hiển thị trên UI — dự trữ) | — |
| 4 | 直流电压 (DC voltage) | V |
| 5 | 直流电流 (DC current) | A |
| 6 / 7 / 8 | A/B/C 相电压 | V |
| 9 / 10 / 11 | A/B/C 相电流 | A |
| 12 / 13 / 14 | A/B/C 相频率 | Hz |
| 15 / 16 / 17 | A/B/C 相有功 | kW |
| 18 / 19 / 20 | A/B/C 相无功 | kVAR |
| 21 / 22 / 23 | A/B/C 相视在功率 | kVA |
| 24 / 25 / 26 | A/B/C 功率因数 | — |

> Lưu ý: mapping này là **INFERENCE** từ cấu hình hiển thị `interface_485.txt` (cột "数据索引"), chưa verify byte-từng-byte qua `getAcModuleInfo` (bảng register thật là data-driven từ `dcac_param_%d.ini`).

### 1.4 Bảng bit Alarm (bitmask 64-bit, FACT từ interface_CAN/485)

**DC (DcModuleInfo.alarm, 48 bit — interface_CAN.txt `[DCDC告警]`)**

| bit | tên | | bit | tên |
|---|---|---|---|---|
| 0 | 母线过压 | | 24 | 模块三相电流不平衡 |
| 1 | 母线欠压 | | 25 | 自定义工作模式配置失败 |
| 2 | 电池继电器开路故障 | | 26 | 电压线反接 |
| 3 | 电池过压 | | 27 | 输入端口过压 |
| 4 | 电池欠压 | | 28 | 输入端口欠压 |
| 5 | 电池过流 | | 29 | 通道异常 |
| 6 | 电池未接入 | | 30 | ID拨码错误 |
| 7 | 模块过热 | | 31 | 变压器过温 |
| 8 | BUS软启动失败 | | 32 | 单体过压 |
| 9 | 并机通讯故障 | | 33 | 单体欠压 |
| 10 | 邻机故障 | | 34 | 过温保护 |
| 11 | 辅助电源故障 | | 35 | 低温保护 |
| 12 | 风扇故障 | | 36 | 电压线断路 |
| 13 | BUS继电器短路故障 | | 37 | 引导程序未烧录 |
| 14 | BUS继电器开路故障 | | 38 | 电池电压趋势异常 |
| 15 | 电池继电器短路故障 | | 39 | 负电流异常 |
| 16 | 系统通讯故障 | | 40 | 电池过功率 |
| 17 | 启动失败 | | 41 | 工况时间异常 |
| 18 | 模块初始化失败 | | 42 | 主从机电池电压不一致 |
| 19 | **紧急停机 (E-STOP)** | | 43 | 通道串线保护 |
| 20 | 模块配置错误 | | 44 | 校准异常 |
| 21 | 母线过流 | | 45 | 输出电流异常 |
| 22 | 电流线反接 | | 46 | ADC异常 |
| 23 | 电流线断路 | | 47 | 软件逻辑异常 |

**AC (AcModuleInfo.alarm, 30 bit — interface_485.txt `[DCAC告警]`)**

| bit | tên | | bit | tên |
|---|---|---|---|---|
| 0 | 电网过压 | | 15 | 继电器故障 |
| 1 | 电网频率异常 | | 16 | Eeprom读取故障 |
| 2 | 电网欠压 | | 17 | 平衡电路异常 |
| 3 | 逆变器孤岛 | | 18 | 输出过载 |
| 4 | 直流输入过压 | | 19 | 保险故障 |
| 5 | 直流无输入 | | 20 | 监控参数设置故障 |
| 6 | 电网反序 | | 21 | 软启动失败 |
| 7 | 辅助电源故障 | | 22 | 内部通信失败 |
| 8 | **紧急停机 (E-STOP)** | | 23 | 输出接地故障 |
| 9 | 直流接地故障 | | 24 | 二极管过温 |
| 10 | 直流电压低 | | 25 | 变压器过温 |
| 11 | 母线电压异常 | | 26 | 机架功能异常 |
| 12 | 逆变器过温 | | 27 | BIPV电网逆流 |
| 13 | 输出电流异常 | | 28 | 防雷器故障 |
| 14 | 风扇故障 | | 29 | 输出过载超时 |

---

## 2. CHUỖI LỆNH START — payload từng lệnh (lớp GHI)

`requestBuffer[0..1]` = **command** (u16 LE). **Payload bắt đầu từ `requestBuffer+2`** — các offset dưới đây tính từ **payload** (= `requestBuffer+2`), trừ 0x0301 ghi rõ cả hai.

### 2.1 `0x0401` — `setBatBarcode` (`modbus::BatBarcode`) — FACT (struct) + UNKNOWN (số entry trên wire)

| offset | field | kiểu | size |
|---|---|---|---|
| 0 | `number` | `short` | 2 |
| 2 | `info[0].channel` | `short` | 2 |
| 4 | `info[0].batbarcode` | `char[128]` | 128 |
| … lặp stride **130** … | `info[i].channel` + `info[i].batbarcode` | short + char[128] | 130 |

`BatBarcode = { number: short; info: BatBarcodeInfo[256] }`; `BatBarcodeInfo = { channel: short; batbarcode: char[128] }` (130 B).
**UNKNOWN:** wire gửi cố định 256 entry hay chỉ `number` entry (chưa có decomp `0x183ec`).

### 2.2 `0x0211` — `setStepInfoAd` (`StepInfo_Ad`, 323 B) — header FACT, khối biến-length UNKNOWN

| offset | field | kiểu | size |
|---|---|---|---|
| 0 | `guid` | `char[40]` | 40 |
| 40 | `protectionNumber` | `uchar` | 1 |
| 41 | `protection` | con trỏ | 4 | → biến-length (UNKNOWN) |
| 45 | `recordNumber` | `uchar` | 1 |
| 46 | `record` | con trỏ | 4 | → biến-length (UNKNOWN) |
| 50 | `platformVol` | inline | 14 | `{enable:bool@0, number:uchar@1, error:double@2, voltage:double*@10}` |
| 64 | `ctrlCmd` | inline | 13 | `{order, interval, number, …}` |
| 77 | `dbcNumber` | `uchar` | 1 |
| 78 | `dbcGuid` | con trỏ | 4 | → biến-length (UNKNOWN) |
| 82 | `limitNumber` | `uchar` | 1 |
| 83 | `limitFollow` | con trỏ | 4 | → biến-length (UNKNOWN) |
| 87 | `tracking` | inline | 212 | `{number:int@0, track[8]}` |
| 299 | `globalMatrixNum` | `int` | 4 |
| 303 | `matrixTagStep` | con trỏ | 4 | (UNKNOWN) |
| 307 | `protocolNum` | `int` | 4 |
| 311 | `protocolRelation` | con trỏ | 4 | (UNKNOWN) |
| 315 | `instructionNum` | `int` | 4 |
| 319 | `instructions` | con trỏ | 4 | (UNKNOWN) |

> 7 con trỏ → dữ liệu biến-length nối sau header; offset byte chính xác của các khối này **UNKNOWN** (chưa decomp `0x2845c`). Thứ tự trường nội dung có từ string debug (`protection[i] value/type/index/number + data[]`, `record[i]`, `platformVol[i]`, `ctrlCmd … canId/frameType/length/cmdType/channel/sendTimes/sendInterval + data`, `dbcGuid[i] index/guid`, `limitFollow … limit[]`, `tracking[]`, `protocolRelation[]`, `instruction[]`).

### 2.3 `0x0201` — `setStepInfo` (`StepInfo`, 384 B, POD thuần — FACT toàn bộ)

| offset | field | kiểu | size |
|---|---|---|---|
| 0 | `guid` | `char[40]` | 40 |
| 40 | `creator` | `char[32]` | 32 |
| 72 | `remark` | `char[32]` | 32 |
| 104 | `protectallow` | `long long` | 8 |
| 112 | `voltagelower` | `double` | 8 |
| 120 | `voltageupper` | `double` | 8 |
| 128 | `currentlower` | `double` | 8 |
| 136 | `currentupper` | `double` | 8 |
| 144 | `dischargecapupper` | `double` | 8 |
| 152 | `chargecapupper` | `double` | 8 |
| 160 | `powerlower` | `double` | 8 |
| 168 | `powerupper` | `double` | 8 |
| 176 | `auxvoltagelower` | `double` | 8 |
| 184 | `auxvoltageupper` | `double` | 8 |
| 192 | `auxtemplower` | `double` | 8 |
| 200 | `auxtempupper` | `double` | 8 |
| 208 | `auxvoltagediff` | `double` | 8 |
| 216 | `battemplower` | `double` | 8 |
| 224 | `battempupper` | `double` | 8 |
| 232 | `recordallow` | `int` | 4 |
| 236 | `allrecordcond` | `double[3]` | 24 |
| 260 | `auxrecordallow` | `int` | 4 |
| 264 | `allauxrecordcond` | `double[3]` | 24 |
| 288 | `platformvoltage` | inline 32 | 32 | `{voltage:double[3]@0, error:double@24}` |
| 320 | `chargenetcap` | inline 16 | 16 | `{beginstep:int@0, endstep:int@4, value:double@8}` |
| 336 | `dischargenetcap` | inline 16 | 16 | |
| 352 | `chargecapacityinc` | inline 16 | 16 | `{capacity:double@0, voltage:double@8}` |
| 368 | `dischargecapacityinc` | inline 16 | 16 | |

### 2.4 `0x0202` — `addStep` (`modbus::Step`, 9706 B) — header FACT, vài field UNKNOWN

| offset | field | kiểu | size |
|---|---|---|---|
| 0 | `stepnum` | `int` | 4 |
| 4 | `stepname` | `int` | 4 |
| 8 | `stepparam1..4` | `StepParam`×4 | 80 | mỗi `{number:int@0, type:int@4, ratio:double@8, value:double*@16}` (20 B) |
| 88 | `cutoffcondnum` | `uchar` | 1 |
| 89 | `cutoffcond` | `Cutoff[32]` | 9056 | mỗi Cutoff 283 B (xem dưới) |
| 9145 | `cyclenum` | `uint` | 4 |
| 9149 | `recordcondnum` | `uchar` | 1 |
| 9150 | `recordcond` | `Record[16]` | 144 | mỗi Record 9 B `{type:char@0, value:double@1}` |
| 9294 | `extended` | `Extended` | 412 | xem dưới |

`Cutoff` (283 B): `type:int@0, comparison:char@4, number:int@5, valueType:int@9, valueratio:double@13, value:256B@21 (UNKNOWN element), jump:char@277, step:int@278, relate:char@282`.

`Extended` (412 B): `clearCircleCumulative:char[32]@0, incubatorTempSetEnable:bool@32, incubatorTempSetValue:double@33, incubatorHumSetEnable:bool@41, incubatorHumSetValue:double@42, ctrlCmdStep:int@50, waveCtrl:52B@54, tracking:212B@106, loopMode:int@318, clearRange:int@322, dircTime:double@326, vecExDcirTime:12B@334 (UNKNOWN), basicCycle:int@346, startSoc:double@350, nominalCapacity:double@358, nominalCapacityVar:13B@366, startsocVar:13B@379, matrixNumber:int@392, matrixLimit:ptr@396 (UNKNOWN), contNumber:int@400, contControl:ptr@404 (UNKNOWN), forceChannelSharing:int@408`.

> UNKNOWN: `StepParam.value` (`double*`), `Cutoff.value` (256 B element), `Extended.matrixLimit/contControl/vecExDcirTime` — cần decomp `0x29280`.

### 2.5 `0x0301` — `deviceCtrlHandler` (FileStart, command=1) — FACT (từ decomp `net_dispatch.decomp.txt`)

| payload offset | requestBuffer byte | field | kiểu | size |
|---|---|---|---|---|
| 0 | +2 | `stepguid` | `char[40]` | 40 |
| 40 | +42 (`0x2a`) | `stepnum` | `int` | 4 |
| 44 | +46 (`0x2e`) | `historydb` | `char[40]` | 40 |
| 84 | +86 (`0x56`) | `channelnumber` | `short` | 2 |
| 86 | +88 (`0x58`) | `channel[]` | `short[channelnumber]` | 2×N |

Tổng payload = **88 + 2×channelnumber** byte. **Không có gap**, không có `breakpointInfo` (chỉ `0x0309` mới đọc thêm 3874 B `breakpointInfo` ở `requestBuffer + channelnumber*2 + 0x58`).

> ⚠️ Sửa lại giả định cũ: `stepguid`/`historydb` là **40 byte (char[40])**, không phải 32; và thứ tự là **stepguid → stepnum → historydb** (không phải stepguid → historydb → stepnum).

### 2.6 `0x0105` — `writeDbcConfig` — FACT (struct con) + UNKNOWN (framing)

| offset | field | kiểu | size |
|---|---|---|---|
| 0 | `channelNumber` | `int` | 4 |
| 4 | `canDbcGuid[]` | `CanDbcGuid_tag` | 176 mỗi | `{channel:int@0, dbcType:int@4, dbcNumber:int@8, info:DbcGuid_tag[4]@12}` |
| … | nội dung file DBC | text/binary | variable | `_bo number`, `sgIndex/len/tt` |

`DbcGuid_tag` (41 B) = `{index:uchar@0, guid:char[40]@1}`. **UNKNOWN:** framing/count chính xác (chưa decomp `0x1d18c`).

### 2.7 `0x0106` — `bindCanToChannel` — FACT

| offset | field | kiểu | size |
|---|---|---|---|
| 0 | `channelNumber` | `int` | 4 |
| 4 | `can.number` | `uchar` | 1 |
| 5 | `can.can[64]` | `uchar[64]` | 64 |

`CanBind_tag` (65 B) = `{number:uchar@0, can:uchar[64]@1}`. Tổng payload = 69 byte.

---

## 3. 0x1004 — realtime BMS cell (khi CÓ pack)

### 3.1 Struct (FACT, DWARF)

**`BmsSummery_tag` (12 B)** = `{ type:uint32 @0, value:double @8 }`.
**`BmsSummeryData` (12290 B)** = `{ number:short @0, data:BmsSummery_tag[1024] @2 }`.

**`BmsCellData_tag` (8 B)** = `{ enable:uchar @0, caseNumber:uchar @1, caseIndex:uint16 @2, value:float @4 }`.
**`BmsCellData` (8194 B)** = `{ number:short @0, data:BmsCellData_tag[1024] @2 }`.

### 3.2 Handler & layout 0x1004 (INFERENCE về thứ tự)

- 0x1004 do **`BtDataHandler::sendExDeviceRealtimeData()`** đẩy lên (không phải NetDebug/NetControl). Đã xác nhận `sendMainRealtimeData` dùng cmd **0x1001**; hàm 0x1004 chưa có decomp (`netcontrol2.decomp.txt` fail).
- NetFrame header: **command = u16 tại wire byte 14–15**, payload bắt đầu byte 16.
- Ba khối theo string key `realtimeBmsSummery` / `realtimeBmsCellVol` / `realtimeBmsCellTemp`:

```
[u16 cmd=0x1004]
[ summary    : BmsSummeryData ]   // {number:s16, {type:u32, value:f64}[number]}
[ voltage    : BmsCellData ]      // {number:s16, {enable:u8, caseNumber:u8, caseIndex:u16, value:f32}[number]}
[ temperature: BmsCellData ]      // { ...8-byte record... }[number]
```

- **V và T là 2 khối tách biệt, KHÔNG đan xen** (FACT: `getBmsCellVoltage` đọc nguồn `this+0xb520`, `getBmsCellTemperature` đọc `this+0x13528` — hai vùng riêng).
- ⚠️ **UNKNOWN:** wire là **nối 3 struct trần** (giống 0x1001) hay là **list (name + data)** theo map key `realtimeBms*` — chưa chốt.

### 3.3 Số cell & sentinel −1.0 (FACT)

- Số cell = tổng từ `BtProcess::getBmsCellVoltage` (0x48150): `caseCount = *(u8*)(this+0xc34c0)` (số BMS module/case), mỗi case đọc `number` (s16) rồi memcpy `number×8` byte → cộng dồn → `output.number`.
- Config DBC: `Analog_Bms_VolCellNum`, `Analog_Bms_TempCellNum`, `Analog_Bms_VolChannelNum`, `Analog_Bms_TempChannelNum` (số cell áp ≠ số cell nhiệt).
- **Sentinel −1.0 = no-pack / kênh offline / BMS chưa nối** (FACT: `getBmsSummeryRtData` trả `-1.0` khi index ngoài dải). `enable==0` = cell vắng; `caseNumber` = id module BMS; `caseIndex` = index cell trong module.
- **Scale (INF, chưa verify byte):** `value` đã ở đơn vị kỹ thuật — cell voltage **V (float)**, nhiệt **°C (float)**, summary **V/°C (double)**. Hệ số DBC (cell áp ×0.001, nhiệt ×1 offset −40) gợi ý cabinet xuất giá trị đã scale — nhưng **chưa có capture thật để chốt**.

### 3.4 Capture 0x1004 lúc CÓ pack — **KHÔNG TỒN TẠI trong workspace**

Đã quét toàn bộ cây: **không có** `.pcap/.pcapng`, không có gdb-info chứa 0x1004 thật, không có frame 0x1004 có giá trị cell thật. Chỉ có:
- `bms-sim/` = simulator **CAN-FD** (phát khung BMS VF3 lên bus, KHÔNG phải frame 0x1004 trên TCP).
- `rb-pack-tester/` = harness build ARM (không chứa capture).
- `controller-full/.../net.log`, `controller-dump/net.log` = log kết nối, không có payload BMS.

→ **Việc 3 bắt buộc phải chụp trên tủ có pack thật** (mở TCP port realtime + gắn pack), không thể dựng từ dữ liệu hiện có. Khi có frame thật, gửi lại là chốt được 2 mục UNKNOWN (thứ tự 3 khối + scale).

---

## TÓM TẮT NHANH

| Việc | Kết quả |
|---|---|
| 1. 0x3011/0x3013 | ✅ Đủ offset/kiểu/tên + bảng alarm bit DC(48)/AC(30). `VRating/IRating` thực chất là `versionVol/versionCur` (version, không phải định mức). AC không có TempC/BusVolt trong record (nằm ngoài analog[27]). |
| 2. Chuỗi START | ✅ 0x0301 đầy đủ; 0x0201 đầy đủ; 0x0401/0x0211/0x0202/0x0105 còn vài field biến-length UNKNOWN (chưa có decomp 4 hàm `0x183ec/0x2845c/0x29280/0x1d18c`). |
| 3. 0x1004 | ✅ Struct cell + sentinel −1.0 + số cell (FACT); thứ tự 3 khối + scale là INFERENCE; **không có capture pack thật — phải chụp trên tủ**. |
