# Phân tích firmware & hành vi board điều khiển (tủ A9) – 27/11/2026

Chỉ đọc. Phân tích tĩnh firmware trong Ghidra + 1 test case **chỉ đọc** trên board thật (lifesync, không điều khiển).

## A. Phân tích tĩnh firmware V10431 (Ghidra 12.2)

**Công cụ:** `D:\Tools\ghidra-projects\fw-analysis\FW_V10431.gpr`; mã giả đầy đủ: `firmware-decompiled.c` (146 hàm).

**Bố cục ảnh:**
- File có 16 byte header (magic `7E 40` ×4). Bảng vector thật ở offset 16; SP = 0x20020000, Reset = 0x0801D9CD (Thumb). Nền nạp đúng trong Ghidra = **0x08007FF0** (để offset 16 ↦ 0x08008000, khớp địa chỉ thật trong literal pool).
- Ảnh này chỉ là **MỘT bank – chương trình kênh D1** ("CH_D1_FDCAN program starting"). Có tham chiếu tới vùng 0x08022xxx nằm **ngoài** ảnh ⇒ code/dữ liệu dùng chung (và bảng DBC) ở bank flash khác, không có trong file. Vì vậy không dựng được control-flow đầy đủ của đường nạp DBC chỉ từ file này.

**Nền tảng:** STM32 (ARM Cortex-M, Thumb-2), sinh bằng STM32CubeMX, biên dịch bằng gnu-tools-for-stm32 11.3.rel1 (GCC của ST). Các module (từ chuỗi đường dẫn nguồn):

| File nguồn | Vai trò |
|---|---|
| `main.c` | vòng lặp chính |
| `fdcan.c` | 3× FDCAN (FDCAN1/2/3) – nhận DBC BMS. "CH_D1_FDCAN", "CH_D2_R485" ⇒ D1 = CAN-FD, D2 = RS-485 (khớp tên file "CANFD(485)") |
| `can2spi.c` | cầu nối CAN ↔ SPI: chuyển khung BMS sang bộ điều khiển chính qua SPI |
| `spi.c` | liên kết SPI tới bộ điều khiển chính |
| `usart.c` | UART1/2/3 (RS-485) |
| `tim.c`, `iwdg.c` | timer, watchdog độc lập |
| `crc.c` | kiểm CRC khung ("CRCerror %04X", "LENerror %02X", "TxIDerror %04X") |
| `flash_driver.c` | lưu/cập nhật bảng DBC trong flash |

**Cơ chế liên quan lỗi DBC离线 / E52 (từ chuỗi):**
- Board **kiểm từng khung BMS**: TxID, độ dài (LEN), CRC. Khung sai bị loại.
- Board giữ mốc thời gian mỗi DBC: so **"DBC new time" vs "DBC current time"** (chuỗi `DBC1/2/3 new time` và `current time`). Nếu không có khung mới → timestamp không tiến ⇒ bộ điều khiển chính coi **DBC offline** (DBC离线).
- **SEND_LIFE_FRAME / "lifeFrame == 0"**: board trao đổi nhịp sống với bộ điều khiển chính; mất nhịp là lỗi.
- **"*****CTRL_CMD_STOP*****"**: board nhận lệnh STOP qua cầu nối.
- `dbcC1/2/3()`, `Setsenddbc1/2/3()`: hàm gửi DBC ra 3 kênh và nạp bảng gửi. (Mã các hàm này nằm ở bank khác, không có trong ảnh.)

→ **Giả thuyết cho OP1:** khi không có pack, FDCAN không nhận khung BMS hợp lệ nào ⇒ "DBC current time" không tiến ⇒ DBC offline ⇒ bộ điều khiển chính không cho vào bước, sau timeout báo 工步启动超时 (E52). Nhất quán với dữ liệu test dưới đây.

## B. Test case CHỈ ĐỌC trên board thật (lifesync 60 s, 18:50)

File: `A9-cabinet-probe\testcase-ro-185048\`.

- **Realtime 4 kênh** (ổn định suốt 60 s): CH1/CH2/CH4 = Complete 5/5, 0 V; **CH3 = ErrRestart, ~0,145–0,149 V**, không alarm.
- **Tín hiệu BMS (0x1004):** 3960 bản ghi, **toàn bộ giá trị = -1 (không có dữ liệu) hoặc 0** trên cả 4 kênh ⇒ **board KHÔNG nhận dữ liệu DBC/BMS nào**. Đúng trạng thái không pack, DBC offline.
- **Aux (0x1002):** có khung nhưng không mang dữ liệu BMS.

→ Xác nhận bằng quan sát: ở trạng thái không pack, board không có khung BMS hợp lệ nên DBC coi như offline — khớp giả thuyết firmware ở trên.

### B2. Đợt đọc bổ sung 19:11 (gdb-info + lifesync, chỉ đọc)

**FACT:**
- Phiên bản DBC/BMS (0x3020): `DBC:M123 (Dx No.1~4: _1043_1043_0_0)` ⇒ trên **bo giám sát** chỉ có 2 kênh BMS mang DBC 1043 (**D1 = CAN-FD, D2 = RS-485** — khớp "CH_D1_FDCAN"/"CH_D2_R485" trong firmware); **D3, D4 = 0** (không nạp). Đây là kênh giao tiếp BMS của bo, KHÔNG phải 4 kênh công suất.
- Tham số kênh (0x3014) không đổi: CH1/CH2/CH4 = 390/320 V, ±53 A, ±21 kW; **CH3 = 1100 / −10 V, ±155 A** (mặc định nhà máy — CH3 chưa từng được nạp quy trình/giới hạn).
- 4 module DC/DC: 1000 V/150 A, không alarm, bus ~1094 V.
- Realtime vẫn: CH1/2/4 Complete, CH3 ErrRestart ~0,15 V, 0 V/0 A, không alarm. BMS 0x1004 vẫn toàn −1.

**INFERENCE (đồng hồ tủ đã reset về năm 2000, mã trạng thái chưa chốt nghĩa):**
- Nhật ký lịch sử (0x3101) của CH3: bản ghi cuối đang mở (chưa có end), cờ = 1 — nhất quán với việc CH3 hiện kẹt ErrRestart. Không suy ra được nguyên nhân gốc chỉ từ dữ liệu đọc.
- CH3 mang giới hạn mặc định (chưa cấu hình) đi cùng trạng thái ErrRestart: CH3 có thể **chưa bao giờ chạy quy trình nào** trên tủ này (khớp HisData: không có lần chạy CH3).

→ Giới hạn của dữ liệu chỉ đọc: xác nhận được trạng thái **không pack ⇒ DBC offline** và cấu hình tủ, nhưng **không kiểm được** liệu khi DBC online (pack thật hoặc BMS giả) tủ có cho vào bước hay không. Đó là việc của các test case tác động ở mục C — hiện bị khóa an toàn "hai master" chặn (SystemPlatform đang chạy; tắt cần quyền admin phiên này không có).

## C. Các test case TIẾP THEO và phân loại an toàn

| Test case | Tác động | Trạng thái |
|---|---|---|
| Lặp lại lifesync / gdb-info ở điều kiện khác, đọc log tủ | Chỉ đọc | **Chạy được ngay** |
| Đọc realtime dài hơn, bắt lúc Haosen chạy (nếu có ca thật) | Chỉ đọc | Chạy được ngay |
| `bms-sim`: bơm khung BMS giả để xem DBC có "online" và board có cho vào bước không | **GHI xuống bus CAN của tủ đang sống** | ⚠️ Cần anh Hoài + PM ký, có người tại chỗ |
| `dc-out` / `step-check`: kích đầu ra / thử vào bước | **Kích tầng công suất 1000 V/150 A** | ⛔ Nguy hiểm. Cần test plan dòng thật được duyệt, có người tại chỗ |
| `cab-clear`: xóa cảnh báo/ErrRestart kênh | **Đổi trạng thái tủ** | ⚠️ Cần anh Hoài + PM ký |

Các test case bơm BMS / kích đầu ra / xóa lỗi đều bị PM cấm trong bản giao việc ban đầu và có rủi ro vật lý thật. Em sẽ không tự chạy; cần anh và PM ký riêng, kèm test plan và có người đứng tại tủ.
