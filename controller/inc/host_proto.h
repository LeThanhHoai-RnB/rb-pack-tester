/*
 * host_proto.h — Giao thức TCP CONTROLLER <-> HOST(PC). CLEAN-ROOM (Red-Blue).
 * Khung: [magic 'RH'][ver][type][len16][payload...][crc16]. Tách cổng:
 *   - TCP 7001: lệnh (host -> controller)
 *   - UDP/TCP 7002: telemetry (controller -> host, định kỳ)
 */
#ifndef RB_HOST_PROTO_H
#define RB_HOST_PROTO_H
#include <stdint.h>

#define HOST_MAGIC 0x5248   /* 'RH' */
#define HOST_VER   1
#define HOST_PORT_CMD   7001
#define HOST_PORT_TELE  7002

enum {
    HT_PING = 0,
    HT_LOAD_PROFILE = 1,   /* payload: nsteps + test_step_t[] cho 1 kênh */
    HT_START        = 2,   /* payload: ch */
    HT_STOP         = 3,   /* payload: ch */
    HT_TELEMETRY    = 0x80 /* controller -> host: state + bms + meas mỗi kênh */
};

typedef struct __attribute__((packed)) {
    uint16_t magic; uint8_t ver; uint8_t type; uint16_t len; /* payload theo sau */
} host_hdr_t;

/* 1 bản ghi telemetry/kênh gửi host */
typedef struct __attribute__((packed)) {
    uint8_t  ch;
    uint8_t  state;     /* ctl_state_t */
    int16_t  err;
    float    pack_v, pack_i, soc, max_temp;
    float    meas_v, meas_i;
    uint8_t  online, valid, hv;
    int32_t  step_idx;
} tele_rec_t;

#endif /* RB_HOST_PROTO_H */
