/* dcd_meas.h - doi ADC tho sang don vi SI, chuan offset dong, nhiet do NTC. */
#ifndef DCD_MEAS_H
#define DCD_MEAS_H

#include "dcd_types.h"

typedef struct {
    float gain[DCD_ADC_FAST_N];     /* SI / buoc ADC */
    float offset[DCD_ADC_FAST_N];   /* buoc ADC */
    float cal[DCD_ADC_FAST_N];      /* he so hieu chuan tung kenh (mac dinh 1) */
    float cal_acc[DCD_ADC_FAST_N];
    uint32_t cal_n, cal_target, cal_busy, cal_done, cal_fail;
    float cal_tol;                  /* buoc ADC */
    uint32_t n_ph, topo, ipack_fitted, vbin_fitted;   /* chep tu tham so: kenh khong lap thi khong chuan / khong doc */
} dcd_scale_t;

void dcd_scale_default(dcd_scale_t *s);
void dcd_meas_convert(dcd_scale_t *s, const uint16_t *adc, dcd_meas_t *m);
void dcd_meas_cal_start(dcd_scale_t *s, uint32_t n_samples);
float dcd_ntc_degc(uint16_t adc);   /* tra -100 neu chap, +300 neu ho */

#endif
