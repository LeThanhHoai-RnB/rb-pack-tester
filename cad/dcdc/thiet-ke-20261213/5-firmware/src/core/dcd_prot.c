/* dcd_prot.c - bao ve phan mem.
 * Lop 1 (ngoai firmware): bo so sanh cung + chot -> cat xung khong qua MCU (qua dong pha, qua ap ngo ra, qua ap bus, driver).
 * Lop 2 (ngat 32 kHz): qua dong pha / tong, qua ap bus / pack, ngan mach phia pack, bus khong con cao hon pack,
 *                      tong dong pha khong khop cam bien dong tong (nguon doi chieu thu hai).
 * Lop 3 (1 ms): cua so ap pack, thap ap bus, lech diem giua, nhiet, quat, tiep diem phu, CAN, cam bien ap, lech pha, qua tai.
 *
 * Hai cach phan ung (soat cheo W-4):
 *  - "flt"  : khoa xung NGAY. Dung cho moi truong hop ma tiep tuc phat xung la nguy hiem hoac vo nghia (danh sach: 02-bao-ve.md).
 *  - "soft" : loi khong khan cap. Dang phat xung thi ha dong ve 0 theo doc cong suat truoc (trinh tu lo, toi da soft_ramp_ms),
 *             xong moi khoa xung va bao loi -> khong dat buoc tai len bus. Khong phat xung thi bao loi ngay. */
#include "dcd_app.h"

void dcd_prot_clear_slow(dcd_app_t *a)
{
    dcd_prot_t *s = &a->prot;
    s->t_pov = s->t_puv = s->t_buv = s->t_np = s->t_sv = s->t_svm = s->t_sbus = s->t_phi = s->t_ovl = 0u;
    s->t_ot = s->t_ntc = s->t_fan = s->t_kp = s->t_kn = s->t_isr = s->t_rev = s->t_kb = s->t_os = s->t_nordy = s->t_sbt = s->t_trim = s->t_lim = s->t_ilock = s->t_share = 0u; s->kp_conf = 0u; s->t_drop = 0u;
    s->hw_cause = 0u; s->soft_pend = 0u;
}

void dcd_prot_init(dcd_app_t *a)
{
    dcd_prot_t *s = &a->prot;
    uint32_t i;
    s->c_oc = s->c_ooc = s->c_bov = s->c_pov = s->c_bm = s->c_sh = s->c_si = s->c_sib = s->c_off = s->c_ino = 0u;
    s->lockout = 0u; s->derate_t = 1.0f;
    s->vout_s = 0.0f; s->di_f = 0.0f; s->dab_f = 0.0f; s->i_win_max = 0.0f; s->i_pk_hold = 0.0f;
    dcd_prot_clear_slow(a);
    s->fast_count_prev = 0u;
    for (i = 0; i < DCD_NPH_MAX; i++) s->il_f[i] = 0.0f;
    s->ipack_f = 0.0f; s->ipack_f2 = 0.0f; s->fan_rpm = 0.0f; s->vbus_f = 0.0f;
    s->temp[0] = s->temp[1] = s->temp[2] = 25.0f; s->temp_max = 25.0f;
    s->derate = 1.0f; s->bus_k_chg = 1.0f; s->bus_k_dis = 1.0f;
    s->warn = 0u;
}

/* dem so mau lien tiep vi pham */
static int cnt(uint32_t *c, int cond, uint32_t n)
{
    if (cond) { if (*c < n) (*c)++; } else *c = 0u;
    return *c >= n;
}

void dcd_prot_fast(dcd_app_t *a)
{
    const dcd_params_t *p = &a->par;
    const dcd_meas_t *m = &a->m;
    dcd_prot_t *s = &a->prot;
    const int stk = (p->topo == DCD_TOPO_STK);
    const uint32_t n = stk ? 2u : p->n_ph;
    const float vb = m->v1 + m->v2;
    float imax = 0.0f, x, thr;
    uint32_t k, flt = 0u;

    for (k = 0; k < n; k++) { x = dcd_absf(m->il[k]); if (x > imax) imax = x; }
    x = dcd_absf(m->ipack);
    if (imax > s->i_pk_hold) s->i_pk_hold = imax;
    if (imax > s->i_win_max) s->i_win_max = imax;
    if (x > s->i_win_max) s->i_win_max = x;

    if (cnt(&s->c_oc, imax > p->oc_sw, p->oc_sw_n)) flt |= DCD_FBIT(DCD_F_SW_OC);
    if (cnt(&s->c_ooc, x > p->out_oc, p->out_oc_n)) flt |= DCD_FBIT(DCD_F_OUT_OC);
    if (cnt(&s->c_bov, vb > p->vbus_ov || m->v1 > p->vhalf_ov || m->v2 > p->vhalf_ov, p->ov_n)) flt |= DCD_FBIT(DCD_F_BUS_OV);

    /* qua ap pack: tran tuyet doi cua phan cung, hoac VMax cua tram + du (lop phan mem cua D-14) */
    thr = p->vout_ov_abs;
    if (a->ctrl.v_lim_max > 0.0f && a->ctrl.v_lim_max + p->pack_ov_margin < thr) thr = a->ctrl.v_lim_max + p->pack_ov_margin;
    if (cnt(&s->c_pov, m->vout > thr || m->vpack > thr, p->pack_ov_n)) flt |= DCD_FBIT(DCD_F_PACK_OV);

    /* D-03: da noi pack ma bus khong con cao hon ap ra: di-ot cua van noi nguon se dan tu pack len bus, khong dieu khien duoc */
    if (cnt(&s->c_bm, a->kp_closed && vb < m->vout + p->bus_margin, p->bus_margin_n)) flt |= DCD_FBIT(DCD_F_BUS_UV);

    /* F-27: pack tu ngat (BMS mo contactor) luc dang sac. Dong cuon cam don het vao tu ra: ap ra tang nhanh trong khi dong pack do duoc ve 0.
     * Khoa xung som hon nguong VMax + du. Chi co khi lap cam bien dong pack. */
    if (cnt(&s->c_open, a->pwm_on && a->kp_closed && p->ipack_fitted && m->i_out > p->open_i && m->ipack < 0.3f * m->i_out
                        && m->vout > s->vout_s + p->open_dv, p->open_n)) flt |= DCD_FBIT(DCD_F_PACK_OV);

    /* ngan mach phia pack: ap ra sup nhanh so voi gia tri loc cham */
    s->vout_s += (m->vout - s->vout_s) * (DCD_TC / p->short_tau);
    if (cnt(&s->c_sh, a->pwm_on && a->kp_closed && m->vout < s->vout_s - p->short_dv, p->short_n)) flt |= DCD_FBIT(DCD_F_PACK_SHORT);

    /* nguon doi chieu thu hai cho cam bien dong:
     *  STK: iLA va iLB mang cung mot dong DC (lech = dong nap tu ra + lenh chia ap, nho) -> lech lon la mot cam bien sai
     *  ca hai nhanh: dong tinh tu cam bien cuon cam phai bang cam bien dong pack (neu lap) */
    if (stk) {
        s->dab_f += ((m->il[0] - m->il[1] - 2.0f * a->ctrl.di_bal) - s->dab_f) * (DCD_TC / p->sens_i_tau);   /* tru phan lech CO Y cua vong chia ap */
        if (cnt(&s->c_sib, a->pwm_on && dcd_absf(s->dab_f) > p->sens_i_thr, p->sens_i_n)) flt |= DCD_FBIT(DCD_F_SENSOR_I);
    }
    if (p->ipack_fitted) {
        s->di_f += ((m->i_out - m->ipack) - s->di_f) * (DCD_TC / p->sens_i_tau);
        if (cnt(&s->c_si, a->pwm_on && dcd_absf(s->di_f) > p->sens_i_thr, p->sens_i_n)) flt |= DCD_FBIT(DCD_F_SENSOR_I);
    }

    /* F-03: da khoa xung i_off_n mau (2 ms) ma dong cuon cam / dong pack van lon -> van chap hoac driver khong tat.
     * Khoa xung khong con tac dung: trinh tu mo contactor NGAY (co tai) va cam chay lai. */
    if (a->pwm_on) s->c_off = 0u; else if (s->c_off < p->i_off_n) s->c_off++;
    if (cnt(&s->c_ino, a->hw_trip_en && s->c_off >= p->i_off_n && (imax > p->i_off_a || x > p->i_off_a), p->i_off_hold_n)) flt |= DCD_FBIT(DCD_F_I_NOT_OFF);

    if (a->hw_trip_en && a->hw_trip_now) flt |= DCD_FBIT(DCD_F_HW_TRIP);

    if (flt) a->fault_fast |= flt;
}

/* dem ms lien tiep */
static int tmr(uint32_t *t, int cond, uint32_t ms)
{
    if (cond) { if (*t < ms) (*t)++; } else *t = 0u;
    return *t >= ms;
}

void dcd_prot_slow(dcd_app_t *a, const dcd_slow_in_t *in)
{
    const dcd_params_t *p = &a->par;
    const dcd_meas_t *m = &a->m;
    dcd_prot_t *s = &a->prot;
    const uint32_t st = a->seq.state;
    const int linked = (st >= DCD_ST_CONNECTED && st <= DCD_ST_STOPPING);  /* da noi pack */
    const int lim_ok = a->can.lim_seen != 0u;
    const int stk = (p->topo == DCD_TOPO_STK);
    const uint32_t n = stk ? 2u : p->n_ph;
    const float vb = m->v1 + m->v2;
    uint32_t flt = 0u, soft = 0u, i;
    float iavg = 0.0f;

    /* loc */
    for (i = 0; i < n; i++) { s->il_f[i] += (m->il[i] - s->il_f[i]) * 0.05f; iavg += s->il_f[i]; }
    iavg /= (float)n;
    s->ipack_f += (m->ipack - s->ipack_f) * 0.05f;
    s->ipack_f2 += (m->ipack - s->ipack_f2) * 0.5f;
    s->fan_rpm = in->fan_rpm;
    s->vbus_f += (vb - s->vbus_f) * 0.5f;

    /* ---- pack ---- */
    if (tmr(&s->t_rev, m->vpack < -p->rev_v, 5u)) flt |= DCD_FBIT(DCD_F_REVERSE);
    if (tmr(&s->t_pov, linked && lim_ok && m->vpack > a->ctrl.v_lim_max + p->pack_ov_slow, p->pack_ov_ms)) soft |= DCD_FBIT(DCD_F_PACK_OV);     /* muc +pack_ov_margin cat ngay o ngat nhanh */
    if (tmr(&s->t_puv, linked && lim_ok && m->vpack < a->ctrl.v_lim_min - p->pack_uv_margin, p->pack_uv_ms))
        soft |= DCD_FBIT(DCD_F_PACK_UV);

    /* ---- bus ---- */
    if (tmr(&s->t_buv, a->pwm_on && st == DCD_ST_RUN && vb < p->vbus_uv_run, p->vbus_uv_ms)) soft |= DCD_FBIT(DCD_F_BUS_UV);   /* dong sac da bi bop ve 0 tu 800 V; D-03 cat ngay o ngat nhanh */
    /* lech hai nua bus: dang co dong (vong can bang co luc) -> nguong chat np_imbal; khong co dong -> np_imbal_idle (qua ap moi nua van cat rieng) */
    {
        const float thr = (a->pwm_on && !a->ctrl.vmatch && dcd_absf(a->ctrl.i_ref) > 5.0f * p->np_i_sat) ? p->np_imbal : p->np_imbal_idle;
        if (tmr(&s->t_np, st >= DCD_ST_STANDBY_BUS && st <= DCD_ST_STOPPING && dcd_absf(m->v1 - m->v2) > thr, p->np_imbal_ms)) flt |= DCD_FBIT(DCD_F_NP_IMBAL);
    }
    if (tmr(&s->t_os, stk && a->pwm_on && dcd_absf((m->vo1 - m->vo2) - a->ctrl.dv_tgt) > p->os_imbal, p->os_imbal_ms)) flt |= DCD_FBIT(DCD_F_NP_IMBAL);
    /* bop cong suat theo ap bus (tu bao ve bus, khong can CAN): bus tut -> giam sac; bus vot -> giam xa */
    s->bus_k_chg = dcd_clampf((s->vbus_f - p->bus_lo_end) / (p->bus_lo_start - p->bus_lo_end), 0.0f, 1.0f);
    s->bus_k_dis = dcd_clampf((p->bus_hi_end - s->vbus_f) / (p->bus_hi_end - p->bus_hi_start), 0.0f, 1.0f);
    /* Q2-1: pack sat 800 V khi bus thap khong du ap de sac. Gioi han dong sac theo du tru ap thay vi de do rong xung cham tran:
     * du tru = (d_max - thoi gian chet) x Vbus - Vra;  <= hr_min_v -> 0;  >= hr_min_v + hr_span_v -> 100 % */
    {
        float k = dcd_clampf(((p->d_max - p->dt_duty) * s->vbus_f - a->ctrl.vout_f - p->hr_min_v) / p->hr_span_v, 0.0f, 1.0f);
        if (linked && k < s->bus_k_chg) s->bus_k_chg = k;
    }
    if (a->pwm_on && (s->bus_k_chg < 1.0f || s->bus_k_dis < 1.0f)) s->warn |= DCD_W_BUS_DERATE; else s->warn &= ~DCD_W_BUS_DERATE;
    /* doi chieu ap bus voi so cua mo-dun AC->DC (chi canh bao: so tren CAN cham va khong dong bo) */
    if (tmr(&s->t_sbus, a->can.vbus_acdc > 100.0f && dcd_absf(s->vbus_f - a->can.vbus_acdc) > p->sens_bus_thr, p->sens_bus_ms))
        s->warn |= DCD_W_SENSOR_BUS;
    else if (s->t_sbus == 0u) s->warn &= ~DCD_W_SENSOR_BUS;
    /* KB dong thi tu vao va bus la mot diem dien: lech lon keo dai = cam bien ap bus cua kenh (hoac cua AC->DC) sai */
    if (tmr(&s->t_sbt, (a->seq.dout & DCD_DO_KB) && st >= DCD_ST_STANDBY_BUS && st <= DCD_ST_STOPPING && a->can.vbus_acdc > 100.0f
                       && dcd_absf(s->vbus_f - a->can.vbus_acdc) > p->sens_bus_trip, p->sens_bus_ms)) flt |= DCD_FBIT(DCD_F_SENSOR_V);

    /* ---- cam bien ap (nguon doi chieu thu hai) ----
     * (a) da dong contactor: ap ngo ra va ap pack la mot diem dien -> phai bang nhau
     * (b) dang phat xung o che do dong lien tuc: duty x Vbus phai xap xi ap ngo ra */
    if (tmr(&s->t_sv, (st == DCD_ST_CONNECTED || st == DCD_ST_RUN || st == DCD_ST_STOPPING)
                      && dcd_absf(m->vout - m->vpack) > p->sens_v_thr, p->sens_v_ms)) flt |= DCD_FBIT(DCD_F_SENSOR_V);
    if (tmr(&s->t_svm, a->pwm_on && st == DCD_ST_RUN && dcd_absf(s->ipack_f) > p->sens_vm_i_min && !a->ctrl.sat_d
                       && dcd_absf(a->ctrl.v_mod_f - a->ctrl.vout_f) > p->sens_vm_thr, p->sens_vm_ms)) flt |= DCD_FBIT(DCD_F_SENSOR_V);

    /* ---- hieu chinh theo cam bien dong pack cham tran keo dai: cam bien cuon cam va cam bien pack lech nhau > i_trim_max ---- */
    if (tmr(&s->t_trim, a->pwm_on && st == DCD_ST_RUN && !a->ctrl.sat_d && dcd_absf(a->ctrl.i_trim) >= 0.98f * p->i_trim_max, 500u))
        flt |= DCD_FBIT(DCD_F_SENSOR_I);

    /* ---- F-15: dong DO vuot gioi han pack cua tram (Lim) trong khi lenh da nam trong gioi han -> vong dong khong con giu duoc ---- */
    {
        const float lc = a->can.lim_ichg, ld = a->can.lim_idis;
        const float mc = p->lim_oc_a + 0.01f * p->lim_oc_pct * lc, md = p->lim_oc_a + 0.01f * p->lim_oc_pct * ld;
        int over = linked && lim_ok && ((s->ipack_f2 > lc + mc && a->ctrl.i_ref <= lc + 1.0f) || (s->ipack_f2 < -(ld + md) && a->ctrl.i_ref >= -(ld + 1.0f)));
        if (tmr(&s->t_lim, over, p->lim_oc_ms)) flt |= DCD_FBIT(DCD_F_OUT_OC);
    }
    /* ---- F-25: ghep song song - lech dong voi kenh ban (chi canh bao; moi kenh van tu kep o dinh muc) ---- */
    if (tmr(&s->t_share, p->par_peer != 0u && st == DCD_ST_RUN && a->can.peer_age_ms < 200u
                         && dcd_absf(s->ipack_f - a->can.peer_i) > p->share_a, p->share_ms)) s->warn |= DCD_W_SHARE_MISMATCH;
    else if (s->t_share == 0u) s->warn &= ~DCD_W_SHARE_MISMATCH;

    /* ---- lech dong giua cac pha, qua tai ---- */
    {
        int bad = 0;
        for (i = 0; i < n; i++) if (dcd_absf(s->il_f[i] - iavg) > p->ph_imbal_a) bad = 1;
        if (tmr(&s->t_phi, !stk && a->pwm_on && bad, p->ph_imbal_ms)) soft |= DCD_FBIT(DCD_F_PH_IMBAL);
    }
    if (tmr(&s->t_ovl, dcd_absf(s->ipack_f) > p->i_rated * 0.01f * p->overload_pct, p->overload_ms)) soft |= DCD_FBIT(DCD_F_OVERLOAD);

    /* ---- nhiet do, quat ---- */
    {
        int bad = 0;
        float tmax = -100.0f;
        for (i = 0; i < 3u; i++) {
            float t = dcd_ntc_degc(in->adc_ntc[i]);
            if (t < -50.0f || t > 200.0f) bad = 1;
            else {
                s->temp[i] += (t - s->temp[i]) * 0.01f;
                if (s->temp[i] > tmax) tmax = s->temp[i];
            }
        }
        if (tmax > -100.0f) s->temp_max = tmax;
        if (tmr(&s->t_ntc, bad, 1000u)) soft |= DCD_FBIT(DCD_F_NTC);
        if (tmr(&s->t_ot, s->temp_max > p->t_trip, p->t_trip_ms)) soft |= DCD_FBIT(DCD_F_OVERTEMP);
        if (s->temp_max > p->t_warn) {
            s->derate_t = dcd_clampf(1.0f - 0.5f * (s->temp_max - p->t_warn) / (p->t_trip - p->t_warn), 0.5f, 1.0f);
            s->warn |= DCD_W_TEMP_DERATE;
        } else if (s->temp_max < p->t_warn - 3.0f) {
            s->derate_t = 1.0f; s->warn &= ~DCD_W_TEMP_DERATE;
        }
        if (bad) a->fan_duty = 1.0f;
        else if (s->temp_max <= p->fan_t_min) a->fan_duty = a->pwm_on ? p->fan_duty_min : 0.0f;
        else a->fan_duty = dcd_clampf(p->fan_duty_min + (1.0f - p->fan_duty_min) * (s->temp_max - p->fan_t_min) / (p->fan_t_max - p->fan_t_min),
                                      p->fan_duty_min, 1.0f);
        if (tmr(&s->t_fan, p->fan_rpm_min > 0.0f && a->fan_duty >= p->fan_duty_min && a->fan_duty > 0.0f && in->fan_rpm < p->fan_rpm_min,
                p->fan_fail_ms))
            s->warn |= DCD_W_FAN_FAIL;                                   /* Q2-4: mat quat -> giam dong, KHONG khoa xung; qua nhiet van cat o t_trip */
        else if (s->t_fan == 0u) s->warn &= ~DCD_W_FAN_FAIL;
        s->derate = (s->warn & DCD_W_FAN_FAIL) ? dcd_minf(s->derate_t, p->fan_derate) : s->derate_t;   /* dong doi theo doc cong suat cua vong dieu khien */
    }

    /* ---- nguyen nhan chot cung (chi de chan doan) ---- */
    if (a->hw_trip_en && (a->hw_trip_now || (in->din & DCD_DI_LATCHED))) {
        if (in->din & DCD_DI_OC_FLT)  s->hw_cause |= DCD_W_HW_OC;
        if (in->din & DCD_DI_OV_FLT)  s->hw_cause |= DCD_W_HW_OV;
        if (in->din & DCD_DI_DRV_FLT) s->hw_cause |= DCD_W_HW_DRV;
    }

    /* ---- EPO, tiep diem phu ---- */
    if (!(in->din & DCD_DI_EPO_OK)) flt |= DCD_FBIT(DCD_F_EPO);
    {
        uint32_t d = a->seq.dout;
        int kp_mis = (((d & DCD_DO_KPOS) != 0u) != ((in->din & DCD_DI_KPOS_AUX) != 0u));
        int kn_mis = (((d & DCD_DO_KNEG) != 0u) != ((in->din & DCD_DI_KNEG_AUX) != 0u));
        int kb_mis = (((d & DCD_DO_KB) != 0u) != ((in->din & DCD_DI_KB_AUX) != 0u));
        /* lenh mo ma tiep diem phu van bao dong = dinh (F-10 / F-12): cam chay lai */
        if (tmr(&s->t_kp, kp_mis, p->aux_fb_ms)) { flt |= DCD_FBIT(DCD_F_KPOS_FB); if (!(d & DCD_DO_KPOS)) s->lockout |= DCD_FBIT(DCD_F_KPOS_FB); }
        if (tmr(&s->t_kn, kn_mis, p->aux_fb_ms)) { flt |= DCD_FBIT(DCD_F_KNEG_FB); if (!(d & DCD_DO_KNEG)) s->lockout |= DCD_FBIT(DCD_F_KNEG_FB); }
        if (tmr(&s->t_kb, kb_mis, p->aux_fb_ms)) { flt |= DCD_FBIT(DCD_F_KB_FB);   if (!(d & DCD_DO_KB))   s->lockout |= DCD_FBIT(DCD_F_KB_FB); }
        /* F-23: khoa lien dong dau noi mac noi tiep nguon cuon hut. Contactor pack DA dong co xac nhan ma tiep diem phu nha trong khi lenh van dong
         * = rut dau noi (hoac mat nguon cuon hut): khoa xung ngay, khong cho aux_fb_ms. Contactor luc do tu nha bang phan cung. */
        {
            const int both_cmd = (d & DCD_DO_KPOS) && (d & DCD_DO_KNEG);
            const int both_aux = (in->din & DCD_DI_KPOS_AUX) && (in->din & DCD_DI_KNEG_AUX);
            if (!both_cmd) s->kp_conf = 0u; else if (both_aux) s->kp_conf = 1u;
            if (tmr(&s->t_drop, both_cmd && s->kp_conf && !both_aux, p->kp_drop_ms)) flt |= DCD_FBIT(DCD_F_INTERLOCK);
        }
        a->kp_closed = (((d & DCD_DO_KPOS) || (in->din & DCD_DI_KPOS_AUX)) && ((d & DCD_DO_KNEG) || (in->din & DCD_DI_KNEG_AUX))) ? 1u : 0u;
    }

    /* ---- khoa lien dong dau noi pack (F-23): tiep diem bao truoc ho khi dang noi -> khoa xung ngay, mo KP ---- */
    if (tmr(&s->t_ilock, p->ilock_en && !(in->din & DCD_DI_ILOCK_OK) && st >= DCD_ST_PRECHG_PACK && st <= DCD_ST_STOPPING, 2u)) flt |= DCD_FBIT(DCD_F_INTERLOCK);

    /* ---- mat lenh CAN (01-giao-dien.md 2.4): loi khong khan cap - dang phat xung thi ha dong ve 0 theo doc truoc ---- */
    if (a->can.rx_age_ms > p->can_timeout_ms && st >= DCD_ST_PRECHG_PACK && st <= DCD_ST_STOPPING) soft |= DCD_FBIT(DCD_F_CAN_TIMEOUT);
    /* ---- dang noi pack ma khong con mo-dun AC->DC nao Ready: khoa xung ngay, mo KP (D-04) ---- */
    if (tmr(&s->t_nordy, p->acdc_need && a->can.n_ready == 0u && st >= DCD_ST_PRECHG_PACK && st <= DCD_ST_STOPPING, 2u)) flt |= DCD_FBIT(DCD_F_BUS_NOT_READY);

    /* ---- ngat dieu khien con chay? ---- */
    {
        uint32_t fc = a->fast_count;
        if (tmr(&s->t_isr, (fc - s->fast_count_prev) < 16u, 5u)) flt |= DCD_FBIT(DCD_F_TASK_OVERRUN);
        s->fast_count_prev = fc;
    }

    if (soft) {
        if (a->pwm_on && !a->ctrl.vmatch && (st == DCD_ST_RUN || st == DCD_ST_STOPPING)) s->soft_pend |= soft;
        else flt |= soft;
    }
    if (flt) a->fault_slow |= flt;
}
