/*
 * control_hal.h — Giao diện phần cứng mà step_engine gọi (tách để test được).
 * CLEAN-ROOM (Red-Blue). Hiện thực thật trong relay_ctrl.c / power_ctrl.c / safety.c.
 */
#ifndef RB_CONTROL_HAL_H
#define RB_CONTROL_HAL_H
#include <stdint.h>
#include <stdbool.h>

/* --- Relay/contactor mỗi kênh --- */
typedef struct {
    void (*set_bms_power)(int ch, bool on);   /* BMS+ : cấp nguồn logic BMS */
    void (*set_kl15)(int ch, bool on);        /* KL15 : đánh thức BMS */
    void (*set_precharge)(int ch, bool on);   /* R1   : precharge */
    void (*set_main)(int ch, bool on);        /* C1   : contactor chính */
    bool (*main_feedback)(int ch);            /* aux phản hồi contactor */
} relay_hal_t;

/* --- Bộ nguồn AC/DC + DC/DC --- */
typedef struct {
    void (*set_setpoint)(int ch, char mode /*'I','V','P','R'*/, float value,
                         float v_limit, float i_limit);
    void (*output_enable)(int ch, bool on);
    bool (*read_meas)(int ch, float *v, float *i);  /* đo thực tế */
    /* TÙY CHỌN (có thể NULL): bus DC module đã đạt 母线启动电压 chưa (A9: mã 0033 ~500V)
     * — điều kiện tiền-đóng-contactor để module sẵn sàng cấp dòng. */
    bool (*bus_ready)(int ch);
} power_hal_t;

/* --- An toàn --- */
typedef struct {
    bool (*epo_active)(void);          /* nút dừng khẩn / EPO đang kích? */
    void (*raise_alarm)(int ch, int code, const char *msg);
} safety_hal_t;

/* --- Thời gian --- */
uint32_t ctl_now_ms(void);

#endif /* RB_CONTROL_HAL_H */
