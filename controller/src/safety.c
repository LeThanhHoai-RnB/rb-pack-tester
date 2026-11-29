/*
 * safety.c — Đọc EPO + alarm (CLEAN-ROOM, Red-Blue). Hiện thực safety_hal_t.
 * LƯU Ý: đây là lớp PHẦN MỀM (báo/ghi). Đường cắt nguồn CỨNG phải ĐỘC LẬP phần mềm
 * (phần cứng tự ngắt công suất khi nhấn E-STOP) — KHÔNG dựa vào file này để an toàn.
 */
#include "control_hal.h"
#include "hw_config.h"
#include "gpio_util.h"
#include <stdio.h>

#ifdef __linux__
static int epo_fd = -1;

static bool sf_epo(void){
    if (epo_fd < 0) return false;
    int v = gpio_get(epo_fd);
    if (v < 0) return true;                 /* đọc lỗi -> coi như kích (an toàn) */
    return HW_EPO_ACTIVE_LOW ? (v == 0) : (v == 1);
}
static void sf_alarm(int ch, int code, const char *msg){
    fprintf(stderr, "[SAFETY] ch%d ALARM %d: %s\n", ch, code, msg ? msg : "");
    /* TODO: bật đèn/còi, ghi log bền, báo host */
}

static const safety_hal_t SAF = { sf_epo, sf_alarm };

const safety_hal_t *safety_init(void){
    epo_fd = gpio_request(HW_EPO_PIN.chip, HW_EPO_PIN.line, 0, 0);
    if (epo_fd < 0) fprintf(stderr, "safety: mo EPO GPIO loi (kiem hw_config.h)\n");
    return &SAF;
}
#else
const safety_hal_t *safety_init(void){ return 0; }
#endif
