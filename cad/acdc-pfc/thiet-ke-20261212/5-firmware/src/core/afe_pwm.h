/* afe_pwm.h - doi he so dieu che 3 muc (-1..+1) thanh gia tri so sanh cho bo dem DEM LEN (HRTIM), cap nhat kep.
 * Thuan C, khong phu thuoc phan cung -> kiem duoc tren may tinh (test_pwm_map.py).
 *
 * Moi pha dung 2 cap ngo ra bu nhau co dead-time:
 *   cap S1/S3: ngo 1 = S1 (ngoai tren), ngo 2 = S3 (bu)      cap S2/S4: ngo 1 = S2 (trong tren), ngo 2 = S4 (bu)
 *   m >= 0 : S1 dieu che voi do rong m,  S2 dong han (100 %)  -> muc + / 0
 *   m <  0 : S1 tat han (0 %),           S2 dieu che 1 + m     -> muc 0 / -
 * Ngo 1 duoc SET tai CMP1 (nua dau chu ky) va RESET tai CMP2 (nua sau): xung doi xung quanh giua chu ky,
 * tuong duong so sanh voi song mang tam giac cung pha (PD) cua mo hinh. Gia tri "never" (> chu ky) = khong co su kien. */
#ifndef AFE_PWM_H
#define AFE_PWM_H

#include <stdint.h>

typedef struct { uint16_t cmp1, cmp2; } afe_pwm_cmp_t;

void afe_pwm_pair(float d, uint32_t per, uint32_t cmp_min, uint32_t never, afe_pwm_cmp_t *o);
void afe_pwm_phase(float m, uint32_t per, uint32_t cmp_min, uint32_t never, afe_pwm_cmp_t *s1s3, afe_pwm_cmp_t *s2s4);

#endif
