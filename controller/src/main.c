#include <stdint.h>
#include "log.h"
#include "state.h"
#include "safety.h"
#include "spi.h"

/* ---------------------------------------------------------------------------
 * Controller SBC Linux — bước D1.
 * Luồng: init SPI + safety -> vòng lặp: đọc BMS (SPI) -> cập nhật state -> log.
 * (Đây là khung logic; điền HAL Linux ở các TODO trong spi.c/safety.c.)
 * ------------------------------------------------------------------------- */

int main(void)
{
    rb_ctl_ctx_t ctx;
    rb_spi_frame_t frame;
    uint32_t tick = 0;

    RB_LOG_INFO("controller D1 starting");

    rb_ctl_state_init(&ctx);
    if (rb_spi_init("/dev/spidev0.0", 1000000) != 0) {
        RB_LOG_WARN("SPI not ready (TODO HAL) - chạy state machine ở chế độ không SPI");
    }

    for (;;) {
        /* 1) an toàn */
        ctx.epo_ok = rb_safety_epo_ok();

        /* 2) đọc BMS qua SPI (module cầu đã decode) */
        if (rb_spi_read_frame(&frame) == 1) {
            /* frame là BMS đã giải -> bms_online = 1 */
            ctx.bms_online = 1;
        }

        /* 3) cập nhật state machine */
        rb_ctl_state_update(&ctx);
        if (ctx.fault_code != 0) {
            rb_safety_handle_alarm(ctx.fault_code);
        }

        /* 4) log định kỳ (mỗi 1000 tick) */
        if (++tick >= 1000u) {
            tick = 0;
            RB_LOG_INFO("state=%s epo=%u bms=%u fault=%u",
                        rb_ctl_state_name(ctx.state), ctx.epo_ok,
                        ctx.bms_online, ctx.fault_code);
        }

        /* 5) nạp watchdog + ngủ ngắn (TODO HAL: watchdog timer) */
        /* usleep(10000); */
    }

    return 0;
}
