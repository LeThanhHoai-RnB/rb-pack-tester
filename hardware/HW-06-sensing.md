# HW-06 — SENSING / ĐO LƯỜNG (B6) — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Board **B6 Sensing** đo V/I/T cách ly mỗi kênh, cấp cho B1 (hiển thị) + B4 (vòng điều khiển có phản hồi riêng).

## 1. Vai trò
- Đo **điện áp đầu cực** (0–1000V), **dòng** (±150A), **nhiệt độ** (pack + tủ) mỗi kênh.
- Cách ly galvanic phía HV.

## 2. Giải pháp đo
| Đại lượng | Cảm biến | ADC | Ghi chú |
|---|---|---|---|
| Điện áp | chia áp điện trở chính xác (0.1%) | ADC cách ly (ADS131M08/AMC1304-class) | ±0.05% FS mục tiêu |
| Dòng | shunt + hall (dải rộng) | ADC cách ly | ±0.1% FS |
| Nhiệt độ | NTC/PT100 | ADC + cách ly | — |

## 3. Kết nối
- Ra B1: SPI (hoặc analog → ADC trên B1) / CAN. Nguồn ±5V iso + 3.3V.

## 4. An toàn
- Cách ly iso HV↔điều khiển; khe hở IEC 60664. Shunt cách ly dòng.

*Hết HW-06. CAD PoC: `cad/sensing/`.*
