# HW-00 — TỔNG QUAN PHẦN CỨNG TỦ TEST PACK (CLEAN-ROOM, Red-Blue)

> Tài liệu **thiết kế kỹ thuật** (khung để team EE dựng schematic/PCB/bản vẽ tủ). **KHÔNG phải** file CAD hay thiết kế HV đã chứng nhận — **mạch công suất HV phải được kỹ sư ĐTCS review + validate**. Spec gốc: 4 kênh, 0–1000V DC, ±150A/kênh (chỉnh ở `TRAM-TEST-PACK-spec-prototype.md`).

---
## 1. Danh mục board (BOM cấp board)
| # | Board | Chức năng | MCU/IC chính | Nguồn | Giao tiếp |
|---|---|---|---|---|---|
| B1 | **Controller (SBC)** | não: step engine, an toàn, host | SBC Linux Cortex-A (MYIR/i.MX/RK) | 5V/3.3V | Eth, SPI, UART, RS485 |
| B2 | **Bridge (base board + module STACK)** | base/carrier gắn controller SPI; **module CAN/RS485 xếp chồng (mezzanine)** mỗi module 1 VXL G4 giải DBC | STM32G474/module | 3.3V | SPI(slave) từ base; mỗi module 3×CAN-FD **hoặc** 3×RS485 |
| B3 | **AC/DC PFC** (hai chiều) | lưới↔bus DC, PF~1, regen | STM32G474 + gate driver | 3.3V + aux | CAN, HRTIM |
| B4 | **DC/DC** (hai chiều, ×kênh) | CC/CV/CP sạc/xả | STM32G474 + gate driver | 3.3V + aux | CAN, HRTIM |
| B5 | **Relay/Contactor driver** | C1/R1/BMS+/KL15 + aux fb | driver + opto | 24V/12V | từ controller (GPIO/485) |
| B6 | **Sensing/đo** | V/I/T cách ly mỗi kênh | ADC cách ly (AMC1304/ADS131) | ±5V iso | SPI/analog→MCU |
| B7 | **Safety/IMD** | E-STOP, interlock, cách điện | IMD (IR155/ISO685-class) + logic | 24V | tiếp điểm→controller + cắt cứng |
| B8 | **BMS interface** | cách ly CAN-FD + KL15/BMS+ | ISO1042 + DC/DC iso | iso | CAN-FD↔pack |
| B9 | **HMI** | màn cảm ứng | DWIN-class UART / SBC HDMI | 12V | UART/HDMI |
| B10 | **PSU phụ (housekeeping)** | tạo 24/12/5/3.3V + aux cách ly | AC/DC + DC/DC module | lưới aux | — |
| B11 | **Backplane/Distribution** | nối SPI/CAN/nguồn giữa board | — | — | bus |
| **B12** | **Đo lường V/I/P** | đo điện áp/dòng/công suất mỗi kênh (metering) | ADC cách ly + MCU/DSP | iso | SPI/CAN→controller |
| **B13** | **IMD card / kênh** | giám sát cách điện **TỪNG kênh riêng** (dạng card) | IMD IC (IR155-class) + iso | iso HV | tiếp điểm/analog→controller |
| **B14** | **Precharge AC/DC bus** | nạp tụ bus **4× AC/DC** qua **điện trở + contactor recharge** | contactor + R công suất | iso | lệnh từ controller (GPIO/485) |
| **B15** | **Fan/cooling control** | điều khiển quạt làm mát tủ (PWM/on-off + đọc tốc độ/nhiệt) | MCU/driver + MOSFET | 24V/12V | từ controller |
| **B16** | **E-STOP / Start-Stop panel** | nút E-STOP (2 đường), Start/Stop, đèn báo | tiếp điểm + opto | 24V | →safety(B7)+controller |
| **B10b** | **Cấp nguồn điều khiển/aux** (mở rộng B10) | nguồn **relay trung gian, cuộn DC contactor, quạt, cuộn AC contactor**, logic | AC/DC + DC/DC module + driver | lưới aux | — |

## 2. Sơ đồ khối ĐIỆN tủ (1 kênh minh hoạ; nhân ×4)
```
   LƯỚI 3P 380V ──[MCCB]──[EMI filter]──[contactor lưới]──► B3 AC/DC PFC ──► BUS DC (±, 750–1000V)
         │                                   (B10 PSU phụ lấy 1 pha)              │
   [E-STOP loop]                                                                  ▼
         │                                                        ┌── B4 DC/DC (kênh1) ──[shunt]──[C1 contactor]──► cọc PACK+
   B7 Safety ─ cắt cứng ───────────────────────────────┐         │   (B6 sensing V/I/T)     [R1 precharge]
         │ (EPO tín hiệu)                                │         │                          [B5 relay: BMS+/KL15]
         ▼                                               ▼         └── ... kênh 2,3,4
   B1 Controller ──SPI──► B2 Bridge ──3×CAN-FD──► B8 BMS iface ──► PACK BMS
         │  └─ CAN/RS485 ► B3,B4,B5   └─ Eth ► Host PC      └─ IMD (B7) đo cách điện bus↔đất
         └─ UART ► B9 HMI
```
- **BUS DC** dùng chung cho 4 DC/DC (hoặc bus riêng/kênh tuỳ cách ly — quyết ở HW-01/02).
- **E-STOP 2 đường:** (1) tín hiệu → B1 (EPO); (2) cắt **contactor lưới + disable gate** bằng phần cứng (không qua CPU).

## 3. Phân bổ công suất (power budget — sơ bộ)
| Rail | Nguồn | Tải chính | Dự trù |
|---|---|---|---|
| **Công suất**: BUS DC 750–1000V | B3 PFC | 4× B4 DC/DC (≤150kW/kênh) | theo định mức van |
| 24V | B10 | contactor/relay (B5), quạt, IMD (B7) | ≥5A |
| 12V | B10 | HMI (B9), đèn tháp | ≥2A |
| 5V | B10 | SBC (B1), fan ctrl | ≥3A |
| 3.3V | LDO/DCDC trên board | MCU (B2/B3/B4), logic | /board |
| **Aux cách ly** (±5V/±15V iso) | B10 + iso/board | gate driver, sensing cách ly | /board |
- **Cách ly:** mỗi board phía HV (B3/B4/B6/B8) phải cách ly galvanic giữa phần điều khiển (3.3V, nối controller) và phần công suất/pack. Khe hở/đường rò theo **IEC 60664** cho cấp áp 1000–1500V.

## 4. Ma trận giao diện (board ↔ board)
| Từ | Tới | Bus | Nội dung |
|---|---|---|---|
| B1 | B2 | **SPI** | controller=master đọc khung trạng thái (spi_proto.h) |
| B1 | B3,B4 | **CAN nội** (hoặc RS485) | setpoint/on-off + đo về (comm_proto.h / power_ctrl.c) |
| B1 | B5 | GPIO/RS485 | lệnh relay C1/R1/BMS+/KL15; đọc aux fb |
| B1 | B7 | GPIO | EPO in, door, fuse, IMD fault, lệnh đèn/còi |
| B1 | B9 | UART | giao thức màn (DGUS-class) |
| B2 | B8 | **3×CAN-FD** | 500k/2M, ISO/non-ISO theo pack |
| B6 | B4/B1 | SPI/analog | đo V/I/T mỗi kênh |
| B3/B4 | gate | PWM+fault | HRTIM→gate driver; comparator OV/OC→fault |

## 5. Nối với firmware (repo này)
- B2 ↔ `firmware-bridge/` · B3 ↔ `power-module/acdc-fw/` · B4 ↔ `power-module/dcdc-fw/` · B1 ↔ `controller/` · Host ↔ `host/`.
- Connector/pinout + thanh ghi CAN-ID điền khớp `hw_config.h` + `cubemx-*.md`.

## 6. An toàn & chuẩn (xuyên suốt)
- 2 lớp E-STOP độc lập; IMD giám sát cách điện liên tục; OV/OC/OT bằng comparator→PWM fault; precharge bus; fuse/MCCB; contactor có aux; interlock cửa.
- Chuẩn tham chiếu: **IEC 61010** (thiết bị đo), **IEC 60664** (cách ly), **IEC 62477** (bộ biến đổi công suất), LVD/EMC (IEC 61000), nối đất/bonding theo IEC 60364.

## 7. Tài liệu phần cứng tiếp theo (sẽ viết)
- `HW-01-acdc-pfc.md` — thiết kế chi tiết AC/DC PFC (topo, tính toán, van, từ, điều khiển, bảo vệ, connector).
- `HW-02-dcdc.md` — thiết kế chi tiết DC/DC hai chiều.
- `HW-03-controller.md`, `HW-04-bridge.md` (**base board + module CAN/RS485 XẾP CHỒNG mezzanine, nối board-to-board connector — mỗi module 1 VXL G4, firmware chung chọn D1/D2 bằng strap**, như kiến trúc A9), `HW-05-relay-io.md`, `HW-06-sensing.md`, `HW-07-safety-imd.md`, `HW-08-bms-iface.md`, `HW-09-psu-aux.md`.
- `HW-10-cabinet.md` — bố trí tủ, phân phối điện, đi dây/harness, nối đất, nhiệt, danh mục thiết bị đóng cắt.

> ⚠️ Mọi phần HV: khung tính toán ở đây là điểm khởi đầu kỹ thuật, **không thay cho review của kỹ sư ĐTCS và thử nghiệm trên thiết bị thật**.
