/*
 * test_safety.c — unit-test safety supervisor (OS-free, PC gcc). CLEAN-ROOM (Red-Blue).
 * Build: gcc -Iinc src/safety_supervisor.c test/test_safety.c -o test_safety && ./test_safety
 */
#include "safety_supervisor.h"
#include <stdio.h>
#include <string.h>

static int forced = 0, last_fault = 0;
static void mock_force(void *u){ (void)u; forced++; }
static void mock_fault(int code, int ch, safety_sev_t sev, void *u){ (void)ch;(void)sev;(void)u; last_fault = code; }
static safety_action_t ACT = { mock_force, mock_fault, NULL };

static safety_input_t clear_in(void){
    safety_input_t in; memset(&in,0,sizeof(in));
    in.fuse_ok = true; in.wd_ok = true; in.imd_kohm = 1000.0f; /* cách điện tốt */
    return in;
}

static int fails = 0;
#define CHK(c) do{ if(!(c)){ printf("  FAIL %s (line %d)\n",#c,__LINE__); fails++; } }while(0)

int main(void){
    safety_cfg_t cfg; safety_cfg_default(&cfg);
    safety_sup_t s; safety_sup_init(&s,&cfg);
    safety_input_t in;

    /* 1. sạch -> NORMAL */
    in = clear_in();
    CHK(safety_sup_eval(&s,&in,&ACT,100) == SYS_NORMAL);
    CHK(safety_ok_to_run(&s));

    /* 2. cửa mở (trip) -> TRIPPED + force */
    forced=0; in = clear_in(); in.door_open = true;
    CHK(safety_sup_eval(&s,&in,&ACT,200) == SYS_TRIPPED);
    CHK(forced > 0);
    CHK(!safety_ok_to_run(&s));
    /* đóng cửa + ack -> NORMAL (door không cần manual reset) */
    in = clear_in();
    CHK(safety_sup_ack(&s,&in));
    CHK(safety_sup_eval(&s,&in,&ACT,300) == SYS_NORMAL);

    /* 3. IMD warn (giữa warn và trip) -> WARNING */
    safety_sup_init(&s,&cfg);
    in = clear_in(); in.imd_kohm = 300.0f;   /* <500 warn, >100 trip */
    CHK(safety_sup_eval(&s,&in,&ACT,400) == SYS_WARNING);
    CHK(!safety_ok_to_run(&s));               /* chỉ NORMAL mới chạy */

    /* 4. IMD trip -> TRIPPED, cần manual reset */
    in = clear_in(); in.imd_kohm = 50.0f;
    CHK(safety_sup_eval(&s,&in,&ACT,500) == SYS_TRIPPED);
    CHK(s.need_manual_reset);

    /* 5. contactor weld: lệnh mở, fb còn đóng, quá weld_ms -> TRIPPED */
    safety_sup_init(&s,&cfg);
    in = clear_in(); in.contactor_cmd[1] = false; in.contactor_fb[1] = true;
    CHK(safety_sup_eval(&s,&in,&ACT,1000) == SYS_NORMAL);      /* mới chớm, chưa đủ thời gian */
    CHK(safety_sup_eval(&s,&in,&ACT,1000+600) == SYS_TRIPPED); /* >500ms -> weld */
    CHK(last_fault >= SF_CONTACTOR_WELD && last_fault < SF_CONTACTOR_WELD+10);

    /* 6. EPO latch: nhấn -> TRIPPED; thả nhưng chưa ack -> vẫn TRIPPED; ack -> NORMAL */
    safety_sup_init(&s,&cfg);
    in = clear_in(); in.epo = true;
    CHK(safety_sup_eval(&s,&in,&ACT,2000) == SYS_TRIPPED);
    in = clear_in();                                  /* thả EPO */
    CHK(safety_sup_eval(&s,&in,&ACT,2100) == SYS_TRIPPED);  /* vẫn latch */
    CHK(safety_sup_ack(&s,&in));                      /* ack thành công (EPO đã hết) */
    CHK(safety_sup_eval(&s,&in,&ACT,2200) == SYS_NORMAL);

    /* 7. ack bị từ chối khi lỗi còn */
    safety_sup_init(&s,&cfg);
    in = clear_in(); in.epo = true;
    safety_sup_eval(&s,&in,&ACT,3000);
    CHK(!safety_sup_ack(&s,&in));                     /* EPO còn -> ack fail */

    /* 8. [流程告警] HARD: mất nguồn hệ thống -> TRIPPED + manual reset */
    safety_sup_init(&s,&cfg);
    in = clear_in(); in.sys_power_loss = true;
    CHK(safety_sup_eval(&s,&in,&ACT,4000) == SYS_TRIPPED);
    CHK(last_fault == SF_SYS_POWER_LOSS);
    CHK(s.need_manual_reset);
    in = clear_in();                                  /* nguồn hồi */
    CHK(safety_sup_ack(&s,&in));
    CHK(safety_sup_eval(&s,&in,&ACT,4100) == SYS_NORMAL);

    /* 9. [流程告警] comms: mạng đứt -> TRIPPED nhưng KHÔNG cần manual reset */
    safety_sup_init(&s,&cfg);
    in = clear_in(); in.network_down = true;
    CHK(safety_sup_eval(&s,&in,&ACT,5000) == SYS_TRIPPED);
    CHK(last_fault == SF_NETWORK_DOWN);
    CHK(!s.need_manual_reset);                         /* comms tự phục hồi */
    in = clear_in();                                  /* mạng hồi */
    CHK(safety_sup_ack(&s,&in));
    CHK(safety_sup_eval(&s,&in,&ACT,5100) == SYS_NORMAL);

    printf(fails ? "\n== CO LOI ==\n" : "\n== PASS ==\n");
    return fails ? 1 : 0;
}
