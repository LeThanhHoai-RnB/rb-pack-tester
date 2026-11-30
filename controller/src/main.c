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
static rb_setpoint_t s_setpoint = { 520, 100 };   /* 52.0 V, 10.0 A */
static uint16_t s_bms_voltage = 520;              /* 52.0 V (mock D1) */
static int16_t  s_bms_current = 100;              /* 10.0 A (mock D1) */
static uint8_t  s_soc = 80;

/* Mock BMS cho D1 (chưa có pack thật): ramp nhẹ để GUI có đồ thị.
 * TODO: thay bằng dữ liệu SPI thật (module cầu decode). */
static void mock_bms_update(uint32_t tick)
{
    s_bms_voltage = (uint16_t)(520 + (tick / 50) % 100);      /* 52.0 -> 61.9 V */
    s_bms_current = (int16_t)((tick / 20) % 400) - 200;       /* -20.0 .. +19.9 A */
    s_soc = (uint8_t)(80 + (tick / 1000) % 10);
}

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
    case RB_CMD_SETPOINT:
        if (rb_setpoint_unpack(cmd->payload, cmd->len, &s_setpoint) == 0) {
            RB_LOG_INFO("setpoint %.1f V / %.1f A",
                        s_setpoint.voltage / 10.0, s_setpoint.current / 10.0);
            /* TODO: gửi setpoint xuống module nguồn (RS485/CAN). */
        }
        break;
    case RB_CMD_STATUS_REQ: {
        rb_status_t st;
        uint8_t payload[16];
        uint8_t out[80];
        uint16_t out_len = 0;
        int plen;

        st.state        = (uint8_t)ctx->state;
        st.epo_ok       = ctx->epo_ok;
        st.bms_online   = ctx->bms_online;
        st.fault        = ctx->fault_code;
        st.pack_voltage = s_bms_voltage;
        st.pack_current = s_bms_current;
        st.soc          = s_soc;

        plen = rb_status_pack(&st, payload, sizeof(payload));
        if (plen > 0 &&
            rb_proto_build(RB_CMD_STATUS_RSP, s_seq++, payload, (uint16_t)plen,
                           out, sizeof(out), &out_len) == 0) {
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
            /* TODO: lấy voltage/current/soc từ frame đã decode */
        }

        /* 2b) mock BMS (D1) */
        mock_bms_update(tick);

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
            RB_LOG_INFO("state=%s epo=%u bms=%u fault=%u V=%.1f A=%.1f",
                        rb_ctl_state_name(ctx.state), ctx.epo_ok, ctx.bms_online,
                        ctx.fault_code, s_bms_voltage / 10.0, s_bms_current / 10.0);
        }

        /* TODO HAL: watchdog + usleep(10000) */
    }

    return 0;
}
