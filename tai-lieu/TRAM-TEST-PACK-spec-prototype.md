# TRẠM TEST PACK — SPEC & PROTOTYPE 1 KÊNH (buildable) — NỘI BỘ R&B

> Bước 1–2 của lộ trình: biến kiến trúc thành quyết định mua‑làm‑được. **Số liệu mặc định rút từ A9 — anh xác nhận/chỉnh ở cột "Chốt?".** Clean‑room (không chép code/DBC Sinexcel/VinFast). 29/11/2026.

## A. SPEC HỆ THỐNG (cần chốt trước khi mua linh kiện)
| Hạng mục | Đề xuất mặc định (từ A9) | Chốt? |
|---|---|---|
| Số kênh/tủ | 4 kênh độc lập | ⬜ |
| Dải điện áp/kênh | 0–1000V DC (pack HV) | ⬜ |
| Dòng/kênh | ±150A (sạc & xả) | ⬜ |
| Công suất/kênh | ~150kW (tùy module) | ⬜ |
| Chế độ test | CC / CV / CP / REST / LOOP; xả tái sinh về lưới | ⬜ |
| Độ chính xác đo | áp ±0.05%FS, dòng ±0.1%FS (đề xuất) | ⬜ |
| **BMS pack mục tiêu** | **CAN‑FD 500k/2M** (đời EV mới) | ⬜ (CAN‑FD / CAN / 485 / đa) |
| Số pack đồng thời | 4 (1/kênh) | ⬜ |
| Nền tảng điều khiển | SBC Linux + MCU bridge (như A9) | ⬜ (hay 1‑MCU gọn hơn) |
| Tích hợp MES/WMS | có (Ethernet) | ⬜ |
| Môi trường | buồng nhiệt (option) | ⬜ |

## B. PROTOTYPE 1 KÊNH — khối & linh kiện (để dựng bench trước)
```
   [PC test] ──Eth──► [Controller SBC Linux] ──SPI──► [Module cầu MCU G4]
                              │  │  │                      │ 3×CAN-FD
                           UART│  │RS485/CAN            ┌───┴── pack / BMS giả
                           [HMI]│  └──► [AC/DC]+[DC/DC]  │ (CAN-FD)
                                └──► relay kênh ──► [Contactor C1][R1][BMS+][KL15]
                                                   [đo V/I/T] ──► pack
   E-STOP ─► controller(EPO) + ─► cắt nguồn cứng
```
| Khối | Linh kiện đề xuất (hãng‑mở, tự chọn) | Ghi chú |
|---|---|---|
| **Controller** | SBC Cortex‑A (STM32MP135/157, i.MX8M‑mini, RK3568, Rpi CM4) | Linux, SPI master, ≥2 Eth |
| **Module cầu** | MCU **STM32G431/G474** (3×FDCAN) + transceiver CAN‑FD cách ly (vd TJA1443/ISO1042) | SPI slave lên controller |
| **Cách ly CAN** | digital isolator (ISO1042 tích hợp) + DC/DC cách ly 5V | mỗi kênh cách ly |
| **AC/DC** | module PFC hai chiều 1000–1500V (mua OEM) | RS485/CAN, addr DIP |
| **DC/DC** | module hai chiều 1000V/150A (mua OEM) | CAN nội, addr |
| **Relay kênh** | contactor HV (Gigavac/宏发) + relay tín hiệu BMS+/KL15 | có aux phản hồi |
| **Đo** | shunt/hall + ADC cách ly (vd ADS1256/AMC1304) | độ chính xác theo spec |
| **An toàn** | IMD (Bender IR155/ISO685‑class), cầu chì HV, E‑STOP 2 kênh | fail‑safe mở contactor |
| **HMI** | màn UART thông minh (DGUS‑class) **hoặc** HDMI+Qt | 12–24V |
| **CAN↔Eth** (nếu PC cần thấy bus) | gateway CANET (ZLG‑class) | option |

## C. PHÂN RÃ PHẦN MỀM (3 codebase RIÊNG của anh)
1. **Firmware module cầu (G4, bare‑metal/HAL):** strap chọn chế độ → FDCAN/USART RX → **engine giải DBC tổng quát** (bảng signal của anh) → SPI slave đẩy lên controller. + IWDG + CRC.
2. **App controller (Linux C/C++):** state machine step, gom BMS, điều khiển nguồn/relay, an toàn (EPO/alarm), server giao thức cho PC. Rootfs read‑only, update USB ký số.
3. **App host (PC):** soạn/chạy step, đa kênh, biểu đồ, DB (MySQL/PG), MES. + **mô phỏng BMS giả** để test không cần pack.

## D. THỨ TỰ DỰNG BENCH (giảm rủi ro)
1. **BMS giả + module cầu + controller:** chứng minh đọc CAN‑FD → giải DBC → lên controller (chưa có công suất). *An toàn, điện áp thấp.*
2. Thêm **1 cặp AC/DC + DC/DC** điều khiển qua controller, tải giả (điện trở/điện tử) — chưa pin thật.
3. Thêm **kênh relay + đo**, chạy step CC/CV với **pack thử điện áp thấp**.
4. **An toàn đầy đủ** (E‑STOP 2 đường, IMD, interlock) → mới lên pack HV thật.
5. Nhân 1 kênh → 4 kênh → tủ.

## E. CẦN ANH CHỐT (để mình làm bước kế)
1. **Số kênh + dải V/I** (cột "Chốt?" mục A).
2. **BMS pack mục tiêu:** CAN‑FD / CAN classic / RS485 / đa giao thức?
3. **Nền tảng:** theo A9 (SBC + G4 bridge) hay gọn hơn (1 MCU)?
4. Mua module nguồn OEM hay tự thiết kế AC/DC‑DC/DC?

→ Chốt xong, mình bắt đầu **(bước D1):** khung firmware module cầu + bộ mô phỏng BMS giả để anh dựng bench đầu tiên.
