#ifndef RB_SPI_H
#define RB_SPI_H
/* SPI master: controller đọc frame đã giải từ module cầu (SPI slave). */
#include <stdint.h>

#define RB_SPI_FRAME_MAX 256

typedef struct {
    uint32_t can_id;
    uint8_t  dlc;
    uint8_t  data[64];
} rb_spi_frame_t;

/* Mở thiết bị SPI (vd "/dev/spidev0.0"). Trả 0 ok, <0 lỗi. */
int rb_spi_init(const char *device, uint32_t speed_hz);

/* Đọc 1 frame (nếu có). Trả 1 = có frame, 0 = không có, <0 = lỗi. */
int rb_spi_read_frame(rb_spi_frame_t *frame);

/* Đóng SPI. */
void rb_spi_close(void);

#endif /* RB_SPI_H */
