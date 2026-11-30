/*
 * bms_gbt_can.h — Lớp CAN cho GB/T 27930: dựng/giải CAN-ID 29-bit (kiểu J1939) + bảng PGN/ID/DLC.
 * CLEAN-ROOM (Red-Blue): số liệu từ CHUẨN CÔNG KHAI GB/T 27930-2015/2023 (A-class), KHÔNG chép A9.
 *
 * Địa chỉ: SECC/充电机 (charger) = 0x56 ; EVCC/BMS (vehicle) = 0xF4.
 * CAN-ID (29-bit) = (priority<<26) | (PF<<16) | (DA<<8) | SA.  PGN(dạng trang) = PF<<8.
 * Dùng chung với bms_gbt.{h,c}: RX frame -> gbt_can_classify(id) -> gbt_on_rx(msg);
 *                               TX: gbt_tick(...) -> msg -> gbt_frame_def(msg)->id.
 */
#ifndef RB_BMS_GBT_CAN_H
#define RB_BMS_GBT_CAN_H
#include <stdint.h>
#include <stdbool.h>
#include <stddef.h>
#include "bms_gbt.h"

#define GBT_ADDR_CHARGER 0x56u   /* SECC */
#define GBT_ADDR_BMS     0xF4u   /* EVCC */

/* Dựng CAN-ID 29-bit từ (priority, PF, DA, SA). */
static inline uint32_t gbt_build_id(uint8_t prio, uint8_t pf, uint8_t da, uint8_t sa){
    return ((uint32_t)(prio & 7) << 26) | ((uint32_t)pf << 16) | ((uint32_t)da << 8) | sa;
}

typedef struct {
    gbt_msg_t msg;
    uint32_t  can_id;     /* CAN-ID 29-bit đầy đủ (GB/T 27930) */
    uint8_t   dlc;        /* độ dài byte (0 = biến đổi/TP) */
    uint16_t  period_ms;  /* chu kỳ phát theo chuẩn */
    uint8_t   priority;   /* ưu tiên (bit 28-26) */
    bool      tp;         /* true = dùng transport-protocol đa khung */
} gbt_frame_def_t;

/* Tra định nghĩa khung theo loại; NULL nếu không có. */
const gbt_frame_def_t *gbt_frame_def(gbt_msg_t msg);
/* Phân loại 1 CAN-ID nhận được -> gbt_msg_t (GBT_MSG_NONE nếu không khớp). */
gbt_msg_t gbt_can_classify(uint32_t can_id);
/* CAN-ID để PHÁT 1 khung charger (0 nếu không có). */
uint32_t  gbt_can_tx_id(gbt_msg_t msg);
/* Map PGN (dạng PF<<8, vd 0x0200=BRM) -> gbt_msg_t; dùng sau khi gom TP xong. */
gbt_msg_t gbt_pgn_to_msg(uint32_t pgn);

#endif /* RB_BMS_GBT_CAN_H */
