/* dcd_meas.c */
#include <math.h>
#include "dcd_meas.h"
#include "../board/board_scaling.h"

static const int ich[5] = { DCD_ADC_IL1, DCD_ADC_IL2, DCD_ADC_IL3, DCD_ADC_IL4, DCD_ADC_IPACK };

void dcd_scale_default(dcd_scale_t *s)
{
    int i;
    for (i = 0; i < DCD_ADC_FAST_N; i++) { s->cal[i] = 1.0f; s->cal_acc[i] = 0.0f; s->offset[i] = BRD_OFS_UNIPOLAR; }
    for (i = DCD_ADC_IL1; i <= DCD_ADC_IL4; i++) { s->gain[i] = BRD_K_IL; s->offset[i] = BRD_OFS_BIPOLAR; }
    s->gain[DCD_ADC_IPACK] = BRD_K_IPACK; s->offset[DCD_ADC_IPACK] = BRD_OFS_BIPOLAR;
    s->gain[DCD_ADC_VBP] = s->gain[DCD_ADC_VBN] = BRD_K_VHALF;
    s->gain[DCD_ADC_VO1] = s->gain[DCD_ADC_VO2] = BRD_K_VO;
    s->gain[DCD_ADC_VPACK] = BRD_K_VPACK; s->offset[DCD_ADC_VPACK] = BRD_OFS_BIPOLAR;
    s->gain[DCD_ADC_VBIN] = BRD_K_VBIN;
    s->cal_n = 0u; s->cal_target = 0u; s->cal_busy = 0u; s->cal_done = 0u; s->cal_fail = 0u;
    s->n_ph = DCD_NPH_MAX; s->topo = DCD_TOPO_STK; s->ipack_fitted = 1u; s->vbin_fitted = 0u;
    s->cal_tol = 40.0f;             /* +-40 buoc ~ +-6.4 A: lech hon la mach do hong */
}

void dcd_meas_cal_start(dcd_scale_t *s, uint32_t n_samples)
{
    int i;
    for (i = 0; i < DCD_ADC_FAST_N; i++) s->cal_acc[i] = 0.0f;
    s->cal_n = 0u; s->cal_target = n_samples; s->cal_done = 0u; s->cal_fail = 0u; s->cal_busy = 1u;
}

static int ch_used(const dcd_scale_t *s, int i)
{
    if (i < 4) return (uint32_t)i < s->n_ph;
    return s->ipack_fitted != 0u;
}

/* Goi trong ngat. Chuan offset chi chay khi khoa xung va contactor mo (dong chac chan = 0). */
void dcd_meas_convert(dcd_scale_t *s, const uint16_t *adc, dcd_meas_t *m)
{
    float x[DCD_ADC_FAST_N], sum = 0.0f;
    int i;

    if (s->cal_busy) {
        for (i = 0; i < 5; i++) s->cal_acc[ich[i]] += (float)adc[ich[i]];
        if (++s->cal_n >= s->cal_target) {
            for (i = 0; i < 5; i++) {
                float o;
                if (!ch_used(s, i)) continue;
                o = s->cal_acc[ich[i]] / (float)s->cal_n;
                if (dcd_absf(o - BRD_OFS_BIPOLAR) > s->cal_tol) s->cal_fail = 1u;
                else s->offset[ich[i]] = o;
            }
            s->cal_busy = 0u; s->cal_done = 1u;
        }
    }
    for (i = 0; i < DCD_ADC_FAST_N; i++)
        x[i] = ((float)adc[i] - s->offset[i]) * s->gain[i] * s->cal[i];

    for (i = 0; i < (int)DCD_NPH_MAX; i++) {
        m->il[i] = ((uint32_t)i < s->n_ph) ? x[DCD_ADC_IL1 + i] : 0.0f;
        sum += m->il[i];
    }
    m->v1 = x[DCD_ADC_VBP]; m->v2 = x[DCD_ADC_VBN];
    m->vo1 = x[DCD_ADC_VO1];
    if (s->topo == DCD_TOPO_STK) { m->vo2 = x[DCD_ADC_VO2]; m->i_out = 0.5f * sum; }
    else { m->vo2 = 0.0f; m->i_out = sum; }
    m->vout = m->vo1 + m->vo2;
    m->vpack = x[DCD_ADC_VPACK];
    m->ipack = s->ipack_fitted ? x[DCD_ADC_IPACK] : m->i_out;
    m->vbin = s->vbin_fitted ? x[DCD_ADC_VBIN] : 0.0f;
}

float dcd_ntc_degc(uint16_t adc)
{
    float r, t;
    if (adc < 40u) return -100.0f;          /* chap ve AGND */
    if (adc > 4055u) return 300.0f;         /* ho mach */
    r = BRD_NTC_RPULL * (float)adc / (BRD_ADC_FS - (float)adc);
    t = 1.0f / (1.0f / 298.15f + logf(r / BRD_NTC_R25) / BRD_NTC_B);
    return t - 273.15f;
}
