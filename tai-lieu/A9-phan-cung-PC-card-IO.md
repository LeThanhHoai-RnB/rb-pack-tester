# A9 — Phần cứng PC: card điều khiển/truyền thông + bản đồ IO (PCI‑1734) — NỘI BỘ (28/11/2026)

> NỘI BỘ. Nguồn: Windows PnP (card), `Instructions.ins` (map DO), appsettings rnbc, xác nhận owner 28/11. PC = DESKTOP‑ODJKQ30 (clone OP1).

## 1. Card ĐIỀU KHIỂN (I/O)
- **PCI‑1734 — 32‑ch isolated DO (Advantech)** `PCI\VEN_13FE&DEV_1734`. Xuất relay số (C1/R1/BMS+/KL15 + tháp đèn/còi). Cắm qua cầu **PCIe‑to‑PCI ITE IT8892** (`VEN_1283&DEV_8892`).
- Không có card DAQ/AI/AO rời, **không có card CAN rời**.

## 2. Giao diện TRUYỀN THÔNG
### 2.1 Ethernet (4 cổng — mỗi cổng 1 mạng)
| NIC | Chip | IP | Vai trò |
|---|---|---|---|
| Ethernet 2 | Intel I219‑V (onboard) | 192.168.1.50 /24 (100M) | Link **Sinexcel tủ** (↔192.168.1.20) |
| Ethernet 3 | Realtek PCIe GbE | 10.227.234.2 /24 (1G) | **LAN test**: 2× ZLG CANET (.5/.6), 2× Victor (.3/.4) |
| Ethernet | Intel I210 Gigabit | 172.31.253.139 /24 (đang disconnected) | **WMS/MES** (server 172.31.253.114) |
| Ethernet 5 | USB RNDIS (chia sẻ 4G) | 192.168.9.100 /24 | Internet |

### 2.2 Serial / COM (8 cổng)
| COM | Nguồn | Vai trò |
|---|---|---|
| COM1–4 | Nuvoton (onboard) | Dự phòng |
| COM5 | Nuvoton | **E‑STOP** (rnbc EStopPort) |
| COM6 | Nuvoton | **Cảm biến nhiệt‑ẩm DWST5** (Modbus RTU, rnbc EnvSensorPort) |
| COM7–8 | USB‑SERIAL CH340 (wch.cn) | 2 adapter USB‑serial |

### 2.3 Ghi chú CAN (quan trọng)
PC **không có card CAN**. Toàn bộ CAN BMS đi **TCP qua card Realtek (Ethernet 3) → 2× ZLG CANET** (Ethernet↔CAN) → 8 bus CAN vật lý. Victor cũng qua Ethernet (SCPI/TCP .3/.4:8010). → CAN & máy phát đều "ảo hoá" qua Ethernet, không qua card chuyên dụng.

## 3. BẢN ĐỒ IO — PCI‑1734 (32 kênh DO)
`IDOn` = DOn (point n+1). "Close/Open" = đóng/mở tiếp điểm.

| DO | Tên | Mục đích | Dùng? |
|---|---|---|---|
| DO0 | CH1‑C1 | Contactor C1 kênh 1 | ✅ |
| DO1 | CH1‑R1 | Relay R1 kênh 1 | ✅ |
| DO2 | CH1‑BMS+ | Cấp nguồn BMS kênh 1 | ✅ |
| DO3 | CH1‑KL15 | Đánh thức BMS (KL15) kênh 1 | ✅ |
| DO4 | Red light | Đèn đỏ (tháp tín hiệu) | ✅ |
| DO5 | Yellow light | Đèn vàng | ✅ |
| DO6 | Green light | Đèn xanh | ✅ |
| DO7 | Buzzer | Còi báo | ✅ |
| DO8 | CH2‑C1 | Contactor C1 kênh 2 | ✅ |
| DO9 | CH2‑R1 | Relay R1 kênh 2 | ✅ |
| DO10 | CH2‑BMS+ | Cấp nguồn BMS kênh 2 | ✅ |
| DO11 | CH2‑KL15 | Đánh thức BMS kênh 2 | ✅ |
| DO12 | B1 | **KHÔNG nối đi đâu** (đã test confirm) | ❌ |
| DO13 | B2 | **KHÔNG nối** (đã test confirm) | ❌ |
| DO14 | B3 | **KHÔNG nối** (đã test confirm) | ❌ |
| DO15 | B4 | **KHÔNG nối** (đã test confirm) | ❌ |
| DO16 | CH3‑C1 | Contactor C1 kênh 3 | ✅ |
| DO17 | CH3‑R1 | Relay R1 kênh 3 | ✅ |
| DO18 | CH3‑BMS+ | Cấp nguồn BMS kênh 3 | ✅ |
| DO19 | CH3‑KL15 | Đánh thức BMS kênh 3 | ✅ |
| DO20 | — | KHÔNG DÙNG | ❌ |
| DO21 | — | KHÔNG DÙNG | ❌ |
| DO22 | — | KHÔNG DÙNG | ❌ |
| DO23 | — | KHÔNG DÙNG | ❌ |
| DO24 | CH4‑C1 | Contactor C1 kênh 4 | ✅ |
| DO25 | CH4‑R1 | Relay R1 kênh 4 | ✅ |
| DO26 | CH4‑BMS+ | Cấp nguồn BMS kênh 4 | ✅ |
| DO27 | CH4‑KL15 | Đánh thức BMS kênh 4 | ✅ |
| DO28 | — | KHÔNG DÙNG | ❌ |
| DO29 | — | KHÔNG DÙNG | ❌ |
| DO30 | — | KHÔNG DÙNG | ❌ |
| DO31 | — | KHÔNG DÙNG | ❌ |

### Tóm tắt IO
- **Dùng: 20/32** = 4 channel × {C1, R1, BMS+, KL15} (16) + tháp đèn/còi kênh‑1 (DO4‑7).
- **Không dùng: 12/32** = **DO12‑15 (B1‑B4, không nối — đã confirm)**, **DO20‑23**, **DO28‑31**.
- Mỗi channel test cần đóng **BMS+ + KL15** để đánh thức BMS (liên quan test không‑pack / E52).
