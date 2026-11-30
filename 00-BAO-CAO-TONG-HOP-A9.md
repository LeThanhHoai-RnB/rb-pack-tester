# A9 CHARGER — BÁO CÁO KHẢO SÁT TỔNG HỢP (MASTER)

> **NỘI BỘ Red-Blue.** Tổng hợp toàn bộ khảo sát trạm sạc/xả pin VinFast "A9" (clone của OP1 / nền tảng Haosen).
> Lập 30/11/2026. Quy ước: **FACT** = đọc/xác nhận trực tiếp · **INF** = suy luận · **✅OWNER** = anh Hoài xác nhận · **[PM]** = số liệu OP1 do PM/tester cấp.
> Ràng buộc đã giữ xuyên suốt: chỉ ĐỌC (không ghi lệnh tủ/PLC/BMS), không đoán/ghi mật khẩu, không nạp firmware, không đẩy SN·DBC·license·config Haosen ra Git/Drive/email. Mật khẩu/SN/machine-code chỉ ghi vị trí, **không ghi giá trị**.

Tài liệu chi tiết nằm ở `.\tai-lieu\` (16 file). Báo cáo này là **bản tổng hợp + mục lục**; phần nào cần số liệu gốc xem file được trỏ.

---

## 0. MỤC TIÊU & PHẠM VI
- **Mục tiêu cuối** (✅OWNER 29/11): KHÔNG phải sửa/vận hành tủ A9, mà **học kiến trúc để Red-Blue tự THIẾT KẾ & SẢN XUẤT** — trước mắt **trạm test pack (charge/discharge/formation)** tương tự A9, hướng xa **sản phẩm BESS**. → clean-room repo `rb-pack-tester\`.
- **A9 là gì:** trạm test pack pin VinFast VF3, **4 kênh**, 0–1000V DC, ~±150A/kênh. Phần cứng Sinexcel + phần mềm Haosen. Chi tiết: `TRAM-TEST-PACK-*.md`.
- **Phạm vi khảo sát:** nhận dạng máy, phần cứng PC + tủ, firmware, 2 stack phần mềm PC, giao thức Sinexcel, cơ chế lỗi E52, trạng thái mapping WMS/DB102.

---

## 1. ⚠ MÁY NÀY LÀ CLONE, KHÔNG PHẢI OP1 THẬT  (FACT — then chốt)
| | Máy đang khảo sát (clone) | OP1 thật |
|---|---|---|
| Hostname | DESKTOP-ODJKQ30 | DESKTOP-ODJKQ30 (trùng tên) |
| MAC Ethernet 2 (link tủ) | **CC-82-7F-99-2C-A5** | **…-11-93** |
| IP Ethernet 2 | 192.168.1.50 | 192.168.1.50 |
| MachineGuid | c58fec6a-138e-478c-9b8b-bf7e07fd483e | khác |
| HisData | toàn **UN20**, dừng 26/08/2026 | chuyển **UN20→UN21** từ 21/05 |

- PM phát hiện lệch dữ liệu → xác nhận đây là **clone**, không phải OP1 thật. Dữ liệu **TÁC ĐỘNG** của máy này **không thay** cho OP1; dữ liệu **ĐỌC** (giao thức, cấu trúc module, hành vi bit) vẫn tham chiếu được vì **phần cứng tủ giống nhau**.
- **Luôn kiểm MAC trước khi coi 1 PC là OP1.** Nguồn: `BAN-GIAO-PM-A9-20261128.md`, memory `this-pc-not-real-op1`.

---

## 2. KIẾN TRÚC HỆ THỐNG TỔNG (FACT + ✅OWNER)
```
            ┌───────────────── TỦ SẠC (cabinet) ─────────────────┐
 4 pack VF3 │   CAN-FD bus (chung) ── 3 module CAN (G4·V10431)     │
 (BMS       │────┐                         │ SPI                   │
  CAN-FD)───┼────┘                         ▼                       │
            │                        ┌──────────┐  RS485(nội)      │
   PC ──8CAN┼──  1 Ethernet ───────► │  MP157   │ ─── 4 AC/DC M114  │
 (qua CANET)│    (Sinexcel 1.1.50↔.20)│ MYC-YA157C│  CAN(nội)        │
            │                        │ 中位机    │ ─── 4 DC/DC      │
            │   2 module RS485(G4)───┤ Linux     │    M1402F1271    │
            │   (6 ch, KHÔNG dùng)   │ quyết E52 │── UART ─► màn DWIN │
            │   1 G4 "V102" (phụ nguồn)                              │
            │   E-STOP ─► MP157 (EPO, bit56) + board nguồn (bit60)   │
            └───────────────────────────────────────────────────────┘
```
- **Chỉ 1× STM32MP157** (bo control, "não") + **nhiều G4** (module). G4 chạy firmware chung **V10431** trừ 1 con **V102**.
- Nguồn: `A9-PHAN-CUNG-HOAN-CHINH.md` §0, `A9-so-do-he-thong-va-spec-test.md` §1.

---

## 3. PC CÔNG NGHIỆP (Advantech, clone OP1) — FACT
**Card:** PCI-1734 — 32-ch isolated DO (`VEN_13FE&DEV_1734`, qua cầu PCIe-PCI ITE IT8892). Xuất relay + đèn/còi. **Không có card CAN/DAQ rời** (CAN & Victor ảo hoá qua Ethernet).

**NIC / COM:**
| Cổng | Chip | IP / vai trò |
|---|---|---|
| Ethernet 2 | Intel I219-V (MAC …2C-A5) | **192.168.1.50 → link Sinexcel tủ (192.168.1.20)** |
| Ethernet 3 | Realtek GbE | 10.227.234.2 → LAN test: 2 CANET (.5/.6) + 2 Victor (.3/.4) |
| Ethernet | Intel I210 | 172.31.253.139 → **WMS/MES (disconnected)** — cùng subnet Stacker .193 |
| Ethernet 5 | USB RNDIS 4G | 192.168.9.100 → internet |
| COM5 | Nuvoton | **E-STOP (SerialEStop)** |
| COM6 | Nuvoton | cảm biến nhiệt-ẩm **DWST5 (Modbus RTU)** |
| COM1-4 / COM7-8 | Nuvoton / CH340 | dự phòng / USB-serial |

**Bản đồ PCI-1734 (32 DO; dùng 20):** mỗi kênh 4 DO = **C1, R1, BMS+ (cấp nguồn BMS), KL15 (đánh thức BMS)** — CH1 DO0-3, CH2 DO8-11, CH3 DO16-19, CH4 DO24-27; DO4-7 = đèn đỏ/vàng/xanh + còi; DO12-15 (B1-B4) không nối; DO20-23/28-31 không dùng.
Nguồn: `A9-PHAN-CUNG-HOAN-CHINH.md` §1, `A9-phan-cung-PC-card-IO.md`.

**Link tủ riêng (quan trọng):** trên **mọi** PC trạm, Ethernet 2 = 192.168.1.50/24 **static, không gateway** = link điểm-điểm tới chính tủ của nó (tủ dùng .50 làm master IP, đẩy UDP realtime về .50). **Nhiều PC cùng .50 KHÔNG xung đột** (LAN đi NIC khác). Đừng đổi sang DHCP. Nguồn: memory `cabinet-link-ip-scheme`.

---

## 4. CỤM CONTROL TRONG TỦ — FACT + ✅OWNER
### 4.1 Bo control = MP157 (não)
- **MYIR MYC-YA157C** = **STM32MP157** (Cortex-A7 Linux + M4), 512MB DDR3, 8GB eMMC. **Chỉ 1 con MP157 trong tủ.**
- Dịch vụ: SSH (OpenSSH_8.4), Telnet (`STM32MP1-C8`), FTP (vsFTPd 3.0.3), Modbus 502, Sinexcel 10001/10004 + UDP 10000.
- **Vai trò:** gom BMS, điều khiển 4 AC/DC + 4 DC/DC, đóng relay (0x050B), phục vụ giao thức cho PC, **QUYẾT ĐỊNH vào bước + sinh DC alarm bit 51 = E52 (工步启动超时)**.
- **Boot UART (28/11, COM9 J-Link VCOM @115200 8N1, cụm console = cụm 2, THỤ ĐỘNG):** STM32MP157DAC Rev.Z; board MYD-YA157C-512D v2; **U-Boot 2020.01 / kernel Linux 5.4.31**; trusted TF-A (BL2→SP_MIN→U-Boot); rootfs read-only; `isolcpus=1`; banner "Welcome to Monitor-C8". **Dừng ở `STM32MP1-C8 login:`** → cần user/pass; **không đoán mật khẩu**. Firmware app ở eMMC chưa lấy.
- App điều khiển thật = **BG M107** đang chạy (dù `/bin/start.sh` trỏ sai `/opt/PeripherManager` → not found; app lên bằng path khác). Update hãng qua **`/opt/monitor.tar.gz` trên USB**.

### 4.2 Module mở rộng (mỗi module 1 VXL G4) ✅OWNER
| Module | SL | Chip | Firmware | Dùng? |
|---|---|---|---|---|
| Module CAN | 3 | G4 | **V10431** chế độ D1/FDCAN | ✅ (9 CAN: 8 dùng + ch9 trống) |
| Module RS485 | 2 | G4 | V10431 chế độ D2/485 | ❌ (VF3 là CAN-FD) |
| Con phụ | 1 | G4 | **V102** (chưa có bản) | phụ trợ bộ nguồn (INF) |
- V10431 = firmware CHUNG: boot chọn `CH_D1_FDCAN` hoặc `CH_D2_R485`. Mỗi module **cầu dữ liệu lên MP157 qua SPI** (`can2spi.c`). Chip chính xác (G431/G474…) cần đọc nhãn IC.

### 4.3 Module công suất (bo control ↔ module)
| Module | SL | Giao tiếp | Địa chỉ |
|---|---|---|---|
| **AC/DC M114** | 4 | **RS-485** (FACT lớp `Ac485ModuleInfoItem`) ✅OWNER | 1..4 (0x3013) |
| **DC/DC M1402F1271** | 4 | **CAN nội bộ** (INF, owner xác nhận sau) | 1..4 (0x3011) |
- Định mức DC/DC: **1000V/150A**, CPLD 1018, DSP 471; bus DC (AC/DC nắn ra) **~1079–1081V**. PC **chỉ đọc** module, không set địa chỉ (đặt bằng DIP trên module).

### 4.4 HMI
- **DWIN DMG10600T070-A5WTC** 7.0" 1024×600 T5L **DGUS II**, công nghiệp. Nối MP157 qua **UART** (RX/TX/GND/VIN). ⚠ VIN **7–36V (điển hình 12V)**, UART TTL/CMOS, 115200 8N1, TX/RX chéo. (Đây là **cụm 1** — có 24V, ra `5A A5` DGUS, KHÔNG ra log; console là **cụm 2**.)

### 4.5 An toàn — E-STOP 2 đường ✅OWNER
- **Đường 1 → MP157** (ngõ EPO) → DC alarm **bit 56**.
- **Đường 2 → board nguồn tủ** (cắt nguồn cứng, độc lập phần mềm) → **bit 60 (+63)**.
- 2 nút (1 ở cabinet PC, 1 ở tủ). E-STOP cũng về PC qua **COM5**. Logic MP157 xử lý EPO cần firmware MP157 mới chốt.

Nguồn: `A9-PHAN-CUNG-HOAN-CHINH.md` §2-6, `A9-so-do-he-thong-va-spec-test.md` §1.2-1.3.

---

## 5. ĐƯỜNG BMS (CAN-FD) — mấu chốt E52 ✅OWNER
- **BMS pack VF3 = CAN-FD, 500K仲裁 / 2M data, non-ISO** (`ChooseCanFDIso=false`).
- **8 đường CAN = 4 channel × 2 bus (H+L)**; **cả 2 bus mỗi channel đều nối lên PC** ⇒ test phải bơm BMS lên **cả H và L**. Kênh 9: ra terminal, không đấu (dự phòng).
- Bus CAN chung: 4 pack ↔ PC (qua 2 **ZLG CANET** 10.227.234.5/.6, port 4001-4004) ↔ MP157 (qua 3 module CAN). ⚠ Cần chốt interface CAN thực trên OP1 (ZLG CANET TCP vs card Advantech) — xem `A9-so-do...` §1.1.
- Thực nghiệm 27-28/11: BMS giả phát **.5:4003 → hiện 0x1004 kênh 2**.
- **28 ID BMS** (trace thật 2026-04-01): 0x125/126/205/206/209/245/174 (~10ms); 0x5E0/177/215/214/218/375/176/216 (chậm). DBC gốc `FY2025_CANCMX_D3.1_BMS_PT_2024_07_22.dbc`, `01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc`.
Nguồn: `A9-PHAN-CUNG-HOAN-CHINH.md` §3, `A9-BMS-CAN-PC.md`.

---

## 6. FIRMWARE — ĐÃ CÓ vs CHƯA
| Firmware | Chip | Trạng thái |
|---|---|---|
| **V10431 (V104)** module/giám sát | G4 | ✅ CÓ + đã dịch ngược (bare-metal: 3 FDCAN / 3 UART485 / SPI / IWDG / CRC). part `A99173046`, 89.968 B. |
| **V102** con phụ | G4 | ❌ chưa có bản (xin Sinexcel) |
| **Linux MP157 (OS)** | MP157 | 🟡 đọc log boot UART; dừng ở login prompt (cần pass — chưa đọc rootfs) |
| **App điều khiển (BG M107/periper_manager)** | MP157 | ❌ chưa đọc nội dung (login chặn). CÓ chạy (10001/10004 mở). |
| Haosen BTS/HSBT + SystemPlatform, DevGdb Sinexcel | PC (.NET) | ✅ đã dịch ngược (local) |

- Bản kê firmware tủ (đọc qua debug 10004, 0x3020 — khung CHỈ ĐỌC): **BG M107 · TCP M347-S · DCDC M1402F1271 · DCAC M114 · UI M143B000 · AUX M220 · EXT M109 · NET M129 · RLY/RIP M200 · LED M100 · DBC M123**; tổng `M2587KDp241Up4.60-C8-S`. **DBC Dx No.1~4 = `_0_0_0_0` lúc nghỉ** = chưa map DBC (map theo từng test lúc Start).
- **Mật khẩu SSH/console MP157 KHÔNG có trên PC** (PC nói chuyện tủ qua Sinexcel TCP 10001/10004, không SSH) → phải xin Sinexcel/hồ sơ bàn giao.
Nguồn: `A9-firmware-G4-annotate.md`, `A9-firmware-hieu-biet.md`, `A9-firmware-va-hanh-vi-board.md`, memory `a9-mp157-uart-firmware`.

---

## 7. PHẦN MỀM PC — 2 STACK
### 7A. Haosen HSBT / BTS (test executive) — `D:\HAOSEN\HSBT\`
- **Kho HisData: MySQL + SQLite + Kafka (Confluent)** — KHÔNG phải Mongo. (`SqlParam.ini` nhánh SQL Server `sc3@DeSayDB@10.10.1.46` đang **tắt** `type=0`; **không ghi mật khẩu**.)
- **Lệnh Start thật (0x0301)** mang `MasterIp 192.168.1.50 / Addr 192.168.1.20 / Chanel / StepFilePath test.flow / StartStep / BarCode(pack, đã che)`. → luồng chuẩn **kỳ vọng có pack quét mã**.
- **Nạp DBC xuống kênh lúc Start:** nếu DBC kênh lệch file flow → HSBT **ghi đè** DBC file xuống kênh (0x0105/0x0106). DBC (tái) nạp mỗi lần Start.
- **DB DBC:** `DBCMapTable.db` (bảng `DBCSignals`: message_id/signal_name/start_bit/factor/QBR_/DBR_). `test.flow` (STEP có `BMSADVANCEDSET, DBCSIGNAL, OTHERADVANCEDSET`; CHANNEL có `BATBARCODE`).
- **Điều kiện Start/End từ BMS:** `BtsdaConfig.db` có `BMSSTARTVOLTAGES/TEMPS, BMSENDVOLTAGES/TEMPS`. Tiền-Start: `StartCheckRelayDev=1`, `updateBmsAndDbc=1`, `BmsDataLastOn=1`. Chuỗi Start BTS: **0x0401 → 0x0211 → 0x0202 → 0x0301**.
Nguồn: `A9-dao-sau-HSBT.md`, `A9-KHAO-SAT-SAU-R01.md` §A3.

### 7B. SystemPlatform + MongoDB (mapping WMS/DB102) — `D:\SystemPlatform\`
- App .NET (SystemPlatform.exe 1.0.0.247, HSBT_Service Running/Auto). Có `S7.Net.dll` (PLC Siemens S7), `Entity.dll` (đọc `StationInfo.VF_Index_Station`). ChargeSeries = "Sx" (Sinexcel). Issuer JWT "Haosen Runbo…Changzhou".
- **MongoDB** mongod 6.0 listen **127.0.0.1:27017**, `mongod.cfg` mục `#security:` bị comment → **auth TẮT**; `mongodb://localhost:27017/TestDB` không credential. Đọc ẩn danh read-only (mongoexport).
- **TestDB:** `SystemConfig.StationName = "Battery Test OP1"` (nhãn trạm lấy từ DB, không chỉ hostname). Device(17), Instruction(112, Commands lồng trong), ChargeDeviceMapping(4-8 kênh).
- **THEN CHỐT WMS/DB102 (baseline clone 29/11):**
  - `Signal_PLC = 0 document`; `EnableAutoProcessPLC = False`.
  - `Device` (17): KHÔNG có thiết bị PLC/S7/Stacker, KHÔNG có IP 172.31.253.193 — chỉ Charge Chan1-4 (qua 192.168.1.50), 8 BMS CAN "4E_U", Victor 2015H (.3/.4:8010), PCI1734, ESTOP, DWST5.
  - `ChargeDeviceMapping`: `EnablePeripheral=false`, `PeripheralDevices=[]`.
  - `Instruction`: Command có **trường S7** (`Area=132`=vùng DB, `Db_Number`, `Db_Address`, `BindChannel`, `DeviceId`) — **schema đủ** để biểu diễn DB102, nhưng **Area=132 có 342 lần mà Db_Number toàn 0** → **chưa có dữ liệu mapping**.
  - Dò toàn DB: 0 match `253.193 / DB102 / Stacker / Warehouse / Kho / bit108.0`.
- **Kết luận:** trên **clone**, mapping DB102 (Stacker 172.31.253.193; byte2 số kho, byte4 barcode, byte56 PN, bit108.0 ACK qua S7) **CHƯA được nạp/kích hoạt**. Bằng chứng thật phải lấy trên **OP1 thật** → đã làm **KIT read-only** `C:\Users\h\Desktop\OP1-evidence-kit\` để chạy trực tiếp trên OP1.
Nguồn: `.\SystemPlatform-WMS\SUMMARY.txt` + json, memory `systemplatform-wms-mapping`.

---

## 8. GIAO THỨC SINEXCEL (link 192.168.1.50 ↔ .20) — chỉ khung ĐỌC đã dùng
- Cổng: **10001** (lệnh), **10004** (DevGdb debug), **UDP 10000** (lifesync realtime).
- **ĐỌC (đã dùng):** 0x0801 discover · 0x3011 gdb DC · 0x3013 gdb AC · 0x3014 cửa sổ áp/dòng/công suất · 0x3020 version · 0x3101 lịch sử · 0x3102 nhật ký (scale ×0,001) · 0x1004 realtime BMS cell · 0x3019 ContinueModule.
- **GHI (CẤM — không dùng):** 0x0301 Start, 0x050B relay, 0x0105/0x0106 map DBC, 0x0304/0x0306/0x030D/0x0108/0x0101–0x0119, cab-clear.
- Khung đọc 0x3020 mẫu: `EF×8 | len | 00 | sn | 01 | 01 | 20 30 00 00 | EE×2`. Script: `scratchpad/sx-readver.ps1`.
Nguồn: `A9-controller-feature-map.md`, `A9-KHAO-SAT-SAU-R01.md` §A5.

---

## 9. E52 (工步启动超时 / bit 51 / mã 168) — PHÂN TÍCH
**Kiến trúc 2 bo:** bo giám sát G4 (V10431) **chỉ cầu CAN→SPI + đồng bộ file DBC**, KHÔNG timeout BMS, KHÔNG quyết E52. **Bo control MP157 (Linux) QUYẾT** vào bước + set bit 51.

**Giả thuyết (mạnh→yếu, R01.3/R01.4):**
1. **[CAO] Cơ chế CHUNG: không pack ⇒ không khung BMS trên FDCAN ⇒ MP157 phán DBC offline + điều kiện BMS (áp/nhiệt `BMSSTARTVOLTAGES/TEMPS`) không đánh giá được ⇒ cổng Start trượt ⇒ bit 51.** Cả 2 tủ D-register giống nhau (1043,1043,0,0). Khác biệt A9↔OP1 chủ yếu là **vận hành**: A9 luôn có pack/đồ gá 52–384V từ t=0 nên không gặp; OP1 test không pack nên gặp.
2. **[THẤP-TRUNG]** tương quan "đầu ra hở ⇒ E52" — cùng gốc #1 (có pack thì vừa có áp vừa có BMS). Ngưỡng ~50V đã bị bác (`母线启动电压 0033 = 500V = bus DC module`, không phải áp đầu ra).
3. **[THẤP]** "D1 nạp dở trên OP1" — ĐÃ HẠ: OP1 đọc lại 4 lần = 1043,1043,0,0 giống A9; D1=1 (27/11) chỉ là lần đọc nhất thời.
4. **[THẤP]** khác firmware DCDC/DCAC giữa 2 unit — chưa loại trừ (chưa có 0x3020 module của OP1).

**Hướng FIX / kiểm trên OP1 (có E-STOP thật):** tái lập bước BTS không-pack B4V — đóng KL15+BMS+ (relay) → phát **28 ID BMS VF3 CAN-FD** lên cả 2 bus (qua CANET) với áp pack ~55V hợp lệ → cấp áp đầu cực ~55V → map DBC 0x0105/06 → Start 0x0401→0x0211→0x0202→0x0301. **Tiêu chí ĐẠT:** 0x1004 thoát toàn −1, kênh vào bước, không bit 51. Hoặc tắt kiểm BMS ở STEP (`BMSADVANCEDSET` trong `.flow`).
**Câu hỏi chỉ Sinexcel trả lời:** timeout bit 51 = bao nhiêu giây + biểu thức điều kiện; có cờ "Start không pack" (chế độ nguồn) không; vai trò `母线启动电压 500V`.
Nguồn: `A9-KHAO-SAT-SAU-R01.md` §A4/A6, `A9-luong-start-E52.md`, `A9-so-do...` §2.

---

## 10. TRẠNG THÁI TEST & CHẶN AN TOÀN
- Khảo sát ĐỌC toàn PC + tủ: **ĐẠT**. Owner bấm E-STOP #1/#2 vật lý để xác nhận trên phần mềm: **xong** (E-STOP#2 → dc bit60+63, hồi ~2 phút; Stop phần mềm → dc bit60+63, hồi ~18s).
- **Các bài TÁC ĐỘNG (bms-sim, step-check, dc-out, cab-clear): DỪNG** — `rnbc-hwtest` bắt buộc qua **E-STOP guard đọc COM5**, trên clone COM5 không có E-STOP nối dây → guard từ chối (fail-safe). **Không giả/bỏ qua E-STOP.** + khóa "hai master" HSBT. ⇒ test tác động phải chạy trên **rig OP1 thật có E-STOP nối dây**.
- Kênh hiện tại: CH1/2/4 Complete, CH3 ErrRestart (mặc định, chưa nạp bước production). Bus 4 module ~1094V, alarm 0. HSBT giữ **Running**.
- Công cụ: `C:\RnB\rnbc-r059-hwtest\` (SHA256 probe/hwtest ghi trong `BAN-GIAO-PM-A9-20261128.md` §3).

---

## 11. MẠNG / IP (tóm tắt)
| Thiết bị | IP | Ghi chú |
|---|---|---|
| PC ↔ tủ (Sinexcel) | 192.168.1.50 ↔ **192.168.1.20** | link riêng; tủ cũ từng ở .10 (tới ~04/2026) |
| CANET (BMS) | 10.227.234.5 / .6 : 4001-4004 | ZLG Ethernet-CAN, 500K/2M |
| Victor (phát xung) | 10.227.234.3 / .4 : 8010 | SCPI/Ethernet |
| WMS/MES | PC 172.31.253.139 ; Stacker **172.31.253.193** | I210, disconnected trên clone |
| SQL Server (tắt) | 10.10.1.46 (sc3@DeSayDB) | nhánh type=0 |

---

## 12. RANH GIỚI CLEAN-ROOM & AN TOÀN (giữ xuyên suốt)
- **Clean-room:** KHÔNG chép verbatim code dịch ngược Sinexcel/Haosen hay **DBC VinFast** vào sản phẩm Red-Blue. Bản decompile chỉ là tài liệu học nội bộ — **không vào Git/sản phẩm/khách**.
- **KHÔNG nạp/sửa firmware tủ VinFast đang vận hành** (1 bo duy nhất, watchdog/CRC, chứa EPO/alarm).
- Không đoán/thử mật khẩu; chỉ ghi vị trí + tên tài khoản. Không ghi giá trị mật khẩu/connection-string/SN/machine-code. Không đẩy SN·DBC·license·config Haosen ra Git/Drive/email (giữ local).

---

## 13. VIỆC CÒN MỞ / BƯỚC TIẾP
1. **Lấy rootfs/app MP157** (UART login + pass, hoặc eMMC) → logic E52 thật (timeout + điều kiện) + logic EPO. Cần credential Sinexcel.
2. **Chạy KIT WMS trên OP1 thật** (`C:\Users\h\Desktop\OP1-evidence-kit\`) → xác nhận mapping DB102 có nạp trên OP1 không.
3. **Test B4V không-pack trên rig OP1** (có E-STOP) → chứng minh vào bước không cần pack.
4. Nhãn IC chính xác G4 (G431/G474) + con V102; xác nhận DC/DC = CAN; chân EPO cụ thể trên MP157.
5. Xin Sinexcel: firmware V102, timeout/điều kiện bit 51, cờ "Start không pack".
6. **Thiết kế Red-Blue** (repo `rb-pack-tester`): điền `hw_config.h`, bảng DBC pack, thanh ghi/CAN-ID module OEM, dựng bench. Xem `TRAM-TEST-PACK-*.md`.

---

## 14. MỤC LỤC TÀI LIỆU & BẰNG CHỨNG
**`.\tai-lieu\` (16 file):**
- `BAN-GIAO-PM-A9-20261128.md` — bàn giao PM, trạng thái test, xác minh clone.
- `A9-KHAO-SAT-SAU-R01.md` — khảo sát sâu E52 (R01.4), so A9↔OP1, giả thuyết.
- `A9-PHAN-CUNG-HOAN-CHINH.md` — phần cứng hoàn chỉnh (PC + tủ + firmware).
- `A9-so-do-he-thong-va-spec-test.md` — sơ đồ hệ thống + spec test B4V.
- `A9-dao-sau-HSBT.md` — HSBT/BTS (DBC, flow, Start, điều kiện BMS).
- `A9-firmware-G4-annotate.md`, `A9-firmware-hieu-biet.md`, `A9-firmware-va-hanh-vi-board.md` — firmware V10431.
- `A9-bo-dieu-khien-hieu-biet.md`, `A9-controller-feature-map.md`, `A9-hieu-he-thong-code.md` — bộ điều khiển + giao thức.
- `A9-BMS-CAN-PC.md`, `A9-phan-cung-PC-card-IO.md` — BMS/CAN + card IO PC.
- `A9-luong-start-E52.md`, `A9-UART-PASSIVE-R01.md` — luồng Start/E52 + đọc UART thụ động.
- `TRAM-TEST-PACK-kien-truc-tham-chieu.md`, `TRAM-TEST-PACK-spec-prototype.md` — kiến trúc tham chiếu Red-Blue.

**`.\SystemPlatform-WMS\`:** baseline clone (SUMMARY.txt + Device/ChargeDeviceMapping/SystemConfig/Signal_PLC json).

**Bằng chứng gốc (giữ nguyên tại `D:\A9 Charger - Khảo Sát\`):**
- `A9-cabinet-probe\` — raw capture tủ (estop2-*, recover-*, stopcycle-*, feature-*, gdb-info A1-*).
- `OP1-lich-su-HSBT\` — lịch sử HisData.
- `decompiled\`, `firmware\` — bản dịch ngược + binary firmware (NỘI BỘ).
- `rb-pack-tester\` — repo thiết kế clean-room Red-Blue.
- `C:\RnB\rnbc-r059-hwtest\` — gói công cụ probe/hwtest.
- `C:\Users\h\Desktop\OP1-evidence-kit\` — KIT dò WMS/DB102 cho OP1 thật.

---
*Hết. Báo cáo tổng hợp — mọi số liệu gốc ở file được trỏ. Giữ nội bộ Red-Blue.*
