/*
 * main.c — App CONTROLLER (Linux SBC). CLEAN-ROOM (Red-Blue).
 * Vòng 10ms: SPI module cầu -> BMS -> step_engine -> HAL -> host_server (lệnh + telemetry).
 */
#include "step_engine.h"
#include "spi_bridge.h"
#include "host_proto.h"
#include "host_server.h"
#include "hal_drivers.h"
#include <stdio.h>
#include <string.h>

#ifdef __linux__
#include <time.h>
#include <unistd.h>
uint32_t ctl_now_ms(void) {
    struct timespec ts; clock_gettime(CLOCK_MONOTONIC, &ts);
    return (uint32_t)(ts.tv_sec*1000u + ts.tv_nsec/1000000u);
}
#endif

/* ---- HAL stub (thay bằng relay_ctrl.c / power_ctrl.c / safety.c) ---- */
static void st_bms(int ch, bool on){ printf("[relay] ch%d BMS+ %d\n", ch, on); }
static void st_kl15(int ch, bool on){ printf("[relay] ch%d KL15 %d\n", ch, on); }
static void st_pre(int ch, bool on){ printf("[relay] ch%d PRE %d\n", ch, on); }
static void st_main(int ch, bool on){ printf("[relay] ch%d MAIN %d\n", ch, on); }
static bool st_fb(int ch){ (void)ch; return true; }
static void st_set(int ch, char m, float v, float vl, float il){ printf("[power] ch%d %c=%.1f\n",ch,m,v);(void)vl;(void)il; }
static void st_en(int ch, bool on){ printf("[power] ch%d OUT %d\n", ch, on); }
static bool st_meas(int ch, float *v, float *i){ (void)ch; *v=700.0f; *i=10.0f; return true; }
static bool st_epo(void){ return false; }
static void st_alarm(int ch, int code, const char *m){ printf("[ALARM] ch%d code%d %s\n", ch, code, m); }
static const relay_hal_t  RLY = { st_bms, st_kl15, st_pre, st_main, st_fb };
static const power_hal_t  PWR = { st_set, st_en, st_meas };
static const safety_hal_t SAF = { st_epo, st_alarm };
static const ctl_hal_t    HAL = { &RLY, &PWR, &SAF };   /* stub fallback */

/* HAL đang dùng (trỏ stub hoặc driver thật) */
static ctl_hal_t g_hal = { &RLY, &PWR, &SAF };

/* ---- trạng thái chạy ---- */
typedef struct {
    chan_ctx_t   ch[NUM_CHAN];
    bms_state_t  bms[NUM_CHAN];
    step_cfg_t   cfg;
    test_step_t  steps[NUM_CHAN][64];
    test_profile_t prof[NUM_CHAN];
} app_t;
static app_t APP;

/* ---- callback host ---- */
static void on_load(int ch, const test_step_t *steps, int n, void *u){
    (void)u;
    if (ch < 0 || ch >= NUM_CHAN || n > 64) return;
    memcpy(APP.steps[ch], steps, (size_t)n * sizeof(test_step_t));
    APP.prof[ch].steps = APP.steps[ch]; APP.prof[ch].nsteps = n;
    printf("[host] load profile ch%d (%d steps)\n", ch, n);
}
static void on_start(int ch, void *u){
    (void)u; if (ch<0||ch>=NUM_CHAN||APP.prof[ch].nsteps==0) return;
    step_engine_start(&APP.ch[ch], ch, &APP.prof[ch], &APP.cfg);
    printf("[host] start ch%d\n", ch);
}
static void on_stop(int ch, void *u){
    (void)u; if (ch<0||ch>=NUM_CHAN) return;
    step_engine_abort(&APP.ch[ch], &g_hal);
    printf("[host] stop ch%d\n", ch);
}

int main(int argc, char **argv) {
    const char *spidev = (argc > 1) ? argv[1] : "/dev/spidev0.0";
    memset(&APP, 0, sizeof(APP));
    step_cfg_default(&APP.cfg);
    for (int k=0;k<NUM_CHAN;k++) APP.ch[k].state = CS_IDLE;

#ifdef __linux__
    /* Dùng driver phần cứng thật; nếu init trả NULL thì giữ stub. */
    {
        const relay_hal_t  *r = relay_ctrl_init();
        const power_hal_t  *p = power_ctrl_init();
        const safety_hal_t *s = safety_init();
        if (r) g_hal.relay  = r;
        if (p) g_hal.power  = p;
        if (s) g_hal.safety = s;
    }
    int fd = spi_bridge_open(spidev, 4000000);
    if (fd < 0) fprintf(stderr, "mo SPI loi (%s) — chay khong SPI\n", spidev);
    int srv = host_server_init(HOST_PORT_CMD);
    host_cmd_cb_t cb = { on_load, on_start, on_stop, NULL };
    spi_status_frame_t frame;
    uint32_t last_tele = 0;

    for (;;) {
        uint32_t now = ctl_now_ms();
        if (fd >= 0 && spi_bridge_read(fd, &frame) == 0)
            bms_update_from_frame(&frame, APP.bms, now);
        if (srv >= 0) host_server_poll(srv, &cb);

        for (int k=0;k<NUM_CHAN;k++)
            step_engine_tick(&APP.ch[k], &APP.bms[k], &g_hal);

        /* telemetry 10Hz */
        if ((uint32_t)(now - last_tele) >= 100) {
            last_tele = now;
            tele_rec_t rec[NUM_CHAN];
            for (int k=0;k<NUM_CHAN;k++){
                float v=0,i=0; if (g_hal.power && g_hal.power->read_meas) g_hal.power->read_meas(k,&v,&i);
                rec[k].ch=(uint8_t)k; rec[k].state=(uint8_t)APP.ch[k].state;
                rec[k].err=(int16_t)APP.ch[k].err;
                rec[k].pack_v=APP.bms[k].pack_v; rec[k].pack_i=APP.bms[k].pack_i;
                rec[k].soc=APP.bms[k].soc; rec[k].max_temp=APP.bms[k].max_temp;
                rec[k].meas_v=v; rec[k].meas_i=i;
                rec[k].online=APP.bms[k].online; rec[k].valid=APP.bms[k].valid; rec[k].hv=APP.bms[k].hv_status;
                rec[k].step_idx=APP.ch[k].step_idx;
            }
            if (srv >= 0) host_server_broadcast(rec, NUM_CHAN);
        }
        usleep(10000);
    }
    host_server_close(srv);
    spi_bridge_close(fd);
#else
    (void)HAL;
    printf("(skeleton: build tren Linux/SBC)\n");
#endif
    return 0;
}
