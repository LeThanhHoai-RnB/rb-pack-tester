/* dcd_app.h - doi tuong ung dung: do luong, dieu khien, bao ve, trinh tu, CAN.
 * Lop phan cung chi goi: dcd_app_init, dcd_app_fast (ngat 32 kHz), dcd_app_slow (1 kHz, vong chinh), dcd_can_rx, dcd_can_tx.
 *
 * Chia se du lieu giua ngat va vong chinh (nhu bo AC->DC): moi bien chi co MOT ben ghi, va la 1 tu 32 bit.
 *   fault_fast : chi ngat ghi            fault_slow : chi vong chinh ghi
 *   pwm_req, hw_trip_en, kp_closed, lenh trong ctrl (i_set, ...): vong chinh ghi, ngat doc
 *   clear_fast_req: vong chinh dat 1, ngat xoa loi roi dat lai 0 */
#ifndef DCD_APP_H
#define DCD_APP_H

#include "dcd_types.h"
#include "dcd_params.h"
#include "dcd_meas.h"
#include "dcd_ctrl.h"

#define DCD_FW_VER_MAJOR   0u
#define DCD_FW_VER_MINOR   1u
#define DCD_CAN_PROTO_VER  1u
#define DCD_LOG_N          16u
#define DCD_ACDC_N         16u      /* dia chi mo-dun AC->DC 1..15 */

/* ---- giao tiep voi lop phan cung ---- */
typedef struct {
    uint16_t adc[12];           /* [0..10] theo DCD_ADC_*, con lai du tru */
    uint32_t hw_trip;           /* 1 = chot cung dang cat */
} dcd_fast_in_t;

typedef struct {
    float duty[DCD_NPH_MAX];    /* 0..1: ti le dan cua van "noi nguon" cua moi bo / nhanh (STK: [0] = bo A, [1] = bo B) */
    uint32_t pwm_enable;        /* 0 = moi ngo ra ve muc khong tich cuc */
} dcd_fast_out_t;

typedef struct {
    uint16_t adc_ntc[4];
    uint32_t din;               /* DCD_DI_* */
    uint32_t addr;              /* dia chi kenh 1..15 (0 = chua dat) */
    float fan_rpm;
} dcd_slow_in_t;

typedef struct {
    uint32_t dout;              /* DCD_DO_* */
    float fan_duty;
    uint32_t wdg_kick;
    float vo_trip;          /* V moi nua tu ra: nguong cho bo so sanh trong chip (F-27); 0 = tat */
} dcd_slow_out_t;

typedef struct {
    uint32_t id;
    uint32_t dlc;
    uint8_t data[8];
} dcd_can_frame_t;

/* ---- bao ve ---- */
typedef struct {
    /* dem trong ngat */
    uint32_t c_oc, c_ooc, c_bov, c_pov, c_bm, c_sh, c_open, kp_conf, t_drop, c_si, c_sib, c_off, c_ino;
    float vout_s;               /* ap ngo ra loc cham (phat hien ngan mach) */
    float di_f;                 /* lech dong cuon cam - cam bien dong pack, loc */
    float dab_f;                /* STK: lech iLA - iLB, loc */
    float i_win_max;            /* ngat ghi max |dong|; tac vu 1 ms doc roi xoa */
    float i_pk_hold;
    /* dem ms trong tac vu cham */
    uint32_t t_pov, t_puv, t_buv, t_np, t_sv, t_svm, t_sbus, t_phi, t_ovl, t_ot, t_ntc, t_fan, t_kp, t_kn, t_isr, t_rev, t_kb, t_os, t_nordy, t_sbt, t_trim, t_lim, t_ilock, t_share;
    uint32_t fast_count_prev;
    float il_f[DCD_NPH_MAX];    /* dong pha loc 20 ms */
    float ipack_f;              /* dong pack loc 20 ms */
    float ipack_f2;             /* dong pack loc 2 ms (bao len CAN 20 ms) */
    float fan_rpm;
    float vbus_f;               /* ap bus loc 2 ms */
    float temp[3], temp_max;
    float derate;               /* 0..1: theo nhiet (derate_t) va mat quat (Q2-4) */
    float derate_t;
    float bus_k_chg, bus_k_dis; /* 0..1 theo ap bus */
    uint32_t warn;              /* chi tac vu cham ghi */
    uint32_t hw_cause;
    uint32_t soft_pend;         /* loi khong khan cap dang cho ha doc xong (chi tac vu cham ghi) */
    uint32_t lockout;           /* loi cam chay lai (F-03 / F-10 / F-12): FaultReset khong xoa; mat khi tat nguon dieu khien */
} dcd_prot_t;

/* ---- trinh tu ---- */
typedef struct {
    uint32_t state, t_state, phase, t_phase;
    uint32_t dout;
    uint32_t ready;             /* 1 = dang RUN, nhan lenh dong */
    uint32_t t_ok;
    uint32_t t_restart;
    uint32_t state_at_fault;
    uint32_t pmode;             /* kieu tien nap chot luc vao PRECHG_PACK: 0 = khop ap, 1 = pack tu tien nap */
    uint32_t open_loaded_cnt;   /* so lan mo KP khi dong chua ve 0 (tuoi tho tiep diem) */
    float i_win;                /* dinh |dong| trong 1 ms vua qua */
    uint32_t t_iok;
    uint32_t t_soft;            /* ms da ha doc vi loi khong khan cap */
    uint32_t t_kb_off;          /* ms tu khi KB va KBP cung lenh mo */
    uint32_t t_dis;             /* ms dien tro xa tu vao da dong */
    float v_dis0;               /* ap tu vao luc bat dau xa */
    uint32_t dis_block;         /* 1 = da thu xa ma ap khong giam (KB dinh): cam xa */
} dcd_seq_t;

/* ---- mo-dun AC->DC nghe duoc tren CAN ---- */
typedef struct {
    uint32_t age_st, age_dg, age_meas;      /* ms tu ban tin Status / Diag / MeasDC gan nhat (bao hoa) */
    uint32_t ready, ff_lost;
    float slew_w;               /* W/s */
    float p_avail;              /* W */
    float vbus;                 /* V */
} dcd_acdc_t;

/* ---- CAN ---- */
typedef struct {
    uint32_t connect_cmd, run_cmd, mode, prechg_mode;
    uint32_t clear_req, reset_bit_prev, eclr_req, eclr_bit_prev;
    float i_set, v_set, p_set;  /* A co dau, V, W co dau */
    float lim_vmax, lim_vmin, lim_ichg, lim_idis;
    uint32_t lim_seen, lim_age_ms;
    uint32_t alive_prev, rx_seen, rx_age_ms;
    uint32_t alive_tx, t_tx, fault_sent, warn_sent, diag_sent;
    dcd_acdc_t acdc[DCD_ACDC_N];
    uint32_t n_ready;           /* so mo-dun AC->DC dang Ready va con tuoi */
    uint32_t ff_lost_any, diag_lost_any;
    float p_avail_sum;
    float vbus_acdc;            /* V: trung binh ap bus cac mo-dun Ready bao (0 = chua co) */
    float peer_i;               /* A: dong pack kenh ghep song song (par_peer) bao */
    uint32_t peer_age_ms;
} dcd_can_t;

typedef struct {
    uint32_t t_ms;
    uint16_t code, state;
    float vpack, vbus, ipk, iref;
} dcd_log_entry_t;

typedef struct dcd_app_s {
    dcd_params_t par;
    dcd_scale_t  scale;
    dcd_meas_t   m;
    dcd_ctrl_t   ctrl;
    dcd_prot_t   prot;
    dcd_seq_t    seq;
    dcd_can_t    can;

    volatile uint32_t fault_fast;
    volatile uint32_t fault_slow;
    volatile uint32_t clear_fast_req;
    volatile uint32_t pwm_req;
    volatile uint32_t pwm_on;
    volatile uint32_t hw_trip_en;
    volatile uint32_t hw_trip_now;
    volatile uint32_t kp_closed;        /* 1 = ca KP+ va KP- dang lenh dong hoac tiep diem phu bao dong (pack co the dang noi) */
    volatile uint32_t fast_count;

    uint32_t t_ms;
    uint32_t addr;
    uint32_t din;
    uint32_t first_fault;
    uint32_t fault_count;
    uint32_t faults_logged;
    dcd_log_entry_t log[DCD_LOG_N];
    uint32_t log_idx;
    float fan_duty;
    double ah_chg, ah_dis, wh_chg, wh_dis;   /* tich luy tu lan xoa gan nhat (tac vu cham) */
} dcd_app_t;

void dcd_app_init(dcd_app_t *a);
void dcd_app_fast(dcd_app_t *a, const dcd_fast_in_t *in, dcd_fast_out_t *out);
void dcd_app_slow(dcd_app_t *a, const dcd_slow_in_t *in, dcd_slow_out_t *out);
static inline uint32_t dcd_app_faults(const dcd_app_t *a) { return a->fault_fast | a->fault_slow; }

/* bao ve (dcd_prot.c) */
void dcd_prot_init(dcd_app_t *a);
void dcd_prot_fast(dcd_app_t *a);
void dcd_prot_slow(dcd_app_t *a, const dcd_slow_in_t *in);
void dcd_prot_clear_slow(dcd_app_t *a);

/* trinh tu (dcd_seq.c) */
void dcd_seq_init(dcd_app_t *a);
void dcd_seq_step(dcd_app_t *a, const dcd_slow_in_t *in);

/* CAN (dcd_can.c) */
void dcd_can_init(dcd_app_t *a);
void dcd_can_rx(dcd_app_t *a, const dcd_can_frame_t *f);
void dcd_can_slow(dcd_app_t *a);      /* tuoi ban tin, tong hop cac mo-dun AC->DC; goi moi ms truoc bao ve */
uint32_t dcd_can_tx(dcd_app_t *a, dcd_can_frame_t *out, uint32_t max);

#endif
