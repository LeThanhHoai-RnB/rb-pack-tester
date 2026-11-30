#include "spi.h"

int rb_spi_init(const char *device, uint32_t speed_hz)
{
    /* TODO HAL Linux:
     *   fd = open(device, O_RDWR);
     *   ioctl(fd, SPI_IOC_WR_MAX_SPEED_HZ, &speed_hz);
     *   ioctl(fd, SPI_IOC_WR_MODE, &mode);
     * (cần linux/spi/spidev.h trong sysroot — điền khi có toolchain Linux đầy đủ) */
    (void)device;
    (void)speed_hz;
    return -1;   /* chưa có HAL */
}

int rb_spi_read_frame(rb_spi_frame_t *frame)
{
    /* TODO HAL Linux: SPI transfer đọc khung từ module cầu (SPI slave).
     * G4 đẩy rb_spi_frame_t (can_id + dlc + data). */
    (void)frame;
    return 0;    /* không có frame */
}

void rb_spi_close(void)
{
    /* TODO HAL Linux: close(fd). */
}
