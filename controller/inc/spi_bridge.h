/*
 * spi_bridge.h — Đọc khung trạng thái từ MODULE CẦU qua SPI (controller = master).
 * CLEAN-ROOM (Red-Blue). Dùng chung spi_proto.h với firmware-bridge.
 */
#ifndef RB_SPI_BRIDGE_H
#define RB_SPI_BRIDGE_H
#include <stdint.h>
#include <stdbool.h>
#include "bms_model.h"
#include "../../firmware-bridge/inc/spi_proto.h"
#include "../../firmware-bridge/inc/dbc_decode.h"   /* DBC_FLAG_* dùng chung */

#define NUM_CHAN 3   /* mỗi module cầu = 3 kênh */

/* Parse khung (OS-free, test được): cập nhật bms[NUM_CHAN] từ frame. */
bool bms_update_from_frame(const spi_status_frame_t *f, bms_state_t bms[NUM_CHAN], uint32_t now_ms);

/* --- Linux spidev (biên dịch trên SBC) --- */
int  spi_bridge_open(const char *dev, uint32_t hz);   /* trả fd, <0 lỗi */
int  spi_bridge_read(int fd, spi_status_frame_t *out); /* full-duplex transfer */
void spi_bridge_close(int fd);

#endif /* RB_SPI_BRIDGE_H */
