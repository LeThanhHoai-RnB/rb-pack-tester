# HW-12 — CONNECTOR & PINOUT CHUẨN TOÀN TỦ (clean-room)

> NỘI BỘ Red-Blue. **Bản đặc tả đấu nối board-to-board** để EE dựng harness + firmware khớp pin. Pinout là **đại diện** (chốt cuối bằng CubeMX/datasheet). Đọc kèm `HW-00` (sơ đồ khối) + `spi_proto.h`/`comm_proto.h` (firmware).

---

## 1. Quy ước chung
- Connector 2.54 mm (header/IDC). Nguồn + GND luôn đi kèm mỗi connector.
- Mức logic 3.3V; tín hiệu HV/cách ly có ký hiệu `[ISO]`.
- Cặp vi sai (CAN/RS485/SPI) đi dây xoắn đôi; CAN có **120Ω terminator** 2 đầu bus.
- Mỗi connector ghi rõ **hướng** (master/slave) + **voltage** để tránh cắm nhầm.

---

## 2. SPI — B1 Controller ↔ B2 Bridge (8 chân, 1x08)

| Pin | Tín hiệu | Hướng (B1=master) | Ghi chú |
|---|---|---|---|
| 1 | SCK | out | clock |
| 2 | MISO | in | B2→B1 (slave out) |
| 3 | MOSI | out | B1→B2 |
| 4 | CS | out | chip-select (nô lệ) |
| 5 | STRAP0 | out | đọc loại module (D1/D2) |
| 6 | STRAP1 | out | — |
| 7 | +3V3 | — | cấp nguồn logic |
| 8 | GND | — | — |

→ Khung SPI: `spi_proto.h` (CRC16, khung trạng thái B2→B1).

---

## 3. CAN nội — B1 ↔ B3/B4/B5 (3 chân, 1x03)

| Pin | Tín hiệu | Ghi chú |
|---|---|---|
| 1 | CAN_H | vi sai H |
| 2 | CAN_L | vi sai L |
| 3 | GND | tham chiếu |

- **1 Mbit/s** (DC/DC) / **500k** (tùy module). J1939-class ID (xem `HW-03`/`PM-03`).
- Mỗi đầu bus chấm 120Ω. Khung setpoint/đo: `comm_proto.h`.

---

## 4. RS485 — B1 ↔ B3 (dự phòng, 3 chân, 1x03)

| Pin | Tín hiệu | Ghi chú |
|---|---|---|
| 1 | A | dương |
| 2 | B | âm |
| 3 | GND | — |

- Modbus RTU (FC 1–6/0F/10) — tương thích module AC/DC OEM; CRC16.

---

## 5. UART — B1 ↔ B9 HMI (4 chân, 1x04)

| Pin | Tín hiệu | Ghi chú |
|---|---|---|
| 1 | TX | B1→HMI |
| 2 | RX | HMI→B1 |
| 3 | +5V | cấp nguồn |
| 4 | GND | — |

---

## 6. GPIO an toàn — B1 ↔ B5/B7 (16 chân, 2x08)

| Pin | Tín hiệu | Hướng | Ghi chú |
|---|---|---|---|
| 1 | EPO_IN | in | E-STOP từ B7 |
| 2 | ILOCK_IN | in | interlock cửa |
| 3 | FUSE_FAULT | in | cầu chì |
| 4 | IMD_FAULT | in | cách điện |
| 5 | LAMP_RED | out | đèn tháp đỏ |
| 6 | LAMP_YEL | out | vàng |
| 7 | LAMP_GRN | out | xanh |
| 8 | BUZZER | out | còi |
| 9 | RELAY_C1 | out | lệnh contactor C1 |
| 10 | RELAY_R1 | out | precharge R1 |
| 11 | RELAY_BMS+ | out | cấp nguồn BMS |
| 12 | RELAY_KL15 | out | đánh thức BMS |
| 13-14 | +24V / +12V | — | nguồn relay/đèn |
| 15-16 | GND | — | — |

---

## 7. CAN-FD — B2 Bridge ↔ B8 BMS iface (3 chân, 1x03, [ISO])

| Pin | Tín hiệu | Ghi chú |
|---|---|---|
| 1 | CAN_H | 500k/2M, ISO/non-ISO theo pack |
| 2 | CAN_L | — |
| 3 | GND | tham chiếu cách ly |

→ B8 cách ly galvanic trước khi ra pack; BMS+/KL15 qua B5.

---

## 8. Analog/đo — B6 Sensing ↔ B1/B4 (6 chân, 1x06)

| Pin | Tín hiệu | Ghi chú |
|---|---|---|
| 1 | V_SENSE | điện áp (đã chia/ADC) |
| 2 | I_SENSE | dòng (shunt/hall) |
| 3 | T_SENSE | nhiệt độ |
| 4 | SPI_SCK / AIN | tùy ADC |
| 5 | SPI_MISO / AIN | — |
| 6 | GND | — |

---

## 9. Bảng tóm tắt bus (ma trận)

| Từ | Tới | Bus | Số chân | Terminator |
|---|---|---|---|---|
| B1 | B2 | SPI | 8 | — |
| B1 | B3/B4 | CAN nội | 3 | 120Ω 2 đầu |
| B1 | B3 | RS485 (dự phòng) | 3 | 120Ω |
| B1 | B9 | UART | 4 | — |
| B1 | B5/B7 | GPIO an toàn | 16 | — |
| B2 | B8 | CAN-FD | 3 | 120Ω |
| B6 | B1/B4 | Analog/SPI | 6 | — |

---

## 10. Quy tắc đấu dây (harness)
1. Dây HV (bus DC/pack) **tách riêng**, mã màu, tiết diện theo dòng; không chung bó với tín hiệu.
2. CAN/RS485/SPI = cáp xoắn đôi có shield; shield nối đất 1 đầu.
3. Nguồn điều khiển (24/12/5/3.3V) đi bó riêng; mỗi connector có GND sát nguồn.
4. Dán nhãn 2 đầu cáp theo mã `B<board>.<conn>` (vd `B1.J1 ↔ B2.J1`).

*Hết HW-12. Khớp firmware: `spi_proto.h`, `comm_proto.h`, `hw_config.h`.*
