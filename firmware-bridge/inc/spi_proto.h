/*
 * spi_proto.h — Giao thức SPI giữa CONTROLLER (master) và MODULE CẦU (slave)
 * CLEAN-ROOM (Red-Blue). Controller clock ra; bridge trả khung trạng thái đã giải.
 *
 * Nguyên tắc: bridge gom giá trị signal đã giải (từ dbc_decode) vào 1 khung cố định,
 * controller đọc tuần hoàn. Có header + seq + CRC để phát hiện lỗi.
 */
#ifndef RB_SPI_PROTO_H
#define RB_SPI_PROTO_H
#include <stdint.h>

#define SPI_PROTO_MAGIC   0x5242     /* 'RB' */
#define SPI_PROTO_VER      1
#define SPI_MAX_SIGNALS    128       /* số signal tối đa/ khung (tùy chỉnh) */

/* 1 ô giá trị signal gửi lên controller */
typedef struct __attribute__((packed)) {
    float   value;      /* giá trị vật lý */
    uint8_t flags;      /* DBC_FLAG_* (received/valid/stale) */
    uint8_t ch;         /* kênh 0..2 (FDCAN1/2/3 của module) */
    uint16_t sig_id;    /* id signal (index trong bảng của anh) */
} spi_sig_t;            /* 8 byte */

typedef struct __attribute__((packed)) {
    uint16_t magic;     /* SPI_PROTO_MAGIC */
    uint8_t  ver;       /* SPI_PROTO_VER */
    uint8_t  mode;      /* 0=CAN-FD(D1) 1=RS485(D2) 2=aux */
    uint8_t  module_id; /* địa chỉ module (strap/EEPROM) */
    uint8_t  seq;       /* tăng mỗi khung */
    uint16_t sig_count; /* số ô hợp lệ trong sigs[] */
    uint32_t uptime_ms;
    uint16_t bus_err;   /* đếm lỗi CAN/485 */
    uint16_t crc16;     /* CRC toàn khung (trừ chính nó) */
    spi_sig_t sigs[SPI_MAX_SIGNALS];
} spi_status_frame_t;

/* Lệnh từ controller -> bridge (ghi vào khung MOSI, tùy chọn) */
#define SPI_CMD_NOP        0x00
#define SPI_CMD_RESET      0x01
#define SPI_CMD_CLR_ERR    0x02
#define SPI_CMD_LOAD_DBC   0x10   /* nạp bảng DBC mới (theo sau là payload) */

typedef struct __attribute__((packed)) {
    uint16_t magic;
    uint8_t  cmd;
    uint8_t  arg;
    uint16_t crc16;
} spi_cmd_t;

uint16_t rb_crc16(const uint8_t *buf, uint32_t len);  /* CRC-16/CCITT, tự cài */

#endif /* RB_SPI_PROTO_H */
