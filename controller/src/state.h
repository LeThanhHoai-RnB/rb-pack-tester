#ifndef RB_STATE_H
#define RB_STATE_H
/* State machine controller (bước D1): BOOT/IDLE/READY/RUNNING/FAULT. */
#include <stdint.h>

typedef enum {
    RB_CTL_STATE_BOOT = 0,
    RB_CTL_STATE_IDLE,
    RB_CTL_STATE_READY,
    RB_CTL_STATE_RUNNING,
    RB_CTL_STATE_FAULT,
} rb_ctl_state_t;

typedef struct {
    rb_ctl_state_t state;
    uint32_t tick_ms;

    uint8_t epo_ok;        /* E-STOP ok (1 = ok)          */
    uint8_t bms_online;    /* BMS heartbeat nhận được     */
    uint8_t start_cmd;     /* lệnh start từ host          */
    uint8_t stop_cmd;      /* lệnh stop từ host           */
    uint8_t clear_cmd;     /* lệnh clear fault            */
    uint8_t fault_code;    /* 0 = không lỗi               */
} rb_ctl_ctx_t;

const char *rb_ctl_state_name(rb_ctl_state_t s);
void rb_ctl_state_init(rb_ctl_ctx_t *ctx);
void rb_ctl_state_update(rb_ctl_ctx_t *ctx);

#endif /* RB_STATE_H */
