#include "protocol.h"

uint16_t rb_crc16(const uint8_t *data, uint32_t len)
{
    uint16_t crc = 0xFFFFu;
    for (uint32_t i = 0; i < len; i++) {
        crc ^= (uint16_t)((uint16_t)data[i] << 8);
        for (uint8_t b = 0; b < 8; b++) {
            crc = (crc & 0x8000u) ? (uint16_t)((crc << 1) ^ 0x1021u)
                                  : (uint16_t)(crc << 1);
        }
    }
    return crc;
}

int rb_proto_build(uint8_t cmd, uint8_t seq, const uint8_t *payload, uint16_t len,
                   uint8_t *out, uint16_t out_cap, uint16_t *out_len)
{
    uint16_t total = (uint16_t)(RB_PROTO_HDR_LEN + len + 2);
    if (!out || total > out_cap || len > RB_PROTO_MAX_PAYLOAD) {
        return -1;
    }

    out[0] = RB_PROTO_MAGIC0;
    out[1] = RB_PROTO_MAGIC1;
    out[2] = cmd;
    out[3] = seq;
    out[4] = (uint8_t)(len & 0xFFu);
    out[5] = (uint8_t)(len >> 8);

    for (uint16_t i = 0; i < len; i++) {
        out[6 + i] = payload[i];
    }

    uint16_t crc = rb_crc16(&out[2], (uint32_t)(RB_PROTO_HDR_LEN - 2 + len));
    out[6 + len]     = (uint8_t)(crc & 0xFFu);
    out[6 + len + 1] = (uint8_t)(crc >> 8);

    *out_len = total;
    return 0;
}

int rb_proto_parse(const uint8_t *buf, uint16_t len, rb_proto_frame_t *frame)
{
    uint16_t total;
    uint16_t crc;

    if (!buf || !frame || len < RB_PROTO_HDR_LEN + 2) return -1;
    if (buf[0] != RB_PROTO_MAGIC0 || buf[1] != RB_PROTO_MAGIC1) return -1;

    frame->cmd = buf[2];
    frame->seq = buf[3];
    frame->len = (uint16_t)(buf[4] | (uint16_t)(buf[5] << 8));
    if (frame->len > RB_PROTO_MAX_PAYLOAD) return -1;

    total = (uint16_t)(RB_PROTO_HDR_LEN + frame->len + 2);
    if (len < total) return -1;

    crc = (uint16_t)(buf[6 + frame->len] | (uint16_t)(buf[7 + frame->len] << 8));
    if (crc != rb_crc16(&buf[2], (uint32_t)(RB_PROTO_HDR_LEN - 2 + frame->len))) {
        return -1;   /* CRC sai */
    }

    for (uint16_t i = 0; i < frame->len; i++) {
        frame->payload[i] = buf[6 + i];
    }
    return 0;
}
