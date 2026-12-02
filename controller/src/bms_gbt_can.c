/*
 * bms_gbt_can.c — Bảng khung GB/T 27930 + phân loại CAN-ID. CLEAN-ROOM (Red-Blue).
 * Nguồn số: GB/T 27930-2015/2023 (A-class). CAN-ID = prio<<26 | PF<<16 | DA<<8 | SA.
 *   charger(SECC)=0x56, BMS(EVCC)=0xF4. dlc=0 nghĩa là biến đổi/đa khung (TP).
 */
#include "bms_gbt_can.h"

/* Bảng tra: id/dlc/period/priority/tp theo chuẩn. (BMV/BMT/BSP = cell data tùy chọn, chưa đưa vào.) */
static const gbt_frame_def_t FRAMES[] = {
    /* charger -> vehicle */
    { GBT_CHM, 0x1826F456u, 3, 250, 6, false },
    { GBT_CRM, 0x1801F456u, 8, 250, 6, false },
    { GBT_CTS, 0x1807F456u, 7, 500, 6, false },
    { GBT_CML, 0x1808F456u, 8, 250, 6, false },
    { GBT_CRO, 0x100AF456u, 1, 250, 4, false },
    { GBT_CCS, 0x1812F456u, 7,  50, 6, false },
    { GBT_CST, 0x101AF456u, 4,  10, 4, false },
    { GBT_CSD, 0x181DF456u, 8, 250, 6, false },
    { GBT_CEM, 0x081FF456u, 4, 250, 2, false },
    /* vehicle -> charger */
    { GBT_BHM, 0x182756F4u, 2, 250, 6, false },
    { GBT_BRM, 0x1C0256F4u, 0, 250, 7, true  },  /* 49B qua TP */
    { GBT_BCP, 0x1C0656F4u, 0, 500, 7, true  },  /* 13B qua TP */
    { GBT_BRO, 0x100956F4u, 1, 250, 4, false },
    { GBT_BCL, 0x181056F4u, 5,  50, 6, false },
    { GBT_BCS, 0x1C1156F4u, 0, 250, 7, true  },  /* 9B qua TP */
    { GBT_BSM, 0x181356F4u, 7, 250, 6, false },
    { GBT_BST, 0x101956F4u, 4,  10, 4, false },
    { GBT_BSD, 0x181C56F4u, 8, 250, 6, false },
    { GBT_BEM, 0x081E56F4u, 4, 250, 2, false },
};
#define NFRAMES (sizeof(FRAMES)/sizeof(FRAMES[0]))

const gbt_frame_def_t *gbt_frame_def(gbt_msg_t msg){
    for (size_t i = 0; i < NFRAMES; i++) if (FRAMES[i].msg == msg) return &FRAMES[i];
    return NULL;
}

gbt_msg_t gbt_can_classify(uint32_t can_id){
    for (size_t i = 0; i < NFRAMES; i++) if (FRAMES[i].can_id == can_id) return FRAMES[i].msg;
    return GBT_MSG_NONE;
}

uint32_t gbt_can_tx_id(gbt_msg_t msg){
    const gbt_frame_def_t *d = gbt_frame_def(msg);
    return d ? d->can_id : 0u;
}

gbt_msg_t gbt_pgn_to_msg(uint32_t pgn){
    for (size_t i = 0; i < NFRAMES; i++){
        uint16_t p = (uint16_t)((((FRAMES[i].can_id >> 16) & 0xFFu)) << 8);
        if (p == (uint16_t)(pgn & 0xFFFF)) return FRAMES[i].msg;
    }
    return GBT_MSG_NONE;
}
