/* dcd_app.c - ghep cac khoi: ngat nhanh 32 kHz va tac vu cham 1 kHz. */
#include "dcd_app.h"

void dcd_app_init(dcd_app_t *a)
{
    uint32_t i;
    dcd_params_default(&a->par);
    dcd_scale_default(&a->scale);
    for (i = 0; i < DCD_NPH_MAX; i++) a->m.il[i] = 0.0f;
    a->m.v1 = a->m.v2 = 0.0f; a->m.vo1 = a->m.vo2 = 0.0f; a->m.vout = 0.0f; a->m.vpack = 0.0f; a->m.ipack = 0.0f;
    a->m.vbin = 0.0f; a->m.i_out = 0.0f;
    a->ah_chg = a->ah_dis = a->wh_chg = a->wh_dis = 0.0;
    dcd_ctrl_init(&a->ctrl, &a->par);
    a->fault_fast = 0u; a->fault_slow = 0u; a->clear_fast_req = 0u;
    a->pwm_req = 0u; a->pwm_on = 0u; a->hw_trip_en = 0u; a->hw_trip_now = 0u; a->kp_closed = 0u; a->fast_count = 0u;
    a->t_ms = 0u; a->addr = 0u; a->din = 0u;
    a->first_fault = 0u; a->fault_count = 0u; a->faults_logged = 0u; a->log_idx = 0u;
    for (i = 0; i < DCD_LOG_N; i++) { a->log[i].t_ms = 0u; a->log[i].code = 0u; a->log[i].state = 0u;
                                      a->log[i].vpack = 0.0f; a->log[i].vbus = 0.0f; a->log[i].ipk = 0.0f; a->log[i].iref = 0.0f; }
    a->fan_duty = 0.0f;
    dcd_prot_init(a);
    dcd_seq_init(a);
    dcd_can_init(a);
}

/* ---------------- ngat 32 kHz: goi ngay sau khi ADC chuyen doi xong ----------------
 * Duty tinh o lan ngat nay co hieu luc tu chu ky PWM ke tiep (thanh ghi so sanh co preload). */
void dcd_app_fast(dcd_app_t *a, const dcd_fast_in_t *in, dcd_fast_out_t *out)
{
    uint32_t k;
    a->fast_count++;
    a->hw_trip_now = in->hw_trip ? 1u : 0u;
    a->scale.n_ph = (a->par.topo == DCD_TOPO_STK) ? 2u : a->par.n_ph;
    a->scale.topo = a->par.topo; a->scale.ipack_fitted = a->par.ipack_fitted; a->scale.vbin_fitted = a->par.vbin_fitted;

    dcd_meas_convert(&a->scale, in->adc, &a->m);

    if (a->clear_fast_req) {             /* lenh xoa loi tu trinh tu */
        a->fault_fast = 0u;
        a->prot.c_oc = a->prot.c_ooc = a->prot.c_bov = a->prot.c_pov = a->prot.c_bm = a->prot.c_sh = a->prot.c_si = a->prot.c_sib = a->prot.c_ino = 0u;
        a->prot.i_pk_hold = 0.0f; a->prot.di_f = 0.0f; a->prot.dab_f = 0.0f;
        a->clear_fast_req = 0u;
    }
    dcd_prot_fast(a);

    /* bat / tat xung */
    if (a->fault_fast | a->fault_slow) {
        a->pwm_on = 0u;
    } else if (a->pwm_req && !a->pwm_on) {
        dcd_ctrl_start(&a->ctrl, &a->par, &a->m);
        a->pwm_on = 1u;
    } else if (!a->pwm_req) {
        a->pwm_on = 0u;
    }

    if (a->pwm_on) {
        dcd_ctrl_step(&a->ctrl, &a->par, &a->m, out->duty);
        out->pwm_enable = 1u;
    } else {
        dcd_ctrl_idle(&a->ctrl, &a->par, &a->m);
        for (k = 0; k < DCD_NPH_MAX; k++) out->duty[k] = 0.0f;
        out->pwm_enable = 0u;
    }
}

static uint32_t lowest_bit(uint32_t x)
{
    uint32_t i;
    for (i = 0; i < 32u; i++) if (x & (1u << i)) return i;
    return 0u;
}

/* ---------------- tac vu cham 1 kHz (vong chinh, khong phai ngat) ---------------- */
void dcd_app_slow(dcd_app_t *a, const dcd_slow_in_t *in, dcd_slow_out_t *out)
{
    const dcd_params_t *p = &a->par;
    dcd_can_t *c = &a->can;
    uint32_t faults, fresh;
    int lim_ok;

    a->t_ms++;
    a->addr = in->addr & 0x0Fu;
    a->din = in->din;

    dcd_can_slow(a);
    dcd_prot_slow(a, in);

    /* ---- lenh va gioi han dua xuong ngat ----
     * Gioi han pack (cua so ap, dong sac / xa toi da) KHONG nam trong firmware: tram gui qua ban tin Lim.
     * Chua tung co Lim -> dong = 0. Da co roi mat (> lim_timeout_ms): GIU nguong cuoi + canh bao (01-giao-dien.md 2.4). */
    lim_ok = c->lim_seen;
    if (!c->lim_seen || c->lim_age_ms > p->lim_timeout_ms) a->prot.warn |= DCD_W_NO_LIMITS; else a->prot.warn &= ~DCD_W_NO_LIMITS;
    if (lim_ok) {
        a->ctrl.v_lim_max = dcd_minf(c->lim_vmax, p->v_pack_abs_max);
        a->ctrl.v_lim_min = dcd_maxf(c->lim_vmin, p->v_pack_abs_min);
        a->ctrl.i_lim_chg = dcd_minf(c->lim_ichg, p->i_rated) * a->prot.derate * a->prot.bus_k_chg;
        a->ctrl.i_lim_dis = dcd_minf(c->lim_idis, p->i_rated) * a->prot.derate * a->prot.bus_k_dis;
    } else {
        a->ctrl.i_lim_chg = 0.0f; a->ctrl.i_lim_dis = 0.0f;
    }
    {
        /* diem dat ngoai dinh muc / ngoai Lim: kep + canh bao CMD_RANGE */
        float is = dcd_clampf(c->i_set, -p->i_rated, p->i_rated);
        float ps = dcd_clampf(c->p_set, -p->p_rated, p->p_rated);
        int rng = (is != c->i_set) || (ps != c->p_set) || (lim_ok && (c->i_set > c->lim_ichg || c->i_set < -c->lim_idis))
                  || (lim_ok && c->v_set > 0.0f && (c->v_set > c->lim_vmax || c->v_set < c->lim_vmin));
        if (rng && c->mode != DCD_MODE_IDLE) a->prot.warn |= DCD_W_CMD_RANGE; else a->prot.warn &= ~DCD_W_CMD_RANGE;
        a->ctrl.cp_mode = (c->mode == DCD_MODE_CP) ? 1u : 0u;
        a->ctrl.i_set = is;
        a->ctrl.v_set = c->v_set;
        if (c->mode == DCD_MODE_CP) a->ctrl.p_set = ps * a->prot.derate;
        else a->ctrl.p_set = ((ps != 0.0f) ? dcd_absf(ps) : p->p_rated) * a->prot.derate;
    }

    /* doc cong suat (C-08, D-07, D-08): nho nhat trong cac mo-dun AC->DC Ready; mat Diag / co FfLost / khong nghe duoc ai
     * -> doc thap. Q2-5 (da chot 13/12/2026): nhan (so mo-dun Ready) / acdc_n_nom. */
    {
        float sl = p->p_slew_nom;
        uint32_t n;
        int low = 0;
        for (n = 1u; n < DCD_ACDC_N; n++) {
            const dcd_acdc_t *m = &c->acdc[n];
            if (m->ready && m->age_st <= p->acdc_timeout_ms && m->age_dg <= p->acdc_diag_ms && m->slew_w < sl) sl = m->slew_w;
        }
        if (c->ff_lost_any) { a->prot.warn |= DCD_W_FF_LOST_SEEN; low = 1; } else a->prot.warn &= ~DCD_W_FF_LOST_SEEN;
        if (c->diag_lost_any) { a->prot.warn |= DCD_W_ACDC_LOST; low = 1; } else a->prot.warn &= ~DCD_W_ACDC_LOST;
        if (p->acdc_need && c->n_ready == 0u) low = 1;
        if (low && sl > p->p_slew_ff_lost) sl = p->p_slew_ff_lost;
        if (p->acdc_n_nom > 0u && c->n_ready > 0u && c->n_ready < p->acdc_n_nom) sl *= (float)c->n_ready / (float)p->acdc_n_nom;
        if (sl < 1.0e4f) sl = 1.0e4f;
        a->ctrl.slew_w = sl;
    }

    /* tich luy Ah / Wh (chi khi da noi pack) */
    if (c->eclr_req) { a->ah_chg = a->ah_dis = a->wh_chg = a->wh_dis = 0.0; c->eclr_req = 0u; }
    if (a->kp_closed) {
        const double dt_h = 0.001 / 3600.0;
        double i = (double)a->prot.ipack_f, w = (double)a->ctrl.p_out;
        if (i > 0.0) a->ah_chg += i * dt_h; else a->ah_dis -= i * dt_h;
        if (w > 0.0) a->wh_chg += w * dt_h; else a->wh_dis -= w * dt_h;
    }

    dcd_seq_step(a, in);

    /* nhat ky loi */
    faults = a->fault_slow | (a->clear_fast_req ? 0u : a->fault_fast);
    fresh = faults & ~a->faults_logged;
    if (fresh) {
        if (a->first_fault == 0u) a->first_fault = lowest_bit(fresh);
        while (fresh) {
            uint32_t code = lowest_bit(fresh);
            dcd_log_entry_t *e = &a->log[a->log_idx % DCD_LOG_N];
            e->t_ms = a->t_ms; e->code = (uint16_t)code; e->state = (uint16_t)a->seq.state_at_fault;
            e->vpack = a->m.vpack; e->vbus = a->m.v1 + a->m.v2; e->ipk = a->prot.i_pk_hold; e->iref = a->ctrl.i_ref;
            a->log_idx++; a->fault_count++;
            fresh &= ~(1u << code);
        }
    }
    a->faults_logged = faults;

    out->dout = a->seq.dout;
    out->fan_duty = a->fan_duty;
    {   /* nguong bo so sanh ap ra (F-27): theo VMax cua tram khi da co Lim, khong thi tran cmp_max */
        float t = a->par.cmp_max;
        if (a->ctrl.v_lim_max > 0.0f) t = dcd_minf(t, 0.5f * (a->ctrl.v_lim_max + a->par.pack_ov_margin) + a->par.cmp_margin);
        out->vo_trip = a->par.cmp_en ? t : 0.0f;
    }
    out->wdg_kick = (faults & DCD_FBIT(DCD_F_TASK_OVERRUN)) ? 0u : 1u;
}
