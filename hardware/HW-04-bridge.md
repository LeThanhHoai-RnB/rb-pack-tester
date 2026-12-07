# HW-04 — BRIDGE CAN/RS485 (B2) — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Khung thiết kế board **B2 Bridge** = **base board + module CAN/RS485 xếp chồng (mezzanine)**. Giữ nguyên lý A9: mỗi module 1 G4, firmware chung chọn D1/D2 bằng **2 chân strap**.

## 1. Vai trò
- Nhận **28 ID BMS CAN-FD** → giải DBC (bit-extract+scale+range-check) → **SPI slave** đẩy signal đã giải + cờ hợp lệ lên B1 (master).
- 3 kênh/module; hoặc chạy RS485 (D2) cho pack dùng 485.

## 2. Kiến trúc stack
```
[base board B2-base] ── mezzanine ── [module G4 #1] (CAN-FD/RS485, strap D1/D2)
                                     [module G4 #2]
                                     [module G4 #3]
```
- Base: nguồn 3.3V, SPI bus (đa nô lệ), connector ra B1 + ra B8 (BMS iface).
- Mỗi module: **1× STM32G474** + 3×CAN-FD transceiver (ISO1042-class, cách ly) **hoặc** 3×RS485 (MAX3485-class) — chọn bằng 2 chân GPIO strap (đọc lúc boot).

## 3. Linh kiện module (BOM khung)
| Ref | Linh kiện | Ghi chú |
|---|---|---|
| U1 | STM32G474 (LQFP) | 3×FDCAN + SPI slave + IWDG + CRC |
| U2/U3/U4 | CAN-FD transceiver cách ly (ISO1042-class) + DC/DC iso 5V | mỗi kênh cách ly |
| (D2) | RS485 transceiver ×3 | thay thế nếu strap = D2 |
| J1 | SPI (1x08: SCK/MISO/MOSI/CS/STRAP0/1/+3V3/GND) | khớp B1 J1 |
| J2 | CAN conn ×3 (H/L/GND + 120Ω terminator) | ra B8 |
| C* | decap 100nF | — |

## 4. Cơ chế (nguyên lý từ V10431 — viết mới)
- **Mode-select:** 2 chân strap (0,0)=D1 FDCAN, (0,1)=D2 RS485, (1,1)=mode2 (aux).
- **Đường dữ liệu:** FDCAN RX (ngắt) → `dbc_decode` (khớp ID → trích bit theo endian/dấu → scale/offset → kiểm min/max → cờ `received|valid`) → buffer → SPI slave → B1.
- **Theo dõi tươi:** timestamp mỗi DBC; không có khung mới → cờ `stale` (bài học E52: B1 tự quyết timeout).
- **Lọc khung:** TxID/LEN/CRC sai → loại + đếm lỗi. IWDG + flash lưu bảng DBC.

## 5. Firmware
- `firmware-bridge/`: `dbc_decode.c` (LE/BE+sign+scale+range+stale), `spi_proto.h` (CRC16), `bridge_main.c` (strap+FDCAN+SPI+IWDG), `hal_glue.c`.

*Hết HW-04. CAD PoC: `cad/bridge/` (17 linh kiện, Freerouting 0 unrouted).*
