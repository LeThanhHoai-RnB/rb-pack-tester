/*
 * control_loop.h — Vòng điều khiển DC/DC hai chiều cho máy test pin. CLEAN-ROOM (Red-Blue).
 * CC/CV/CP đa tầng: min-select (chạy vòng NÀO đang giới hạn) + anti-windup.
 *
 * ⚠️ Đây là CẤU TRÚC điều khiển (firmware). Thiết kế công suất (topo, van, từ, nhiệt, cách ly
 *    HV, EMC) và TUNE gain là của team phần cứng/EE, trên thiết bị thật. Đừng chạy HV bằng
 *    gain mặc định ở đây.
 */
#ifndef RB_CONTROL_LOOP_H
#define RB_CONTROL_LOOP_H
#include <stdbool.h>

/* ---- PI với anti-windup ngoài (tách out/accum để min-select) ---- */
typedef struct {
    float kp, ki;
    float out_min, out_max;   /* giới hạn duty (0..1) */
    float integ;
} pi_t;

void  pi_init(pi_t *p, float kp, float ki, float out_min, float out_max);
float pi_out(const pi_t *p, float err);           /* kp*err + integ (clamp) — KHÔNG tích phân */
void  pi_accum(pi_t *p, float err, float dt);      /* cập nhật tích phân (clamp) */
void  pi_reset(pi_t *p);

/* ---- lệnh từ controller ---- */
typedef enum { DIR_CHARGE = 0, DIR_DISCHARGE = 1 } dcdc_dir_t;
typedef struct {
    dcdc_dir_t dir;
    float i_set;      /* dòng mục tiêu (A, dương) */
    float v_set;      /* áp mục tiêu / ngắt (V) */
    float p_set;      /* công suất mục tiêu (W); <=0 = không giới hạn P */
    float i_limit;    /* trần dòng cứng (A) */
    float v_limit;    /* trần áp cứng (V) */
    bool  enable;
} dcdc_cmd_t;

typedef struct {
    float kp_i, ki_i;   /* vòng dòng (CC) */
    float kp_v, ki_v;   /* vòng áp  (CV) */
    float kp_p, ki_p;   /* vòng công suất (CP) */
    float duty_min, duty_max;
} dcdc_gains_t;

typedef struct {
    pi_t cc, cv, cp;
    int  active;        /* 0=CC 1=CV 2=CP */
    float duty;
    bool  tripped;      /* vượt trần cứng -> duty=0 */
} dcdc_ctl_t;

void  dcdc_ctl_init(dcdc_ctl_t *c, const dcdc_gains_t *g);
void  dcdc_gains_default(dcdc_gains_t *g);   /* gain MẪU — PHẢI tune lại trên HW */

/* 1 bước điều khiển. v_meas/i_meas = đo thực; dt (s). Trả duty [0..1]. */
float dcdc_ctl_step(dcdc_ctl_t *c, const dcdc_cmd_t *cmd, float v_meas, float i_meas, float dt);

const char *dcdc_mode_name(int active);

#endif /* RB_CONTROL_LOOP_H */
