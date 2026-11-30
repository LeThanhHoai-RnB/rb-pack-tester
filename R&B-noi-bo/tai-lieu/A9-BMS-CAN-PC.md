# A9 — PC đảm nhiệm TOÀN BỘ phía BMS/pack (28/11/2026) — NỘI BỘ

> **NỘI BỘ** (chứa IP test-rig + ID CAN BMS VF3). Đọc‑only trên PC, không chạm tủ. Nguồn: `C:\RnB\...appsettings*.json`, `D:\<app-goc>\HSBT\HSBT\config\*`, `D:\test\*.asc`.
> Bối cảnh: anh Hoài xác nhận **"toàn bộ kết nối BMS do PC này đảm nhiệm (CAN, phát xung, recharge)"**. Tài liệu này chứng minh bằng cấu hình.

## 1. PC là bộ MÔ PHỎNG pin/BMS quanh tủ — FACT (appsettings)
Mỗi trong 4 kênh, PC điều khiển 4 nhóm thiết bị để đóng vai "pin + BMS":
| Chức năng | Thiết bị (PC điều khiển) | Địa chỉ |
|---|---|---|
| **BMS CAN‑FD** (khung BMS) | Gateway Ethernet‑CAN "CANet" | CanetA **10.227.234.5**, CanetB **10.227.234.6**, TCP 4001–4004 |
| **"Phát xung"** (mô phỏng tín hiệu) | 2 máy phát hàm **Victor** A/B | **10.227.234.3:8010 / 10.227.234.4:8010** |
| **"Recharge"/đánh thức + relay** | **PCI‑1734 DO** (32 kênh) | relay **BMS+** (cấp nguồn BMS), **KL15** (đánh thức BMS), C1, R1 |
| Nguồn/điện áp đầu cực | **可编程电源** (nguồn lập trình), AO, 30A relay… | qua TcpDevConfig |
- Ánh xạ kênh→gateway: **CH1,2 → 10.227.234.5**; **CH3,4 → 10.227.234.6** (mỗi kênh 2 cổng CAN: 400x/400x+1).
- Ánh xạ relay DO (PCI‑1734): CH1 {C1=DO0,R1=DO1,**BMS+=DO2**,**KL15=DO3**}; CH2 {DO8–11}; CH3 {DO16–19}; CH4 {DO24–27}.
- rnbc: `Power.Type="sim"`, `allowControl=false`, `allowStart=false`, `Mode="Simulation"` (rnbc chỉ đọc/sim; HSBT mới là master điều khiển thật).

## 2. BMS dùng CAN‑FD — FACT (CanChooseInfo/BaudrateConf)
- VF3 BMS: **CAN‑FD, 仲裁 500K / dữ liệu 2M** (DEV0, DEV21 `ChoosFDCAN=true`). Khớp firmware bo giám sát (D1=FDCAN).
- CAN của tủ (DEV20) = CAN classic 500K (nhiều CAN1/2/3/13/14/25).

## 3. Bộ khung BMS thật — FACT (CAN trace 2026‑04‑01, lúc CÓ pack 365V)
- File `111_2026-04-01…​.asc` (5.2MB): **28 ID BMS** (11‑bit) PC bắt được (Rx) từ BMS pack:
  - Tần số cao (~10ms, x9383): **0x125, 0x126, 0x205, 0x206, 0x209, 0x245, 0x174**.
  - Chậm hơn (x3753): **0x5E0, 0x177, 0x215, 0x214, 0x218, 0x375, 0x176, 0x216**, …
- DBC gốc: `FY2025_CANCMX_D3.1_BMS_PT…dbc`, `01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc` (có BMS_Cell_T, BGW SOC…).
- ⇒ Để **mô phỏng không pack**, PC phải **PHÁT (Tx)** đúng bộ ID này với dữ liệu hợp lệ (áp pack, HV_Sts, SOC, nhiệt cell…) qua CANet.

## 4. Ý nghĩa cho E52 — reframe (QUAN TRỌNG)
- "DBC offline → bit 51" KHÔNG phải vì vật lý không có pin, mà vì **bo control không nhận được khung BMS do PC phát**. Toàn bộ đầu vào BMS mà bo control chờ đều **do PC tạo ra**:
  1. Khung **BMS CAN‑FD** (Tx qua CANet 10.227.234.5/.6) — nếu không phát / sai DBC / gateway không thông → bo control thấy DBC offline.
  2. **KL15 + BMS+** (PCI‑1734 DO) — đánh thức & cấp nguồn BMS mô phỏng.
  3. **Áp đầu cực** (nguồn lập trình / Victor) — để đạt điều kiện áp lúc Start.
- ⇒ **Hướng xử lý E52 nằm ở PHÍA PC (mô phỏng BMS), KHÔNG phải sửa firmware.** Chính là các bài **B4S/B4H (with‑bms‑sim)**: cho PC phát BMS giả + KL15/BMS+ + áp, xem bo control có vào bước không.
- Việc này cần **tác động** (phát CAN, bật DO) → bị khóa E‑STOP guard trên PC clone A9; chạy được trên **rig OP1 có E‑STOP thật**.

## 5. Việc đọc tiếp có thể làm (đọc‑only)
- Giải mã 28 ID theo DBC (0x125/205/209… là message gì: HV_Sts, Pack V/I, SOC, Contactor) để biết tín hiệu nào bo control bắt buộc.
- Trích STEP.BMSADVANCEDSET của `test.flow` xem bước hiện bật kiểm tra BMS gì.
- Kiểm thông mạng tới CANet 10.227.234.5/.6 & Victor (ping, KHÔNG gửi CAN) — xác nhận gateway sống.

## 6. Việc KHÔNG làm
- KHÔNG sửa/nạp firmware (quy tắc anh Hoài; không chạm bit 51 ở control board).
- KHÔNG tự phát CAN/bật DO trên A9 (E‑STOP guard; để rig OP1).
