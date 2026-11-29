/*
 * comm_proto.c — parse/build khung CAN controller<->DC/DC (OS-free). CLEAN-ROOM (Red-Blue).
 */
#include "comm_proto.h"

static int16_t be16(const uint8_t *p){ return (int16_t)((p[0]<<8) | p[1]); }

int comm_parse_cmd(const uint8_t *d, int len, dcdc_cmd_t *cmd){
    if (len < 2) return 0;
    if (d[0] == 0xFF){ cmd->enable = (d[1] != 0); return 2; }
    if (len < 7) return 0;
    float value = be16(d+1) * DCDC_SCALE;
    float vlim  = be16(d+3) * DCDC_SCALE;
    float ilim  = be16(d+5) * DCDC_SCALE;
    cmd->v_limit = vlim; cmd->i_limit = ilim;
    switch (d[0]){
        case 'I': cmd->dir=DIR_CHARGE; cmd->i_set=value; cmd->v_set=vlim; cmd->p_set=0.0f; break; /* CC, cắt ở vlim */
        case 'V': cmd->dir=DIR_CHARGE; cmd->v_set=value; cmd->i_set=ilim; cmd->p_set=0.0f; break; /* CV */
        case 'P': cmd->dir=DIR_CHARGE; cmd->p_set=value; cmd->v_set=vlim; cmd->i_set=ilim; break; /* CP */
        default: return 0;
    }
    return 1;
}

int comm_build_meas(uint8_t *d, float v, float i){
    int16_t rv = (int16_t)(v / DCDC_SCALE);
    int16_t ri = (int16_t)(i / DCDC_SCALE);
    d[0]=(uint8_t)(rv>>8); d[1]=(uint8_t)rv;
    d[2]=(uint8_t)(ri>>8); d[3]=(uint8_t)ri;
    return 4;
}
