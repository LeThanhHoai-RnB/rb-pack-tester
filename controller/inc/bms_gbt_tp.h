/*
 * bms_gbt_tp.h — Transport Protocol đa khung (J1939 BAM) cho GB/T 27930.
 * CLEAN-ROOM (Red-Blue): cơ chế từ CHUẨN CÔNG KHAI (SAE J1939-21 / GB/T 27930). KHÔNG chép A9.
 *
 * GB/T 27930 dùng BAM (quảng bá) cho khung dài (BRM 49B, BCP 13B, BCS 9B):
 *   TP.CM (PF=0xEC, PGN 0xEC00): [0x20=BAM, size_lo, size_hi, numPackets, 0xFF, pgn0, pgn1, pgn2]
 *   TP.DT (PF=0xEB, PGN 0xEB00): [seq(1..), 7 byte dữ liệu]
 *   PGN khung thật nằm ở byte 6-8 của TP.CM. Timeout thu 750ms; >=50ms giữa các khung.
 */
#ifndef RB_BMS_GBT_TP_H
#define RB_BMS_GBT_TP_H
#include <stdint.h>
#include <stdbool.h>
#include "bms_gbt_can.h"

#define GBT_TP_PF_CM     0xECu
#define GBT_TP_PF_DT     0xEBu
#define GBT_TP_CTRL_BAM  0x20u
#define GBT_TP_TIMEOUT_MS 750u
#define GBT_TP_MAXBUF    64      /* đủ cho khung GB/T dài nhất (BRM 49B) */

typedef struct { uint32_t id; uint8_t dlc; uint8_t data[8]; } gbt_canframe_t;

typedef enum {
    GBT_TP_IGNORED = 0,  /* không phải khung TP / không thuộc phiên hiện tại */
    GBT_TP_STARTED,      /* nhận BAM, bắt đầu phiên */
    GBT_TP_MORE,         /* nhận 1 DT, còn tiếp */
    GBT_TP_COMPLETE,     /* đủ -> đọc pgn/buf/total_size */
    GBT_TP_ABORT         /* lỗi seq / tràn / timeout */
} gbt_tp_status_t;

typedef struct {
    bool     active;
    uint8_t  src_sa;
    uint16_t total_size;
    uint8_t  num_packets, next_seq;
    uint32_t pgn;                 /* PGN khung thật đang gom */
    uint8_t  buf[GBT_TP_MAXBUF];
    uint16_t filled;
    uint32_t t_last;
} gbt_tp_rx_t;

static inline uint8_t gbt_pf(uint32_t id){ return (uint8_t)((id >> 16) & 0xFF); }

void gbt_tp_rx_init(gbt_tp_rx_t *r);
/* Nạp 1 khung CAN vào bộ gom. Khi trả COMPLETE: r->pgn/r->buf/r->total_size sẵn sàng. */
gbt_tp_status_t gbt_tp_rx_feed(gbt_tp_rx_t *r, uint32_t can_id, const uint8_t *data, int len, uint32_t now_ms);

/* PHÁT: dựng chuỗi khung BAM (TP.CM + các TP.DT) cho payload `data` (pgn, sa người gửi).
 * Ghi vào out[0..max-1]; trả SỐ khung đã dựng (0 nếu không đủ chỗ). */
int gbt_tp_tx_build(uint16_t pgn, uint8_t sa, const uint8_t *data, int len,
                    gbt_canframe_t *out, int max);

#endif /* RB_BMS_GBT_TP_H */
