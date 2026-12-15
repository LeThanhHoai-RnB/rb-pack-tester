/* dcd_pwm.c - xem dcd_pwm.h */
#include "dcd_pwm.h"

static uint32_t to_cmp(float x, uint32_t per, uint32_t cmp_min)
{
    uint32_t c;
    while (x < 0.0f) x += 1.0f;
    while (x >= 1.0f) x -= 1.0f;
    c = (uint32_t)(x * (float)per + 0.5f);
    if (c < cmp_min) c = cmp_min;
    if (c > per - cmp_min) c = per - cmp_min;
    return c;
}

void dcd_pwm_cmp(float duty, float center, uint32_t per, uint32_t cmp_min, dcd_pwm_cmp_t *o)
{
    const float d_lo = 0.02f;
    if (!(duty > d_lo)) duty = d_lo;            /* ca NaN cung ve d_lo */
    if (duty > 1.0f - d_lo) duty = 1.0f - d_lo;
    o->cmp1 = to_cmp(center - 0.5f * duty, per, cmp_min);
    o->cmp2 = to_cmp(center + 0.5f * duty, per, cmp_min);
}

float dcd_pwm_center(uint32_t stk, uint32_t n, uint32_t k)
{
    float c;
    if (stk) return (k == 0u) ? 0.5f : 0.0f;
    if (n == 0u) n = 1u;
    c = 0.5f + (float)k / (float)n;
    return (c >= 1.0f) ? c - 1.0f : c;
}
