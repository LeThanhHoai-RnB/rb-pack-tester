/*
 * step_engine.c — State machine 1 kênh (CLEAN-ROOM, Red-Blue).
 * Thuần logic (OS-free) -> unit-test được trên PC.
 */
#include "step_engine.h"
#include <stddef.h>

void step_cfg_default(step_cfg_t *c) {
    c->bms_wait_ms  = 5000;
    c->precharge_ms = 2000;
    c->precharge_dv = 10.0f;
    c->ov_margin    = 5.0f;
}

static void enter(chan_ctx_t *c, ctl_state_t s, const ctl_hal_t *hal) {
    c->state = s;
    c->t_enter = ctl_now_ms();
    (void)hal;
}

static void fail(chan_ctx_t *c, int err, const ctl_hal_t *hal) {
    c->err = err;
    if (hal->safety && hal->safety->raise_alarm)
        hal->safety->raise_alarm(c->ch, err, step_err_name(err));
    /* fail-safe: mở contactor, tắt nguồn */
    if (hal->power && hal->power->output_enable) hal->power->output_enable(c->ch, false);
    if (hal->relay) {
        if (hal->relay->set_main)      hal->relay->set_main(c->ch, false);
        if (hal->relay->set_precharge) hal->relay->set_precharge(c->ch, false);
    }
    enter(c, CS_ERROR, hal);
}

void step_engine_start(chan_ctx_t *c, int ch, const test_profile_t *prof, const step_cfg_t *cfg) {
    c->ch = ch; c->prof = prof; c->cfg = *cfg;
    c->step_idx = 0; c->loop_remain = 0; c->err = ERR_NONE;
    c->state = CS_WAKE_BMS; c->t_enter = ctl_now_ms();
}

void step_engine_abort(chan_ctx_t *c, const ctl_hal_t *hal) {
    if (hal->power && hal->power->output_enable) hal->power->output_enable(c->ch, false);
    if (hal->relay) {
        if (hal->relay->set_main)      hal->relay->set_main(c->ch, false);
        if (hal->relay->set_precharge) hal->relay->set_precharge(c->ch, false);
        if (hal->relay->set_kl15)      hal->relay->set_kl15(c->ch, false);
        if (hal->relay->set_bms_power) hal->relay->set_bms_power(c->ch, false);
    }
    enter(c, CS_IDLE, hal);
}

static void apply_step_setpoint(chan_ctx_t *c, const test_step_t *s,
                                const bms_state_t *b, const ctl_hal_t *hal) {
    if (!hal->power || !hal->power->set_setpoint) return;
    switch (s->type) {
        case STEP_CC: {
            /* kẹp dòng theo giới hạn BMS (charge->CCL, discharge->DCL) */
            bool charge = (s->target >= 0.0f);
            float mag = bms_clamp_current(b, charge ? s->target : -s->target, charge);
            float tgt = charge ? mag : -mag;
            hal->power->set_setpoint(c->ch, 'I', tgt, s->v_cutoff, s->i_cutoff);
        } break;
        case STEP_CV: {
            float ilim = bms_clamp_current(b, s->i_cutoff, true); /* CV sạc: kẹp trần dòng theo CCL */
            hal->power->set_setpoint(c->ch, 'V', s->target, s->v_cutoff, ilim);
        } break;
        case STEP_CP: hal->power->set_setpoint(c->ch, 'P', s->target, s->v_cutoff, s->i_cutoff); break;
        default: break;
    }
}

void step_engine_tick(chan_ctx_t *c, const bms_state_t *b, const ctl_hal_t *hal) {
    uint32_t now = ctl_now_ms();

    /* An toàn ưu tiên tuyệt đối */
    if (hal->safety && hal->safety->epo_active && hal->safety->epo_active()) {
        if (c->state != CS_ERROR) fail(c, ERR_EPO, hal);
        return;
    }

    switch (c->state) {
    case CS_IDLE:
    case CS_DONE:
    case CS_ERROR:
        return;

    case CS_WAKE_BMS:
        /* đóng BMS+ rồi KL15 để đánh thức BMS — BƯỚC A9/rnbc hay THIẾU -> E52 */
        if (hal->relay) {
            if (hal->relay->set_bms_power) hal->relay->set_bms_power(c->ch, true);
            if (hal->relay->set_kl15)      hal->relay->set_kl15(c->ch, true);
        }
        enter(c, CS_WAIT_BMS, hal);
        return;

    case CS_WAIT_BMS:
        /* CHỜ BMS online + hợp lệ + HV ready; quá hạn -> mã lỗi RÕ */
        if (bms_ready_for_step(b)) { enter(c, CS_PRECHARGE, hal); return; }
        if ((uint32_t)(now - c->t_enter) > c->cfg.bms_wait_ms) {
            /* phân loại rõ: BMS chưa online -> BMS_TIMEOUT; online nhưng HV chưa sẵn -> HV_NOT_READY;
               online + HV ok nhưng dữ liệu chưa hợp lệ -> BMS_TIMEOUT (coi như BMS chưa sẵn sàng). */
            int e = !b->online ? ERR_BMS_TIMEOUT
                  : (b->hv_status != 1 ? ERR_HV_NOT_READY : ERR_BMS_TIMEOUT);
            fail(c, e, hal);
        }
        return;

    case CS_PRECHARGE: {
        if (hal->relay && hal->relay->set_precharge) hal->relay->set_precharge(c->ch, true);
        float vout = 0, iout = 0;
        bool ok = hal->power && hal->power->read_meas && hal->power->read_meas(c->ch, &vout, &iout);
        if (!ok) { fail(c, ERR_MEAS_FAIL, hal); return; }
        float dv = b->pack_v - vout; if (dv < 0) dv = -dv;
        if (dv <= c->cfg.precharge_dv) { enter(c, CS_CLOSE_MAIN, hal); return; }
        if ((uint32_t)(now - c->t_enter) > c->cfg.precharge_ms) fail(c, ERR_PRECHARGE_FAIL, hal);
        return;
    }

    case CS_CLOSE_MAIN:
        if (hal->relay && hal->relay->set_main) hal->relay->set_main(c->ch, true);
        if (hal->relay && hal->relay->main_feedback && !hal->relay->main_feedback(c->ch)) {
            if ((uint32_t)(now - c->t_enter) > 500) { fail(c, ERR_CONTACTOR_FB, hal); return; }
            return; /* chờ aux đóng */
        }
        if (hal->relay && hal->relay->set_precharge) hal->relay->set_precharge(c->ch, false);
        /* vào step hiện tại */
        {
            const test_step_t *s = &c->prof->steps[c->step_idx];
            apply_step_setpoint(c, s, b, hal);
            if (hal->power && hal->power->output_enable && s->type != STEP_REST)
                hal->power->output_enable(c->ch, true);
        }
        c->t_step = now; enter(c, CS_RUN, hal);
        return;

    case CS_RUN: {
        const test_step_t *s = &c->prof->steps[c->step_idx];
        float v = 0, i = 0;
        bool ok = hal->power && hal->power->read_meas && hal->power->read_meas(c->ch, &v, &i);
        if (!ok) { fail(c, ERR_MEAS_FAIL, hal); return; }
        /* bảo vệ */
        if (v > s->v_cutoff + c->cfg.ov_margin) { fail(c, ERR_OVERV, hal); return; }
        if (b->max_temp > 60.0f)                 { fail(c, ERR_OVERTEMP, hal); return; }
        if (!b->online)                          { fail(c, ERR_BMS_TIMEOUT, hal); return; }

        bool done = false;
        switch (s->type) {
            case STEP_CC: if (v >= s->v_cutoff) done = true; break;           /* sạc CC tới áp ngắt */
            case STEP_CV: { float ia = i < 0 ? -i : i; if (ia <= s->i_cutoff) done = true; } break;
            case STEP_CP: if (v >= s->v_cutoff) done = true; break;
            case STEP_REST: break;
            default: done = true; break;
        }
        if (s->duration_ms && (uint32_t)(now - c->t_step) >= s->duration_ms) done = true;
        if (done) { if (hal->power && hal->power->output_enable) hal->power->output_enable(c->ch, false);
                    enter(c, CS_STEP_DONE, hal); }
        return;
    }

    case CS_STEP_DONE: {
        const test_step_t *s = &c->prof->steps[c->step_idx];
        if (s->type == STEP_LOOP) {
            if (c->loop_remain == 0) c->loop_remain = s->loop_count;
            c->loop_remain--;
            if (c->loop_remain > 0) {
                c->step_idx = s->loop_to;      /* nhảy về đầu vòng */
            } else {
                c->step_idx++;                 /* hết vòng -> đi tiếp */
            }
        } else {
            c->step_idx++;
        }
        if (c->step_idx >= c->prof->nsteps || c->prof->steps[c->step_idx].type == STEP_END) {
            enter(c, CS_SAFE_STOP, hal); return;
        }
        /* vào step kế: contactor đã đóng, chỉ đổi setpoint */
        {
            const test_step_t *ns = &c->prof->steps[c->step_idx];
            apply_step_setpoint(c, ns, b, hal);
            if (hal->power && hal->power->output_enable &&
                ns->type != STEP_REST && ns->type != STEP_LOOP)
                hal->power->output_enable(c->ch, true);
        }
        c->t_step = now; enter(c, CS_RUN, hal);
        return;
    }

    case CS_SAFE_STOP:
        step_engine_abort(c, hal);
        enter(c, CS_DONE, hal);
        return;

    default: return;
    }
}

const char *step_state_name(ctl_state_t s) {
    switch (s) {
        case CS_IDLE: return "IDLE"; case CS_WAKE_BMS: return "WAKE_BMS";
        case CS_WAIT_BMS: return "WAIT_BMS"; case CS_PRECHARGE: return "PRECHARGE";
        case CS_CLOSE_MAIN: return "CLOSE_MAIN"; case CS_RUN: return "RUN";
        case CS_STEP_DONE: return "STEP_DONE"; case CS_SAFE_STOP: return "SAFE_STOP";
        case CS_DONE: return "DONE"; case CS_ERROR: return "ERROR"; default: return "?";
    }
}
const char *step_err_name(int err) {
    switch (err) {
        case ERR_NONE: return "none"; case ERR_BMS_TIMEOUT: return "BMS wait timeout";
        case ERR_HV_NOT_READY: return "HV not ready"; case ERR_PRECHARGE_FAIL: return "precharge fail";
        case ERR_CONTACTOR_FB: return "contactor feedback"; case ERR_EPO: return "EPO";
        case ERR_OVERV: return "over voltage"; case ERR_OVERI: return "over current";
        case ERR_OVERTEMP: return "over temp"; case ERR_MEAS_FAIL: return "meas fail";
        default: return "?";
    }
}
