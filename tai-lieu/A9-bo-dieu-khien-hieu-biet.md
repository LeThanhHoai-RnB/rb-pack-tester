# Bo điều khiển Sinexcel (中位机 / module controller) – toàn bộ hiểu biết

Cập nhật 27/11/2026. "Bo điều khiển" ở đây = bộ não chạy quy trình + giao thức, KHÔNG phải bo công suất AC/DC (M114) hay DC/DC (M1402F1271), và KHÔNG phải bo giám sát BMS CDC-MP157 (V10431).

**Nguồn hiểu biết (và giới hạn):** em CHƯA giải mã được binary của bo điều khiển (phần mềm Linux "monitor"/"BatteryDetect" không có trên máy này). Hiểu biết dưới đây đến từ: (a) giao thức do R&B dịch ngược từ phần mềm Haosen BTS + bắt gói thật (docs 07/28/29/30 em đã đọc), (b) các lệnh ĐỌC em tự chạy trên tủ (gdb-info 10004, realtime 10000, nhật ký 0x3101/3102), (c) quan sát hành vi thực. Đánh dấu FACT / INFERENCE.

## 1. Nó là gì (phần cứng + phần mềm)

- **Phần cứng:** module **MYIR MYC-YA157C-V3-8E-512D-80-C (STM32MP157** – Cortex-A7 chạy Linux + Cortex-M4), nhãn "sinexcel". Đây là 中位机 (middle controller).
- **Phần mềm:** app Linux **`/opt/monitor`** (gói `monitor.tar.gz`) + dữ liệu `/opt/BatteryDetect/log/hisdata_*.dat`. Cập nhật qua SD/USB (update.sh/install.sh của DevGdb).
- **Phiên bản (đọc 0x3020):** tổng **M2587KDp241Up4.60-C8-S**; module con: UI M143B000, BG M107, TCP M347-S, NET M129, AUX M220, EXT M109, RIP/RLY M200, LED M100; BMS/DBC **M123**.
- **Quy mô:** 4 kênh, mỗi kênh gắn 1 module DC/DC (1000 V/150 A) + 1 module AC/DC.

## 2. Nó nói chuyện thế nào (bo điều khiển là đầu kia của giao thức)

Khung chung mọi cổng: `EF×8 | LEN(u16) | VER | SN | NUM | IDX | CMD(u16) | payload | EE EE`. PC gửi VER=00, tủ trả VER=08. Không CRC. Phản hồi dài chia mảnh (IDX tăng, CMD hiển thị 0x0002/3/4).

| Cổng | Chiều | Dùng để |
|---|---|---|
| **TCP 10001** | PC→tủ | Lệnh điều khiển: 0x0000 LifeSync (3 s/lần), 0x0001 TimeSync, **0x0301 Start/FileStart**, **0x0302 Stop**, 0x0303/4 Pause/Continue, 0x0310 ClearWarning, 0x030D SetComplete, 0x0801 ReadDeviceInfo, 0x0105/0106 nạp cấu hình CAN/DBC, 0x0202 TransportStepData |
| **UDP 10000** | tủ→PC | Realtime đẩy về IP master (192.168.1.50): **0x1001** từng kênh (status, step, V/I/T, cảnh báo AC/DC, **event log/value**), 0x1002 aux, 0x1004 BMS, 0x1005 value |
| **TCP 10004** | PC→tủ | Debug/gdb: ĐỌC 0x3011 (module DC), 0x3013 (module AC), **0x3014 (cửa sổ áp/dòng/công suất từng kênh)**, 0x3020 (phiên bản), 0x3101/3102 (nhật ký). GHI (nguy hiểm, rnbc chặn): 0x3001/3002 đặt tham số, 0x3030-33 mã ĐK/IP, 0x3501/3502 nạp firmware |

**Quan trọng:** phần mềm Haosen (SystemPlatform) **KHÔNG** nói trực tiếp giao thức nhị phân 10001. Nó gửi **JSON {Cmd,Jstring}** qua TCP **10020** tới phần mềm trung gian **BTS**; BTS mới dịch sang khung nhị phân xuống bo điều khiển. Vậy "master" nhị phân của bo điều khiển là **BTS** (hoặc rnbc). (docs/29)

## 3. Máy trạng thái kênh (bo điều khiển giữ, đẩy qua 0x1001)

- **Trạng thái:** 0 Disconnect · 1 Charge · 2 Discharge · 3 Shelve(Rest) · 4 Protect · 5 Pause · 6 Stop · 7 Complete · **8 ErrRestart** · 9 InQueue · 67 WaitTempDebug · 255 Other.
- **Loại bước:** Rest, CC sạc/xả, CV sạc/xả, CC-CV, DCIR… (mã trong SystemStepTable).
- **Mỗi lần Start thành công, bo điều khiển GHI giới hạn của quy trình xuống module** (áp trên/dưới, dòng ±, công suất ±, bảo vệ nhiệt) — thấy trong nhật ký 0x3102. Lần Start hỏng (không pack) chỉ ghi giá trị mặc định (1100 V/155 A) rồi dừng. (docs/28, nhật ký tủ)

## 4. Hành vi vào bước & lỗi E52 (phần cốt lõi anh cần)

- PC gửi **Start 0x0301 khi không pack**: bo điều khiển **ACK ret=0** (chấp nhận), nhưng kênh đứng **"Complete 5/5"**, không vào bước; **~7 s sau báo DC bit 51 "Step start overtime" (工步启动超时)**.
- ⇒ Bo điều khiển có **một tập điều kiện tiền đề** phải thỏa trước khi nó lập trình module và vào bước. Hai ứng viên:
  - **DBC/BMS online** — bo giám sát CDC-MP157 phải đang cấp dữ liệu BMS tươi (mốc "DBC current time" tiến). Không pack → không khung BMS → DBC offline.
  - **H8: đầu ra phải có áp pin** — HisData cho thấy mọi lần chạy được đều có áp ở đầu ra; chưa có đối chứng chạy khi đầu ra hở.
- Nếu tiền đề không thỏa, bo không vào bước → hết giờ → **bit 51**. Đây là **gate E52 nằm trong bo điều khiển**.
- **Lưu ý từ nhật ký (docs/28):** mỗi lần Start thành công tủ ghi giới hạn thật (320–390 V, 53 A); lần hỏng chỉ ghi mặc định → tức bo **dừng TRƯỚC khi lập trình module**, nên giả thuyết "cửa sổ áp là nguyên nhân" bị hạ xuống yếu, còn "cần áp pin" vẫn đứng.

## 5. Nó điều khiển cái gì / KHÔNG điều khiển cái gì

**Bo điều khiển LÀM:** nhận lệnh bước + giới hạn → lập trình & lái **module DC/DC, AC/DC** để thực thi (CC/CV…) → đo V/I/T, ép cửa sổ bảo vệ → báo trạng thái/cảnh báo/nhật ký → giữ **interlock DBC/BMS** và **nhịp sống**.

**Bo điều khiển KHÔNG làm (nằm ở PC):** **thứ tự relay C1/R1/BMS+/KL15, thời gian chờ, điều kiện HV/cách điện** đều ở **phía PC** (scheme trong MongoDB của Haosen, hay plan JSON của rnbc). PC đóng/mở relay qua **PCI-1734 (DO)**, giả tín hiệu VCU/BMS qua **CAN (ZLG)**, rồi mới gửi **một lệnh Start** xuống bo. Bo không hard-code thời điểm KL15/BMS+/HV. (docs/29, 30)

Trình tự quy trình VF3 (PC dàn dựng, bo điều khiển thực thi bước cuối): mở 4 relay → giả crash máy phát xung → **BMS+ on → chờ 1,5 s → KL15 on** → chờ HVIL=0 / Sys_STS=1 → đo cách điện (0x217?) → **tụ nạp C1 on, VCU 0x199 HvReq=1, chờ HVOnOff=2** → so OCV 356–380 V → **Start (sạc CC-CV 52 A tới SOC)** → xong: HvReq=0 chờ HV=0 → R xả → KL15 off, chờ Sys_STS=6 → BMS+ off → mở relay. (docs/30)

## 6. An toàn / interlock trong bo điều khiển

- **Cửa sổ bảo vệ từng kênh** (V/I/P/nhiệt): vượt → trạng thái **Protect**, tủ tự dừng.
- **bit 51 Step start overtime** khi không vào được bước.
- **Trạng thái/alarm module** (comm, DCDC/DCAC alarm).
- **E-STOP:** trong Haosen chỉ là **cờ phần mềm** trên PC (đọc COM5, nhả không xác nhận) — khuyến nghị có mạch E-STOP phần cứng độc lập. rnbc làm chặt hơn (ghi 0 cả 32 DO khi tác động/đọc lỗi/mất tín hiệu). (docs/29)

## 7. Đối chiếu tủ A9 ↔ OP1 (bo điều khiển)

- Tủ A9: Unit 20, MidVersion/DCDC/DCAC **giống OP1**; BMS/DBC **M123, D1/D2 = 1043**. CH3 ErrRestart mang giới hạn mặc định (chưa từng chạy). Realtime: không pack → BMS 0x1004 toàn −1 → DBC offline → đúng mạch E52.
- Khác biệt cần so tiếp với OP1: **Unit (20↔21)**, cấu hình CAN (A9 500 k thường, ini DEV21 đặt CAN-FD), và DBC gán kênh.

## 8. Việc cần để hiểu tận gốc gate E52 (ngoài tầm file hiện có)

1. **Đọc firmware "monitor" của bo điều khiển** (gói monitor.tar.gz trên bo Linux) — nơi thật sự chứa gate vào bước/bit 51. Chưa có trên máy này.
2. Test có tác động (bms-sim / step-check / dc-out) để xác nhận DBC-online hoặc áp pin có mở được bước không — đang bị khóa "hai master" chặn (cần tắt HSBT = admin).
3. Đối chiếu dòng BMS 0x3020 của OP1 với A9.
