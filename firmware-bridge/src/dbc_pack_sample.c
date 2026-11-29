/*
 * dbc_pack_sample.c — Bảng DBC pack MẪU đầy đủ (CLEAN-ROOM, Red-Blue). Khớp dbc/rb_pack.dbc.
 * Thay dbc_table_example.c khi dùng pack đầy đủ. Thay bằng DBC thật của pack anh.
 */
#include "dbc_decode.h"

/* 0x100 BMS_PackState */
static const dbc_signal_t sig_state[] = {
    { "PackVoltage", 0,  16, DBC_LE, DBC_UNSIGNED, 0.1f,  0, 0,    1000 },
    { "PackCurrent", 16, 16, DBC_LE, DBC_SIGNED,   0.1f,  0, -500, 500 },
    { "SOC",         32, 16, DBC_LE, DBC_UNSIGNED, 0.01f, 0, 0,    100 },
    { "SOH",         48, 8,  DBC_LE, DBC_UNSIGNED, 1.0f,  0, 0,    100 },
};
/* 0x101 BMS_Limits */
static const dbc_signal_t sig_limits[] = {
    { "CCL",         0,  16, DBC_LE, DBC_UNSIGNED, 0.1f, 0, 0, 500 },
    { "DCL",         16, 16, DBC_LE, DBC_UNSIGNED, 0.1f, 0, 0, 500 },
    { "VmaxCharge",  32, 16, DBC_LE, DBC_UNSIGNED, 0.1f, 0, 0, 1000 },
    { "VminDisch",   48, 16, DBC_LE, DBC_UNSIGNED, 0.1f, 0, 0, 1000 },
};
/* 0x102 BMS_Cells */
static const dbc_signal_t sig_cells[] = {
    { "MaxCellV", 0,  16, DBC_LE, DBC_UNSIGNED, 0.001f, 0, 0, 5 },
    { "MinCellV", 16, 16, DBC_LE, DBC_UNSIGNED, 0.001f, 0, 0, 5 },
    { "MaxCellIdx", 32, 8, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 255 },
    { "MinCellIdx", 40, 8, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 255 },
    { "CellCount", 48, 16, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 1000 },
};
/* 0x103 BMS_Temps */
static const dbc_signal_t sig_temps[] = {
    { "MaxCellTemp", 0,  8, DBC_LE, DBC_SIGNED, 1.0f, 0, -40, 125 },
    { "MinCellTemp", 8,  8, DBC_LE, DBC_SIGNED, 1.0f, 0, -40, 125 },
    { "MaxTempIdx",  16, 8, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 255 },
    { "MinTempIdx",  24, 8, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 255 },
    { "AvgTemp",     32, 8, DBC_LE, DBC_SIGNED, 1.0f, 0, -40, 125 },
    { "TempSensCnt", 40, 8, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 255 },
};
/* 0x104 BMS_Status */
static const dbc_signal_t sig_status[] = {
    { "HV_Status",    0,  2, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 3 },
    { "ContactorPos", 2,  1, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 1 },
    { "ContactorNeg", 3,  1, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 1 },
    { "PrechargeRly", 4,  1, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 1 },
    { "Balancing",    5,  1, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 1 },
    { "ChargeAllow",  6,  1, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 1 },
    { "DischAllow",   7,  1, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 1 },
    { "FaultFlags",   8,  16, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 65535 },
    { "IsolationkOhm",24, 16, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 65535 },
    { "Heartbeat",    40, 8, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 255 },
    { "LifeCounter",  48, 8, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 255 },
};
/* 0x105 BMS_Energy */
static const dbc_signal_t sig_energy[] = {
    { "RemainAh", 0,  16, DBC_LE, DBC_UNSIGNED, 0.1f, 0, 0, 6000 },
    { "FullAh",   16, 16, DBC_LE, DBC_UNSIGNED, 0.1f, 0, 0, 6000 },
    { "RemainkWh",32, 16, DBC_LE, DBC_UNSIGNED, 0.1f, 0, 0, 6000 },
    { "CycleCnt", 48, 16, DBC_LE, DBC_UNSIGNED, 1.0f, 0, 0, 65535 },
};

#define NSIG(a) (uint16_t)(sizeof(a)/sizeof((a)[0]))
const dbc_message_t g_dbc_table[] = {
    { 0x100, 0x1FFFFFFF, true, 8, NSIG(sig_state),  sig_state,  200 },
    { 0x101, 0x1FFFFFFF, true, 8, NSIG(sig_limits), sig_limits, 500 },
    { 0x102, 0x1FFFFFFF, true, 8, NSIG(sig_cells),  sig_cells,  500 },
    { 0x103, 0x1FFFFFFF, true, 8, NSIG(sig_temps),  sig_temps,  1000 },
    { 0x104, 0x1FFFFFFF, true, 8, NSIG(sig_status), sig_status, 200 },
    { 0x105, 0x1FFFFFFF, true, 8, NSIG(sig_energy), sig_energy, 1000 },
};
const uint16_t g_dbc_table_count = (uint16_t)(sizeof(g_dbc_table)/sizeof(g_dbc_table[0]));
