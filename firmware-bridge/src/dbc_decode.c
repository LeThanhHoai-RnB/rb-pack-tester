/*
 * dbc_decode.c — Engine giải DBC tổng quát (CLEAN-ROOM, Red-Blue)
 * Thuần C, không phụ thuộc HAL -> unit-test được trên PC (gcc).
 */
#include "dbc_decode.h"

/* Trích 'length' bit bắt đầu tại start_bit từ payload.
 * LE (Intel): start_bit tính theo LSB-first toàn chuỗi bit (bit i = byte i/8, bit i%8).
 * BE (Motorola): start_bit là MSB của signal; ta duyệt giảm dần.
 * Trả raw (chưa dấu). length 1..64. */
uint64_t dbc_extract_bits(const uint8_t *data, uint8_t data_len,
                          uint16_t start_bit, uint8_t length, dbc_endian_t endian)
{
    uint64_t raw = 0;
    if (length == 0 || length > 64) return 0;

    if (endian == DBC_LE) {
        for (uint8_t i = 0; i < length; i++) {
            uint16_t bit = (uint16_t)(start_bit + i);
            uint16_t byte = bit >> 3;
            if (byte >= data_len) break;
            uint8_t  b = (data[byte] >> (bit & 7)) & 1u;
            raw |= ((uint64_t)b) << i;
        }
    } else { /* DBC_BE (Motorola, MSB-first) */
        /* start_bit là bit MSB của signal (đánh số kiểu DBC Motorola: trong mỗi byte
         * MSB=7..LSB=0; byte tăng dần). Ta đọc từ MSB xuống. */
        int16_t bit = (int16_t)start_bit;
        for (uint8_t i = 0; i < length; i++) {
            uint16_t byte = (uint16_t)(bit >> 3);
            if (byte < data_len) {
                uint8_t b = (data[byte] >> (bit & 7)) & 1u;
                raw = (raw << 1) | b;
            } else {
                raw = (raw << 1);
            }
            /* sang bit kế theo thứ tự Motorola: giảm trong byte, hết byte thì sang byte sau MSB */
            if ((bit & 7) == 0) bit += 15;   /* nhảy sang MSB của byte kế */
            else                bit -= 1;
        }
    }
    return raw;
}

int64_t dbc_sign_extend(uint64_t raw, uint8_t length)
{
    if (length == 0 || length >= 64) return (int64_t)raw;
    uint64_t sign_bit = (uint64_t)1 << (length - 1);
    if (raw & sign_bit) {
        uint64_t mask = ~(((uint64_t)1 << length) - 1);
        return (int64_t)(raw | mask);
    }
    return (int64_t)raw;
}

static void decode_one_message(const dbc_message_t *m,
                               const uint8_t *data, uint8_t len,
                               dbc_sig_state_t *msg_states, uint32_t now_ms)
{
    for (uint16_t s = 0; s < m->signal_count; s++) {
        const dbc_signal_t *sig = &m->signals[s];
        uint64_t raw = dbc_extract_bits(data, len, sig->start_bit, sig->length, sig->endian);
        double scaled;
        if (sig->sign == DBC_SIGNED)
            scaled = (double)dbc_sign_extend(raw, sig->length);
        else
            scaled = (double)raw;
        scaled = scaled * (double)sig->factor + (double)sig->offset;

        dbc_sig_state_t *st = &msg_states[s];
        st->value   = (float)scaled;
        st->last_ms = now_ms;
        st->flags   = DBC_FLAG_RECEIVED;
        if (scaled >= (double)sig->min_phys && scaled <= (double)sig->max_phys)
            st->flags |= DBC_FLAG_VALID;
    }
}

void dbc_decode_frame(const dbc_message_t *msgtab, uint16_t msg_count,
                      uint32_t id, bool extended, const uint8_t *data, uint8_t len,
                      dbc_sig_state_t *states, uint32_t now_ms)
{
    uint16_t base = 0;
    for (uint16_t i = 0; i < msg_count; i++) {
        const dbc_message_t *m = &msgtab[i];
        if (m->extended == extended && ((id & m->id_mask) == (m->can_id & m->id_mask))) {
            decode_one_message(m, data, len, &states[base], now_ms);
            return; /* 1 ID -> 1 message */
        }
        base += m->signal_count;
    }
    /* ID không khớp bảng -> bỏ qua (có thể đếm để debug) */
}

void dbc_mark_stale(const dbc_message_t *msgtab, uint16_t msg_count,
                    dbc_sig_state_t *states, uint32_t now_ms)
{
    uint16_t base = 0;
    for (uint16_t i = 0; i < msg_count; i++) {
        const dbc_message_t *m = &msgtab[i];
        for (uint16_t s = 0; s < m->signal_count; s++) {
            dbc_sig_state_t *st = &states[base + s];
            if ((st->flags & DBC_FLAG_RECEIVED) &&
                (uint32_t)(now_ms - st->last_ms) > m->timeout_ms) {
                st->flags |= DBC_FLAG_STALE;
                st->flags &= (uint8_t)~DBC_FLAG_VALID;
            }
        }
        base += m->signal_count;
    }
}

uint16_t dbc_total_signals(const dbc_message_t *msgtab, uint16_t msg_count)
{
    uint16_t n = 0;
    for (uint16_t i = 0; i < msg_count; i++) n += msgtab[i].signal_count;
    return n;
}
