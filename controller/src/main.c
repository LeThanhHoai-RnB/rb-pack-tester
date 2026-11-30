#include <stdint.h>
#include "log.h"
#include "state.h"
#include "safety.h"
#include "spi.h"
#include "protocol.h"
#include "server.h"

/* ---------------------------------------------------------------------------
 * Controller SBC Linux — bước D1.
 * Luồng: init SPI + safety + server -> vòng lặp:
 *   đọc BMS (SPI) -> cập nhật state -> xử lý lệnh TCP (host) -> gửi trạng thái.
 * ------------------------------------------------------------------------- */

#define RB_SERVER_PORT 5000

static uint8_t s_seq = 0;

static void handle_command(rb_ctl_ctx_t *ctx, const rb_proto_frame_t *cmd)
{
    switch (cmd->cmd) {
    case RB_CMD_START:
        ctx->start_cmd = 1;
        RB_LOG_INFO("cmd START");
        break;
    case RB_CMD_STOP:
        ctx->stop_cmd = 1;
        RB_LOG_INFO("cmd STOP");
        break;
    case RB_CMD_CLEAR:
        ctx->clear_cmd = 1;
        RB_LOG_INFO("cmd CLEAR");
        break;
    case RB_CMD_STATUS_REQ: {
        uint8_t payload[4] = {
            (uint8_t)ctx->state, ctx->epo_ok, ctx->bms_online, ctx->fault_code
        };
        uint8_t out[64];
        uint16_t out_len = 0;
        if (rb_proto_build(RB_CMD_STATUS_RSP, s_seq++, payload, 4, out, sizeof(out), &out_len) == 0) {
            rb_server_send(out, out_len);
        }
        break;
    }
    default:
        break;
    }
}

int main(void)
{
    rb_ctl_ctx_t ctx;
    rb_spi_frame_t frame;
    rb_proto_frame_t cmd;
    uint32_t tick = 0;

    RB_LOG_INFO("controller D1 starting");

    rb_ctl_state_init(&ctx);
    if (rb_spi_init("/dev/spidev0.0", 1000000) != 0) {
        RB_LOG_WARN("SPI not ready (TODO HAL) - chạy state machine ở chế độ không SPI");
    }
    if (rb_server_init(RB_SERVER_PORT) != 0) {
        RB_LOG_WARN("server init failed - chạy không có host");
    }

    for (;;) {
        /* 1) an toàn */
        ctx.epo_ok = rb_safety_epo_ok();

        /* 2) đọc BMS qua SPI (module cầu đã decode) */
        if (rb_spi_read_frame(&frame) == 1) {
            ctx.bms_online = 1;
        }

        /* 3) xử lý lệnh host (TCP) */
        while (rb_server_poll(&cmd) == 1) {
            handle_command(&ctx, &cmd);
        }

        /* 4) cập nhật state machine */
        rb_ctl_state_update(&ctx);
        if (ctx.fault_code != 0) {
            rb_safety_handle_alarm(ctx.fault_code);
        }

        /* 5) log định kỳ */
        if (++tick >= 1000u) {
            tick = 0;
            RB_LOG_INFO("state=%s epo=%u bms=%u fault=%u",
                        rb_ctl_state_name(ctx.state), ctx.epo_ok,
                        ctx.bms_online, ctx.fault_code);
        }

        /* TODO HAL: watchdog + usleep(10000) */
    }

    return 0;
}
