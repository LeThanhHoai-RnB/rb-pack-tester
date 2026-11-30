/*
 * safety_supervisor.c — Giám sát an toàn độc lập (CLEAN-ROOM, Red-Blue). Thuần logic (OS-free).
 */
#include "safety_supervisor.h"
#include <stddef.h>

/* bit latch theo nhóm lỗi */
#define LB_EPO (1u<<0)
#define LB_DOOR (1u<<1)
#define LB_IMD (1u<<2)
#define LB_FUSE (1u<<3)
#define LB_OV (1u<<4)
#define LB_OC (1u<<5)
#define LB_OT (1u<<6)
#define LB_WELD (1u<<7)
#define LB_WD (1u<<8)
#define LB_PROC (1u<<9)   /* [流程告警] HARD: mất nguồn / drycontact / E-STOP áp */
#define LB_COMM (1u<<10)  /* [流程告警] comms: mạng đứt / tuần tra offline (tự phục hồi) */

void safety_cfg_default(safety_cfg_t *c){
    c->imd_warn_kohm = 500.0f;
    c->imd_trip_kohm = 100.0f;
    c->weld_ms = 500;
    c->door_is_trip = true;
}

void safety_sup_init(safety_sup_t *s, const safety_cfg_t *cfg){
    s->state = SYS_NORMAL; s->active_code = SF_NONE; s->active_sev = SEV_NONE;
    s->trip_latched = 0; s->need_manual_reset = false;
    for (int i=0;i<SAFE_NUM_CHAN;i++) s->fault_since[i] = 0;
    s->cfg = *cfg;
}

/* đặt lỗi nghiêm trọng nhất (ưu tiên: đã TRIP > WARN; trong TRIP theo thứ tự gọi) */
static void note(safety_sup_t *s, int code, safety_sev_t sev, int *first_trip_code){
    if (sev == SEV_TRIP && *first_trip_code == SF_NONE) *first_trip_code = code;
    if (sev > s->active_sev || (sev==s->active_sev && s->active_code==SF_NONE)){
        s->active_sev = sev; s->active_code = code;
    }
}

sys_state_t safety_sup_eval(safety_sup_t *s, const safety_input_t *in,
                            const safety_action_t *act, uint32_t now_ms){
    uint32_t trip_bits = 0; bool warn = false;
    int first_trip = SF_NONE;
    s->active_sev = SEV_NONE; s->active_code = SF_NONE;

    /* ===== kiểm theo thứ tự ưu tiên ===== */
    if (in->epo)        { trip_bits|=LB_EPO;  note(s,SF_EPO,SEV_TRIP,&first_trip); }
    if (!in->wd_ok)     { trip_bits|=LB_WD;   note(s,SF_WATCHDOG,SEV_TRIP,&first_trip); }
    if (!in->fuse_ok)   { trip_bits|=LB_FUSE; note(s,SF_FUSE,SEV_TRIP,&first_trip); }

    /* [流程告警] mức-quy-trình (A9): HARD = cần reset tay; comms = tự phục hồi */
    if (in->sys_power_loss)    { trip_bits|=LB_PROC; note(s,SF_SYS_POWER_LOSS,SEV_TRIP,&first_trip); }
    if (in->drycontact_open)   { trip_bits|=LB_PROC; note(s,SF_DRYCONTACT,SEV_TRIP,&first_trip); }
    if (in->estop_voltage)     { trip_bits|=LB_PROC; note(s,SF_ESTOP_VOLT,SEV_TRIP,&first_trip); }
    if (in->network_down)      { trip_bits|=LB_COMM; note(s,SF_NETWORK_DOWN,SEV_TRIP,&first_trip); }
    if (in->inspection_offline){ trip_bits|=LB_COMM; note(s,SF_INSPECT_OFFLINE,SEV_TRIP,&first_trip); }

    if (in->door_open){
        if (s->cfg.door_is_trip){ trip_bits|=LB_DOOR; note(s,SF_DOOR,SEV_TRIP,&first_trip); }
        else { warn=true; note(s,SF_DOOR,SEV_WARN,&first_trip); }
    }

    if (in->imd_kohm >= 0.0f){   /* <0 = IMD chưa lắp/chưa đọc -> bỏ qua */
        if (in->imd_kohm < s->cfg.imd_trip_kohm){ trip_bits|=LB_IMD; note(s,SF_IMD_TRIP,SEV_TRIP,&first_trip); }
        else if (in->imd_kohm < s->cfg.imd_warn_kohm){ warn=true; note(s,SF_IMD_WARN,SEV_WARN,&first_trip); }
    }

    for (int ch=0; ch<SAFE_NUM_CHAN; ch++){
        if (in->ov[ch]){ trip_bits|=LB_OV; note(s,SF_OVERV+ch,SEV_TRIP,&first_trip); }
        if (in->oc[ch]){ trip_bits|=LB_OC; note(s,SF_OVERC+ch,SEV_TRIP,&first_trip); }
        if (in->ot[ch]){ trip_bits|=LB_OT; note(s,SF_OVERT+ch,SEV_TRIP,&first_trip); }
        /* phát hiện contactor dính/hàn: lệnh MỞ nhưng fb còn ĐÓNG quá lâu */
        if (!in->contactor_cmd[ch] && in->contactor_fb[ch]){
            if (s->fault_since[ch] == 0) s->fault_since[ch] = (now_ms==0)?1:now_ms;
            if ((uint32_t)(now_ms - s->fault_since[ch]) > s->cfg.weld_ms){
                trip_bits|=LB_WELD; note(s,SF_CONTACTOR_WELD+ch,SEV_TRIP,&first_trip);
            }
        } else s->fault_since[ch] = 0;
    }

    /* edge: lỗi TRIP mới (chưa latch) -> báo */
    uint32_t new_trips = trip_bits & ~s->trip_latched;
    if (new_trips && act && act->on_fault)
        act->on_fault(first_trip, -1, SEV_TRIP, act->user);
    s->trip_latched |= trip_bits;

    /* lỗi cần reset tay: EPO, WELD, IMD_TRIP, WD + [流程告警] HARD (nguy hiểm/khó tự phục hồi) */
    if (trip_bits & (LB_EPO|LB_WELD|LB_IMD|LB_WD|LB_PROC)) s->need_manual_reset = true;

    /* ===== quyết trạng thái ===== */
    if (s->trip_latched){
        s->state = SYS_TRIPPED;
        if (act && act->force_all_safe) act->force_all_safe(act->user); /* idempotent */
        if (s->active_sev == SEV_NONE){ s->active_sev = SEV_TRIP; s->active_code = SF_EPO; }
    } else if (warn){
        s->state = SYS_WARNING;
    } else {
        s->state = SYS_NORMAL;
    }
    return s->state;
}

bool safety_ok_to_run(const safety_sup_t *s){ return s->state == SYS_NORMAL; }

bool safety_sup_ack(safety_sup_t *s, const safety_input_t *in){
    /* chỉ clear khi tín hiệu lỗi TRIP đã hết thật */
    bool still =
        in->epo || !in->wd_ok || !in->fuse_ok ||
        in->sys_power_loss || in->drycontact_open || in->estop_voltage ||
        in->network_down || in->inspection_offline ||
        (s->cfg.door_is_trip && in->door_open) ||
        (in->imd_kohm >= 0.0f && in->imd_kohm < s->cfg.imd_trip_kohm);
    for (int ch=0; ch<SAFE_NUM_CHAN && !still; ch++)
        if (in->ov[ch]||in->oc[ch]||in->ot[ch] ||
            (!in->contactor_cmd[ch] && in->contactor_fb[ch])) still = true;
    if (still) return false;
    s->trip_latched = 0; s->need_manual_reset = false;
    s->state = SYS_NORMAL; s->active_code = SF_NONE; s->active_sev = SEV_NONE;
    for (int i=0;i<SAFE_NUM_CHAN;i++) s->fault_since[i]=0;
    return true;
}

const char *safety_code_name(int code){
    if (code>=SF_OVERV && code<SF_OVERV+10) return "over voltage (HW)";
    if (code>=SF_OVERC && code<SF_OVERC+10) return "over current (HW)";
    if (code>=SF_OVERT && code<SF_OVERT+10) return "over temp (HW)";
    if (code>=SF_CONTACTOR_WELD && code<SF_CONTACTOR_WELD+10) return "contactor welded";
    switch(code){
        case SF_NONE: return "none"; case SF_EPO: return "E-STOP";
        case SF_DOOR: return "door interlock"; case SF_IMD_WARN: return "insulation low (warn)";
        case SF_IMD_TRIP: return "insulation critical"; case SF_FUSE: return "fuse";
        case SF_SYS_POWER_LOSS: return "system power loss"; case SF_DRYCONTACT: return "dry-contact open";
        case SF_ESTOP_VOLT: return "E-STOP voltage"; case SF_NETWORK_DOWN: return "network down";
        case SF_INSPECT_OFFLINE: return "module inspection offline";
        case SF_WATCHDOG: return "watchdog"; default: return "?";
    }
}
