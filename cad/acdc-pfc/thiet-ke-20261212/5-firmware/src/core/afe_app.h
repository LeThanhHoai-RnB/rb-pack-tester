/* afe_app.h - doi tuong ung dung: gom do luong, PLL, dieu khien, bao ve, trinh tu, CAN.
 * Lop phan cung chi goi 4 ham: afe_app_init, afe_app_fast (ngat 32 kHz), afe_app_slow (1 kHz, vong chinh), afe_can_rx.
 *
 * Chia se du lieu giua ngat va vong chinh: moi bien chi co MOT ben ghi, va la 1 tu 32 bit (ghi/doc nguyen tu tren Cortex-M4).
 *   fault_fast  : chi ngat ghi          fault_slow : chi vong chinh ghi
 *   pwm_req, ai_enable, grid_prot_on, hw_trip_en, lenh dieu khien: vong chinh ghi, ngat doc
 *   clear_fast_req: vong chinh dat 1, ngat xoa loi roi dat lai 0 */
#ifndef AFE_APP_H
#define AFE_APP_H

#include "afe_types.h"
#include "afe_params.h"
#include "afe_meas.h"
#include "afe_pll.h"
#include "afe_ctrl.h"
#include "afe_nvm.h"

#define AFE_FW_VER_MAJOR   0u
#define AFE_FW_VER_MINOR   1u
#define AFE_CAN_PROTO_VER  2u   /* 2: K6Cmd dao nghia (1 = dang xa), K1Aux la uoc luong (phuong an dong cat B, 13/12/2026) */
#define AFE_LOG_N          16u
#define AFE_FHIST_N        128u

/* ---- giao tiep voi lop phan cung ---- */
typedef struct {
    uint16_t adc[12];           /* [0..9] theo AFE_ADC_*, [10..11] du tru */
    uint32_t hw_trip;           /* 1 = chot cung dang cat (PWM_EN_OUTER = 0) */
} afe_fast_in_t;

typedef struct {
    float duty[3];              /* -1..+1 */
    uint32_t pwm_enable;        /* 0 = moi ngo ra HRTIM ve muc khong tich cuc */
} afe_fast_out_t;

typedef struct {
    uint16_t adc_ntc[4];        /* [0..2] NTC1..3 */
    uint32_t din;               /* AFE_DI_* */
    uint32_t addr;              /* dia chi DIP 0..15 (0 = chua dat) */
    float fan_rpm;
} afe_slow_in_t;

typedef struct {
    uint32_t dout;              /* AFE_DO_* */
    float fan_duty;             /* 0..1 */
    uint32_t wdg_kick;          /* 1 = duoc phep nap lai watchdog */
} afe_slow_out_t;

typedef struct {
    uint32_t id;
    uint32_t dlc;
    uint8_t data[8];
} afe_can_frame_t;

/* ---- bao ve ---- */
typedef struct {
    /* dem trong ngat */
    uint32_t c_oc, c_ov, c_vgov, c_jump;
    uint32_t fast_since_slow;
    float i_abs_max;            /* max |i pha| cua mau hien tai */
    float i_win_max;            /* ngat ghi max; tac vu 1 ms doc roi xoa */
    float i_pk_hold;            /* dinh dong lon nhat ke tu lan xoa (de bao cao) */
    /* dem ms trong tac vu cham */
    uint32_t t_gov, t_guv, t_govf, t_guvf, t_gof, t_guf, t_unb, t_ploss, t_seq, t_unlock;
    uint32_t t_rocof, t_buv, t_np, t_ovl, t_idc, t_ot, t_ntc, t_fan, t_k1, t_kdc, t_isr;
    uint32_t t_grid_ok;
    uint32_t fast_count_prev;
    float f_hist[AFE_FHIST_N];
    uint32_t f_idx;
    float pl_hist[4];
    uint32_t t_slew_warn;
    float pdc_f, pac_f;         /* cong suat Hall DC / cong suat luoi, loc 50 ms (giam sat bu tai) */
    uint32_t t_ff; uint8_t ff_lost;
    /* ket qua */
    uint32_t grid_viol;         /* bitmap ma loi luoi dang vi pham (da qua thoi gian tre) */
    uint32_t grid_ok;           /* 1 = du dieu kien khoi dong */
    uint32_t pll_lock;
    float vrms_avg, vrms_max, vrms_min, irms_max;
    float unbal_pct, rocof;
    float temp[3], temp_max;
    float derate;               /* 0.5..1 */
    uint32_t warn;              /* chi tac vu cham ghi */
    uint32_t hw_guess;          /* chi ngat ghi: suy doan nguyen nhan chot cung (AFE_W_HW_TRIP_GUESS_*) */
    uint32_t hw_cause;          /* chi tac vu cham ghi: nguyen nhan doc tu chan bao loi luc chot cat (bit canh bao 7, 8, 13..15) */
} afe_prot_t;

/* ---- trinh tu ---- */
typedef struct {
    uint32_t state;             /* afe_state_t */
    uint32_t t_state;           /* ms tu luc vao trang thai */
    uint32_t phase;             /* buoc con */
    uint32_t t_phase;
    uint32_t dout;
    uint32_t ready;             /* 1 = tang DC/DC duoc phep mang tai */
    uint32_t t_ok;
    uint32_t t_restart;         /* ms tu lan nap/xa gan nhat */
    uint32_t join_live;         /* 1 = luc het BUS_RAMP bus DC chung da co dien (vao bus dang chay) */
    uint32_t state_at_fault;
    uint32_t dis_on;            /* 1 = dang xa (K6 dang hut) */
    uint32_t k1_est;            /* uoc luong trang thai K1 khi khong co tiep diem phu: 1 = dong */
    uint32_t k1_tmr;
    uint32_t k1_off_ms;         /* ms tu luc lenh K1 ha (bao hoa) */
    float    i_win;             /* dinh |dong pha| trong 1 ms vua qua (lay tu ngat) */
    uint32_t dis_ms;            /* ms trong cua so kiem xa hien tai */
    float    dis_v0;            /* ap bus dau cua so */
    uint32_t dis_hold;          /* 1 = da ngat dien tro xa vi bus dang bi nuoi (giu toi khi xoa loi) */
    uint32_t dis_fail_n;        /* so lan thu xa lien tiep ma bus khong tut; >= discharge_try_max: xoa loi khong mo lai dis_hold */
    uint32_t dis_cool_ms;       /* ms ke tu lan thu hong cuoi cung */
} afe_seq_t;

/* ---- CAN ---- */
typedef struct {
    uint32_t run_cmd;           /* lenh hien hanh */
    uint32_t clear_req;         /* da thay suon len cua FaultReset, cho trinh tu xu ly */
    uint32_t reset_bit_prev;
    uint32_t mode;
    float vset;                 /* V */
    float p_lim_rect, p_lim_regen;   /* W */
    float p_set, q_set;         /* lenh PQCmd: W (duong = luoi -> bus), var (duong = phat ra luoi) */
    uint32_t pq_age_ms;
    uint32_t par_rsp_pending;   /* co tra loi kenh tham so cho gui */
    uint8_t par_rsp[8];
    uint32_t alive_prev;
    uint32_t rx_seen;           /* da tung nhan lenh hop le */
    uint32_t rx_age_ms;
    uint32_t alive_tx;
    uint32_t t_tx;
    uint32_t fault_sent;
    uint32_t diag_sent;
} afe_can_t;

typedef struct {
    uint32_t t_ms;
    uint16_t code, state;
    float vdc, ipk, vg, f;
} afe_log_entry_t;

typedef struct afe_app_s {
    afe_params_t par;
    afe_scale_t  scale;
    afe_meas_t   m;
    afe_pll_t    pll;
    afe_ctrl_t   ctrl;
    afe_prot_t   prot;
    afe_seq_t    seq;
    afe_can_t    can;
    afe_nvm_t    nvm;

    volatile uint32_t fault_fast;
    volatile uint32_t fault_slow;
    volatile uint32_t clear_fast_req;
    volatile uint32_t pwm_req;
    volatile uint32_t pwm_on;
    volatile uint32_t ai_enable;
    volatile uint32_t grid_prot_on;
    volatile uint32_t hw_trip_en;
    volatile uint32_t hw_trip_now;
    volatile uint32_t fast_count;

    uint32_t t_ms;
    uint32_t addr;
    uint32_t din;
    uint32_t first_fault;
    uint32_t fault_count;
    uint32_t faults_logged;
    afe_log_entry_t log[AFE_LOG_N];
    uint32_t log_idx;
    float fan_duty;
} afe_app_t;

void afe_app_init(afe_app_t *a);
void afe_app_fast(afe_app_t *a, const afe_fast_in_t *in, afe_fast_out_t *out);
void afe_app_slow(afe_app_t *a, const afe_slow_in_t *in, afe_slow_out_t *out);
static inline uint32_t afe_app_faults(const afe_app_t *a) { return a->fault_fast | a->fault_slow; }

/* bao ve (afe_prot.c) */
void afe_prot_init(afe_app_t *a);
void afe_prot_fast(afe_app_t *a);
void afe_prot_slow(afe_app_t *a, const afe_slow_in_t *in);
float afe_prot_iq_antiisland(const afe_app_t *a);

/* trinh tu (afe_seq.c) */
void afe_seq_init(afe_app_t *a);
void afe_seq_step(afe_app_t *a, const afe_slow_in_t *in);

/* CAN (afe_can.c) */
void afe_can_init(afe_app_t *a);
void afe_can_rx(afe_app_t *a, const afe_can_frame_t *f);
/* goi moi ms; tra so ban tin da ghi vao out[] (toi da max) */
uint32_t afe_can_tx(afe_app_t *a, afe_can_frame_t *out, uint32_t max);

#endif
