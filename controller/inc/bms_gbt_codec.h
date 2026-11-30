/*
 * bms_gbt_codec.h — Encode/decode PAYLOAD khung GB/T 27930 (byte-field). CLEAN-ROOM (Red-Blue).
 * Số liệu scale/offset từ CHUẨN CÔNG KHAI GB/T 27930-2015/2023 (A-class). KHÔNG chép A9.
 *
 * Quy ước (GB/T): little-endian; physical = resolution*raw + offset.
 *   Áp: 0.1 V/bit, offset 0.      Dòng: 0.1 A/bit, offset -400 A (ÂM = sạc).
 *   Áp cell: 0.01 V/bit.          Nhiệt: 1 °C/bit, offset -50.
 *   SOC(BCP): 0.1 %/bit (u16);    SOC(BCS): 1 %/bit (u8).   Năng lượng: 0.1 kWh/bit.
 *   Thời gian: 1 min/bit.
 * Các trường chuẩn ghi "chưa cho" (vd BCS cell SPN3077, CST B3) để RAW + ghi chú.
 */
#ifndef RB_BMS_GBT_CODEC_H
#define RB_BMS_GBT_CODEC_H
#include <stdint.h>
#include <stdbool.h>

/* ---- LE helpers ---- */
static inline void     gbt_put_u16(uint8_t *b, uint16_t v){ b[0]=(uint8_t)(v&0xFF); b[1]=(uint8_t)(v>>8); }
static inline uint16_t gbt_get_u16(const uint8_t *b){ return (uint16_t)(b[0] | ((uint16_t)b[1]<<8)); }

/* ---- scale (raw<->physical). enc giả định physical trong tầm hợp lệ. ---- */
static inline uint16_t gbt_enc_v(double volt){ return (uint16_t)(volt*10.0 + 0.5); }           /* 0.1V */
static inline double   gbt_dec_v(uint16_t r){ return r*0.1; }
static inline uint16_t gbt_enc_vc(double volt){ return (uint16_t)(volt*100.0 + 0.5); }          /* 0.01V cell */
static inline double   gbt_dec_vc(uint16_t r){ return r*0.01; }
static inline uint16_t gbt_enc_i(double amp){ return (uint16_t)((amp+400.0)*10.0 + 0.5); }       /* 0.1A off -400 */
static inline double   gbt_dec_i(uint16_t r){ return r*0.1 - 400.0; }
static inline uint8_t  gbt_enc_t(double c){ return (uint8_t)(c + 50.0 + 0.5); }                  /* 1C off -50 */
static inline int      gbt_dec_t(uint8_t r){ return (int)r - 50; }

/* ================= Charger -> BMS (TX): encode ================= */
/* CRM (8B): result 0x00/0xAA; chargerNo (u32 LE); region 3B ASCII (có thể 0). */
void gbt_enc_crm(uint8_t buf[8], uint8_t result, uint32_t charger_no, const char region[3]);
/* CML (8B): maxV,minV (V); maxI,minI (A, âm=sạc). */
void gbt_enc_cml(uint8_t buf[8], double maxV, double minV, double maxI, double minI);
/* CCS (7B): outV, outI, chargeTime(min), allow(0=pause,1=allow). */
void gbt_enc_ccs(uint8_t buf[7], double outV, double outI, uint16_t time_min, bool allow);
/* CRO (1B): 0x00/0xAA. */
void gbt_enc_cro(uint8_t buf[1], bool ready);
/* CST (4B): raw 4 byte bitfield (B1 điều kiện dừng, B2 quá nhiệt, B4 mã lỗi). */
void gbt_enc_cst(uint8_t buf[4], uint8_t b1, uint8_t b2, uint8_t b3, uint8_t errcode);

/* ================= BMS -> Charger (RX): decode ================= */
typedef struct { double max_v; } gbt_bhm_t;             /* B1-2 áp cách điện tối đa */
typedef struct { double cell_max_v, max_i, rated_kwh, max_total_v, soc, iface_v; int max_cell_temp; } gbt_bcp_t;
typedef struct { double demand_v, demand_i; uint8_t mode; } gbt_bcl_t;   /* mode 1=CV,2=CC */
typedef struct { double meas_v, meas_i; uint16_t cell_raw; uint8_t soc; uint16_t remain_min; } gbt_bcs_t;
typedef struct { uint8_t b[4]; } gbt_bst_t;             /* bitfield dừng/lỗi (giữ raw) */

bool gbt_dec_bhm(const uint8_t *d, int len, gbt_bhm_t *o);
bool gbt_dec_bcp(const uint8_t *d, int len, gbt_bcp_t *o);
bool gbt_dec_bcl(const uint8_t *d, int len, gbt_bcl_t *o);
bool gbt_dec_bcs(const uint8_t *d, int len, gbt_bcs_t *o);
bool gbt_dec_bst(const uint8_t *d, int len, gbt_bst_t *o);
static inline bool gbt_dec_ready(const uint8_t *d, int len){ return len>=1 && d[0]==0xAA; } /* BRO/CRO */

#endif /* RB_BMS_GBT_CODEC_H */
