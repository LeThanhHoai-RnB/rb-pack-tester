/* afe_pll.c - cau truc va he so PLL lay tu sim_afe.py (kp 178, ki 15791, sai so chuan hoa theo bien do). */
#include <math.h>
#include "afe_pll.h"

void afe_pll_init(afe_pll_t *s, const afe_params_t *p)
{
    int i;
    float vm = afe_vm_nom(p);
    s->th = 0.0f; s->w = AFE_TWO_PI * p->f_nom; s->x = 0.0f;
    s->cos_th = 1.0f; s->sin_th = 0.0f;
    s->vd = 0.0f; s->vq = 0.0f; s->vdf = vm; s->vqf = 0.0f; s->vdn = vm;
    s->f_hz = p->f_nom; s->vq_lp = 0.0f; s->jump_rad = 0.0f;
    s->al_prev = 0.0f; s->be_prev = 0.0f; s->seq_lp = 0.0f;
    s->vd_lp = vm; s->vq_lp2 = 0.0f; s->neg2_lp = 0.0f;
    for (i = 0; i < 3; i++) { s->acc_v[i] = 0.0f; s->acc_i[i] = 0.0f; s->vrms[i] = 0.0f; s->irms[i] = 0.0f; }
    s->acc_n = 0u; s->rms_seq = 0u;
}

void afe_pll_step(afe_pll_t *s, const afe_params_t *p, const afe_meas_t *m)
{
    const float vm = afe_vm_nom(p);
    const float w0 = AFE_TWO_PI * p->f_nom;
    const float xlim = AFE_TWO_PI * 10.0f;          /* tich phan chi duoc keo tan so +-10 Hz */
    float ual, ube, c, sn, vd, vq, e, vnorm, dd, dq, cross;
    uint32_t wrapped = 0u;

    ual = (2.0f * m->vga - m->vgb - m->vgc) * (1.0f / 3.0f);
    ube = (m->vgb - m->vgc) * (1.0f / AFE_SQRT3);
    c = cosf(s->th); sn = sinf(s->th);
    s->cos_th = c; s->sin_th = sn;
    vd = ual * c + ube * sn;
    vq = -ual * sn + ube * c;
    s->vd = vd; s->vq = vq;

    /* PLL */
    vnorm = afe_maxf(s->vdn, 0.5f * vm);
    e = vq / vnorm;
    s->x = afe_clampf(s->x + p->pll_ki * e * AFE_TC, -xlim, xlim);
    s->w = w0 + p->pll_kp * e + s->x;
    s->th += s->w * AFE_TC;
    if (s->th >= AFE_TWO_PI) { s->th -= AFE_TWO_PI; wrapped = 1u; }
    else if (s->th < 0.0f) { s->th += AFE_TWO_PI; }

    /* cac bo loc */
    s->vdf += (vd - s->vdf) * p->ff_a;
    s->vqf += (vq - s->vqf) * p->ff_a;
    if (p->vn_tau > 0.0f) s->vdn += (vd - s->vdn) * (AFE_TC / p->vn_tau); else s->vdn = s->vdf;
    s->f_hz += (s->w * (1.0f / AFE_TWO_PI) - s->f_hz) * (AFE_TC / 0.010f);
    s->vq_lp += (vq - s->vq_lp) * (AFE_TC / 0.005f);
    s->jump_rad = vq / afe_maxf(afe_absf(vd), 0.3f * vm);

    /* thu tu pha: tich co huong cua 2 vec-to ap lien tiep, chuan hoa theo bien do dinh muc */
    cross = (s->al_prev * ube - s->be_prev * ual) / (vm * vm);
    s->seq_lp += (cross - s->seq_lp) * (AFE_TC / 0.020f);
    s->al_prev = ual; s->be_prev = ube;

    /* thu tu nghich: phan dao dong quanh gia tri trung binh cua vd, vq */
    s->vd_lp += (vd - s->vd_lp) * (AFE_TC / 0.020f);
    s->vq_lp2 += (vq - s->vq_lp2) * (AFE_TC / 0.020f);
    dd = vd - s->vd_lp; dq = vq - s->vq_lp2;
    s->neg2_lp += (dd * dd + dq * dq - s->neg2_lp) * (AFE_TC / 0.020f);

    /* RMS theo chu ky luoi (chot khi goc PLL quay het vong; 320..1280 mau = 100..25 Hz) */
    s->acc_v[0] += m->vga * m->vga; s->acc_v[1] += m->vgb * m->vgb; s->acc_v[2] += m->vgc * m->vgc;
    s->acc_i[0] += m->ia * m->ia;   s->acc_i[1] += m->ib * m->ib;   s->acc_i[2] += m->ic * m->ic;
    s->acc_n++;
    if ((wrapped && s->acc_n >= 320u) || s->acc_n >= 1280u) {
        float inv = 1.0f / (float)s->acc_n;
        int i;
        for (i = 0; i < 3; i++) {
            s->vrms[i] = sqrtf(s->acc_v[i] * inv);
            s->irms[i] = sqrtf(s->acc_i[i] * inv);
            s->acc_v[i] = 0.0f; s->acc_i[i] = 0.0f;
        }
        s->acc_n = 0u;
        s->rms_seq++;
    }
}
