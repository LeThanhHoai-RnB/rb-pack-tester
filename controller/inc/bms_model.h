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
    /* --- watchdog theo TUỔI-KHUNG + đủ bộ khung (học từ A9 controller) ---
     * A9 (battery_detect) đặt cờ bmsTimeout = (|now - last_bms_frame| > 4999ms);
     * và theo dõi 12 loại khung BMS phải "đã nhận" (per-message presence).
     * Red-Blue tái hiện bằng mốc khung + mask đủ bộ (tự chọn ngưỡng, cấu hình ở step_cfg). */
    uint32_t last_frame_ms;     /* mốc nhận KHUNG BMS gần nhất (bất kỳ loại) */
    uint16_t msg_present_mask;  /* bit = loại khung đã nhận gần đây */
    uint16_t msg_required_mask; /* bit = loại khung BẮT BUỘC đủ bộ (0 = không ép) */
    bool     dbc_ready;         /* DBC đã map xuống kênh + sẵn sàng (analog isDbcConfigReady của A9) */
} bms_state_t;

#define BMS_HB_TIMEOUT_MS      300
/* R&B chọn 2000ms (A9 dùng ~4999ms). Cấu hình thực tế ở step_cfg_t.bms_frame_timeout_ms. */
#define BMS_FRAME_TIMEOUT_MS   2000

/* Nguồn dữ liệu BMS cho 1 kênh (chọn theo loại pack):
 *   DBC  = ma trận CAN-FD custom (vd VF3) -> bms_update_from_frame (spi_bridge)
 *   GBT  = GB/T 27930 handshake            -> gbt_bms_update (bms_gbt_adapter) */
typedef enum { BMS_SRC_DBC = 0, BMS_SRC_GBT = 1 } bms_source_t;

/* Điều kiện CHO PHÉP VÀO BƯỚC (bài học E52): BMS online + hợp lệ + HV ready. */
static inline bool bms_ready_for_step(const bms_state_t *b){
    return b->online && b->valid && (b->hv_status == 1);
}

/* Khung BMS còn "tươi"? (|now - last_frame| <= window) — cốt lõi cơ chế A9. */
static inline bool bms_fresh(const bms_state_t *b, uint32_t now, uint32_t window_ms){
    return (uint32_t)(now - b->last_frame_ms) <= window_ms;
}

/* Đủ bộ khung BMS bắt buộc? (required_mask == 0 => không ép, luôn true). */
static inline bool bms_frames_complete(const bms_state_t *b){
    return (uint16_t)(b->msg_present_mask & b->msg_required_mask) == b->msg_required_mask;
}

/* Kẹp dòng theo giới hạn BMS: charge->CCL, discharge->DCL (trả độ lớn đã kẹp). */
static inline float bms_clamp_current(const bms_state_t *b, float i_mag, bool charge){
    float lim = charge ? b->ccl : b->dcl;
    if (lim > 0.0f && i_mag > lim) return lim;
    return i_mag;
}

#endif /* RB_BMS_MODEL_H */
