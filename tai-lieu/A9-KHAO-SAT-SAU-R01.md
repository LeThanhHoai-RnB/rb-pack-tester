# A9 — Khảo sát sâu CHỈ ĐỌC (R01.4 — BẢN SỬA) — Unit 20 (A9) ↔ Unit 21 (OP1)

**Bản sửa R01.4 (28/11/2026)** — theo bản dịch ngược ĐỘC LẬP của PM (khớp A4 ở D1=FDCAN, D2=RS485, SPI, lifeFrame), sửa 3 điểm firmware:
- **1043 = 0x413 là số VERSION firmware CỐ ĐỊNH** (format `Version:%d`), KHÔNG phải "phiên bản chương trình DBC nạp cho kênh". ⇒ D1=1 hôm 27/11 không phải version ứng dụng (có thể là bootloader — xem câu hỏi Sinexcel).
- **"new time / current time" = ĐỒNG BỘ PHIÊN BẢN FILE DBC** giữa bo giám sát và control (lệch ⇒ đòi gửi lại file DBC), **KHÔNG phải phát hiện BMS "tươi/online".**
- **Bo giám sát KHÔNG có timeout dữ liệu BMS** ⇒ **quyết định DBC offline / bit 51 nằm hoàn toàn ở STM32MP1 (bo control)** — không ở firmware V10431. Càng khẳng định phải lấy rootfs control board (UART/eMMC).

**R01.3 (28/11/2026)** — D1 KHÔNG còn là khác biệt:
- Tester OP1 đọc lại 0x3020 **4 lần, pha pre-B4 28/11 10:37** (nguồn: `ver-3020-N.bin` của tester): **OP1 No.1~4 = 1043, 1043, 0, 0 — GIỐNG Unit 20.** Giá trị **D1=1** đọc 27/11 12:10 chỉ là **lần đọc nhất thời** (glitch), không phải cấu hình bền.
- ⇒ **HẠ giả thuyết #1 (D1 nạp dở) xuống THẤP.** Hai tủ hiện GIỐNG nhau trên 0x3020. Trọng tâm chuyển sang **cơ chế chung DBC-offline khi không pack** + khác biệt vận hành (OP1 chạy không pack, A9 luôn có áp từ t=0).

**R01.2 (28/11/2026)** — sửa SCALE op-log 0x3102 theo tester OP1:
- **Scale 0x3102 = ×0,001 (raw là milli-đơn vị).** Kiểm chéo: 电压上限 0000390000 = **390 V**, 设备电压上限 0001100000 = **1100 V** (khớp 0x3014).
- **Mã 0033 母线启动电压 = 0000500000 = 500 V** (KHÔNG phải ~50 V như R01.1). Nhiều khả năng = **bus DC trong module (~1080 V)**, KHÔNG phải ngưỡng áp đầu ra.
- **HẠ giả thuyết #2** "thiếu áp đầu ra ≥ ~50 V": ngưỡng ~50 V không còn căn cứ. A2 (mọi lần chạy được đều có áp từ t=0) vẫn đứng như quan sát, nhưng không gắn với ngưỡng cụ thể.

**R01.1 (28/11/2026)** theo phản biện tester OP1 do PM chuyển:
- Bỏ giả thuyết "D2=1043 gây bit 51" (D2=1043 có ở CẢ HAI tủ). Khác biệt thật = **D1**.
- Bỏ quy tắc "ErrRestart ⇒ cửa sổ mặc định" (OP1 CH1 ErrRestart vẫn 390/350V). CH3 Unit 20 là **kênh chưa nạp giới hạn bước ở production**.
- Mỗi FACT ghi **nguồn (file + thời điểm)**, so đúng cùng nhóm khe/kênh.

Quy ước: **FACT** = đọc trực tiếp; **INFERENCE** = suy luận; **[PM]** = số OP1 do PM/tester cấp (A9 KHÔNG đọc OP1). Chỉ khung ĐỌC. MAC chỉ ghi đuôi.
Nguồn chính: `A9-cabinet-probe\A1-100802\` (gdb-info 0x3020/3011/3013/3014, 28/11 10:08), `A1-…\…--logs` (0x3101/0x3102, 28/11 10:10), `A9-tu-ket-qua-doc-27-11.md` (27/11 17:56), `OP1-lich-su-HSBT\hisdata-tung-lan-chay.txt`, `HAOSEN\HSBT\HSBT\config\*`, firmware `A99173046-CDC-MP157-CANFD-V10431.bin`.

---

## A1. So sánh định danh & phiên bản (SỬA)

### A1.1 Phiên bản (0x3020) — FACT Unit 20 (gdb-info 28/11 10:08)
| Khối | Unit 20 (A9) | Unit 21 (OP1) [PM] | Khác? |
|---|---|---|---|
| Version tổng | M2587KDp241Up4.60-C8-S | M2587KDp241Up4.60-C8-S | GIỐNG |
| DCDC | M1402F1271 (build 17/07/2025) | cần đọc | ? |
| DCAC | M114 (build 21/07/2025) | cần đọc | ? |
| UI/BG/TCP/AUX/NET/EXT/RIP/RLY/LED | M143B000/M107/M347-S/M220/M129/M109/M200/M200/M100 | cần đọc | ? |
| BMS/DBC D-register | **No.1~4 = 1043, 1043, 0, 0** (nguồn: A9-tu-ket-qua-doc-27-11.md 27/11) ; No.5~8 = 0,0,0,0 (28/11) | **No.1~4 = 1043, 1043, 0, 0** (nguồn: tester `ver-3020-N.bin`, 4 lần đọc 28/11 10:37) ; No.5~8 = 0,0,0,0 | **GIỐNG** |

**[SỬA R01.3] D-register GIỐNG nhau trên cả hai tủ (1043,1043,0,0).** D1=1 đọc 27/11 là lần nhất thời; đọc lại 4 lần 28/11 = 1043. ⇒ **không còn khác biệt D-register** (xem A4/A6: hạ giả thuyết D1).

### A1.2 Module công suất — FACT Unit 20 (0x3011/0x3013, 28/11 10:08)
- 4 DC/DC: 1000V/150A, CPLD 1018, DSP 471, 40°C, bus ~1094V, alarm 0, comm 0.
- 4 AC/DC (485): Id 1–4, alarm 0, lưới ~396–401V/50.37Hz. INFERENCE: địa chỉ 485 = Id 1..4.

### A1.3 Cửa sổ kênh (0x3014) — FACT Unit 20 (28/11 10:08) [V-cao, V-thấp, I+, I−, P+, P−]
| Kênh | V-cao | V-thấp | I± | P± | Trạng thái |
|---|---|---|---|---|---|
| CH1 | 390 | 320 | ±53 | ±21000 | Complete |
| CH2 | 390 | 320 | ±53 | ±21000 | Complete |
| **CH3** | **1100** | **−10** | **±155** | **±170500** | **ErrRestart** |
| CH4 | 390 | 320 | ±53 | ±21000 | Complete |

- **SỬA:** CH3 giữ cửa sổ **mặc định module (1100V/±155A)** vì **giới hạn bước chưa từng được nạp ở ngày THẬT**. Bằng chứng (0x3102, 28/11): các lần ghi 0065/电压上下限 có ngày thật (2026-05/08) chỉ ở module 065793(CH1), 065794(CH2), 065796(CH4); **CH3 (065795) chỉ có bản ghi ở 2000-xx (RTC reset/commissioning)**.
- CH3 **vẫn có** chuyển trạng thái ngày thật (0x3101: 2025-09-26 FAT, 2026-04-07, 05-14, 05-20, 05-30) → **không phải kênh "chưa đụng tới"**, chỉ là **chưa nạp bước production**.
- **Không suy ra "ErrRestart ⇒ cửa sổ mặc định"** (phù hợp [PM]: OP1 CH1 ErrRestart vẫn 390/350V). → Đề nghị OP1 đọc 0x3014 CH1 xem có đúng 390/350V và khác A9 ở V-thấp (350 vs 320) không.

---

## A2. Unit 20 có lần Start nào thành công mà đầu ra HỞ (V≈0 lúc t=0)? — **KHÔNG**
FACT, nguồn `OP1-lich-su-HSBT\hisdata-tung-lan-chay.txt` (HisData các lần chạy của Unit 20):
| Lần (vài lần đầu) | t=0 bắt đầu | V lúc t=0 | Loại nguồn |
|---|---|---|---|
| UN20_CN01 2025-09-03 13:45 | step1 type17 | **52.35 V** | đồ gá 52V (FAT) |
| UN20_CN01 2025-09-10 07:50 | step1 type17 | 52.35 V | đồ gá 52V |
| UN20_CN01 2025-09-17 08:23 | step1 type33 (xả) | 52.16 V | đồ gá 52V |
| UN20 2026-04-01 12:03 | step1 type17 | **365.4 V** | pack VF3 thật |

- **Mọi lần Start đều có áp đầu ra sẵn từ t=0** (52V đồ gá hoặc ~365V pack). **KHÔNG có lần nào V≈0 lúc t=0.**
- Khớp [PM]: "FAT 09/2025 có 52V ở đầu ra ngay từ t=0". INFERENCE mạnh: **hệ cần có áp đầu ra tại thời điểm Start**; chưa từng có tiền lệ Start-đầu-ra-hở thành công trên Unit 20.

---

## A3. Lịch sử HSBT: relay / tiền-Start / chờ áp — FACT config (HAOSEN\HSBT\HSBT\config)
- **Điều kiện tiền-Start (Frmshow.ini [StartUp]):** `StartCheckRelayDev=1` → **kiểm tra thiết bị relay trước Start**; `updateBmsAndDbc=1` → cập nhật BMS&DBC.
- **Gating dữ liệu BMS:** BTS.ini `BmsDataLastOn=1` (#Bms数据…信号).
- **Chờ/trễ:** Frmshow.ini `ZHGY_IsSetWaitTime=0,20`; WorkBuildEdit.ini `SettingTimeDelayProtection=1`.
- **Kho dữ liệu HisData:** MySQL (mysqlConfig.ini) + SQLite (SqliteDataServer) + Kafka (Confluent) — **KHÔNG phải Mongo**.
- **Chuỗi Start BTS** (từ docs/07): 0x0401 → 0x0211 → 0x0202 → 0x0301.
- **Chưa chốt được bằng ĐỌC:** thứ tự relay chi tiết + delay trước Step đầu, và có tham số "ép chờ áp đầu ra" riêng ở tầng HSBT hay không → nằm trong định nghĩa Work/Step (WorkBuildEdit). INFERENCE: chưa tìm thấy tham số "chờ áp đầu ra" ở tầng HSBT; `母线启动电压` (0033) = **500 V = bus DC trong module**, không phải điều kiện áp đầu ra (xem A4).

---

## A4. Điều kiện sinh bit 51 "工步启动超时" — phân tích tĩnh (firmware + protocol)

**Kiến trúc 2 bo (quan trọng):**
- **Bo CONTROL / 中位机 = STM32MP1 Linux** (telnet banner `STM32MP1-C8 login:`, A5): **nơi QUYẾT ĐỊNH vào bước và set DC alarm bit 51**. Firmware (monitor.tar.gz) CHƯA có → timeout(s) và biểu thức điều kiện **không đọc được tĩnh** ở đây; cần đọc SD/eMMC hoặc Sinexcel.
- **Bo BMS/DBC = CDC-MP157 V10431** (firmware ĐÃ dịch ngược): cung cấp tín hiệu **DBC online/offline** cho bo control. **Đây là nơi D1/D2 sống.**

**D1/D2 là gì — FACT từ strings firmware V10431:**
- `CH_D1_FDCAN program starting` và `CH_D2_R485 program starting` → **D1 = kênh BMS CAN-FD (FDCAN), D2 = kênh BMS RS485**. [SỬA R01.4] Giá trị **1043 = 0x413 = số version firmware CỐ ĐỊNH** (`Version:%d`), KHÔNG phải version DBC per-kênh.
- [SỬA R01.4] `DBC1/2/3 new time` vs `current time` (+ `lifeFrame`/`SEND_LIFE_FRAME`) = **đồng bộ PHIÊN BẢN FILE DBC** giữa bo giám sát ↔ control (lệch ⇒ đòi gửi lại DBC), **KHÔNG phải phát hiện BMS tươi/online**. Bo cầu dữ liệu BMS qua **SPI (can2spi.c)** lên bo control.
- [SỬA R01.4] **Bo giám sát (V10431) KHÔNG có timeout dữ liệu BMS** ⇒ nó chỉ chuyển tiếp CAN→SPI + đồng bộ file DBC; **không tự quyết "DBC offline".**

**Điều kiện vào bước (ghép FACT + INFERENCE):**
1. **DBC/BMS online — quyết định ở STM32MP1 (bo control), KHÔNG ở bo giám sát.** Bo control nhận BMS qua SPI và tự phán offline khi không có khung (không pack → FDCAN không có khung BMS). (FACT hành vi: realtime 0x1004 toàn −1 khi không pack.) Cơ chế/ngưỡng chính xác nằm trong rootfs control board — chưa có.
2. **Bus DC module sẵn sàng** — FACT op-log 0x3102 mã `0033 母线启动电压 = 500000`, **scale ×0,001 ⇒ 500 V** (kiểm chéo 390000=390V, 1100000=1100V). ĐÂY LÀ **bus DC trong module (~1080 V danh định)**, KHÔNG phải ngưỡng áp đầu ra/pack. → không giải thích trực tiếp lỗi "đầu ra hở".
3. **Relay ready** — HSBT `StartCheckRelayDev=1` (A3).
- INFERENCE tổng: bo control cho **watchdog khởi động bước**; nếu trong timeout mà **điều kiện (1) DBC chưa online** (và/hoặc relay/bus chưa sẵn sàng) → **set bit 51 (168)**. Điều kiện (1) DBC là ứng viên mạnh nhất. Ngưỡng "áp đầu ra" KHÔNG có căn cứ từ 0033 (đã sửa scale). Vì sao đầu ra hở vẫn E52: quan sát A2 (chưa từng Start thành công khi đầu ra hở) + giả thuyết DBC-offline; cơ chế chính xác cần Sinexcel.

**Vai trò D1 (ĐÃ HẠ xuống THẤP ở R01.3):**
- FACT cập nhật: **A9 D1=1043 và OP1 D1=1043** (OP1 đọc lại 4 lần 28/11 10:37, `ver-3020-N.bin`). D1=1 đọc 27/11 là lần nhất thời. ⇒ **D1 KHÔNG còn là khác biệt giữa 2 tủ.**
- Vì D-register hai tủ giống nhau, **giả thuyết "D1 nạp dở gây bit 51" không còn chỗ đứng** (hạ xuống THẤP). D1/D2=1043 = chương trình DBC bình thường ở CẢ HAI.
- Hệ quả giữ lại: cơ chế **không pack ⇒ không khung BMS ⇒ DBC offline ⇒ bit 51** vẫn đúng (chung cho cả 2 tủ), nhưng [SỬA R01.4] quyết định offline nằm ở **bo control STM32MP1**, không ở bo giám sát. Đây là **cơ chế chung**, không phải lỗi riêng OP1.
- **Vẫn nên đọc trên OP1:** realtime 0x1004 (BMS cell) khi cấp khung BMS/giả BMS có thoát −1 không (phân biệt "offline do không khung" vs khác). Và đọc rootfs control board (UART/eMMC) để thấy logic bit 51 thật.

**Có cấu hình nào "bỏ qua" bằng lệnh ĐỌC-xác-nhận không?** INFERENCE: cờ DBC và các tham số module chỉnh bằng **lệnh GHI** (0x3001/0x0105…) đang **bị cấm**. Không có đường "đọc" để nới điều kiện. ⇒ nếu muốn thử, phải là test TÁC ĐỘNG có E-STOP thật trên rig OP1 (ngoài phạm vi A9).

---

## A5. Middle controller — quét cổng + banner (FACT 28/11, KHÔNG login)
| Cổng | Trạng thái | Banner |
|---|---|---|
| 22 | mở | `SSH-2.0-OpenSSH_8.4` |
| 23 | mở | `STM32MP1-C8 login:` (xác nhận MYIR STM32MP1, build C8) |
| 21 | mở | `220 (vsFTPd 3.0.3)` |
| 502 | mở | (Modbus/TCP — không thăm dò) |
| 10001 / 10004 | mở | Sinexcel lệnh / DevGdb debug |
| 80,443,2121,10005,8080,1883 | đóng | — |
- **Không login, không thử mật khẩu, không UART/SD/DFU.** Chỉ bắt tay TCP + banner mặc định.

---

## A6. Kết luận & giả thuyết E52 (xếp hạng)

**Giả thuyết (mạnh → yếu) — xếp lại ở R01.3:**
1. **[CAO] Cơ chế CHUNG: không pack ⇒ DBC offline ⇒ bit 51.** Không có pack → FDCAN không có khung BMS → **bo control STM32MP1 phán DBC offline** (bo giám sát chỉ chuyển tiếp, không tự phán) → không đạt điều kiện vào bước → bit 51. Đây là cơ chế của CẢ HAI tủ (D-register giống nhau 1043,1043,0,0). Khác biệt A9↔OP1 chủ yếu là **vận hành**: A9 luôn có pack/đồ gá 52–384V từ t=0 (A2) nên không gặp; OP1 đang test KHÔNG pack nên gặp. ⇒ E52 nhiều khả năng là **hành vi mặc định khi start không pack**, không phải lỗi phần cứng riêng OP1. B4S/B4H (giả BMS) kiểm được: nếu giả BMS đủ "tươi" mà vẫn E52 ⇒ còn điều kiện khác.
2. **[THẤP-TRUNG] Tương quan "đầu ra hở ⇒ E52"**: A2 cho thấy A9 chưa từng Start thành công khi đầu ra hở. Ngưỡng ~50V đã bị bác (0033=500V=bus module). Nhiều khả năng là **cùng gốc với #1** (có pack thì vừa có áp vừa có BMS online). Cần Sinexcel xác nhận có điều kiện áp đầu ra/pack riêng không, và có cờ "Start không pack" (chế độ nguồn) không.
3. **[THẤP] D1 nạp dở trên OP1** — ĐÃ HẠ: OP1 đọc lại 4 lần (28/11 10:37) = 1043,1043,0,0, GIỐNG A9; D1=1 chỉ là lần đọc nhất thời 27/11. Gần như loại trừ.
4. **[THẤP] Khác firmware DCDC/DCAC giữa 2 unit** — chưa loại trừ vì chưa có 0x3020 DCDC/DCAC của OP1 (tổng version đã GIỐNG).
5. **[THẤP, cần theo dõi] CH kẹt ErrRestart khác nhau** (OP1 CH1, A9 CH3) + ContinueModule — chưa rõ có góp phần E52 không; cần đọc thêm.

**Thao tác ĐỌC nên làm thêm trên OP1 (pha pre-B4, chỉ đọc):**
- 0x3014 cả 4 kênh (so cửa sổ, nhất là V-thấp CH1: 350 vs A9 320).
- 0x3020: đọc ổn định (nhiều lần) D1~D4 + No.5~8 — đã xác nhận 1043,1043,0,0 GIỐNG A9 (28/11 10:37).
- realtime 0x1004 (BMS cell) — có thoát khỏi −1 khi cấp khung BMS/giả BMS không (dấu hiệu bo control nhận được BMS).
- Rootfs control board (STM32MP1) qua UART/eMMC — nơi có logic bit 51 thật (timeout + điều kiện).
- 0x3019 ContinueModule (OP1=1) — đọc trên cả 2 unit để so.

**Câu hỏi chỉ Sinexcel trả lời được (owner đang KHÔNG gửi — chỉ liệt kê):**
- D1/D2 = 1043 (0x413) là version firmware bo giám sát. Vì sao 0x3020 từng đọc ra **D1 = 1** nhất thời (27/11) rồi về 1043 — **D1=1 có phải trạng thái bootloader** (chưa vào app) không, hay lỗi đọc?
- Timeout bit 51 = bao nhiêu giây, và biểu thức điều kiện chính xác (chỉ DBC, hay DBC AND/OR điều kiện áp)?
- `母线启动电压 = 500 V` (0033) có vai trò gì — ngưỡng bus DC module trước khi cho kênh chạy? Có ĐIỀU KIỆN ÁP ĐẦU RA/PACK riêng (ngoài 0033) trước Step đầu không? Có cờ cho phép "Start không pack" (chế độ nguồn) không?
- 0x3019 ContinueModule=1 trên OP1 có liên quan kẹt CH1 không?

**Giới hạn đã tuân thủ:** chỉ khung ĐỌC; không 0x0304/0x0306/0x030D/0x0108/0x0101–0x0119; không Start/cab-clear/relay/DO/cấp năng lượng; không giả E-STOP; HSBT giữ Running; không login/không đoán mật khẩu/không nạp firmware/không đưa SN·DBC·license·cấu hình Haosen ra ngoài.
