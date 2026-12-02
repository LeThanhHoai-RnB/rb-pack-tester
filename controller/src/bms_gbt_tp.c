/*
 * bms_gbt_tp.c — TP đa khung (J1939 BAM) cho GB/T 27930. CLEAN-ROOM (Red-Blue; chuẩn công khai).
 */
#include "bms_gbt_tp.h"
#include <string.h>

void gbt_tp_rx_init(gbt_tp_rx_t *r){ memset(r, 0, sizeof(*r)); }

gbt_tp_status_t gbt_tp_rx_feed(gbt_tp_rx_t *r, uint32_t can_id, const uint8_t *data, int len, uint32_t now_ms){
    uint8_t pf = gbt_pf(can_id);
    uint8_t sa = (uint8_t)(can_id & 0xFF);

    if (pf == GBT_TP_PF_CM && len >= 8 && data[0] == GBT_TP_CTRL_BAM){
        r->total_size  = (uint16_t)(data[1] | ((uint16_t)data[2] << 8));
        r->num_packets = data[3];
        r->pgn         = (uint32_t)data[5] | ((uint32_t)data[6] << 8) | ((uint32_t)data[7] << 16);
        r->src_sa      = sa;
        r->next_seq    = 1;
        r->filled      = 0;
        r->t_last      = now_ms;
        r->active      = (r->total_size > 0 && r->total_size <= GBT_TP_MAXBUF);
        return r->active ? GBT_TP_STARTED : GBT_TP_ABORT;
    }

    if (pf == GBT_TP_PF_DT){
        if (!r->active || sa != r->src_sa) return GBT_TP_IGNORED;
        if ((uint32_t)(now_ms - r->t_last) > GBT_TP_TIMEOUT_MS){ r->active = false; return GBT_TP_ABORT; }
        if (len < 1 || data[0] != r->next_seq){ r->active = false; return GBT_TP_ABORT; }
        int avail = len - 1;                         /* byte dữ liệu trong khung này */
        int need  = (int)r->total_size - (int)r->filled;
        int n = need < avail ? need : avail;
        if (n < 0 || (int)r->filled + n > GBT_TP_MAXBUF){ r->active = false; return GBT_TP_ABORT; }
        memcpy(r->buf + r->filled, data + 1, (size_t)n);
        r->filled = (uint16_t)(r->filled + n);
        r->next_seq++;
        r->t_last = now_ms;
        if (r->filled >= r->total_size){ r->active = false; return GBT_TP_COMPLETE; }
        return GBT_TP_MORE;
    }
    return GBT_TP_IGNORED;
}

int gbt_tp_tx_build(uint16_t pgn, uint8_t sa, const uint8_t *data, int len,
                    gbt_canframe_t *out, int max){
    if (len <= 0 || len > GBT_TP_MAXBUF) return 0;
    int num = (len + 6) / 7;                          /* số khung DT */
    if (max < num + 1) return 0;
    /* TP.CM (BAM) — ưu tiên 7, PF 0xEC, PS 0xFF (quảng bá) */
    out[0].id  = gbt_build_id(7, GBT_TP_PF_CM, 0xFF, sa);
    out[0].dlc = 8;
    out[0].data[0] = GBT_TP_CTRL_BAM;
    out[0].data[1] = (uint8_t)(len & 0xFF);
    out[0].data[2] = (uint8_t)((len >> 8) & 0xFF);
    out[0].data[3] = (uint8_t)num;
    out[0].data[4] = 0xFF;
    out[0].data[5] = (uint8_t)(pgn & 0xFF);
    out[0].data[6] = (uint8_t)((pgn >> 8) & 0xFF);
    out[0].data[7] = 0x00;
    /* TP.DT */
    for (int k = 0; k < num; k++){
        gbt_canframe_t *f = &out[k + 1];
        f->id  = gbt_build_id(7, GBT_TP_PF_DT, 0xFF, sa);
        f->dlc = 8;
        f->data[0] = (uint8_t)(k + 1);
        for (int j = 0; j < 7; j++){
            int idx = k * 7 + j;
            f->data[1 + j] = (idx < len) ? data[idx] : 0xFF;
        }
    }
    return num + 1;
}
