#include "hw_config.h"
#include "can_bridge.h"
#include "safety.h"
#include "dbc_engine.h"
#include "dbc_table.h"        /* auto-generated từ example.dbc (gen-c) */

/* ---------------------------------------------------------------------------
 * main.c — điểm vào module cầu (clean-room R&B)
 * Luồng: init HW -> đọc strap mode -> nạp bảng DBC -> vòng lặp (feed IWDG + poll)
 * ------------------------------------------------------------------------- */

rb_mode_t rb_hw_read_strap_mode(void)
{
    /* TODO HAL: đọc 2 chân strap (RB_STRAP_PORT & RB_STRAP_PIN_MASK) -> rb_mode_t */
    return RB_MODE_CANFD;
}

void rb_hw_init(void)
{
    /* TODO HAL: SystemClock, GPIO, SPI slave, FDCAN1/2/3 (CAN-FD) hoặc USART
     * (RS485) theo strap mode, IWDG init. */
}

int main(void)
{
    rb_hw_init();

    rb_mode_t mode = rb_hw_read_strap_mode();
    (void)mode;   /* dùng để chọn init FDCAN vs RS485 trong rb_hw_init thật */

    rb_can_bridge_init();

    /* Nạp toàn bộ bảng DBC (sinh từ file .dbc bằng `dbc_tool.py gen-c`). */
    rb_can_bridge_register_table(s_dbc_table, s_dbc_table_size);

    for (;;) {
        rb_safety_feed_watchdog();
        rb_can_bridge_poll();

#ifdef RB_DEMO_TX
        /* Demo TX (encode): định kỳ gửi 1 khung setpoint áp/dòng.
         * Bật bằng -DRB_DEMO_TX. */
        {
            static volatile uint32_t tick = 0;
            if (++tick >= 10000u) {
                tick = 0;
                double setpoint[2] = { 52.0, 10.0 };
                rb_can_bridge_send_message(&s_msg_RB_PackVoltCurr, setpoint);
            }
        }
#endif
    }
}
