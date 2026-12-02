# Báo cáo reverse-engineering: module phụ trạm sạc/xả VinFast A9
> Phạm vi: lib_aux.so · librly.so · librip.so · libled.so · libkaf.so
> Tác giả: subagent `re-aux` (module aux/relay/led)
> Công cụ: arm-none-eabi-nm/-objdump (`-C`), strings. Target: ELF32 ARM (Cortex-A, Linux), không strip, còn symbol C++.

## Tổng quan chung
- Cả 5 `.so` đều là **shared library Linux ARM 32-bit** (ELF32, machine ARM, không phải firmware bare-metal).
- Toolchain: `GNU Toolchain for A-profile 9.2-2019.12 (arm-9.10)` — tức chạy trên **Cortex-A (Linux)**, khớp tên firmware `CDC-MP157` (STM32MP157 A7+M4).
- App chủ tên process **`battery_detect`** (đường build `/GitLab/battery_detect/...`); đây là hệ máy **kiểm tra/dò cell pin (battery detection/formation)** — không chỉ sạc/xả thuần.
- Các module aux/relay/led đều nói chuyện với **M4 coprocessor hoặc bo con qua UART/serial 485 hoặc RPMsg**, frame dùng header magic **`7E 40`** + CRC-16.

---

## 1. `lib_aux.so` (2.9 MB) — module AUX (I/O phụ trợ)

### Chức năng
Quản lý **toàn bộ I/O phụ trợ của tủ đo pin**: điện áp cell, nhiệt độ, áp suất (Pres), hành trình/độ dịch chuyển (Rang), xi-lanh khí nén (Cylin), contactor (Cont), relay, trạng thái node, cân/trọng lượng (Weight) và pin/cell (Battery).

### Giao thức / đường truyền
- **CAN** thông qua **RPMsg tới lõi M4**: mở các thiết bị `/dev/ttyRPMSG1` … `/dev/ttyRPMSG5` (chuỗi `Aux tty RPMESG OK`, `Error opening ttyRPMSG%d`). Tức lớp A7 không chạm CAN trực tiếp mà gửi frame qua RPMsg cho M4.
- **485/Modbus RTU** qua `aux::SerialHandle`/`aux::Serial` + `aux::ModbusFrame` (CRC-16, bảng `aux::CrcHiTable`/`CrcLoTable`).
- Hàm `copro_openTtyRpmsg/readTtyRpmsg/writeTtyRpmsg/clearTtyRpmsg` xác nhận kênh **co-processor (M4)**.

### Class/hàm chính
- `aux::AuxHandler` — facade: `open/close`, `getAnalog(ch, type, …)`, `getStatus`, `setting/settingMulti`, `getComprehensive`, `getFault`, `getProtectValue`, `deviceUpdate`, `removeCell`, `getVersion`, `set*Data(...)`.
- `aux::CanHandler` — xử lý CAN: `process(CanFrame*)`, `send(CanFrame*)`, `sendLifeFrame()` (heartbeat), `setRelay/readRelay/relayControl`, `setCont/readCont/contControl`, `setPres/readPres`, `setRang/readRang`, `setCylin/readCylin/cylinControl`, `setTemp/readTemp`, `setVol/readVol`, `setWeight`, `*Calibration`, `check*Disconnect`, `calcChannelExtremumValue`.
  - 2 biến toàn cục `aux::CanHandler::auxVoltage`, `aux::CanHandler::auxTemperature`.
- Các lớp dữ liệu `aux::ContData`, `PresData`, `RangData`, `CylinData`, `RelayData`, `NodeData`, `AuxData`, `WeightData` + `BatteryData` (mỗi lớp có cặp hằng hiệu chỉnh `OFFET_0_5N/P`, `OFFET_0_0000005N/P` = hệ số scale analog).
- `aux::AuxiliaryCfg` — đọc/ghi cấu hình kênh từ **file Excel `.xls`** (`aux::CExcelCtrl`), hàm `read*CellCfg`, `calc*OfChannel`, `write*CfgExcel`, `removeCell`.
- `aux::ModbusFrame` — đóng/gỡ frame Modbus RTU (`pack/unpack`, `getAddress/getFunction/getCrc/getData`).
- `aux::Update` — nạp firmware qua CAN/RPMsg (`sendHandShaking/sendErase/sendProgram/sendDecryption/sendReboot`, `readHexLine`, `receiveProcess`).
- `aux::PassthroughData/PassthroughHandle` — chuyển tiếp CAN frame (passthrough).
- `aux::StoreCrossHandle` — trạng thái kênh "store cross" (chuyển mạch chéo).

### Cấu trúc CanFrame (quan trọng)
Từ `aux::Can::send` (`0x23b6c`) và các hàm dựng frame:
```
CanFrame (đệm ~0x60C byte):
  offset 0..3   : reserved (bỏ trống)
  offset 4..7   : 32-bit CAN ID (lưu đảo byte, rev trước khi gửi)
  offset 8..15  : 8 byte dữ liệu
  offset 0x608  : DLC (1..8)
```
**ID CAN 29-bit được chia 4 byte**: `[board 0x18][function][subtype][channel]`.
- `frame[4] = 0x18` — địa chỉ node/board (AUX) cố định.
- `frame[5]` — mã function/loại message (đáp ứng: `0x40`=version, `0x42`=node flag, `0x43`=aux over-vol fault, `0x44`=SW vol limit, `0x45`=HW vol limit, `0x46`=HW over-vol fault, `0x47`=SW over-vol fault, `0x48`=state info, `0x49`=pressure sensor info, `0x4A`=store-cross state, `0x4C`=relay data, `0x93/0x94/0x95`=RT table state/name/type; lệnh ghi relay dùng `0x75`).
- `frame[6]` — sub-type (`0x12`=18 update, `0xF4/0xFF`).
- `frame[7]` — channel/nhóm (dải `0x40–0xF0`: vol/temp/pres/rang; `0xA0+ch` cho cont/relay/cylin, phân biệt bằng `frame[9]` = 9/10/7).

### Phát hiện relay (RelayData)
- `readRelay` (`0x20930`): nhận 20 relay (loop `cmp r4, #20`) dạng **bit-packed** từ `frame[10]` trở đi; mỗi bit → `setRelay(ch, bit)`. Channel = `frame[7] - 0xA0`.
- `relayControl(ch, val, type)` → `sendRelayCalibration(ch, type, value)` dựng frame 8 byte: `frame[4]=0x18, frame[5]=0x75, frame[6]=(ch/10)-96, frame[7]=0xF4, frame[8..9]=0x0A00, frame[10]=…, frame[11]=value`, DLC=8.
- Cấu hình relay nằm ở `../conf-dcdc/RelayCfg.xls` (BSS toàn cục `RelayCfg` @ `0x6a79c`; stride mỗi kênh **0x284 byte**).

### File cấu hình/dữ liệu (chuỗi thật)
- `../conf-dcdc/AuxCfg.xls`, `PresCfg.xls`, `RangCfg.xls`, `ContCfg.xls`, `CylinCfg.xls`, `RelayCfg.xls` (+ `TempCfg`, `WeightCfg`).
- Log: `../log/xj_RTTable.csv` (bảng R-T NTC), `../log/xj_Shift.csv`.
- Debug: `TempCfg.BmsCellNum`, `PresCfg.ChannelNum`, `RangCfg.ChannelNum`, `CylinCfg.ChannelNum`, `ContCfg.ChannelNum`, `WeightCfg.ChannelNum`; khái niệm `cell`/`board` (`board=%d,cellId=%d,cell=%lf`, `removeCell`, `setCellNum`, `calcBatterysOfChannel`, "share temp" BMS).

---

## 2. `librly.so` (506 KB) — module relay (`rly::Relay`)

### Chức năng
Điều khiển **relay/công tắc** qua **serial 485** (`/dev/ttySTM5`) và hỗ trợ **CAN** (`/dev/can%d`), kèm cấu hình **DBC** và nạp firmware.

### Class/hàm chính
- `rly::Relay` — wrapper mỏng: giữ con trỏ `Control*` tại offset +4; `open/close/setOutput/getOutput/getInput/getVersion` đều ủy quyền cho `rly::Control`.
- `rly::Control` — lõi: `setOutput(ch,val)` dựng frame gửi serial; `readData()` parse phản hồi; `realtimeThread` (thread SCHED_FIFO, `syscall 224` = sched_setattr); `getCheckSum` (CRC-16).
- `rly::SerialHandle` — thread comm (`commListen/commThread`), `unpackData`, `setCtrlCmd(ControlCommand*)`, `setDbcConfig`, `startSendCtrlCmd/stopSendCtrlCmd`, `getSendCanCmdState/setSendCanCmdState` (có cả đường **CAN command**).
- `rly::DbcConfig` — đọc/ghi **DBC** (CAN database): `sendDbcData/receiveData/dbcConfigOk/dbcClearConfig/getDbcHeader/setDbcHeader/getDbcGuid/getDbcBaudrate`.
- `rly::ModbusFrame` (CRC-16), `rly::Can`, `rly::Serial`, `rly::Update`, `rly::DateTime`.
- Hỗ trợ file cấu hình ini (`ini_config_*`, `config_btree_*`).

### Cách app đóng/mở relay (đã đọc disasm `rly::Control::setOutput` @ `0x82f0`)
1. `setOutput(channel, value)` → đọc trạng thái cấu hình `[this + channel*2]` (int16; nếu == -1 → kênh không dùng, bỏ qua).
2. In log `setOutput:%d %d`.
3. Dựng frame **14 byte** gửi qua `rly::Serial::send`:
```
[0..1]  = 7E 40          (header magic)
[2..3]  = 00 01
[4..5]  = 00 08
[6..7]  = 00 10          (function 0x10 = write single output)
[8..9]  = channel (big-endian uint16)
[10..11]= value  (big-endian uint16)
[12..13]= CRC-16 (big-endian, tính trên 12 byte đầu)
```
4. Đặt trạng thái `[this + channel + 60] = 100` (chờ ack), `select()` 10 s.

### Phản hồi (đọc disasm `rly::Control::readData` @ `0x8398`)
- Nhận frame header `7E 40`; `function` = `0x10` (ack đơn, set `[this+ch+40]=100`, xóa `[this+ch+60]`) hoặc `0x20` (nhiều giá trị relay: đọc `relayIndex`, `count`, mỗi giá trị 2 byte BE lưu vào mảng input `[this + idx*2]`).
- Bố cục `rly::Control`: offset 0 = input[] (int16), +40 = ack[], +60 = output state[], +84 = `Serial*`, +88/89 = flag chạy/dừng thread, +96 = config.

### Ánh xạ relay (C1/R1/BMS+/KL15)
- **KHÔNG có trong `.so`** (không có chuỗi `KL15/BMS/C1/R1`). Các relay chỉ được đánh số kênh (input/output theo index).
- → Ánh xạ tên vật lý nằm ở **app chính `battery_detect`** hoặc trong **DBC/cấu hình relay** (hàm `DbcConfig` gợi ý mapping relay↔tín hiệu CAN nằm trong file DBC), không phải trong `librly.so`.
- Số relay: mảng input/output đánh index từ 1 (destructor xóa 15 halfword `[this+2..+30]` → cỡ ~15–16 kênh).

---

## 3. `librip.so` (129 KB) — module RIP = **Ripple** (đo gợn sóng)

### Chức năng
**Đo ripple (gợn sóng) dòng điện + nhiệt độ** qua CAN — không phải "relay interface protocol". Class `rip::Ripple` (wrapper) + `rip::Control` (lõi CAN).

### Bằng chứng
- Chuỗi build: `/GitLab/battery_detect/Ripple`, file nguồn `ripple.cpp/ripple.h`.
- API: `setStart(ch, mode, type, double curr, double temp)`, `setConfig(ch, configType(0..5), double value)`, `getAnalog(ch, …)`, `CsetCurr`, `CsetGetTem/CsetSetTem`, `CreportCur` (report current), `CreportTem` (report temperature), `getStartResult/getConfigResult`, `heartBeat`, `checkConnectState`, `initAnalogData`.
- **8 kênh** (loop khởi tạo `initAnalogData` 1..8 trong `Control()`); mỗi kênh 5 giá trị analog double (lưu `[ch*40 + 208..240]`).

### Giao thức CAN (đọc `rip::Control::process` @ `0x29dc`, `setStart` @ `0x2c50`)
- Dùng `rip::Can` (socketCAN), frame tự xây trong object.
- `setStart`: đặt CAN ID (`[this+0x250]`, AND `0xE3`, OR `0x1000|0x8`), `frame[2]=0xF0`, `frame[3]=ch+15`, `frame[4]=mode`, `frame[5]=type`, `frame[6..7]=current` (int16), `frame[8..9]=temp` (int16), DLC=8.
- `setConfig`: tương tự tại `[this+0x858]` (OR `0x1100|0x8`), `frame[3]=ch+15`, `frame[4]=configType`, `frame[5]=1`, `frame[6..7]=value` (int16×…), DLC=8.
- Nhận: `frame[3] > 0xEF` mới xử lý; `frame[2]=channel` (trừ 16), `frame[1]` = function: `0x10`=start result, `0x11`=config result, `0x20`=analog report (5 trường, trong đó 1 trường /1000.0).

---

## 4. `libled.so` (112 KB) — module LED (đèn + còi)

### Chức năng
Điều khiển **bo LED hiển thị + còi/giọng nói** qua **serial 485 `/dev/ttySTM3`**. Class `node::LedNode` (wrapper) + `node::Control` (lõi serial) + `node::Serial`.

### Bằng chứng
- `open serial /dev/ttySTM3 baudrate=%d`; build `/GitLab/battery_detect/LedNode` (`led_node.cpp`).
- API: `setAdress(addr)`, `setChannelNumber(n)`, `setChannelStatus(ch, status)`, `setFinishState(ch, state)`, `setAcAlarm(on)` (alarm nguồn AC), `setSystemAlarm(on)` (alarm hệ thống), `setFinishNote(on)` (chuông báo hoàn tất), `setNoVoice(on)` (tắt giọng nói), `process()`, `realtimeThread()`.
- Chuỗi gợi ý: `voice`, `note`, `alarm`, `led_node`.

### Cơ chế điều khiển (đọc `node::Control::process` @ `0x24c4`)
- Điều khiển **còi/voice bằng GPIO**: chạy lệnh hệ thống `system("gpioset gpiochip2 6=1")` / `system("gpioset gpiochip2 6=0")` (GPIO2.6 = enable còi/mô-đun voice).
- Giao tiếp 485 frame `7E 40 <addr> <data...> <CRC-16>`; máy trạng thái nhận: chờ `0x7E` → `0x40` → byte địa chỉ → CRC hi/lo.
- Cấu trúc `node::Control`: +0 = `Serial*`, +12 = state machine, +18 = địa chỉ (address), +19 = CRC, +21 = systemAlarm, +25 = acAlarm, +29 = noVoice, +30 = finishNote, +31 = channel status[], +32 = finish state[].
- Chuỗi `ps -T | grep battery_detect | awk '{print $1}'` (quản lý thread app) + tên process `battery_detect`.

---

## 5. `libkaf.so` (533 KB) — Kafka client

### Chức năng
Producer **Kafka** (librdkafka++ / `librdkafka++.so.1`) gửi **dữ liệu lịch sử (hisdata)** lên broker; có buffer ra file khi mất kết nối và flush khi mất điện (brownout).

### Class/hàm chính
- `kaf::Kafka` — `open/close`, `send(int)`, `update(string*,string*)`, `getConfig/setConfig`, `loadKafkaConfig/saveKafkaConfig`, `readHisdataFile/writeHisdataFile/writeDataFile`, `kafkaThread`, `Brownout`.
- `kaf::kafDeliveryReportCb` — callback delivery report (kế thừa `RdKafka::DeliveryReportCb`), `dr_cb`.
- `kaf::UpdateData` (deque hàng đợi), `kaf::SystemLog` (shared memory `shmLogId/shmCanId/shmCfgId`, `print`, `addCanFrame`), `kaf::Method`.

### Topic & config (chuỗi thật trong binary)
- **Topic KHÔNG hardcode "hisdata"** mà cấu hình động; mặc định **`mid_data_test`** (chuỗi `loadKafkaConfig topic %d %s %s`, default ở cạnh `172.16.2.240:9030`).
- Broker mặc định: **`172.16.2.240:9030`**.
- File cấu hình: **`../conf/kafkaconfig.dat`** (key `brokers`, `topic`, `Enable`).
- Các key Kafka: `bootstrap.servers`, `request.required.acks`, `message.send.max.retries`, `enable.idempotence`, `serializer.class=ProtobufSerializer.class`, `producer.type`, `transactional.id=librdkafka_transactions`, `transaction.timeout.ms=60000`, `dr_cb`.
- **Producer + transaction** (init/begin/commit_transaction) — gửi theo giao dịch.
- Buffer dữ liệu lịch sử: **`../log/kafkaHisdata_0000.dat` / `kafkaHisdata_%04d.dat` / `kafkaHisdata_0001.dat`** (ghi/đọc lại khi kết nối lại).
- "hisdata" là **tên file buffer/khái niệm dữ liệu lịch sử**, không phải tên topic cố định.

---

## Tóm tắt nhanh
| File | Ý nghĩa | Đường truyền | Điểm nổi bật |
|---|---|---|---|
| lib_aux.so | I/O phụ trợ tủ đo pin (cell V/T/áp-suất/hành-trình/xi-lanh/contactor/relay/cân) | CAN qua RPMsg M4 (`/dev/ttyRPMSG1-5`) + Modbus 485 | CanFrame 29-bit = `[0x18][func][sub][chan]`; 20 relay bit-packed; cấu hình `.xls` trong `../conf-dcdc/` |
| librly.so | Điều khiển relay/công tắc | Serial 485 `/dev/ttySTM5` + CAN `/dev/can%d` | Frame `7E 40 … 00 10 …` + CRC-16; mapping tên C1/R1/BMS+/KL15 **nằm ngoài .so** (app/DBC) |
| librip.so | Đo **ripple** dòng + nhiệt độ | CAN socket | 8 kênh; start/config/analog; "RIP" = ripple |
| libled.so | LED hiển thị + còi/voice | Serial 485 `/dev/ttySTM3` | Còi qua `gpioset gpiochip2 6=1/0`; frame `7E 40` |
| libkaf.so | Producer Kafka (lịch sử dữ liệu) | TCP (librdkafka) | Topic mặc định `mid_data_test`, broker `172.16.2.240:9030`, config `kafkaconfig.dat`, buffer `kafkaHisdata_*.dat`, transactional |

## Lưu ý giới hạn
- Không có DWARF debug info đầy đủ (chỉ có symtab) nên các `struct` (AuxSet_tag, RelaySet_tag, ContSet_tag…) được suy từ offset disassembly, không phải định nghĩa chính xác từng field.
- Ánh xạ tên relay vật lý (C1/R1/BMS+/KL15) và giá trị ID CAN chuẩn cần đối chiếu thêm ở **app `battery_detect`** và **file DBC** (thuộc phạm vi agent khác: re-modules / re-protocol).
