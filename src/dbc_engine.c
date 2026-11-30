#include "dbc_engine.h"

/* ---------------------------------------------------------------------------
 * Engine DBC (clean-room R&B): decode + encode, dùng CHUNG 1 hàm vị trí bit
 * để encode/decode luôn nhất quán (round-trip đúng).
 *
 *  - Intel (little-endian): start_bit là LSB; bit tăng dần qua byte.
 *  - Motorola (big-endian, MSB): start_bit là MSB; bit giảm dần trong byte chứa
 *    MSB rồi "sawtooth" sang byte cao hơn (bit 7 -> 0).
 *    start_bit=7,  len=16 -> (data[0]<<8)|data[1]
 *    start_bit=23, len=16 -> (data[2]<<8)|data[3]
 * ------------------------------------------------------------------------- */

/* Vị trí (byte,bit) của signal bit i_lsb (0 = LSB). */
static void rb_bit_pos(uint16_t start_bit, uint8_t length, uint8_t order,
                       uint8_t i_lsb, uint8_t *out_byte, uint8_t *out_bit)
{
    if (order == RB_DBC_INTEL) {
        uint16_t bp = (uint16_t)(start_bit + i_lsb);
        *out_byte = (uint8_t)(bp >> 3);
        *out_bit  = (uint8_t)(bp & 0x07u);
    } else {
        uint8_t start_byte        = (uint8_t)(start_bit / 8);
        uint8_t start_bit_in_byte = (uint8_t)(start_bit % 8);
        uint8_t first_byte_bits   = (uint8_t)(start_bit_in_byte + 1);
        uint8_t msb_idx           = (uint8_t)(length - 1 - i_lsb);  /* 0 = MSB */

        if (msb_idx < first_byte_bits) {
            *out_byte = start_byte;
            *out_bit  = (uint8_t)(start_bit_in_byte - msb_idx);
        } else {
            uint8_t k = (uint8_t)(msb_idx - first_byte_bits);
            *out_byte = (uint8_t)(start_byte + k / 8 + 1);
            *out_bit  = (uint8_t)(7 - (k % 8));
        }
    }
}

static uint64_t rb_extract_bits(const uint8_t *data, uint8_t len,
                                uint16_t start_bit, uint8_t length, uint8_t order)
{
    uint64_t v = 0;
    for (uint8_t i = 0; i < length; i++) {
        uint8_t byte, bit;
        rb_bit_pos(start_bit, length, order, i, &byte, &bit);
        if (byte < len && (data[byte] & (uint8_t)(1u << bit))) {
            v |= (1ULL << i);
        }
    }
    return v;
}

static void rb_insert_bits(uint64_t raw, uint8_t len,
                           uint16_t start_bit, uint8_t length, uint8_t order,
                           uint8_t *data)
{
    for (uint8_t i = 0; i < length; i++) {
        uint8_t byte, bit;
        rb_bit_pos(start_bit, length, order, i, &byte, &bit);
        if (byte >= len) break;
        if (raw & (1ULL << i)) {
            data[byte] |= (uint8_t)(1u << bit);
        } else {
            data[byte] &= (uint8_t)~(1u << bit);
        }
    }
}

int rb_dbc_decode_signal(const rb_dbc_signal_t *sig,
                         const uint8_t *data, uint8_t len, double *out)
{
    if (!sig || !data || !out || sig->length == 0 || sig->length > 63) {
        return -1;
    }

    uint64_t raw = rb_extract_bits(data, len, sig->start_bit, sig->length,
                                   (uint8_t)sig->byte_order);

    /* sign-extend nếu có dấu */
    if (sig->is_signed && sig->length < 63) {
        uint64_t sign_bit = 1ULL << (sig->length - 1);
        if (raw & sign_bit) {
            raw |= ~((1ULL << sig->length) - 1ULL);
        }
    }

    double phys = (double)(int64_t)raw * sig->scale + sig->offset;

    if (phys < sig->min) phys = sig->min;
    if (phys > sig->max) phys = sig->max;

    *out = phys;
    return 0;
}

int rb_dbc_decode_message(const rb_dbc_message_t *msg,
                          const uint8_t *data, uint8_t len, double *out)
{
    if (!msg || !data || !out) return -1;

    for (uint8_t i = 0; i < msg->num_signals; i++) {
        if (rb_dbc_decode_signal(&msg->signals[i], data, len, &out[i]) != 0) {
            return -1;
        }
    }
    return 0;
}

int rb_dbc_encode_signal(const rb_dbc_signal_t *sig, double phys,
                         uint8_t *data, uint8_t len)
{
    if (!sig || !data || sig->length == 0 || sig->length > 63) {
        return -1;
    }

    double raw_d = (phys - sig->offset) / sig->scale;
    int64_t raw  = (int64_t)(raw_d >= 0.0 ? raw_d + 0.5 : raw_d - 0.5);

    /* clamp raw vào dải biểu diễn được */
    if (sig->is_signed) {
        int64_t min_raw = -(1LL << (sig->length - 1));
        int64_t max_raw = (1LL << (sig->length - 1)) - 1;
        if (raw < min_raw) raw = min_raw;
        if (raw > max_raw) raw = max_raw;
    } else {
        uint64_t max_raw = (1ULL << sig->length) - 1;
        if (raw < 0) raw = 0;
        if ((uint64_t)raw > max_raw) raw = (int64_t)max_raw;
    }

    uint64_t bits = (uint64_t)raw & ((1ULL << sig->length) - 1);
    rb_insert_bits(bits, len, sig->start_bit, sig->length,
                   (uint8_t)sig->byte_order, data);
    return 0;
}

int rb_dbc_encode_message(const rb_dbc_message_t *msg, const double *values,
                          uint8_t *data, uint8_t len)
{
    if (!msg || !values || !data) return -1;

    for (uint8_t i = 0; i < msg->num_signals; i++) {
        if (rb_dbc_encode_signal(&msg->signals[i], values[i], data, len) != 0) {
            return -1;
        }
    }
    return 0;
}
