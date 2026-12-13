/* afe_ctrl.h - vong ap bus (co bu tai), vong dong dq (PI + cong huong bac 6 + khu ghep + bu ap luoi),
 * can bang diem giua, dieu che 3 muc (bom thu tu khong min-max) va bu dead-time. Chay trong ngat 32 kHz. */
#ifndef AFE_CTRL_H
#define AFE_CTRL_H

#include "afe_types.h"
#include "afe_params.h"
#include "afe_pll.h"

typedef struct {
    /* lenh tu tac vu cham (ghi 1 tu 32 bit, doc trong ngat) */
    float vref_target;      /* V: gia tri dat ap bus */
    float id_lim_rect;      /* A >= 0: gioi han dong chieu chinh luu */
    float id_lim_regen;     /* A >= 0: gioi han dong chieu tra luoi */
    float iq_ext;           /* A: lenh dong phan khang ngoai (mac dinh 0) */
    /* trang thai */
    float vref;             /* gia tri dat dang chay theo doc */
    float xv;               /* tich phan vong ap [W] */
    float xid, xiq;         /* tich phan vong dong [V] */
    float rd1, rd2, rq1, rq2;   /* bo cong huong bac 6 */
    float pl_ff;            /* cong suat bu tai sau gioi han doc [W] */
    float pl_lp;            /* cong suat tai loc 0.5 ms [W] (tac vu cham do doc tu day) */
    float pl_ffl;           /* cong suat bu tai sau loc ff_tau [W] */
    float pl_droop;         /* cong suat tai loc droop_tau [W], dung cho droop */
    float vref_eff;         /* V: gia tri dat sau droop */
    /* ngo ra / quan sat */
    float id, iq, idref, iqref;
    float ud, uq;
    float p_ac;             /* W, duong = phat ra luoi */
    float q_ac;             /* var, duong = phat ra luoi */
    uint32_t sat_i;         /* 1 = dang cham gioi han dong */
    uint32_t sat_v;         /* 1 = dang cham gioi han ap dieu che */
} afe_ctrl_t;

void afe_ctrl_init(afe_ctrl_t *c, const afe_params_t *p);
/* goi dung luc bat xung: xoa tich phan, dat vref = ap bus dang co */
void afe_ctrl_start(afe_ctrl_t *c, const afe_params_t *p, const afe_meas_t *m);
/* 1 buoc dieu khien; duty[3] trong [-1, +1]: >0 dieu che nua tren (S1/S3), <0 dieu che nua duoi (S2/S4) */
void afe_ctrl_step(afe_ctrl_t *c, const afe_params_t *p, const afe_pll_t *pll, const afe_meas_t *m,
                   float iq_ai, float *duty);

#endif
