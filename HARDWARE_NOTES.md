# HARDWARE_NOTES — Dựng bench trạm test pack (clean-room R&B)

Ghi chú đấu dây + trình tự dựng bench cho **prototype 1 kênh** của trạm test pack.
Kiến trúc tham chiếu: `tai-lieu\TRAM-TEST-PACK-kien-truc-tham-chieu.md` + `TRAM-TEST-PACK-spec-prototype.md`.
Code firmware trong repo này (`rb-pack-tester`) là **module cầu (STM32G4)**.

> ⚠️ **Điện áp cao (0–1000V DC, ±150A)**. Trước khi cấp bất kỳ nguồn công suất nào:
> E‑STOP 2 đường + IMD + cầu chì HV + contactor có phản hồi (aux) + interlock cửa tủ **phải hoạt động**.
> Luôn **fail‑safe = mở contactor**.

---

## 1. Kiến trúc bench (1 kênh)

```
  [PC test / BMS giả]                       [Controller SBC Linux]
       │ CAN-FD (500k/2M)                        │ SPI (master)
       ▼                                          ▼
  ┌────────────────────────┐   SPI slave   ┌──────────────────────┐
  │ MODULE CẦU (STM32G4)   │◄─────────────►│  controller          │
  │ 3×FDCAN / 3×RS485      │               │  state machine,      │
  │ (strap chọn chế độ)    │               │  gom BMS, an toàn    │
  └────────────────────────┘               └───┬────────┬─────────┘
        ▲                                      │ RS485/CAN │ UART
        │ CAN-FD                               ▼           ▼
  ┌─────────────┐                     ┌───────────────┐  ┌──────┐
  │ BMS pack    │                     │ AC/DC + DC/DC │  │ HMI  │
  │ (hoặc BMS giả)│                   │ (addr DIP 1..n)│  │ UART │
  └─────────────┘                     └───────────────┘  └──────┘
        E‑STOP ──► controller (EPO)  +  ──► board nguồn (cắt cứng)
```

**Nguyên lý:** tách realtime (G4 xử lý CAN/RS485) khỏi logic (SBC Linux). Cầu nối **SPI master = controller**.

---

## 2. Pin map module cầu (STM32G4) — ĐỀ XUẤT (chốt bằng CubeMX)

> Chỗ này là placeholder trong `inc\hw_config.h`. Chọn chân thật theo part (G431/G474) + sơ đồ.

| Chức năng | Đề xuất | Ghi chú |
|---|---|---|
| Strap mode (2 GPIO) | `PA0`, `PA1` (đọc lúc boot) | `RB_STRAP_PIN_MASK = 0x03` |
| SPI slave (→ controller) | `SPI1`: SCK/`PA5`, MISO/`PA6`, MOSI/`PA7`, NSS/`PA4` | G4 là SPI **slave** |
| FDCAN1 (BMS kênh 1) | `PA11` (RX) / `PA12` (TX) | + transceiver cách ly |
| FDCAN2 (kênh 2) | `PB12` (RX) / `PB13` (TX) | — |
| FDCAN3 (kênh 3) | `PA8` (RX) / `PA15` (TX) | — |
| USART1 (RS485 chế độ D2) | `PB6` (TX) / `PB7` (RX) + `DE/RE` | — |
| IWDG | nội (LSI) | timeout theo `RB_IWDG_TIMEOUT_MS` |

---

## 3. Đấu dây từng khối

### 3.1 BMS ↔ module cầu (CAN‑FD)
- **CAN‑FD**: arbitration **500k / data 2M**; chú ý **ISO vs non‑ISO** phải khớp pack.
- Mỗi kênh: **cách ly galvanic** (digital isolator + DC/DC cách ly 5V, vd `ISO1042`-class) vì pack điện áp cao.
- **Terminator 120Ω** ở 2 đầu bus; sample point theo datasheet transceiver.

### 3.2 Module cầu ↔ Controller (SPI)
- G4 = **SPI slave**, controller = master. Chốt: CPOL/CPHA, tốc độ, kích thước khung (`RB_SPI_MAX_FRAME_BYTES`).
- Thêm 1 chân **interrupt/ready** (tùy chọn) để G4 báo "có dữ liệu BMS".

### 3.3 Controller ↔ module nguồn (AC/DC + DC/DC)
- **RS485 hoặc CAN nội**; **địa chỉ DIP/rotary 1..n**, daisy-chain.
- Controller ghi **setpoint (V/I/P) + on/off**; module tự vòng điều khiển, trả đo lường về.

### 3.4 Relay kênh (mỗi kênh)
- **C1** = contactor chính (HV, có aux phản hồi) · **R1** = relay · **BMS+** = cấp nguồn logic BMS · **KL15** = đánh thức BMS.
- **Trình tự bắt buộc:** cấp BMS+ → KL15 → chờ BMS heartbeat → mới cho vào bước. (Tránh bẫy "vào bước lỗi khi không pack".)

### 3.5 E‑STOP (2 đường độc lập)
```
E‑STOP ─┬─► controller (ngõ EPO, phần mềm đọc)  → báo + dừng step
        └─► board nguồn (cắt nguồn CỨNG, độc lập phần mềm) → ngắt công suất
```
- Đường cứng phải cắt được **kể cả khi MCU/SBC treo**.

### 3.6 Đo lường
- **Áp đầu cực** (chia áp + ADC cách ly) · **dòng** (shunt/hall + ADC, vd `AMC1304`/`ADS1256`-class) · **nhiệt độ** (pack + tủ).

### 3.7 HMI
- Màn UART thông minh (DGUS-class, 12–24V) **hoặc** HDMI/LVDS + Qt trên SBC.

---

## 4. Trình tự dựng bench (giảm rủi ro)

| Bước | Nội dung | Điện áp |
|---|---|---|
| **D1** | BMS giả + module cầu + controller: chứng minh đọc CAN‑FD → giải DBC → lên controller | thấp (không công suất) |
| **D2** | Thêm 1 cặp AC/DC + DC/DC, điều khiển qua controller, tải giả | thấp |
| **D3** | Thêm kênh relay + đo, chạy step CC/CV với pack thử áp thấp | thấp |
| **D4** | An toàn đầy đủ (E‑STOP 2 đường, IMD, interlock) | — |
| **D5** | Lên pack HV thật → nhân 1 kênh → 4 kênh → tủ | cao |

**Dùng BMS giả** (`tools\bms_sim.py`) để test D1 không cần pack thật.

---

## 5. Checklist bring-up (D1)

- [ ] Nguồn cấp cho G4 + controller ổn định (3.3V/5V).
- [ ] Strap mode đọc đúng (CAN‑FD vs RS485).
- [ ] `tools\bms_sim.py` phát CAN‑FD → module cầu nhận + decode đúng (`check.ps1` / self‑test).
- [ ] SPI slave gửi BMS đã giải lên controller đúng khung.
- [ ] Watchdog (IWDG) chạy, hết timeout thì reset (kiểm tra bằng cách bỏ feed).
- [ ] E‑STOP (2 đường) báo đúng trên controller + cắt cứng được.
