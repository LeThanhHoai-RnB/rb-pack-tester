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

int rb_status_pack(const rb_status_t *s, uint8_t *payload, uint16_t cap)
{
    if (!s || !payload || cap < 9) return -1;
    payload[0] = s->state;
    payload[1] = s->epo_ok;
    payload[2] = s->bms_online;
    payload[3] = s->fault;
    payload[4] = (uint8_t)(s->pack_voltage & 0xFFu);
    payload[5] = (uint8_t)(s->pack_voltage >> 8);
    payload[6] = (uint8_t)((uint16_t)s->pack_current & 0xFFu);
    payload[7] = (uint8_t)((uint16_t)s->pack_current >> 8);
    payload[8] = s->soc;
    return 9;
}

int rb_status_unpack(const uint8_t *payload, uint16_t len, rb_status_t *s)
{
    if (!payload || !s || len < 9) return -1;
    s->state        = payload[0];
    s->epo_ok       = payload[1];
    s->bms_online   = payload[2];
    s->fault        = payload[3];
    s->pack_voltage = (uint16_t)(payload[4] | (uint16_t)(payload[5] << 8));
    s->pack_current = (int16_t)(payload[6] | (uint16_t)(payload[7] << 8));
    s->soc          = payload[8];
    return 0;
}

int rb_setpoint_pack(const rb_setpoint_t *sp, uint8_t *payload, uint16_t cap)
{
    if (!sp || !payload || cap < 4) return -1;
    payload[0] = (uint8_t)(sp->voltage & 0xFFu);
    payload[1] = (uint8_t)(sp->voltage >> 8);
    payload[2] = (uint8_t)((uint16_t)sp->current & 0xFFu);
    payload[3] = (uint8_t)((uint16_t)sp->current >> 8);
    return 4;
}

int rb_setpoint_unpack(const uint8_t *payload, uint16_t len, rb_setpoint_t *sp)
{
    if (!payload || !sp || len < 4) return -1;
    sp->voltage = (uint16_t)(payload[0] | (uint16_t)(payload[1] << 8));
    sp->current = (int16_t)(payload[2] | (uint16_t)(payload[3] << 8));
    return 0;
}
