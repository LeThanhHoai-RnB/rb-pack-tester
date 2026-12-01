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
| `inc/safety_supervisor.h` + `.c` | thêm mã **mức-quy-trình** + **WIRING đánh giá**: input `sys_power_loss/drycontact_open/estop_voltage/network_down/inspection_offline` → TRIP; HARD cần reset tay, comms tự phục hồi | taxonomy [流程告警] |
| `src/step_engine.c` (CS_PRECHARGE) | **check ĐẤU NGƯỢC CỰC**: nếu `|Vpack|` và `|Vout|` ≥ `rev_v_min` mà trái dấu → `ERR_REVERSE_POLARITY`; cfg `rev_v_min=10V` | A9 `checkCrossedProtect` |
| `test/test_step.c` | cập nhật gate mới + kịch bản: **S4 DBC-not-ready**, **S5 CCCV→DONE**, **S6 ngược cực→ERR_REVERSE_POLARITY** | — |

**Khác biệt chủ đích với A9:** Red-Blue chọn `BMS_FRAME_TIMEOUT_MS = 2000ms` (A9 ~4999ms) — chặt hơn; và **mã lỗi phân loại RÕ** thay cho một nhãn "E52/工步启动超时" mờ (BMS_TIMEOUT / DBC_NOT_READY / HV_NOT_READY / BMS_WINDOW / BUS_NOT_READY).

## 3. Xác minh
- Compile-verify ARM (`arm-none-eabi-gcc -c`) toàn bộ controller: **PASS**.
- Cross-check logic bằng C# (port độc lập, 6 kịch bản): **PASS** (`scratchpad/xcheck`), gồm gate mới + CCCV + đấu ngược cực.
- `test_safety` thêm kịch bản [流程告警] (mất nguồn=HARD reset tay; mạng đứt=comms tự phục hồi) — compile-verify ARM PASS.
- `bms_gbt` (GB/T FSM): compile-verify ARM PASS; **cross-check C# 3 kịch bản PASS** (handshake đủ→DONE, handshake timeout, charging rx timeout) — cross-check đã bắt+sửa 1 bug (tick đầu không phát khung).
- Chạy `test_step`/`test_safety`/`test_gbt` native (gcc PC) để xác nhận cuối — theo `BUILD-TEST.md` (máy khảo sát không có gcc native).

## 3b. Gate trong `libmodbus.so` — ĐÃ DỊCH NGƯỢC (30/11, từ dump DeepSeek)
`modbus::BtProcess` / `BtProcessHandler` trong `libmodbus.so`:
- **`checkBmsConnect()`** (0x53d88): trả **false nếu BẤT KỲ kênh CAN bound nào có `DbcHandler::getStatus()==1`** (= offline). → gate BMS/DBC-online **per-kênh**. `getStatus==1` do firmware set sau timeout khung ~5s (khớp `bmsTimeout` ở §1). Red-Blue mô hình bằng `bms_frames_complete` (`msg_required_mask`) + `bms_fresh`.
- **`isDbcConfigReady(can)`** (0x84340): trả **false nếu `can` đang bị 1 BtProcess ở state==1 (đang chạy) chiếm** → kiểm **tài nguyên kênh rảnh**, không phải timeout. (Red-Blue: step_engine chỉ chạy 1 process/kênh nên tương đương.)
- **`checkCrossedProtect()`** (0x5a9b0): **bảo vệ đấu CHÉO/NGƯỢC CỰC** lúc start (processState!=1): nếu `|Vout| ≥ deviceInfo.crossedVolLower` và lệch baseline > `deviceInfo.crossedProtectVol` → `crossedProtect=true` + **process alarm #8**. Ngưỡng là **config thiết bị**, không hardcode. → Red-Blue thêm `ERR_REVERSE_POLARITY` + `rev_v_min` (xem bảng §2).
- **`startPreparation(first)`** (0x5a484): init mốc thời gian + `stepStartVoltage = batteryVoltage` (chốt OCV đầu bước). Không có timeout số ở đây.
- Alarm qua `BtProcessAlarm::setProcessAlarm(ch, idx)` (idx 8=đấu chéo, 1=流程保护…). → khớp taxonomy `[流程告警]`.
→ **Kết luận:** không có hằng "timeout bước" riêng trong libmodbus; E52 = tổ hợp (BMS offline theo timeout khung 5s ở firmware/battery_detect) + handshake lệnh CAN chưa xong. Gate áp = **đấu-ngược/đấu-chéo** (config), không phải ngưỡng áp tối thiểu cứng.

## 3c. Chuẩn BMS cho VF3 — ĐÃ CHỐT (từ `battery_detect`)
- `CanHandler::open(port, configFile, bmsType)` — **`bmsType` chọn chuẩn BMS per-kênh** (nạp file cấu hình theo bmsType).
- **`bmsType==1` = GB/T 27930 handshake** (`BmsGb::waitBrm`, chờ BRM/BCP, timeout ~3000ms). `bmsType==2` = chuẩn khác (scale tín hiệu khác). `else` = mặc định.
- **VF3 dùng ma trận CAN-FD 11-bit CUSTOM** (28 ID: 0x125/126/205/209/245/174…, DBC `FY2025_CANCMX…`) — **KHÔNG phải GB/T handshake** ⇒ **bmsType ≠ 1**, đi đường **giải mã theo DBC-matrix** (không state-machine handshake).
- **Red-Blue:** dùng **bộ giải mã DBC generic** (`firmware-bridge/dbc_decode.c`) cho VF3 — đúng hướng. Đường GB/T (handshake BRM/BCP) chỉ cần nếu test pack chuẩn GB/T; để **tùy chọn sau**.
- `btstep00X.dat` = **config PER-TEST** (không phải hằng số firmware): mỗi STEP mang bộ tham số theo bảng `[DCDC步骤量]`=115 (0 V上限,1 V下限,2 I上限,3 I下限,4 P上限,5 P下限,…). Red-Blue nạp các ngưỡng này vào `test_step_t` theo từng profile, không cần "giải mã số cố định".

## 3d. btstep00X.dat — ĐÃ KHẢO SÁT FORMAT + tool trích
- **Là RAW DUMP đối tượng C++** (không phải format trao đổi): record **~2120 byte** (×5/kênh, header 16B magic `56 55 AB AA`), chứa **con trỏ sống** `0xB4B1xxxx` + `std::container` bookkeeping + **IEEE754 double** = setpoint thật (thấy **52.0 / 40.0 / −52.0** = áp đồ gá 52V) + int (duration, sentinel `0x7FFFFFFF`="không giới hạn").
- Parser ngữ nghĩa đầy đủ cần layout struct chính xác (fragile, pointer vô nghĩa khi nạp lại) ⇒ **không nên phụ thuộc**. Tool `tools/btstep_extract.py` **trích thô** (double/int per-record) để NGƯỜI đối chiếu; **giá trị = quy trình VinFast, giữ nội bộ, nhập tay vào profile R&B** (không nhúng làm mặc định sản phẩm).

## 4. GB/T 27930 (tùy chọn) — ĐÃ THÊM
- `controller/bms_gbt.{h,c}`: **FSM handshake GB/T 27930 phía sạc** (viết từ chuẩn công khai): Handshake(CHM↔BHM) → Nhận dạng(CRM↔BRM) → Cấu hình(CML/CTS↔BCP, CRO↔BRO) → Sạc(CCS↔BCL/BCS) → Dừng(CST/BST) → Thống kê(CSD↔BSD); timeout theo giai đoạn (5s). `gbt_ready_to_charge()` ~ "BMS online, cho vào bước".
- Dùng khi `bmsType=GBT`; VF3 (matrix custom) **không cần**.
- `controller/bms_gbt_can.{h,c}`: **lớp CAN** — dựng/giải **CAN-ID 29-bit** (`prio<<26|PF<<16|DA<<8|SA`; charger 0x56, BMS 0xF4) + **bảng PGN/ID/DLC/chu-kỳ 19 khung** từ **chuẩn công khai GB/T 27930-2015/2023** (CHM 0x1826F456, BHM 0x182756F4, CRM 0x1801F456, BRM 0x1C0256F4(TP)…). `gbt_can_classify(id)`/`gbt_can_tx_id(msg)` nối FSM↔CAN. Verify: CAN-ID khớp công thức + compile ARM PASS; test_gbt S4 kiểm map.

- `controller/bms_gbt_codec.{h,c}`: **encode/decode PAYLOAD** theo byte-field chuẩn (LE; áp 0.1V, dòng 0.1A **offset −400A**=âm-sạc, cell 0.01V, nhiệt 1°C offset −50, SOC, năng lượng 0.1kWh). TX: CRM/CML/CCS/CRO/CST; RX: BHM/BCP/BCL/BCS/BST/BRO. Verify bằng **ví dụ đã kiểm của chuẩn** (BHM 365.1V, BCL 420V/−45A/CC, BCP 4.17/100kWh/420V/45°C/17.6%).
- `controller/bms_gbt_tp.{h,c}`: **transport-protocol đa khung (J1939 BAM)** cho khung dài BRM(49B)/BCP(13B)/BCS(9B): TP.CM `PF=0xEC` (control `0x20`, size+numPkt+PGN), TP.DT `PF=0xEB` (seq+7B), timeout 750ms. `gbt_tp_rx_feed` gom → `gbt_pgn_to_msg(pgn)` → decode. `gbt_tp_tx_build` phát BAM. **Round-trip test_gbt S6 + cross-check C# PASS** (BCP 13B: dựng→gom→decode khớp).
- `controller/bms_gbt_adapter.{h,c}`: **NỐI GB/T vào `bms_state_t`** (bms_model.h thêm `bms_source_t` DBC/GBT). `gbt_bms_on_can()` nhận khung (tự TP) + `gbt_bms_update()` tiến FSM và ĐỔ pack_v/pack_i(đổi dấu: GB/T âm=sạc→R&B dương=sạc)/soc/ccl/max_temp/online vào `bms_state_t` — **step_engine dùng pack GB/T Y HỆT pack DBC (VF3)**. test_gbt S7: full handshake→CHARGING→nạp BCS→`bms_ready_for_step` PASS.

## 5. Còn mở (rất nhỏ)
1. Vài trường chuẩn chưa cho layout (BCS cell SPN3077, CST B3) — giữ RAW, chốt khi có bản GB/T 27930-2023 đầy đủ.
2. (Tùy) parser ngữ nghĩa btstep nếu cần import hàng loạt công thức A9.
> Stack GB/T 27930 đã đủ 5 lớp: FSM handshake → CAN-ID/PGN → codec payload → TP đa khung → **adapter vào bms_state_t**. Đều verify (compile ARM + cross-check C#).

## 6. HIỆN TRẠNG HOÀN THIỆN chương trình sạc (audit 01/12/2026)
**Phần LOGIC phần mềm (OS-free, test được): ĐỦ & verify.**
- Controller: step_engine (gate + CC/CV/CP/CR/CCCV/CPCV + ngược cực), safety_supervisor (EPO/IMD/weld/[流程告警]), 2 nguồn BMS: **DBC-matrix (VF3)** `bms_update_from_frame` + **GB/T 27930** `gbt_bms_update` → cùng `bms_state_t`.
- host_server (TCP telemetry), spi_bridge, HAL interface. firmware-bridge: dbc_decode. host (Python): proto/db/dashboard.
- Kiểm thử: test_step (6), test_safety (9), test_gbt (7), test_dbc/wire — compile ARM PASS; logic lõi cross-check C# PASS.

**Phần CÒN LẠI = TÍCH HỢP PHẦN CỨNG (bắt buộc có board/bench, không làm bằng phần mềm thuần):**
- firmware module cầu G4: HAL CubeMX FDCAN/SPI/USART/strap/IWDG (`bridge_main.c`).
- power-module G4: HRTIM PWM + ADC đồng bộ + comparator OV/OC/OT + precharge bus (`hal_glue_*`, `cubemx-power.md`).
- controller HAL thật: relay GPIO, power Modbus/SocketCAN, safety_io (IMD analog/Modbus, OV/OC/OT chân) — hiện có stub + fallback.
- Hiệu chuẩn hệ số ADC raw→V/A theo mạch sensing thật.
- Điền `hw_config.h`: thanh ghi/CAN-ID module nguồn OEM đã chọn; cho GB/T: 2 trường chuẩn chưa cho layout (BCS cell, CST B3).
→ Các mục này cần **phần cứng + datasheet module + bench** (và kỹ sư ĐTCS cho phần HV). Không thể "hoàn thiện" chỉ bằng code trước khi có board.

## 5. Ranh giới (tuyệt đối)
- Không chép verbatim code/DBC/binary Sinexcel/Haosen/VinFast vào repo/sản phẩm. Bản dump chỉ là tài liệu học, ngoài repo.
- Không nạp firmware lên tủ VinFast vận hành.
