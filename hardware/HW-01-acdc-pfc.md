# HW-01 — THIẾT KẾ AC/DC PFC HAI CHIỀU (CLEAN-ROOM, Red-Blue)

> Khung thiết kế kỹ thuật cho board B3. **Mạch HV — phải được kỹ sư ĐTCS review + mô phỏng + thử trên HW.** Số liệu là *đại diện để tính toán*, không phải trị số cuối. Firmware: `power-module/acdc-fw/` (VOC, F_SW=20kHz).

## 1. Spec thiết kế (đại diện — chỉnh theo dự án)
| Thông số | Giá trị |
|---|---|
| Lưới vào | 3 pha 380V±10% (Vll_rms), 50Hz |
| Công suất/module | 50 kW (ghép // nhiều module cho 150kW/kênh) |
| Bus DC | 800V danh định (dải 750–1000V) |
| Hướng | hai chiều (rectify + regen về lưới) |
| PF / THD | >0.99 / <5% |
| fsw | 20 kHz (khớp F_SW firmware) |
| Hiệu suất mục tiêu | >97% |

## 2. Chọn topo
- **Đề xuất: AFE 2-level 3 pha (6 van, 3 half-bridge) SiC** — hai chiều, điều khiển VOC đã có firmware. Đơn giản, regen tốt.
- Thay thế: **T-type 3-level** (hiệu suất cao hơn, áp van thấp hơn, nhiều van hơn) nếu cần >650V bus hiệu suất cao. Vienna **KHÔNG** hai chiều → loại (vì cần regen).

## 3. Tính toán chính (công thức + trị số đại diện)
**Dòng lưới:** Iph_rms = P/(√3·Vll·PF) = 50000/(1.732·380·1) ≈ **76 A rms** → đỉnh ≈ **108 A**.
**Bus tối thiểu:** Vbus > √2·Vll = 1.414·380 ≈ **537V** → chọn **800V** (dự trữ điều khiển + regen).
**Cuộn cảm boost/pha (L):** chọn độ nhấp nhô dòng ΔI_pp ≈ 20%·Ipeak ≈ 22A.
  L ≈ Vbus/(6·fsw·ΔI_pp) = 800/(6·20000·22) ≈ **300 µH** (lõi bột sắt/ferrite, bão hoà >150A, Rdc thấp). Dung sai ±20%, tinh chỉnh theo THD.
**Tụ bus (C):** 3 pha cân bằng không có nhấp nhô bậc 2; chọn theo **đáp ứng động + nhấp nhô switching + hold-up**:
  C ≥ 2·P·Δt/(Vbus²−Vmin²). Với transient Δt~1ms, Vmin=750: C ≥ 2·50000·0.001/(800²−750²) ≈ **1.3 mF** → bank **film 500µF + electrolytic** hoặc **film ~700µF** 1100V. Cân nhắc ripple current định mức.
**Van:** áp ≥1.5·Vbus_max = 1.5·1000 = **1500V → dùng 1200V nếu bus≤800 (margin 1.5x đến 1200)** hoặc **1700V SiC** cho bus 1000V. Dòng ≥ 1.5·Iph_peak ≈ 160A → **module SiC half-bridge 1200V/150–200A** (×3). Rds(on) thấp để hiệu suất.
**Tần số/dead-time:** fsw 20kHz; dead-time SiC ~ 150–300ns (theo gate driver/van).

## 4. Linh kiện chính (theo CẤP — EE chốt mã)
| Khối | Cấp linh kiện | Ghi chú |
|---|---|---|
| Van công suất | **SiC MOSFET half-bridge module 1200V/150–200A** ×3 | hoặc IGBT 1200V nếu chi phí |
| Gate driver | **isolated gate driver** (+15/−4V cho SiC), có **DESAT/OCP, Miller clamp, UVLO** | nguồn gate cách ly riêng/van |
| Cuộn cảm lưới | 3× **~300µH**, Isat>160A, lõi bột | nhiệt + EMI |
| Tụ bus | **film 1100V** (+ electrolytic nếu cần) | ripple current cao |
| Sensing dòng | **hall/shunt + ADC cách ly** (B6) hoặc LEM | 3 pha |
| Sensing áp | **vi sai cách ly** (ea,eb,ec) + bus | iso |
| Precharge | điện trở + relay | nạp tụ bus trước đóng contactor |
| EMI filter | CM/DM choke + Y/X cap | đạt IEC 61000-6 |
| Contactor lưới | 3P, dòng ≥1.25·Iph | aux fb |
| Bảo vệ | MCCB vào, fuse bán dẫn (van), varistor/SPD | |

## 5. Giao diện điều khiển (khớp firmware acdc-fw)
- **ADC (7 kênh, đồng bộ PWM):** ea, eb, ec, ia, ib, ic, vbus → `hal_glue_pfc.c` (scale ESCALE/ISCALE/VBSCALE).
- **HRTIM (3 timer A/B/C):** 6 PWM + dead-time → gate driver. Fault input từ comparator OV/OC.
- **CAN:** (tuỳ) báo vbus/trạng thái/fault về controller.
- MCU: **STM32G474** (HRTIM + 5 ADC nhanh).

## 6. Bảo vệ (phần cứng ưu tiên — không qua CPU)
- **OV bus / OC pha:** comparator ngưỡng → **HRTIM FAULT** chặn PWM tức thì.
- **Desat van** (trong gate driver) → tắt mềm.
- **Precharge** tụ bus qua điện trở; chỉ đóng contactor khi vbus ~ đỉnh lưới.
- **Mất pha/đảo pha/quá‑kém áp lưới:** firmware PLL/giám sát + relay.
- Fuse bán dẫn nối tiếp van; SPD đầu vào.

## 7. Nhiệt
- Tổn hao van (dẫn + switching) ≈ (1−η)·P/2 cho AC/DC ≈ ~0.75kW/50kW; tản nhiệt: **heatsink + quạt** hoặc **làm mát lỏng** nếu mật độ cao. Tính Rth(j-a) để Tj<van cho phép.

## 8. Connector/terminal (định nghĩa để layout)
| Nhãn | Loại | Tín hiệu |
|---|---|---|
| J1 | terminal 3P + PE | lưới vào (sau EMI/contactor) |
| J2 | terminal DC± | bus ra |
| J3 | gate ×6 | tới van (nội board) |
| J4 | header | ADC đo (ea..vbus) |
| J5 | CAN + 3.3V/GND | tới controller/backplane |
| J6 | precharge/relay ctrl | 24V |

## 9. Thứ tự đưa vào vận hành (an toàn)
1. Mô phỏng (LTspice/PLECS) topo + vòng điều khiển trước.
2. Chạy **bus hạ áp / công suất thấp / tải giả**, soi dạng sóng + bước đáp ứng; **tune gain** `pfc_control`.
3. Bật đủ bảo vệ phần cứng → tăng dần công suất/áp.
4. EMC + nhiệt + thử tải đầy trước khi tích hợp tủ.

> ⚠️ EE phải: chọn mã van/gate/driver thực, layout công suất (vòng dòng ngắn, snubber), tính nhiệt, cách ly/creepage 1000–1500V (IEC 60664), EMC. Số ở đây là điểm khởi đầu, không phải thiết kế cuối.
