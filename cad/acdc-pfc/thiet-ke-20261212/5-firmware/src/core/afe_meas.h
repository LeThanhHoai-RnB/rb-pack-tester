/* afe_meas.h - doi ADC tho sang don vi SI, chuan offset, nhiet do NTC. */
#ifndef AFE_MEAS_H
#define AFE_MEAS_H

#include "afe_types.h"

typedef struct {
    float gain[AFE_ADC_FAST_N];     /* SI / buoc ADC, da gom dau */
    float offset[AFE_ADC_FAST_N];   /* buoc ADC */
    float cal[AFE_ADC_FAST_N];      /* he so hieu chuan tung kenh (mac dinh 1) */
    float vg_ofs_alpha;             /* loc bam offset kenh ap luoi (luoi khong co thanh phan DC) */
    /* chuan offset dong luc INIT */
    float cal_acc[AFE_ADC_FAST_N];
    uint32_t cal_n;
    uint32_t cal_target;
    uint32_t cal_busy;
    uint32_t cal_done;
    uint32_t cal_fail;
    float cal_tol;                  /* buoc ADC: offset dong lech khoi danh nghia qua muc nay -> loi tu kiem */
} afe_scale_t;

void afe_scale_default(afe_scale_t *s);
void afe_meas_convert(afe_scale_t *s, const uint16_t *adc, afe_meas_t *m);
void afe_meas_cal_start(afe_scale_t *s, uint32_t n_samples);
float afe_ntc_degc(uint16_t adc);       /* tra -100 neu chap, +300 neu ho */

#endif
