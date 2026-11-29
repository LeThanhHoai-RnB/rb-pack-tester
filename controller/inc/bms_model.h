/*
 * bms_model.h — Mô hình trạng thái BMS pack (per kênh) trên CONTROLLER. CLEAN-ROOM (Red-Blue).
 * Dùng chỉ số signal PS_* của DBC pack đầy đủ (firmware build dbc_pack_sample.c).
 */
#ifndef RB_BMS_MODEL_H
#define RB_BMS_MODEL_H
#include <stdint.h>
#include <stdbool.h>
#include "../../firmware-bridge/inc/pack_sig.h"   /* PS_* */

typedef struct {
    float    pack_v;        /* V  */
    float    pack_i;        /* A (dương = sạc) */
    float    soc;           /* %  */
    float    max_temp;      /* degC */
    uint8_t  hv_status;     /* 0=off 1=ready 2=precharge 3=fault */
    uint8_t  heartbeat, last_hb;
    /* --- từ DBC đầy đủ --- */
    float    ccl;           /* Charge Current Limit (A) */
    float    dcl;           /* Discharge Current Limit (A) */
    float    iso_kohm;      /* điện trở cách điện BMS báo (kΩ); <=0 = không báo */
    bool     charge_allowed, discharge_allowed;
    uint16_t fault_flags;
    /* --- trạng thái --- */
    uint32_t last_update_ms;
    bool     online;        /* heartbeat đổi trong HB_TIMEOUT */
    bool     valid;         /* signal tới hạn hợp lệ */
} bms_state_t;

#define BMS_HB_TIMEOUT_MS   300

/* Điều kiện CHO PHÉP VÀO BƯỚC (bài học E52): BMS online + hợp lệ + HV ready. */
static inline bool bms_ready_for_step(const bms_state_t *b){
    return b->online && b->valid && (b->hv_status == 1);
}

/* Kẹp dòng theo giới hạn BMS: charge->CCL, discharge->DCL (trả độ lớn đã kẹp). */
static inline float bms_clamp_current(const bms_state_t *b, float i_mag, bool charge){
    float lim = charge ? b->ccl : b->dcl;
    if (lim > 0.0f && i_mag > lim) return lim;
    return i_mag;
}

#endif /* RB_BMS_MODEL_H */
