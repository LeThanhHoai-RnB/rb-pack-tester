#include "safety.h"
#include "log.h"

uint8_t rb_safety_epo_ok(void)
{
    /* TODO HAL Linux: đọc GPIO EPO (vd qua /sys/class/gpio/gpioXX/value,
     * hoặc ngõ vào đã map). Tạm thời luôn OK cho bước D1. */
    return 1;
}

void rb_safety_handle_alarm(uint8_t code)
{
    /* TODO HAL: báo alarm (đèn/còi) + mở contactor (fail-safe). */
    RB_LOG_ERROR("alarm code=%u -> fail-safe (TODO: mở contactor)", code);
}
