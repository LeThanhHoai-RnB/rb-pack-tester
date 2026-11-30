#pragma once
/* ---------------------------------------------------------------------------
 * can_bridge.h — luồng module cầu: RX (FDCAN/USART) -> giải DBC -> SPI -> controller
 *                và TX ngược: controller -> SPI -> mã hoá DBC -> FDCAN/USART.
 * ------------------------------------------------------------------------- */

#include <stdint.h>
#include "hw_config.h"
#include "dbc_engine.h"

/* Khung CAN chung (dùng cho cả RX và TX). */
typedef struct {
    uint32_t can_id;
    uint8_t  dlc;
    uint8_t  data[64];
} rb_can_frame_t;

/* Khởi tạo: gắn bảng DBC, init FDCAN/USART/SPI. */
void rb_can_bridge_init(void);

/* Vòng lặp chính: xử lý RX chờ + đẩy RX lên controller + xả TX (TODO HAL). */
void rb_can_bridge_poll(void);

/* --- RX --- */
/* Gọi từ ISR khi nhận frame (FDCAN hoặc RS485). */
void rb_can_bridge_on_frame(uint32_t id, const uint8_t *data, uint8_t len);

/* --- TX (encode) --- */
/* Mã hoá values[] (theo thứ tự signal) -> khung -> gửi. */
void rb_can_bridge_send_message(const rb_dbc_message_t *msg, const double *values);

/* Gửi khung thô (bytes có sẵn). */
void rb_can_bridge_send_frame(uint32_t id, const uint8_t *data, uint8_t len);

/* --- Đăng ký bảng DBC --- */
void rb_can_bridge_register_message(const rb_dbc_message_t *msg);
void rb_can_bridge_register_table(const rb_dbc_message_t *const *table, int count);
