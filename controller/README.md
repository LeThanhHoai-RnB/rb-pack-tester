# rb-controller — App điều khiển trung tâm (Linux SBC) — CLEAN-ROOM (Red-Blue)

Bộ não trạm test: đọc BMS từ module cầu qua SPI, chạy **step engine** (CC/CV/CP/REST/LOOP) với **cổng vào bước an toàn**, điều khiển nguồn/relay, an toàn EPO, phục vụ host PC.

## Điểm cốt lõi — cổng vào bước (bài học E52 của A9)
`step_engine` không vào step ngay. Trình tự bắt buộc (sửa đúng cái A9/rnbc thiếu → E52):
```
WAKE_BMS   : đóng BMS+ rồi KL15 (đánh thức BMS)   ← bước A9 hay thiếu
WAIT_BMS   : chờ BMS online + signal hợp lệ + HV ready
             → quá hạn: LỖI CÓ MÃ RÕ (ERR_BMS_TIMEOUT / ERR_HV_NOT_READY)
               thay cho "E52" mờ mịt
PRECHARGE  : đóng R1, chờ |Vpack-Vout| ≤ ngưỡng
CLOSE_MAIN : đóng contactor C1, kiểm aux phản hồi
RUN        : chạy step + bảo vệ (OV/OT/mất BMS)
...        : step kế / LOOP / SAFE_STOP (fail-safe mở contactor)
```
Mọi lỗi → **fail-safe**: tắt nguồn + mở contactor + raise alarm có mã.

## An toàn — safety supervisor (ƯU TIÊN CAO NHẤT)
`safety_supervisor.c` chạy **mỗi tick TRƯỚC step engine**, giám sát độc lập:
- **E‑STOP, cửa tủ (interlock), cầu chì, IMD cách điện** (warn<500kΩ / trip<100kΩ), **OV/OC/OT phần cứng/kênh**, và **phát hiện contactor dính/hàn** (lệnh mở nhưng aux còn đóng > 500ms).
- Phân mức **NORMAL / WARNING / TRIPPED**; khi **TRIP → cưỡng bức mọi kênh về an toàn** (mở contactor + tắt nguồn) + **latch** + yêu cầu **ack** (một số lỗi cần reset tay: EPO/weld/IMD/watchdog).
- `main.c` chỉ cho step engine chạy khi `safety_ok_to_run()` = NORMAL; không thì abort mọi kênh.
- Unit‑test `test/test_safety.c` (7 nhóm) + **cross‑check dotnet 19/19 PASS**.
- ⚠️ Đây là lớp phần mềm; **E‑STOP còn 1 đường CẮT NGUỒN CỨNG độc lập phần mềm** (phần cứng).
- Đọc tín hiệu: `safety_io.c` (GPIO door/fuse/IMD; OV/OC/OT + IMD analog/Modbus = TODO theo mạch).

## Tích hợp DBC pack đầy đủ (CCL/DCL + Isolation)
Controller đọc **signal đầy đủ** theo `pack_sig.h` (firmware phải build `dbc_pack_sample.c`):
- **CCL/DCL → kẹp dòng:** `step_engine` kẹp setpoint dòng theo giới hạn BMS (`bms_clamp_current`): sạc ≤ CCL, xả ≤ DCL; CV kẹp trần dòng theo CCL. (Cross‑check dotnet 6/6 PASS.)
- **IsolationResistance → safety:** `main.c` đưa điện trở cách điện BMS (min các kênh) vào `safety_sup` thay IMD GPIO → trip khi cách điện tụt.
- **ChargeAllowed/DischargeAllowed:** đã đọc vào `bms_state` (sẵn để thêm vào cổng vào bước theo hướng test).

## File
```
inc/bms_model.h     # trạng thái BMS (+ccl/dcl/iso/allow) + bms_clamp_current()
inc/safety_supervisor.h # fault SM + interlock + weld detect | inc/safety_io.h
inc/control_hal.h   # giao diện relay/power/safety (tách để test)
inc/step_engine.h   # state machine + mã lỗi
inc/spi_bridge.h    # đọc khung SPI từ module cầu
inc/host_proto.h    # giao thức TCP host<->controller
src/step_engine.c   # (OS-free) — compile sạch Cortex-M4
src/spi_bridge.c    # parse (OS-free) + spidev (Linux)
src/main.c          # vòng điều khiển 10ms (Linux) + HAL stub
test/test_step.c    # unit-test: 3 kịch bản (BMS timeout / happy path / EPO)
```

## Chạy test (PC, chứng minh cổng vào bước)
```bash
cd controller
gcc -Iinc -I../firmware-bridge/inc src/step_engine.c test/test_step.c -o test_step
./test_step     # kỳ vọng: == PASS ==
# hoặc: cmake -S . -B build && cmake --build build && ctest --test-dir build
```
Test chứng minh: (1) BMS offline → đã đóng BMS+/KL15 rồi báo **ERR_BMS_TIMEOUT** + contactor mở; (2) BMS ready → chạy CC tới cutoff → DONE; (3) EPO → dừng khẩn tức thì.

## Build trên SBC (Linux)
```bash
cmake -S . -B build && cmake --build build
./build/rb_controller /dev/spidev0.0
```
(Controller là **SPI master**; module cầu là slave. Khớp `spi_proto.h`.)

## Host server (ĐÃ hiện thực)
`host_server.c`: TCP cổng 7001 — accept host, parse `HT_LOAD_PROFILE`/`HT_START`/`HT_STOP`,
stream `HT_TELEMETRY` 10Hz. Parser wire (`wire_parse_profile`) là OS-free + có unit-test
`test/test_wire.c` (khớp đúng `proto.py` của host). `main.c` đã nối: nạp profile từ host,
start/stop engine, broadcast telemetry mỗi 100ms.

### Demo host↔controller (khi build trên Linux)
```bash
# cửa sổ 1: controller (SBC/Linux)
./build/rb_controller /dev/spidev0.0
# cửa sổ 2: host (PC)
python -m rb_host.host --controller <IP> --ch 0
python -m rb_host.dashboard
```

## HAL driver phần cứng (ĐÃ hiện thực — dùng API kernel, KHÔNG cần thư viện ngoài)
- **`relay_ctrl.c`** — relay/contactor/BMS+/KL15 qua **GPIO character-device** (`/dev/gpiochipN`); đọc aux phản hồi contactor.
- **`power_ctrl.c`** — **AC/DC: Modbus-RTU/RS485** (termios) + **DC/DC: SocketCAN** (gửi setpoint, nhận đo về, cache).
- **`safety.c`** — đọc **EPO** qua GPIO + raise alarm. ⚠️ đây là lớp phần mềm; **đường cắt nguồn CỨNG phải độc lập phần mềm** (phần cứng tự ngắt).
- **`gpio_util.c`** — helper GPIO chardev dùng chung.
- `main.c` tự dùng driver thật khi chạy trên Linux (fallback stub nếu init lỗi).

### ⚙️ Chỉ cần ĐIỀN `inc/hw_config.h` theo phần cứng của anh:
- chân GPIO {chip,line} cho C1/R1/BMS+/KL15 + input phản hồi mỗi kênh; chân EPO.
- cổng RS485 (`/dev/ttySx`, baud) + **địa chỉ Modbus** + **thanh ghi** VSET/ISET/ONOFF/VMEAS/IMEAS theo datasheet module.
- interface CAN (`can1`) + **CAN-ID** lệnh/đo của DC/DC + hệ số quy đổi.
- Trước khi chạy: `sudo ip link set can1 up type can bitrate 500000`.

## TODO còn lại
- HAL CubeMX cho firmware module cầu (G4): FDCAN/SPI/USART/strap/IWDG.
- Khớp **thanh ghi/CAN-ID thật** của module nguồn OEM anh chọn vào `hw_config.h`.
- `host_server.c` telemetry đang 10Hz; chỉnh nếu cần.

## Ranh giới: clean-room (code mới, không chép A9), không nạp tủ VinFast vận hành.
