/*
 * comm_proto.h — Giao thức CAN giữa CONTROLLER và MODULE DC/DC (phía module=slave).
 * CLEAN-ROOM (Red-Blue). KHỚP controller/src/power_ctrl.c (HW_DCDC_TX/RXID, scale 0.1, big-endian).
 */
#ifndef RB_COMM_PROTO_H
#define RB_COMM_PROTO_H
#include <stdint.h>
#include "control_loop.h"

#define DCDC_SCALE 0.1f

/* parse khung lệnh 8 byte từ controller.
 *  d[0]=='I'/'V'/'P' -> setpoint (cập nhật cmd), trả 1
 *  d[0]==0xFF        -> on/off (d[1]), cập nhật cmd->enable, trả 2
 *  khác -> 0 (bỏ qua) */
int comm_parse_cmd(const uint8_t *d, int len, dcdc_cmd_t *cmd);

/* dựng khung đo 4 byte (v,i) gửi về controller (RXID). trả độ dài. */
int comm_build_meas(uint8_t *d, float v, float i);

#endif /* RB_COMM_PROTO_H */
