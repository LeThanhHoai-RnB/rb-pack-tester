/*
 * bms_model.h — Mô hình trạng thái BMS pack (per kênh) trên CONTROLLER (Linux)
 * CLEAN-ROOM (Red-Blue). Cập nhật từ khung SPI của module cầu (spi_proto.h).
 */
#ifndef RB_BMS_MODEL_H
#define RB_BMS_MODEL_H
#include <stdint.h>
#include <stdbool.h>

/* index signal — PHẢI khớp thứ tự trong dbc_table_example.c của module cầu */
enum {
    SIG_PACK_V = 0, SIG_PACK_I, SIG_SOC, SIG_MAX_TEMP, SIG_MIN_CELL_MV,
    /* message 0x101 */
    SIG_FAULT_FLAGS, SIG_HV_STATUS, SIG_HEARTBEAT
};

typedef struct {
    float    pack_v;        /* V  */
    float    pack_i;        /* A (xả âm hay dương tùy quy ước) */
    float    soc;           /* %  */
    float    max_temp;      /* degC */
    float    min_cell_mv;   /* mV */
    uint16_t fault_flags;
    uint8_t  hv_status;     /* 0=off 1=ready ... */
    uint8_t  heartbeat;
    uint8_t  last_hb;
    uint32_t last_update_ms;
    bool     online;        /* heartbeat đổi trong HB_TIMEOUT */
    bool     valid;         /* các signal tới hạn hợp lệ (cờ VALID, không STALE) */
} bms_state_t;

/* ngưỡng (có thể cấu hình) */
#define BMS_HB_TIMEOUT_MS   300

/* Điều kiện CHO PHÉP VÀO BƯỚC (bài học E52): */
static inline bool bms_ready_for_step(const bms_state_t *b) {
    return b->online && b->valid && (b->hv_status == 1);
}

#endif /* RB_BMS_MODEL_H */
