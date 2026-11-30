# Firmware bo giám sát CDC-MP157 (V10431) – hiểu biết sau khi giải mã lại

Cập nhật 27/11/2026. Dựa trên Ghidra 12.2 (nạp lại tại nền 0x08007FF0, 146 hàm) + chuỗi + tên module. Đánh dấu FACT / INFERENCE / GIỚI HẠN.

## 1. Đây là firmware gì (FACT)

- **Vi điều khiển STM32** (ARM Cortex-M, Thumb-2), sinh bằng **STM32CubeMX (HAL)**, biên dịch bằng **GCC của ST** (gnu-tools-for-stm32 11.3.rel1, 2023). Bảng vector thật ở 0x08008000 (app sau bootloader).
- Đây là **bo giám sát / giao tiếp (监控板)** của tủ Sinexcel – model **CDC-MP157, CANFD(485)**, bản DBC **V10431 (1043)**. Nó KHÔNG phải là bộ điều khiển công suất; nó là cầu nối dữ liệu BMS.
- Rất nhiều hàm "to" trong ảnh là **thư viện C chuẩn** (chia 64-bit của libgcc, định dạng số thực dtoa/mprec, printf/vfprintf của newlib) – không phải logic ứng dụng. Logic ứng dụng là phần nhỏ hơn, phần nhiều chạy theo ngắt.

## 2. Các khối chức năng (FACT – từ tên file nguồn và chuỗi)

| Khối | Vai trò |
|---|---|
| `main.c` | khởi tạo HAL + vòng lặp chính |
| `fdcan.c` | 3× FDCAN (FDCAN1/2/3) nhận khung BMS. "CH_D1_FDCAN program starting" → **D1 = CAN-FD** |
| `usart.c` | UART1/2/3 (RS-485). "CH_D2_R485 program starting" → **D2 = RS-485** (khớp tên "CANFD(485)") |
| `can2spi.c` | **lõi cầu nối**: chuyển khung BMS nhận được sang bộ điều khiển chính qua SPI |
| `spi.c` | liên kết SPI tới bộ điều khiển chính (DSP). "HAL_SPI_RxCpltCallback" |
| `crc.c` | kiểm khung đầu vào: "CRCerror %04X", "LENerror %02X", "TxIDerror %04X" → khung sai bị loại |
| `flash_driver.c` | lưu/cập nhật **bảng DBC trong flash** (bản 1043) |
| `iwdg.c` | watchdog độc lập – reset MCU nếu vòng lặp treo |
| `tim.c` | timer cho tác vụ định kỳ và đo timeout |

## 3. Nó hoạt động thế nào (FACT về cơ chế, INFERENCE về chi tiết)

1. **Nhận BMS:** FDCAN1 (D1) và RS-485 (D2) nhận các khung BMS của pack. Mỗi khung được kiểm **TxID, độ dài (LEN), CRC**; sai thì loại và đếm lỗi.
2. **Cầu sang bộ điều khiển chính:** `can2spi` đóng gói dữ liệu BMS hợp lệ và đẩy sang DSP chính qua **SPI**. Theo chiều ngược lại, DSP gửi lệnh/nhịp xuống bo.
3. **Theo dõi "tươi" của DBC:** bo giữ mốc thời gian mỗi DBC ("DBC1/2/3 **new time**" so với "**current time**"). Có khung mới hợp lệ → mốc tiến; không có → mốc đứng yên ⇒ bộ điều khiển chính coi DBC đó **offline (DBC离线)**. Các hàm `dbcC1/2/3()` phát DBC, `Setsenddbc1/2/3()` nạp bảng phát.
4. **Nhịp sống (life frame):** "SEND_LIFE_FRAME" / kiểm "lifeFrame == 0" – bo và DSP trao nhịp sống; mất nhịp là lỗi.
5. **Lệnh STOP:** "*****CTRL_CMD_STOP*****" – bo nhận và xử lý lệnh dừng qua cầu.
6. **An toàn:** callback lỗi cho FDCAN (FIFO rỗng, error status), SPI (error flag), UART (error code), assertion `_Error_Handler`, và watchdog.

## 4. Giới hạn (phải nói rõ)

- **Ảnh .bin này chỉ là MỘT bank – chương trình kênh D1.** Có tham chiếu tới vùng flash **0x0802xxxx nằm ngoài ảnh** ⇒ code dùng chung và **bảng dữ liệu DBC** ở bank khác, không có trong file. Vì vậy **không dựng lại được toàn bộ luồng** phát DBC/điều kiện từ riêng file này.
- **Quyết định "cho vào bước" KHÔNG nằm ở bo này.** Bo giám sát chỉ chuyển tiếp dữ liệu BMS + tình trạng tươi. Điều kiện để tủ vào bước (và timeout → bit 51 / 工步启动超时) nằm ở **bộ điều khiển công suất chính (DCDC M1402F1271 / DCAC M114)**, không có trong firmware bo giám sát.
- Mã giả của phần runtime (printf, chia số) rõ; mã ứng dụng cốt lõi chạy theo ngắt nên Ghidra dựng kém hơn – các kết luận hành vi dựa trên chuỗi + tên module, có căn cứ nhưng không phải từng dòng.

## 5. Liên hệ lỗi OP1 / E52 (không pack)

- Nhiệm vụ của bo này là **cấp dữ liệu BMS/DBC tươi và hợp lệ** cho bộ điều khiển chính.
- Khi **không có pack**: không có khung BMS trên FDCAN/485 ⇒ "DBC current time" không tiến ⇒ bộ điều khiển chính thấy **DBC offline** ⇒ không cho vào bước ⇒ sau timeout báo **工步启动超时 (E52)**.
- Firmware xác nhận **cơ chế phát hiện DBC offline nằm ở bo giám sát** (theo dõi mốc thời gian), nhưng **ngưỡng timeout và điều kiện chặn bước nằm ở bộ điều khiển chính**. Muốn giải lỗi tận gốc cần đọc thêm firmware DSP chính (0x0801/0x3020: M1402F1271 / M114), không nằm trong file V10431 này.
