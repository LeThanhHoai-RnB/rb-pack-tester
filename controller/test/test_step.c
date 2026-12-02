/*
 * test_step.c — Unit-test step_engine trên PC (gcc). CLEAN-ROOM (Red-Blue).
 * Build: gcc -I../inc ../src/step_engine.c test_step.c -o test_step && ./test_step
 * Chứng minh: cổng vào bước (đóng BMS+/KL15 + chờ BMS) và mã lỗi rõ thay cho E52.
 */
#include "step_engine.h"
#include <stdio.h>
#include <string.h>

/* ---- mock clock ---- */
static uint32_t g_now = 0;
uint32_t ctl_now_ms(void) { return g_now; }

/* ---- mock HAL state ---- */
static struct {
    bool bms_power, kl15, precharge, main_on, main_fb, out_en;
    float meas_v, meas_i;
    int   alarm_code;
    bool  epo;
} H;

static void r_bms(int ch, bool on){ (void)ch; H.bms_power = on; }
static void r_kl15(int ch, bool on){ (void)ch; H.kl15 = on; }
static void r_pre(int ch, bool on){ (void)ch; H.precharge = on; }
static void r_main(int ch, bool on){ (void)ch; H.main_on = on; }
static bool r_fb(int ch){ (void)ch; return H.main_fb; }
static void p_set(int ch, char m, float v, float vl, float il){ (void)ch;(void)m;(void)v;(void)vl;(void)il; H.out_en = H.out_en; }
static void p_en(int ch, bool on){ (void)ch; H.out_en = on; }
static bool p_meas(int ch, float *v, float *i){ (void)ch; *v = H.meas_v; *i = H.meas_i; return true; }
static bool s_epo(void){ return H.epo; }
static void s_alarm(int ch, int code, const char *m){ (void)ch;(void)m; H.alarm_code = code; }

static const relay_hal_t  RLY = { r_bms, r_kl15, r_pre, r_main, r_fb };
static const power_hal_t  PWR = { p_set, p_en, p_meas };
static const safety_hal_t SAF = { s_epo, s_alarm };
static const ctl_hal_t    HAL = { &RLY, &PWR, &SAF };

static const test_step_t steps1[] = {
    { STEP_CC, 10.0f, 750.0f, 1.0f, 0, 0, 0 },   /* sạc CC tới 750V */
    { STEP_END, 0,0,0,0,0,0 },
};
static const test_profile_t prof1 = { steps1, 2 };

static const test_step_t steps2[] = {
    { STEP_CCCV, 10.0f, 750.0f, 1.0f, 0, 0, 0 },   /* CC 10A -> 750V -> CV giữ 750V tới |i|<=1A */
    { STEP_END, 0,0,0,0,0,0 },
};
static const test_profile_t prof2 = { steps2, 2 };

static int fails = 0;
#define CHK(c) do{ if(!(c)){ printf("  FAIL: %s (line %d)\n", #c, __LINE__); fails++; } }while(0)

static void run_until(chan_ctx_t *c, const bms_state_t *b, int max_ticks) {
    for (int t = 0; t < max_ticks; t++) {
        step_engine_tick(c, b, &HAL);
        g_now += 10;
        if (c->state == CS_ERROR || c->state == CS_DONE) return;
    }
}

int main(void) {
    step_cfg_t cfg; step_cfg_default(&cfg);
    bms_state_t b; memset(&b,0,sizeof(b));

    /* ===== Scenario 1: BMS không bao giờ online -> ERR_BMS_TIMEOUT (E52 có lý do) ===== */
    printf("Scenario 1: BMS offline\n");
    memset(&H,0,sizeof(H));
    g_now = 0;
    chan_ctx_t c1; step_engine_start(&c1, 0, &prof1, &cfg);
    b.online = false; b.valid = false; b.hv_status = 0;
    b.dbc_ready = true; b.last_frame_ms = 0;   /* DBC sẵn sàng -> cô lập đúng lỗi BMS offline */
    step_engine_tick(&c1, &b, &HAL);   /* WAKE_BMS -> đóng BMS+/KL15 */
    CHK(H.bms_power == true);           /* ĐÃ đóng BMS+ (bước A9 hay thiếu) */
    CHK(H.kl15 == true);                /* ĐÃ đóng KL15 */
    run_until(&c1, &b, 1000);
    CHK(c1.state == CS_ERROR);
    CHK(c1.err == ERR_BMS_TIMEOUT);
    CHK(H.main_on == false);            /* fail-safe: contactor mở */
    printf("  -> state=%s err=%s (alarm=%d)\n", step_state_name(c1.state), step_err_name(c1.err), H.alarm_code);

    /* ===== Scenario 2: BMS online+valid+HV -> chạy step tới cutoff ===== */
    printf("Scenario 2: BMS ready, CC tới 750V\n");
    memset(&H,0,sizeof(H));
    g_now = 0;
    H.main_fb = true; H.meas_v = 700.0f; H.meas_i = 10.0f;
    chan_ctx_t c2; step_engine_start(&c2, 0, &prof1, &cfg);
    b.online = true; b.valid = true; b.hv_status = 1; b.pack_v = 700.0f; b.max_temp = 25.0f;
    b.dbc_ready = true; b.last_frame_ms = g_now;   /* khung BMS tươi + DBC sẵn sàng */
    /* chạy: WAIT_BMS(pass ngay) -> PRECHARGE(dv=0) -> CLOSE_MAIN -> RUN */
    for (int t = 0; t < 50 && c2.state != CS_RUN; t++){ step_engine_tick(&c2,&b,&HAL); g_now+=10; }
    CHK(c2.state == CS_RUN);
    CHK(H.main_on == true);
    CHK(H.out_en == true);
    /* đẩy áp lên cutoff -> step xong -> DONE */
    H.meas_v = 751.0f;
    run_until(&c2, &b, 50);
    CHK(c2.state == CS_DONE);
    CHK(c2.err == ERR_NONE);
    printf("  -> state=%s err=%s\n", step_state_name(c2.state), step_err_name(c2.err));

    /* ===== Scenario 3: EPO -> dừng khẩn ===== */
    printf("Scenario 3: EPO giữa chừng\n");
    memset(&H,0,sizeof(H));
    g_now = 0; H.main_fb = true; H.meas_v = 700.0f;
    chan_ctx_t c3; step_engine_start(&c3, 0, &prof1, &cfg);
    b.online=true; b.valid=true; b.hv_status=1; b.pack_v=700.0f; b.max_temp=25.0f;
    b.dbc_ready = true; b.last_frame_ms = g_now;
    for (int t=0;t<30 && c3.state!=CS_RUN;t++){ step_engine_tick(&c3,&b,&HAL); g_now+=10; }
    H.epo = true;
    step_engine_tick(&c3, &b, &HAL);
    CHK(c3.state == CS_ERROR);
    CHK(c3.err == ERR_EPO);
    printf("  -> state=%s err=%s\n", step_state_name(c3.state), step_err_name(c3.err));

    /* ===== Scenario 4: DBC chưa map -> ERR_DBC_NOT_READY (gate mới từ A9) ===== */
    printf("Scenario 4: DBC chua san sang\n");
    memset(&H,0,sizeof(H)); g_now=0;
    chan_ctx_t c4; step_engine_start(&c4, 0, &prof1, &cfg);
    b.online=true; b.valid=true; b.hv_status=1; b.pack_v=700.0f; b.max_temp=25.0f;
    b.dbc_ready=false; b.last_frame_ms=0;           /* mọi thứ khác OK, chỉ thiếu DBC */
    run_until(&c4, &b, 1000);
    CHK(c4.state == CS_ERROR);
    CHK(c4.err == ERR_DBC_NOT_READY);
    printf("  -> state=%s err=%s\n", step_state_name(c4.state), step_err_name(c4.err));

    /* ===== Scenario 5: CCCV (CC -> CV) — chế độ mới học từ A9 ===== */
    printf("Scenario 5: CCCV\n");
    memset(&H,0,sizeof(H)); g_now=0;
    H.main_fb=true; H.meas_v=700.0f; H.meas_i=10.0f;
    chan_ctx_t c5; step_engine_start(&c5, 0, &prof2, &cfg);
    b.online=true; b.valid=true; b.hv_status=1; b.pack_v=700.0f; b.max_temp=25.0f;
    b.dbc_ready=true; b.last_frame_ms=g_now; b.ccl=20.0f;
    for (int t=0;t<50 && c5.state!=CS_RUN;t++){ step_engine_tick(&c5,&b,&HAL); g_now+=10; }
    CHK(c5.state == CS_RUN);
    CHK(c5.cv_phase == false);                      /* đang pha CC */
    H.meas_v = 751.0f;                              /* đạt v_cutoff -> chuyển pha CV */
    step_engine_tick(&c5, &b, &HAL); g_now+=10;
    CHK(c5.cv_phase == true);
    H.meas_i = 0.5f;                                /* dòng tụt <= i_cutoff(1A) -> xong */
    run_until(&c5, &b, 50);
    CHK(c5.state == CS_DONE);
    CHK(c5.err == ERR_NONE);
    printf("  -> state=%s err=%s\n", step_state_name(c5.state), step_err_name(c5.err));

    /* ===== Scenario 6: đấu NGƯỢC CỰC -> ERR_REVERSE_POLARITY (A9 checkCrossedProtect) ===== */
    printf("Scenario 6: nguoc cuc\n");
    memset(&H,0,sizeof(H)); g_now=0;
    H.main_fb=true; H.meas_v=-700.0f;        /* đo đầu cực -700V trong khi pack +700V -> ngược */
    chan_ctx_t c6; step_engine_start(&c6, 0, &prof1, &cfg);
    b.online=true; b.valid=true; b.hv_status=1; b.pack_v=700.0f; b.max_temp=25.0f;
    b.dbc_ready=true; b.last_frame_ms=g_now;
    run_until(&c6, &b, 50);
    CHK(c6.state == CS_ERROR);
    CHK(c6.err == ERR_REVERSE_POLARITY);
    CHK(H.main_on == false);
    printf("  -> state=%s err=%s\n", step_state_name(c6.state), step_err_name(c6.err));

    printf(fails ? "\n== CO LOI ==\n" : "\n== PASS ==\n");
    return fails ? 1 : 0;
}
