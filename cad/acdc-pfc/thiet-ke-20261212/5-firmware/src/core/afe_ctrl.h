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
    float p_cmd;            /* W: lenh cong suat tac dung, duong = luoi -> bus (chi dung khi pq_on) */
    float q_cmd;            /* var: lenh cong suat phan khang, duong = phat ra luoi (dung o ca hai ung dung) */
    uint32_t pq_on;         /* 1 = ung dung P/Q dang chay: bo vong ap bus, bam p_cmd */
    /* trang thai */
    float vref;             /* gia tri dat dang chay theo doc */
    float xv;               /* tich phan vong ap [W] */
    float xid, xiq;         /* tich phan vong dong [V] */
    float rd1, rd2, rq1, rq2;   /* bo cong huong bac 6 */
    float pl_ff;            /* cong suat bu tai sau gioi han doc [W] */
    float pl_lp;            /* cong suat tai loc 0.5 ms [W] (tac vu cham do doc tu day) */
    float pl_ffl;           /* cong suat bu tai sau loc ff_tau [W] */
    float pl_droop;         /* cong suat tai loc droop_tau [W], dung cho droop */
    /* nguon doi chieu thu hai cho Hall DC: cong suat ra cong DC uoc luong = P luoi vao - dE/dt cua tu bus */
    float obs_e, obs_pac;   /* nang luong tu bus [J] va cong suat luoi vao [W], loc obs_tau */
    float obs_hall;         /* cong suat Hall DC loc cung obs_tau [W] */
    float pl_obs;           /* W: uoc luong (khong dung Hall) */
    float pl_hall;          /* W: Hall DC tho loc 0.5 ms - bao ve qua dong DC LUON dung gia tri nay */
    uint32_t obs_t, obs_cnt;
    uint32_t hall_bad;      /* 1 = Hall DC khong khop uoc luong: bu tai + droop chuyen sang dung pl_obs. Chot toi khi tat xung */
    float vref_eff;         /* V: gia tri dat sau droop */
    float p_r, q_r;         /* lenh P, Q sau doc */
    uint32_t pq_lim;        /* 1 = lenh P dang bi bop boi cua so ap bus */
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
