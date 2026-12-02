# GIẢI MÃ CAN DC/DC + CAN-FD BMS — `libcan.so` (A9 / STM32MP157)

> Reverse-engineering bằng `arm-none-eabi-nm -C`, `arm-none-eabi-objdump -d -C`, `arm-none-eabi-strings`,
> đối chiếu `conf-dcdc/can_dsp_*.cfg` + `can_ac.cfg`, và firmware CM4 `lib/firmware/CH-D7_CM4.elf`.
> Ký hiệu: **FACT** = đọc trực tiếp từ binary/DWARF · **INF** = suy luận từ symbol + disasm.

---

## 0. PHÁT HIỆN THEN CHỐT (sửa lại tiền đề)

- **DC/DC M1402F1271** đi qua **CAN nội bộ** bằng `cantomodule::DcdcData` + `cantomodule::CanHandler` **trong `libcan.so`** — ĐÚNG.
- Nhưng **`libcan.so` KHÔNG tự phát CAN vật lý**: `CanHandler::send()` ghi khung 14 byte qua **RPMSG** (`/dev/ttyRPMSG0`, `/dev/ttyRPMSG1` → `copro_writeTtyRpmsg0/1`) xuống **co-processor M4** (firmware `CH-D7_CM4.elf`), và M4 mới phát trên **FDCAN1/FDCAN2**. (FACT: symbol `CanHandler::copro_openTtyRpmsg/writeTtyRpmsg0/1`, chuỗi `/dev/ttyRPMSG0`, CM4 có `hfdcan1`, `hfdcan2`, `VIRT_CAN1_RxCpltCallback`, `VIRT_CAN2_RxCpltCallback`).
- **BMS CAN-FD (`getBmsTimeout`, "28 ID BMS") KHÔNG nằm trong `libcan.so`.** Nó nằm ở **`battery_detect`** (namespace `aiocharger::CanHandler` + `aiocharger::BmsGb/BmsPt/BmsFms` — giao thức **GB/T 27930**), đi qua **`aiocharger::Can` = socketcan CAN-FD** (chuỗi `canFdStandard`, `handleExFrame`, `aiocharger::Can::open/send/sendEx/recv`), **không** dùng RPMSG.
  - `getBmsTimeout()` = `aiocharger::CanHandler::getBmsTimeout()` @`battery_detect` 0x42f08, đọc `[this+0x68]`.
  - CM4 firmware (`CH-D7_CM4.elf`) chỉ là cầu **RPMSG→FDCAN1/FDCAN2 cho DC/DC** (không liên quan BMS CAN-FD).
  - `tt30::Tt30CanCommunition` KHÔNG ở libcan.so mà ở **`libcan_tt30.so`** (268 KB).

---

## 1. CAN ID / KHUNG DC/DC

### 1.1 Công thức ID 29-bit (FACT, khớp 2 chiều)

`CanHandler::sendLifeFrameThread` (@libcan.so 0x14f0c) dựng 4 byte ID:
`frame[0] = (ID-P & 7) << 2` (bit 4:2 = priority 3 bit; bit 1:0 = EDP/DP = 0), `frame[1]=ID-PF`, `frame[2]=ID-PS`, `frame[3]=ID-SA`.
CM4 `VIRT_CAN1_RxCpltCallback` (@0x10000564) ráp lại: `ID = (frame[0] & 0x1F)<<24 | frame[1]<<16 | frame[2]<<8 | frame[3]`.

→ **ID 29-bit J1939 = `(ID-P << 26) | (ID-PF << 16) | (ID-PS << 8) | ID-SA`** (EDP=DP=0).

- Địa chỉ: **DCDC CSA (class address) = `0x80`** (`[DCDC CSA] bit:10xx xxxx`), **host/A7 = `0x11`**.
- CAN: port 1, **1 Mbit/s** (`[CAN SET] Port=1 BitRate=1000000`), classic CAN 8 byte (DC/DC).

### 1.2 Bảng khung NHẬN (module DC/DC → host), PS=0xFF broadcast, SA=0x80

| Khung | ID-P | ID-PF | 29-bit ID | Nội dung (byte, endian, scale) |
|---|---|---|---|---|
| BASIC_DATA (chính) | 0x06 | 0x30 | **0x1830FF80** | B1..3: điện áp pin (LE, có bù, /1000 → V); B4..7: dòng pin (LE, /1000 → A); B0: trạng thái |
| 告警量 (alarm) | 0x04 | 0x20 | **0x1020FF80** | 6 byte alarm = 48 bit + 2 byte CPLD ver |
| BUS软起/电池软起/模块V·I | 0x06 | 0x31 | 0x1831FF80 | 4×2 byte, LE, /10 |
| 调试数值1..4 | 0x06 | 0x32 | 0x1832FF80 | 4×2 byte |
| 母线电压 + A/B/C相电感电流 | 0x06 | 0x34 | 0x1834FF80 | 4×2 byte, /10 |
| DCAC-母线电流 + A/B/C电网电流 | 0x06 | 0x35 | 0x1835FF80 | 4×2 byte |
| DCAC-母线电压 + A/B/C电网电压 | 0x06 | 0x36 | 0x1836FF80 | 4×2 byte |
| DCAC-告警/版本/发电量/用电量 | 0x06 | 0x37 | 0x1837FF80 | 4×2 byte |
| 系统充电/放电容量 | 0x06 | 0x38 | 0x1838FF80 | 2×4 byte |
| 续接信息1/2 | 0x06 | 0x39 | 0x1839FF80 | 2×4 byte |
| 放电口电压/电流 | 0x06 | 0x3B | 0x183BFF80 | B1..3 V /1000, B4..7 A /1000 |
| 版本-电压/电流/CPLD/DSP | 0x06 | 0x12 | 0x1812FF80 | 4×2 byte |
| 模块-状态量1 + 温度 + 端口电压 | 0x05 | 0x10 | 0x1410FF80 | B0 state, B4..5 temp, B6..7 /10 |
| 系统-状态量2 + 输出干接点 + 电池温度 + 内阻 | 0x05 | 0x11 | 0x1411FF80 | |
| 调试数值5..12 (4 byte) | 0x05 | 0x13..0x16 | 0x1413..16FF80 | |
| 通道变量1..8 | 0x05 | 0x17..0x1A | 0x1417..1AFF80 | |
| SETTING_RETURN | 0x06 | 0x33 | **0x18331180** (PS=0x11) | kết quả set param |

### 1.3 Bảng khung GỬI (host → module), SA=0x11

| Khung | ID-P | ID-PF | ID-PS | 29-bit ID | Ý nghĩa |
|---|---|---|---|---|---|
| **LIFE FRAME (heartbeat)** | 0x02 | 0x50 | 0xFF | **0x0850FF11** | gửi mỗi **1000 ms** (`[LIFE FRAME] TIME=1000`), byte4=seq, byte5=year-100, byte8=… (thời gian) |
| REMOTE_Data (遥控) | 0x02 | 0x50 | 0x80 | **0x08508011** | 故障清除 = 0x5555 |
| SETTING_Data (参数设置) | 0x02 | 0x60 | 0x80 | **0x08608011** | 149 tham số (index 1..236), đặt áp/dòng/mode/step |
| Send_To_Device | 0x02 | 0x52 | 0x80 | **0x08528011** | 单体最高/最低电压 |
| CUSTOM_MODE | 0x02 | 0x81 | (CSA) | 0x0881xx11 | custom mode, /10 |

- **Điều khiển set áp/dòng/step** = khung **SETTING_Data (PF=0x60)**; các index chính (từ `[SETTING_Data]`): 7=电池电压, 8=充电电压, 9=充电电流, 17=工作模式, 18=设定值, 102=恒压类工步模式, 103=恒压类工步设定值 (→ `DcdcData::setting/settingBlock/settingPulse/settingSlope`).

---

## 2. Cấu trúc `cantomodule::DcdcData` & `CanHandler`

### 2.1 `DcdcData` (FACT từ ctor @0x1a878, size object + vtable)
```
struct DcdcData {           // vtable @ typeinfo 0x40dc8
  +0x00  vtable*
  +0x04  cantomodule::CanHandler*   mCanHandler   (new, 0x6DF0 = 28144 byte)
  +0x08  cantomodule::ChannelConfig* mChannelConfig (new, 0x1428 = 5160 byte)
  +0x0C  cantomodule::Update*       mUpdate       (new, 0x2B48 = 11080 byte)
};
```
- Ctor `DcdcData(int)` = số kênh/module (DIP). Mọi method **delegate** xuống `CanHandler`:
  - `getAnalog(int,int,float*)` → `CanHandler::getDcdcAnalogData` (@0x117d0)
  - `getStatus(int,int)` → `CanHandler::getDcdcStateData` (@0x11e8c)
  - `getAlarm(int,int)` → `CanHandler::getDcdcAlarmData` (@0x13698)
  - `getConfig(int,int,float*)` → `CanHandler::getDcdcConfigData` (@0x11130)
  - `setting(int,int,float,int[,bool,bool])` → `CanHandler::settingDcdc(int,int,bool,float*,bool,bool)` (@0x120f8)
  - `open()` → `setChannelConfig` + `CanHandler::open()` + `ChannelConfig::open()`.

### 2.2 `CanHandler` (object 0x6DF0 byte; các field then chốt)
- **`+0x28acc4`**: con trỏ bảng cấu hình DC đã parse (chứa các bảng `CFG_DcdcAlarmData_tag`, `CFG_DcdcStateData_tag`, `CFG_DcdcRemoteData_tag`, `CFG_LifeFrame`…). (FACT: `getDcdcAlarmData` đọc `[r4+0x28acc4]` → `[+8]` mask SA, `[+24]` mảng dữ liệu alarm, `[+32]` bảng Src/Bit, `[+40]` PF list).
- **`+0x28accc`**: byte cờ "config DC đã nạp/chạy" (getDcdcAlarmData kiểm `[r0+0x28accc]`).
- `mFdRpmsg0` / `mFdRpmsg1`: fd RPMSG 2 kênh CAN (RPMSG0→FDCAN1, RPMSG1→FDCAN2, 2 bus CAN của DC/DC).
- `m_nExLifeFrame`, `dLastLifeFrameMils`, `get_m_dExLifeFrameMils()`: theo dõi life-frame (heartbeat) → `DcdcData::get_m_dExLifeFrameMils()`.
- `CanHandler::BitFormat` (bảng format bit tĩnh), `init()`@0xfa10, `open()`@0x18860.
- Khung `CanFrame` (FACT từ `send()`@0xf780 + CM4): **12 byte = {id[4]: prio,PF,PS,SA | data[8]}**; RPMSG wire 14 byte = `[flag(1)][reserved(1)][id(4)][data(8)]` (flag bit0 = CAN-FD vs classic do CM4 dùng).
- `CanHandler::process(CanFrame*, int)` (@0x1696c) phân tuyến khung nhận: byte[2]∈{0x12,0xFF,0x11}, byte[3]=SA (mask 0x7F) → `analysisData()`.

### 2.3 BMS CAN-FD (đúng chỗ của nó) — FACT
- `aiocharger::CanHandler` (trong `battery_detect`, **không** libcan.so): `getBmsTimeout()` @0x42f08 = `[this+0x68]`; `getBmsMessageInfo/setBmsMessageInfo(idx)` @0x42f0c/0x42f34 với **12 slot timeout** (idx 0..11) tại `[this + idx*4 + 0x6C]`.
- `aiocharger::BmsGb`/`BmsPt`/`BmsFms`: các tầng GB/T 27930 — `send_chm26/cem1F/cem20/cem22/cml08/cmr01/cro0A/ccs12/cst1A/csd1D/cts07/cfm34`, `handleBcs/Bsm/Bem/Bsd`, `waitBcl/Bcp/Bcs/Brm/Bro/Bsd/Bst`.
- Cấu hình ID BMS data-driven: đọc file có các section `[BMS_ADDR] [BMS_BRM] [BMS_VBI] [BMS_BCP] [BMS_BRO] [BMS_BCL] [BMS_BCS] [BMS_BSM] [BMS_BMV] [BMS_BMT] [BMS_BSP] [BMS_BST] [BMS_BSD] [BMS_BEM] [BMS_BLM] [BMS_BFM]` + mảng `bmsPf[ENUM_BMS_*]` (PF mỗi message) → ID = (prio)<<26 | (bmsPf)<<16 | PS<<8 | SA. (FACT: chuỗi `bmsPf[ENUM_BMS_BST]`, `GB_BMS_LIB/canhandler.cpp`, `/tmp/bms.log`).
- CM4: `MX_FDCAN1_Init` (FDCAN1 @0x4400e000) và `MX_FDCAN2_Init` (FDCAN2 @0x4400f000) — hai kênh FDCAN của **DC/DC** (RPMSG0→CAN1, RPMSG1→CAN2); `VIRT_CAN1/2_RxCpltCallback` chọn classic (8B) vs FD (`FDFormat=0x200000`, DLC 0xF0000=64B) theo flag. (BMS CAN-FD đi socketcan A7, không qua M4.)

---

## 3. CÁCH ĐỌC ALARM DC/DC QUA CAN

- Nguồn: khung **0x1020FF80 (PF=0x20)**, 6 byte đầu = **告警量1..6** = 6×8 = **48 bit alarm** (FACT từ `[ALARM DATA] Num=48`).
- `CanHandler::getDcdcAlarmData(int module,int alarmIdx,int*out)` @0x13698: tra bảng config `[+0x28acc4]→[+32]` (mỗi alarm = `{Src-ID, Bit-ID}` tại offset +0xCC), rồi trích bit:
  - `alarm_bit = (byteAlarm[(Src-ID-1) + 100*module + base] / divisor) >> (Bit-ID-1) & 1`.
  - Trả về: `-3` = chưa nạp config, `-2` = index vượt quá, `-1` = alarm không tồn tại/trạng thái lỗi.
- Bảng 48 alarm (FACT, đã có `_analysis/alarm_step_tables.txt`): 母线过压/欠压, BAT继电器开路/短路, 电池过压/欠压/过流/未接入, 模块过热, BUS软启动失败, 并机通讯故障, 邻机故障, 辅助电源故障, 风扇故障, 通讯故障, 启动失败, 模块初始化失败, 紧急停机, 模块配置错误, 母线过流, 电流线反接/断路, 三相不平衡, 电压线反接/断路, 输入端口过压/欠压, 通道异常, ID拨码错误, 变压器过温, 单体过压/欠压, 过温/低温保护, 引导未烧录, 电池电压趋势异常, 负电流异常, 电池过功率, 工况时间异常, 主从机电压不一致, 通道串线, 校准异常, 输出电流异常, ADC异常, 软件逻辑异常.
- **Đóng gói `dcalarm` (int64)** (FACT/INF): `battery_detect::MainWindow` giữ `dcdc_alarms_vector[] + dcdc_alarm_num` (48), `dcac_alarms_vector[]` (37), và `process_alarms_vector[] + process_alarm_num` (8 bit "流程"/process). Tổng hợp → field **`realtimeData.dcAlarm` (uint64)** trong `libmodbus` (`modbus::BtData`), log bằng `%llx`; các nhánh kiểm `dcAlarm & 0x7fffffff00000000` (bit 32..62) + `processControl/processState` (8 bit thấp). ⇒ **48 bit alarm (CAN) + 8 bit 流程 = 56 bit trong int64 `dcalarm`** (khớp mô tả đề bài).

---

## 4. `tt30` LÀ GÌ (FACT từ `libcan_tt30.so`)

- **`tt30` = một driver CAN riêng (socketcan `can%d`, không RPMSG) cho thiết bị "TT30"** — module sạc/xả pin hai chiều **DCDC + ACDC** (ctor nhận **2× `DeviceData*`** = DCDC data + ACDC data, 4 int + bool).
- Giao thức **J1939 PDU** (debug `recv PF=0x%x`, `P+PF`): GỬI theo PF = `sendFramePF00/PF01/PF02/PF03/PF04/PF05/PF06/PF07/PF40/PF50`; NHẬN theo function = `handleFun11/12/13/14/15/16/17/20/30`.
- API: `get/setDcdcData`, `get/setAcdcData`, `power_limite_set`, `voltage_limite_set`, `powerOffDcdc`, `set/getControlMode`, `set/getChannelMode`, `set/getArmAdress`, `deviceSetting`, `getlifeFrameState`, `setLimitValue`.
- Tham chiếu nguồn: `tt30cancommunition.cpp`, `tt30canhandler.h`, `can_A7.h`; thread `t30_can` / `t30_canSend`; ghi log `trace_can%d.txt`; `tt30::Can` = wrapper socketcan (`open/send/sendEx/recv`). `Tt30CanCommunition` là façade mỏng (giống `DcdcData`) bọc `Tt30canHandler`.
- **Kết luận**: TT30 là **thiết bị test xả/sạc pin (charge-discharge) qua CAN J1939**, được app điều khiển song song với DC/DC M1402F1271 — không phải module M1402F1271.

---

## 5. KẾT LUẬN

1. **DC/DC M1402F1271** dùng **CAN classic 1 Mbit/s, J1939 PDU1**. ID 29-bit = `(P<<26)|(PF<<16)|(PS<<8)|SA`. Địa chỉ: module CSA=0x80, host=0x11. Khung chính: **realtime V/I 0x1830FF80**, **alarm 0x1020FF80**, **heartbeat 0x0850FF11 (1 s)**, **set param 0x08608011**, fault-clear 0x08508011, setting-return 0x18331180.
2. `cantomodule::DcdcData` = wrapper 4 con trỏ (vtable, CanHandler*, ChannelConfig*, Update*) delegate hết xuống `CanHandler`. `CanHandler` giữ bảng config parse từ `can_dsp_*.cfg`, 2 fd RPMSG, và tự build/parse khung theo CFG (data-driven).
3. CAN vật lý của **DC/DC** do **CM4 firmware `CH-D7_CM4.elf`** phát (FDCAN1/FDCAN2 qua 2 kênh RPMSG); `libcan.so` chỉ nói chuyện với M4 qua `/dev/ttyRPMSG0/1` (khung 14 byte = flag + id 4B + data 8B). **BMS CAN-FD đi socketcan A7 (`aiocharger::Can`, `canFdStandard`)**.
4. **Alarm DC/DC**: 48 bit (6 byte PF=0x20) + 8 bit "流程" → đóng gói `realtimeData.dcAlarm` (uint64, `%llx`) trong libmodbus.
5. **BMS CAN-FD** (GB/T 27930, `getBmsTimeout`, 12 timeout + `bmsPf[]`) nằm ở **`battery_detect` (aiocharger, socketcan CAN-FD)**, **không** nằm trong `libcan.so`.
6. **`tt30`** = thiết bị sạc/xả pin CAN J1939 riêng (libcan_tt30.so), điều khiển DCDC+ACDC qua các frame PF00..PF50 / Fun11..Fun30.

### Bằng chứng chính (địa chỉ)
- `CanHandler::send` @libcan.so 0xf780 (RPMSG 14B) · `sendLifeFrameThread` @0x14f0c (dựng ID) · `process` @0x1696c · `getDcdcAlarmData` @0x13698 · `DcdcData::DcdcData` @0x1a878 · `DcdcData::setting` @0x1a808.
- CM4: `VIRT_CAN1_RxCpltCallback` @0x10000564 · `MX_FDCAN1_Init` @0x1000021c · `MX_FDCAN2_Init` @0x1000028c · `FDCAN_CopyMessageToRAM` @0x10004160.
- `battery_detect`: `aiocharger::CanHandler::getBmsTimeout` @0x42f08 · `getBmsMessageInfo` @0x42f0c.
- CFG: `conf-dcdc/can_dsp_600v.cfg` (`[CAN SET]`, `[DCDC CSA]`, `[LIFE FRAME]`, `[BASIC_DATA]`, `[ALARM DATA]`, `[SETTING_Data]`, `[Send_To_Device]`).
