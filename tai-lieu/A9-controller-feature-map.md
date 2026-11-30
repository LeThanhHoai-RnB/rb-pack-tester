# Bo điều khiển Sinexcel – bản đồ toàn bộ tính năng (28/11/2026)

Lập từ các **test CHỈ ĐỌC** trên tủ A9 (devinfo 0x0801, gdb-info 10004, discover, realtime 10000) + giao thức R&B dịch ngược (docs/07, 28, 30).
Đánh dấu: ✅ đã xác nhận bằng đọc trên tủ A9 · 🔎 biết từ giao thức, chưa chạy trên A9 · ⛔ cần test TÁC ĐỘNG (đang bị khóa HSBT/admin) · 🚫 lệnh GHI/cấm.

## 1. Nhận dạng & phiên bản ✅
- devinfo 0x0801 (cổng 10001) và discover 0x3106: **Unit 20, DeviceType 0x10001, 4 kênh, IP 192.168.1.20, MAC 18:9D:A2:2D:9A:20, MidVersion M2587KDp241Up4.60-C8-S**.
- 0x3020 (10004): DCDC M1402F1271, DCAC M114, UI M143B000, BG M107, TCP M347-S, NET M129, AUX M220, EXT M109, RIP/RLY M200, LED M100, BMS/DBC M123 (D1/D2=1043).

## 2. Cấu trúc phần công suất ✅ (đọc telemetry, KHÔNG điều khiển)
- **4 module DC/DC** (0x3011): định mức 1000 V/150 A, CPLD 1018, DSP 471, nhiệt 40 °C, bus ~1094 V, dòng 0, không alarm.
- **4 module AC/DC** (0x3013): 在线.
- Kiến trúc chung **bus DC ~1080 V** (AC/DC nắn ra, DC/DC hạ xuống áp pin).

## 3. Bề mặt lệnh (toàn bộ "tính năng" của bo)

### 3a. Cổng TCP 10001 – điều khiển
| CMD | Tính năng | Trạng thái |
|---|---|---|
| 0x0000 | LifeSync (nhịp 3 s) | ✅ (probe gửi, tủ đẩy realtime) |
| 0x0001 | TimeSync (đồng bộ giờ) | 🔎 |
| 0x0801 | ReadDeviceInfo | ✅ |
| 0x0806 | readACLevel (đọc mức AC) | 🔎 (OP1 trả "Close/AC unenabled/stage0") |
| 0x0301 | **StartStep / FileStart** (nạp + chạy bước) | ⛔ |
| 0x0302 | Stop | ⛔ |
| 0x0303 / 0x0304 | Pause / Continue | ⛔ / 🚫 cấm |
| 0x0305 | Jump | ⛔ |
| 0x030D | SetComplete | 🔎 chờ Sinexcel |
| 0x0310 | ClearWarning | ⛔ (đã biết: KHÔNG xoá được ErrRestart) |
| 0x0202 / 0x0211 / 0x0401 | TransportStepData / mục bảo vệ / mở bước (chuỗi Start của BTS) | ⛔ |
| 0x0105 / 0x0106 | nạp cấu hình CAN/DBC xuống kênh | 🚫 (rnbc khóa riêng) |
| 0x0306 / 0x0108 | Reset / … | 🚫 cấm |

**Chuỗi Start thật (BTS):** 0x0401 → 0x0211 → 0x0202 → 0x0301.

### 3b. Cổng UDP 10000 – realtime tủ đẩy về ✅
- **0x1001** (từng kênh, bản ghi V8 ~497 B): channel, **status**, start time, step runtime, runtime, cycle id, **step id/num/name**, **điện áp, dòng, nhiệt, dung lượng, năng lượng, điện trở**, **AC alarm (int64), DC alarm (int64)**, dung lượng/năng lượng chu kỳ, **event log/value**, nhiệt/ẩm buồng, áp/dòng xả, Ah/Wh sạc-xả, alarm flag, **SOC tính toán**, cycNum, 30 cặp vòng lặp, mdAlarm, stateChangeTime.
- **0x1002** aux · **0x1004 BMS** (từng cell: áp/nhiệt) · **0x1005** value.

### 3c. Cổng TCP 10004 – debug/chẩn đoán (ĐỌC) ✅/🔎
- ✅ đã chạy: 0x3011 (module DC), 0x3013 (module AC), 0x3014 (**cửa sổ áp/dòng/công suất từng kênh**), 0x3020 (phiên bản), 0x3101 (lịch sử trạng thái), 0x3102 (nhật ký thao tác).
- 🔎 DevGdb còn đọc: 0x3010, 0x3012, 0x3015, 0x3017, 0x3019 (ContinueModule). rnbc-probe chưa phơi riêng; em không tự chế khung thô gửi tủ sống.
- 🚫 GHI (cấm): 0x3001/3002 (đặt tham số DC/AC), 0x3030–33 (mã ĐK/IP server), 0x3105/3203/3301/3304/3404/3411, **0x3501/3502 (nạp firmware)**.

## 4. Máy trạng thái kênh ✅
0 Disconnect · 1 Charge · 2 Discharge · 3 Shelve(Rest) · 4 Protect · 5 Pause · 6 Stop · 7 Complete · **8 ErrRestart** · 9 InQueue · 67 WaitTempDebug · 255 Other.
- Tủ A9 hiện: CH1/2/4 Complete 5/5, **CH3 ErrRestart** (giới hạn mặc định, chưa từng chạy).

## 5. Cảnh báo (DC alarm bitmask) – tính năng chẩn đoán ✅ quy tắc
**DC alarm bit k ↔ mã sự kiện 117+k:**
- bit 51 = **工步启动超时 Step start overtime (168)** — gate E52.
- bit 60 = 系统掉电 mất nguồn (177); bit 63 = 设备通讯故障 lỗi truyền thông (180).
- 🔎 (chưa quan sát): bit 8 电池未接入 (pin chưa nối), bit 19 启动失败, bit 55 干接点断开, bit 56 EPO, **bit 58 DBC离线**.

## 6. Hành vi đã xác nhận ✅
- **Mỗi lần Start thành công → ghi giới hạn quy trình xuống module** (0x3102); lần hỏng chỉ ghi mặc định rồi dừng → **tủ dừng TRƯỚC khi lập trình module**.
- **Không pack → BMS 0x1004 toàn −1 → DBC offline → không vào bước → bit 51** (gate E52).
- **ErrRestart "dính"**: 0x0310 không xoá được; kẹt kể cả sau mất nguồn.
- Realtime chỉ đẩy khi có LifeSync; staleMs 3 s coi là mất realtime.

## 7. Tính năng CẦN test tác động để xác nhận (⛔ đang bị chặn)
Khóa "hai master": công cụ từ chối khi SystemPlatform(HSBT) chạy; tắt cần admin (không có). Khi gỡ được, các test sau cho anh **nhìn & confirm phần cứng**:
| Test | Xác nhận tính năng gì | An toàn |
|---|---|---|
| bms-sim (A-SIM) | Tủ đọc "pack giả" → DBC online không | Không cấp năng lượng |
| step-check --allow-no-pack (B4N) | Không pack có vào bước Rest không (H1 vs H2) | Bước Rest, 0 năng lượng |
| step-check --with-bms-sim (B4S/B4H) | DBC online / HV-on giả có mở bước không (H4) | Bước Rest, 0 năng lượng |
| dc-out --cv 30V (T-CV) | Bước CV không pack chạy được không (H8) | Đầu cực có áp ≤30 V – anh confirm che chắn |
| cab-clear (H5-DC) | Xoá cảnh báo/ErrRestart kênh | Đổi trạng thái tủ |

## 8. Chốt
- Em đã **lập xong bản đồ tính năng ở mức ĐỌC**: nhận dạng, module, toàn bộ bề mặt lệnh, realtime, trạng thái, cảnh báo, hành vi.
- Phần **thực thi bước thật / relay / đầu ra / trip bảo vệ** (cái anh nhìn & confirm được) là **test tác động**, đang bị khóa HSBT/admin — chạy được ngay khi tắt được HSBT.
- Phần **driver bus module & interlock phần cứng** chỉ chốt khi có firmware "monitor" của bo (đọc SD/eMMC sau).
