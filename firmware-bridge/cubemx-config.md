# CubeMX config — firmware module cầu (STM32G4) — CLEAN-ROOM (Red-Blue)

> Tạo project STM32CubeIDE/CubeMX cho MCU G4 có 3×FDCAN (vd **STM32G473/G474** hoặc Nucleo‑G474RE để prototype). Set như dưới, generate code, rồi **thả `src/*.c` + `inc/*.h` của firmware-bridge vào**, và gọi glue (mục cuối).

## 1. Clock
- Nguồn: HSE (nếu có) hoặc HSI16 + PLL → **SYSCLK 170 MHz**.
- **FDCAN kernel clock**: chọn nguồn **PLLQ** (vd 80 MHz) cho FDCAN — số đẹp để tính bit‑timing. (Project → Clock Config → FDCAN Clock Mux = PLLQ.)

## 2. FDCAN1, FDCAN2, FDCAN3 (bật cả 3)
- **Frame Format: FD mode with Bit Rate Switching (BRS).**
- **Nominal 500 kbit/s**, **Data 2 Mbit/s**. Dùng **bộ tính bit‑timing trong CubeMX** cho đúng FDCAN kernel clock của anh; mục tiêu **sample point ~80–87.5%**, SJW hợp lý.
  - *Ví dụ với FDCAN clock 80 MHz:* Nominal: Prescaler=10, Seg1=13, Seg2=2, SJW=2 (→500k, SP 87.5%). Data: Prescaler=4, Seg1=7, Seg2=2, SJW=2 (→2M, SP 80%). **Kiểm lại bằng calculator** cho clock thực tế.
- **ISO / non‑ISO: KHỚP PACK** của anh (Protocol → "Non ISO Operation" = Enable nếu pack dùng non‑ISO; A9/VinFast dùng non‑ISO).
- **Std/Ext filter**: tối thiểu 1 filter **accept vào RX FIFO0** (glue đặt accept‑all; muốn lọc đúng ID thì cấu hình filter theo bảng DBC).
- **NVIC**: bật **FDCANx_IT0 interrupt**. (glue bật `FDCAN_IT_RX_FIFO0_NEW_MESSAGE`.)
- Message RAM: đủ RX FIFO0 element 64 byte (CAN‑FD).

## 3. SPI1 = Slave (cầu lên controller)
- **Mode: Slave.** Data size 8‑bit, MSB first. CPOL/CPHA = **Mode 0** (khớp controller master).
- **DMA: SPI1_TX** (circular hoặc normal + re‑arm ở TxCplt — glue dùng normal + re‑arm).
- NVIC: bật SPI1 interrupt + DMA interrupt.
- (Tùy) NSS hardware nếu controller điều khiển CS.

## 4. USART1/2/3 (chỉ cần nếu làm module RS485 — chế độ D2)
- Async, baud theo pack; nếu RS485 cần chân **DE** (driver enable): dùng USART Hardware Flow Control RS485 hoặc 1 GPIO DE điều khiển tay.
- NVIC: bật RX interrupt (hoặc DMA RX).

## 5. GPIO
- **2 chân INPUT strap** → User Label **`STRAP0`**, **`STRAP1`** (glue đọc bằng tên này). Pull‑up/down theo mạch.
- (Tùy) chân DE cho RS485, LED trạng thái.

## 6. IWDG
- Bật IWDG, timeout ví dụ ~1 s (glue refresh mỗi vòng `bridge_loop`).

## 7. Nối code (trong `main.c` do CubeMX sinh)
```c
/* USER CODE BEGIN Includes */  #include "hal_glue.h"
/* sau các MX_*_Init(), trước while(1): */
/* USER CODE BEGIN 2 */         hal_glue_start();
/* trong while(1): */
/* USER CODE BEGIN 3 */         hal_glue_service();
```
Thêm `firmware-bridge/src/*.c` vào Source, `firmware-bridge/inc` vào Include Paths.
Glue tự: cấu hình filter + start 3 FDCAN theo strap, arm SPI DMA, re‑arm ở `HAL_SPI_TxCpltCallback`, và chuyển mọi khung RX vào `bridge_on_canfd_rx` → engine giải DBC.

## 8. Kiểm trên bench
1. Nạp firmware, cấp nguồn.
2. PC chạy `tools/bms_sim.py` phát CAN‑FD (0x100/0x101).
3. Controller (hoặc 1 SPI master tạm) đọc khung `spi_status_frame_t` → thấy giá trị signal đã giải (V/I/SOC...) + cờ received/valid; ngắt sim → cờ stale.

> Lưu ý ISO/non‑ISO + bit‑timing phải khớp pack thật — verify bằng CAN analyzer trước khi tin số.
