/*
 * dbc_decode.h — Engine giải DBC tổng quát (CLEAN-ROOM, của Red-Blue)
 * Table-driven: nạp bảng signal của anh, giải khung CAN-FD -> giá trị vật lý + cờ hợp lệ.
 * KHÔNG dùng/chép code hay DBC của bên thứ ba. Tự thiết kế.
 */
#ifndef RB_DBC_DECODE_H
#define RB_DBC_DECODE_H

#include <stdint.h>
#include <stdbool.h>

#ifdef __cplusplus
extern "C" {
#endif

typedef enum { DBC_LE = 0, DBC_BE = 1 } dbc_endian_t;   /* byte order của signal */
typedef enum { DBC_UNSIGNED = 0, DBC_SIGNED = 1 } dbc_sign_t;

/* Mô tả 1 signal trong 1 message (phys = raw*factor + offset) */
typedef struct {
    const char  *name;        /* để log/debug, không bắt buộc */
    uint16_t     start_bit;   /* vị trí bit bắt đầu trong payload (0 = LSB byte 0) */
    uint8_t      length;      /* số bit (1..64) */
    dbc_endian_t endian;
    dbc_sign_t   sign;
    float        factor;
    float        offset;
    float        min_phys;    /* ngưỡng hợp lệ (phys) */
    float        max_phys;
} dbc_signal_t;

/* Mô tả 1 message BMS */
typedef struct {
    uint32_t            can_id;       /* ID so khớp (sau khi mask) */
    uint32_t            id_mask;      /* thường 0x1FFFFFFF (ext) hoặc 0x7FF (std) */
    bool                extended;     /* 29-bit? */
    uint8_t             dlc_bytes;    /* độ dài payload kỳ vọng (CAN-FD tới 64) */
    uint16_t            signal_count;
    const dbc_signal_t *signals;
    uint16_t            timeout_ms;   /* quá hạn -> cờ stale */
} dbc_message_t;

/* Trạng thái giải mã của 1 signal (controller sẽ đọc mảng này qua SPI) */
#define DBC_FLAG_RECEIVED  0x01
#define DBC_FLAG_VALID     0x02   /* nằm trong [min,max] */
#define DBC_FLAG_STALE     0x04   /* quá timeout_ms không cập nhật */

typedef struct {
    float    value;     /* giá trị vật lý đã giải */
    uint8_t  flags;     /* DBC_FLAG_* */
    uint32_t last_ms;   /* mốc nhận gần nhất */
} dbc_sig_state_t;

/* --- API --- */

/* Giải 1 khung CAN-FD nhận được. states[] phẳng theo thứ tự signal của toàn bảng
 * (msg0.sig0, msg0.sig1, ..., msg1.sig0, ...). now_ms = tick hiện tại (ms). */
void dbc_decode_frame(const dbc_message_t *msgtab, uint16_t msg_count,
                      uint32_t id, bool extended, const uint8_t *data, uint8_t len,
                      dbc_sig_state_t *states, uint32_t now_ms);

/* Quét stale toàn bảng (gọi định kỳ trong main loop). */
void dbc_mark_stale(const dbc_message_t *msgtab, uint16_t msg_count,
                    dbc_sig_state_t *states, uint32_t now_ms);

/* Tổng số signal trong bảng (để cấp phát states[]). */
uint16_t dbc_total_signals(const dbc_message_t *msgtab, uint16_t msg_count);

/* --- Low-level (tách để unit-test được trên PC) --- */
uint64_t dbc_extract_bits(const uint8_t *data, uint8_t data_len,
                          uint16_t start_bit, uint8_t length, dbc_endian_t endian);
int64_t  dbc_sign_extend(uint64_t raw, uint8_t length);

#ifdef __cplusplus
}
#endif
#endif /* RB_DBC_DECODE_H */
