# A9 — Annotate firmware module G4 (V10431) — NỘI BỘ (28/11/2026)

> NỘI BỘ. Firmware `A99173046-…-CDC-MP157-CANFD(485)-D1(D2)-DBC-V10431.bin` (89.968 B). Nguồn: objdump (arm-gnu, base 0x08008000) + bảng vector + strings nhúng + Ghidra decompile. FACT = đọc trực tiếp từ bin; INF = suy luận.
>
> ⚠️ **Phạm vi:** đây là firmware **module mở rộng G4** (cầu CAN↔SPI), **KHÔNG phải nơi quyết E52**. Quyết định E52 ở app **BG `periper_manager`** trên **MP157** (binary khác, chưa đọc — chờ mật khẩu). Firmware này chỉ cho thấy **đường dữ liệu BMS CAN‑FD đi lên MP157**.

## 1. Nhận dạng & bản đồ nạp (FACT)
- Lõi **ARM Cortex‑M (STM32G4), Thumb**, bare‑metal (HAL của ST — thấy `../Core/Src/*.c`).
- **16 byte header** đầu (`40 7E 40 7E …`), **bảng vector tại offset 0x10**.
- **Ảnh nạp base `0x08008000`** (bootloader chiếm 32KB đầu 0x08000000–0x08008000). Ảnh: `0x08008000`–`0x0801DF70`.
- **SP ban đầu `0x20020000`** · **Reset `0x0801D9CC`** · default handler (vòng lặp lỗi) `0x0801DA1C`.
- Truy cập ngoại vi qua **base `0x40000000` (APB1) + offset** và **`0x48000000` (GPIO)** → không lộ địa chỉ tuyệt đối trong decompile.

## 2. Bảng ngắt đang BẬT = đường dữ liệu thời gian thực (FACT)
| IRQ | Tên | Vai trò |
|---|---|---|
| 13–17 | DMA1_CH3…7 | DMA cho SPI/UART |
| **21** | **FDCAN1_IT0** | **RX kênh CAN 1** |
| **86** | **FDCAN2_IT0** | **RX kênh CAN 2** |
| **88** | **FDCAN3_IT0** | **RX kênh CAN 3** |
| **35** | **SPI1** | **Cầu lên MP157 (SPI slave)** |
| **37/38/39** | **USART1/2/3** | **3 kênh RS485 (chế độ D2)** |
| 25 / 54 | TIM1_UP / TIM7 | nhịp định thời |
| 56, 57, 96 | (chưa chắc) | tùy biến thể G4 (UCPD/TIM khác) |
- ⇒ **Đúng 3 FDCAN + 3 USART485 + 1 SPI/module** → khớp mô hình "mỗi module G4 = 3 kênh CAN (hoặc 3 RS485)".

## 3. Cấu trúc nguồn (FACT — từ chuỗi path nhúng)
- **`../Core/Src/can2spi.c`** ← lõi: **cầu CAN ↔ SPI** (gom khung FDCAN đẩy lên MP157 qua SPI1).
- `../Core/Src/fdcan.c` · `../Core/Src/spi.c` · `../Core/Src/flash_driver.c` (ghi/đọc flash nội).
- Callback HAL thấy rõ: `HAL_FDCAN_GetRxMessage FDCAN1/2/3`, `HAL_FDCAN_ErrorCallback/ErrorStatusCallback`, `HAL_SPI_RxCpltCallback`, `HAL_SPI_ERROR_FLAG`, `UART1/2/3 Error_Code`.

## 4. Chọn chế độ D1/D2 (FACT)
- Banner khởi động: **`CH_D1_FDCAN program starting`** (module CAN) / **`CH_D2_R485 program starting`** (module RS485).
- `Version:%d %s %s` — in version lúc boot.
- ⇒ **1 firmware chung**, boot tự nhận loại module → chạy nhánh FDCAN (D1) hoặc RS485 (D2). Giải thích tên file `…CANFD(485)-D1(D2)…`.

## 5. Xử lý DBC + kiểm khung — LIÊN HỆ E52 (FACT + INF)
- **3 bộ DBC** song song (khớp 3 FDCAN): hàm `dbcC1() dbcC2() dbcC3()`, `Setsenddbc1/2/3()`, buffer `g_ui8RevBuf1…`.
- **Theo dõi thời gian DBC:** log `DBC1 new time:%02X…`, `DBC1 current time:%02X…` (8 byte) cho cả DBC1/2/3 → G4 **so sánh mốc thời gian khung BMS mới vs hiện tại** (phát hiện khung đứng/stale).
- **Kiểm tính hợp lệ khung CAN nhận:** `TxIDerror:%04X`, `LENerror:%02X`, `CRCerror:%04X` → G4 lọc sai ID / sai độ dài / sai CRC trước khi đẩy lên MP157.
- **INF (E52):** G4 chỉ **chuyển tiếp + lọc** BMS CAN‑FD lên MP157 và theo dõi mốc thời gian DBC. Nếu PC **không bơm đúng khung BMS** (không pack) → FDCAN FIFO rỗng (`GetRxMessage … FIFO_EMPTY`) / DBC time không cập nhật → MP157 thấy BMS offline → **bit 51 = E52**. Firmware này **không tự quyết E52**; nó cung cấp dữ liệu để MP157 quyết.

## 6. Trạng thái bản decompile & kết quả chạy lại Ghidra (29/11)
- `firmware-decompiled.c` (175KB, export cũ, THÔ) và **`firmware-G4-annotated.c`** (180KB, 158 hàm — bản mới, base đúng `0x08008000`, đã đặt tên **19 ISR** system+DMA).
- **Đã chạy lại Ghidra headless 3 vòng** (JDK21, base 0x08008000, Java GhidraScript):
  - ✅ Nạp đúng base, đặt tên ISR theo bảng vector (Reset/NMI/HardFault/SysTick/DMA1_CH3‑6…).
  - ❌ **Đặt tên hàm theo chuỗi log (`dbcC1()`, `HAL_SPI_RxCpltCallback`, `FDCANx_RxRead`…) BẤT THÀNH:** Ghidra báo **NO‑REF** cho cả 16 địa chỉ chuỗi → code **không có reference tĩnh** tới chuỗi (nạp gián tiếp qua bảng con trỏ / hàm log trung tâm). Phân tích tĩnh mặc định không map được.
  - ⇒ Muốn tên hoá từng hàm `dbc/can2spi/FDCAN_RX` cần **RE thủ công sâu** (ép disassemble + lần bảng con trỏ chuỗi). **Chi phí lớn, giá trị phụ** vì E52 quyết ở MP157.
- **Vòng 4 (aggressive analysis):** bật ARM Aggressive Instruction Finder → disassemble lên **407 hàm** (từ 158). **Vẫn 0 reference** tới chuỗi → xác nhận tuyệt đối: địa chỉ chuỗi/thanh ghi tạo bằng **PC‑relative + base/offset, không để lại con trỏ/hằng tĩnh**.
- **VERDICT RE sâu (29/11):** đã thử 4 vòng Ghidra (base đúng, Java script, hardcoded‑addr, regex, aggressive) + objdump force‑thumb + byte‑scan literal pool → **không công cụ tĩnh nào tự đặt tên hàm logic được**. Các hàm lớn chứa logic: `FUN_0801ad28` (765 dòng), `FUN_08014218` (529), `FUN_0800ac3c/0800a564/08009e8c` (407). Handler ngắt = stub 16B gọi vào các hàm này.
- **Còn lại chỉ có đọc tay pseudocode** (400–765 dòng/hàm, đầy `DAT_`, không tên thanh ghi) để suy logic theo hành vi — cực tốn công, **ROI thấp** vì E52 quyết ở MP157. **Khuyến nghị: dừng G4 ở mức cấu trúc (phần 1‑5)**; dồn RE sâu cho **app BG của MP157** khi có mật khẩu.
- Bản decompile mới: `firmware/firmware-G4-annotated.c` (407 hàm, 625KB, base đúng, ISR system/DMA có tên).

## 7. RE THỦ CÔNG — lõi DBC decode (29/11, đọc tay pseudocode)
Vì auto‑naming bất khả (phần 6), đã **đọc tay** và nhận diện được **26 hàm**. Phát hiện lõi:

**`DBC_decode_ch1/2/3` (`FUN_08009e8c` / `0800a564` / `0800ac3c`)** = engine giải mã DBC cho 3 kênh (gần như giống hệt nhau, chỉ khác base dữ liệu):
1. **Khớp ID khung CAN nhận** với bảng mô tả DBC (`DAT_0800a140`, mỗi mục 3 word); `*ID & 0x7fffffff`, **bit 31 = cờ "đã nhận"**.
2. **Với mỗi signal:** trích bit theo **endian+dấu** (4 biến thể `dbc_sig_extract_A/B/C/D` = `FUN_08012920/a00/b3c/c28`) → **scale factor/offset** (soft‑float `raw_to_float_e0/e1`, `float_scale_muladd`=`FUN_080082ec`) → **kiểm min/max** (`float_range_cmp`=`FUN_08008b28`) → lưu giá trị + **cờ trạng thái** (0x1000/0x2000/0x3000) vào bảng signal (`DAT_0800a440`).
3. Dựng **8 byte timestamp DBC** (`int_to_bcd2`=`FUN_080091b8`) và gom vào **buffer ~2KB** (`DAT_0800a430`) → gửi SPI lên MP157.

**🔑 Phát hiện mới quan trọng:** G4 **KHÔNG chỉ chuyển tiếp khung thô** — nó **giải mã ĐẦY ĐỦ DBC** (bit‑extract + scale + range‑check) rồi gửi **giá trị signal đã giải + cờ hợp lệ** lên MP157.
→ **Tinh chỉnh bức tranh E52:** MP157 nhận **signal BMS đã giải + cờ nhận/hợp lệ từng tín hiệu**. Không pack → không khung CAN → signal không bao giờ được đánh cờ "đã nhận/hợp lệ" → MP157 thấy BMS thiếu/stale → **bit 51 = E52**. (Vẫn: quyết định cuối ở MP157.)

**Bản đồ tên hàm** (đọc tay, đã áp vào `firmware-G4-annotated.c`): DBC_decode_ch1/2/3, dbc_sig_extract_A‑D, raw_to_float_e0/e1, float_scale_muladd, float_range_cmp, float_to_int/u32, int_to_bcd2, parse_time_field, memset_fw. *(Nhãn endian A/B/C/D là tạm — chắc về vai trò, chưa chắc LE/BE.)*

## 8. RE THỦ CÔNG — bộ điều phối & đường dữ liệu đầy đủ (29/11)
**`main_can485_dispatch` (`FUN_08014218`, 529 dòng)** = vòng lặp chính:
- **Cờ chế độ `DAT_08014e5c`**: `0` = đường **FDCAN (D1)**; `1` = đường **RS485 (D2)** (gọi `rs485_handler_1/2`=`FUN_0800b314/0800b7f0`).
- Đường FDCAN: với **từng kênh 1/2/3**: `fdcan_rx_level`(`FUN_080165a4`, đếm khung FIFO) → `fdcan_get_rx_msg`(`FUN_0801648c`) → **`DBC_decode_chN`**.

**`fdcan_get_rx_msg` (`FUN_0801648c`)** = đọc 1 khung từ **FDCAN message RAM** (đọc reg RXF0S/RXF1S offset `0x90`/`0x98`, phần tử `0x48` byte, tách **ID chuẩn/mở rộng** qua bit XTD `0x40000000`). Khớp đúng chuẩn FDCAN STM32G4.

**→ ĐƯỜNG DỮ LIỆU G4 HOÀN CHỈNH (đã dựng lại bằng đọc tay):**
```
FDCAN1/2/3 FIFO ─ fdcan_get_rx_msg ─► DBC_decode_chN ─► [giải DBC: bit-extract+scale+range-check]
   (BMS CAN-FD)                           │
                                          ├─► bảng signal (DAT_0800a440) + cờ hợp lệ
                                          └─► buffer ~2KB (DAT_0800a430) ─ SPI slave ─► MP157 (master)
```
Mode D1/D2 do `DAT_08014e5c` chọn. 31 hàm đã đặt tên trong `firmware-G4-annotated.c`.

## 9. RE THỦ CÔNG — đường D2 (RS485) + init/mode‑select (29/11)
**Đường D2 = CÙNG engine giải DBC, khác lớp truyền:** `rs485_handler_1/2/3` (`FUN_0800b314/0800b7f0/0800bccc`) — mỗi kênh:
- Nhận khung qua **USART/RS485** (buffer `0x4b0`), **khớp header lệnh** trong bảng (so byte đầu khung vs bảng command), rồi **giải DBC bằng đúng các hàm** `dbc_sig_extract_A/B/C/D`, `raw_to_float_e0/e1`, `float_scale_muladd`, `float_range_cmp`, `float_to_int/u32` → bảng signal + buffer ~2KB → SPI lên MP157.
- ⇒ **D1 (FDCAN) và D2 (RS485) dùng chung bộ giải DBC**, chỉ khác cách lấy khung (FDCAN message RAM vs USART + khớp header).

**🎯 Mode‑select tự động (`detect_module_mode` = `FUN_08013cdc`):**
- Đọc **2 chân GPIO strap** (`gpio_read_pin`=`FUN_08016dc4` trên port `0x48000000`) → set cờ mode tại RAM **`0x20017d18`**:
  - strap **(0,0) → mode 0 = D1 FDCAN**
  - strap **(0,1) → mode 1 = D2 RS485**
  - strap **(1,1) → mode 2** (loại thứ 3 — INF: con phụ "V102"/aux)
- `main_can485_dispatch` rẽ nhánh theo cờ này. ⇒ **"1 firmware chung tự nhận loại module" = đọc 2 chân cứng** (giải thích trọn vẹn tên `…D1(D2)…`).
- `rs485_dir_ctrl` (`FUN_08013c74`) + `gpio_write_pin` (`FUN_08016ddc`) = điều khiển hướng DE/RE của RS485.

**Tổng hàm đã đặt tên: ~35** trong `firmware-G4-annotated.c`.

---
*Kết luận: firmware G4 **tự nhận loại module qua 2 chân strap** (D1 FDCAN / D2 RS485 / mode2), rồi `main_can485_dispatch` poll khung → **bộ giải DBC chung** (bit‑extract+scale+range‑check) → buffer ~2KB → SPI lên MP157. Cả 2 đường truyền (FDCAN & RS485) đổ về cùng engine DBC. Phù hợp 100% kết luận E52 (quyết tại MP157; fix phía PC: bơm BMS CAN‑FD + map DBC + đóng relay). Logic E52 tuyệt đối cần binary BG của MP157.*
