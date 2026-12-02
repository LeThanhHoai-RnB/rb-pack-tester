# BUILD & TEST — rb-pack-tester (CLEAN-ROOM, Red-Blue)

Hướng dẫn build + chạy test từng tầng. Có thể kiểm phần lớn **trên PC, không cần phần cứng**.

> ✅ **Đã cross-check logic lõi:** DBC decode (5 signal) + step-engine gate (3 kịch bản) được port sang C# chạy độc lập → `== PASS ==`; quá trình này đã **bắt + sửa 1 bug phân loại mã lỗi** (WAIT_BMS: BMS offline giờ báo đúng `ERR_BMS_TIMEOUT`). Các số "kỳ vọng" dưới đây là từ kết quả thật đó.

## 0. Cần cài (theo việc muốn chạy)
| Để chạy | Cần |
|---|---|
| Unit-test C (test_dbc/step/wire) | **gcc native**: Windows → MSYS2/MinGW-w64, hoặc Linux/WSL. (KHÔNG dùng arm-none-eabi cho test PC) |
| App host + dashboard | **Python 3.8+ thật** (python.org / apt — KHÔNG dùng python Store của Windows) |
| App controller đầy đủ | **Linux** (spidev/socketcan/gpio) + CMake, build trên SBC |
| Firmware module cầu | STM32CubeIDE (hoặc arm-none-eabi + CubeMX) |
| BMS sim phát thật | `pip install python-can` + 1 giao tiếp CAN-FD |

## 1. Test tầng 1 — engine giải DBC (PC, native gcc)
```bash
cd firmware-bridge/test
gcc -I../inc ../src/dbc_decode.c ../src/dbc_table_example.c test_dbc.c -lm -o test_dbc
./test_dbc
```
Kỳ vọng: `PackVoltage=700 … PackCurrent=-50 … MinCellmV=3600` → `== PASS ==`.

## 2. Test tầng 2 — step engine + wire profile (PC, native gcc)
```bash
cd controller
gcc -Iinc -I../firmware-bridge/inc src/step_engine.c test/test_step.c -o test_step && ./test_step
gcc -Iinc -I../firmware-bridge/inc src/host_server.c src/step_engine.c test/test_wire.c -o test_wire && ./test_wire
```
Kỳ vọng `test_step` (6 kịch bản): S1 đóng BMS+/KL15 rồi `ERR_BMS_TIMEOUT` + contactor mở; S2 tới RUN→DONE; S3 EPO→ERROR; **S4 DBC chưa sẵn sàng → `ERR_DBC_NOT_READY`**; **S5 CCCV (CC→CV) → DONE**; **S6 đấu ngược cực → `ERR_REVERSE_POLARITY`** → `== PASS ==`.
> Gate vào bước mở rộng theo khảo sát A9 (DBC-ready + tuổi-khung BMS + cửa sổ áp/nhiệt Start + bus-ready) và chế độ CR/CCCV/CPCV — xem `controller/DESIGN-BASIS-A9.md`. Logic mới đã **cross-check C# → PASS** (gồm S4/S5).
Kỳ vọng `test_wire`: `== PASS ==` (định dạng profile khớp host).

Hoặc bằng CMake (chạy cả 2 test):
```bash
cd controller && cmake -S . -B build && cmake --build build && ctest --test-dir build --output-on-failure
```

## 3. Test tầng 3 — host + DB + dashboard (PC, Python, KHÔNG cần controller)
```bash
cd host
python -m rb_host.db                       # self-test DB -> in "OK"
python -m rb_host.host --demo --db rb_tester.db   # sinh 1 run giả, log DB
python -m rb_host.dashboard --db rb_tester.db     # mở http://localhost:8080
```
Kỳ vọng: host in trạng thái WAKE→…→DONE; dashboard hiện bảng run + bấm vào thấy đường cong V/I.

## 4. Build controller đầy đủ (trên SBC Linux)
```bash
# điền inc/hw_config.h theo phần cứng trước
sudo ip link set can1 up type can bitrate 500000     # cho DC/DC
cd controller && cmake -S . -B build && cmake --build build
./build/rb_controller /dev/spidev0.0
```

## 5. Firmware module cầu (STM32CubeIDE)
Theo `firmware-bridge/cubemx-config.md`: tạo project G4, set FDCAN/SPI/USART/strap/IWDG,
thả `firmware-bridge/src/*.c` + `inc/`, gọi `hal_glue_start()`/`hal_glue_service()`, nạp.

## 6. Bench end-to-end (điện áp thấp, an toàn)
```
PC: python tools/bms_sim.py --interface <pcan|socketcan> --channel <...>
        │ CAN-FD
   [module cầu G4] ── SPI ── [SBC: ./rb_controller]
                                     │ TCP
   PC: python -m rb_host.host --controller <IP-SBC>
       python -m rb_host.dashboard
```
Thứ tự an toàn: chứng minh CAN-FD→DBC→SPI→controller→host TRƯỚC, rồi mới thêm nguồn/pack HV (xem spec §D).

---
## Ghi chú trung thực
- Máy khảo sát chỉ có arm-none-eabi + dotnet (không gcc native/Python) nên: **phần C đã compile‑verify cho ARM**, **logic lõi cross‑check bằng C# → PASS**, nhưng **chưa chạy trực tiếp** test_dbc/step/wire (OS-free) và app Linux/Python tại đó. Anh chạy mục 1–3 trên PC để xác nhận cuối.
