/* afe_ctrl.c - chuyen tu bo dieu khien roi rac trong 2-mo-phong/sim_afe.py (ham run, nhanh "continue_ctrl").
 * Quy uoc dau giong mo hinh: dong pha duong = tu cau ra luoi; id > 0 = bom cong suat ra luoi;
 * cong suat tai DC duong = tang sau keo tu bus (chinh luu). */
#include <math.h>
#include "afe_ctrl.h"

void afe_ctrl_init(afe_ctrl_t *c, const afe_params_t *p)
{
    c->vref_target = p->vdc_ref_nom;
    c->id_lim_rect = p->i_max; c->id_lim_regen = p->i_max; c->iq_ext = 0.0f;
    c->vref = 0.0f; c->xv = 0.0f; c->xid = 0.0f; c->xiq = 0.0f;
    c->rd1 = c->rd2 = c->rq1 = c->rq2 = 0.0f;
    c->pl_ff = 0.0f; c->pl_lp = 0.0f; c->pl_droop = 0.0f; c->pl_ffl = 0.0f; c->vref_eff = 0.0f;
    c->id = c->iq = c->idref = c->iqref = 0.0f; c->ud = c->uq = 0.0f;
    c->p_ac = 0.0f; c->q_ac = 0.0f; c->sat_i = 0u; c->sat_v = 0u;
}

void afe_ctrl_start(afe_ctrl_t *c, const afe_params_t *p, const afe_meas_t *m)
{
    float vdc = m->v1 + m->v2;
    (void)p;
    c->vref = vdc;                       /* bat dau doc tu ap dang co -> khong giat dong */
    c->xv = 0.0f; c->xid = 0.0f; c->xiq = 0.0f;
    c->rd1 = c->rd2 = c->rq1 = c->rq2 = 0.0f;
    c->pl_ff = m->idc * vdc; c->pl_lp = c->pl_ff; c->pl_droop = c->pl_ff; c->pl_ffl = c->pl_ff; c->vref_eff = vdc;
    c->idref = 0.0f; c->iqref = 0.0f; c->sat_i = 0u; c->sat_v = 0u;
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

    /* dong sang khung dq (goc tai thoi diem lay mau) */
    ial = (2.0f * m->ia - m->ib - m->ic) * (1.0f / 3.0f);
    ibe = (m->ib - m->ic) * (1.0f / AFE_SQRT3);
    id = ial * cs + ibe * sn;
    iq = -ial * sn + ibe * cs;
    c->id = id; c->iq = iq;

    /* cong suat tai do bang Hall DC */
    pl = m->idc * vdc;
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
    pref = kp_v * ev + c->xv + p->ff_load * c->pl_ffl;
    idref = -pref / (1.5f * afe_maxf(pll->vdn, 100.0f));
    if (idref > c->id_lim_regen) { idref = c->id_lim_regen; c->sat_i = 1u; }
    else if (idref < -c->id_lim_rect) { idref = -c->id_lim_rect; c->sat_i = 1u; }
    else { c->xv += ki_v * ev * Tc; c->sat_i = 0u; }
    iqref = c->iq_ext + iq_ai;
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
