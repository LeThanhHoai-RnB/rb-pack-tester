#ifndef RB_PROTOCOL_H
#define RB_PROTOCOL_H
/* Giao thức host <-> controller (clean-room R&B), khung nhị phân có CRC16.
 * Khung: [magic 0xA5 0x5A][cmd u8][seq u8][len u16 LE][payload][crc16 u16 LE]
 * CRC16-CCITT tính trên [cmd..payload]. */
#include <stdint.h>

#define RB_PROTO_MAGIC0      0xA5
#define RB_PROTO_MAGIC1      0x5A
#define RB_PROTO_HDR_LEN     6u
#define RB_PROTO_MAX_PAYLOAD 64u

typedef enum {
    RB_CMD_STATUS_REQ = 0x01,  /* host -> ctl : hỏi trạng thái */
    RB_CMD_STATUS_RSP = 0x02,  /* ctl -> host : trạng thái + BMS realtime */
    RB_CMD_START      = 0x10,  /* host -> ctl : lệnh start */
    RB_CMD_STOP       = 0x11,  /* host -> ctl : lệnh stop  */
    RB_CMD_CLEAR      = 0x12,  /* host -> ctl : clear fault */
    RB_CMD_ACK        = 0x13,  /* ctl -> host : ack (cmd đã nhận) */
    RB_CMD_SETPOINT   = 0x14,  /* host -> ctl : setpoint V/I (module nguồn) */
} rb_cmd_t;

typedef struct {
    uint8_t  cmd;
    uint8_t  seq;
    uint16_t len;
    uint8_t  payload[RB_PROTO_MAX_PAYLOAD];
} rb_proto_frame_t;

/* Trạng thái trả về (payload STATUS_RSP, 9 byte, little-endian). */
typedef struct {
    uint8_t  state;          /* 0..4 */
    uint8_t  epo_ok;
    uint8_t  bms_online;
    uint8_t  fault;
    uint16_t pack_voltage;   /* 0.1 V */
    int16_t  pack_current;   /* 0.1 A (có dấu) */
    uint8_t  soc;            /* % */
} rb_status_t;

/* Setpoint V/I (payload CMD_SETPOINT, 4 byte, little-endian). */
typedef struct {
    uint16_t voltage;        /* 0.1 V */
    int16_t  current;        /* 0.1 A (có dấu) */
} rb_setpoint_t;

uint16_t rb_crc16(const uint8_t *data, uint32_t len);

/* Dựng khung. Trả 0 ok, <0 lỗi. out_len = tổng số byte. */
int rb_proto_build(uint8_t cmd, uint8_t seq, const uint8_t *payload, uint16_t len,
                   uint8_t *out, uint16_t out_cap, uint16_t *out_len);

/* Parse khung + kiểm CRC. Trả 0 ok, <0 lỗi. */
int rb_proto_parse(const uint8_t *buf, uint16_t len, rb_proto_frame_t *frame);

/* Pack/unpack status + setpoint (little-endian). Trả số byte, <0 lỗi. */
int rb_status_pack(const rb_status_t *s, uint8_t *payload, uint16_t cap);
int rb_status_unpack(const uint8_t *payload, uint16_t len, rb_status_t *s);
int rb_setpoint_pack(const rb_setpoint_t *sp, uint8_t *payload, uint16_t cap);
int rb_setpoint_unpack(const uint8_t *payload, uint16_t len, rb_setpoint_t *sp);

#endif /* RB_PROTOCOL_H */
