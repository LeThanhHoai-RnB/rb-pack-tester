/* dcd_ctrl.h - vong dieu khien (ngat 32 kHz):
 *   lenh tram (ISet co dau, VSet, PSet, Mode) -> dich dong (CC / CP) -> chon nho nhat voi gioi han dong, cong suat, ap (CV)
 *   -> gioi han doc cong suat -> PI dong tung cuon cam + bu thuan ap tu ra -> duty.
 *   STK: hai bo mang CUNG mot dong pack; them vong chia ap hai nua tu ra, va dung do lech ap ra de can bang diem giua M.
 *   PAR: lenh chia deu cho n nhanh.
 * Quy uoc dau: dong / cong suat DUONG = tu bus sang pack (sac). */
#ifndef DCD_CTRL_H
#define DCD_CTRL_H

#include "dcd_types.h"
#include "dcd_params.h"

typedef struct {
    /* ---- lenh: tac vu cham ghi, ngat doc (moi bien 1 tu 32 bit) ---- */
    float i_set;            /* A co dau: dich dong (CC / CV) hoac tran |dong| (CP) */
    float v_set;            /* V: dich CV cua chieu dang chay (0 = chi dung cua so Lim) */
    float p_set;            /* W: CP = dich cong suat co dau; CC / CV = tran |cong suat| */
    uint32_t cp_mode;       /* 1 = Mode CP */
    float v_lim_max, v_lim_min;   /* V: cua so ap pack cua tram (ban tin Lim) */
    float i_lim_chg, i_lim_dis;   /* A >= 0: da nhan giam theo nhiet + theo ap bus */
    float slew_w;           /* W/s: doc cong suat dang ap dung */
    uint32_t zero_req;      /* 1 = ep lenh ve 0 (theo doc) */
    uint32_t vmatch;        /* 1 = dieu khien ap tu ra toi v_tgt bang dong nho (KP mo): khop ap truoc khi dong / xa tu ve bus */
    float v_tgt;            /* V */

    /* ---- trang thai ---- */
    float i_cmd;            /* A: sau chon nho nhat, truoc gioi han doc */
    float i_ref;            /* A: lenh dong pack sau gioi han doc */
    float xv_c, xv_d;       /* tich phan khau gioi han ap chieu sac / chieu xa */
    float xi[DCD_NPH_MAX];  /* tich phan PI dong */
    float duty[DCD_NPH_MAX];
    float vbf[2];           /* ap nua bus tren / duoi, loc vb_tau (~1 ms): dung de chia ra do rong xung */
    float vp_f;             /* ap pack loc vlim_tau: dau vao khau gioi han ap */
    float vff[2];           /* ap tu ra da loc lam bu thuan (STK: vo1, vo2; PAR: vout o [0]) */
    float dv_tgt;           /* V: dich lech vo1 - vo2 (STK) */
    float di_bal;           /* A: lech lenh dong giua hai bo (STK) */
    float i_trim;           /* A: hieu chinh cham theo cam bien dong pack */
    float i_ref_prev;       /* A: lenh dong mau truoc (bu thuan L x dI/dt) */
    float v_mod_f;          /* V: ap ra theo mo hinh duty x Vbus, loc 5 ms (kiem cam bien ap) */
    float vout_f;           /* V: ap ra do, loc 5 ms */
    float p_out;            /* W: cong suat ra pack, loc 1 ms */
    float p_bus;            /* W: cong suat lay tu bus, loc 1 ms (tong duty x dong x ap nua bus) - so doi chieu D-10 */
    uint32_t lim;           /* DCD_LIM_* */
    uint32_t sat_d;         /* 1 = duty dang cham kep */
} dcd_ctrl_t;

void dcd_ctrl_init(dcd_ctrl_t *c, const dcd_params_t *p);
/* goi 1 lan ngay truoc khi bat xung: dat lai tich phan de khong giat */
void dcd_ctrl_start(dcd_ctrl_t *c, const dcd_params_t *p, const dcd_meas_t *m);
void dcd_ctrl_step(dcd_ctrl_t *c, const dcd_params_t *p, const dcd_meas_t *m, float *duty);
/* phan chay ca khi khoa xung (loc, cong suat) */
void dcd_ctrl_idle(dcd_ctrl_t *c, const dcd_params_t *p, const dcd_meas_t *m);

#endif
