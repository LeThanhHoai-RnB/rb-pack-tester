# GIẢI MÃ GIAO THỨC MODULE CÔNG SUẤT / MỞ RỘNG — A9 (STM32MP157)

> Phân tích reverse-engineering 4 thư viện `.so` (ELF ARM 32-bit, không strip, còn symbol C++).
> Công cụ: `arm-none-eabi-nm -C` (demangle), `arm-none-eabi-objdump -d -C`, `arm-none-eabi-strings`.
> Quy ước: **FACT** = đọc trực tiếp từ binary · **INF** = suy luận từ symbol + disassembly.
> Thư mục đầu ra: `re-modules-out\` (nm/strings/asm của từng lib).

---

## 0. TỔNG QUAN KIẾN TRÚC (FACT từ symbol)

| Lib | Vai trò | Giao tiếp vật lý | Lớp chính |
|---|---|---|---|
| `libdcac.so` | AC/DC **M114** | **RS-485 / Modbus RTU** (master = `ModbusRtuHost`) | `DcAcModule`, `ModbusAcDcData`, `cp::ModbusConnection`, `cp::ModbusFrame`, `acdc::ParamFile` |
| `libmodbus.so` | Điều phối DC/DC **M1402F1271** + **Modbus TCP/RTU server** + Sinexcel TCP | TCP (Modbus 502 / Sinexcel 10001-10004) | `modbus::ModbustcpDevice/Handler`, `ModbusrtuDevice/Handler`, `BtProcessHandler`, `BtInterface`, `Peripheral_alarm` |
| `lib_dbc.so` | **DBC/BMS** (module mô phỏng BMS M123/D5) | **RPMSG** tới M4 (`/dev/ttyRPMSG2..5`) + UART `/dev/ttySTM4` | `dbc::DbcHandler`, `dbc::DbcConfig`, `dbc::ModbusFrame`, `dbc::SerialHandle` |
| `libext.so` | Module mở rộng **G4** | **TCP** | `ext::Control`, `ext::Extension`, `ThConditionMonitor` (shm) |

**Phát hiện then chốt:** DC/DC M1402F1271 **KHÔNG đi qua libmodbus bằng Modbus** mà qua **CAN nội bộ** — lớp thật là `cantomodule::DcdcData` + `cantomodule::CanHandler` **nằm trong `libcan.so`** (libmodbus chỉ gọi chéo). Bằng chứng: `libmodbus.so` có symbol `U cantomodule::DcdcData::*` (undefined) còn `libcan.so` định nghĩa `T cantomodule::DcdcData::*`.

---

## 1. libdcac.so — AC/DC M114 (RS-485 / Modbus RTU)

### 1.1 Function code — FACT (hằng `cp::ModbusConstants`, .rodata @0x2a3d4–0x2a404)
Đọc dump `.rodata` (little-endian 32-bit):
```
0x2a3d4 RTN_OK=0
0x2a3d8 FUNCTION_CODE_16 = 0x10   (tên "16" = 16 hex = 0x10 decimal)
0x2a3dc FUNCTION_CODE_0F = 0x0f
0x2a3e0 FUNCTION_CODE_06 = 0x06
0x2a3e4 FUNCTION_CODE_05 = 0x05
0x2a3e8 FUNCTION_CODE_04 = 0x04
0x2a3ec FUNCTION_CODE_03 = 0x03
0x2a3f0 FUNCTION_CODE_02 = 0x02
0x2a3f4 FUNCTION_CODE_01 = 0x01
0x2a3f8 FRAME_TAIL_SIZE = 2      (CRC16, 2 byte)
0x2a3fc FRAME_HEADER_SIZE = 2    (node + function)
0x2a400 FRAME_BUFFER_SIZE = 0x1000 (4096)
```
→ **Modbus RTU chuẩn**: FC 0x01 (read coils), 0x02 (read discrete input), 0x03 (read holding), 0x04 (read input), 0x05 (write coil), 0x06 (write reg), 0x0F (write coils), 0x10 (write regs). CRC16 = `cp::CrcHiTable`/`cp::CrcLoTable` (2 bảng 256B — Modbus CRC chuẩn). Frame = `[node][func][data..][CRC lo][CRC hi]`.

### 1.2 Cấu trúc lớp & cây gọi (FACT từ demangle + disasm)
- `ModbusAcDcData` (wrapper) **giữ 3 map** `map<int, DataMap*>`: getAnalog dùng map @+0x3c, getStatus @+0x10, getAlarm @+0x28. Mỗi `DataMap` có key (index) @+16 và con trỏ → trường data @+20.
- `ModbusAcDcData::getAnalog/getStatus/getAlarm/getConfig/getdata/setting` **đều delegate** xuống `DcAcModule::getdata(int,unsigned int,float*)` / `getConfig` / `setting` (dùng vtable của `cp::ModbusFrame`).
- `getAlarm` đọc qua **FC 0x03 (holding)** — chuỗi lỗi: `"map no find index=%d 3->getAlarm"` (literal "3" = FC 0x03).
- `sendCmdGetFault` (0x1cd3c) dựng lệnh đọc fault: `setFun(4)` = **FC 0x04 (read input regs)**, `setData(n+1)`, `setNr(0xca=202)` → đọc từ thanh ghi 202. Phản hồi parse bởi `dealGetFault`.

### 1.3 Bảng thanh ghi — data-driven (FACT)
Thanh ghi **KHÔNG hardcode trong .so** mà nạp từ file cấu hình **`../conf/dcac_param_%d.ini`** (mặc định `conf/default/dcac_param.ini`, `%d` = module 1..4):
- `acdc::ParamFile::internalRead` (0x19cf4) parse ini → `acdc::ParamRecord` (index → descriptor register/FC/kiểu/scale).
- `cp::ModbusConnection::init(map<int,ParamRecord*>)` (0x13458) dựng 4 map `DataSignal / CtrlSignal / EventSignal / SettingSignal`; có engine biểu thức `parseExpression/evalExpression/getWave/getEvent` (xử lý sóng, sự kiện, ngắt).
- Chuỗi: `"use default param file(conf/default/dcac_param.ini) for read/write"`, `"../log/dcacfaultRecord.log"`.

### 1.4 Bảng alarm AC/DC — data-driven (FACT)
- Fault lưu `/opt/BatteryDetect/fault/%d#PvFaultRecord.xls`; log `../log/dcacfaultRecord.log`.
- `pvtomodule::PvFaultFile::addPvBoolValue/addPvFloatValue` (tên bit alarm + giá trị) — **tên/ý nghĩa bit alarm nạp từ file fault (xls/config), không hardcode** trong .so. `pcsdcac::FaultRecordFile` đọc/ghi record fault.

### 1.5 Địa chỉ DIP 1..4 (FACT)
- `DcAcModule::get_module_num()` (0x1c31c), `getAcModuleNum()` (0x1ca88, gọi `getModuleStatus`), `getHostId()` — đọc số module/host. `getModuleStatus(int)` (0x1c9e4) trả trạng thái từng module. Địa chỉ module 1..4 do **DIP trên module đặt** (khớp master report §4.3).

---

## 2. libmodbus.so — DC/DC M1402F1271 + Modbus TCP/RTU + Sinexcel

### 2.1 DC/DC M1402F1271 = CAN (FACT, lớp nằm ở `libcan.so`)
`libmodbus.so` chỉ **tham chiếu** (`U`) `cantomodule::DcdcData`; định nghĩa thật trong `libcan.so`:
- `cantomodule::DcdcData` (0x1a750+): `getAnalog/getStatus/getAlarm/getConfig/setting(int,int,float,int[,bool,bool])`, `settingBlock/settingPulse/settingSlope/settingBrownoutInfo/settingCustomMode/settingSimulation`, `sendToDevice`, `getDcdcModuleNum`.
- `cantomodule::CanHandler`: `getDcdcAnalogData/getDcdcStateData/getDcdcAlarmData/getDcdcConfigData`, `settingDcdc`, `initDcdcParaToDsp`, `sendDcCmdGetFault/sendDcCmdStopFault`, `getDcdcModuleNum`, hằng `CanHandler::BitFormat` (bảng bit-format dữ liệu CAN).
- **Cấu hình DC/DC** (FACT từ chuỗi): `../conf-dcdc/can_dsp_5v.cfg`, `can_dsp_60v.cfg`, `can_dsp_120v.cfg`, `can_dsp_5vhp.cfg`, `can_dsp_600v.cfg` (5 dải áp DSP), `../conf-dcdc/param_%d.ini`, `../conf-dcdc/custom.ini`, `../conf-dcdc/ChannelCfg.ini`, `../conf-dcdc/DbcMap.xls`, `../conf-dcdc/CommConfig.xls`.
- **Fault DC**: `/opt/BatteryDetect/fault/%d#DcdcFaultRecord.xls`; `DcFaultFile::addBoolValue` (bit), `Fault_Value1/4/7/10` (nhóm giá trị fault). Struct `CFG_DcdcAlarmData_tag`, `CFG_DcdcStateData_tag`, `CFG_DcdcRemoteData_tag`.
- Phối ghép trong libmodbus: `BtProcess::deviceSettingDc/deviceSettingPulseDc/deviceSettingSlopeDc/deviceSettingBrownInfoDc` (gọi `cantomodule::DcdcData::*`).

### 2.2 "0x3011" — thanh ghi Sinexcel DevGdb (FACT/INF)
`0x3011` (gdb DC), `0x3013` (gdb AC), `0x3014` (cửa sổ), `0x3020` (version), `0x3101/0x3102` (history/journal), `0x1004` (realtime BMS), `0x3019` (ContinueModule) là **thanh ghi giao thức Sinexcel TCP** (đã ghi master report §8) — do `ModbustcpHandler/ModbustcpDevice` phục vụ trên 10001/10004. Đây **không phải** thanh ghi Modbus hay CAN của module.

### 2.3 modbus::ModbusFrame (TCP) — FACT (packInternal 0x97e48)
Frame custom **giống hệt** `dbc::ModbusFrame`: buffer 512B @+10; field: function @0x414, id @0x418 (bit7 = response/error), nr @0x41c, crc @0x420, nrByte @0x424, error @0x428, length @0x20c. Layout wire: `byte[0]=function, byte[1]=id, [payload], CRC16`. FC trong packInternal: **1–4 (read), 5–6 (write single), 16 (write multiple)**. CRC16 (`getCheckSum`, 2 bảng).

### 2.4 BtInterface & BtProcessHandler (FACT)
`modbus::BtInterface` = interface ảo (vtable): `getBrownoutState, getBmsSummeryData, getBmsCellVoltage/Temperature, getBmsHisData, setPeripheralInfo, transmitPeripheralAlarm, getBmsSummery, setBrownoutMode, setRelay, setRelayData, getProcessAlarm, getAlarm…` — do `BtProcessHandler` và `ModbustcpHandler` cài đặt.

- `BtProcessHandler::getBrownoutState()` (0x731d0): `ldr r0,[r0,#0x7b04]` → trả int trạng thái brownout.
- `BtProcessHandler::isDbcConfigReady(ch)` (0x74340): duyệt map `BtProcess` (@+72..80), mỗi process gọi `BtProcess::dbcConfigOk()` + kiểm tra `getProcessState()==1`; tìm thấy kênh DBC ready → **trả 0**; không → **trả 1**.
- `BtProcessHandler::getStepStartHisData(StepStartHisData*,bool)` (0x746b8): `memset(out, 0, 0xd3a=3386)` → `BtRealtimeHandler::getStepStartInfo`; cờ `[this+0x30000+0x115]`≠0 → lỗi `0x00040064`; out=null → `0x00380002`. → **`StepStartHisData` = 3386 byte**.
- `transmitPeripheralAlarm(Peripheral_alarm, vector<short>)` (0x744c8): duyệt vector ID kênh → lookup map BtProcess (@+76) → gọi `BtProcess::setPeripheralAlarm` từng kênh.

### 2.5 Peripheral_alarm (FACT, BtProcess::setPeripheralAlarm 0x52f88)
`modbus::Peripheral_alarm` = **struct 20 byte (5 word) truyền by-value**; lưu vào BtProcess @`0x9d78`; nếu word đầu (halfword @0x9d78) == 1 → set cờ byte @`0x9db4`. Chuỗi liên quan: `DeviceInfo_PeripheralTimeout`, field `peripheralTimeout`, `alarmValue`, `alarmTrigger`, `dcalarm` (u64: `"realtimeData.dcAlarm=%llx"`), `acalarm`.

### 2.6 Modbus RTU/TCP server (FACT)
- `modbus::ModbusrtuHandler/Device`: RTU slave — `getAddress/setAddress`, `getBaudrate/setBaudrate`, `getCommMode/setCommMode`; đọc `getGridVoltagea/b/c`, `getGridCurrenta/b/c`, `getAcMonitorStatus`, `getDcSwitch1..4Status`, `getAcSwitch1Status`, `getDryContactStatus`, `getBackgroundSystem`; struct `DataInfo` (map thanh ghi).
- `modbus::ModbustcpHandler`: TCP server (Sinexcel) — `getMainRtData/manualStartup/manualStop/setProcessCtrl/getProcessAlarm/getProcessState/getSummaryVersion/sendEquipmentInfo`, set data sources (`setBatteryData/setBtInterface/setDbcData/setRelayData/setExtension/setRelay/setRipple`).

---

## 3. lib_dbc.so — DBC/BMS (mô phỏng BMS, module M123/D5)

### 3.1 Bản chất (FACT)
DBC = **module mô phỏng BMS** (đọc file `.dbc`, phát lại khung CAN-FD BMS). Giao tiếp với **co-processor M4 qua RPMSG** và UART:
- Thiết bị: `/dev/ttyRPMSG2`, `/dev/ttyRPMSG3`, `/dev/ttyRPMSG4`, `/dev/ttyRPMSG5`, `/dev/ttySTM4`.
- `dbc::Can` (socketcan): `open/send/sendEx/recv` — nhận/giả lập khung CAN.

### 3.2 dbc::ModbusFrame — frame custom (FACT)
`dbc::ModbusFrame::packInternal` (0x86dc): layout wire **`byte[0]=function, byte[1]=id`** (id bit7 = response/error), payload, **CRC16**. FC chuẩn Modbus: **1–4 (read), 5–6 (write single), 16 (write multiple)**. `getCheckSum` = **CRC16 Modbus** (2 bảng 256B hi/lo, có tùy chọn đảo byte). Field struct: function @0x414, id @0x418, nr @0x41c, crc @0x420, nrByte @0x424, error @0x428. Chuỗi debug: `"func=0x%x, channel=%d, flag=0x%x"`.

### 3.3 DbcHandler (FACT)
Layout: `[4]=SerialHandle*`, `[8]=Update*`, `[12]=DbcConfig*`, `[16]=CanSend*`; `[22+ch]` = mảng cờ `dbcConfigFlag[]`.
- `getBmsSummery(channel,index,double*)` (0x80e8): channel 1..64, index 1..1024 → mảng **64×1024 double** trong SerialHandle (offset `(ch-1)*1024 + (idx-1) + 187`).
- `dbcConfigOk(ch)` (0x81ac): gọi `DbcConfig::dbcConfigOk(ch)` rồi set cờ config.
- `getDbcBaudrate(ch)` (0x8164) → `DbcConfig::getDbcBaudrate`.
- `getDbcGuid` → `CanDbcGuid_tag`; `getDbcHeader` → `DbcHeader_tag`; `getVersion` → "Version DBC = %d".

### 3.4 DbcConfig / luồng nạp DBC (FACT)
- `readDbcInit`: `"chanenl=%d, timestamp=%lld, baudrate=%d, boNumber=%d"`, `"bo_%d, id=%u, dlc=%d, number=%d"` → parse file .dbc.
- `sendDbcData(packNo)`: gửi từng pack qua RPMSG (`copro_writeTtyRpmsg`). `dbcConfigThread`: `"send dbc config succeed,packNo=%d"`, `"result=%x, packNo=%d, dbc config failed!"`.
- `setBaudRate`: dựng frame RPMSG (header word `0x407e` @0xaac, channel byte, length, 0x1100 sub-header) — **0x407e là magic header nội bộ Sinexcel** (cũng xuất hiện trong libext).
- `getSummeryInfo`/`readSummeryInfo`: `"setChannelData::BmsSummery[%d][%d] = %f"` → đọc summary BMS.

---

## 4. libext.so — module mở rộng G4

### 4.1 ext::Control = TCP client (FACT)
Giao tiếp **TCP** (socket/connect/inet_pton). Đa kênh; mỗi kênh một `ext::CommConfig` (48B/kênh): IP string @+16, port (uint16, network-order `rev16`) @+48, type @+8 (1..10; 8 = không dùng).
- Bố cục `Control`: `[+0x4e0]` số kênh, `[+chan+0x4b8]` cờ connected, `[+chan*4+0x468]` socket fd, `[+chan*8+0x3c8]` giá trị analog (double), `[+0x4e9]` buffer đọc 4096B, `[+0x4e1]` cờ realtime start/stop.

### 4.2 Khung request (FACT, requestData 0x4428)
Theo `type` của kênh, dựng header 32-bit + length + CRC16 (`getCheckSum` = CRC16 2 bảng):
- type 1: `0x301` + len `0x100` + CRC
- type 2/3/4: `0x03000600` / `0x03000600` / `0x407e+0x03000600+0x0200489c`
- type 5: `0x03000500` + `0x01000000`
- type 6: `0x07000301` + len `0x100` + CRC (rev16)
- type 7: `0x301` + len + CRC (stop realtime: cờ `[+0x4e1]=0`)
- type 8: `0x01000301` (start realtime: `[+0x4e1]=1`)
- type 9: `0x0c000301` + len + CRC
- type 10: `0x03030600` + `0x01006800` + `0x0200489c`
→ `0x301` = lệnh đọc realtime; `0x407e` = magic header.

### 4.3 Phản hồi (FACT, readData 0x4678)
Đọc 4096B; parse theo type:
- type 2/3/5/10: giá trị 16-bit (`b[1267]<<8|b[1266]`) chia 10.0 hoặc 100.0.
- type 4: **float32 big-endian** (4 byte @1266..1269).
- type 1/6: kiểm CRC rồi đọc 16-bit/10.0.
- Giá trị lưu `[Control + kênh*8 + 0x3c8]` (double).

### 4.4 ext::Extension & ThConditionMonitor (FACT)
- `ext::Extension`: façade mỏng (getVersion/getAnalog/setting/deviceUpdate/setCommConfig) → `ext::Control`.
- `ThConditionMonitor`: giám sát tiến trình qua **shared memory** (`shmget/shmat/shmdt`, `shmID`), `checkThreadIsAlive/refreshThreadRunInterval`.
- `ext::Method`: tiện ích file/log (`recordLog`, `split`, `delComment`).

---

## 5. BẰNG CHỨNG CHÍNH (địa chỉ symbol)
- `cp::ModbusConstants::FUNCTION_CODE_*` @ `libdcac.so` 0x2a3d4–0x2a404 (dump .rodata ở trên).
- `DcAcModule::sendCmdGetFault` @0x1cd3c (FC 0x04, thanh ghi 0xca).
- `ModbusAcDcData::getAnalog/getStatus/getAlarm` @0x12c60/0x12cac/0x12d08.
- `dbc::ModbusFrame::packInternal` @0x86dc; `DbcHandler::getBmsSummery` @0x80e8.
- `modbus::BtProcessHandler::getBrownoutState/isDbcConfigReady/getStepStartHisData/transmitPeripheralAlarm` @0x731d0/0x74340/0x746b8/0x744c8.
- `modbus::BtProcess::setPeripheralAlarm` @0x52f88.
- `ext::Control::initconnect/requestData/readData/getCheckSum` @0x3f1c/0x4428/0x4678/0x4058.

## 6. KẾT LUẬN GỌN
1. **AC/DC M114**: Modbus RTU chuẩn (FC 0x01–0x06, 0x0F, 0x10), bảng thanh ghi + alarm **data-driven** từ `../conf/dcac_param_%d.ini`; DIP 1..4; fault đọc qua FC 0x04 từ reg 0xca.
2. **DC/DC M1402F1271**: **CAN nội bộ** (không Modbus) — lớp `cantomodule::DcdcData`/`CanHandler` trong `libcan.so`; cấu hình `../conf-dcdc/can_dsp_*.cfg` + `param_%d.ini`. `0x3011` chỉ là thanh ghi Sinexcel TCP (DevGdb), không phải thanh ghi module.
3. **DBC**: module mô phỏng BMS qua RPMSG (M4) + UART; frame custom `[func][id][data][CRC16]`; 64 kênh × 1024 giá trị summary; nạp file `.dbc`.
4. **G4 mở rộng**: TCP client đa kênh; request = header 32-bit (`0x301`, `0x407e`, `0x03000600`…) + length + CRC16; phản hồi uint16/10, uint16/100, float32-BE.

*Hết. Bằng chứng chi tiết (nm/strings/disasm) trong `re-modules-out\`.*
