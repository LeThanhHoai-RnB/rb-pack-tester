/* afe_meas.c */
#include <math.h>
#include "afe_meas.h"
#include "../board/board_scaling.h"

void afe_scale_default(afe_scale_t *s)
{
    int i;
    for (i = 0; i < AFE_ADC_FAST_N; i++) { s->cal[i] = 1.0f; s->cal_acc[i] = 0.0f; }
    s->gain[AFE_ADC_IA] = s->gain[AFE_ADC_IB] = s->gain[AFE_ADC_IC] = BRD_K_I * BRD_SIGN_IAC;
    s->gain[AFE_ADC_IDC] = BRD_K_I * BRD_SIGN_IDC;
    s->gain[AFE_ADC_VGA] = s->gain[AFE_ADC_VGB] = s->gain[AFE_ADC_VGC] = BRD_K_VG;
    s->gain[AFE_ADC_VDCP] = s->gain[AFE_ADC_VDCN] = BRD_K_VHALF;
    s->gain[AFE_ADC_VOUT] = BRD_K_VOUT;

    s->offset[AFE_ADC_IA] = s->offset[AFE_ADC_IB] = s->offset[AFE_ADC_IC] = BRD_OFS_BIPOLAR;
    s->offset[AFE_ADC_IDC] = BRD_OFS_BIPOLAR;
    s->offset[AFE_ADC_VGA] = s->offset[AFE_ADC_VGB] = s->offset[AFE_ADC_VGC] = BRD_OFS_BIPOLAR;
    s->offset[AFE_ADC_VDCP] = s->offset[AFE_ADC_VDCN] = BRD_OFS_UNIPOLAR;
    s->offset[AFE_ADC_VOUT] = BRD_OFS_UNIPOLAR;

    s->vg_ofs_alpha = AFE_TC / 2.0f;        /* hang so thoi gian 2 s */
    s->cal_n = 0u; s->cal_target = 0u; s->cal_busy = 0u; s->cal_done = 0u; s->cal_fail = 0u;
    s->cal_tol = 100.0f;                    /* +-100 buoc = +-32 A: lech hon la mach do hong */
}

void afe_meas_cal_start(afe_scale_t *s, uint32_t n_samples)
{
    int i;
    for (i = 0; i < AFE_ADC_FAST_N; i++) s->cal_acc[i] = 0.0f;
    s->cal_n = 0u; s->cal_target = n_samples; s->cal_done = 0u; s->cal_fail = 0u; s->cal_busy = 1u;
}

/* Goi trong ngat 32 kHz. Chuan offset chi chay khi khoa xung va K1/K3 mo (dong chac chan = 0). */
void afe_meas_convert(afe_scale_t *s, const uint16_t *adc, afe_meas_t *m)
{
    static const int ich[4] = { AFE_ADC_IA, AFE_ADC_IB, AFE_ADC_IC, AFE_ADC_IDC };
    float x[AFE_ADC_FAST_N];
    int i;

    if (s->cal_busy) {
        for (i = 0; i < 4; i++) s->cal_acc[ich[i]] += (float)adc[ich[i]];
        if (++s->cal_n >= s->cal_target) {
            for (i = 0; i < 4; i++) {
                float o = s->cal_acc[ich[i]] / (float)s->cal_n;
                if (afe_absf(o - BRD_OFS_BIPOLAR) > s->cal_tol) s->cal_fail = 1u;
                else s->offset[ich[i]] = o;
            }
            s->cal_busy = 0u; s->cal_done = 1u;
        }
    }
    /* offset ap luoi: bam cham gia tri trung binh */
    for (i = AFE_ADC_VGA; i <= AFE_ADC_VGC; i++)
        s->offset[i] += ((float)adc[i] - s->offset[i]) * s->vg_ofs_alpha;

    for (i = 0; i < AFE_ADC_FAST_N; i++)
        x[i] = ((float)adc[i] - s->offset[i]) * s->gain[i] * s->cal[i];

    m->ia = x[AFE_ADC_IA]; m->ib = x[AFE_ADC_IB]; m->ic = x[AFE_ADC_IC];
    m->vga = x[AFE_ADC_VGA]; m->vgb = x[AFE_ADC_VGB]; m->vgc = x[AFE_ADC_VGC];
    m->v1 = x[AFE_ADC_VDCP]; m->v2 = x[AFE_ADC_VDCN];
    m->idc = x[AFE_ADC_IDC]; m->vout = x[AFE_ADC_VOUT];
}

float afe_ntc_degc(uint16_t adc)
{
    float r, t;
    if (adc < 40u) return -100.0f;          /* chap ve AGND */
    if (adc > 4055u) return 300.0f;         /* ho mach */
    r = BRD_NTC_RPULL * (float)adc / (BRD_ADC_FS - (float)adc);
    t = 1.0f / (1.0f / 298.15f + logf(r / BRD_NTC_R25) / BRD_NTC_B);
    return t - 273.15f;
}
