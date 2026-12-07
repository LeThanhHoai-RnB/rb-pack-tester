# HW-07 — SAFETY / IMD (B7) — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Board **B7 Safety** = E-STOP 2 đường + IMD (giám sát cách điện) + đèn tháp/còi + interlock. **Fail-safe = mở contactor.**

## 1. Vai trò
- **E-STOP 2 đường độc lập:** (1) tín hiệu → B1 (EPO); (2) **cắt cứng contactor lưới + disable gate** bằng phần cứng (không qua CPU).
- IMD giám sát cách điện bus↔đất liên tục (IR155/ISO685-class).
- Đèn tháp (đỏ/vàng/xanh) + còi; interlock cửa tủ.

## 2. Khối chính
| Khối | Linh kiện | Ghi chú |
|---|---|---|
| E-STOP loop | nút E-STOP (2 NC nối tiếp) + relay an toàn (safety relay) | 2 đường |
| IMD | Bender IR155 / ISO685-class | ngưỡng cách điện, relay báo |
| Interlock | công tắc cửa → relay an toàn | mở cửa = cắt |
| Đèn/còi | driver MOSFET + opto | từ B1/B5 |

## 3. Kết nối
- Vào: E-STOP panel (B16), IMD, interlock. Ra: cắt contactor lưới (B14), báo B1 (GPIO), đèn/còi.

## 4. An toàn
- Relay an toàn có **phản hồi chéo + tự giám sát** (không tự phục hồi khi chưa reset).
- Cắt nguồn cuộn contactor **độc lập MCU** (latch phần cứng).

*Hết HW-07. CAD PoC: `cad/safety-io/`.*
