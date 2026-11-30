#ifndef RB_DBC_ENGINE_H
#define RB_DBC_ENGINE_H
/* ---------------------------------------------------------------------------
 * dbc_engine.h — engine giải DBC TỔNG QUÁT (clean-room, của R&B tự viết)
 * Đọc bảng mô tả signal (data-driven) để giải nhiều loại pack — KHÔNG dùng
 * DBC của khách/hãng; DBC của anh tự định nghĩa.
 * ------------------------------------------------------------------------- */

#include <stdint.h>
#include <stddef.h>

typedef enum {
    RB_DBC_INTEL    = 0,   /* little-endian, LSB trước      */
    RB_DBC_MOTOROLA = 1    /* big-endian, MSB trước (giản lược) */
} rb_dbc_byte_order_t;

typedef struct {
    const char *name;         /* tên signal                */
    uint16_t    start_bit;    /* Intel: vị trí LSB; Motorola: vị trí MSB */
    uint8_t     length;       /* số bit (1..64)            */
    uint8_t     byte_order;   /* rb_dbc_byte_order_t       */
    uint8_t     is_signed;    /* 1 = có dấu                */
    double      scale;        /* factor                     */
    double      offset;       /* offset                     */
    double      min;          /* clamp dưới                 */
    double      max;          /* clamp trên                 */
} rb_dbc_signal_t;

typedef struct {
    const char            *name;         /* tên message              */
    uint32_t              can_id;        /* CAN ID (có thể kèm bit IDE/RTR nếu cần) */
    uint8_t               dlc;           /* độ dài frame                          */
    const rb_dbc_signal_t *signals;      /* bảng signal                            */
    uint8_t               num_signals;
} rb_dbc_message_t;

/* Giải 1 signal từ data thô -> giá trị vật lý. Trả 0 nếu ok, <0 nếu lỗi. */
int rb_dbc_decode_signal(const rb_dbc_signal_t *sig,
                         const uint8_t *data, uint8_t len, double *out);

/* Giải toàn bộ signal của 1 message vào out[] (đủ num_signals phần tử). */
int rb_dbc_decode_message(const rb_dbc_message_t *msg,
                          const uint8_t *data, uint8_t len, double *out);

/* Mã hoá 1 giá trị vật lý -> raw bit vào data[]. Trả 0 ok, <0 lỗi. */
int rb_dbc_encode_signal(const rb_dbc_signal_t *sig, double phys,
                         uint8_t *data, uint8_t len);

/* Mã hoá toàn bộ signal từ values[] (num_signals phần tử, theo thứ tự signal). */
int rb_dbc_encode_message(const rb_dbc_message_t *msg, const double *values,
                          uint8_t *data, uint8_t len);

#endif /* RB_DBC_ENGINE_H */
