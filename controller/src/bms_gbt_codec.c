/*
 * bms_gbt_codec.c — Encode/decode payload GB/T 27930 (CLEAN-ROOM, Red-Blue; từ chuẩn công khai).
 */
#include "bms_gbt_codec.h"
#include <string.h>

/* ===== Charger -> BMS ===== */
void gbt_enc_crm(uint8_t buf[8], uint8_t result, uint32_t charger_no, const char region[3]){
    buf[0] = result;                        /* 0x00 chưa nhận / 0xAA đã nhận */
    buf[1]=(uint8_t)charger_no; buf[2]=(uint8_t)(charger_no>>8);
    buf[3]=(uint8_t)(charger_no>>16); buf[4]=(uint8_t)(charger_no>>24);
    buf[5]=region?(uint8_t)region[0]:0; buf[6]=region?(uint8_t)region[1]:0; buf[7]=region?(uint8_t)region[2]:0;
}
void gbt_enc_cml(uint8_t buf[8], double maxV, double minV, double maxI, double minI){
    gbt_put_u16(buf+0, gbt_enc_v(maxV)); gbt_put_u16(buf+2, gbt_enc_v(minV));
    gbt_put_u16(buf+4, gbt_enc_i(maxI)); gbt_put_u16(buf+6, gbt_enc_i(minI));
}
void gbt_enc_ccs(uint8_t buf[7], double outV, double outI, uint16_t time_min, bool allow){
    gbt_put_u16(buf+0, gbt_enc_v(outV)); gbt_put_u16(buf+2, gbt_enc_i(outI));
    gbt_put_u16(buf+4, time_min);
    buf[6] = (uint8_t)((allow ? 0x01u : 0x00u) | 0xFCu); /* bit1-2 cho phép; bit còn lại =1 (reserved) */
}
void gbt_enc_cro(uint8_t buf[1], bool ready){ buf[0] = ready ? 0xAA : 0x00; }
void gbt_enc_cst(uint8_t buf[4], uint8_t b1, uint8_t b2, uint8_t b3, uint8_t errcode){
    buf[0]=b1; buf[1]=b2; buf[2]=b3; buf[3]=errcode;
}

/* ===== BMS -> Charger ===== */
bool gbt_dec_bhm(const uint8_t *d, int len, gbt_bhm_t *o){
    if (len < 2) return false;
    o->max_v = gbt_dec_v(gbt_get_u16(d+0));
    return true;
}
bool gbt_dec_bcp(const uint8_t *d, int len, gbt_bcp_t *o){
    if (len < 13) return false;
    o->cell_max_v    = gbt_dec_vc(gbt_get_u16(d+0));
    o->max_i         = gbt_dec_i (gbt_get_u16(d+2));
    o->rated_kwh     = gbt_get_u16(d+4) * 0.1;
    o->max_total_v   = gbt_dec_v (gbt_get_u16(d+6));
    o->max_cell_temp = gbt_dec_t (d[8]);
    o->soc           = gbt_get_u16(d+9) * 0.1;
    o->iface_v       = gbt_dec_v (gbt_get_u16(d+11));
    return true;
}
bool gbt_dec_bcl(const uint8_t *d, int len, gbt_bcl_t *o){
    if (len < 5) return false;
    o->demand_v = gbt_dec_v(gbt_get_u16(d+0));
    o->demand_i = gbt_dec_i(gbt_get_u16(d+2));
    o->mode     = d[4];                    /* 1=CV, 2=CC */
    return true;
}
bool gbt_dec_bcs(const uint8_t *d, int len, gbt_bcs_t *o){
    if (len < 9) return false;
    o->meas_v     = gbt_dec_v(gbt_get_u16(d+0));
    o->meas_i     = gbt_dec_i(gbt_get_u16(d+2));
    o->cell_raw   = gbt_get_u16(d+4);      /* SPN3077: layout chuẩn chưa cho -> giữ raw */
    o->soc        = d[6];                  /* 1%/bit */
    o->remain_min = gbt_get_u16(d+7);
    return true;
}
bool gbt_dec_bst(const uint8_t *d, int len, gbt_bst_t *o){
    if (len < 4) return false;
    memcpy(o->b, d, 4);                    /* bitfield dừng/lỗi: giữ raw, giải nghĩa ở lớp trên */
    return true;
}
