/*
 * step_engine.h — State machine chạy "công thức" test 1 kênh. CLEAN-ROOM (Red-Blue).
 * Điểm cốt lõi: CỔNG VÀO BƯỚC an toàn (bài học E52 ở A9) — đánh thức BMS + chờ
 * online/hợp lệ/HV trước khi vào step, timeout -> MÃ LỖI RÕ RÀNG (không mờ như E52).
 */
#ifndef RB_STEP_ENGINE_H
#define RB_STEP_ENGINE_H
#include <stdint.h>
#include <stdbool.h>
#include "bms_model.h"
#include "control_hal.h"

/* loại bước — mở rộng theo tập chế độ A9 (工作模式: CC/CV/CP/CR/Rest/CCCV/CPCV).
 * CR = hằng trở (恒阻); CCCV = CC rồi CV; CPCV = CP rồi CV. (STEP_END giữ nguyên giá trị
 * để không phá host proto; các mode mới thêm ở CUỐI.) */
typedef enum {
    STEP_CC, STEP_CV, STEP_CP, STEP_REST, STEP_LOOP, STEP_END,
    STEP_CR, STEP_CCCV, STEP_CPCV
} step_type_t;

typedef struct {
    step_type_t type;
    float    target;       /* A (CC) / V (CV) / W (CP) */
    float    v_cutoff;     /* ngắt theo áp */
    float    i_cutoff;     /* ngắt theo dòng (CV) */
    uint32_t duration_ms;  /* thời lượng tối đa (REST/giới hạn) */
    int      loop_to;      /* STEP_LOOP: nhảy về index này */
    int      loop_count;   /* số vòng */
} test_step_t;

typedef struct {
    const test_step_t *steps;
    int   nsteps;
} test_profile_t;

/* trạng thái máy */
typedef enum {
    CS_IDLE = 0,
    CS_WAKE_BMS,     /* đóng BMS+ + KL15 */
    CS_WAIT_BMS,     /* chờ BMS online + valid + HV ready (có timeout) */
    CS_PRECHARGE,    /* đóng R1, chờ áp cân bằng */
    CS_CLOSE_MAIN,   /* đóng C1, kiểm aux */
    CS_RUN,          /* chạy step (CC/CV/CP/REST) */
    CS_STEP_DONE,
    CS_SAFE_STOP,    /* mở C1, tắt nguồn, hạ KL15 */
    CS_DONE,
    CS_ERROR
} ctl_state_t;

/* MÃ LỖI (rõ ràng — thay cho E52 mờ) */
enum {
    ERR_NONE = 0,
    ERR_BMS_TIMEOUT    = 101, /* chờ BMS online/hợp lệ quá hạn (≈ E52 nhưng nói rõ lý do) */
    ERR_HV_NOT_READY   = 102,
    ERR_PRECHARGE_FAIL = 103, /* áp không cân bằng */
    ERR_CONTACTOR_FB   = 104, /* aux contactor sai */
    ERR_EPO            = 105, /* dừng khẩn */
    ERR_OVERV          = 106,
    ERR_OVERI          = 107,
    ERR_OVERTEMP       = 108,
    ERR_MEAS_FAIL      = 109,
    /* --- gate vào bước chi tiết hơn (học từ A9: DBC-ready, tuổi-khung, cửa sổ áp/nhiệt, bus) --- */
    ERR_DBC_NOT_READY  = 110, /* DBC chưa map/sẵn sàng (analog isDbcConfigReady) */
    ERR_BMS_WINDOW     = 111, /* áp/nhiệt pack ngoài cửa sổ Start (BMSSTARTVOLTAGES/TEMPS) */
    ERR_BUS_NOT_READY  = 112, /* bus DC module chưa đạt 母线启动电压 */
    ERR_REVERSE_POLARITY = 113 /* đấu ngược cực/đấu chéo (analog A9 checkCrossedProtect) */
};

/* timeout/ngưỡng cấu hình được */
typedef struct {
    uint32_t bms_wait_ms;          /* mặc định 5000 — tổng thời gian chờ gate vào bước */
    uint32_t precharge_ms;         /* mặc định 2000 */
    float    precharge_dv;         /* |Vpack - Vout| cho phép đóng C1 (V) */
    float    ov_margin;            /* vượt v_cutoff bao nhiêu thì báo OVERV */
    /* --- gate vào bước mở rộng (A9) --- */
    uint32_t bms_frame_timeout_ms; /* tuổi-khung tối đa (0 = không ép); mặc định BMS_FRAME_TIMEOUT_MS */
    bool     require_dbc_ready;    /* true: bắt buộc b->dbc_ready trước khi vào bước */
    float    start_v_min;          /* cửa sổ áp Start (V); start_v_max<=0 => tắt kiểm */
    float    start_v_max;
    float    start_t_max;          /* nhiệt tối đa cho phép Start (degC); <=0 => tắt kiểm */
    uint32_t bus_ready_ms;         /* chờ bus DC module sẵn sàng (0 = không ép); mặc định 1500 */
    float    rev_v_min;            /* ngưỡng |V| để xét ngược cực (V); <=0 => tắt; mặc định 10 */
} step_cfg_t;

typedef struct {
    int           ch;
    ctl_state_t   state;
    int           step_idx;
    int           loop_remain;
    uint32_t      t_enter;      /* mốc vào state hiện tại */
    uint32_t      t_step;       /* mốc bắt đầu RUN */
    bool          cv_phase;     /* CCCV/CPCV: đã chuyển sang pha CV chưa */
    int           err;
    const test_profile_t *prof;
    step_cfg_t    cfg;
} chan_ctx_t;

/* HAL gom lại cho tiện truyền */
typedef struct {
    const relay_hal_t  *relay;
    const power_hal_t  *power;
    const safety_hal_t *safety;
} ctl_hal_t;

void step_cfg_default(step_cfg_t *c);
void step_engine_start(chan_ctx_t *c, int ch, const test_profile_t *prof, const step_cfg_t *cfg);
void step_engine_abort(chan_ctx_t *c, const ctl_hal_t *hal);
/* gọi mỗi tick (vd 10ms). b = trạng thái BMS kênh này. */
void step_engine_tick(chan_ctx_t *c, const bms_state_t *b, const ctl_hal_t *hal);
const char *step_state_name(ctl_state_t s);
const char *step_err_name(int err);

#endif /* RB_STEP_ENGINE_H */
