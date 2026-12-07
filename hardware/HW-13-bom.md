# HW-13 — BOM LINH KIỆN (gợi ý part — clean-room)

> NỘI BỘ Red-Blue. **BOM cấp linh kiện** (gợi ý class/part) cho EE mua/đặt hàng. Part là **gợi ý tương đương** — EE chốt cuối theo datasheet + nguồn cung. Đọc kèm `HW-00` (BOM cấp board) + `HW-12` (pinout).

---

## 1. B1 Controller (SBC carrier)
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| U1 | SoM Linux Cortex-A | MYIR / i.MX8M-Mini / RK3568 | theo chọn nền tảng |
| U2 | MCU an toàn | STM32G071/G0B1 (LQFP-48) | E-STOP/watchdog |
| U3 | CAN xcvr | TJA1443 (SOIC-8) | CAN-FD |
| U4 | RS485 xcvr | MAX3485 (SOIC-8) | — |
| U5 | 3V3 LDO | AMS1117-3.3 / TPS73533 (SOT-223) | 5V→3V3 |
| J5/J6 | RJ45 | RJHSE-538X | 2× Eth |
| J7 | USB A | Molex 105057 | — |
| C* | 100nF | 0402 | decap |

## 2. B2 Bridge (module G4)
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| U1 | MCU | STM32G474 (LQFP-128/64) | 3×FDCAN + SPI + IWDG |
| U2-U4 | CAN-FD xcvr cách ly | ISO1042 (SOIC-8) + DC/DC iso 5V (B0505S) | mỗi kênh cách ly |
| (D2) | RS485 xcvr | MAX3485 ×3 | strap D2 |
| R | terminator | 120Ω | 2 đầu bus |
| J1 | SPI | header 1x08 | khớp B1 |
| C* | 100nF | 0402 | decap |

## 3. B3 AC/DC PFC (mạch công suất — EE review)
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| U1 | MCU | STM32G474 (HRTIM) | điều khiển PFC |
| Q | van công suất | SiC MOSFET 1200–1700V | theo bus |
| D | diode | SiC Schottky | — |
| L | cuộn kháng PFC | — | EE tính |
| driver | gate | UCC21520-class (cách ly) | — |
| C bus | tụ DC-link | film + electrolytic | — |

## 4. B4 DC/DC (mạch công suất — EE review)
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| U1 | MCU | STM32G474 (HRTIM+CORDIC) | vòng CC/CV/CP |
| Q | van | SiC MOSFET/IGBT | cầu PSFB/DAB |
| T | biến áp | — | EE tính |
| L | inductor | — | EE tính |
| driver | gate | UCC21520-class | cách ly |
| sense | ADC cách ly | AMC1304/ADS131M08 | V/I |

## 5. B5 Relay/Contactor
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| U1 | MCU/shift | STM32G0 / 74HC595 | lệnh + feedback |
| driver | | ULN2803 (darlington) | kéo cuộn relay |
| K | relay tín hiệu | G5V-1 / tương đương | BMS+/KL15 |
| Q | MOSFET | low-side logic | đèn tháp/còi |
| ISO | opto | TLP185 | cách ly lệnh |
| D | diode flyback | 1N4148/1N4007 | chống sụt áp |

## 6. B6 Sensing
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| ADC | cách ly | AMC1304 / ADS131M08 | V/I/T |
| R | chia áp chính xác | 0.1% | đo V |
| shunt | | — | đo I |
| T | cảm biến nhiệt | NTC/PT100 | — |
| ISO | DC/DC cách ly | ±5V | nguồn phía đo |

## 7. B7 Safety/IMD
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| IMD | giám sát cách điện | Bender IR155 / ISO685-class | — |
| K | relay an toàn | PNOZ-class / tương đương | E-STOP 2 đường |
| Q | MOSFET driver | — | đèn/còi |

## 8. B8 BMS iface
| Ref | Linh kiện | Gợi ý | Ghi chú |
|---|---|---|---|
| U | CAN-FD xcvr cách ly | ISO1042 + B0505S | — |
| R | terminator | 120Ω | — |
| K | relay BMS+/KL15 | từ B5 | đánh thức |

## 9. B9 HMI / B10 PSU (mua OEM)
- B9: màn DWIN-class (DMG10600T070-class) hoặc SBC HDMI+Qt.
- B10: AC/DC module 24V (theo budget) + DC/DC 12V/5V + DC/DC iso ±5/±15V.

---

## Tóm tắt MCU chuẩn hoá (giảm SKU)
| Vai trò | MCU | Lý do |
|---|---|---|
| Bridge/điều khiển nguồn | **STM32G474** | 3×FDCAN + HRTIM + CORDIC + DAC (1 dòng cho B2/B3/B4) |
| An toàn phụ / IO nhỏ | **STM32G0** | rẻ, độc lập, latch E-STOP |

*Hết HW-13. BOM đầy đủ + đặt hàng do EE chốt theo datasheet + nguồn cung thực tế.*
