/* afe_pwm.c */
#include "afe_pwm.h"

void afe_pwm_pair(float d, uint32_t per, uint32_t cmp_min, uint32_t never, afe_pwm_cmp_t *o)
{
    uint32_t w, c1;
    if (d <= 0.0f) {                        /* tat han: khong SET, RESET ngay sau giua chu ky (lap lai moi chu ky, vo hai) */
        o->cmp1 = (uint16_t)never;
        o->cmp2 = (uint16_t)(per / 2u + cmp_min);
        return;
    }
    w = (uint32_t)(d * (float)per + 0.5f);
    if (d >= 1.0f || w + 2u * cmp_min >= per) {     /* dong han: SET dau chu ky (lap lai, vo hai), khong RESET */
        o->cmp1 = (uint16_t)cmp_min;
        o->cmp2 = (uint16_t)never;
        return;
    }
    if (w < 2u) w = 2u;
    c1 = (per - w) / 2u;
    o->cmp1 = (uint16_t)c1;
    o->cmp2 = (uint16_t)(c1 + w);
}

void afe_pwm_phase(float m, uint32_t per, uint32_t cmp_min, uint32_t never, afe_pwm_cmp_t *s1s3, afe_pwm_cmp_t *s2s4)
{
    if (m >= 0.0f) {
        afe_pwm_pair(m, per, cmp_min, never, s1s3);
        afe_pwm_pair(1.0f, per, cmp_min, never, s2s4);
    } else {
        afe_pwm_pair(0.0f, per, cmp_min, never, s1s3);
        afe_pwm_pair(1.0f + m, per, cmp_min, never, s2s4);
    }
}
