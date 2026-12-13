/* afe_app.c - ghep cac khoi: ngat nhanh 32 kHz va tac vu cham 1 kHz. */
#include "afe_app.h"

void afe_app_init(afe_app_t *a)
{
    uint32_t i;
    afe_params_default(&a->par);
    afe_scale_default(&a->scale);
    a->m.ia = a->m.ib = a->m.ic = 0.0f; a->m.vga = a->m.vgb = a->m.vgc = 0.0f;
    a->m.v1 = a->m.v2 = 0.0f; a->m.idc = 0.0f; a->m.vout = 0.0f;
    afe_pll_init(&a->pll, &a->par);
    afe_ctrl_init(&a->ctrl, &a->par);
    a->fault_fast = 0u; a->fault_slow = 0u; a->clear_fast_req = 0u;
    a->pwm_req = 0u; a->pwm_on = 0u; a->ai_enable = 0u; a->grid_prot_on = 0u;
    a->hw_trip_en = 0u; a->hw_trip_now = 0u; a->fast_count = 0u;
    a->t_ms = 0u; a->addr = 0u; a->din = 0u;
    a->first_fault = 0u; a->fault_count = 0u; a->faults_logged = 0u; a->log_idx = 0u;
    for (i = 0; i < AFE_LOG_N; i++) { a->log[i].t_ms = 0u; a->log[i].code = 0u; a->log[i].state = 0u;
                                      a->log[i].vdc = 0.0f; a->log[i].ipk = 0.0f; a->log[i].vg = 0.0f; a->log[i].f = 0.0f; }
    a->fan_duty = 0.0f;
    a->nvm.valid = 0u; a->nvm.seq = 0u; a->nvm.n_applied = 0u; a->nvm.n_rejected = 0u; a->nvm.dirty = 0u;
    a->nvm.save_req = 0u; a->nvm.save_fail = 0u; a->nvm.unlock_ms = 0u; a->nvm.reinit_req = 0u;
    afe_prot_init(a);
    afe_seq_init(a);
    afe_can_init(a);
}

/* ---------------- ngat 32 kHz: goi ngay sau khi ADC chuyen doi xong ----------------
 * Ket qua duty duoc lop phan cung nap vao thanh ghi so sanh (co preload), co hieu luc tu lan cap nhat ke tiep
 * (tre 1/2 chu ky song mang, dung nhu mo hinh). */
void afe_app_fast(afe_app_t *a, const afe_fast_in_t *in, afe_fast_out_t *out)
{
    a->fast_count++;
    a->hw_trip_now = in->hw_trip ? 1u : 0u;

    if (a->nvm.reinit_req && !a->pwm_on && !a->pwm_req) {      /* dinh muc luoi vua doi qua kenh tham so: PLL bat dau lai */
        afe_pll_init(&a->pll, &a->par);
        a->nvm.reinit_req = 0u;
    }
    afe_meas_convert(&a->scale, in->adc, &a->m);
    afe_pll_step(&a->pll, &a->par, &a->m);

    if (a->clear_fast_req) {             /* lenh xoa loi tu trinh tu */
        a->fault_fast = 0u;
        a->prot.c_oc = a->prot.c_ov = a->prot.c_vgov = a->prot.c_jump = 0u;
        a->prot.i_pk_hold = 0.0f; a->prot.hw_guess = 0u;
        a->clear_fast_req = 0u;
    }
    afe_prot_fast(a);

    /* bat / tat xung */
    if (a->fault_fast | a->fault_slow) {
        a->pwm_on = 0u;
    } else if (a->pwm_req && !a->pwm_on) {
        afe_ctrl_start(&a->ctrl, &a->par, &a->m);
        a->pwm_on = 1u;
    } else if (!a->pwm_req) {
        a->pwm_on = 0u;
    }

    if (a->pwm_on) {
        afe_ctrl_step(&a->ctrl, &a->par, &a->pll, &a->m, afe_prot_iq_antiisland(a), out->duty);
        out->pwm_enable = 1u;
    } else {
        float vdc = a->m.v1 + a->m.v2;
        out->duty[0] = out->duty[1] = out->duty[2] = 0.0f;
        out->pwm_enable = 0u;
        /* van theo doi cong suat tai de trinh tu dung va CAN co so lieu */
        a->ctrl.pl_lp += (a->m.idc * vdc - a->ctrl.pl_lp) * (AFE_TC / 0.0005f);
        a->ctrl.pl_hall = a->ctrl.pl_lp;                 /* xung tat: khong co uoc luong, bao ve qua dong DC van theo Hall */
    }
}

static uint32_t lowest_bit(uint32_t x)
{
    uint32_t i;
    for (i = 0; i < 32u; i++) if (x & (1u << i)) return i;
    return 0u;
}

/* ---------------- tac vu cham 1 kHz (vong chinh, khong phai ngat) ---------------- */
void afe_app_slow(afe_app_t *a, const afe_slow_in_t *in, afe_slow_out_t *out)
{
    const afe_params_t *p = &a->par;
    uint32_t faults, fresh;
    float vdn, ilim_r, ilim_g;

    a->t_ms++;
    a->addr = in->addr & 0x0Fu;
    a->din = in->din;

    afe_prot_slow(a, in);

    /* gioi han dong tu gioi han cong suat (CAN), giam cong suat theo nhiet va che do chieu */
    vdn = afe_maxf(a->pll.vdn, 100.0f);
    ilim_r = afe_minf(p->i_max, p->p_lim_margin * a->can.p_lim_rect * a->prot.derate / (1.5f * vdn));
    ilim_g = afe_minf(p->i_max, p->p_lim_margin * a->can.p_lim_regen * a->prot.derate / (1.5f * vdn));
    if (a->can.mode == AFE_MODE_RECT_ONLY) ilim_g = 0.0f;
    if (a->can.mode == AFE_MODE_REGEN_ONLY) ilim_r = 0.0f;
    if (a->seq.state != AFE_ST_RUN) { ilim_r = p->i_max; ilim_g = p->i_max; }   /* luc nang bus khong ap gioi han cua tram */
    a->ctrl.id_lim_rect = ilim_r;
    a->ctrl.id_lim_regen = ilim_g;

    afe_seq_step(a, in);

    /* lenh P, Q (ban tin PQCmd). Q co tac dung o ca hai ung dung; P chi o ung dung P/Q.
     * Ngoai trang thai RUN, hoac mat PQCmd: lenh ve 0 (ngat tu ha theo doc pq_ramp). */
    if (a->can.pq_age_ms < 0xFFFFFFFFu) a->can.pq_age_ms++;
    {
        const int run = (a->seq.state == AFE_ST_RUN);
        const int fresh_pq = (a->can.pq_age_ms <= p->pq_timeout_ms);
        const int pq_app = (p->app_mode == AFE_APP_PQ);
        float ps = 0.0f, qs = 0.0f;
        if (run && fresh_pq) { ps = pq_app ? a->can.p_set : 0.0f; qs = a->can.q_set; }
        if (run && !fresh_pq && (pq_app || a->can.q_set != 0.0f)) a->prot.warn |= AFE_W_PQ_CMD_LOST;
        else a->prot.warn &= ~AFE_W_PQ_CMD_LOST;
        a->ctrl.p_cmd = ps; a->ctrl.q_cmd = qs;
        a->ctrl.pq_on = (pq_app && (run || a->seq.state == AFE_ST_STOPPING)) ? 1u : 0u;
        if (a->ctrl.pq_lim && a->ctrl.pq_on) a->prot.warn |= AFE_W_PQ_BUS_LIMIT; else a->prot.warn &= ~AFE_W_PQ_BUS_LIMIT;
    }
    afe_nvm_slow(a);

    /* nhat ky loi */
    faults = a->fault_slow | (a->clear_fast_req ? 0u : a->fault_fast);   /* dang cho ngat xoa loi thi chua tinh loi nhanh */
    fresh = faults & ~a->faults_logged;
    if (fresh) {
        if (a->first_fault == 0u) a->first_fault = lowest_bit(fresh);
        while (fresh) {
            uint32_t code = lowest_bit(fresh);
            afe_log_entry_t *e = &a->log[a->log_idx % AFE_LOG_N];
            e->t_ms = a->t_ms; e->code = (uint16_t)code; e->state = (uint16_t)a->seq.state_at_fault;
            e->vdc = a->m.v1 + a->m.v2; e->ipk = a->prot.i_pk_hold; e->vg = a->prot.vrms_avg; e->f = a->pll.f_hz;
            a->log_idx++; a->fault_count++;
            fresh &= ~(1u << code);
        }
        a->faults_logged = faults;
    }

    out->dout = a->seq.dout;
    out->fan_duty = a->fan_duty;
    /* chi cho nap lai watchdog khi ca hai tac vu con song; AFE_F_TASK_OVERRUN -> de watchdog reset chip */
    out->wdg_kick = (faults & AFE_FBIT(AFE_F_TASK_OVERRUN)) ? 0u : 1u;
}
