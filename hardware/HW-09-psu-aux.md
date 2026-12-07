# HW-09 — PSU PHỤ / HOUSEKEEPING (B10) — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Board **B10 PSU phụ** tạo các rail điều khiển từ 1 pha lưới.

## 1. Rail đầu ra
| Rail | Tải | Dự trù |
|---|---|---|
| 24V | contactor/relay (B5), quạt, IMD (B7) | ≥5A |
| 12V | HMI (B9), đèn tháp | ≥2A |
| 5V | SBC (B1), fan ctrl | ≥3A |
| 3.3V | MCU các board | /board (LDO tại chỗ) |
| Aux iso (±5/±15V) | gate driver, sensing | /board |

## 2. Giải pháp
- AC/DC module 24V (công suất theo budget) → DC/DC step-down 12V/5V → LDO 3.3V tại board.
- Aux cách ly: DC/DC module iso riêng cho phần HV.

## 3. An toàn
- MCCB + fuse từng rail; cách ly lưới↔điều khiển.

*Hết HW-09.*
