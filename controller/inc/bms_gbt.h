/*
 * bms_gbt.h — Máy trạng thái handshake sạc theo GB/T 27930 (phía SẠC/tester điều khiển BMS pack).
 * CLEAN-ROOM (Red-Blue): viết từ CHUẨN CÔNG KHAI GB/T 27930, KHÔNG chép code A9/Sinexcel.
 *
 * Dùng khi pack test theo chuẩn GB/T (bmsType=GBT). Pack VF3 dùng ma trận CAN-FD custom nên KHÔNG
 * cần đường này; đây là tùy chọn cho pack chuẩn GB/T. Thuần logic (OS-free) -> unit-test được.
 *
 * Trình tự GB/T 27930 (phía sạc): Handshake (CHM<->BHM) -> Nhận dạng (CRM<->BRM) ->
 * Cấu hình tham số (CTS/CML<->BCP, CRO<->BRO) -> Sạc (CCS<->BCL/BCS) -> Dừng (CST/BST) ->
 * Thống kê (CSD<->BSD).
 */
#ifndef RB_BMS_GBT_H
#define RB_BMS_GBT_H
#include <stdint.h>
#include <stdbool.h>

/* Loại khung GB/T 27930 (ký hiệu; PGN/CAN-ID thực điền ở bms_gbt.c theo bảng chuẩn). */
typedef enum {
    GBT_MSG_NONE = 0,
    /* charger -> BMS */   GBT_CHM, GBT_CRM, GBT_CTS, GBT_CML, GBT_CRO, GBT_CCS, GBT_CST, GBT_CSD, GBT_CEM,
    /* BMS -> charger */   GBT_BHM, GBT_BRM, GBT_BCP, GBT_BRO, GBT_BCL, GBT_BCS, GBT_BSM, GBT_BST, GBT_BSD, GBT_BEM
} gbt_msg_t;

/* Giai đoạn (phía sạc). */
typedef enum {
    GBT_IDLE = 0,
    GBT_HANDSHAKE,     /* gửi CHM, chờ BHM */
    GBT_RECOGNITION,   /* gửi CRM, chờ BRM; CRM.result=ready khi nhận đủ BRM */
    GBT_CONFIG,        /* gửi CTS+CML, chờ BCP rồi BRO; gửi CRO */
    GBT_CHARGING,      /* gửi CCS, nhận BCL/BCS/BSM */
    GBT_STOP,          /* CST/BST */
    GBT_STATS,         /* CSD/BSD */
    GBT_DONE,
    GBT_FAULT
} gbt_stage_t;

/* Mã lỗi GB/T (timeout theo giai đoạn). */
enum {
    GBT_ERR_NONE = 0,
    GBT_ERR_HANDSHAKE_TO = 1,  /* không nhận BHM trong thời hạn */
    GBT_ERR_RECOG_TO     = 2,  /* không nhận BRM */
    GBT_ERR_CONFIG_TO    = 3,  /* không nhận BCP/BRO */
    GBT_ERR_CHARGE_TO    = 4,  /* mất BCS/BCL khi đang sạc */
    GBT_ERR_BMS_STOP     = 5   /* BMS chủ động gửi BST */
};

/* Thời hạn theo chuẩn (ms) — cấu hình được. Mặc định bám GB/T 27930. */
typedef struct {
    uint32_t handshake_ms;   /* chờ BHM (mặc định 5000) */
    uint32_t recog_ms;       /* chờ BRM (5000) */
    uint32_t config_ms;      /* chờ BCP/BRO (5000) */
    uint32_t charge_rx_ms;   /* timeout mất BCS/BCL khi sạc (5000) */
    uint32_t send_period_ms; /* chu kỳ phát khung charger (250) */
} gbt_cfg_t;

typedef struct {
    gbt_stage_t stage;
    uint32_t    t_enter;      /* mốc vào giai đoạn */
    uint32_t    t_last_rx;    /* mốc nhận khung BMS gần nhất */
    uint32_t    t_last_tx;    /* mốc phát khung charger gần nhất */
    int         err;
    bool        brm_seen, bcp_seen, bro_seen;  /* cột mốc đã nhận */
    gbt_cfg_t   cfg;
} gbt_ctx_t;

void gbt_cfg_default(gbt_cfg_t *c);
void gbt_init(gbt_ctx_t *g, const gbt_cfg_t *cfg);
/* Gọi khi NHẬN 1 khung từ BMS. */
void gbt_on_rx(gbt_ctx_t *g, gbt_msg_t msg, uint32_t now_ms);
/* Gọi mỗi tick. Trả khung CHARGER cần PHÁT lúc này (GBT_MSG_NONE nếu chưa tới kỳ/không có). */
gbt_msg_t gbt_tick(gbt_ctx_t *g, uint32_t now_ms);
/* true khi handshake+config xong, đang ở GBT_CHARGING (tương đương "BMS online, cho vào bước"). */
bool gbt_ready_to_charge(const gbt_ctx_t *g);
const char *gbt_stage_name(gbt_stage_t s);
const char *gbt_err_name(int err);

#endif /* RB_BMS_GBT_H */
