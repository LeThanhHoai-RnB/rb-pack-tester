/*
 * bms_gbt.c — FSM handshake GB/T 27930 phía SẠC (CLEAN-ROOM, Red-Blue; từ chuẩn công khai).
 * Thuần logic (OS-free). Lớp CAN/mã hoá payload tách riêng (driver), module này lo TRÌNH TỰ + TIMEOUT.
 */
#include "bms_gbt.h"
#include <stddef.h>

void gbt_cfg_default(gbt_cfg_t *c){
    c->handshake_ms   = 5000;   /* GB/T: chờ BHM */
    c->recog_ms       = 5000;   /* chờ BRM */
    c->config_ms      = 5000;   /* chờ BCP/BRO */
    c->charge_rx_ms   = 5000;   /* mất BCS/BCL khi sạc */
    c->send_period_ms = 250;    /* chu kỳ phát khung charger */
}

void gbt_init(gbt_ctx_t *g, const gbt_cfg_t *cfg){
    g->stage = GBT_IDLE; g->t_enter = 0; g->t_last_rx = 0; g->t_last_tx = 0;
    g->err = GBT_ERR_NONE; g->brm_seen = false; g->bcp_seen = false; g->bro_seen = false;
    g->cfg = *cfg;
}

static void enter(gbt_ctx_t *g, gbt_stage_t s, uint32_t now){
    g->stage = s; g->t_enter = now;
    g->t_last_tx = now - g->cfg.send_period_ms; /* để tick kế PHÁT ngay khung charger của giai đoạn mới */
}
static void fault(gbt_ctx_t *g, int err){ g->err = err; g->stage = GBT_FAULT; }

void gbt_on_rx(gbt_ctx_t *g, gbt_msg_t msg, uint32_t now_ms){
    g->t_last_rx = now_ms;
    switch (g->stage){
    case GBT_HANDSHAKE:
        if (msg == GBT_BHM) enter(g, GBT_RECOGNITION, now_ms);
        break;
    case GBT_RECOGNITION:
        if (msg == GBT_BRM){ g->brm_seen = true; enter(g, GBT_CONFIG, now_ms); }
        break;
    case GBT_CONFIG:
        if (msg == GBT_BCP) g->bcp_seen = true;
        if (msg == GBT_BRO) g->bro_seen = true;
        if (g->bcp_seen && g->bro_seen) enter(g, GBT_CHARGING, now_ms);
        break;
    case GBT_CHARGING:
        /* BCL/BCS/BSM = duy trì; BST = BMS yêu cầu dừng -> sang STOP (trật tự) */
        if (msg == GBT_BST) enter(g, GBT_STOP, now_ms);
        break;
    case GBT_STOP:
        if (msg == GBT_BSD) enter(g, GBT_STATS, now_ms);
        break;
    default: break;
    }
}

gbt_msg_t gbt_tick(gbt_ctx_t *g, uint32_t now_ms){
    if (g->stage == GBT_IDLE){ enter(g, GBT_HANDSHAKE, now_ms); }
    if (g->stage == GBT_FAULT || g->stage == GBT_DONE) return GBT_MSG_NONE;

    /* timeout theo giai đoạn */
    switch (g->stage){
    case GBT_HANDSHAKE:   if ((uint32_t)(now_ms - g->t_enter)   > g->cfg.handshake_ms) fault(g, GBT_ERR_HANDSHAKE_TO); break;
    case GBT_RECOGNITION: if ((uint32_t)(now_ms - g->t_enter)   > g->cfg.recog_ms)     fault(g, GBT_ERR_RECOG_TO);     break;
    case GBT_CONFIG:      if ((uint32_t)(now_ms - g->t_enter)   > g->cfg.config_ms)    fault(g, GBT_ERR_CONFIG_TO);    break;
    case GBT_CHARGING:    if ((uint32_t)(now_ms - g->t_last_rx) > g->cfg.charge_rx_ms) fault(g, GBT_ERR_CHARGE_TO);    break;
    case GBT_STATS:       enter(g, GBT_DONE, now_ms); break;
    default: break;
    }
    if (g->stage == GBT_FAULT || g->stage == GBT_DONE) return GBT_MSG_NONE;

    /* phát khung charger theo chu kỳ */
    if ((uint32_t)(now_ms - g->t_last_tx) < g->cfg.send_period_ms) return GBT_MSG_NONE;
    g->t_last_tx = now_ms;
    switch (g->stage){
    case GBT_HANDSHAKE:   return GBT_CHM;
    case GBT_RECOGNITION: return GBT_CRM;
    case GBT_CONFIG:      return g->bcp_seen ? GBT_CRO : GBT_CML; /* CML trước, CRO sau khi có BCP */
    case GBT_CHARGING:    return GBT_CCS;
    case GBT_STOP:        return GBT_CST;
    default:              return GBT_MSG_NONE;
    }
}

bool gbt_ready_to_charge(const gbt_ctx_t *g){ return g->stage == GBT_CHARGING; }

const char *gbt_stage_name(gbt_stage_t s){
    switch (s){
        case GBT_IDLE: return "IDLE"; case GBT_HANDSHAKE: return "HANDSHAKE";
        case GBT_RECOGNITION: return "RECOGNITION"; case GBT_CONFIG: return "CONFIG";
        case GBT_CHARGING: return "CHARGING"; case GBT_STOP: return "STOP";
        case GBT_STATS: return "STATS"; case GBT_DONE: return "DONE";
        case GBT_FAULT: return "FAULT"; default: return "?";
    }
}
const char *gbt_err_name(int err){
    switch (err){
        case GBT_ERR_NONE: return "none"; case GBT_ERR_HANDSHAKE_TO: return "handshake timeout";
        case GBT_ERR_RECOG_TO: return "recognition timeout"; case GBT_ERR_CONFIG_TO: return "config timeout";
        case GBT_ERR_CHARGE_TO: return "charging rx timeout"; case GBT_ERR_BMS_STOP: return "BMS stop";
        default: return "?";
    }
}
