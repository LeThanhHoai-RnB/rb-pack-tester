/* afe_ctrl.c - chuyen tu bo dieu khien roi rac trong 2-mo-phong/sim_afe.py (ham run, nhanh "continue_ctrl").
 * Quy uoc dau giong mo hinh: dong pha duong = tu cau ra luoi; id > 0 = bom cong suat ra luoi;
 * cong suat tai DC duong = tang sau keo tu bus (chinh luu). */
#include <math.h>
#include "afe_ctrl.h"

void afe_ctrl_init(afe_ctrl_t *c, const afe_params_t *p)
{
    c->vref_target = p->vdc_ref_nom;
    c->id_lim_rect = p->i_max; c->id_lim_regen = p->i_max; c->iq_ext = 0.0f;
    c->p_cmd = 0.0f; c->q_cmd = 0.0f; c->pq_on = 0u; c->p_r = 0.0f; c->q_r = 0.0f; c->pq_lim = 0u;
    c->vref = 0.0f; c->xv = 0.0f; c->xid = 0.0f; c->xiq = 0.0f;
    c->rd1 = c->rd2 = c->rq1 = c->rq2 = 0.0f;
    c->pl_ff = 0.0f; c->pl_lp = 0.0f; c->pl_droop = 0.0f; c->pl_ffl = 0.0f; c->vref_eff = 0.0f;
    c->obs_e = 0.0f; c->obs_pac = 0.0f; c->obs_hall = 0.0f; c->pl_obs = 0.0f; c->pl_hall = 0.0f; c->obs_t = 0u; c->obs_cnt = 0u; c->hall_bad = 0u;
    c->id = c->iq = c->idref = c->iqref = 0.0f; c->ud = c->uq = 0.0f;
    c->p_ac = 0.0f; c->q_ac = 0.0f; c->sat_i = 0u; c->sat_v = 0u;
}

void afe_ctrl_start(afe_ctrl_t *c, const afe_params_t *p, const afe_meas_t *m)
{
    float vdc = m->v1 + m->v2;
    c->vref = vdc;                       /* bat dau doc tu ap dang co -> khong giat dong */
    c->xv = 0.0f; c->xid = 0.0f; c->xiq = 0.0f;
    c->rd1 = c->rd2 = c->rq1 = c->rq2 = 0.0f;
    c->pl_ff = m->idc * vdc; c->pl_lp = c->pl_ff; c->pl_droop = c->pl_ff; c->pl_ffl = c->pl_ff; c->vref_eff = vdc;
    c->obs_e = p->c_bus * (m->v1 * m->v1 + m->v2 * m->v2); c->obs_pac = 0.0f; c->obs_hall = c->pl_ff; c->pl_obs = c->pl_ff; c->pl_hall = c->pl_ff;
    c->obs_t = 0u; c->obs_cnt = 0u; c->hall_bad = 0u;
    c->idref = 0.0f; c->iqref = 0.0f; c->sat_i = 0u; c->sat_v = 0u;
    c->p_r = 0.0f; c->q_r = 0.0f; c->pq_lim = 0u;
}

static float sat1(float x) { return x > 1.0f ? 1.0f : (x < -1.0f ? -1.0f : x); }

void afe_ctrl_step(afe_ctrl_t *c, const afe_params_t *p, const afe_pll_t *pll, const afe_meas_t *m,
                   float iq_ai, float *duty)
{
    const float Tc = AFE_TC;
    const float w6 = 6.0f * AFE_TWO_PI * p->f_nom;
    const float kp_v = p->wv * p->c_bus * p->vdc_ref_nom;       /* [W/V] */
    const float ki_v = kp_v * p->wv * 0.25f;
    const float cs = pll->cos_th, sn = pll->sin_th;
    float v1 = afe_maxf(m->v1, 50.0f), v2 = afe_maxf(m->v2, 50.0f);
    float vdc = m->v1 + m->v2;
    float ial, ibe, id, iq, pl, ev, pref, idref, iqref, ed, eq, ud, uq, vlim, mag;
    float dlt, c2, s2, al, be, xa, xb, xc, mx, mn, z, g, kd;
    float vdn, iqx, lim_r, lim_g, room, st_pq;

    /* dong sang khung dq (goc tai thoi diem lay mau) */
    ial = (2.0f * m->ia - m->ib - m->ic) * (1.0f / 3.0f);
    ibe = (m->ib - m->ic) * (1.0f / AFE_SQRT3);
    id = ial * cs + ibe * sn;
    iq = -ial * sn + ibe * cs;
    c->id = id; c->iq = iq;

    /* cong suat tai do bang Hall DC */
    pl = m->idc * vdc;
    c->pl_hall += (pl - c->pl_hall) * (Tc / 0.0005f);
    /* Nguon doi chieu thu hai (khong can phan cung): cong suat ra cong DC = cong suat luoi dua vao - toc do tang nang luong tu bus.
     * Dung thuc ve vat ly voi ca bus DC chung (Hall do dong roi tu cua chinh mo-dun). Sai so: ton hao (~2 %), dung sai tu,
     * nang luong cuon cam. Hall lech qua ff_chk_w lien tuc obs_chk_ms -> hall_bad: bu tai va droop dung uoc luong thay Hall. */
    {
        const float to = afe_maxf(p->obs_tau, Tc), ao = Tc / to;
        const float e = p->c_bus * (m->v1 * m->v1 + m->v2 * m->v2);              /* 0.5 x (2 c_bus) x (v1^2 + v2^2) */
        const float pin = -1.5f * (pll->vd * id + pll->vq * iq);                 /* duong = luoi -> bus */
        c->obs_e += (e - c->obs_e) * ao; c->obs_pac += (pin - c->obs_pac) * ao; c->obs_hall += (pl - c->obs_hall) * ao;
        c->pl_obs = c->obs_pac - (e - c->obs_e) / to;                            /* LPF(P vao) - d/dt LPF(E) */
        if (c->obs_t < 0xFFFFFFFFu) c->obs_t++;
        if (p->obs_en && p->ff_chk_w > 0.0f && !c->hall_bad && c->obs_t > 640u) {                  /* bo 20 ms dau sau khi bat xung */
            if (afe_absf(c->obs_hall - c->pl_obs) > p->ff_chk_w) { if (++c->obs_cnt >= p->obs_chk_n) c->hall_bad = 1u; }
            else c->obs_cnt = 0u;
        }
        if (c->hall_bad) pl = c->pl_obs;
    }
    c->pl_lp += (pl - c->pl_lp) * (Tc / 0.0005f);       /* loc 0.5 ms; tac vu cham tinh doc tu gia tri nay */
    if (p->p_ff_slew > 0.0f) {
        float st = p->p_ff_slew * Tc;
        c->pl_ff += afe_clampf(pl - c->pl_ff, -st, st);
    } else {
        c->pl_ff = pl;
    }

    /* Loc bu tai (chi khi chung bus DC): dong DC cua mo-dun gom ca dong trao doi giua cac mo-dun; bu tai khong loc
     * tao hoi tiep duong (thu 4 mo-dun: dao dong ~330 Hz, +-25 kW giua cac mo-dun). */
    if (p->ff_tau > 0.0f) c->pl_ffl += (c->pl_ff - c->pl_ffl) * (Tc / afe_maxf(p->ff_tau, Tc));
    else c->pl_ffl = c->pl_ff;

    /* vong ap bus -> cong suat -> id* */
    if (c->vref < c->vref_target) c->vref = afe_minf(c->vref_target, c->vref + p->vref_ramp * Tc);
    else if (c->vref > c->vref_target) c->vref = afe_maxf(c->vref_target, c->vref - p->vref_ramp * Tc);
    /* droop: tai chinh luu (pl > 0) ha gia tri dat, tai tra luoi nang len -> cac mo-dun chung bus DC tu chia tai.
     * Sai so do ap bus dv giua hai mo-dun gay lech cong suat = dv / droop_v * p_rated. */
    c->pl_droop += (pl - c->pl_droop) * (Tc / afe_maxf(p->droop_tau, Tc));
    c->vref_eff = c->vref - p->droop_v * afe_clampf(c->pl_droop / p->p_rated, -1.5f, 1.5f);
    ev = c->vref_eff - vdc;
    vdn = afe_maxf(pll->vdn, 100.0f);
    st_pq = p->pq_ramp * Tc;
    if (c->pq_on) {
        /* Ung dung P/Q: ap bus do nguon phia DC giu. Lenh P di theo doc; neu ap bus ra khoi cua so [lo, hi] thi
         * lenh bi bop ve 0 trong vung "band" va dao chieu ngoai cua so -> bo bien doi tu keo bus ve, khong de cat qua/thap ap. */
        const float band = afe_maxf(p->pq_vbus_band, 1.0f);
        const float pr_max = p->p_rated * afe_clampf((p->pq_vbus_hi - vdc) / band, -1.0f, 1.0f);    /* tran cua chieu chinh luu */
        const float pg_max = p->p_rated * afe_clampf((vdc - p->pq_vbus_lo) / band, -1.0f, 1.0f);    /* tran cua chieu tra luoi */
        c->p_r += afe_clampf(c->p_cmd - c->p_r, -st_pq, st_pq);
        pref = c->p_r; c->pq_lim = 0u;
        if (pref > pr_max) { pref = pr_max; c->pq_lim = 1u; }
        if (pref < -pg_max) { pref = -pg_max; c->pq_lim = 1u; }
        c->xv = 0.0f;
    } else {
        pref = kp_v * ev + c->xv + p->ff_load * c->pl_ffl;
        c->p_r = pref; c->pq_lim = 0u;              /* de chuyen sang P/Q khong giat */
    }
    idref = -pref / (1.5f * vdn);

    /* lenh Q -> iq (q > 0 = phat ra luoi -> iq < 0), chia gioi han dong i_max giua id va iq */
    c->q_r += afe_clampf(c->q_cmd - c->q_r, -st_pq, st_pq);
    iqx = c->iq_ext - c->q_r / (1.5f * vdn);
    lim_r = c->id_lim_rect; lim_g = c->id_lim_regen;
    if (p->q_prio) {
        iqx = afe_clampf(iqx, -p->i_max, p->i_max);
        room = sqrtf(afe_maxf(p->i_max * p->i_max - iqx * iqx, 0.0f));
        lim_r = afe_minf(lim_r, room); lim_g = afe_minf(lim_g, room);
    }
    if (idref > lim_g) { idref = lim_g; c->sat_i = 1u; }
    else if (idref < -lim_r) { idref = -lim_r; c->sat_i = 1u; }
    else { if (!c->pq_on) c->xv += ki_v * ev * Tc; c->sat_i = 0u; }
    if (!p->q_prio) {
        room = sqrtf(afe_maxf(p->i_max * p->i_max - idref * idref, 0.0f));
        if (iqx > room) { iqx = room; c->sat_i = 1u; } else if (iqx < -room) { iqx = -room; c->sat_i = 1u; }
    }
    iqref = iqx + iq_ai;
    c->idref = idref; c->iqref = iqref;

    /* vong dong */
    ed = idref - id; eq = iqref - iq;
    c->rd1 += Tc * (p->kr6 * ed - w6 * c->rd2); c->rd2 += Tc * w6 * c->rd1;
    c->rq1 += Tc * (p->kr6 * eq - w6 * c->rq2); c->rq2 += Tc * w6 * c->rq1;
    ud = pll->vdf + p->kp_i * ed + c->xid + c->rd1 - pll->w * p->l_c * iq;
    uq = pll->vqf + p->kp_i * eq + c->xiq + c->rq1 + pll->w * p->l_c * id;
    vlim = vdc * (1.0f / AFE_SQRT3);
    mag = sqrtf(ud * ud + uq * uq);
    if (mag > vlim) { float k = vlim / mag; ud *= k; uq *= k; c->sat_v = 1u; }
    else { c->xid += p->ki_i * ed * Tc; c->xiq += p->ki_i * eq * Tc; c->sat_v = 0u; }
    c->ud = ud; c->uq = uq;
    c->p_ac = 1.5f * (pll->vd * id + pll->vq * iq);
    c->q_ac = 1.5f * (pll->vq * id - pll->vd * iq);

    /* ve khung abc, bu tre: xoay them goc dlt (nho) bang khai trien bac 3, khong goi lai sin/cos */
    dlt = p->ang_adv * pll->w * Tc;
    {
        float d2 = dlt * dlt;
        float cd = 1.0f - 0.5f * d2, sd = dlt * (1.0f - d2 * (1.0f / 6.0f));
        c2 = cs * cd - sn * sd; s2 = sn * cd + cs * sd;
    }
    al = ud * c2 - uq * s2; be = ud * s2 + uq * c2;
    xa = al; xb = -0.5f * al + 0.8660254f * be; xc = -0.5f * al - 0.8660254f * be;

    /* thu tu khong min-max + can bang diem giua */
    mx = afe_maxf(xa, afe_maxf(xb, xc)); mn = afe_minf(xa, afe_minf(xb, xc));
    z = -0.5f * (mx + mn);
    g = sat1(id / p->np_i_sat);
    z += p->k_np * (m->v1 - m->v2) * g;
    xa += z; xb += z; xc += z;

    /* bu dead-time: dong ra (i > 0) lam ap trung binh hut mot luong td * fsw * V_nua */
    kd = p->dtc * p->tdead * AFE_FSW_HZ * v1;
    xa += kd * sat1(m->ia / p->dt_i_sat);
    xb += kd * sat1(m->ib / p->dt_i_sat);
    xc += kd * sat1(m->ic / p->dt_i_sat);

    /* chuan hoa theo nua bus tuong ung */
    duty[0] = sat1(xa >= 0.0f ? xa / v1 : xa / v2);
    duty[1] = sat1(xb >= 0.0f ? xb / v1 : xb / v2);
    duty[2] = sat1(xc >= 0.0f ? xc / v1 : xc / v2);
}
