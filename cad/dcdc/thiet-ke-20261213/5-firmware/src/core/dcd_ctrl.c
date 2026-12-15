/* dcd_ctrl.c - xem dcd_ctrl.h */
#include "dcd_ctrl.h"

void dcd_ctrl_init(dcd_ctrl_t *c, const dcd_params_t *p)
{
    uint32_t k;
    c->i_set = 0.0f; c->v_set = 0.0f; c->p_set = 0.0f; c->cp_mode = 0u;
    c->v_lim_max = 0.0f; c->v_lim_min = 0.0f; c->i_lim_chg = 0.0f; c->i_lim_dis = 0.0f;
    c->slew_w = p->p_slew_ff_lost; c->zero_req = 1u; c->vmatch = 0u; c->v_tgt = 0.0f;
    c->i_cmd = 0.0f; c->i_ref = 0.0f; c->xv_c = 0.0f; c->xv_d = 0.0f;
    for (k = 0; k < DCD_NPH_MAX; k++) { c->xi[k] = 0.0f; c->duty[k] = 0.0f; }
    c->vff[0] = c->vff[1] = 0.0f; c->vbf[0] = c->vbf[1] = 0.0f; c->vp_f = 0.0f; c->dv_tgt = 0.0f; c->di_bal = 0.0f; c->i_trim = 0.0f; c->i_ref_prev = 0.0f;
    c->v_mod_f = 0.0f; c->vout_f = 0.0f; c->p_out = 0.0f; c->p_bus = 0.0f;
    c->lim = 0u; c->sat_d = 0u;
}

static void filters(dcd_ctrl_t *c, const dcd_params_t *p, const dcd_meas_t *m)
{
    const float a = DCD_TC / (p->vff_tau + DCD_TC);
    c->vff[0] += (m->vo1 - c->vff[0]) * a;
    c->vff[1] += (m->vo2 - c->vff[1]) * a;
    c->vbf[0] += (m->v1 - c->vbf[0]) * (DCD_TC / (p->vb_tau + DCD_TC));
    c->vbf[1] += (m->v2 - c->vbf[1]) * (DCD_TC / (p->vb_tau + DCD_TC));
    c->vout_f += (m->vout - c->vout_f) * (DCD_TC / 0.005f);
    c->vp_f += (m->vpack - c->vp_f) * (DCD_TC / (p->vlim_tau + DCD_TC));
    c->p_out += (m->vout * m->ipack - c->p_out) * (DCD_TC / 0.001f);
}

void dcd_ctrl_idle(dcd_ctrl_t *c, const dcd_params_t *p, const dcd_meas_t *m)
{
    uint32_t k;
    filters(c, p, m);
    c->i_cmd = 0.0f; c->i_ref = 0.0f; c->i_ref_prev = 0.0f; c->lim = 0u; c->sat_d = 0u; c->di_bal = 0.0f; c->dv_tgt = 0.0f;
    for (k = 0; k < DCD_NPH_MAX; k++) c->duty[k] = 0.0f;
    c->v_mod_f = c->vout_f;
    c->p_bus += (0.0f - c->p_bus) * (DCD_TC / 0.001f);
}

void dcd_ctrl_start(dcd_ctrl_t *c, const dcd_params_t *p, const dcd_meas_t *m)
{
    uint32_t k;
    (void)p;
    for (k = 0; k < DCD_NPH_MAX; k++) c->xi[k] = 0.0f;
    c->i_cmd = 0.0f; c->i_ref = 0.0f; c->xv_c = 0.0f; c->xv_d = 0.0f; c->i_trim = 0.0f; c->i_ref_prev = 0.0f;
    c->vff[0] = m->vo1; c->vff[1] = m->vo2;
    c->vout_f = m->vout; c->v_mod_f = m->vout;
}

/* Khau gioi han ap: PI co kep ngo ra tai "cap" va dat lai tich phan tuc thi (khong tich luy khi khong han che).
 * e > 0 = con cach nguong. Tra dong toi da cho phep (0..cap). *active = 1 khi khau nay dang han che. */
static float vlim(float *x, float e, float cap, const dcd_params_t *p, uint32_t *active)
{
    float y;
    *x += p->ki_v * e * DCD_TC;
    y = p->kp_v * e + *x;
    *active = 1u;
    if (y >= cap) { y = cap; *x = cap - p->kp_v * e; *active = 0u; }
    if (y < 0.0f) { y = 0.0f; *x = -p->kp_v * e; }
    return y;
}

void dcd_ctrl_step(dcd_ctrl_t *c, const dcd_params_t *p, const dcd_meas_t *m, float *duty)
{
    const int stk = (p->topo == DCD_TOPO_STK);
    const uint32_t n = stk ? 2u : p->n_ph;
    const float kp = c->vmatch ? p->kp_i_open : p->kp_i, ki = c->vmatch ? p->ki_i_open : p->ki_i;
    float ic, vp, ipmax, step, d, lc, ld, vmod = 0.0f, pb = 0.0f, vl, vbus;
    uint32_t k, lim = 0u, act, sat = 0u;

    filters(c, p, m);
    vbus = dcd_maxf(c->vbf[0] + c->vbf[1], 100.0f);

    if (c->vmatch) {
        /* KP mo: dua ap tu ra toi v_tgt bang dong nho. Chua noi pack nen khong co doc cong suat. */
        ic = dcd_clampf(p->vmatch_kp * (c->v_tgt - m->vout), -p->vmatch_i, p->vmatch_i);
        c->i_cmd = ic; c->i_ref = ic;
    } else {
        float dir;
        vp = dcd_maxf(m->vpack, p->v_slew_floor);
        /* ---- 1. dich dong: CC / CV lay ISet; CP lay PSet / Vpack. Tran con lai luon hieu luc. ---- */
        if (c->zero_req) { ic = 0.0f; dir = 0.0f; lim |= DCD_LIM_ZERO; }
        else if (c->cp_mode) {
            float icap = dcd_absf(c->i_set);
            ic = c->p_set / vp; dir = c->p_set;
            if (icap > 0.0f) { if (ic > icap) { ic = icap; lim |= DCD_LIM_I; } if (ic < -icap) { ic = -icap; lim |= DCD_LIM_I; } }
        } else {
            ic = c->i_set; dir = c->i_set;
            ipmax = dcd_absf(c->p_set) / vp;
            if (ic > ipmax) { ic = ipmax; lim |= DCD_LIM_CP; }
            if (ic < -ipmax) { ic = -ipmax; lim |= DCD_LIM_CP; }
        }
        /* ---- 2. gioi han dong cua tram / phan cung / giam theo nhiet, theo ap bus ---- */
        if (ic > c->i_lim_chg) { ic = c->i_lim_chg; lim |= DCD_LIM_I; }
        if (ic < -c->i_lim_dis) { ic = -c->i_lim_dis; lim |= DCD_LIM_I; }
        /* ---- 3. khau gioi han ap (CV). Chieu dang chay dung VSet (neu chat hon), chieu kia dung cua so cua tram ---- */
        {
            float v_hi = c->v_lim_max, v_lo = c->v_lim_min;
            if (dir > 0.0f && c->v_set > 0.0f && c->v_set < v_hi) v_hi = c->v_set;
            if (dir < 0.0f && c->v_set > v_lo) v_lo = c->v_set;
            lc = vlim(&c->xv_c, v_hi - c->vp_f, dcd_maxf(ic, 0.0f) + 1.0f, p, &act);
            if (ic > lc) { ic = lc; if (act) lim |= DCD_LIM_CV; }
            ld = vlim(&c->xv_d, c->vp_f - v_lo, dcd_maxf(-ic, 0.0f) + 1.0f, p, &act);
            if (ic < -ld) { ic = -ld; if (act) lim |= DCD_LIM_CV; }
        }
        c->i_cmd = ic;
        /* ---- 4. gioi han doc cong suat (C-07 / C-08): dP/dt <= slew_w  ->  dI/dt <= slew_w / Vpack ---- */
        step = dcd_minf(p->slew_k * c->slew_w / vp, p->i_slew_max) * DCD_TC;
        d = ic - c->i_ref;
        if (d > step) { d = step; lim |= DCD_LIM_SLEW; }
        if (d < -step) { d = -step; lim |= DCD_LIM_SLEW; }
        c->i_ref += d;
    }

    /* ---- 5. STK: chia ap hai nua tu ra + can bang diem giua M ----
     * Cong suat bo A = Vo1 x I, bo B = Vo2 x I. Nua bus tren cao hon -> cho bo A ganh nhieu hon khi sac (Vo1 lon hon),
     * nguoc lai khi xa. Dong gan 0 thi khong co tac dung -> giam dan ve 0 (dien tro can bang lo). */
    if (stk) {
        float g = dcd_clampf(c->i_ref / p->np_i_sat, -1.0f, 1.0f);
        if (c->vmatch) g = 0.0f;
        float dmax = dcd_minf(p->np_dv_max, 0.25f * m->vout);          /* ap pack thap: khong de mot bo cham kep duty */
        /* ap pack cao: bo ganh nua lon hon khong duoc vuot do rong xung toi da tren nua bus THAP hon */
        float hr = 2.0f * ((p->d_max - p->dt_duty - 0.01f) * dcd_minf(c->vbf[0], c->vbf[1]) - 0.5f * m->vout);
        if (c->i_ref < 0.0f && hr < dmax) dmax = dcd_maxf(hr, 0.0f);     /* chi khi XA: luc sac vong can bang phai giu du luc (mach tu no khong on dinh), chap nhan cham kep ngan */
        c->dv_tgt = dcd_clampf(p->k_np * (m->v1 - m->v2) * g, -dmax, dmax);
        c->di_bal = dcd_clampf(p->k_os * (c->dv_tgt - (m->vo1 - m->vo2)), -p->os_i_max, p->os_i_max);
    } else { c->dv_tgt = 0.0f; c->di_bal = 0.0f; }

    /* ---- 6. hieu chinh cham theo cam bien dong pack (neu lap): mau dong cuon cam lech vai phan muoi A do thoi gian chet ---- */
    if (p->ipack_fitted && !c->vmatch) {
        float et = c->i_ref - m->ipack;
        if (!(lim & DCD_LIM_SLEW) && dcd_absf(et) < 2.0f * p->i_trim_max)       /* chi sua sai so nho o xac lap, khong tich luy khi dang doc */
            c->i_trim = dcd_clampf(c->i_trim + p->ki_trim * et * DCD_TC, -p->i_trim_max, p->i_trim_max);
    } else c->i_trim = 0.0f;
    /* bu thuan dien ap cuon cam khi lenh dong dang doc: L x dI/dt */
    vl = p->l_ph * (c->i_ref - c->i_ref_prev) * DCD_FCTRL_HZ;
    if (!stk) vl /= (float)n;
    c->i_ref_prev = c->i_ref;

    /* ---- 7. PI dong tung cuon cam, bu thuan ap tu ra ---- */
    for (k = 0; k < n; k++) {
        float iref, vb, e, v, dk, vo, zone, dtc;
        if (stk) { iref = c->i_ref + c->i_trim + (k == 0u ? c->di_bal : -c->di_bal); vb = dcd_maxf(0.5f * (c->vbf[0] + c->vbf[1]) + (k == 0u ? 0.5f : -0.5f) * (m->v1 - m->v2), 50.0f); }
        /* ^ chia cho ap nua bus: phan CHUNG (tong hai nua) loc vb_tau ~1 ms theo yeu cau cua phan cung (cap bus dai + tai cong suat khong doi);
         *   phan LECH giua hai nua lay tuc thoi - loc ca phan lech thi vong can bang diem giua dao dong khi xa o ap pack cao (mo phong 4 kenh) */
        else     { iref = (c->i_ref + c->i_trim) / (float)n; vb = vbus; }
        iref = dcd_clampf(iref, -p->i_ph_max, p->i_ph_max);
        e = iref - m->il[k];
        /* bu thoi gian chet: trong thoi gian chet dong chay qua di-ot nen ap trung binh lech dt_duty x Vb theo chieu dong;
         * khi |dong| nho hon nua gon thi hai suon bu nhau -> vung tuyen tinh rong bang nua gon (tinh tu L, Vo, Vb) */
        vo = c->vff[stk ? k : 0u];
        zone = dcd_maxf(vo * (1.0f - vo / vb) / (p->l_ph * DCD_FCTRL_HZ), 1.0f);
        dtc = c->vmatch ? 0.0f : p->dt_duty * vb;        /* KP mo: dong ~0, khong bu */
        v = vo + vl + kp * e + c->xi[k] + dtc * dcd_clampf(iref / zone, -1.0f, 1.0f);
        dk = v / vb;
        if (dk > p->d_max) { dk = p->d_max; sat = 1u; if (e < 0.0f) c->xi[k] += ki * e * DCD_TC; }
        else if (dk < p->d_min) { dk = p->d_min; sat = 1u; if (e > 0.0f) c->xi[k] += ki * e * DCD_TC; }
        else c->xi[k] += ki * e * DCD_TC;
        c->duty[k] = dk; duty[k] = dk;
        {   /* uoc luong: duty hieu dung sau thoi gian chet (dong duong -> di-ot nhanh duoi dan trong thoi gian chet) */
            float de = dk - p->dt_duty * dcd_clampf(m->il[k] / zone, -1.0f, 1.0f);
            vmod += de * vb; pb += de * m->il[k] * vb;
        }
    }
    for (k = n; k < DCD_NPH_MAX; k++) { c->duty[k] = 0.0f; duty[k] = 0.0f; }
    if (!stk) vmod /= (float)n;
    c->v_mod_f += (vmod - c->v_mod_f) * (DCD_TC / 0.005f);
    c->p_bus += (pb - c->p_bus) * (DCD_TC / 0.001f);
    c->lim = lim; c->sat_d = sat;
}
