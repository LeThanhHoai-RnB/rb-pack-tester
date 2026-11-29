# CubeMX — MCU module nguồn (STM32G4) — CLEAN-ROOM (Red-Blue)

> Nối `control_loop` (DC/DC) và `pfc_control` (AC/DC) vào phần cứng. Glue đã viết sẵn:
> `dcdc-fw/src/hal_glue_dcdc.c`, `acdc-fw/src/hal_glue_pfc.c`. **Chọn MCU có HRTIM**
> (STM32G474/G473). Vòng điều khiển chạy trong **ngắt ADC** (trigger bởi HRTIM ở F_SW).

## Chung (cả 2 module)
- **Clock:** 170 MHz. ADC clock đủ nhanh (chia hợp lý).
- **HRTIM:** phát PWM phân giải cao + **dead-time** (chống trùng dẫn). Mỗi nhánh cầu = 1 timer HRTIM (TA/TB/TC), output TAx1/TAx2 bù nhau.
- **ADC + DMA:** lấy mẫu **đồng bộ với PWM** (trigger từ HRTIM compare/period) → ngắt `HAL_ADC_ConvCpltCallback` chạy 1 bước điều khiển. Dùng **injected/regular + DMA** vào buffer.
- **Bảo vệ phần cứng:** comparator OV/OC → **HRTIM Fault input** chặn PWM **không qua CPU**. Bắt buộc.
- **IWDG** bật; refresh trong `*_glue_service()`.
- Nối trong `main.c` (CubeMX): `#include` glue, gọi `*_glue_start()` trước `while(1)`, `*_glue_service()` trong vòng.

## DC/DC (dcdc-fw)
- **HRTIM Timer A**: PWM buck-boost (1 pha; interleaved thì thêm B/C đồng bộ lệch pha).
- **ADC1 (2 kênh scan+DMA):** V ngõ ra, I cuộn cảm (hai chiều → có offset giữa thang).
- **FDCAN1:** nhận lệnh từ controller (filter ID = `HW_DCDC_TXID`), gửi đo về (`HW_DCDC_RXID`). Giao thức = `comm_proto.c` (khớp `controller/power_ctrl.c`).
- Hằng số: `F_SW`, `HRTIM_PERIOD`, `ADC_VSCALE/ISCALE/IOFFSET` — hiệu chuẩn theo mạch.

## AC/DC PFC (acdc-fw)
- **HRTIM Timer A/B/C**: 3 nhánh cầu 3 pha (6 output + dead-time).
- **ADC1 (7 kênh scan+DMA):** ea, eb, ec, ia, ib, ic, vbus — lấy mẫu đồng bộ PWM.
- **Trình tự khởi động (TODO trong glue):** precharge bus (điện trở) → chờ vbus ~ đỉnh lưới → đóng relay lưới → bật ADC/HRTIM. Kiểm **đảo pha/mất pha** trước khi chạy.
- `pfc_step` tự PLL + điều khiển; ghi 3 compare từ `duty_a/b/c`.

## Thứ tự đưa vào vận hành (an toàn)
1. Chạy **công suất thấp / tải giả / bus hạ áp** trước; xem dạng sóng + bước đáp ứng.
2. **Tune gain** (control_loop/pfc_control) trên HW thật (bode/step), bắt đầu nhỏ.
3. Bật bảo vệ phần cứng đầy đủ **trước** khi lên HV.
4. Phối hợp với **safety supervisor** ở controller (E-STOP/IMD/interlock).

> ⚠️ Thiết kế mạch công suất, van, từ, tản nhiệt, cách ly HV, EMC và an toàn = team EE.
> Gain mặc định chỉ để kiểm logic (đã cross-check mô phỏng), KHÔNG dùng chạy HV chưa tune.
