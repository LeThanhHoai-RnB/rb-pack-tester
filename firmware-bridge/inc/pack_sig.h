/*
 * pack_sig.h — Chỉ số signal (phẳng) của DBC pack mẫu, khớp dbc/rb_pack.dbc + dbc_pack_sample.c.
 * CLEAN-ROOM (Red-Blue). Controller dùng các SIG_* này để diễn giải khung SPI.
 */
#ifndef RB_PACK_SIG_H
#define RB_PACK_SIG_H
enum {
    /* BMS_PackState 0x100 */
    PS_PACK_V = 0, PS_PACK_I, PS_SOC, PS_SOH,
    /* BMS_Limits 0x101 */
    PS_CCL, PS_DCL, PS_VMAX_CHG, PS_VMIN_DIS,
    /* BMS_Cells 0x102 */
    PS_CELL_VMAX, PS_CELL_VMIN, PS_CELL_IMAX, PS_CELL_IMIN, PS_CELL_COUNT,
    /* BMS_Temps 0x103 */
    PS_TMAX, PS_TMIN, PS_TMAX_IDX, PS_TMIN_IDX, PS_TAVG, PS_TSENS_CNT,
    /* BMS_Status 0x104 */
    PS_HV_STATUS, PS_CONT_POS, PS_CONT_NEG, PS_PRECHG, PS_BAL, PS_CHG_ALLOW, PS_DIS_ALLOW,
    PS_FAULT_FLAGS, PS_ISO_KOHM, PS_HEARTBEAT, PS_LIFE,
    /* BMS_Energy 0x105 */
    PS_REM_AH, PS_FULL_AH, PS_REM_KWH, PS_CYCLES,
    PS_SIGNAL_COUNT
};
#endif
