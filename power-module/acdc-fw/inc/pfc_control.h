/*
 * pfc_control.h — Điều khiển AC/DC PFC HAI CHIỀU (VOC) nối lưới 3 pha. CLEAN-ROOM (Red-Blue).
 * PLL đồng bộ lưới + điều khiển dòng dq (decoupling) + vòng áp bus ngoài -> hai chiều tự nhiên.
 *
 * ⚠️ Cấu trúc điều khiển. Thiết kế công suất/van/từ/cách ly/EMC + tune gain = team EE, trên HW.
 */
#ifndef RB_PFC_CONTROL_H
#define RB_PFC_CONTROL_H
#include <stdbool.h>

typedef struct { float kp, ki, integ, imin, imax; } pi2_t;

typedef struct {
    /* PLL */
    float pll_kp, pll_ki, pll_integ;
    float theta, omega, omega0;     /* rad, rad/s */
    /* vòng dòng dq */
    pi2_t id_pi, iq_pi;
    /* vòng áp bus */
    pi2_t bus_pi;
    /* tham số mạch */
    float L;           /* điện cảm lọc (H) */
    float vbus_ref;    /* áp bus mục tiêu (V) */
    float id_lim;      /* trần |id| (A) -> giới hạn công suất */
    /* ra (để debug/giám sát) */
    float id, iq, ed, eq, vbus;
    float duty_a, duty_b, duty_c;
    bool  tripped;
} pfc_ctl_t;

typedef struct {
    float pll_kp, pll_ki;
    float kp_i, ki_i;      /* vòng dòng */
    float kp_v, ki_v;      /* vòng bus */
    float L, f_grid;       /* điện cảm, tần số lưới (Hz) */
    float vbus_ref, id_lim;
} pfc_cfg_t;

void pfc_cfg_default(pfc_cfg_t *c);
void pfc_init(pfc_ctl_t *s, const pfc_cfg_t *cfg);

/* 1 bước điều khiển (gọi ở ngắt, vd 10-20kHz).
 *  e_abc = đo áp lưới 3 pha (V); i_abc = đo dòng 3 pha (A, chiều dương = từ lưới vào bus);
 *  vbus = áp bus đo; dt (s). Ghi duty_a/b/c (0..1) vào s. */
void pfc_step(pfc_ctl_t *s, const float e_abc[3], const float i_abc[3],
              float vbus, float dt);

/* truy cập góc/tần số PLL (đồng bộ) */
float pfc_theta(const pfc_ctl_t *s);

#endif /* RB_PFC_CONTROL_H */
