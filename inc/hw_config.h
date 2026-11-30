#pragma once
/* ---------------------------------------------------------------------------
 * hw_config.h — cấu hình phần cứng module cầu (clean-room R&B)
 * Đây là nơi "chốt" chân GPIO / số kênh / chế độ strap — KHÔNG chứa IP hãng.
 * ------------------------------------------------------------------------- */

#include <stdint.h>

#define RB_NUM_CAN_CHANNELS   3     /* 3 x FDCAN (G431/G474) */
#define RB_NUM_RS485_CHANNELS 3     /* 3 x USART (RS485)      */

/* Chế độ module: chọn bằng 2 chân strap GPIO (đọc lúc boot).
 * 1 bản firmware chạy nhiều loại module -> giảm số SKU (nguyên lý học từ A9). */
typedef enum {
    RB_MODE_CANFD     = 0,   /* strap 00 -> module CAN-FD  */
    RB_MODE_RS485     = 1,   /* strap 01 -> module RS485   */
    RB_MODE_RESERVED  = 2    /* strap 1x -> dự phòng        */
} rb_mode_t;

/* Chân strap (TODO: thay bằng chân thật của anh, vd GPIOA PIN0/PIN1) */
#define RB_STRAP_PORT          ((void*)0)   /* TODO: &GPIOA */
#define RB_STRAP_PIN_MASK      0x0003u      /* 2 bit thấp   */

/* SPI slave -> controller */
#define RB_SPI_MAX_FRAME_BYTES 256

/* Watchdog (IWDG) */
#define RB_IWDG_TIMEOUT_MS     1000

/* Số kênh logic tối đa (để cấp buffer) */
#define RB_MAX_MESSAGES        64
#define RB_MAX_SIGNALS_PER_MSG 16

rb_mode_t rb_hw_read_strap_mode(void);   /* đọc 2 chân strap -> rb_mode_t */
void      rb_hw_init(void);              /* clock/GPIO/SPI/FDCAN/USART init (TODO HAL) */
