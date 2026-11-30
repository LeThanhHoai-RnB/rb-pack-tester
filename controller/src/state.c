#include "state.h"

const char *rb_ctl_state_name(rb_ctl_state_t s)
{
    switch (s) {
    case RB_CTL_STATE_BOOT:    return "BOOT";
    case RB_CTL_STATE_IDLE:    return "IDLE";
    case RB_CTL_STATE_READY:   return "READY";
    case RB_CTL_STATE_RUNNING: return "RUNNING";
    case RB_CTL_STATE_FAULT:   return "FAULT";
    default:                   return "?";
    }
}

void rb_ctl_state_init(rb_ctl_ctx_t *ctx)
{
    ctx->state = RB_CTL_STATE_BOOT;
    ctx->tick_ms = 0;
    ctx->epo_ok = 1;
    ctx->bms_online = 0;
    ctx->start_cmd = 0;
    ctx->stop_cmd = 0;
    ctx->clear_cmd = 0;
    ctx->fault_code = 0;
}

void rb_ctl_state_update(rb_ctl_ctx_t *ctx)
{
    switch (ctx->state) {
    case RB_CTL_STATE_BOOT:
        ctx->state = RB_CTL_STATE_IDLE;
        break;

    case RB_CTL_STATE_IDLE:
        if (ctx->epo_ok && ctx->fault_code == 0) {
            ctx->state = RB_CTL_STATE_READY;
        }
        break;

    case RB_CTL_STATE_READY:
        if (!ctx->epo_ok) {
            ctx->fault_code = 1;          /* 1 = EPO */
            ctx->state = RB_CTL_STATE_FAULT;
            break;
        }
        if (ctx->bms_online && ctx->start_cmd) {
            ctx->start_cmd = 0;
            ctx->state = RB_CTL_STATE_RUNNING;
        }
        break;

    case RB_CTL_STATE_RUNNING:
        if (!ctx->epo_ok) {
            ctx->fault_code = 1;
            ctx->state = RB_CTL_STATE_FAULT;
            break;
        }
        if (ctx->stop_cmd || !ctx->bms_online) {
            ctx->stop_cmd = 0;
            ctx->state = RB_CTL_STATE_READY;
        }
        break;

    case RB_CTL_STATE_FAULT:
        if (ctx->epo_ok && ctx->clear_cmd) {
            ctx->clear_cmd = 0;
            ctx->fault_code = 0;
            ctx->state = RB_CTL_STATE_IDLE;
        }
        break;
    }
}
