/*
 * bms_gbt_adapter.c — GB/T 27930 -> bms_state_t (CLEAN-ROOM, Red-Blue).
 */
#include "bms_gbt_adapter.h"
#include <string.h>

static float fabsf_(float x){ return x < 0 ? -x : x; }

void gbt_bms_init(gbt_bms_t *a, const gbt_cfg_t *cfg){
    memset(a, 0, sizeof(*a));
    gbt_init(&a->fsm, cfg);
    gbt_tp_rx_init(&a->tp);
}

/* Giải mã + lưu theo loại khung đã nhận (dữ liệu nằm ở d[0..len-1]). */
static void store(gbt_bms_t *a, gbt_msg_t msg, const uint8_t *d, int len){
    switch (msg){
        case GBT_BHM: a->bhm_ok = gbt_dec_bhm(d, len, &a->bhm); break;
        case GBT_BCP: a->bcp_ok = gbt_dec_bcp(d, len, &a->bcp); break;
        case GBT_BCL: a->bcl_ok = gbt_dec_bcl(d, len, &a->bcl); break;
        case GBT_BCS: a->bcs_ok = gbt_dec_bcs(d, len, &a->bcs); break;
        case GBT_BRO: a->bro_ready = gbt_dec_ready(d, len); break;
        default: break;
    }
}

void gbt_bms_on_can(gbt_bms_t *a, uint32_t can_id, const uint8_t *data, int len, uint32_t now_ms){
    uint8_t pf = gbt_pf(can_id);
    /* Khung dài đi qua TP (PF 0xEC/0xEB) */
    if (pf == GBT_TP_PF_CM || pf == GBT_TP_PF_DT){
        gbt_tp_status_t st = gbt_tp_rx_feed(&a->tp, can_id, data, len, now_ms);
        if (st == GBT_TP_COMPLETE){
            gbt_msg_t m = gbt_pgn_to_msg(a->tp.pgn);
            if (m != GBT_MSG_NONE){
                store(a, m, a->tp.buf, (int)a->tp.total_size);
                gbt_on_rx(&a->fsm, m, now_ms);
            }
        }
        return;
    }
    /* Khung ngắn (<=8B) trực tiếp */
    gbt_msg_t m = gbt_can_classify(can_id);
    if (m == GBT_MSG_NONE) return;
    store(a, m, data, len);
    gbt_on_rx(&a->fsm, m, now_ms);
}

gbt_msg_t gbt_bms_update(gbt_bms_t *a, uint32_t now_ms, bms_state_t *out){
    gbt_msg_t tx = gbt_tick(&a->fsm, now_ms);

    bool ready = gbt_ready_to_charge(&a->fsm);     /* stage == CHARGING */
    out->online    = ready;
    out->valid     = ready;
    out->hv_status = ready ? 1 : 0;
    out->charge_allowed = a->bro_ready;
    out->last_frame_ms  = a->fsm.t_last_rx;
    out->last_update_ms = a->fsm.t_last_rx;

    if (a->bcs_ok){
        out->pack_v = (float)a->bcs.meas_v;
        out->pack_i = -(float)a->bcs.meas_i;       /* GB/T: âm=sạc -> quy ước R&B: dương=sạc */
        out->soc    = (float)a->bcs.soc;
    } else if (a->bhm_ok){
        out->pack_v = (float)a->bhm.max_v;         /* trước khi có BCS: dùng áp handshake */
    }
    if (a->bcp_ok){
        out->ccl = fabsf_((float)a->bcp.max_i);    /* giới hạn dòng sạc (độ lớn) */
        out->dcl = out->ccl;                        /* GB/T hướng sạc; xả nếu có cấu hình riêng */
        out->max_temp = (float)a->bcp.max_cell_temp;
    }
    return tx;
}
