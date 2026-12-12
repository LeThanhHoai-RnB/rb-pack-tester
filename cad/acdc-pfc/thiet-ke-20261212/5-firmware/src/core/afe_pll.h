/* afe_pll.h - SRF-PLL va cac phep do luoi chay trong ngat 32 kHz (RMS theo chu ky, thu tu pha, thanh phan thu tu nghich). */
#ifndef AFE_PLL_H
#define AFE_PLL_H

#include "afe_types.h"
#include "afe_params.h"

typedef struct {
    /* PLL */
    float th;               /* goc tai thoi diem lay mau KE TIEP (da tien 1 buoc) */
    float w;                /* rad/s */
    float x;                /* tich phan */
    float cos_th, sin_th;   /* cos/sin cua goc tai thoi diem lay mau HIEN TAI */
    float vd, vq;
    float vdf, vqf;         /* loc ~260 Hz: tin hieu bu ap luoi */
    float vdn;              /* loc 20 ms: dung doi cong suat -> dong */
    float f_hz;             /* tan so loc 10 ms */
    float vq_lp;            /* loc 5 ms: xet khoa pha */
    float jump_rad;         /* sai goc tuc thoi (xap xi vq/vd) */
    /* thu tu pha */
    float al_prev, be_prev;
    float seq_lp;           /* > 0: thu tu thuan */
    /* thu tu nghich (gon 100 Hz trong khung dq) */
    float vd_lp, vq_lp2, neg2_lp;
    /* RMS theo chu ky luoi */
    float acc_v[3], acc_i[3];
    uint32_t acc_n;
    float vrms[3], irms[3];
    uint32_t rms_seq;       /* tang 1 moi khi co ket qua moi */
} afe_pll_t;

void afe_pll_init(afe_pll_t *s, const afe_params_t *p);
void afe_pll_step(afe_pll_t *s, const afe_params_t *p, const afe_meas_t *m);

#endif
