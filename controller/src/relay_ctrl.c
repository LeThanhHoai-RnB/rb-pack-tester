/*
 * relay_ctrl.c — Điều khiển relay/contactor qua GPIO (CLEAN-ROOM, Red-Blue).
 * Hiện thực relay_hal_t. Map chân trong hw_config.h.
 */
#include "control_hal.h"
#include "hw_config.h"
#include "gpio_util.h"
#include <stdio.h>

#ifdef __linux__
/* line fd đã mở cho từng relay/input mỗi kênh */
static struct { int c1,r1,bms,kl15,fb; } L[HW_NUM_CHAN];
static int inited = 0;

static int lvl(int on){ return HW_GPIO_ACTIVE_HIGH ? (on?1:0) : (on?0:1); }

static void rc_bms(int ch, bool on){ if(ch<HW_NUM_CHAN) gpio_set(L[ch].bms,  lvl(on)); }
static void rc_kl15(int ch, bool on){ if(ch<HW_NUM_CHAN) gpio_set(L[ch].kl15, lvl(on)); }
static void rc_pre(int ch, bool on){ if(ch<HW_NUM_CHAN) gpio_set(L[ch].r1,   lvl(on)); }
static void rc_main(int ch, bool on){ if(ch<HW_NUM_CHAN) gpio_set(L[ch].c1,   lvl(on)); }
static bool rc_fb(int ch){
    if (ch>=HW_NUM_CHAN || L[ch].fb<0) return true;    /* không có fb -> coi như OK */
    int v = gpio_get(L[ch].fb);
    return HW_GPIO_ACTIVE_HIGH ? (v==1) : (v==0);
}

static const relay_hal_t RLY = { rc_bms, rc_kl15, rc_pre, rc_main, rc_fb };

const relay_hal_t *relay_ctrl_init(void)
{
    if (inited) return &RLY;
    for (int ch=0; ch<HW_NUM_CHAN; ch++){
        const chan_gpio_t *g = &HW_CHAN_GPIO[ch];
        int off = HW_GPIO_ACTIVE_HIGH ? 0 : 1;   /* mức "mở relay" khi init */
        L[ch].c1  = gpio_request(g->c1.chip,  g->c1.line,  1, off);
        L[ch].r1  = gpio_request(g->r1.chip,  g->r1.line,  1, off);
        L[ch].bms = gpio_request(g->bms_plus.chip, g->bms_plus.line, 1, off);
        L[ch].kl15= gpio_request(g->kl15.chip, g->kl15.line, 1, off);
        L[ch].fb  = gpio_request(g->main_fb.chip, g->main_fb.line, 0, 0);
        if (L[ch].c1<0||L[ch].r1<0||L[ch].bms<0||L[ch].kl15<0)
            fprintf(stderr, "relay_ctrl: mo GPIO ch%d loi (kiem hw_config.h)\n", ch);
    }
    inited = 1;
    return &RLY;
}
#else
const relay_hal_t *relay_ctrl_init(void){ return 0; }
#endif
