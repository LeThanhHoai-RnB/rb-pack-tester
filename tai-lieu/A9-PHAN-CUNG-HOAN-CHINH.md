# A9 — TÀI LIỆU PHẦN CỨNG HOÀN CHỈNH (trạm sạc/xả VinFast) — NỘI BỘ

> **NỘI BỘ** — không đưa ra ngoài (SN/DBC/mật khẩu chỉ ghi vị trí, không ghi giá trị). Lập 28/11/2026 từ: Windows PnP, dịch ngược firmware V10431 + Haosen/DevGdb (ilspycmd/Ghidra), config rnbc/HSBT, **xác nhận phần cứng trực tiếp của owner (anh Hoài)**. FACT = đọc/xác nhận; INF = suy luận; ✅OWNER = owner confirm.

---

## 0. KIẾN TRÚC TỔNG (sơ đồ khối)
```
            ┌───────────────── TỦ SẠC (cabinet) ─────────────────┐
 4 pack VF3 │                                                     │
 (BMS       │   CAN-FD bus (chung) ── 3 module CAN (G4·V104)       │
  CAN-FD)───┼────┐                         │ SPI                   │
            │    │                         ▼                       │
   PC ──8CAN┼────┘                   ┌──────────┐  RS485(nội)      │
 (Advantech)│   ── 1 Ethernet ─────► │  MP157   │ ─── 4 AC/DC M114 │
            │      (Sinexcel)        │ MYC-YA157C│  CAN(nội)        │
            │                        │  中位机   │ ─── 4 DC/DC      │
            │   2 module RS485(G4)───┤ Linux     │    M1402F1271    │
            │   (6 ch, KHÔNG dùng)   │ quyết E52 │                  │
            │   1 G4 "V102" (phụ nguồn)          │── UART ─► màn DWIN│
            │   E-STOP ─► MP157 (EPO) + board nguồn (cắt nguồn)     │
            └─────────────────────────────────────────────────────┘
```
- **1× STM32MP157** (bo control) + **nhiều G4** (modules). Toàn bộ G4 chạy firmware **V10431 (V104)** trừ 1 con **V102**.

---

## 1. PC CÔNG NGHIỆP (Advantech) — DESKTOP-ODJKQ30 (clone OP1)
### 1.1 Card điều khiển
- **PCI-1734 — 32-ch isolated DO (Advantech)** `VEN_13FE&DEV_1734`, qua cầu PCIe-PCI **ITE IT8892**. Xuất relay + đèn/còi. Không có card CAN/DAQ rời.

### 1.2 Giao tiếp
| Loại | Chi tiết | Vai trò |
|---|---|---|
| Ethernet 2 | Intel I219-V | 192.168.1.50 → **link Sinexcel tủ** (192.168.1.20) |
| Ethernet 3 | Realtek PCIe GbE | 10.227.234.2 → **LAN test**: 2 CANET (.5/.6) + 2 Victor (.3/.4) |
| Ethernet | Intel I210 | 172.31.253.139 → WMS/MES (disconnected) |
| Ethernet 5 | USB RNDIS 4G | 192.168.9.100 → internet |
| COM1-4 | Nuvoton | dự phòng |
| **COM5** | Nuvoton | **E-STOP (SerialEStop)** |
| **COM6** | Nuvoton | **cảm biến nhiệt-ẩm DWST5 (Modbus RTU)** |
| COM7-8 | USB CH340 | adapter USB-serial |
- **CAN & Victor ảo hoá qua Ethernet** (CANET Ethernet↔CAN; Victor SCPI/TCP), không qua card.

### 1.3 Bản đồ IO — PCI-1734 (32 DO; dùng 20, không dùng 12)
| DO | Mục đích | | DO | Mục đích |
|---|---|---|---|---|
| DO0-3 | CH1: C1/R1/**BMS+**/**KL15** | | DO16-19 | CH3: C1/R1/BMS+/KL15 |
| DO4-7 | Đèn đỏ/vàng/xanh + Còi | | **DO20-23** | **không dùng** |
| DO8-11 | CH2: C1/R1/BMS+/KL15 | | DO24-27 | CH4: C1/R1/BMS+/KL15 |
| **DO12-15** | B1-B4 — **không nối (đã test)** | | **DO28-31** | **không dùng** |
- Mỗi kênh: **C1, R1, BMS+ (cấp nguồn BMS), KL15 (đánh thức BMS)**.

---

## 2. CỤM CONTROL TRONG TỦ
### 2.1 Bo control — MP157 ✅OWNER
- **MYIR MYC-YA157C-V3-8E-512D-80-C-sinexcel** = **STM32MP157** (Cortex-A7 Linux + M4), **512MB DDR3**, **8GB eMMC**. **Chỉ 1 con MP157 trong tủ.**
- Chạy Linux: SSH (OpenSSH_8.4), Telnet (`STM32MP1-C8`), FTP (vsFTPd 3.0.3), Modbus 502, Sinexcel 10001/10004/UDP10000.
- **Vai trò:** bộ não — gom BMS, điều khiển 4 AC/DC + 4 DC/DC, đóng relay (0x050B), phục vụ giao thức cho PC, **quyết định vào bước + bit 51 = E52 (工步启动超时)**.
- Nối **Ethernet trực tiếp tới PC** ✅OWNER.
- **✅ĐỌC LOG BOOT UART (28/11, COM9 J-Link VCOM @115200 8N1, cụm console cụm 2, THỤ ĐỘNG):**
  - Chip **STM32MP157DAC Rev.Z**; board **MYIRTECH MYD-YA157C-512D v2** (dev board); 512MB DDR3-1066; boot eMMC (Instance 2), **trusted mode** (TF-A BL2 v2.2-r1.0 → SP_MIN/BL32 → U-Boot).
  - **U-Boot 2020.01-stm32mp-r1** (Jan 13 2022); kernel **Linux 5.4.31**; `console=ttySTM0,115200`; rootfs **read-only** (PARTUUID 491f6117…); `isolcpus=1` (cô lập CPU1 cho app realtime).
  - Dịch vụ boot: **sshd (OpenSSH) + vsftpd (FTP) + telnetd** ✅ (khớp scan trước); `/opt` mount OK; hostname **STM32MP1-C8**, banner **"Welcome to Monitor-C8"**.
  - **Dừng ở LOGIN PROMPT** `STM32MP1-C8 login:` — KHÔNG phải shell root → cần user+pass mới đọc `/opt`. **KHÔNG đoán/thử mật khẩu** (theo nguyên tắc owner) — chỉ ghi nhận cần credential.
  - **App điều khiển:** `/bin/start.sh` lúc boot trỏ `/opt/PeripherManager/periper_manager` nhưng **báo not found** (`can't cd to /opt/PeripherManager`, `./periper_manager: not found`) → **start.sh là script cũ/trỏ sai đường**. **NHƯNG app THẬT VẪN CHẠY**: ✅OWNER xác nhận đây là **bo vận hành thật của tủ A9**, và probe sau reboot (28/11) thấy **10001+10004 (Sinexcel) MỞ** + tủ vẫn báo E52 → app khởi động bằng **đường khác** (chưa biết path thật). ⇒ KHÔNG phải app thiếu; đây không phải nguyên nhân A9≠OP1.
  - Probe cổng MP157 192.168.1.20 (sau reboot): **10001, 10004, 22(ssh), 23(telnet), 21(ftp), 502(modbus) đều MỞ.**
  - **✅ ĐỌC VERSION qua debug 10004 (28/11, 1 lệnh CHỈ ĐỌC 0x3020, khung EF×8/len/ver/sn/1/1/payload/EE×2):** bản kê firmware tủ thật —
    - **BG: M107** (17/7/2025) = **app điều khiển chính (后台) ĐANG CHẠY** (= "periper_manager"/monitor) · **TCP: M347‑S** (server 10001/10004)
    - **DCDC: M1402F1271** ✓ · **DCAC: M114** ✓ · **UI: M143B000** (DGUS) · **AUX: M220** · **EXT: M109** (module CAN/485 G4) · **NET: M129** · **RLY/RIP: M200** · **LED: M100**
    - **DBC: M123 (Dx No.1~4: `_0_0_0_0`)** 🔑 = lúc nghỉ **cả 4 kênh CHƯA map DBC** → xác nhận sống cơ chế E52: DBC map theo từng test lúc Start (BTS gửi 0x0105/0x0106); rnbc thiếu bước này → BMS offline → E52.
    - Tổng: `M2587KDp241Up4.60-C8-S` (hậu tố C8 khớp Monitor‑C8). Có trường **机器码 (machine code)** — *che giá trị theo nguyên tắc*.
  - Update chính hãng: boot tìm **`/opt/monitor.tar.gz` trên `/media/sda1` (USB)** → "not found, break localupdating" = hãng nạp firmware qua USB chứa monitor.tar.gz.

### 2.2 Module mở rộng (base) ✅OWNER — mỗi module 1 VXL riêng
| Module | SL | Chip | Firmware | Kênh | Dùng? |
|---|---|---|---|---|---|
| **Module CAN** | 3 | **G4** | **V104 (V10431)** chế độ D1/FDCAN | 9 CAN (8 dùng + ch9 trống) | ✅ |
| **Module RS485** | 2 | **G4** | V104 chế độ D2/485 | 6 ch | ❌ (VF3 là CAN-FD) |
| **Con phụ** | 1 | G4 | **V102** (chưa có bản) | — | phụ trợ **bộ nguồn** (INF) |
- **V10431 = firmware CHUNG của module**: boot chọn `CH_D1_FDCAN` (module CAN) hoặc `CH_D2_R485` (module RS485) → giải thích tên `…CANFD(485)-D1(D2)…` và "3 FDCAN"/module.
- Mỗi module **cầu dữ liệu lên MP157 qua SPI** (`can2spi.c`). Chip chính xác (G431/G474…) cần đọc nhãn IC.
- Firmware V10431: part `A99173046`, size 89.968 B, SHA256 `ED4675C6…5491B50` (bản .bin trên PC + đã lên Drive handoff-B).

---

## 3. ĐƯỜNG BMS (CAN-FD) — mấu chốt E52 ✅OWNER
- **BMS pack VF3 = CAN-FD, 500K仲裁 / 2M data, non-ISO** (`ChooseCanFDIso=false`).
- **Bus CAN chung (L+H)**: 4 pack ↔ **PC (qua 2 ZLG CANET 10.227.234.5/.6)** ↔ **MP157 (qua 3 module CAN)**. MP157 đọc BMS trực tiếp từ bus này.
- Thực nghiệm 27-28/11: BMS giả phát **10.227.234.5:4003 → hiện 0x1004 kênh 2**.
- 28 ID BMS (trace 2026-04-01): 0x125/126/205/206/209/245/174 (~10ms); 0x5E0/177/215/214/218/375/176/216 (chậm). DBC gốc `FY2025_CANCMX…`.
- **E52 khi không pack:** PC không bơm đúng khung CAN-FD lên bus → MP157 thấy DBC offline → bit 51. (Fix = tái lập bước BTS: đóng BMS+/KL15 + map DBC 0x0105/06 + phát BMS CAN-FD trước Start.)

---

## 4. MODULE CÔNG SUẤT (bo control ↔ module)
| Module | SL | Giao tiếp | Địa chỉ | Set địa chỉ |
|---|---|---|---|---|
| **AC/DC M114** | 4 | **RS-485** (FACT, lớp `Ac485ModuleInfoItem`) ✅OWNER | 1..4 (0x3013) | DIP trên module |
| **DC/DC M1402F1271** | 4 | **CAN nội bộ** (INF) ⏳owner xác nhận sau | 1..4 (0x3011) | DIP/rotary trên module |
- Định mức DC/DC: 1000V/150A, CPLD 1018, DSP 471; bus DC ~1079–1081V. PC **chỉ đọc** module, không set địa chỉ.
- Bus RS-485 tới AC module là **bus nội bộ riêng**, KHÁC 2 module RS485 mở rộng (đang không dùng).

---

## 5. MÀN HÌNH HMI
- **DWIN DMG10600T070-A5WTC**: 7.0", 1024×600, T5L **DGUS II**, cảm ứng điện dung, **industrial grade**.
- Nối MP157 qua **UART**: 4 sợi **RX/TX/GND/VIN**.
- ⚠ **VIN = 7~36V, điển hình 12V** (bản A5 industrial — KHÔNG phải 5V). **UART2 phải để TTL/CMOS** (DIP: hiện SW2=ON ≈ TTL, còn lại OFF → hợp lý). Baud DGUS mặc định 115200 8N1. TX/RX phải **chéo**.

---

## 6. AN TOÀN — E-STOP 2 ĐƯỜNG ✅OWNER
```
                 ┌─ Đường 1 ─► MP157 (ngõ EPO, tín hiệu) ──► tủ báo bit 56 (EPO)
   E-STOP ───────┤
 (dừng khẩn)     └─ Đường 2 ─► board nguồn tủ (cắt nguồn cứng) ─► bit 60 (系统掉电)
```
- **Đường 1 → MP157**: ngõ **EPO** (MP157 đọc trạng thái) → DC alarm **bit 56**.
- **Đường 2 → board nguồn**: **cắt nguồn cứng** (độc lập phần mềm) → **bit 60 (+63)** — khớp quan sát khi nhấn E-STOP #2 (28/11).
- 2 nút E-STOP (1 ở cabinet PC, 1 ở tủ sạc). E-STOP cũng về PC qua **COM5 (SerialEStop)**.
- Logic MP157 xử lý EPO (chỉ báo hay còn dừng/khoá) **cần firmware MP157 (UART) mới chốt**.

---

## 7. FIRMWARE — ĐÃ CÓ vs CHƯA
| Firmware | Chip | Trạng thái |
|---|---|---|
| **V10431 (V104)** bo giám sát/module | G4 | ✅ CÓ + đã dịch ngược (bare-metal, 3 FDCAN/3 UART485/SPI/IWDG/CRC) |
| **V102** con phụ | G4 | ❌ chưa có bản (cần xin Sinexcel) |
| **Linux MP157** (OS) | MP157 | 🟡 **ĐỌC LOG BOOT UART** (115200, cụm console): U-Boot 2020.01 / kernel 5.4.31 / trusted TF-A / eMMC / ssh-ftp-telnet. Dừng ở **login prompt** (cần pass — chưa đọc rootfs). |
| **App điều khiển (periper_manager)** | MP157 | ❌ chưa đọc nội dung (login prompt chặn, không đoán pass). App **CÓ chạy** (10001/10004 mở sau reboot) nhưng **không qua path start.sh** (`/opt/PeripherManager` trống) → path thật chưa biết. Update hãng qua `/opt/monitor.tar.gz` trên USB. |
| Haosen BTS/HSBT, DevGdb Sinexcel | PC (.NET) | ✅ đã dịch ngược (local, không ra ngoài) |

---

## 8. ĐIỂM CÒN MỞ (cần phần cứng/ảnh/firmware)
1. **Nhãn IC chính xác** của G4 module (G431? G474?) và con V102.
2. **DC/DC = CAN** — owner xác nhận sau.
3. **B1-B4 (DO12-15)**: owner xác nhận không nối.
4. **Logic E52 + E-STOP tuyệt đối** ⇒ cần **firmware MP157** (UART/eMMC).
5. **Bản firmware V102** (xin Sinexcel) nếu cần phân tích con phụ.
6. Chân EPO cụ thể trên MP157 + board nguồn nào (đang kiểm).

---
*Ghi chú: bản đồ phần cứng này KHÔNG đổi kết luận E52 (ở MP157; fix phía PC/CAN-FD). Các sơ đồ khối (3 thiết bị, modular, E-STOP 2 đường) đã vẽ trong phiên.*
