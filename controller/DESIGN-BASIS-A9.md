# CƠ SỞ THIẾT KẾ phần mềm sạc Red-Blue — rút từ khảo sát A9 (CLEAN-ROOM)

> **Clean-room.** Tài liệu này ghi **cơ chế/hành vi** học được từ khảo sát tủ A9 (app Sinexcel `battery_detect`)
> và cách Red-Blue **tự hiện thực lại** trong `controller/`. **KHÔNG** chép code/binary/DBC của Sinexcel/Haosen/VinFast.
> Mọi ngưỡng số dưới đây là **lựa chọn của Red-Blue** (A9 chỉ là tham chiếu hành vi). Bằng chứng gốc: bản dump nội bộ
> (ngoài repo). Cập nhật 30/11/2026.

## 1. Cái học được từ A9 (hành vi, không phải code)
| Chủ đề | Quan sát ở A9 (FACT behavior) | Nguồn |
|---|---|---|
| App điều khiển | `battery_detect` (C++ `aiocharger`), 1 bo MP157 Linux là "não"; module G4 chỉ cầu CAN→SPI | dump `battery_detect` (symbol) |
| **Timeout BMS** | `bmsTimeout = (|now − last_bms_frame| > 4999ms)`; vòng lấy mẫu 5ms | disasm `CanHandler::sampleThread` |
| **Đủ bộ khung** | theo dõi 12 loại khung BMS "đã nhận" (per-message presence) | `setBmsMessageInfo`/`getBmsMessageInfo` |
| **Gate vào bước** | AND(DBC ready, BMS tươi, áp/OCV, nhiệt, relay, brownout) → trượt = alarm → PC gắn nhãn E52 | symbol `isDbcConfigReady/DBLstepStartVoltage/stepStartTemp/getBrownoutState` |
| **Chế độ sạc** | 待机/CV/CC/CP/CR(恒阻)/搁置Rest/**CCCV**/**CPCV** | `interface_CAN.txt` (工作模式) |
| **Tham số bước DC/DC** | V上/下限, I上/下限, P上/下限; 母线启动电压 ~500V (bus module sẵn sàng) | `interface_CAN.txt` [DCDC步骤] |
| **Đa chuẩn BMS** | 3 lớp `BmsPt`, `BmsGb`(GB/T 27930 handshake), `BmsFms` | symbol |
| **Taxonomy alarm** | [DCDC告警]=48, [流程告警]=8 (EPO/系统掉电/干接点断开/急停电压/网络断开/巡检掉线…), DCAC riêng | `interface_CAN/485.txt` |
| **E-STOP 2 đường** | đường tín hiệu→bit56(EPO), đường cắt nguồn cứng→bit60(系统掉电) | hardware + firmware |

## 2. Áp vào code Red-Blue (clean-room re-implementation)
| File | Thay đổi | Tương ứng A9 |
|---|---|---|
| `inc/bms_model.h` | thêm `last_frame_ms`, `msg_present_mask`/`msg_required_mask`, `dbc_ready`; helper `bms_fresh()`, `bms_frames_complete()`; hằng `BMS_FRAME_TIMEOUT_MS=2000` | watchdog tuổi-khung 4999ms + đủ bộ khung + isDbcConfigReady |
| `inc/step_engine.h` | thêm chế độ `STEP_CR/STEP_CCCV/STEP_CPCV`; lỗi `ERR_DBC_NOT_READY/ERR_BMS_WINDOW/ERR_BUS_NOT_READY`; cfg `bms_frame_timeout_ms/require_dbc_ready/start_v_min/max/start_t_max/bus_ready_ms`; ctx `cv_phase` | tập 工作模式 + gate + cửa sổ Start + bus-ready |
| `src/step_engine.c` | `CS_WAIT_BMS` = AND(ready, fresh, complete, dbc, cửa sổ áp/nhiệt) với **phân loại lỗi rõ**; `CS_CLOSE_MAIN` thêm tiền-đk **bus_ready** (母线启动电压); setpoint + done-logic cho CR/CCCV/CPCV (chuyển pha CV) | gate đầy đủ + bus-ready + CCCV |
| `inc/control_hal.h` | `power_hal_t` thêm `bus_ready(ch)` (tùy chọn) + mode `'R'` | 母线启动电压, hằng trở |
| `inc/safety_supervisor.h` + `.c` | thêm mã **mức-quy-trình**: `SF_SYS_POWER_LOSS/SF_DRYCONTACT/SF_ESTOP_VOLT/SF_NETWORK_DOWN/SF_INSPECT_OFFLINE` + tên | taxonomy [流程告警] |
| `src/step_engine.c` (CS_PRECHARGE) | **check ĐẤU NGƯỢC CỰC**: nếu `|Vpack|` và `|Vout|` ≥ `rev_v_min` mà trái dấu → `ERR_REVERSE_POLARITY`; cfg `rev_v_min=10V` | A9 `checkCrossedProtect` |
| `test/test_step.c` | cập nhật gate mới + kịch bản: **S4 DBC-not-ready**, **S5 CCCV→DONE**, **S6 ngược cực→ERR_REVERSE_POLARITY** | — |

**Khác biệt chủ đích với A9:** Red-Blue chọn `BMS_FRAME_TIMEOUT_MS = 2000ms` (A9 ~4999ms) — chặt hơn; và **mã lỗi phân loại RÕ** thay cho một nhãn "E52/工步启动超时" mờ (BMS_TIMEOUT / DBC_NOT_READY / HV_NOT_READY / BMS_WINDOW / BUS_NOT_READY).

## 3. Xác minh
- Compile-verify ARM (`arm-none-eabi-gcc -c`) toàn bộ controller: **PASS**.
- Cross-check logic bằng C# (port độc lập, 6 kịch bản): **PASS** (`scratchpad/xcheck`), gồm gate mới + CCCV + đấu ngược cực.
- Chạy `test_step` native (gcc PC) để xác nhận cuối — theo `BUILD-TEST.md` (máy khảo sát không có gcc native).

## 3b. Gate trong `libmodbus.so` — ĐÃ DỊCH NGƯỢC (30/11, từ dump DeepSeek)
`modbus::BtProcess` / `BtProcessHandler` trong `libmodbus.so`:
- **`checkBmsConnect()`** (0x53d88): trả **false nếu BẤT KỲ kênh CAN bound nào có `DbcHandler::getStatus()==1`** (= offline). → gate BMS/DBC-online **per-kênh**. `getStatus==1` do firmware set sau timeout khung ~5s (khớp `bmsTimeout` ở §1). Red-Blue mô hình bằng `bms_frames_complete` (`msg_required_mask`) + `bms_fresh`.
- **`isDbcConfigReady(can)`** (0x84340): trả **false nếu `can` đang bị 1 BtProcess ở state==1 (đang chạy) chiếm** → kiểm **tài nguyên kênh rảnh**, không phải timeout. (Red-Blue: step_engine chỉ chạy 1 process/kênh nên tương đương.)
- **`checkCrossedProtect()`** (0x5a9b0): **bảo vệ đấu CHÉO/NGƯỢC CỰC** lúc start (processState!=1): nếu `|Vout| ≥ deviceInfo.crossedVolLower` và lệch baseline > `deviceInfo.crossedProtectVol` → `crossedProtect=true` + **process alarm #8**. Ngưỡng là **config thiết bị**, không hardcode. → Red-Blue thêm `ERR_REVERSE_POLARITY` + `rev_v_min` (xem bảng §2).
- **`startPreparation(first)`** (0x5a484): init mốc thời gian + `stepStartVoltage = batteryVoltage` (chốt OCV đầu bước). Không có timeout số ở đây.
- Alarm qua `BtProcessAlarm::setProcessAlarm(ch, idx)` (idx 8=đấu chéo, 1=流程保护…). → khớp taxonomy `[流程告警]`.
→ **Kết luận:** không có hằng "timeout bước" riêng trong libmodbus; E52 = tổ hợp (BMS offline theo timeout khung 5s ở firmware/battery_detect) + handshake lệnh CAN chưa xong. Gate áp = **đấu-ngược/đấu-chéo** (config), không phải ngưỡng áp tối thiểu cứng.

## 4. Còn mở (đào tiếp khi có file)
1. Ngưỡng áp/OCV/nhiệt Start mặc định theo kênh: trong `btstep00X.dat` (mã hoá) + `BtsdaConfig.db` phía PC.
3. Wiring tín hiệu [流程告警] vào `safety_input_t` (hiện mới thêm mã + tên).
4. Chọn chuẩn BMS cho pack đích (BmsPt/BmsGb/BmsFms) → lớp giải mã tương ứng.

## 5. Ranh giới (tuyệt đối)
- Không chép verbatim code/DBC/binary Sinexcel/Haosen/VinFast vào repo/sản phẩm. Bản dump chỉ là tài liệu học, ngoài repo.
- Không nạp firmware lên tủ VinFast vận hành.
