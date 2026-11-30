# A9 — BÁO CÁO ĐÀO SÂU CHƯƠNG TRÌNH ĐIỀU KHIỂN (controller deep-dive R01)

> **NỘI BỘ Red-Blue.** Lập 30/11/2026 sau khi đã **SSH root vào bo điều khiển** (192.168.1.20) bằng key.
> FACT = đọc trực tiếp trên rootfs/runtime · INF = suy luận từ symbol/strings.
> Ràng buộc giữ nguyên: chỉ ĐỌC + phân tích; không sửa firmware/config; không đưa SN·DBC·license·code verbatim ra ngoài. Bản phân tích này là tài liệu học nội bộ.

---

## 0. TÓM TẮT THAY ĐỔI SO VỚI BÁO CÁO TRƯỚC (quan trọng)

1. **App điều khiển thật = `battery_detect`** (`/opt/BatteryDetect/bin/battery_detect`, ELF ARM A7, ~3.95 MB, C++), KHÔNG phải `periper_manager`. Nhánh `cd /opt/PeripherManager && ./periper_manager` trong `start.sh` là **mã cũ chết** (thư mục `/opt/PeripherManager` không tồn tại) — `periper_manager` **không bao giờ chạy**.
2. App chạy tiến trình PID 405: `battery_detect` là **"aiocharger"** (namespace C++ `aiocharger`, hãng `sinexcel`).
3. Binary **KHÔNG bị strip** — còn đầy đủ symbol C++ (tên class/hàm), giúp lập bản đồ logic chính xác mà không cần dịch ngược từng lệnh.
4. Phiên bản `BG M107` trong danh sách 0x3020 = chính `battery_detect` (BG = 后台/background app), còn `TCP M347-S` = `libnet.so`.

---

## 1. KIẾN TRÚC PHẦN MỀM (FACT)

```
                    ┌──────────── battery_detect (aiocharger, C++, ARM A7) ────────────┐
  DWIN HMI  ◄─UART─►│  DwinDisplay (màn hình)         MainWindow (bộ não/trạng thái)  │
  (ttySTM4)         │                                                                 │
                    │  BMS: BmsPt · BmsGb(GB/T) · BmsFms   CanHandler (CAN-FD BMS)    │
  M4 core ◄─RPMsg─► │  (ttyRPMSG0-5 → CH-D7_CM4.elf)                                  │
  GPIO(relay/led/   │  controlOutDrycontact() · handleLedBuzzer()                     │
   E-STOP) ───────► │                                                                 │
                    └──┬───────────┬───────────┬───────────┬───────────┬──────────────┘
                       ▼           ▼           ▼           ▼           ▼
                    lib_dbc.so  libmodbus.so libdcac.so  libcan.so   libnet.so
                    (DBC/BMS)   (DC/DC+485)  (AC/DC)     (CAN module) (Sinexcel TCP/UDP)
                    lib_aux.so  librly.so    librip.so   libext.so   libled.so
                    libcan_tt30.so (TT30 CAN)
```

**Bảng thư viện module (đọc `/lib`) ↔ danh sách firmware 0x3020:**

| Thư viện | Kích thước | Module 0x3020 | Vai trò |
|---|---|---|---|
| `battery_detect` (bin) | 3.95 MB | **BG M107** | app điều khiển chính (aiocharger) |
| `libnet.so` | 3.34 MB | **TCP M347-S** | giao thức Sinexcel (10001/10004/UDP10000) |
| `libmodbus.so` | 8.1 MB | DCDC M1402F1271 (INF) | Modbus → DC/DC + 485 |
| `libdcac.so` | 3.8 MB | **DCAC M114** | điều khiển AC/DC (485) |
| `lib_dbc.so` | 611 KB | **DBC M123** | giải mã DBC/BMS |
| `lib_aux.so` | 2.9 MB | **AUX M220** | aux (relay phụ) |
| `libext.so` | 164 KB | **EXT M109** | module mở rộng G4 (CAN/485) |
| `libcan.so` | 3.5 MB | (CAN module) | CAN module |
| `libcan_tt30.so` | 268 KB | — | TT30 CAN |
| `librly.so` / `librip.so` | 506/129 KB | **RLY/RIP M200** | relay / ripple |
| `libled.so` | 112 KB | **LED M100** | đèn |
| `libcmlcom.so` | 2.9 MB | (common) | khung giao thức/bit-value chung |
| `libkaf.so` + `librdkafka*.so` + `libprotobuf.so` | ~51 MB | — | Kafka + protobuf (HisData) |

**Firmware M4:** `/lib/firmware/CH-D7_CM4.elf` (237 KB) — firmware Cortex-M4, app nạp/điều khiển qua RPMsg (`/dev/ttyRPMSG0..5`).

---

## 2. CẤU TRÚC LỚP (từ symbol C++, binary không strip) — FACT

- **`aiocharger`** = namespace ứng dụng chính (AIO charger).
- **`MainWindow`** — bộ điều khiển trạng thái trung tâm:
  - `MainWindow::init_page(...)` nhận mọi handler: `DcdcData`, `Tt30CanCommunition`, `ModbustcpDevice`, `NetManager`, `MonitorData`, `ModbusRtuHost`, `Extension`, `Relay`, `DwinDisplay`.
  - `MainWindow::record_alarms_states()`, `is_alarm_active()`, `controlOutDrycontact()`, `handleLedBuzzer()`, `print_state_record(...)`.
- **`DwinDisplay`** — giao diện HMI DWIN: `step_Start()`, `dw_record_alarm_change()`, `setAlarmline()`, `Admi_*` (trang admin).
- **`modbus::BtInterface`** — giao diện test pin (battery test): `getStepStartHisData()`, `isDbcConfigReady()`, `getBrownoutState()`, `transmitPeripheralAlarm()`, `setDbcVar()`.
- **`dbc::DbcHandler`** (lib_dbc.so) — DBC/BMS: `getBmsSummery()`, `dbcConfigOk()`, `getDbcBaudrate()`, `getDbcGuid()`, `setDxPassthrough()`, `sendCtrlCmd()`, `getStatus()`, `deviceUpdate()`.
- **`aiocharger::CanHandler`** — BMS qua CAN-FD: `getBmsTimeout()`.
- **BMS đa chuẩn:** `aiocharger::BmsPt`, `aiocharger::BmsGb`, `aiocharger::BmsFms` — 3 giao thức BMS (GB = GB/T 27930, PT/FMS = chuẩn khác). Mỗi cái có `startChargeInit()`.
- **File/history:** `sinexcel::ChargerFaultFile`, `aiocharger::FileGms`, `ProcessRecordFile`, `ChargingRecord` → ghi `history_alarm_status.txt`, HisData.
- **`cp::Serial`, `SysDataHandle::getSysDataBitValue`** (libcmlcom.so) — đọc config `[ALARM_NUM]/[ALARM_DATA]`, ánh xạ bit alarm → tên.

> Toolchain lộ trong strings: `gcc 9.2.1`, sysroot `/opt/gcc-arm-A72/arm-none-linux-gnueabihf` — ARMv7 hard-float (Cortex-A7).

---

## 3. HỆ THỐNG ALARM & E52/bit51 (FACT + INF)

**3 nguồn alarm, đọc từ interface config (`interface_CAN.txt` / `interface_485.txt`):**
- **`[DCDC告警]` = 48** (0–47): 母线过压, 电池未接入(=6), 启动失败(=17), 紧急停机(=19), 单体过压/欠压, 变压器过温 … `47 软件逻辑异常`.
- **`[流程告警]` = 8** (0–7): 流程保护, 中位机缓存满, 巡检掉线保护, **EPO故障(=3)**, **系统掉电(=4)**, 干接点断开(=5), 急停电压保护(=6), 网络断开(=7).
- **DCAC alarm** (riêng).

**Chuỗi bằng chứng trong `battery_detect` (FACT):**
- `alarm = 0, %d %d %s` / `alarm = 1 %d %d %s` — ghi alarm vào file.
- `DCDC Alarm Num is %d`, `read DCDC_alarms`, `Process Alarm Num is %d`, `read Process_alarms`, `Get DCAC alarms`.
- `../log/history_alarm_status.txt` — file lịch sử alarm (đã đọc: 937 bản ghi, mã 0150–…; bản ghi `0168` có tham số `0000327680/0000065540` = 0x50000/0x10004, khác biệt so với các bản ghi xung quanh).
- `dcalarm`, `acalarm`, `dcdc_alarms_vector`, `process_alarms_vector`, `dcac_alarms_vector`, `alarmStateChangeFlag`, `is_alarm_active`, `check_alarm_on`.

**E52 (bit 51 = 工步启动超时) — INF mạnh:**
- Tên "工步启动超时" **không có** trong binary controller (nó nằm ở phía PC Haosen BTS / bảng mã của rnbc). Controller chỉ giữ **bit alarm**; tên bit được PC ánh xạ.
- Các biểu tượng liên quan trực tiếp tới điều kiện vào bước:
  - `CanHandler::getBmsTimeout()` + biến `bmsTimeout` → **timeout dữ liệu BMS**.
  - `DBLstepOpenCircuitVoltage`, `DBLstepStartVoltage`, `DBLopenCircuitVoltage` → **điều kiện áp đầu ra/OCV lúc start bước** (khớp giả thuyết "cần áp pin").
  - `stepStartTemp`, `step_start_flag` → điều kiện nhiệt độ/cờ start.
  - `brownoutMode`, `getBrownoutState()` → chế độ/trạng thái brownout (sụt áp).
  - `isDbcConfigReady`, `dbcConfigOk`, `dbcConfigFlag` → **DBC phải sẵn sàng** (khớp giả thuyết DBC offline).
  - `enableStopVolHi`, `enableStopVolLo` → ngưỡng dừng.
- Kết hợp: bước chỉ khởi động khi **DBC/BMS sẵn sàng + áp/nhiệt thỏa + relay ready**; trượt → hết giờ → set bit 51 → E52. (Vẫn cần đọc code cụ thể để chốt biểu thức — symbol đủ để khoanh vùng hàm.)

**EPO:** chuỗi `INPUT_EPO` + GPIO E-STOP trực tiếp (tiến trình mở sysfs `gpio*/direction/value`). Logic EPO nằm trong xử lý GPIO + bit 56 (EPO故障 = 流程告警#3).

---

## 4. BMS / DBC (FACT)

- **3 giao thức BMS:** `BmsPt`, `BmsGb` (GB/T), `BmsFms` — app đa chuẩn, chọn theo pack (VF3 dùng chuẩn nào cần xác nhận với từng test).
- `dbc::DbcHandler` quản lý DBC: `DBC:M%d(%s)` (phiên bản M123), `getBmsSummery`, `getDbcGuid`, `setDxPassthrough`.
- `/opt/BatteryDetect/log/stm32.bin` = **firmware bo giám sát G4 V10431** (xác nhận bằng strings: `../Core/Src/can2spi.c`, `DBC1/2/3 new time`, `lifeFrame == 0`, `CH_D1_FDCAN`, `CH_D2_R485`, build `Apr 12 2024`). App giữ bản này để nạp/xuống module G4.

---

## 5. GIAO TIẾP PHẦN CỨNG (FACT từ `/proc/405/fd`)

| Kênh | Device | Vai trò |
|---|---|---|
| RPMsg ×6 | `/dev/ttyRPMSG0..5` | giao tiếp M4 (CH-D7_CM4.elf) |
| UART | `/dev/ttySTM4` | màn hình DWIN (HMI) |
| GPIO sysfs | `gpio82/126/90/133/89/124/83/122/88/135/136/58/115` | relay/đèn/E-STOP (app điều khiển trực tiếp) |
| Socket | nhiều `socket:[…]` | Sinexcel (10001/10004/UDP10000), Modbus TCP, Kafka |
| File | `trace_can1.txt` | ghi trace CAN |

---

## 6. CẤU HÌNH & DỮ LIỆU (FACT)

- `/opt/BatteryDetect/conf/`: `bt*.dat` (brownout/protection/step/dbc/uservar **mỗi kênh 001–004**, binary), `dbc_can_bind.dat`, `ac_set.ini` (map tham số AC/DC: CAN↔485), `dcac_param_*.ini`, `config.ini` (=`1,1,1`), `deviceinfo.dat` (SN/machine-code — **che giá trị**).
- `/opt/BatteryDetect/conf-dcdc/`: `param_0..255.ini` (256 bộ tham số DC/DC), `ChannelCfg.ini` (131 KB), `custom.ini`/`custom64.ini` (104 KB), `can_dsp_*.cfg` (CAN→DSP), `DbcMap.xls`, `AuxCfg.xls`.
- `/opt/BatteryDetect/step/guid.dat` (10 KB) — GUID bước test.
- `/opt/BatteryDetect/zone/` — 30 file timezone (Bangkok = `20_E07-Bangkok`).
- `/opt/BatteryDetect/log/`: `operate_step.txt` (92 KB, log thao tác bước, GBK), `history_alarm_status.txt` (937 bản ghi), `interface_CAN.txt`/`interface_485.txt` (định nghĩa giao diện thanh ghi), `net.log`, `communication.txt`, `stm32.bin`, `dc.hex` (221 KB).
- `SysLog.ini`: log server `172.16.3.28:20000` (UDP, type=0 = tắt); CAN filter `0860xxxx`, `1830xxxx`.

**Giao thức DC/DC (từ `interface_CAN.txt`) — FACT:**
- `[DCDC告警量]` = 48 · `[流程告警量]` = 8 · `[DCDC状态量]` = 5 (通讯状态, 系统状态: 0待机/1恒压/2恒流/3恒功率/15告警, 工作模式, 模块状态).
- `[DCDC步骤量]` = **115** tham số bước: `0 电压上限, 1 电压下限, 2 电流上限, 3 电流下限, 6 电池电压, 9 BUS电压, 10 BUS软启电压, 33 母线启动电压(=500), 84 电池电压实际值, 86 母线电压实际值, 87 母线电流实际值, …` — khớp 0x3011/0x3013/0x3014 đã đọc trước đó.

---

## 7. ĐỐI CHIẾU E52 (cập nhật giả thuyết)

- App có **nhiều gate vào bước**: `isDbcConfigReady` (DBC), `bmsTimeout`/`getBmsTimeout` (BMS), `DBLstepStartVoltage`/`DBLstepOpenCircuitVoltage` (áp), `stepStartTemp` (nhiệt), relay/drycontact. → Giả thuyết "DBC offline vì không pack" vẫn đứng, nhưng giờ có thêm bằng chứng **áp + nhiệt + relay** cùng là điều kiện.
- `母线启动电压 = 500` (chỉ số 33 trong [DCDC步骤]) là **tham số của module DC/DC** (ngưỡng bus DC), KHÔNG phải áp đầu ra — nhất quán kết luận R01.4 trước đó.
- Bit 51 do app set; tên "工步启动超时" chỉ ở PC BTS. Muốn chốt **biểu thức chính xác + timeout(s)** ⇒ cần dịch ngược hàm liên quan (symbol đã chỉ đích danh: `BtInterface::getStepStartHisData`, `CanHandler::getBmsTimeout`, `MainWindow::record_alarms_states`, và code xử lý `step_start_flag`).

---

## 8. VIỆC CÒN MỞ (bước tiếp)

1. **Dịch ngược sâu các hàm đã khoanh:** `BtInterface::isDbcConfigReady/getBrownoutState/getStepStartHisData`, `CanHandler::getBmsTimeout`, khối xử lý `step_start_flag`/`DBLstepStartVoltage` để lấy **biểu thức bit 51 + timeout (giây)**.
2. Xác định VF3 dùng chuẩn BMS nào trong 3 (`BmsPt`/`BmsGb`/`BmsFms`) và điều kiện HV_Sts/OCV cụ thể.
3. Đọc `btstep001..004.dat`, `dbc_can_bind.dat`, `DbcMap.xls`, `ChannelCfg.ini` để map đầy đủ kênh↔DBC↔step.
4. Phân tích `libcmlcom.so` (khung giao thức Sinexcel + `SysDataHandle::getSysDataBitValue`) để chốt định dạng alarm/bit trong realtime 0x1001.
5. (Đã lưu bằng chứng) Binary + config + log ở `controller-dump\` và strings ở `controller-dump\_analysis\` — giữ nội bộ.

---

*Hết. Báo cáo đào sâu R01 — mọi bằng chứng gốc ở `controller-dump\` (local). Giữ nội bộ Red-Blue, không đưa code/binary/SN ra ngoài.*
