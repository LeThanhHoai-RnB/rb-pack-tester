# A9 — DỊCH NGƯỢC E52: TIMEOUT + BIỂU THỨC (R01, 30/11/2026)

> **NỘI BỘ Red-Blue — học hỏi cơ chế, KHÔNG chép code vào sản phẩm.** Phân tích tĩnh `battery_detect` (ELF32 ARM, Thumb-2, không strip) bằng `arm-none-eabi-objdump`. **Không chạy binary.** FACT = đọc trực tiếp từ disasm; INF = suy luận.
> Mọi địa chỉ là vaddr trong `battery_detect`.

## 1. KẾT QUẢ CHỐT (con số)

- **Timeout mất BMS = 4999 ms (~5 giây).** FACT.
- **Biểu thức cờ `bmsTimeout`:** `bmsTimeout = ( |now_ms − last_bms_frame_ms| > 4999 ) ? 1 : 0`. FACT (disasm `CanHandler::sampleThread`).
- `getBmsTimeout()` **chỉ trả về cờ này** (field `this+0x68`), 1 = đã mất BMS. FACT.
- **Chu kỳ lấy mẫu vòng** = `Can::sleep(5)` (5 ms/nhịp). FACT.

→ **Không pack / PC không bơm khung CAN-FD BMS ⇒ sau ~5 s `bmsTimeout=1` ⇒ BMS/DBC coi như offline ⇒ cổng vào bước trượt ⇒ tủ bật alarm ⇒ PC Haosen gắn nhãn `工步启动超时` = E52 (bit51/168).** Đây là **cơ chế chung cả 2 tủ**, khớp giả thuyết #1 các bản trước — nay có **bằng chứng số**.

## 2. BẰNG CHỨNG DISASM (FACT)

### 2.1 `aiocharger::CanHandler::sampleThread()` @ 0x44034 — tính cờ timeout
```
44034 getCurrentTimeMillis()              ; now (double)
440d8 movw  r3, #4999        @ 0x1387     ; NGƯỠNG = 4999 ms
440e6 movs  r6, #5                        ; đếm vòng 5
440e8 vsub.f64 d0, d0, d8                 ; delta = now - last_frame_time (d8)
440ec vabs.f64 d0, d0                     ; |delta|
440f0 vcvt.s32.f64 s0, d0                 ; delta_ms (int)
440f4 vmov  r2, s0
440f8 cmp   r2, r3                        ; delta_ms vs 4999
440fa ite   gt
440fc movgt r2, #1                        ; > 4999  -> 1 (timeout)
440fe movle r2, #0                        ; <=4999  -> 0
44100 str   r2, [r4, #104]   @ 0x68       ; this->bmsTimeout = cờ
44112 movs  r0, #5
44114 blx   Can::sleep(int)              ; sleep 5 ms (nhịp lấy mẫu)
```

### 2.2 `getBmsTimeout()` @ 0x42f08 — getter cờ (chỉ 4 byte)
```
42f08 ldr r0, [r0, #104]  @ 0x68          ; return this->bmsTimeout
42f0a bx  lr
```

### 2.3 Theo dõi từng khung BMS — `setBmsMessageInfo(idx, val)` @ 0x42f34
```
42f34 cmp r1, #11                         ; idx 0..11 (12 loại khung BMS)
42f42 strls r2, [r1(=base+idx*4), #108]   @ 0x6c   ; đánh dấu "đã nhận"
```
- Caller (vd @0x4380c): `movs r2, #1 ; movs r1, #4 ; bl setBmsMessageInfo` → khi nhận khung BMS loại 4 thì set cờ-nhận=1. `getBmsMessageInfo` đọc field 0x6c; ≤0 ⇒ loại khung đó chưa về. INF: dùng để biết **đủ bộ khung BMS** hay thiếu.

## 3. CÁC CỔNG VÀO BƯỚC KHÁC (symbol đã định vị — chưa trích số)
Các điều kiện Start bước (ngoài `bmsTimeout`), từ symbol C++ trong binary — **cần disasm tiếp nếu muốn số/biểu thức chính xác**:
- `modbus::BtInterface::isDbcConfigReady(int)` / `dbcConfigOk` / `dbcConfigFlag` — **DBC phải sẵn sàng** (map DBC lúc Start, 0x0105/0x0106).
- `DBLstepStartVoltage`, `DBLstepOpenCircuitVoltage`, `DBLopenCircuitVoltage` — **điều kiện áp đầu ra/OCV** lúc start bước (giá trị theo file bước `btstep00X.dat` mỗi kênh — config, không hardcode).
- `stepStartTemp`, `step_start_flag` — điều kiện nhiệt + cờ start.
- `modbus::BtInterface::getBrownoutState` / `brownoutMode` — chế độ sụt áp.
- Relay/drycontact ready (HSBT `StartCheckRelayDev=1`).
- INF: cổng Start = AND các điều kiện trên; điều kiện **BMS (bmsTimeout=0)** là cái trượt ngay khi không pack (~5 s).

## 4. CHUỖI THÔNG ĐIỆP LIÊN QUAN (trong .rodata battery_detect, GBK)
- `启动超时,不能启动充电 %s %d` @ 0x57e40 — "hết giờ khởi động, không thể bắt đầu sạc".
- Handshake **GB/T 27930**: `BRM/BCP/BRO/BCS/BCL/BST/BSD 报文回复超时` @ ~0x57b98 — timeout trả lời từng khung (áp dụng cho `BmsGb`; VF3 dùng CAN-FD/`BmsPt` nên gate chính là `bmsTimeout` 5 s).
- `绝缘检测超时，启动充电失败` @ 0x57d20 — timeout đo cách điện.
(Các chuỗi này tham chiếu gián tiếp qua GOT/base+offset — không tra bằng literal tuyệt đối.)

## 5. Ý NGHĨA CHO RED-BLUE (thiết kế riêng)
- **Cơ chế** (không phải code): watchdog BMS theo thời gian-nhận-khung, ngưỡng ~5 s; vào bước = AND(BMS tươi, DBC sẵn sàng, áp/OCV/nhiệt đạt, relay ready). Red-Blue tự chọn ngưỡng/biểu thức của mình (step_engine đã có "cổng vào bước" — gắn watchdog BMS tương tự).
- **KHÔNG** sao chép `battery_detect`/lib/DBC vào sản phẩm. Đây là tài liệu học.

## 6. isDbcConfigReady + ÁP/OCV — RANH GIỚI DUMP (R01, đã kiểm)

**Kết quả đào `isDbcConfigReady`:** hàm này + toàn bộ gate vào bước (áp/OCV/nhiệt/brownout) **KHÔNG nằm trong dump hiện có** → **chưa disasm được**. Bằng chứng (FACT):
- `getBmsTimeout` (0x42f08) **không có caller nào trong `battery_detect`** → consumer nằm ở lib ngoài.
- `isDbcConfigReady / dbcConfigOk / dbcConfigFlag / step_start_flag / DBLstepStartVoltage / DBLstepOpenCircuitVoltage / getBrownoutState / getStepStartHisData` **không xuất hiện** trong disasm `battery_detect` (cả code lẫn PLT).
- `libcmlcom.so` (có dump) **không** định nghĩa chúng.
- Dump chỉ có: `battery_detect`, `libcmlcom.so`, `stm32.bin`. **Thiếu `libmodbus.so` + `lib_dbc.so`.**

**Kiến trúc DBC-ready (FACT, từ PLT import của `battery_detect`):**
```
battery_detect:  dbc::DbcHandler()  ->  DbcHandler::open()  ->  DbcHandler::getVersion()
                 -> setDbcData(DbcHandler*) tới: AuxHandler, NetManager, ModbustcpDevice
                 -> ModbustcpDevice::setBtInterface(BtInterface*) ; NetManager(BtInterface*)
```
→ `battery_detect` **tạo + nối** `DbcHandler` và `BtInterface`, nhưng **hàm kiểm "DBC sẵn sàng" (`BtInterface::isDbcConfigReady`) + biểu thức AND vào bước chạy TRONG `libmodbus.so`** (= lib "DCDC M1402F1271", 8.1 MB). Đó là nơi còn thiếu.

**Để chốt `isDbcConfigReady` + điều kiện áp/OCV:** cần DeepSeek copy thêm từ bo control (`/lib/`):
- **`libmodbus.so`** (chứa `modbus::BtInterface` — gate chính) — **ưu tiên**.
- `lib_dbc.so` (chứa `dbc::DbcHandler::isConfigOk`/`getBmsSummery`).
- (đã có `libcmlcom.so`.)
Có 2 lib đó tôi disasm tiếp lấy biểu thức AND + mọi timeout watchdog bước (nếu có, ngoài 5 s BMS) + ngưỡng áp/OCV mặc định.

**Phần số còn trong config (không ở binary):** ngưỡng áp/OCV/nhiệt mỗi kênh nằm trong `btstep001..004.dat` (mã hoá) + `BtsdaConfig.db` (phía PC: `BMSSTARTVOLTAGES/TEMPS`).

---
*Công cụ: `D:\Tools\arm-gnu\bin\arm-none-eabi-objdump`. Disasm/symbol tạm ở scratchpad\re\. Bằng chứng gốc: controller-dump\battery_detect (nội bộ).*
