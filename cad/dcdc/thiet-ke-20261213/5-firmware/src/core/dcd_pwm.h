/* dcd_pwm.h - doi ti le dan + vi tri tam xung thanh 2 gia tri so sanh cua bo dem LEN (khong phu thuoc chip, test duoc tren may tinh).
 * Ngo ra SET tai cmp1, RESET tai cmp2; cmp1 > cmp2 nghia la xung vat qua diem 0 cua bo dem. */
#ifndef DCD_PWM_H
#define DCD_PWM_H
#include <stdint.h>

typedef struct { uint32_t cmp1, cmp2; } dcd_pwm_cmp_t;

/* duty 0..1 (bi kep vao [d_lo, 1 - d_lo]); center = vi tri tam xung theo phan chu ky [0, 1); per = chu ky bo dem; cmp_min = gia tri so sanh nho nhat chip cho phep */
void dcd_pwm_cmp(float duty, float center, uint32_t per, uint32_t cmp_min, dcd_pwm_cmp_t *o);
/* tam xung cua bo / nhanh k: STK (2 bo): 0.5 va 0.0 (lech 180 do, hai lan lay mau 32 kHz deu roi vao giua xung / giua khoang tat);
 * PAR n nhanh: 0.5 + k / n */
float dcd_pwm_center(uint32_t stk, uint32_t n, uint32_t k);

#endif
