#ifndef RB_SAFETY_H
#define RB_SAFETY_H
/* An toàn controller: E-STOP (EPO) + alarm. */
#include <stdint.h>

/* Trả 1 nếu E-STOP OK, 0 nếu bị nhấn/mất tín hiệu.
 * TODO: đọc GPIO EPO (ngõ vào hardware). */
uint8_t rb_safety_epo_ok(void);

/* Báo alarm + (TODO) mở contactor fail-safe. */
void rb_safety_handle_alarm(uint8_t code);

#endif /* RB_SAFETY_H */
