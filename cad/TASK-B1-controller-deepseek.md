# PHIẾU GIAO VIỆC — Sinh board **B1 Controller (SBC carrier)** qua pipeline CAD

> Giao cho: **agent DeepSeek**. Mục tiêu: tự sinh 1 board PCB (PoC) bằng **KiCad pcbnew Python → Freerouting → gerber/STEP/render**, giống cách các board khác trong repo `rb-pack-tester` đã làm. Đây là **clean-room của Red-Blue** — KHÔNG copy code/DBC/pinout của VinFast/Haosen/Sinexcel; pinout chỉ là **đại diện** cho PoC, pinout cuối sẽ chốt bằng CubeMX/datasheet SoM.

---

## 0. Bối cảnh (đọc trước)
- Repo: `D:\A9 Charger - Khảo Sát\rb-pack-tester`. Script sinh board nằm ở `cad/scripts/`.
- **File mẫu phải COPY rồi sửa:** `cad/scripts/gen_bridge_pcb_v2.py` — đã có sẵn: hàm `add()/pad()/conn()/decap_near()`, placement theo luồng trái→phải, ground plane zone. **Giữ nguyên khung đó**, chỉ thay danh sách linh kiện/net/placement cho controller.
- **Pipeline mẫu:** `cad/scripts/build_bridge.sh` (các bước + đường dẫn tool).
- **Gotcha đã gặp:** `cad/README.md` mục "GOTCHA quan trọng".

## 1. Công cụ có sẵn trên máy (đường dẫn thật)
| Tool | Đường dẫn |
|---|---|
| KiCad python | `%LOCALAPPDATA%\Programs\KiCad\10.0\bin\python.exe` |
| kicad-cli | `%LOCALAPPDATA%\Programs\KiCad\10.0\bin\kicad-cli.exe` |
| Footprint lib | `C:\Users\h\AppData\Local\Programs\KiCad\10.0\share\kicad\footprints` |
| Freerouting 2.6 | `D:\Tools\freerouting\freerouting-2.6.0.jar` |
| Java (BẮT BUỘC JDK 25) | `D:\Tools\jdk25\jdk-25.0.5.1+2\bin\java.exe` |

## 2. Board cần sinh — **B1 Controller (SBC carrier)**
Carrier board mang 1 **SoM Linux Cortex-A** (đại diện: STM32MP157 / i.MX8M-Mini / RK3568) + 1 **MCU an toàn phụ** (STM32G0, latch E-STOP/watchdog độc lập). Carrier lo nguồn, connector, IO. **Vai trò firmware:** chạy `controller/` (step engine + safety supervisor + host server) của repo.

### 2.1 Tính năng chính (list cho người đọc)
1. SPI **master** điều khiển Bridge base board (B2) — đọc khung trạng thái module.
2. CAN nội bộ ra AC/DC (B3) & DC/DC (B4) — setpoint/on-off/đo về.
3. RS485 ra module AC/DC (phương án dự phòng kênh lệnh).
4. UART ra HMI (B9, giao thức kiểu DGUS).
5. 2× Ethernet (1 ra Host PC/dashboard, 1 dự phòng).
6. USB (console/service, nạp image).
7. GPIO an toàn: EPO-in, interlock-in, lệnh đèn tháp/còi (ra B7), lệnh relay (ra B5).
8. Analog-in từ Sensing (B6).
9. Mezzanine header nối chồng (đồng bộ chuẩn stack với bridge).
10. MCU an toàn phụ (G0): nhận EPO cứng, nhả watchdog, cắt cứng độc lập CPU chính.

### 2.2 Danh sách linh kiện + footprint (dùng đúng tên footprint KiCad 10)
| Ref | Val | Footprint (lib.pretty / name) | Ghi chú |
|---|---|---|---|
| U1 | SoM_Connector | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_2x40_P2.54mm_Vertical` | SoM socket (đại diện bằng header 2×40) |
| U2 | STM32G0 safety | `Package_QFP.pretty` / `LQFP-48_7x7mm_P0.5mm` | MCU an toàn phụ |
| J1 | SPI→bridge | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_1x08_P2.54mm_Vertical` | **khớp J1 của bridge**: SCK/MISO/MOSI/CS/STRAP0/STRAP1/+3V3/GND |
| U3 | CAN xcvr | `Package_SO.pretty` / `SOIC-8_3.9x4.9mm_P1.27mm` | TJA1443-class |
| J2 | CAN conn | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_1x03_P2.54mm_Vertical` | H/L/GND |
| U4 | RS485 xcvr | `Package_SO.pretty` / `SOIC-8_3.9x4.9mm_P1.27mm` | MAX3485-class |
| J3 | RS485 conn | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_1x03_P2.54mm_Vertical` | A/B/GND |
| J4 | UART HMI | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_1x04_P2.54mm_Vertical` | TX/RX/5V/GND |
| J5,J6 | RJ45 x2 | `Connector_RJ.pretty` / `RJ45_Amphenol_RJHSE-538X` | 2× Ethernet |
| J7 | USB | `Connector_USB.pretty` / `USB_A_Molex_105057_Vertical` | host/console |
| J8 | GPIO safety | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_2x08_P2.54mm_Vertical` | EPO/interlock/đèn/relay |
| J9 | Analog-in | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_1x06_P2.54mm_Vertical` | từ B6 |
| J10 | Mezzanine | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_2x10_P2.54mm_Vertical` | stack |
| J11 | PWR 5V-in | `Connector_PinHeader_2.54mm.pretty` / `PinHeader_1x02_P2.54mm_Vertical` | 5V/GND |
| U5 | 3V3 reg | `Package_TO_SOT_SMD.pretty` / `SOT-223-3_TabPin2` | 5V→3V3 |
| C* | 100nF | `Capacitor_SMD.pretty` / `C_0402_1005Metric` | decap (dùng `decap_near`) |

> Nếu tên footprint nào không tồn tại trong lib → `FootprintLoad` trả `None`; chọn tên gần nhất có thật trong lib (liệt kê thư mục `.pretty` để tra), KHÔNG bịa.

### 2.3 Net tối thiểu (đặt tên rõ)
`GND, +5V, +3V3, SPI_SCK, SPI_MISO, SPI_MOSI, SPI_CS, STRAP0, STRAP1, CAN_TX, CAN_RX, CAN_H, CAN_L, RS485_RO, RS485_DI, RS485_A, RS485_B, UART_TX, UART_RX, EPO_IN, ILOCK_IN, LAMP_OUT, RELAY_CMD, WDOG` (+ nối chân nguồn các IC về +3V3/+5V/GND).

## 3. Quy ước PLACEMENT (bắt buộc, theo `gen_bridge_pcb_v2.py`)
1. **Luồng trái→phải:** nguồn/PWR-in (J11,U5) góc trái-dưới → SoM U1 ở **giữa** → transceiver (U3/U4) phải U1 → connector truyền thông (J2/J3/J4/J5/J6/J7) ra **mép phải/mép trên**.
2. **Decap sát chân nguồn IC:** dùng `decap_near(fp, "+3V3")` / `decap_near(fp, "+5V")` cho U1,U2,U3,U4,U5 (1–4 tụ mỗi IC).
3. **Connector ra mép board**, không để giữa.
4. **Ground plane** lớp đáy (`B_Cu`) zone GND phủ toàn board — copy nguyên khối zone ở cuối `gen_bridge_pcb_v2.py`.
5. Board outline chữ nhật đủ rộng (gợi ý ~150×100 mm vì nhiều connector).

## 4. Pipeline chạy (copy từ `build_bridge.sh`, đổi "bridge"→"controller", thư mục `cad/controller/`)
```
1) <KPY> cad/scripts/gen_controller_pcb.py cad/controller/controller.kicad_pcb     # tạo .kicad_pcb + .dsn
2) <JAVA> -Djava.awt.headless=true -jar <FR> -de cad/controller/controller.dsn -do cad/controller/controller.ses -mp 20
3) <KPY> cad/scripts/import_ses.py cad/controller/controller.kicad_pcb cad/controller/controller.ses
4) <KC> pcb export gerbers --output cad/controller/gerbers/ cad/controller/controller.kicad_pcb
   <KC> pcb export drill   --output cad/controller/gerbers/ cad/controller/controller.kicad_pcb
5) <KC> pcb export step   --output cad/controller/controller.step --no-dnp cad/controller/controller.kicad_pcb
   <KC> pcb render --output cad/controller/controller-3d.png --quality high --width 1200 --height 800 cad/controller/controller.kicad_pcb
```

## 5. GOTCHA (tránh mất thời gian)
1. **Freerouting phải Java ≥ 25** (class 69). JDK 21 → `UnsupportedClassVersionError`. Dùng đúng `D:\Tools\jdk25\...`.
2. KiCad 10 `kicad-cli` **không** export Specctra DSN → xuất DSN bằng `pcbnew.ExportSpecctraDSN(b, out)` (đã có trong script mẫu).
3. Thêm `-Djava.awt.headless=true` khi chạy Freerouting.
4. Đường dẫn repo có Unicode ("Khảo Sát") — pcbnew/kicad-cli chịu được; chỉ **FreeCAD** mới cần copy sang path ASCII (board này không dùng FreeCAD).
5. `conn()` trả `None` nếu pad không tồn tại → kiểm tra số pad theo footprint thật.

## 6. TIÊU CHÍ NGHIỆM THU (DeepSeek phải báo lại đủ)
- [ ] `gen_controller_pcb.py` chạy OK: in `comps:` và `nets:` (≥ số linh kiện ở §2.2).
- [ ] Freerouting: **0 unrouted** (vi phạm clearance ≤ vài cái nhỏ chấp nhận), kèm số track/via.
- [ ] `controller.kicad_pcb` import SES OK; có `controller.step` + `controller-3d.png`.
- [ ] Ground plane fill OK (log "ground plane: OK").
- [ ] Gửi lại: file `gen_controller_pcb.py`, ảnh render, và dòng tổng kết (comps/nets/tracks/vias/unrouted).

## 7. RÀNG BUỘC clean-room (tuyệt đối)
- KHÔNG đưa DBC/SN/pinout/firmware của VinFast/Haosen/Sinexcel vào script hay repo. Pinout = **đại diện**.
- KHÔNG nạp firmware lên tủ thật. Đây chỉ là thiết kế board sản phẩm Red-Blue.
