/*
 * dbc_table_example.c — BẢNG DBC MẪU (CLEAN-ROOM, tự định nghĩa cho pack của Red-Blue)
 * Đây là ví dụ các signal BMS phổ biến. Thay bằng DBC thật của anh.
 * KHÔNG dùng DBC của VinFast/bên khác.
 */
#include "dbc_decode.h"

/* Ví dụ: 1 message trạng thái pack @ ID 0x100 (ext), payload 8 byte.
 *  - PackVoltage  : byte0..1, 16bit LE, unsigned, 0.1 V,   0..1000 V
 *  - PackCurrent  : byte2..3, 16bit LE, signed,   0.1 A, -200..200 A
 *  - SOC          : byte4,    8bit  LE, unsigned, 0.5 %,   0..100 %
 *  - MaxCellTemp  : byte5,    8bit  LE, signed,   1 degC, -40..125
 *  - MinCellV     : byte6..7(12bit) LE, unsigned, 1 mV,   0..5000 mV
 */
static const dbc_signal_t pack_sigs[] = {
    { "PackVoltage", 0,  16, DBC_LE, DBC_UNSIGNED, 0.1f,  0.0f,    0.0f, 1000.0f },
    { "PackCurrent", 16, 16, DBC_LE, DBC_SIGNED,   0.1f,  0.0f, -200.0f,  200.0f },
    { "SOC",         32,  8, DBC_LE, DBC_UNSIGNED, 0.5f,  0.0f,    0.0f,  100.0f },
    { "MaxCellTemp", 40,  8, DBC_LE, DBC_SIGNED,   1.0f,  0.0f,  -40.0f,  125.0f },
    { "MinCellmV",   48, 12, DBC_LE, DBC_UNSIGNED, 1.0f,  0.0f,    0.0f, 5000.0f },
};

/* message trạng thái lỗi @ ID 0x101 */
static const dbc_signal_t fault_sigs[] = {
    { "FaultFlags",  0, 16, DBC_LE, DBC_UNSIGNED, 1.0f, 0.0f, 0.0f, 65535.0f },
    { "HV_Status",  16,  2, DBC_LE, DBC_UNSIGNED, 1.0f, 0.0f, 0.0f, 3.0f },
    { "Heartbeat",  24,  8, DBC_LE, DBC_UNSIGNED, 1.0f, 0.0f, 0.0f, 255.0f },
};

const dbc_message_t g_dbc_table[] = {
    { 0x100, 0x1FFFFFFF, true, 8, (uint16_t)(sizeof(pack_sigs)/sizeof(pack_sigs[0])),  pack_sigs,  200 },
    { 0x101, 0x1FFFFFFF, true, 8, (uint16_t)(sizeof(fault_sigs)/sizeof(fault_sigs[0])), fault_sigs, 500 },
};
const uint16_t g_dbc_table_count = (uint16_t)(sizeof(g_dbc_table)/sizeof(g_dbc_table[0]));
