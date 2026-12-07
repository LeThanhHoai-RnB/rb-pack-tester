# HW-08 — BMS INTERFACE (B8) — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Board **B8 BMS interface** = cách ly CAN-FD + đánh thức BMS (BMS+/KL15). Nằm giữa bridge (B2) và pack.

## 1. Vai trò
- Cách ly galvanic giữa bus điều khiển (3.3V) và pack (HV).
- Cấp **BMS+** (nguồn logic BMS) + **KL15** (đánh thức) đúng trình tự.
- CAN-FD 500k/2M, ISO/non-ISO theo pack, 120Ω terminator.

## 2. Linh kiện
- CAN-FD transceiver cách ly **ISO1042-class** + DC/DC cách ly 5V (mỗi kênh).
- Relay BMS+/KL15 (từ B5 lệnh) + opto feedback.
- Header CAN-FD (H/L/GND) + BMS+/KL15.

## 3. Kết nối
- B2 (3×CAN-FD) → B8 cách ly → pack. B5 (BMS+/KL15 lệnh) → B8.

## 4. An toàn
- Cách ly HV↔điều khiển IEC 60664; khe hở/đường rò đủ 1000–1500V.

*Hết HW-08.*
