/* Auto-generated from DBC (clean-room R&B) - DO NOT EDIT. */
#ifndef RB_DBC_TABLE_H
#define RB_DBC_TABLE_H
#include "dbc_engine.h"

static const rb_dbc_signal_t s_sig_RB_BmsStatus[] = {
    {"heartbeat", 0, 8, RB_DBC_INTEL, 0, 1.0, 0.0, 0.0, 255.0},
    {"status", 8, 8, RB_DBC_INTEL, 0, 1.0, 0.0, 0.0, 255.0},
    {"soc", 16, 16, RB_DBC_INTEL, 0, 0.1, 0.0, 0.0, 100.0},
};
static const rb_dbc_message_t s_msg_RB_BmsStatus = {"RB_BmsStatus", 0x100u, 8, s_sig_RB_BmsStatus, 3};

static const rb_dbc_signal_t s_sig_RB_PackVoltCurr[] = {
    {"pack_voltage", 7, 16, RB_DBC_MOTOROLA, 0, 0.001, 0.0, 0.0, 1000.0},
    {"pack_current", 23, 16, RB_DBC_MOTOROLA, 1, 0.1, 0.0, -1500.0, 1500.0},
};
static const rb_dbc_message_t s_msg_RB_PackVoltCurr = {"RB_PackVoltCurr", 0x101u, 8, s_sig_RB_PackVoltCurr, 2};

static const rb_dbc_signal_t s_sig_RB_PackTemp[] = {
    {"pack_temp", 0, 8, RB_DBC_INTEL, 1, 1.0, -40.0, -40.0, 215.0},
    {"temp_min", 8, 8, RB_DBC_INTEL, 1, 1.0, -40.0, -40.0, 215.0},
    {"temp_max", 16, 8, RB_DBC_INTEL, 1, 1.0, -40.0, -40.0, 215.0},
};
static const rb_dbc_message_t s_msg_RB_PackTemp = {"RB_PackTemp", 0x102u, 8, s_sig_RB_PackTemp, 3};

static const rb_dbc_signal_t s_sig_RB_CellVolt0[] = {
    {"cell_00", 0, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_01", 16, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_02", 32, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_03", 48, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
};
static const rb_dbc_message_t s_msg_RB_CellVolt0 = {"RB_CellVolt0", 0x110u, 8, s_sig_RB_CellVolt0, 4};

static const rb_dbc_signal_t s_sig_RB_CellVolt1[] = {
    {"cell_04", 0, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_05", 16, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_06", 32, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_07", 48, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
};
static const rb_dbc_message_t s_msg_RB_CellVolt1 = {"RB_CellVolt1", 0x111u, 8, s_sig_RB_CellVolt1, 4};

static const rb_dbc_signal_t s_sig_RB_CellVolt2[] = {
    {"cell_08", 0, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_09", 16, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_10", 32, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_11", 48, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
};
static const rb_dbc_message_t s_msg_RB_CellVolt2 = {"RB_CellVolt2", 0x112u, 8, s_sig_RB_CellVolt2, 4};

static const rb_dbc_signal_t s_sig_RB_CellVolt3[] = {
    {"cell_12", 0, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_13", 16, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_14", 32, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
    {"cell_15", 48, 16, RB_DBC_INTEL, 0, 0.0001, 0.0, 0.0, 5.0},
};
static const rb_dbc_message_t s_msg_RB_CellVolt3 = {"RB_CellVolt3", 0x113u, 8, s_sig_RB_CellVolt3, 4};

static const rb_dbc_message_t *const s_dbc_table[] = {
    &s_msg_RB_BmsStatus,
    &s_msg_RB_PackVoltCurr,
    &s_msg_RB_PackTemp,
    &s_msg_RB_CellVolt0,
    &s_msg_RB_CellVolt1,
    &s_msg_RB_CellVolt2,
    &s_msg_RB_CellVolt3,
};
static const int s_dbc_table_size = 7;

#endif /* RB_DBC_TABLE_H */
