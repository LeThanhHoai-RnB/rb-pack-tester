# power-module — Module nguồn R&B TỰ LÀM (CLEAN-ROOM, Red-Blue)

> R&B tự thiết kế bộ nguồn (không mua OEM). Đây là **firmware điều khiển** + kiến trúc. **Thiết kế công suất (topo/van/từ/nhiệt/cách ly HV/EMC) và tune gain là của team EE, trên thiết bị thật** — đừng chạy HV bằng gain mẫu ở đây.

## 1. Kiến trúc 2 tầng công suất
```
Lưới 3 pha ─► [AC/DC: PFC HAI CHIỀU] ─► BUS DC (vd 750–1000V) ─► [DC/DC HAI CHIỀU × kênh] ─► PACK
             (grid↔bus, PF~1, tái sinh)                         (CC/CV/CP sạc & xả)
```
- **AC/DC (PFC hai chiều):** giữ bus DC ổn định, trả năng lượng xả về lưới (tái sinh). Topo tham chiếu: 3‑pha 2‑level / Vienna (một chiều) / **T‑type hoặc 2‑level hai chiều** (cần tái sinh). MCU điều khiển riêng.
- **DC/DC (hai chiều, mỗi kênh):** phần làm **CC/CV/CP** thực tế. Topo tham chiếu: **buck‑boost hai chiều interleaved** (nhiều pha) hoặc **DAB** nếu cần cách ly. MCU đề xuất **STM32G4** (HRTIM phân giải cao + ADC nhanh + CORDIC — hợp SMPS).

## 2. Firmware DC/DC (thư mục `dcdc-fw/`) — phần mình làm
- **`control_loop.c`** 🫀 — **vòng CC/CV/CP đa tầng min‑select + anti‑windup**:
  - 3 PI: dòng (CC), áp (CV), công suất (CP). Mỗi bước tính duty của cả 3 → **chọn vòng đòi duty nhỏ nhất** (vòng đang giới hạn cầm lái) → chỉ vòng đó tích phân (các vòng khác freeze = chống windup).
  - Bảo vệ cứng: vượt `v_limit`/`i_limit` → duty=0 + xả tích phân.
  - **✅ Đã kiểm:** mô phỏng sạc pin (C `test_control.c` + cross‑check C#/dotnet) → CC giữ 100A rồi **CV tiếp quản tại 700V, dòng tapering** → `PASS`.
- **`comm_proto.c`** — CAN slave khớp `controller/power_ctrl.c` (nhận lệnh mode/setpoint/limit, gửi đo về).
- **TODO HAL (CubeMX G4):** HRTIM sinh PWM theo `duty`, ADC đồng bộ đo V/I (nhanh), gọi `dcdc_ctl_step()` trong **ngắt điều khiển** (vd 20–100kHz), OV/OC/OT phần cứng (comparator → ngắt PWM), CAN.

## 3. Vòng điều khiển — nguyên lý (quan trọng)
```
đo V,I ─► [CC: PI(i_set-i)]─┐
          [CV: PI(v_set-v)]─┼─► min ─► duty ─► HRTIM PWM ─► tầng công suất ─► pack
          [CP: PI(p_set-vi)]─┘         (anti-windup: chỉ vòng chọn tích phân)
```
- Sạc: CC đến khi áp chạm `v_set` → CV tự tiếp quản (dòng giảm). CP giới hạn công suất khi cần.
- Xả: cấu trúc đối xứng (đảo dấu/hướng van) — map ở lớp PWM theo topo (TODO).

## 4. Bảo vệ (phần cứng + firmware)
- **Phần cứng (ưu tiên):** OV/OC/OT bằng comparator → chặn PWM (HRTIM fault input) **không qua CPU**; desat van; cách ly HV.
- **Firmware:** giới hạn `v_limit/i_limit` trong `dcdc_ctl_step`, giám sát, báo lỗi về controller; soft‑start; precharge bus.
- Phối hợp với **safety supervisor** ở controller (E‑STOP/IMD/interlock).

## 5. Chạy test (PC)
```bash
cd dcdc-fw
gcc -Iinc src/control_loop.c test/test_control.c -o test_control -lm && ./test_control   # == PASS ==
```

## Ranh giới
- Firmware điều khiển (ở đây) = mình giúp. **Thiết kế mạch công suất HV, chọn van/từ/tản nhiệt, cách ly, EMC, chứng nhận an toàn = team EE của anh.** Gain PI mặc định chỉ để test logic — **tune trên phần cứng thật** (bode/step‑response), bắt đầu công suất thấp.
- Clean‑room: code/giao thức mới; không nạp vào thiết bị bên thứ ba.
