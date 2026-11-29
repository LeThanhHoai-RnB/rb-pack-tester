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

## 2b. Firmware AC/DC PFC (thư mục `acdc-fw/`) — điều khiển định hướng vector (VOC)
- **`pfc_control.c`** 🫀 — `pfc_step()` chạy ở ngắt (10–20kHz):
  - **Clarke/Park** (abc→αβ→dq) theo góc lưới.
  - **SRF‑PLL** đồng bộ lưới (khoá `eq→0`), **chuẩn hoá sai số theo biên áp** (gain độc lập mức áp).
  - **Vòng dòng dq** (PI) + **decoupling ωL** + **feedforward áp lưới** → điện áp converter dq.
  - **Vòng áp bus ngoài** → `id_ref` (bus cao → `id_ref` âm → **trả năng lượng về lưới** = hai chiều tự nhiên). `iq_ref=0` (PF~1).
  - Inverse Park/Clarke → điều chế SVPWM 3 pha (duty_a/b/c).
- **✅ Đã kiểm:** mô phỏng lưới 3 pha (C `test_pfc.c` + cross‑check C#/dotnet) → **PLL khoá (cos θ=1.000), bus ổn ~750V dưới tải + regen, PF~1 (iq~0), id âm khi xả (trả lưới)** → `PASS`. *(Quá trình cross‑check đã bắt + sửa bug quên chuẩn hoá PLL.)*
- **TODO HAL (CubeMX G4):** HRTIM/TIM1 3 pha + dead‑time, ADC đồng bộ đo e_abc/i_abc/vbus, PLL/loop trong ISR, OV/OC bằng comparator → PWM fault, precharge bus, relay lưới, chống đảo pha/mất pha.

## 3. Vòng điều khiển — nguyên lý (quan trọng)
```
đo V,I ─► [CC: PI(i_set-i)]─┐
          [CV: PI(v_set-v)]─┼─► min ─► duty ─► HRTIM PWM ─► tầng công suất ─► pack
          [CP: PI(p_set-vi)]─┘         (anti-windup: chỉ vòng chọn tích phân)
```
- Sạc: CC đến khi áp chạm `v_set` → CV tự tiếp quản (dòng giảm). CP giới hạn công suất khi cần.
- Xả: cấu trúc đối xứng (đảo dấu/hướng van) — map ở lớp PWM theo topo (TODO).

## 3b. HAL glue MCU (ĐÃ hiện thực) — xem `cubemx-power.md`
- **`dcdc-fw/src/hal_glue_dcdc.c`**: vòng DC/DC chạy trong **ngắt ADC** (F_SW) → `dcdc_ctl_step` → ghi compare HRTIM; FDCAN nhận lệnh (`comm_proto`) + gửi đo về.
- **`acdc-fw/src/hal_glue_pfc.c`**: ngắt ADC 7 kênh (ea/eb/ec/ia/ib/ic/vbus) → `pfc_step` → 3 compare HRTIM; trình tự precharge→đóng relay lưới.
- Nối `main.c`: `*_glue_start()` trước `while(1)`, `*_glue_service()` trong vòng. Chi tiết CubeMX (HRTIM/ADC đồng bộ/dead-time/fault input) trong `cubemx-power.md`.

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
