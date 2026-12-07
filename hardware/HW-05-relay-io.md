# HW-05 — RELAY/CONTACTOR DRIVER (B5) + ĐÈN BÁO — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Khung thiết kế board **B5 Relay/Contactor driver** (thay bo RLY M200 + phần LED M100 của A9). Gộp relay + đèn/còi về 1 board.

## 1. Vai trò
- Điều khiển relay/contactor kênh: **C1** (contactor chính), **R1** (relay precharge), **BMS+** (cấp nguồn BMS), **KL15** (đánh thức BMS) — mỗi kênh.
- Đọc **aux feedback** của contactor (phản hồi trạng thái).
- Đèn tháp (đỏ/vàng/xanh) + còi.

## 2. Linh kiện chính (BOM khung)
| Ref | Linh kiện | Chức năng |
|---|---|---|
| U1 | MCU nhỏ (STM32G0) hoặc shift-register + driver | nhận lệnh, đọc feedback |
| U2.. | Driver relay ULN2003/2803-class hoặc MOSFET low-side | kéo cuộn relay/contactor |
| K1..K8 | Relay tín hiệu (BMS+/KL15) + relay trung gian | đóng/cắt |
| D1.. | Diode flyback | chống sụt áp cuộn |
| Q1..Q4 | MOSFET công suất | đèn tháp + còi (nếu cần dòng lớn) |
| ISO | optocoupler | cách ly lệnh (nếu cần) |

## 3. Kết nối
- **Vào:** lệnh từ B1 (GPIO qua J8) hoặc RS485 (A/B/GND). Nguồn 24V/12V (cuộn contactor) + 5V/3.3V (logic).
- **Ra:** cọc contactor C1/R1, BMS+, KL15 (mỗi kênh 4 ngõ) + aux feedback; đèn tháp 3 màu + còi.

## 4. Trình tự đóng (bài học E52 — cứng hoá)
```
cấp BMS+ → KL15 (đánh thức) → chờ BMS heartbeat (B1 kiểm) → R1 precharge → C1 đóng
```
- **Không được** đóng C1 khi BMS chưa online (tránh "vào bước lỗi khi không pack").
- Aux feedback của C1 → B1: nếu lệch trạng thái → fault.

## 5. An toàn
- Relay tín hiệu BMS+/KL15 cách ly (opto) với phần contactor HV.
- E-STOP cứng (B7) cắt nguồn cuộn contactor **độc lập** với MCU B5.
- Flyback diode + snubber cho cuộn.

## 6. Firmware/Giao thức
- Lệnh GPIO trực tiếp từ B1 (hoặc RS485 frame `7E40`+CRC16 như đã RE — nhưng viết mới). Map DO: CH kênh DO0-3 = C1/R1/BMS+/KL15.

*Hết HW-05. CAD PoC: `cad/relay-io/` + `cad/safety-io/` (đèn/còi).*
