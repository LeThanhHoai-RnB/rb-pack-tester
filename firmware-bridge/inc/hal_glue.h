/*
 * hal_glue.h — Nối HAL (CubeMX sinh) vào bridge_main.c. CLEAN-ROOM (Red-Blue).
 * Dùng trong project STM32CubeIDE/CubeMX cho STM32G4.
 */
#ifndef RB_HAL_GLUE_H
#define RB_HAL_GLUE_H
#include <stdint.h>

/* Gọi 1 lần sau khi CubeMX init xong (MX_FDCANx_Init, MX_SPI1_Init...),
 * TRƯỚC vòng while(1). Cấu hình filter + start FDCAN/USART theo strap mode, arm SPI DMA. */
void hal_glue_start(void);

/* Gọi trong while(1): bridge_loop() đã lo stale+đóng gói; hàm này re-arm SPI DMA nếu cần. */
void hal_glue_service(void);

#endif /* RB_HAL_GLUE_H */
