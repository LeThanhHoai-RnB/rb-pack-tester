# A9 — Sơ đồ hệ thống (hardware↔software) + SPEC TEST không‑pack / B4V — NỘI BỘ (28/11/2026)

> NỘI BỘ — không đưa ra ngoài. Tổng hợp từ: dịch ngược Haosen+Sinexcel (ilspycmd/Ghidra), config rnbc/HSBT, firmware V10431, và **xác nhận phần cứng của owner (anh Hoài) 28/11**. FACT = đọc/xác nhận; INF = suy luận.

---

## PHẦN 1 — SƠ ĐỒ HỆ THỐNG

### 1.1 Đấu nối vật lý PC ↔ Tủ sạc (FACT owner)
- **1 đường Ethernet** = link Sinexcel: PC `192.168.1.50` ↔ tủ `192.168.1.20`. Mang: lệnh xuống (FileStart 0x0301, relay 0x050B, map DBC 0x0105/06, đọc 0x30xx) + **BMS realtime 0x1004 đi LÊN** (tủ gom BMS→PC). KHÔNG mang khung BMS thô.
- **8 đường CAN** = BMS CAN‑FD: **4 channel test × 2 bus (H + L) mỗi channel**. **Cả 2 bus H và L của mỗi channel đều nối lên PC (Advantech)** (FACT owner) ⇒ **PC điều khiển cả 2 bus** → test phải bơm BMS lên **cả H và L**.
- ⚠️ **Cần làm rõ interface CAN trên OP1**: config rnbc trỏ **ZLG CANet** (Ethernet‑CAN `10.227.234.5`/`.6`, port 400x), nhưng owner nói **CAN nối card Advantech trên PC**. Có thể OP1 dùng **card CAN Advantech (PCI/PCIe)** thay/cùng CANet. Tester cần xác nhận **interface thực tế để bơm CAN** (Advantech CAN API vs ZLG CANet TCP).

### 1.2 Board giám sát (CHỈ 1 BOARD) — FACT owner + firmware
- **Chip = STM32G4 (MCU standalone), KHÔNG phải MP157.** [FACT firmware + owner confirm 28/11]: firmware V10431 chạy từ **flash nội 0x08000000** (lõi M4 của MP157 không chạy được từ đây) + map ngoại vi G4 (RCC 0x40021000, FDCAN 0x40006400, FLASH 0x40022000); owner nhìn thấy **ít chân, board đơn giản hơn MP157 nhiều**. ⇒ **toàn tủ chỉ 1× STM32MP157** (là bo control), bo giám sát là **STM32G4** riêng. ("CDC‑MP157" chỉ là model board đi kèm tủ MP157.) Part G4 chính xác (vd STM32G474/G484) cần đọc nhãn IC.
- **9 CAN tổng** = **3 FDCAN native** (G4, firmware = DBC1/2/3, `CH_D1_FDCAN`) **+ 6 kênh qua 2 board mở rộng RS485** (mỗi board 3 kênh; khớp `CH_D2_R485` + `can2spi.c`/`spi.c` trong firmware V10431).
- **8/9 kênh nối PC** (4 channel × 2 bus). **Kênh 9**: ra terminal, **không đấu đi đâu** (dự phòng).
- Board giám sát = **thu thập + cầu nối BMS**: nhận CAN‑FD → giải mã DBC + đồng bộ phiên bản file DBC (new/current time) → **SPI → bo control**. Có life‑frame + IWDG. **KHÔNG quyết E52/bit51, không timeout BMS.**
- **[RECONCILE 28/11 — PM + Charger/Discharger testing]:**
  - FACT (PM, V10431): board giám sát ↔ bo control = **SPI** (board là SPI slave; 0x3020 "Dx No.1~4" = control có 4 khe board giám sát; D1=FDCAN 1043, D2=RS485 1043, D3/D4 trống).
  - FACT (PM): firmware V10431 **chỉ có 3 FDCAN + UART(RS485) + SPI**, **KHÔNG có logic điều khiển module AC/DC‑DC/DC** (không set áp/dòng, không đọc alarm module) → **module KHÔNG do board giám sát điều khiển**. 4 DC + 4 AC đọc qua **0x3011/0x3013** → nhiều khả năng **bo control nối thẳng module** (RS‑485/CAN riêng).
  - **⚠ TRÁI lời owner** ("board giám sát nối lên 4 AC/DC + 4 DC/DC"): chưa chốt được bằng phần mềm. Có thể là **bo khác** (không phải V10431) nối module, hoặc cần **ảnh nhãn cổng tại tủ** (chụp không mở nắp khi có điện) để xác minh.
  - FACT (testing): 8 CAN qua **2× ZLG CANET** (.5/.6, 4001‑4004, 500k). Thực nghiệm 27‑28/11: BMS giả phát **.5:4003 → hiện 0x1004 kênh 2**. Board nào trong tủ nhận (giám sát hay control): chưa rõ.
  - FACT: **Victor = SCPI/Ethernet** .3/.4:8010 (KHÔNG phải Modbus). Ngõ ra Victor đi đâu: chưa dò dây. (Modbus RTU COM6 = cảm biến nhiệt‑ẩm DWST5.)
  - **Còn mở (cần ảnh tủ/bản vẽ Sinexcel, do owner quyết):** đấu nối board giám sát↔module, board giám sát↔control dạng cổng thực tế, kênh 9, ngõ ra Victor.

### 1.3 Bo control (中位机) — FACT (OWNER CONFIRMED 28/11)
- **MYIR MYC‑YA157C = STM32MP157, chạy Linux** (telnet banner `STM32MP1‑C8`, SSH OpenSSH_8.4, FTP vsFTPd, Modbus 502). ✅ owner confirm.
- **Nơi QUYẾT ĐỊNH**: DBC online/offline, vào bước, **sinh DC alarm bit 51 = E52 (工步启动超时)**. Firmware ở eMMC — chưa lấy (chờ UART).

### 1.3b Giao tiếp module công suất (bo control ↔ module) — FACT/INF
| Module | Giao tiếp | Địa chỉ | Set địa chỉ | Trạng thái |
|---|---|---|---|---|
| **AC/DC M114** (×4) | **RS‑485** (FACT: lớp `Ac485ModuleInfoItem`/`Rs485BytesToStruct`) | **1..4** (FACT 0x3013) | DIP trên module (phần cứng) | ✅ **owner confirm 28/11** |
| **DC/DC M1402F1271** (×4) | **CAN nội bộ** (INFERENCE: lớp DC không có "485") | **1..4** (FACT 0x3011) | DIP/rotary trên module | ⏳ **owner xác nhận sau** |
- Phần mềm PC **chỉ đọc** module (0x3011/0x3013), **không set được địa chỉ** — địa chỉ đặt bằng DIP trên từng module (cần datasheet M114 / M1402F1271 để chốt vị trí bit).
- Định mức: DC/DC 1000 V/150 A, CPLD 1018, DSP 471; bus DC (AC/DC nắn ra) ~1079–1081 V.

### 1.4 Phía PC đảm nhiệm mô phỏng pin/BMS (FACT config)
- **CAN‑FD BMS** (8 kênh) qua 2 CANet 10.227.234.5/.6, chuẩn **CAN‑FD 500K/2M**.
- **"Phát xung"**: 2 máy phát hàm Victor `10.227.234.3/.4:8010`.
- **Relay/đánh thức**: PCI‑1734 DO — RelayMap mỗi kênh: C1, R1, **BMS+** (cấp nguồn BMS), **KL15** (đánh thức BMS). (CH1 DO0‑3, CH2 DO8‑11, CH3 DO16‑19, CH4 DO24‑27.) BTS còn điều khiển relay qua lệnh **`DrycontactCmd 0x050B`** xuống tủ.
- **Áp đầu cực**: 可编程电源 (nguồn lập trình) + AO (TcpDevConfig).

### 1.5 Luồng "BMS online" (vì sao E52)
```
Pack BMS (hoặc PC mô phỏng)
   │  khung CAN‑FD (28 ID VF3)
   ▼  8 đường CAN (4ch×2)
Board giám sát (9 CAN: 3 FDCAN + 6 RS485-exp)
   │  SPI (gom + đồng bộ DBC)
   ▼
Bo control STM32MP157 (Linux)  ──►  phán DBC online/offline, vào bước, bit51
   │  Ethernet (0x1004 realtime lên PC; lệnh xuống)
   ▼
PC (HSBT/BTS + rnbc)
```
**Không pack + PC không bơm CAN ⇒ board giám sát không có khung ⇒ bo control thấy DBC offline ⇒ E52.** (28 ID BMS tham chiếu từ CAN trace thật 2026‑04‑01: 0x125/126/205/206/209/245/174 ~10ms; 0x5E0/177/215/214/218/375/176/216 chậm hơn.)

---

## PHẦN 2 — SPEC BÀI TEST (không‑pack / B4V 55V + BMS giả)

> Chạy trên **rig OP1 có E‑STOP thật** (A9 clone bị E‑STOP guard chặn tác động). Mục tiêu: chứng minh vào bước được mà KHÔNG pack ⇒ không E52.

### 2.1 Điều kiện trước
- [ ] Kênh test ở Stop/Complete, không job đang chạy. Ghi trạng thái 4 kênh.
- [ ] E‑STOP rig OK. HSBT/BTS ở trạng thái chuẩn.
- [ ] Xác định channel test (vd CH1) và 2 bus CAN tương ứng (H/L) ra CANet nào, cổng nào.

### 2.2 Chuỗi thực hiện (mô phỏng đúng như có pack)
1. **Đánh thức BMS giả**: đóng **KL15** + **BMS+** (PCI‑1734 DO theo RelayMap, hoặc `DrycontactCmd 0x050B`). Chờ ổn định.
2. **Phát khung BMS VF3** lên **cả 2 bus CAN của kênh** (qua CANet 10.227.234.5/.6), CAN‑FD 500K/2M, đủ bộ **28 ID** với nhịp đúng (ID ~10ms phát 10ms; ID chậm phát đúng chu kỳ), dữ liệu hợp lệ: áp pack ~**55V** (B4V), SOC, HV_Sts "cho phép", nhiệt cell bình thường. (Lấy giá trị/нhịp từ DBC `FY2025_CANCMX…`/`01-VF3_Power_CAN_Matrix…` + trace .asc.)
3. **Cấp áp đầu cực ~55V** qua nguồn lập trình/Victor (đúng B4V).
4. **Map DBC xuống kênh**: `0x0105 MapDBCFileCmd` / `0x0106 MapDBCToChCmd` (như BTS; log 08‑25: nếu DBC kênh lệch file thì ghi đè).
5. Đóng **C1/R1** nếu quy trình yêu cầu.
6. **Gửi Start**: chuỗi BTS `0x0401 → 0x0211 → 0x0202 → 0x0301` (FileStartCmd, kèm bmsFlag). (rnbc hiện mới có chuỗi này nhưng THIẾU bước 1‑2‑4.)

### 2.3 Kỳ vọng / tiêu chí ĐẠT
- [ ] **0x1004 realtime thoát khỏi toàn −1** (BMS cell có giá trị) ⇒ board giám sát + bo control nhận được BMS.
- [ ] Kênh **vào bước** (Charge/Discharge/Rest theo step), **KHÔNG E52 (工步启动超时)**.
- [ ] dcAlarm không bật bit 51.

### 2.4 Nếu VẪN E52 ⇒ khoanh vùng
- 0x1004 vẫn −1 ⇒ khung CAN chưa tới bo control: kiểm **đúng bus CAN** (H/L), đúng CANet/cổng, đúng baud CAN‑FD, DBC map khớp.
- 0x1004 có giá trị nhưng vẫn E52 ⇒ còn điều kiện khác (HV_Sts/áp/relay) ⇒ hỏi Sinexcel timeout + biểu thức bit 51 (đọc rootfs control board khi có UART).

### 2.5 Điểm CẦN OWNER/TESTER XÁC NHẬN (tham số còn mở)
1. **2 bus CAN (H/L) mỗi channel**: bo control cần **cả 2** có khung BMS, hay chỉ 1 bus là BMS pin (bus kia việc khác)? → quyết định bơm lên 1 hay 2 bus.
2. Ánh xạ **8 CAN ↔ FDCAN1/2/3 + 6 expander**: kênh test nào đi vào FDCAN nào (để bơm đúng).
3. `DrycontactID` ↔ (C1/R1/BMS+/KL15) trong `Instructions.ins` (để đóng đúng relay).
4. Giá trị/chu kỳ chính xác từng ID BMS (giải mã DBC VF3) — mình có thể trích từ DBC nếu cần.

---
*Ghi chú an toàn: mọi bước ở 2.2 là TÁC ĐỘNG (phát CAN, đóng relay, cấp áp) — chỉ chạy trên rig có E‑STOP thật, không chạy trên A9 clone. Không nạp firmware.*
