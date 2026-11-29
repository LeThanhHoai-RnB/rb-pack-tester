# rb-pack-tester — TÀI LIỆU TỔNG & ROADMAP (CLEAN-ROOM, Red-Blue)

> Trạm test (charge/discharge/formation) pack pin do Red-Blue tự thiết kế, rút nguyên lý từ khảo sát hệ A9 nhưng **viết mới hoàn toàn**. Đây là bản đồ tổng: kiến trúc, trạng thái, lộ trình, phân vai, an toàn.

---
## 1. Tầm nhìn & phạm vi
- **Sản phẩm:** trạm test pack pin đa kênh (sạc/xả có điều khiển, chạy công thức CC/CV/CP/REST/LOOP, đọc BMS real-time, ghi dữ liệu, an toàn HV), hướng tới nền tảng dùng được cho cả **BESS** về sau.
- **Repo này cung cấp:** toàn bộ **firmware điều khiển + phần mềm** (clean-room). **Phần cứng công suất HV, mạch, cách ly, EMC, chứng nhận** = team EE của Red-Blue.

## 2. Kiến trúc tổng
```
 Lưới 3 pha ─►[AC/DC PFC hai chiều]─► BUS DC ─►[DC/DC hai chiều ×kênh]─► PACK (BMS CAN-FD)
                    │ (acdc-fw)                     │ (dcdc-fw)                 │
                    └── CAN ◄───── [CONTROLLER (SBC Linux)] ───── SPI ──► [MODULE CẦU G4]◄─CAN-FD─┘
                              step engine · safety supervisor         (firmware-bridge: giải DBC)
                              HAL (relay/power/safety) · host server
                                         │ Ethernet/TCP
                                   [HOST PC: DB + dashboard + GUI soạn step]  (+ BMS sim)
   E-STOP ─► controller(EPO) + ─► cắt nguồn CỨNG (độc lập phần mềm)
```
**Nguyên lý vàng:** tách **real-time** (MCU: CAN/PWM/điều khiển, deterministic) khỏi **điều phối/logic** (SBC Linux). Cầu SPI.

## 3. Trạng thái subsystem
| Subsystem | Nội dung chính | Trạng thái | Kiểm chứng |
|---|---|---|---|
| **firmware-bridge** (G4) | engine giải DBC (LE/BE+scale+range+stale), SPI slave, strap mode, hal_glue | ✅ khung | compile ARM ✓ |
| **DBC pack** | rb_pack.dbc (6 msg ~34 sig) + bảng C + pack_sig.h | ✅ | dotnet 13/13 ✓ |
| **controller** (Linux) | step engine + **cổng vào bước**; host_server (TCP); spi_bridge; HAL driver (relay GPIO / power Modbus+CAN / safety EPO); CCL/DCL kẹp dòng; iso→safety | ✅ | step/wire/safety + dotnet ✓ |
| **safety supervisor** | fault SM độc lập: EPO/cửa/cầu chì/IMD/OV-OC-OT + weld; TRIP→cưỡng bức an toàn+latch+ack | ✅ | dotnet 19/19 ✓ |
| **host** (Python) | proto/db(SQLite)/dashboard/**GUI soạn step** + BMS sim | ✅ | proto cross-check ✓ |
| **DC/DC fw** | CC/CV/CP min-select + anti-windup + comm + hal_glue | ✅ khung | dotnet sim CC→CV ✓ |
| **AC/DC PFC fw** | VOC: PLL + vòng dòng dq + vòng bus (hai chiều) + hal_glue | ✅ khung | dotnet sim lưới ✓ |

**Lưu ý:** mọi C **compile sạch cho ARM**; lõi **cross-check bằng dotnet → PASS** (bắt+sửa 2 bug thật: phân loại lỗi step engine, chuẩn hoá PLL). **Chưa chạy trực tiếp** test C(native)/Linux/Python tại máy khảo sát (chỉ có arm-none-eabi + dotnet) → chạy trên PC/SBC để xác nhận cuối.

## 4. Luồng dữ liệu end-to-end
`pack/BMS giả → CAN-FD → [cầu G4: giải DBC → signal+cờ] → SPI → [controller: step engine kẹp CCL/DCL + safety] → lệnh CAN/Modbus → [module nguồn: CC/CV/CP, PFC] → đo về` ; `[controller] → TCP telemetry → [host: log DB + dashboard/GUI]`.

## 5. ROADMAP phát triển (giảm rủi ro, an toàn trước)
- **P0 — Bench điện áp thấp (chứng minh chuỗi tín hiệu).** BMS sim → cầu G4 → SPI → controller → host. *Chưa công suất.* ✅ phần mềm sẵn.
- **P1 — Prototype 1 kênh.** + 1 cặp AC/DC–DC/DC (tải giả/bus hạ áp), relay + đo, mô phỏng BMS. Tune gain điều khiển trên HW. Chạy CC/CV với pack thử **điện áp thấp**.
- **P2 — An toàn đầy đủ + HV.** E-STOP 2 đường, IMD, interlock cửa, bảo vệ phần cứng (comparator→PWM fault), precharge. Mới lên pack HV thật.
- **P3 — Nhân kênh → tủ.** 1→4 kênh, nhiều module cầu, tích hợp MES/WMS, hoàn thiện GUI/báo cáo.
- **P4 — Sản phẩm.** EMC, chứng nhận (IEC 61010 thiết bị đo; IEC 62619/UN38.3 pin; LVD), độ bền, tài liệu, sản xuất.

## 6. Việc CÒN LẠI (phải làm để chạy thật)
- **EE (team anh):** thiết kế mạch công suất (topo/van/từ/tản nhiệt), cách ly HV, sensing V/I, mạch bảo vệ comparator, PCB, EMC, cơ khí tủ.
- **Firmware HAL:** sinh project CubeMX (bridge/dcdc/pfc) theo các `*cubemx*.md`, điền hằng ADC/HRTIM/bit-timing, thả `*.c` vào, nạp.
- **Số thật:** `hw_config.h` (chân/địa chỉ/thanh ghi), bit-timing CAN-FD (ISO/non-ISO theo pack), DBC pack thật, CAN-ID/thanh ghi module nguồn.
- **Tune:** gain PI (control_loop/pfc_control) trên HW thật (bode/step), bắt đầu công suất thấp.
- **Kiểm phần mềm:** chạy các unit-test (mục BUILD-TEST) bằng gcc/Python trên PC để xác nhận.

## 7. An toàn (bắt buộc)
- **2 lớp E-STOP độc lập:** phần mềm (controller EPO→báo/dừng) + **phần cứng cắt nguồn** (không qua CPU).
- Safety supervisor giám sát liên tục, ưu tiên cao nhất, fail-safe = mở contactor + tắt nguồn.
- Bảo vệ OV/OC/OT bằng **comparator→HRTIM fault** (không chờ CPU). IMD giám sát cách điện.
- Watchdog mọi tầng. HV creepage/clearance theo IEC 60664.

## 8. Clean-room & IP (giữ nghiêm)
- Toàn bộ code/DBC/giao thức trong repo là **mới, tự thiết kế**. **KHÔNG** chép verbatim code dịch ngược Sinexcel/Haosen hay DBC VinFast vào sản phẩm/Git/khách.
- Bản khảo sát A9 + dịch ngược = **tài liệu học nội bộ** (ở thư mục cha, không trong repo này).

## 9. Chỉ mục tài liệu
- `README.md` (cấu trúc 3 tầng) · `BUILD-TEST.md` (build+test) · `PROJECT.md` (bản này).
- `firmware-bridge/cubemx-config.md` · `controller/README.md` · `host/README.md`.
- `power-module/README.md` + `cubemx-power.md` · `dbc/README.md` + `rb_pack.dbc`.
- Kiến trúc & spec (thư mục cha, nội bộ): `TRAM-TEST-PACK-kien-truc-tham-chieu.md`, `TRAM-TEST-PACK-spec-prototype.md`.

---
*Mỗi phần lõi đã cross-check logic; đây là KHUNG kỹ sư để phát triển tiếp, không phải sản phẩm hoàn thiện. An toàn HV và chứng nhận là ưu tiên trước khi vận hành pack thật.*
