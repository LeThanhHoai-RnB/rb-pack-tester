/*
 * test_gbt.c — unit-test FSM GB/T 27930 (OS-free, PC gcc). CLEAN-ROOM (Red-Blue).
 * Build: gcc -Iinc src/bms_gbt.c test/test_gbt.c -o test_gbt && ./test_gbt
 */
#include "bms_gbt.h"
#include <stdio.h>

static int fails = 0;
#define CHK(c) do{ if(!(c)){ printf("  FAIL %s (line %d)\n",#c,__LINE__); fails++; } }while(0)

int main(void){
    gbt_cfg_t cfg; gbt_cfg_default(&cfg);
    uint32_t now;

    /* ===== S1: handshake đầy đủ -> CHARGING -> dừng -> DONE ===== */
    printf("S1: handshake day du\n");
    gbt_ctx_t g; gbt_init(&g, &cfg); now = 0;
    CHK(gbt_tick(&g, now) == GBT_CHM);          /* IDLE->HANDSHAKE, phát CHM */
    gbt_on_rx(&g, GBT_BHM, now);                 CHK(g.stage == GBT_RECOGNITION);
    now += 300; CHK(gbt_tick(&g, now) == GBT_CRM);
    gbt_on_rx(&g, GBT_BRM, now);                 CHK(g.stage == GBT_CONFIG);
    now += 300; CHK(gbt_tick(&g, now) == GBT_CML);   /* chưa có BCP -> CML */
    gbt_on_rx(&g, GBT_BCP, now);
    now += 300; CHK(gbt_tick(&g, now) == GBT_CRO);   /* có BCP -> CRO */
    gbt_on_rx(&g, GBT_BRO, now);                 CHK(g.stage == GBT_CHARGING);
    CHK(gbt_ready_to_charge(&g));
    now += 300; CHK(gbt_tick(&g, now) == GBT_CCS);
    gbt_on_rx(&g, GBT_BCS, now);                 /* duy trì */
    now += 300; gbt_tick(&g, now);
    gbt_on_rx(&g, GBT_BST, now);                 CHK(g.stage == GBT_STOP);  /* BMS dừng */
    now += 300; CHK(gbt_tick(&g, now) == GBT_CST);
    gbt_on_rx(&g, GBT_BSD, now);                 CHK(g.stage == GBT_STATS);
    now += 300; gbt_tick(&g, now);               CHK(g.stage == GBT_DONE);
    CHK(g.err == GBT_ERR_NONE);
    printf("  -> stage=%s err=%s\n", gbt_stage_name(g.stage), gbt_err_name(g.err));

    /* ===== S2: không nhận BHM -> handshake timeout ===== */
    printf("S2: handshake timeout\n");
    gbt_init(&g, &cfg); now = 0; gbt_tick(&g, now);     /* vào HANDSHAKE */
    now = cfg.handshake_ms + 1; gbt_tick(&g, now);
    CHK(g.stage == GBT_FAULT); CHK(g.err == GBT_ERR_HANDSHAKE_TO);
    printf("  -> stage=%s err=%s\n", gbt_stage_name(g.stage), gbt_err_name(g.err));

    /* ===== S3: đang sạc mà mất BCS/BCL -> charging rx timeout ===== */
    printf("S3: charging rx timeout\n");
    gbt_init(&g, &cfg); now = 0;
    gbt_tick(&g, now); gbt_on_rx(&g, GBT_BHM, now);
    now += 10; gbt_tick(&g, now); gbt_on_rx(&g, GBT_BRM, now);
    now += 10; gbt_tick(&g, now); gbt_on_rx(&g, GBT_BCP, now); gbt_on_rx(&g, GBT_BRO, now);
    CHK(g.stage == GBT_CHARGING);
    now += cfg.charge_rx_ms + 1; gbt_tick(&g, now);     /* không rx thêm -> timeout */
    CHK(g.stage == GBT_FAULT); CHK(g.err == GBT_ERR_CHARGE_TO);
    printf("  -> stage=%s err=%s\n", gbt_stage_name(g.stage), gbt_err_name(g.err));

    printf(fails ? "\n== CO LOI ==\n" : "\n== PASS ==\n");
    return fails ? 1 : 0;
}
