/* afe_prot.c - bao ve PHAN MEM (bo sung, khong thay bao ve cung: bo so sanh +-190 A, 488.3 V/nua bus, DESAT, vong EPO).
 * Phan nhanh chay trong ngat 32 kHz, phan cham chay moi 1 ms.
 *
 * Chong tach dao (khi tra luoi) - phuong phap chon:
 *   Thu dong : qua/thap ap, qua/thap tan, toc do doi tan (ROCOF), nhay goc pha.
 *   Chu dong : hoi tiep duong dong phan khang theo lech tan, iq = ai_k * (f - f_dinh_muc), kep +-ai_i_max.
 *              Khi con luoi, dong nay rat nho va khong doi duoc tan so luoi. Khi thanh dao voi tai RLC can bang,
 *              lech tan nho sinh cong suat phan khang day tan lech tiep cho toi khi vuot nguong qua/thap tan.
 *   Gioi han : xem TOM-TAT-FIRMWARE.md (vung khong phat hien voi tai Q cao, nhieu mo-dun song song, chua thu theo IEC 62116). */
#include <math.h>
#include "afe_app.h"

void afe_prot_init(afe_app_t *a)
{
    afe_prot_t *s = &a->prot;
    uint32_t i;
    s->c_oc = s->c_ov = s->c_vgov = s->c_jump = 0u;
    s->fast_since_slow = 0u; s->i_abs_max = 0.0f; s->i_pk_hold = 0.0f;
    s->t_gov = s->t_guv = s->t_govf = s->t_guvf = s->t_gof = s->t_guf = 0u;
    s->t_unb = s->t_ploss = s->t_seq = s->t_unlock = 0u;
    s->t_rocof = s->t_buv = s->t_np = s->t_ovl = s->t_idc = s->t_ot = s->t_ntc = s->t_fan = 0u;
    s->t_k1 = s->t_kdc = s->t_isr = 0u; s->t_grid_ok = 0u; s->fast_count_prev = 0u;
    for (i = 0; i < AFE_FHIST_N; i++) s->f_hist[i] = a->par.f_nom;
    s->f_idx = 0u;
    for (i = 0; i < 4u; i++) s->pl_hist[i] = 0.0f;
    s->t_slew_warn = 0u; s->pdc_f = 0.0f; s->pac_f = 0.0f; s->t_ff = 0u; s->ff_lost = 0u;
    s->grid_viol = 0u; s->grid_ok = 0u; s->pll_lock = 0u;
    s->vrms_avg = s->vrms_max = s->vrms_min = s->irms_max = 0.0f;
    s->unbal_pct = 0.0f; s->rocof = 0.0f;
    s->temp[0] = s->temp[1] = s->temp[2] = 25.0f; s->temp_max = 25.0f;
    s->derate = 1.0f; s->warn = 0u; s->hw_guess = 0u; s->hw_cause = 0u; s->i_win_max = 0.0f;
}

/* dem so mau lien tiep; tra 1 khi du n */
static uint32_t cnt_n(uint32_t *c, int cond, uint32_t n)
{
    if (cond) { if (*c < n) (*c)++; } else { *c = 0u; }
    return (*c >= n) ? 1u : 0u;
}

float afe_prot_iq_antiisland(const afe_app_t *a)
{
    if (!a->ai_enable || a->par.ai_k == 0.0f) return 0.0f;   /* am = dao dau, chi de thu */
    return afe_clampf(a->par.ai_k * (a->pll.f_hz - a->par.f_nom), -a->par.ai_i_max, a->par.ai_i_max);
}

/* ---------------- phan nhanh: goi trong ngat sau khi da doi don vi va chay PLL ---------------- */
void afe_prot_fast(afe_app_t *a)
{
    const afe_params_t *p = &a->par;
    const afe_meas_t *m = &a->m;
    afe_prot_t *s = &a->prot;
    const float vm = afe_vm_nom(p);
    float ia = afe_absf(m->ia), ib = afe_absf(m->ib), ic = afe_absf(m->ic);
    float imax = afe_maxf(ia, afe_maxf(ib, ic));
    float prev_imax = s->i_abs_max;
    uint32_t f = 0u;

    s->i_abs_max = imax;
    if (imax > s->i_win_max) s->i_win_max = imax;
    if (imax > s->i_pk_hold) s->i_pk_hold = imax;

    /* chot cung: luon uu tien; kem suy doan nguyen nhan tu so do. Cac duong OC_FLT#/OV_FLT#/DRV_FLT# da ve MCU (PD2..PD7)
     * va duoc doc o tac vu 1 ms (hw_cause); suy doan nay la du phong khi xung bao loi ngan hon 1 ms. */
    if (a->hw_trip_en && a->hw_trip_now) {
        f |= AFE_FBIT(AFE_F_HW_TRIP);
        if (!(a->fault_fast & AFE_FBIT(AFE_F_HW_TRIP))) {
            if (afe_maxf(imax, prev_imax) > 160.0f) s->hw_guess |= AFE_W_HW_TRIP_GUESS_OC;
            if (m->v1 > 465.0f || m->v2 > 465.0f)    /* 95 % nguong cung 488.3 V/nua */ s->hw_guess |= AFE_W_HW_TRIP_GUESS_OV;
        }
    }
    /* qua dong tuc thoi phan mem */
    if (cnt_n(&s->c_oc, imax > p->oc_sw, p->oc_sw_n)) f |= AFE_FBIT(AFE_F_SW_OC);
    /* qua ap bus / nua bus */
    if (cnt_n(&s->c_ov, (m->v1 > p->vhalf_ov) || (m->v2 > p->vhalf_ov) || (m->v1 + m->v2 > p->vbus_ov), p->ov_n))
        f |= AFE_FBIT(AFE_F_BUS_OV);
    /* qua ap luoi tuc thoi + nhay goc pha: chi xet khi may dang noi luoi */
    if (a->grid_prot_on) {
        float v2 = a->pll.vd * a->pll.vd + a->pll.vq * a->pll.vq;
        float lim = p->vg_ov_fast * vm;
        if (cnt_n(&s->c_vgov, v2 > lim * lim, p->vg_ov_fast_n)) f |= AFE_FBIT(AFE_F_GRID_OV_FAST);
    } else {
        s->c_vgov = 0u;
    }
    if (a->pwm_on && a->ai_enable) {
        float lim = p->island_jump_deg * (AFE_TWO_PI / 360.0f);
        if (cnt_n(&s->c_jump, afe_absf(a->pll.jump_rad) > lim, p->island_jump_n)) f |= AFE_FBIT(AFE_F_ISLAND);
    } else {
        s->c_jump = 0u;
    }
    /* tac vu cham bi treo */
    if (++s->fast_since_slow > p->slow_stall_n) f |= AFE_FBIT(AFE_F_TASK_OVERRUN);

    if (f) a->fault_fast |= f;
}

/* dem ms; tra 1 khi dieu kien giu du limit ms */
static uint32_t tmr(uint32_t *t, int cond, uint32_t limit)
{
    if (cond) { if (*t < limit) (*t)++; } else { *t = 0u; }
    return (*t >= limit) ? 1u : 0u;
}

/* ---------------- phan cham: 1 ms ---------------- */
void afe_prot_slow(afe_app_t *a, const afe_slow_in_t *in)
{
    const afe_params_t *p = &a->par;
    afe_prot_t *s = &a->prot;
    const afe_pll_t *g = &a->pll;
    const float vm = afe_vm_nom(p);
    const float vph_nom = p->vll_nom * (1.0f / AFE_SQRT3);
    const float vph_lo = p->vll_nom_lo * (1.0f / AFE_SQRT3);
    const uint32_t st = a->seq.state;
    const int active = (st >= AFE_ST_PRECHG_AC && st <= AFE_ST_STOPPING);
    float vdc = a->m.v1 + a->m.v2;
    float hi, lo, hif, lof, f, f_old, pl, slew;
    uint32_t viol = 0u, flt = 0u, i;
    int lock;

    s->fast_since_slow = 0u;

    /* ---- do luoi ---- */
    s->vrms_max = afe_maxf(g->vrms[0], afe_maxf(g->vrms[1], g->vrms[2]));
    s->vrms_min = afe_minf(g->vrms[0], afe_minf(g->vrms[1], g->vrms[2]));
    s->vrms_avg = (g->vrms[0] + g->vrms[1] + g->vrms[2]) * (1.0f / 3.0f);
    s->irms_max = afe_maxf(g->irms[0], afe_maxf(g->irms[1], g->irms[2]));
    s->unbal_pct = 100.0f * sqrtf(afe_maxf(g->neg2_lp, 0.0f)) / afe_maxf(g->vd_lp, 0.3f * vm);
    lock = (afe_absf(g->vq_lp) < 0.15f * vm) && (g->vd_lp > 0.4f * vm);
    s->pll_lock = lock ? 1u : 0u;
    f = g->f_hz;

    /* nguong tren tinh tu 400 V, nguong duoi tinh tu 380 V ([00] #4: 342..440 V), cong du sai so do */
    hi = vph_nom * (1.0f + 0.01f * p->grid_v_pct) * (1.0f + 0.01f * p->grid_v_tol_pct);
    lo = vph_lo * (1.0f - 0.01f * p->grid_v_pct) * (1.0f - 0.01f * p->grid_v_tol_pct);
    hif = vph_nom * (1.0f + 0.01f * p->grid_v_pct_fast); lof = vph_lo * (1.0f - 0.01f * p->grid_v_pct_fast);
    if (tmr(&s->t_gov, s->vrms_max > hi, p->grid_v_ms) | tmr(&s->t_govf, s->vrms_max > hif, p->grid_v_fast_ms))
        viol |= AFE_FBIT(AFE_F_GRID_OV);
    if (tmr(&s->t_guv, s->vrms_min < lo, p->grid_v_ms) | tmr(&s->t_guvf, s->vrms_min < lof, p->grid_v_fast_ms))
        viol |= AFE_FBIT(AFE_F_GRID_UV);
    if (tmr(&s->t_ploss, s->vrms_min < 0.01f * p->phase_loss_pct * vph_lo, p->phase_loss_ms))
        viol |= AFE_FBIT(AFE_F_PHASE_LOSS);
    if (tmr(&s->t_gof, f > p->f_nom + p->grid_f_hz, p->grid_f_ms)) viol |= AFE_FBIT(AFE_F_GRID_OF);
    if (tmr(&s->t_guf, f < p->f_nom - p->grid_f_hz, p->grid_f_ms)) viol |= AFE_FBIT(AFE_F_GRID_UF);
    if (tmr(&s->t_unb, s->unbal_pct > p->unbal_pct, p->unbal_ms)) viol |= AFE_FBIT(AFE_F_GRID_UNBAL);
    if (tmr(&s->t_seq, g->seq_lp < -0.002f, 100u)) viol |= AFE_FBIT(AFE_F_PHASE_SEQ);
    if (tmr(&s->t_unlock, !lock, p->pll_unlock_ms)) viol |= AFE_FBIT(AFE_F_PLL_UNLOCK);
    s->grid_viol = viol;

    /* du dieu kien khoi dong: khong vi pham va khong co dieu kien nao dang dem, lien tuc grid_ok_ms */
    {
        int clean = (viol == 0u) && lock && (s->vrms_max <= hi) && (s->vrms_min >= lo)
                    && (afe_absf(f - p->f_nom) <= p->grid_f_hz) && (s->unbal_pct <= p->unbal_pct);
        s->grid_ok = tmr(&s->t_grid_ok, clean, p->grid_ok_ms);
    }
    if (active && viol) flt |= viol;

    /* ---- ROCOF (cua so 100 ms) ---- */
    f_old = s->f_hist[(s->f_idx + AFE_FHIST_N - 100u) % AFE_FHIST_N];
    s->f_hist[s->f_idx] = f; s->f_idx = (s->f_idx + 1u) % AFE_FHIST_N;
    s->rocof = (f - f_old) * 10.0f;
    if (tmr(&s->t_rocof, a->pwm_on && a->ai_enable && afe_absf(s->rocof) > p->rocof_hz_s, p->rocof_ms))
        flt |= AFE_FBIT(AFE_F_ISLAND);

    /* ---- bus ---- */
    if (tmr(&s->t_buv, a->pwm_on && (st >= AFE_ST_PRECHG_DC && st <= AFE_ST_STOPPING) && vdc < p->vbus_uv_run, p->vbus_uv_ms))
        flt |= AFE_FBIT(AFE_F_BUS_UV);
    if (tmr(&s->t_np, a->pwm_on && afe_absf(a->m.v1 - a->m.v2) > p->np_imbal, p->np_imbal_ms))
        flt |= AFE_FBIT(AFE_F_NP_IMBAL);

    /* ---- qua tai AC, qua dong DC ---- */
    if (tmr(&s->t_ovl, s->irms_max > p->i_rms_cont * 0.01f * p->overload_pct, p->overload_ms))
        flt |= AFE_FBIT(AFE_F_AC_OVERLOAD);
    pl = a->ctrl.pl_hall;       /* qua dong DC: luon theo Hall tho, ke ca khi Hall bi nghi hong (bao ve khong dung uoc luong) */
    if (tmr(&s->t_idc, afe_absf(pl) > p->idc_oc * afe_maxf(vdc, 100.0f), p->idc_oc_ms)) flt |= AFE_FBIT(AFE_F_DC_OC);
    pl = a->ctrl.pl_lp;         /* tu day: cong suat tai dang dung cho dieu khien (Hall, hoac uoc luong khi Hall hong) */

    /* ---- doc cong suat tai (yeu cau 10b): do tren cua so 3 ms, chi canh bao ---- */
    slew = afe_absf(pl - s->pl_hist[2]) * (1000.0f / 3.0f);
    s->pl_hist[2] = s->pl_hist[1]; s->pl_hist[1] = s->pl_hist[0]; s->pl_hist[0] = pl;
    /* ---- giam sat bu tai (yeu cau 10c). Bu tai cua mo-dun lay tu Hall DC cua chinh no, khong phai tin hieu CAN:
     * "mat bu tai" = Hall DC khong khop cong suat luoi (hong / dut / lech he so), hoac bu tai bi tat bang tham so.
     * Chi BAO (WarnBits bit 16 + SlewLimit trong ban tin Diag); khong tu tat bu tai (tat dot ngot = mot buoc tai).
     * Tang DC/DC la noi gioi han doc that su. Chot toi khi tat xung. */
    {
        float pac = -1.5f * a->pll.vdn * a->ctrl.id;
        s->pdc_f += (pl - s->pdc_f) * 0.02f; s->pac_f += (pac - s->pac_f) * 0.02f;
        if (!a->pwm_on) { s->t_ff = 0u; s->ff_lost = 0u; }
        else if (a->ctrl.hall_bad) s->ff_lost = 1u;             /* nguon doi chieu thu hai (ngat nhanh) da thay Hall sai */
        else if (p->ff_chk_w > 0.0f && !a->ctrl.pq_on && tmr(&s->t_ff, afe_absf(s->pdc_f - s->pac_f) > p->ff_chk_w, p->ff_chk_ms)) s->ff_lost = 1u;
        if ((s->ff_lost || p->ff_load < 0.5f) && !a->ctrl.pq_on) s->warn |= AFE_W_FF_LOST; else s->warn &= ~AFE_W_FF_LOST;
    }
    if (a->pwm_on && slew > ((s->warn & AFE_W_FF_LOST) ? 1.2f * p->p_slew_ff_lost : p->p_load_slew_warn)) s->t_slew_warn = 1000u;
    if (s->t_slew_warn) { s->t_slew_warn--; s->warn |= AFE_W_LOAD_SLEW; } else { s->warn &= ~AFE_W_LOAD_SLEW; }

    /* ---- nhiet do, quat ---- */
    {
        int bad = 0;
        float tmax = -100.0f;
        for (i = 0; i < 3u; i++) {
            float t = afe_ntc_degc(in->adc_ntc[i]);
            if (t < -50.0f || t > 200.0f) bad = 1;
            else {
                s->temp[i] += (t - s->temp[i]) * 0.01f;       /* loc 100 ms */
                if (s->temp[i] > tmax) tmax = s->temp[i];
            }
        }
        if (tmax > -100.0f) s->temp_max = tmax;
        if (tmr(&s->t_ntc, bad, 1000u)) flt |= AFE_FBIT(AFE_F_NTC);
        if (tmr(&s->t_ot, s->temp_max > p->t_trip, p->t_trip_ms)) flt |= AFE_FBIT(AFE_F_OVERTEMP);
        if (s->temp_max > p->t_warn) {
            s->derate = afe_clampf(1.0f - 0.5f * (s->temp_max - p->t_warn) / (p->t_trip - p->t_warn), 0.5f, 1.0f);
            s->warn |= AFE_W_TEMP_DERATE;
        } else if (s->temp_max < p->t_warn - 3.0f) {
            s->derate = 1.0f; s->warn &= ~AFE_W_TEMP_DERATE;
        }
        /* quat: ti le theo nhiet; chay toi da khi dang phat xung o tai lon hoac co loi NTC */
        if (bad) a->fan_duty = 1.0f;
        else if (s->temp_max <= p->fan_t_min) a->fan_duty = a->pwm_on ? p->fan_duty_min : 0.0f;
        else a->fan_duty = afe_clampf(p->fan_duty_min + (1.0f - p->fan_duty_min) * (s->temp_max - p->fan_t_min) / (p->fan_t_max - p->fan_t_min),
                                      p->fan_duty_min, 1.0f);
        if (tmr(&s->t_fan, p->fan_rpm_min > 0.0f && a->fan_duty >= p->fan_duty_min && a->fan_duty > 0.0f && in->fan_rpm < p->fan_rpm_min,
                p->fan_fail_ms))
            flt |= AFE_FBIT(AFE_F_FAN);
    }

    /* ---- nguyen nhan chot cung: doc chan bao loi moi 1 ms khi chot dang cat (xung ngan hon 1 ms co the lot: con hw_guess du phong) ---- */
    if (a->hw_trip_en && (a->hw_trip_now || (in->din & AFE_DI_LATCHED))) {
        if (in->din & AFE_DI_OC_FLT) s->hw_cause |= AFE_W_HW_TRIP_GUESS_OC;
        if (in->din & AFE_DI_OV_FLT) s->hw_cause |= AFE_W_HW_TRIP_GUESS_OV;
        if (in->din & AFE_DI_DRV_A)  s->hw_cause |= AFE_W_HW_TRIP_DRV_A;
        if (in->din & AFE_DI_DRV_B)  s->hw_cause |= AFE_W_HW_TRIP_DRV_B;
        if (in->din & AFE_DI_DRV_C)  s->hw_cause |= AFE_W_HW_TRIP_DRV_C;
    }

    /* ---- EPO, tiep diem phu ---- */
    if (!(in->din & AFE_DI_EPO_OK)) flt |= AFE_FBIT(AFE_F_EPO);
    {
        uint32_t d = a->seq.dout;
        int k1_mis = p->k1_aux_en && (((d & AFE_DO_K1) != 0u) != ((in->din & AFE_DI_K1_AUX) != 0u));
        int kdc_mis = (((d & AFE_DO_K3) != 0u) != ((in->din & AFE_DI_K3_AUX) != 0u))
                   || (((d & AFE_DO_K4) != 0u) != ((in->din & AFE_DI_K4_AUX) != 0u));
        if (tmr(&s->t_k1, k1_mis, p->aux_fb_ms)) flt |= AFE_FBIT(AFE_F_K1_FB);
        if (tmr(&s->t_kdc, kdc_mis, p->aux_fb_ms)) flt |= AFE_FBIT(AFE_F_KDC_FB);
    }

    /* ---- mat lenh CAN khi dang hoat dong ---- */
    if (a->can.rx_age_ms < 0xFFFFFFFFu) a->can.rx_age_ms++;
    if (active && st != AFE_ST_STOPPING && a->can.rx_age_ms > p->can_timeout_ms) flt |= AFE_FBIT(AFE_F_CAN_TIMEOUT);

    /* ---- ngat dieu khien con chay? (it nhat 16 lan moi ms) ---- */
    {
        uint32_t fc = a->fast_count;
        if (tmr(&s->t_isr, (fc - s->fast_count_prev) < 16u, 5u)) flt |= AFE_FBIT(AFE_F_TASK_OVERRUN);
        s->fast_count_prev = fc;
    }

    /* canh bao trang thai */
    if (s->grid_ok) s->warn &= ~AFE_W_GRID_NOT_OK; else s->warn |= AFE_W_GRID_NOT_OK;
    if (a->ctrl.sat_i && a->pwm_on) s->warn |= AFE_W_I_LIMIT; else s->warn &= ~AFE_W_I_LIMIT;

    if (flt) a->fault_slow |= flt;
}
