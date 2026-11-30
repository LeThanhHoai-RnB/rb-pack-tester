# TRẠM TEST PACK PIN — KIẾN TRÚC THAM CHIẾU (clean-room) — NỘI BỘ R&B

> **Mục đích:** tài liệu *nguyên lý thiết kế* để Red‑Blue tự thiết kế/sản xuất trạm test (charge/discharge/formation) pack pin, rút ra từ khảo sát hệ A9. **Clean‑room:** đây là sơ đồ khối + lựa chọn + nguyên lý — **KHÔNG chứa và KHÔNG được chép** code dịch ngược hay DBC của Sinexcel/VinFast vào sản phẩm. Lập 29/11/2026.

---

## 0. Khái niệm & phạm vi
Trạm test pack = thiết bị **sạc/xả có điều khiển** nhiều kênh, chạy "công thức" (step: CC/CV/CP, nghỉ, vòng lặp), **đọc BMS pack** real‑time, ghi dữ liệu, bảo vệ an toàn. Khác BESS (sản phẩm lưu trữ) ở chỗ: trạm test **không cần inverter hoà lưới**, nhưng cần **độ chính xác đo**, **nhiều kênh song song**, **tích hợp BMS đa dạng**, **truy xuất dữ liệu/MES**.

Thông số điển hình 1 kênh (tham chiếu A9): DC bus tới ~1000V, dòng tới ~150A/kênh, 4 kênh/tủ, điều khiển qua module AC/DC + DC/DC.

---

## 1. Kiến trúc tổng (5 lớp)
```
┌─ LỚP HOST (PC/Server) ──────────────────────────────────────────┐
│  PM test (xây step, chạy, lưu DB) · tích hợp MES/WMS · dashboard │
└───────────┬───────────────────────────────┬────────────────────┘
            │ Ethernet (giao thức riêng)     │ Ethernet
            ▼                                 ▼
┌─ LỚP ĐIỀU KHIỂN TRUNG TÂM (1 controller/tủ) ────────┐   (CAN↔Ethernet)
│  SBC Linux (MPU class A7/A53): quyết step, state,    │◄── gateway CAN
│  gom BMS, ra lệnh nguồn, đóng relay, phục vụ HMI,    │    (nếu PC cần
│  AN TOÀN (EPO/alarm). = "bộ não"                     │     thấy bus BMS)
└───┬───────────────┬──────────────┬──────────────────┘
    │ SPI           │ RS485/CAN nội │ UART
    ▼               ▼               ▼
┌ MODULE CẦU ┐  ┌ MODULE NGUỒN ┐  ┌ HMI ┐
│ MCU (G4):  │  │ AC/DC + DC/DC│  │ màn │
│ 3×CAN-FD   │  │ (daisy-chain)│  │ cảm │
│ hoặc 3×485 │  │ addr 1..n    │  │ ứng │
│ → giải BMS │  └──────────────┘  └─────┘
│ → SPI lên  │
│ controller │   ┌ LỚP CÔNG SUẤT & KÊNH (per channel) ┐
└────────────┘   │ Contactor/Relay · shunt/đo áp-dòng  │
                 │ BMS+ (cấp nguồn BMS) · KL15 (wake)  │
   4 pack ──CAN-FD bus── module cầu + (option) gateway │
                 └────────────────────────────────────┘
   E-STOP ─► controller (EPO) + ─► board nguồn (cắt cứng)
```
**Nguyên lý vàng:** tách **real‑time** (MCU xử lý CAN/485, deterministic) khỏi **điều phối/logic** (SBC Linux, linh hoạt). Cầu nối **SPI** (master = controller).

---

## 2. Lớp điều khiển trung tâm (controller)
- **Chọn SoC:** SBC Linux Cortex‑A (vd STM32MP1 / i.MX6ULL‑8M / Rockchip / Raspberry Pi CM4) — RAM ≥512MB, eMMC ≥4GB, có SPI/UART/Ethernet, (tùy) lõi M4 cho realtime phụ.
- **Vai trò:** máy trạng thái step, gom dữ liệu BMS từ module cầu, ra setpoint cho nguồn, điều khiển relay kênh, phục vụ giao thức cho host, **quyết điều kiện vào bước** (đây là nơi sinh "lỗi vào bước" nếu BMS/HV chưa sẵn — thiết kế cho rõ ràng, có mã lỗi + thời gian chờ cấu hình được).
- **OS:** Linux (Yocto/Buildroot) tối giản, rootfs **read‑only** + partition data riêng, update qua **gói ký số trên USB** (cơ chế an toàn, có rollback). Service chính = app điều khiển (C/C++), watchdog.
- **Dịch vụ mạng:** chỉ mở cổng cần (giao thức điều khiển); **tắt telnet/ftp**, chỉ SSH khoá‑key; log có giới hạn. (A9 để mở telnet/ftp — **không nên** cho sản phẩm.)

## 3. Module cầu truyền thông (MCU)
- **Chọn MCU:** STM32G4 (có 3×FDCAN) hoặc G0/H5 tùy số kênh; mỗi module **3 kênh**.
- **Firmware chung + nhận loại bằng strap:** đọc **2 chân GPIO** → chế độ (CAN‑FD / RS485 / dự phòng). Cho phép 1 bản firmware chạy nhiều loại module (giảm SKU).
- **Luồng:** ngắt FDCAN/USART RX → **bộ giải khung/DBC** (trích bit theo endian/dấu, scale factor/offset, kiểm min/max, gắn cờ hợp lệ) → gom vào buffer → **SPI slave** đẩy lên controller.
- **DBC của anh:** tự định nghĩa DBC cho pack của anh (đừng dùng DBC VinFast). Thiết kế engine giải DBC **tổng quát** (đọc bảng mô tả signal) để nạp nhiều loại pack.
- Watchdog (IWDG) + CRC ảnh + kiểm khung (ID/LEN/CRC) bắt buộc.

## 4. BMS interface (mấu chốt độ tương thích)
- **CAN‑FD** là chuẩn pin EV đời mới: arbitration 500k / data 2M, chú ý **ISO vs non‑ISO** (phải khớp pack), sample point, 120Ω terminator 2 đầu.
- **Đánh thức & cấp nguồn BMS:** chân **KL15 (wake)** + **BMS+ (cấp nguồn logic BMS)** qua relay — **phải đóng trước khi chờ BMS online**, nếu không BMS im → controller tưởng offline. (Đây đúng là bẫy "vào bước lỗi khi không pack" ở A9 — thiết kế trình tự rõ: cấp BMS+ → KL15 → chờ heartbeat → mới cho step.)
- **Cách ly:** mỗi kênh CAN cách ly galvanic (digital isolator + DC/DC cách ly) vì pack điện áp cao.
- **Chế độ không‑pack (test rig):** thiết kế sẵn **chế độ mô phỏng BMS** (bơm khung giả) để test trạm **không cần pack thật** — cực hữu ích cho sản xuất/QA.

## 5. Lớp công suất
- **AC/DC (PFC) + DC/DC hai chiều** (sạc & xả, tái sinh về lưới hoặc tải giả). Giao tiếp **RS485 hoặc CAN nội**, **địa chỉ DIP/rotary 1..n**, daisy‑chain.
- Controller ghi **setpoint (V/I/P)** + **on/off**; module tự vòng điều khiển. Đo lường trả về để controller giám sát + bảo vệ.
- Dải: thiết kế module 1000–1500V / 150A, ghép song song nhiều module/kênh.

## 6. Lớp kênh & I/O
- Mỗi kênh: **Contactor chính (C1)** + **relay (R1)** + **BMS+** + **KL15**; đo **áp đầu cực**, **dòng (shunt/hall)**, **nhiệt độ** (pack + tủ).
- Relay số qua card DO cách ly (nếu host điều khiển) **hoặc** lệnh "dry‑contact" xuống controller (tập trung, ít dây PC). **Khuyến nghị:** tập trung ở controller để host gọn.
- Tháp đèn/còi + cảm biến nhiệt‑ẩm tủ (Modbus).

## 7. An toàn (thiết kế bắt buộc, 2 lớp độc lập)
```
E-STOP ─┬─► controller (ngõ EPO, phần mềm đọc)  → báo + dừng step
        └─► board nguồn (cắt nguồn CỨNG, độc lập phần mềm) → ngắt công suất
```
- **E‑STOP 2 đường:** 1 đường tín hiệu vào controller (báo/log), 1 đường **cắt nguồn cứng** không qua phần mềm — để nếu MCU/SBC treo vẫn ngắt được.
- **Giám sát cách điện (IMD/ISO685‑class)**, OVP/OCP/OTP phần cứng, cầu chì, contactor có phản hồi (aux), interlock cửa tủ.
- Watchdog mọi tầng; alarm có mã + log; **fail‑safe = mở contactor**.
- Tuân chuẩn: IEC 62619 / UN38.3 (pin), IEC 61010 (thiết bị đo), LVD/EMC; HV creepage/clearance theo IEC 60664.

## 8. Lớp host (PC) & dữ liệu
- App test: thư viện step (CC/CV/CP/REST/LOOP), barcode pack, chạy đa kênh, biểu đồ real‑time.
- **Giao thức host↔controller:** tự định nghĩa (TCP, khung có header/len/seq/CRC + lệnh); tách cổng realtime (UDP) vs lệnh (TCP). (Nguyên tắc chung, không chép giao thức Sinexcel.)
- Lưu **DB** (MySQL/PostgreSQL): flow/step/record/curve; export; tích hợp **MES/WMS**.
- Mô phỏng BMS giả cho QA (mục 4).

## 9. HMI
- Màn công nghiệp cảm ứng; 2 lựa chọn: (a) **màn thông minh UART** (DGUS‑class, controller gửi lệnh vẽ — nhẹ cho SBC) hoặc (b) **HDMI/LVDS + Qt** trên SBC (linh hoạt hơn). Nguồn màn 12–24V, UART TTL mức đúng.

## 10. Lộ trình phát triển đề xuất
1. **Chốt spec** (số kênh, dải V/I, loại pack/BMS, throughput).
2. **Prototype 1 kênh:** controller SBC + 1 module cầu G4 + 1 cặp AC/DC‑DC/DC + 1 kênh relay/đo + mô phỏng BMS giả.
3. **Firmware module cầu** (CubeMX/HAL): FDCAN/USART RX + engine DBC + SPI slave + strap mode + watchdog.
4. **App controller** (Linux C/C++): state machine + gom BMS + điều khiển nguồn/relay + an toàn + giao thức host.
5. **App host + DB.**
6. **An toàn + chuẩn hoá + EMC** trước khi nhân bản nhiều kênh/tủ.

---
## Phụ lục — ánh xạ "học được từ A9" → "thiết kế của anh"
| A9 (tham chiếu) | Nguyên lý rút ra (của anh tự làm) |
|---|---|
| MP157 + modules G4 qua SPI | SBC Linux + MCU bridge, tách realtime/logic |
| Firmware chung chọn D1/D2 bằng 2 strap | 1 firmware đa‑module, nhận loại bằng GPIO |
| Giải DBC phân tán ở G4 | engine giải DBC tổng quát ở MCU |
| BMS CAN‑FD 500k/2M + KL15/BMS+ | chuẩn BMS + trình tự đánh thức đúng |
| "Vào bước lỗi khi không pack" | thiết kế mã lỗi rõ + chế độ BMS giả cho QA |
| E‑STOP 2 đường | an toàn 2 lớp độc lập phần mềm |
| AC/DC‑485 + DC/DC‑CAN daisy‑chain addr | module nguồn địa chỉ hoá, setpoint tập trung |

*Lưu ý IP: tài liệu này là nguyên lý chung của ngành + rút từ quan sát kiến trúc. Khi hiện thực, viết code/DBC/giao thức MỚI của riêng Red‑Blue; giữ bản dịch ngược Sinexcel/Haosen chỉ làm tài liệu học nội bộ, không đưa vào sản phẩm/Git/khách hàng.*
