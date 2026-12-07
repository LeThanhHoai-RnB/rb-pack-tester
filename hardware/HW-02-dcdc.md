# HW-02 — DC/DC HAI CHIỀU (B4) — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Khung thiết kế cho **board B4 DC/DC** (1 kênh; nhân ×4). Kế thừa nguyên lý đã RE từ M1402F1271 (firmware F2837xD) — **không chép code/pinout**. **Mạch HV phải EE ĐTCS review.**

## 1. Vai trò & thông số mục tiêu
- Sạc/xả có điều khiển **CC/CV/CP**; đầu vào bus DC 750–1000V, đầu ra 0–1000V, dòng ±150A.
- 2 chiều (sạc từ bus → pack; xả từ pack → bus).

## 2. Topology đề xuất (điểm khởi đầu — EE chốt)
- **Cầu full-bridge pha dịch (PSFB) hoặc DAB (dual active bridge)** cách ly, 2 chiều. Lựa chọn theo dải áp/dòng: PSFB đơn giản (dải hẹp), DAB linh hoạt (dải rộng, ZVS 2 chiều).
- Chỉnh lưu đồng bộ (SR) phía pack; inductor + tụ lọc.

## 3. Khối chính
| Khối | Linh kiện/giải pháp | Ghi chú |
|---|---|---|
| Điều khiển | **STM32G474** (HRTIM + CORDIC + DAC) | 1 MCU/kênh |
| Gate driver | half-bridge driver cách ly (vd UCC21520-class) | iso 2.5kV+ |
| Van công suất | SiC MOSFET (1200–1700V) / IGBT | theo điện áp bus |
| Đo dòng/áp | shunt/hall + ADC cách ly (AMC1304-class) | vòng điều khiển |
| Bảo vệ | comparator OV/OC/OT → **force trip PWM** (TZ) | phần cứng, không qua MCU |
| Giao tiếp | **CAN nội** (J1939-class) + RS485 dự phòng | setpoint/đo về |

## 4. Vòng điều khiển (nguyên lý từ RE C28x — viết mới)
```
ADC (V/I) → EMA lọc (α=0.05) → scale tuyến tính (y=a·x+b) → clamp [min,max] → duty → ePWM (dead-band)
+ min-select CC/CV/CP (3 vòng chọn min) → hạn chế dòng/áp/công suất
```
- **CC/CV/CP:** 3 bộ bù song song, chọn min (không chồng lấn); slew-rate giới hạn setpoint.
- **Alarm:** 48-bit → phân loại → **trip ePWM1-4** (tắt nguồn) + báo CAN. Debounce ngưỡng.

## 5. Kết nối (connector)
- J1 CAN nội (H/L/GND + terminator) → B1. J2 RS485 (A/B/GND) dự phòng.
- J3 nguồn điều khiển 3.3V/aux. J4 bus DC±. J5 pack± + shunt sense. J6 fan + nhiệt.

## 6. An toàn & cách ly
- Cách ly galvanic phần điều khiển ↔ công suất (khe hở/đường rò IEC 60664 cho 1000–1500V).
- OV/OC/OT bằng comparator → PWM fault; fuse; contactor C1 (B5) đóng/mở theo lệnh controller.
- Nạp tụ/precharge qua R (B14) trước khi đóng bus.

## 7. Firmware
- `power-module/dcdc-fw/`: `control_loop` (CC/CV/CP min-select) + `comm CAN` + alarm. (Repo `rb-pack-tester`.)

*Hết HW-02. Bằng chứng nguyên lý: `re_fw_out/BAO-CAO-C28x-DCDC.md`, `re-dcdc-can/BAO-CAO-CAN-DCDC-BMS.md`.*
