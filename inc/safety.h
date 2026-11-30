#pragma once
/* ---------------------------------------------------------------------------
 * safety.h — an toàn tầng MCU: watchdog + CRC ảnh firmware
 * ------------------------------------------------------------------------- */

#include <stdint.h>

/* Nạp IWDG mỗi vòng lặp (timeout theo hw_config.h). */
void rb_safety_feed_watchdog(void);

/* CRC32 (poly 0x04C11DB7, init 0xFFFFFFFF) — kiểm toàn vẹn ảnh/config. */
uint32_t rb_safety_crc32(const uint8_t *data, uint32_t len);
