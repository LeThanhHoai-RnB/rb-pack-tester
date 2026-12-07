# HW-11 — BOM TỔNG HỢP + PINOUT + KẾ HOẠCH KIỂM THỬ (clean-room)

> NỘI BỘ Red-Blue. Bảng tổng hợp cuối cho team EE + kế hoạch kiểm thử phần cứng.

## 1. BOM cấp board (tóm tắt HW-00 + HW-02..HW-10)
| # | Board | MCU/IC chính | Trạng thái CAD |
|---|---|---|---|
| B1 | Controller SBC carrier | SoM Linux + STM32G0 | ✅ gerber+STEP+3D |
| B2 | Bridge (base + module CAN/RS485) | STM32G474 ×N | ✅ gerber+STEP+3D |
| B3 | AC/DC PFC | STM32G474 + driver | ⬜ (chỉ schematic, EE) |
| B4 | DC/DC | STM32G474 + driver | ⬜ (chỉ schematic, EE) |
| B5 | Relay/Contactor driver | driver + opto | ✅ gerber+STEP+3D |
| B6 | Sensing | ADC cách ly | ✅ gerber+STEP+3D |
| B7 | Safety/IMD | safety relay + IMD | ✅ gerber+STEP+3D |
| B8 | BMS interface | ISO1042 + DC/DC iso | ⬜ |
| B9 | HMI | DWIN-class | mua |
| B10 | PSU phụ | AC/DC + DC/DC module | mua |
| B11 | Backplane | — | ⬜ |
| B12-B16 | metering/IMD/precharge/fan/E-STOP | — | ⬜ |

## 2. Pinout giao tiếp chuẩn (khớp firmware)
| Bus | Board | Chân chuẩn | File |
|---|---|---|---|
| SPI | B1↔B2 | SCK/MISO/MOSI/CS/STRAP0/1/+3V3/GND (1x08) | `spi_proto.h` |
| CAN nội | B1↔B3/B4 | H/L/GND + 120Ω | `comm_proto.h` |
| RS485 | B1↔B3 (dự phòng) | A/B/GND | — |
| CAN-FD | B2↔B8 | H/L/GND (500k/2M) | `hw_config.h` |

## 3. Kế hoạch kiểm thử phần cứng (theo độ tăng điện áp)
1. **Điện áp thấp (bench D1):** B2 bridge + bms_sim (CAN-FD giả) → giải DBC đúng → SPI lên B1. (Không công suất.)
2. **Nguồn thấp:** B3/B4 với tải giả (điện trở) → setpoint CC/CV đúng, alarm trip hoạt động.
3. **Kênh relay + đo:** B5/B6 với pack áp thấp → trình tự BMS+/KL15/precharge/C1.
4. **An toàn đầy đủ:** B7 E-STOP 2 đường cắt cứng; IMD báo đúng.
5. **Lên HV thật:** sau khi EE ĐTCS review mạch công suất.

## 4. Ràng buộc
- Mọi mạch HV (B3/B4/B6/B8) **phải EE ĐTCS review + validate** trước khi cấp HV.
- Clean-room: không chép pinout/DBC hãng; pinout là đại diện (chốt bằng CubeMX/datasheet).

*Hết HW-11.*
