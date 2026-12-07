# HW-10 — TỦ / CABINET — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Bố trí tủ, phân phối điện, đi dây, nhiệt, danh mục đóng cắt. Kế thừa sơ đồ khối HW-00.

## 1. Bố trí tủ (1 tủ 4 kênh)
```
[Quạt thông gió đỉnh]
[Khoang HV]  B3 AC/DC ×? · B4 DC/DC ×4 · B14 precharge · bus DC
[Khoang điều khiển]  B1 controller · B2 bridge · B5 relay · B6 sensing · B7 safety · B8 BMS iface · B10 PSU
[Mặt trước]  B16 E-STOP/Start · B9 HMI · đèn tháp · cọc pack 1-4 · MCCB
```

## 2. Phân phối điện
- Lưới 3P 380V → MCCB → EMI filter → contactor lưới → B3 AC/DC (bus DC) + B10 PSU (1 pha).
- E-STOP loop cắt contactor lưới + disable gate (B7).

## 3. Đi dây & nối đất
- HV (bus DC/pack): dây riêng, mã màu, tiết diện theo 150A; điều khiển: harness riêng (SPI/CAN/RS485/UART/GPIO).
- Nối đất/bonding IEC 60364; khe hở/đường rò IEC 60664.

## 4. Nhiệt
- Quạt (B15) điều khiển theo nhiệt (NTC); kênh HV có cảm biến + dòng gió.

## 5. An toàn & chuẩn
- 2 lớp E-STOP, IMD, interlock, precharge, fuse/MCCB, contactor aux. Chuẩn IEC 61010/60664/62477/61000.

*Hết HW-10. Mô hình 3D tủ PoC: `cad/cabinet/` (cabinet.step + cabinet-iso.svg).*
