/*
 * bms_gbt_adapter.h — Nối GB/T 27930 (FSM + CAN + codec + TP) vào bms_state_t chung.
 * CLEAN-ROOM (Red-Blue). Cho phép step_engine dùng pack GB/T Y HỆT pack DBC (VF3):
 * đường DBC nạp bms_state_t qua bms_update_from_frame(); đường GB/T nạp qua gbt_bms_update().
 */
#ifndef RB_BMS_GBT_ADAPTER_H
#define RB_BMS_GBT_ADAPTER_H
#include <stdint.h>
#include <stdbool.h>
#include "bms_model.h"
#include "bms_gbt.h"
#include "bms_gbt_can.h"
#include "bms_gbt_codec.h"
#include "bms_gbt_tp.h"

typedef struct {
    gbt_ctx_t   fsm;
    gbt_tp_rx_t tp;              /* gom khung dài BCP/BCS/BRM */
    gbt_bcp_t   bcp; bool bcp_ok;
    gbt_bcl_t   bcl; bool bcl_ok;
    gbt_bcs_t   bcs; bool bcs_ok;
    gbt_bhm_t   bhm; bool bhm_ok;
    bool        bro_ready;
} gbt_bms_t;

void gbt_bms_init(gbt_bms_t *a, const gbt_cfg_t *cfg);
/* Nạp 1 khung CAN nhận từ pack (tự xử lý TP cho khung dài). */
void gbt_bms_on_can(gbt_bms_t *a, uint32_t can_id, const uint8_t *data, int len, uint32_t now_ms);
/* Gọi mỗi tick: tiến FSM + ĐỔ dữ liệu GB/T vào *out (bms_state_t).
 * Trả khung CHARGER cần phát (GBT_MSG_NONE nếu chưa tới kỳ). */
gbt_msg_t gbt_bms_update(gbt_bms_t *a, uint32_t now_ms, bms_state_t *out);

#endif /* RB_BMS_GBT_ADAPTER_H */
