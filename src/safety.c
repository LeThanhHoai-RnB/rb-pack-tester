#include "safety.h"

/* ---------------------------------------------------------------------------
 * Watchdog + CRC (clean-room). IWDG là watchdog phần cứng độc lập, bắt buộc.
 * ------------------------------------------------------------------------- */

void rb_safety_feed_watchdog(void)
{
    /* TODO HAL: IWDG->KR = 0xAAAA; (reload counter) */
    /* Trên G4: IWDG clock LSI, prescaler + reload theo RB_IWDG_TIMEOUT_MS. */
    (void)0;
}

uint32_t rb_safety_crc32(const uint8_t *data, uint32_t len)
{
    uint32_t crc = 0xFFFFFFFFu;
    for (uint32_t i = 0; i < len; i++) {
        crc ^= data[i];
        for (uint32_t b = 0; b < 8; b++) {
            crc = (crc & 1u) ? (0xEDB88320u ^ (crc >> 1)) : (crc >> 1);
        }
    }
    return ~crc;
}
