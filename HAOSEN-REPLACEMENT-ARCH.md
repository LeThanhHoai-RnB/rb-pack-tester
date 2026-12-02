# KIẾN TRÚC — App PC Red-Blue thay HSBT/BTS (Haosen) trên tủ Advantech + Sinexcel hiện có

> **BẢN KẾ HOẠCH ĐỂ DUYỆT** (chưa code). CLEAN-ROOM Red-Blue. Lập 02/12/2026.
> Mục tiêu: thay **phần mềm PC** của Haosen (HSBT/BTS test executive + DevGdb client) bằng app R&B,
> **giữ nguyên phần cứng**: PC công nghiệp Advantech, tủ sạc Sinexcel (bo MP157 + module AC/DC·DC/DC),
> card PCI-1734, CANET, Victor. KHÔNG thay firmware trong tủ.

---

## 0. RÀNG BUỘC (đọc trước — quyết định mọi thứ)
- **AN TOÀN (tối cao):** app phát **lệnh năng lượng/relay/Start** tới tủ thật. **Chỉ chạy/validate trên RIG TEST có E-STOP nối dây**; **TUYỆT ĐỐI KHÔNG trên tủ VinFast đang vận hành**. Mọi lệnh ghi đi qua **E-STOP guard (COM5)** + xác nhận chủ động; PC clone hiện bị guard chặn — đúng thiết kế.
- **CLEAN-ROOM / IP:** KHÔNG chép code Haosen/Sinexcel. Giao thức được **tái hiện từ đặc tả đã khảo sát** (interoperability). **DBC VinFast + file flow/công thức là IP của khách** → app chỉ **NẠP** file do anh cung cấp, không nhúng sẵn.
- **Môi trường:** chạy trên **Windows** (Advantech PC). Cần **Advantech DAQNavi SDK** (PCI-1734).
- **Không hồi quy:** phải đọc/điều khiển tủ **tương thích** với cái tủ đang hiểu (giao thức Sinexcel đã dò).

---

## 1. KIẾN TRÚC TỔNG (phân lớp)
```
┌──────────────────────────── App PC Red-Blue (thay Haosen) ───────────────────────────┐
│  [HMI/Dashboard web]   [REST/WS API]        <- người vận hành                          │
│        │                                                                               │
│  [TEST EXECUTIVE]  flow/recipe · chuỗi Start · gating BMS · state machine kênh · alarm │
│        │                                                                               │
│  [SAFETY LAYER]  E-STOP guard (COM5) · interlock · khóa lệnh-ghi · "chỉ-rig"           │
│        │                                                                               │
│  [DBC ENGINE] nạp DBC (khách) · map DBC↔kênh (0x0105/06) · encode/decode khung BMS     │
│        │                                                                               │
│  [DEVICE I/O layer] (driver riêng, có mock để test offline)                            │
│   ├ SinexcelClient  TCP 10001(cmd)/10004(gdb) + UDP 10000(lifesync)  ── bo MP157 tủ    │
│   ├ Pci1734Do       Advantech DAQNavi (32 DO: C1/R1/BMS+/KL15 + đèn/còi)               │
│   ├ CanetClient     ZLG CANET .5/.6:400x  (bơm BMS CAN-FD giả pack)                    │
│   ├ VictorScpi      .3/.4:8010 (nguồn/phát xung)                                       │
│   ├ SerialEstop     COM5  ·  Dwst5Modbus COM6 (nhiệt-ẩm)                               │
│  [DATA/HisData]  DB runs/samples/alarms (SQLite→MySQL) · export CSV                    │
│  [CONFIG/AUTH]  cấu hình trạm · đường dẫn DBC/flow · phân quyền                        │
└───────────────────────────────────────────────────────────────────────────────────────┘
```
**Nguyên tắc:** mỗi Device I/O là interface + **mock** → test logic offline (không cần tủ). Lệnh-ghi tới tủ chỉ bật khi SAFETY cho phép.

---

## 2. CÁC KHỐI CHI TIẾT

### 2.1 SinexcelClient (lõi — nói chuyện tủ)
- **Kết nối:** TCP `192.168.1.50→192.168.1.20:10001` (lệnh), `:10004` (DevGdb/debug), nghe **UDP 10000** (lifesync realtime).
- **ĐỌC** (đã dò, an toàn): 0x0801 discover · 0x3011/0x3013 gdb DC/AC · 0x3014 cửa sổ áp/dòng/công suất · 0x3020 version · 0x3101/0x3102 lịch sử/nhật ký (scale ×0,001) · 0x1004 realtime BMS · 0x3019 ContinueModule.
- **GHI** (có guard): 0x0301 FileStart · 0x050B DrycontactCmd (relay) · 0x0105/0x0106 MapDBC · (các lệnh module khác theo nhu cầu).
- Khung: header `EF×8 | len | ... | EE×2` (theo mẫu đã dò). Tách **frame codec** + **transport** + **lớp lệnh**.
- **Tái dùng:** logic đọc đã có ở `rnbc`/`scratchpad/sx-readver.ps1` → chuẩn hoá thành thư viện.

### 2.2 Device I/O
- **Pci1734Do** (Advantech DAQNavi): map DO theo khảo sát — CH1 DO0-3, CH2 DO8-11, CH3 DO16-19, CH4 DO24-27 = **C1/R1/BMS+/KL15**; DO4-7 đèn đỏ/vàng/xanh+còi. (DO12-15/20-23/28-31 không dùng.)
- **CanetClient** (ZLG CANET .5/.6, port 400x, CAN-FD 500k/2M non-ISO): **bơm 28 ID BMS VF3** đúng nhịp để giả pack (đánh thức BMS → vào bước, tránh E52). Dữ liệu từ **DBC khách**.
- **VictorScpi** (.3/.4:8010): nguồn lập trình/phát xung (áp đầu cực).
- **SerialEstop** (COM5): đọc tín hiệu E-STOP (guard). **Dwst5Modbus** (COM6): nhiệt-ẩm.

### 2.3 DBC Engine
- **Nạp DBC** do anh cung cấp (VinFast VF3 / khác) → bảng tín hiệu (message_id, start_bit, factor, bitrate QBR/DBR).
- **Map DBC↔kênh** lúc Start (0x0105/0x0106) — khớp hành vi HSBT (ghi đè DBC file flow xuống kênh).
- **Encode** khung BMS để bơm qua CANET; **decode** 0x1004 realtime.

### 2.4 Test Executive (thay HSBT/BTS)
- **Mô hình flow/recipe:** bước CC/CV/CP/CR/REST/LOOP (+ cờ `BMSADVANCEDSET`/`DBCSIGNAL` như `.flow`), BarCode pack.
- **Chuỗi Start chuẩn:** `0x0401 → 0x0211 → 0x0202 → 0x0301` (FileStart kèm BarCode + path flow + StartStep), **tiền-Start:** `StartCheckRelayDev` + `updateBmsAndDbc`.
- **Gating vào bước** (bài học E52): đóng BMS+/KL15 → bơm BMS → chờ **BMS online + áp/nhiệt trong cửa sổ** (`BMSSTARTVOLTAGES/TEMPS`) + relay ready → vào bước; **timeout → mã lỗi RÕ** (không mờ như E52). *(Tái dùng logic `step_engine` của repo.)*
- **State machine mỗi kênh** + bảo vệ (OV/OC/OT, ngược cực), Stop an toàn.
- **Alarm:** giải mã DC alarm/流程告警 (taxonomy đã khảo sát) → tên rõ.

### 2.5 Safety Layer
- **E-STOP guard (COM5):** mọi lệnh-ghi tới tủ bị chặn nếu mất tín hiệu E-STOP (fail-safe) — KHÔNG bỏ qua/giả.
- **Khóa "chỉ-rig":** cờ cấu hình + nhận diện máy (MAC/hostname) để **từ chối chạy lệnh-ghi nếu không phải rig test**.
- Xác nhận chủ động cho các lệnh cấp năng lượng.

### 2.6 Data / HisData
- DB `runs / samples / alarms` (SQLite mặc định, lớp DB thay được → MySQL/PG). Export CSV. *(Tái dùng `host/rb_host/db.py` làm nền.)*

### 2.7 HMI / Dashboard + Auth
- Web UI (live telemetry V/I/SOC/nhiệt, trạng thái 4 kênh, alarm), **trình soạn flow**, quản lý DBC/profile, phân quyền (vận hành/quản trị). *(Tái dùng `host/rb_host/dashboard.py` + `gui.py`.)*

---

## 3. CHỌN NỀN TẢNG (đề xuất)
- **Khuyến nghị: C# / .NET (Windows)** — vì **Advantech DAQNavi có API .NET** (PCI-1734), chạy sẵn trên Advantech PC, và tiện cross-check (đã dùng dotnet). TCP/UDP/Serial/Modbus đều có thư viện .NET.
- Thay thế: Python (nhanh dựng, nhưng driver PCI-1734 phải qua wrapper) · Go. → **Cần anh chốt.**

---

## 4. TÁI DÙNG (không làm lại từ đầu)
| Có sẵn | Dùng cho |
|---|---|
| `rnbc` + `sx-readver.ps1` | lõi đọc Sinexcel → thư viện SinexcelClient |
| Khảo sát giao thức (lệnh/khung/Start/alarm) | đặc tả SinexcelClient + Test Executive |
| `rb-pack-tester/controller/step_engine` | logic gating/step (port sang app PC) |
| `rb-pack-tester/host` (db/dashboard/gui/flow) | Data + HMI + mô hình flow |
| `rb-pack-tester/firmware-bridge/dbc_decode` | tham chiếu decode DBC |
| Bản đồ phần cứng (PCI-1734 DO, CANET, Victor, COM) | Device I/O |

---

## 5. LỘ TRÌNH (phase — mỗi phase có mốc nghiệm thu)
- **P0 — Giám sát CHỈ ĐỌC (an toàn, không rig):** SinexcelClient đọc + lifesync 10000 → dashboard realtime (thay phần "xem" của HSBT). *Chạy được ngay cả trên clone.*
- **P1 — Device I/O trên RIG:** Pci1734Do + CanetClient (bơm BMS) + Victor + E-STOP guard. Nghiệm thu: đánh thức BMS, 0x1004 thoát −1.
- **P2 — Vào bước (RIG có E-STOP):** DBC engine + map DBC + chuỗi Start + gating + 1 kênh chạy CC/CV tới cutoff, Stop an toàn.
- **P3 — Executive đầy đủ:** flow editor, 4 kênh, alarm UI, HisData, phân quyền.
- **P4 — Ngang Haosen + chuyển đổi:** đối chiếu tính năng, migrate dữ liệu/công thức, chạy song song rồi thay.

---

## 6. RỦI RO & GIẢM THIỂU
| Rủi ro | Giảm thiểu |
|---|---|
| Lệnh-ghi tới tủ thật gây nguy hiểm | Chỉ-rig + E-STOP guard + xác nhận + mock khi dev |
| Clean-room/IP (Sinexcel/VinFast) | Tái hiện giao thức (không chép code); DBC/flow do khách nạp |
| Advantech SDK/driver | Chốt .NET + DAQNavi; mock DO để dev offline |
| Thiếu tủ/rig để validate | P0 đọc-only validate trước; P1+ cần rig có E-STOP |
| Lệch giao thức (khung chưa dò hết) | Bắt log DevGdb, so với tủ; bổ sung dần; giữ fallback đọc |

---

## 7. CẦN ANH DUYỆT / QUYẾT
1. **Nền tảng:** C#/.NET (đề xuất) hay Python/Go?
2. **Rig validate:** tủ/rig nào có **E-STOP nối dây** để chạy P1+ (KHÔNG tủ vận hành)? Trên **OP1 thật** hay rig riêng?
3. **DBC & flow:** anh cấp file DBC VinFast + định dạng flow (dùng `.flow` SQLite của Haosen hay định dạng R&B mới)?
4. **HisData:** DB đích (SQLite nội bộ, hay MySQL/khác để tương thích báo cáo cũ)?
5. **Phạm vi P1:** ngang Haosen hoàn toàn, hay MVP (giám sát + 1 kênh chạy) trước?
6. **Phân quyền/đăng nhập** có cần như Haosen không?

> Sau khi anh chốt 6 điểm trên, tôi tách thành backlog theo phase và bắt đầu P0 (SinexcelClient đọc + dashboard — an toàn, chạy được ngay).
