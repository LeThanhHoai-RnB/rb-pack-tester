/*
 * test_gbt.c — unit-test FSM GB/T 27930 (OS-free, PC gcc). CLEAN-ROOM (Red-Blue).
 * Build: gcc -Iinc src/bms_gbt.c test/test_gbt.c -o test_gbt && ./test_gbt
 */
#include "bms_gbt.h"
#include "bms_gbt_can.h"
#include "bms_gbt_codec.h"
#include "bms_gbt_tp.h"
#include "bms_gbt_adapter.h"
#include <stdio.h>
#include <string.h>

#define APPROX(a,b) ( (a)-(b) < 0.01 && (b)-(a) < 0.01 )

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

    /* ===== S4: lớp CAN GB/T — dựng/tra/phân loại CAN-ID (chuẩn công khai) ===== */
    printf("S4: CAN-ID GB/T\n");
    CHK(gbt_build_id(6,0x26,0xF4,0x56) == 0x1826F456u);   /* CHM = prio6|PF0x26|DA0xF4|SA0x56 */
    CHK(gbt_can_tx_id(GBT_CHM) == 0x1826F456u);
    CHK(gbt_can_tx_id(GBT_CCS) == 0x1812F456u);
    CHK(gbt_can_tx_id(GBT_CST) == 0x101AF456u);
    CHK(gbt_can_classify(0x182756F4u) == GBT_BHM);
    CHK(gbt_can_classify(0x1C0256F4u) == GBT_BRM);
    CHK(gbt_can_classify(0x101956F4u) == GBT_BST);
    CHK(gbt_can_classify(0x12345678u) == GBT_MSG_NONE);
    { const gbt_frame_def_t *d = gbt_frame_def(GBT_BCP); CHK(d && d->tp && d->period_ms==500); }
    printf("  -> CAN map OK\n");

    /* ===== S5: codec payload — dùng VÍ DỤ ĐÃ KIỂM của chuẩn GB/T ===== */
    printf("S5: codec payload GB/T\n");
    /* BHM: 43 0E = 365.1 V */
    { uint8_t d[2]={0x43,0x0E}; gbt_bhm_t o; CHK(gbt_dec_bhm(d,2,&o) && APPROX(o.max_v,365.1)); }
    /* BCL: 68 10 DE 0D 02 = 420.0 V, -45.0 A, mode CC(2) */
    { uint8_t d[5]={0x68,0x10,0xDE,0x0D,0x02}; gbt_bcl_t o;
      CHK(gbt_dec_bcl(d,5,&o) && APPROX(o.demand_v,420.0) && APPROX(o.demand_i,-45.0) && o.mode==2); }
    /* BCP 13B: cell A1 01=4.17V; maxI DE 0D=-45A; rated E8 03=100.0kWh; maxTotV 68 10=420V;
       temp 5F=95-50=45C; SOC B0 00=17.6%; iface 68 10=420V */
    { uint8_t d[13]={0xA1,0x01, 0xDE,0x0D, 0xE8,0x03, 0x68,0x10, 0x5F, 0xB0,0x00, 0x68,0x10}; gbt_bcp_t o;
      CHK(gbt_dec_bcp(d,13,&o) && APPROX(o.cell_max_v,4.17) && APPROX(o.max_i,-45.0)
          && APPROX(o.rated_kwh,100.0) && APPROX(o.max_total_v,420.0)
          && o.max_cell_temp==45 && APPROX(o.soc,17.6) && APPROX(o.iface_v,420.0)); }
    /* BCS 9B: V 68 10=420V; I DE 0D=-45A; cell raw; SOC 50=80%; remain 1E 00=30min */
    { uint8_t d[9]={0x68,0x10,0xDE,0x0D,0x00,0x00,0x50,0x1E,0x00}; gbt_bcs_t o;
      CHK(gbt_dec_bcs(d,9,&o) && APPROX(o.meas_v,420.0) && APPROX(o.meas_i,-45.0)
          && o.soc==0x50 && o.remain_min==30); }
    /* encode CML rồi đọc lại raw: maxV 500V -> raw 5000 */
    { uint8_t b[8]; gbt_enc_cml(b,500.0,300.0,-150.0,0.0);
      CHK(gbt_get_u16(b+0)==5000 && gbt_get_u16(b+2)==3000);
      CHK(APPROX(gbt_dec_i(gbt_get_u16(b+4)),-150.0) && APPROX(gbt_dec_i(gbt_get_u16(b+6)),0.0)); }
    /* encode CCS: 420V, -45A, 5min, allow */
    { uint8_t b[7]; gbt_enc_ccs(b,420.0,-45.0,5,true);
      CHK(gbt_get_u16(b+0)==4200 && APPROX(gbt_dec_i(gbt_get_u16(b+2)),-45.0)
          && gbt_get_u16(b+4)==5 && (b[6]&0x03)==0x01); }
    printf("  -> codec OK\n");

    /* ===== S6: transport-protocol (BAM) round-trip — gói BCP 13B rồi gom lại + decode ===== */
    printf("S6: TP BAM round-trip (BCP)\n");
    {
        uint8_t bcp[13] = {0xA1,0x01, 0xDE,0x0D, 0xE8,0x03, 0x68,0x10, 0x5F, 0xB0,0x00, 0x68,0x10};
        gbt_canframe_t fr[4];
        int nf = gbt_tp_tx_build(0x0600, GBT_ADDR_BMS, bcp, 13, fr, 4);
        CHK(nf == 3);                                 /* 1 TP.CM + 2 TP.DT */
        CHK(gbt_pf(fr[0].id) == GBT_TP_PF_CM && fr[0].data[0] == GBT_TP_CTRL_BAM);
        gbt_tp_rx_t rx; gbt_tp_rx_init(&rx);
        gbt_tp_status_t st = GBT_TP_IGNORED; uint32_t t = 0;
        for (int i = 0; i < nf; i++){ st = gbt_tp_rx_feed(&rx, fr[i].id, fr[i].data, fr[i].dlc, t); t += 50; }
        CHK(st == GBT_TP_COMPLETE);
        CHK(rx.total_size == 13 && rx.pgn == 0x0600);
        CHK(gbt_pgn_to_msg(rx.pgn) == GBT_BCP);
        gbt_bcp_t o;
        CHK(gbt_dec_bcp(rx.buf, rx.total_size, &o) && APPROX(o.cell_max_v,4.17)
            && APPROX(o.max_total_v,420.0) && o.max_cell_temp==45 && APPROX(o.soc,17.6));
        /* timeout: BAM rồi DT đến muộn > 750ms -> ABORT */
        gbt_tp_rx_init(&rx);
        gbt_tp_rx_feed(&rx, fr[0].id, fr[0].data, 8, 0);
        CHK(gbt_tp_rx_feed(&rx, fr[1].id, fr[1].data, 8, 800) == GBT_TP_ABORT);
    }
    printf("  -> TP OK\n");

    /* ===== S7: tích hợp adapter GB/T -> bms_state_t (step_engine dùng được) ===== */
    printf("S7: GB/T -> bms_state_t\n");
    {
        gbt_bms_t ad; gbt_cfg_t gc; gbt_cfg_default(&gc); gbt_bms_init(&ad, &gc);
        bms_state_t bs; memset(&bs, 0, sizeof(bs));
        uint32_t t = 0;
        gbt_canframe_t fr[12]; int nfr;
        gbt_bms_update(&ad, t, &bs);                               /* -> HANDSHAKE, phát CHM */
        /* BHM (áp 365.1V) */
        { uint8_t d[2]={0x43,0x0E}; gbt_bms_on_can(&ad, gbt_can_tx_id(GBT_BHM), d, 2, t); }
        t+=10; gbt_bms_update(&ad, t, &bs);                       /* -> RECOGNITION */
        /* BRM (49B qua TP) */
        { uint8_t brm[49]; memset(brm,0,sizeof(brm));
          nfr=gbt_tp_tx_build(0x0200, GBT_ADDR_BMS, brm, 49, fr, 12);
          for(int i=0;i<nfr;i++) gbt_bms_on_can(&ad, fr[i].id, fr[i].data, fr[i].dlc, t); }
        t+=10; gbt_bms_update(&ad, t, &bs);                       /* -> CONFIG */
        /* BCP (13B qua TP): cell 4.17, maxI -45, rated 100, maxTotV 420, 45C, SOC 17.6, iface 420 */
        { uint8_t bcp[13]={0xA1,0x01,0xDE,0x0D,0xE8,0x03,0x68,0x10,0x5F,0xB0,0x00,0x68,0x10};
          nfr=gbt_tp_tx_build(0x0600, GBT_ADDR_BMS, bcp, 13, fr, 12);
          for(int i=0;i<nfr;i++) gbt_bms_on_can(&ad, fr[i].id, fr[i].data, fr[i].dlc, t); }
        /* BRO ready */
        { uint8_t d[1]={0xAA}; gbt_bms_on_can(&ad, gbt_can_tx_id(GBT_BRO), d, 1, t); }
        t+=10; gbt_bms_update(&ad, t, &bs);                       /* -> CHARGING */
        CHK(bs.online && bs.hv_status==1);                        /* step_engine: BMS "online" */
        CHK(APPROX(bs.ccl,45.0) && bs.max_temp==45);              /* từ BCP */
        /* BCS (9B qua TP): V 420, I -45, cell, SOC 0x50=80, remain 30min */
        { uint8_t bcs[9]={0x68,0x10,0xDE,0x0D,0x00,0x00,0x50,0x1E,0x00};
          nfr=gbt_tp_tx_build(0x1100, GBT_ADDR_BMS, bcs, 9, fr, 12);
          for(int i=0;i<nfr;i++) gbt_bms_on_can(&ad, fr[i].id, fr[i].data, fr[i].dlc, t); }
        t+=10; gbt_bms_update(&ad, t, &bs);
        CHK(APPROX(bs.pack_v,420.0));
        CHK(APPROX(bs.pack_i,45.0));                              /* GB/T -45(sạc) -> R&B +45 */
        CHK(bs.soc==80);
        CHK(bms_ready_for_step(&bs));                             /* đủ điều kiện vào bước */
        printf("  -> online=%d V=%.1f I=%.1f SOC=%.0f ccl=%.0f T=%.0f\n",
               bs.online, bs.pack_v, bs.pack_i, bs.soc, bs.ccl, bs.max_temp);
    }

    printf(fails ? "\n== CO LOI ==\n" : "\n== PASS ==\n");
    return fails ? 1 : 0;
}
