/*
 * safety_supervisor.h — Giám sát an toàn ĐỘC LẬP, ưu tiên cao nhất. CLEAN-ROOM (Red-Blue).
 * Chạy mỗi tick TRƯỚC step engine. Khi TRIP -> cưỡng bức mọi kênh về an toàn + latch.
 *
 * ⚠️ Đây là lớp PHẦN MỀM. Theo thiết kế 2 lớp: E-STOP còn 1 đường CẮT NGUỒN CỨNG
 *    độc lập phần mềm (phần cứng tự ngắt công suất) — KHÔNG dựa duy nhất vào file này.
 */
#ifndef RB_SAFETY_SUPERVISOR_H
#define RB_SAFETY_SUPERVISOR_H
#include <stdint.h>
#include <stdbool.h>

#ifndef SAFE_NUM_CHAN
#define SAFE_NUM_CHAN 3
#endif

/* mã lỗi an toàn (khác mã lỗi step).
 * Nhóm 205–209/211 = ALARM MỨC-QUY-TRÌNH, tái hiện taxonomy [流程告警] của A9:
 *   EPO故障 / 系统掉电 / 干接点断开 / 急停电压保护 / 网络断开 / 巡检掉线 — để báo lỗi
 *   rõ ràng từng loại thay vì một cờ chung. (Wiring tín hiệu vào safety_input_t: follow-up.) */
enum {
    SF_NONE = 0,
    SF_EPO            = 201,  /* E-STOP nhấn (EPO故障) */
    SF_DOOR           = 202,  /* cửa tủ mở (interlock) */
    SF_IMD_WARN       = 203,  /* cách điện thấp (cảnh báo) */
    SF_IMD_TRIP       = 204,  /* cách điện tới hạn */
    SF_FUSE           = 205,  /* cầu chì đứt */
    SF_SYS_POWER_LOSS = 206,  /* mất nguồn hệ thống (系统掉电) — đường E-STOP cắt cứng */
    SF_DRYCONTACT     = 207,  /* can-thiệp干接点断开 (chuỗi an toàn hở) */
    SF_ESTOP_VOLT     = 208,  /* 急停电压保护 */
    SF_NETWORK_DOWN   = 209,  /* mạng/giám sát đứt (网络断开) */
    SF_OVERV          = 210,  /* OV phần cứng (per ch, +ch; dải 210–219) */
    SF_OVERC          = 220,
    SF_OVERT          = 230,
    SF_CONTACTOR_WELD = 240,  /* contactor dính/hàn (lệnh mở nhưng fb vẫn đóng) */
    SF_WATCHDOG       = 250,  /* mất nhịp giám sát */
    SF_INSPECT_OFFLINE= 260   /* tuần tra module mất kết nối (巡检掉线) — ngoài dải per-ch */
};

typedef enum { SEV_NONE=0, SEV_WARN=1, SEV_TRIP=2 } safety_sev_t;

/* tín hiệu an toàn vào (do safety_io đọc từ phần cứng) */
typedef struct {
    bool  epo;                      /* E-STOP đang kích */
    bool  door_open;                /* cửa tủ mở */
    bool  fuse_ok;                  /* cầu chì OK */
    float imd_kohm;                 /* điện trở cách điện (kΩ); <0 = IMD lỗi/chưa đọc */
    bool  ov[SAFE_NUM_CHAN];        /* trip OV phần cứng */
    bool  oc[SAFE_NUM_CHAN];
    bool  ot[SAFE_NUM_CHAN];
    bool  contactor_cmd[SAFE_NUM_CHAN]; /* controller đã lệnh đóng? */
    bool  contactor_fb[SAFE_NUM_CHAN];  /* phản hồi aux thực tế */
    bool  wd_ok;                    /* nhịp giám sát còn sống */
    /* --- alarm mức-quy-trình [流程告警] (A9): tín hiệu hệ thống, do safety_io đọc --- */
    bool  sys_power_loss;           /* mất nguồn hệ thống (đường E-STOP cắt cứng) — HARD */
    bool  drycontact_open;          /* chuỗi an toàn/干接点 hở — HARD */
    bool  estop_voltage;            /* 急停电压保护 — HARD */
    bool  network_down;             /* mạng/giám sát đứt — comms (tự phục hồi) */
    bool  inspection_offline;       /* tuần tra module mất kết nối — comms (tự phục hồi) */
} safety_input_t;

/* ngưỡng cấu hình */
typedef struct {
    float imd_warn_kohm;      /* < -> WARN (mặc định 500) */
    float imd_trip_kohm;      /* < -> TRIP (mặc định 100) */
    uint32_t weld_ms;         /* lệnh mở nhưng fb còn đóng quá lâu -> weld (mặc định 500) */
    bool  door_is_trip;       /* cửa mở = TRIP (true) hay chỉ WARN (false) */
} safety_cfg_t;

typedef enum { SYS_NORMAL=0, SYS_WARNING=1, SYS_TRIPPED=2 } sys_state_t;

typedef struct {
    sys_state_t  state;
    int          active_code;     /* mã lỗi nghiêm trọng nhất đang active */
    safety_sev_t active_sev;
    uint32_t     fault_since[SAFE_NUM_CHAN]; /* theo dõi weld per ch */
    uint32_t     trip_latched;    /* bitmask lỗi đã latch (cần ack) */
    bool         need_manual_reset;
    safety_cfg_t cfg;
} safety_sup_t;

/* callback cưỡng bức an toàn (mở mọi contactor, tắt mọi nguồn) */
typedef struct {
    void (*force_all_safe)(void *user);  /* mở contactor + tắt nguồn TẤT CẢ kênh */
    void (*on_fault)(int code, int ch, safety_sev_t sev, void *user);
    void *user;
} safety_action_t;

void safety_cfg_default(safety_cfg_t *c);
void safety_sup_init(safety_sup_t *s, const safety_cfg_t *cfg);

/* gọi mỗi tick TRƯỚC step engine. Trả state hiện tại.
 * Nếu kết quả là TRIP -> đã gọi force_all_safe + latch (phải ack để thoát). */
sys_state_t safety_sup_eval(safety_sup_t *s, const safety_input_t *in,
                            const safety_action_t *act, uint32_t now_ms);

/* true nếu đang an toàn để cho phép chạy (NORMAL). WARNING vẫn cho chạy nhưng báo. */
bool safety_ok_to_run(const safety_sup_t *s);

/* ack lỗi đã latch — chỉ xoá khi tín hiệu lỗi đã hết; trả true nếu đã clear. */
bool safety_sup_ack(safety_sup_t *s, const safety_input_t *in);

const char *safety_code_name(int code);

#endif /* RB_SAFETY_SUPERVISOR_H */
