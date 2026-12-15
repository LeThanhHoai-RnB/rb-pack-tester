/* host_sim.c - ban chay tren may tinh: toi da 4 kenh (firmware that + mo hinh mach) noi chung MOT bus DC.
 * Mo hinh mach (plant) la mo hinh CHUYEN MACH (64 buoc moi chu ky dieu khien, song mang tam giac 16 kHz, cap nhat duty 2 lan
 * moi chu ky, thoi gian chet, di-ot khi khoa xung), tham so GIA DINH theo 1-phan-cung/giao-cho-firmware.md ban 1 (13/12/2026).
 * Cuon cam: L giam tuyen tinh tu l_ph (dong 0) xuong l_sat (200 A). KHONG mo hinh: ESR / ESL tu, ho quang tiep diem, nhiet, nhieu do (tru khi bat pl.noise).
 * Bus: mode 0 = nguon cung; 1 = mo hinh HANH VI cua cum AC->DC (droop + tre bac 1, CHUA doi chieu firmware AC->DC);
 *      2 = dat tu ngoai (ghep voi mo phong firmware AC->DC that, xem test/run_with_acdc.py). */
#include <math.h>
#include <string.h>
#include "../src/core/dcd_pwm.h"
#include "../src/core/dcd_app.h"
#include "../src/board/board_scaling.h"
#include "par_table.h"

#define EXPORT __declspec(dllexport)
#define NCH   4
#define NSUB  64
#define TXQ   8192

#define PL_FIELDS(X) \
    X(l_ph) X(l_sat) X(rl) X(cu) X(cl) X(co1) X(co2) X(r_link) X(r_bp) X(r_bal) X(r_dis_in) X(r_dis_out) X(tdead) X(ph_stk) \
    X(pack_on) X(pack_e) X(pack_r) X(cab_l) X(short_out_r) \
    X(hw_oc) X(hw_ov_bus) X(hw_ov_half) X(hw_ov_out) X(sw_short) X(ilock_ok) X(k_close_ms) X(k_open_ms) \
    X(weld_kpos) X(weld_kneg) X(weld_kb) X(noclose_kpos) X(noclose_kneg) X(noclose_kb) X(aux_lie) \
    X(epo_ok) X(addr) X(fan_rpm) X(ntc0) X(ntc1) X(ntc2) X(ph_dead) X(stall_fast) X(noise) \
    X(v1) X(v2) X(vo1) X(vo2) X(io) X(il0) X(il1) X(il2) X(il3) X(i_bus) X(p_bus) \
    X(kpos) X(kneg) X(kb) X(kbp) X(hw_latch) X(hw_cause)

#define ST_FIELDS(X) X(il_pk) X(io_max) X(io_min) X(vb_min) X(vb_max) X(vo_max) X(dvm_max) X(dvo_max) X(vbus_min) X(vbus_max) X(io_s1) X(io_s2) X(io_n)

typedef struct {
#define X(n) double n;
    PL_FIELDS(X)
    ST_FIELDS(X)
#undef X
    double xpos, xneg, xkb, xkbp;          /* vi tri tiep diem 0..1 */
    double tdd[DCD_NPH_MAX];
    int g_prev[DCD_NPH_MAX];
    double il_acc[DCD_NPH_MAX], il_acc_prev[DCD_NPH_MAX];
    float duty_act[DCD_NPH_MAX], duty_nxt[DCD_NPH_MAX];
    int pwm_en;
    int sf_mode[DCD_ADC_FAST_N];
    double sf_val[DCD_ADC_FAST_N];
    uint16_t adc_last[DCD_ADC_FAST_N];
    double p_acc;
    uint32_t rng;
} plant_t;

typedef struct {
    dcd_app_t app;
    plant_t pl;
    dcd_fast_in_t fin; dcd_fast_out_t fout;
    dcd_slow_in_t sin; dcd_slow_out_t sout;
    uint32_t div;
} chan_t;

static struct {
    int n;
    chan_t ch[NCH];
    double mode, v, v_set, cbus, n_mod, kd, tau, pmax, vnom, p_src, p_load, p_acc;
    uint32_t sub;                           /* 0..2*NSUB-1 trong chu ky song mang */
    dcd_can_frame_t txq[TXQ]; uint32_t tx_w, tx_r;
    double t;
} G;

static double *il_ptr(plant_t *P, int k) { return k == 0 ? &P->il0 : k == 1 ? &P->il1 : k == 2 ? &P->il2 : &P->il3; }

static void plant_default(plant_t *P, int addr)
{
    memset(P, 0, sizeof *P);
    P->l_ph = 230e-6; P->l_sat = 160e-6; P->rl = 0.005; P->cu = 300e-6; P->cl = 300e-6; P->co1 = 200e-6; P->co2 = 200e-6;
    P->r_link = 0.03; P->r_bp = 100.0; P->r_bal = 100e3; P->r_dis_in = 5.6e3; P->r_dis_out = 2e3; P->tdead = 1.5e-6; P->ph_stk = 0.5;
    P->pack_on = 1; P->pack_e = 400.0; P->pack_r = 0.10; P->cab_l = 5e-6; P->short_out_r = 0;
    P->hw_oc = 200.0; P->hw_ov_bus = 960.0; P->hw_ov_half = 488.0; P->hw_ov_out = 440.0; P->ilock_ok = 1; P->k_close_ms = 15; P->k_open_ms = 10;
    P->epo_ok = 1; P->addr = addr; P->fan_rpm = 3000; P->ntc0 = P->ntc1 = P->ntc2 = 2048;
    P->rng = 12345u + (uint32_t)addr;
}

static void stat_reset(plant_t *P)
{
    P->il_pk = 0; P->io_max = -1e9; P->io_min = 1e9; P->vb_min = 1e9; P->vb_max = -1e9; P->vo_max = -1e9;
    P->dvm_max = 0; P->dvo_max = 0; P->vbus_min = 1e9; P->vbus_max = -1e9; P->io_s1 = P->io_s2 = P->io_n = 0;
}

static double tri(double th) { th -= floor(th); return th < 0.5 ? 2.0 * th : 2.0 - 2.0 * th; }

static void plant_sub(chan_t *C, double vbus, double dt, double theta)
{
    plant_t *P = &C->pl;
    const dcd_params_t *par = &C->app.par;
    const int stk = (par->topo == DCD_TOPO_STK);
    const int n = stk ? 2 : (int)par->n_ph;
    const double vbt = P->v1 + P->v2;
    const int gate_ok = P->pwm_en && P->hw_latch == 0 && P->epo_ok != 0;
    double draw[2] = { 0, 0 }, isum = 0, vout, ix, ibus, a;
    int k;

    for (k = 0; k < n; k++) {
        double *ip = il_ptr(P, k), i = *ip;
        const double vbk = stk ? (k == 0 ? P->v1 : P->v2) : vbt;
        const double vok = stk ? (k == 0 ? P->vo1 : P->vo2) : P->vo1;
        const double ph = stk ? P->ph_stk * k : (double)k / n;
        const int g = (double)P->duty_act[k] > tri(theta + ph);
        const double ai = fabs(i) > 250.0 ? 250.0 : fabs(i);
        const double L = (P->l_sat > 0) ? P->l_ph - (P->l_ph - P->l_sat) * ai / 200.0 : P->l_ph;
        int s, diode = 0;
        if (!gate_ok || (((int)P->ph_dead >> k) & 1)) diode = 1;
        else {
            if (g != P->g_prev[k]) { P->g_prev[k] = g; P->tdd[k] = P->tdead; }
            if (P->tdd[k] > 0) { P->tdd[k] -= dt; diode = 1; }
        }
        if (((int)P->sw_short >> k) & 1) { s = 1; i += (vbk - vok - P->rl * i) / L * dt; }      /* van noi nguon chap (F-03): bus noi thang cuon cam */
        else if (diode) {
            if (i > 0) s = 0; else if (i < 0) s = 1; else s = (vok > vbk) ? 1 : (vok < 0 ? 0 : -1);
            if (s >= 0) {
                double in = i + ((s ? vbk : 0.0) - vok - P->rl * i) / L * dt;
                if ((i > 0 && in < 0) || (i < 0 && in > 0)) in = 0;
                i = in;
            }
        } else { s = g; i += ((s ? vbk : 0.0) - vok - P->rl * i) / L * dt; }
        *ip = i; P->il_acc[k] += i; isum += i;
        if (s == 1) draw[stk ? k : 0] += i;
        a = fabs(i); if (a > P->il_pk) P->il_pk = a;
        if (a > P->hw_oc && !P->hw_latch) { P->hw_latch = 1; P->hw_cause = 1; }
    }
    if (!stk) draw[1] = draw[0];

    ibus = (P->kb > 0.5) ? (vbus - vbt) / P->r_link : (P->kbp > 0.5 ? (vbus - vbt) / P->r_bp : 0.0);
    P->i_bus = ibus; P->p_acc += vbus * ibus;
    a = (C->sout.dout & DCD_DO_DIS_IN) ? vbt / P->r_dis_in : 0.0;
    P->v1 += (ibus - draw[0] - P->v1 / P->r_bal - a) / P->cu * dt;
    P->v2 += (ibus - draw[1] - P->v2 / P->r_bal - a) / P->cl * dt;
    if ((P->v1 + P->v2 > P->hw_ov_bus || P->v1 > P->hw_ov_half || P->v2 > P->hw_ov_half) && !P->hw_latch) { P->hw_latch = 1; P->hw_cause = 2; }

    vout = P->vo1 + P->vo2;
    ix = (P->short_out_r > 0 ? vout / P->short_out_r : 0.0) + ((C->sout.dout & DCD_DO_DIS_OUT) ? vout / P->r_dis_out : 0.0);
    if (P->kpos > 0.5 && P->kneg > 0.5 && P->pack_on > 0.5) P->io = (P->io + (vout - P->pack_e) / P->cab_l * dt) / (1.0 + P->pack_r / P->cab_l * dt);   /* an theo R: on dinh ca khi R lon */
    else P->io = 0;
    if (stk) {
        P->vo1 += (P->il0 - P->io - ix) / P->co1 * dt;
        P->vo2 += (P->il1 - P->io - ix) / P->co2 * dt;
    } else P->vo1 += (isum - P->io - ix) / P->co1 * dt;

    if ((P->vo1 > P->hw_ov_out || P->vo2 > P->hw_ov_out) && !P->hw_latch) { P->hw_latch = 1; P->hw_cause = 2; }
    /* bo so sanh trong chip tren Vo1 / Vo2 (F-27): nguong do firmware dat, khoa xung qua HRTIM khong qua phan mem (tre < 1 buoc mo hinh) */
    if (C->sout.vo_trip > 0.0f && (P->vo1 > C->sout.vo_trip || P->vo2 > C->sout.vo_trip) && !P->hw_latch) { P->hw_latch = 1; P->hw_cause = 2; }

    P->io_s1 += P->io; P->io_s2 += P->io * P->io; P->io_n += 1.0;
    if (P->io > P->io_max) P->io_max = P->io;
    if (P->io < P->io_min) P->io_min = P->io;
    if (vbt < P->vb_min) P->vb_min = vbt;
    if (vbt > P->vb_max) P->vb_max = vbt;
    if (vout > P->vo_max) P->vo_max = vout;
    a = fabs(P->v1 - P->v2); if (a > P->dvm_max) P->dvm_max = a;
    a = fabs(P->vo1 - P->vo2); if (a > P->dvo_max) P->dvo_max = a;
    if (vbus < P->vbus_min) P->vbus_min = vbus;
    if (vbus > P->vbus_max) P->vbus_max = vbus;
}

static void contact(double *x, double *state, int cmd, double weld, double noclose, double tc, double to)
{
    if (cmd && noclose < 0.5) { *x += 1.0 / (tc > 0.5 ? tc : 0.5); if (*x >= 1.0) { *x = 1.0; *state = 1; } }
    else { *x -= 1.0 / (to > 0.5 ? to : 0.5); if (*x <= 0.0) { *x = 0.0; if (weld < 0.5) *state = 0; } }
    if (weld > 0.5 && *state > 0.5) *state = 1;
}

static uint16_t adc_code(plant_t *P, int ch, double val, double gain, double ofs)
{
    double x = ofs + val / gain;
    int m = P->sf_mode[ch];
    if (P->noise > 0) { P->rng = P->rng * 1664525u + 1013904223u; x += P->noise * ((double)(P->rng >> 8) / 8388608.0 - 1.0); }
    if (m == 1) x = ofs;                                   /* doc 0 (mat tin hieu) */
    else if (m == 2) x = P->adc_last[ch];                  /* ket gia tri cu */
    else if (m == 3) x = ofs + val * P->sf_val[ch] / gain; /* sai he so */
    else if (m == 4) x = 4095;                             /* kich tran */
    else if (m == 5) x = ofs + (val + P->sf_val[ch]) / gain;   /* lech offset (don vi SI) */
    if (x < 0) x = 0;
    if (x > 4095) x = 4095;
    P->adc_last[ch] = (uint16_t)(x + 0.5);
    return P->adc_last[ch];
}

static void sample(chan_t *C)
{
    plant_t *P = &C->pl;
    const int stk = (C->app.par.topo == DCD_TOPO_STK);
    const double closed = (P->kpos > 0.5 && P->kneg > 0.5);
    const double vout = P->vo1 + P->vo2;
    const double vpack = closed ? vout : (P->pack_on > 0.5 ? P->pack_e : 0.0);
    uint16_t *a = C->fin.adc;
    int k;
    for (k = 0; k < (int)DCD_NPH_MAX; k++) {
        double i = stk ? *il_ptr(P, k) : (P->il_acc[k] + P->il_acc_prev[k]) / (2.0 * NSUB);   /* PAR: mau dong bo rieng tung nhanh ~ trung binh 1 chu ky song mang */
        P->il_acc_prev[k] = P->il_acc[k];
        a[DCD_ADC_IL1 + k] = adc_code(P, DCD_ADC_IL1 + k, i, BRD_K_IL, BRD_OFS_BIPOLAR);
        P->il_acc[k] = 0;
    }
    a[DCD_ADC_VBP] = adc_code(P, DCD_ADC_VBP, P->v1, BRD_K_VHALF, 0);
    a[DCD_ADC_VBN] = adc_code(P, DCD_ADC_VBN, P->v2, BRD_K_VHALF, 0);
    a[DCD_ADC_VO1] = adc_code(P, DCD_ADC_VO1, P->vo1, BRD_K_VO, 0);
    a[DCD_ADC_VO2] = adc_code(P, DCD_ADC_VO2, P->vo2, BRD_K_VO, 0);
    a[DCD_ADC_VPACK] = adc_code(P, DCD_ADC_VPACK, vpack, BRD_K_VPACK, BRD_OFS_BIPOLAR);
    a[DCD_ADC_IPACK] = adc_code(P, DCD_ADC_IPACK, P->io, BRD_K_IPACK, BRD_OFS_BIPOLAR);
    a[DCD_ADC_VBIN] = adc_code(P, DCD_ADC_VBIN, G.v, BRD_K_VBIN, 0);
    C->fin.hw_trip = P->hw_latch > 0.5 ? 1u : 0u;
}

static void slow(chan_t *C)
{
    plant_t *P = &C->pl;
    dcd_can_frame_t f[12];
    uint32_t n, i, d;
    int lie = P->aux_lie > 0.5;
    C->sin.adc_ntc[0] = (uint16_t)P->ntc0; C->sin.adc_ntc[1] = (uint16_t)P->ntc1; C->sin.adc_ntc[2] = (uint16_t)P->ntc2; C->sin.adc_ntc[3] = 2048;
    C->sin.addr = (uint32_t)P->addr; C->sin.fan_rpm = (float)P->fan_rpm;
    d = C->sout.dout;
    C->sin.din = (P->epo_ok > 0.5 ? DCD_DI_EPO_OK : 0u) | (P->ilock_ok > 0.5 ? DCD_DI_ILOCK_OK : 0u)
               | (((lie ? (d & DCD_DO_KPOS) != 0u : P->kpos > 0.5)) ? DCD_DI_KPOS_AUX : 0u)
               | (((lie ? (d & DCD_DO_KNEG) != 0u : P->kneg > 0.5)) ? DCD_DI_KNEG_AUX : 0u)
               | (((lie ? (d & DCD_DO_KB) != 0u : P->kb > 0.5)) ? DCD_DI_KB_AUX : 0u)
               | (P->hw_latch > 0.5 ? DCD_DI_LATCHED : 0u)
               | ((P->hw_latch > 0.5 && P->hw_cause == 1) ? DCD_DI_OC_FLT : 0u) | ((P->hw_latch > 0.5 && P->hw_cause == 2) ? DCD_DI_OV_FLT : 0u);
    dcd_app_slow(&C->app, &C->sin, &C->sout);
    d = (P->epo_ok > 0.5) ? C->sout.dout : (C->sout.dout & ~DCD_DO_K_ALL);    /* vong dung khan bang day cat cuon hut */
    contact(&P->xpos, &P->kpos, (d & DCD_DO_KPOS) != 0u && P->ilock_ok > 0.5, P->weld_kpos, P->noclose_kpos, P->k_close_ms, P->k_open_ms);
    contact(&P->xneg, &P->kneg, (d & DCD_DO_KNEG) != 0u && P->ilock_ok > 0.5, P->weld_kneg, P->noclose_kneg, P->k_close_ms, P->k_open_ms);
    contact(&P->xkb, &P->kb, (d & DCD_DO_KB) != 0u, P->weld_kb, P->noclose_kb, P->k_close_ms, P->k_open_ms);
    contact(&P->xkbp, &P->kbp, (d & DCD_DO_KBP) != 0u, 0, 0, P->k_close_ms, P->k_open_ms);
    if ((C->sout.dout & DCD_DO_FLT_RST) && fabs(P->il0) < P->hw_oc && fabs(P->il1) < P->hw_oc && P->v1 + P->v2 < P->hw_ov_bus) { P->hw_latch = 0; P->hw_cause = 0; }
    n = dcd_can_tx(&C->app, f, 12u);
    for (i = 0; i < n; i++) { G.txq[G.tx_w % TXQ] = f[i]; G.tx_w++; }
}

EXPORT void h_init(int n)
{
    int c;
    memset(&G, 0, sizeof G);
    G.n = n < 1 ? 1 : (n > NCH ? NCH : n);
    G.mode = 0; G.v = 880.0; G.v_set = 880.0; G.n_mod = 4; G.cbus = 1.5e-3; G.kd = 50e3 / 17.6; G.tau = 0.5e-3; G.pmax = 55e3; G.vnom = 880.0;
    for (c = 0; c < NCH; c++) {
        dcd_app_init(&G.ch[c].app);
        plant_default(&G.ch[c].pl, c + 1);
        stat_reset(&G.ch[c].pl);
    }
}

EXPORT void h_step(int n_samples)
{
    const double dt = (double)DCD_TC / NSUB;
    int s, c, k, sub;
    for (s = 0; s < n_samples; s++) {
        for (c = 0; c < G.n; c++) {
            chan_t *C = &G.ch[c];
            plant_t *P = &C->pl;
            for (k = 0; k < (int)DCD_NPH_MAX; k++) P->duty_act[k] = P->duty_nxt[k];     /* duty tinh o ngat truoc co hieu luc tu day */
            sample(C);
            if (P->stall_fast < 0.5) dcd_app_fast(&C->app, &C->fin, &C->fout);
            for (k = 0; k < (int)DCD_NPH_MAX; k++) P->duty_nxt[k] = C->fout.duty[k];
            if (!C->fout.pwm_enable) P->pwm_en = 0;                                      /* khoa xung co hieu luc ngay */
            else if (!P->pwm_en) { P->pwm_en = 1; for (k = 0; k < (int)DCD_NPH_MAX; k++) P->duty_act[k] = P->duty_nxt[k]; }
            if (++C->div >= DCD_SLOW_DIV) { C->div = 0; slow(C); }
            P->p_acc = 0;
        }
        if (G.mode > 0.5 && G.mode < 1.5) {
            double pt = G.kd * (G.vnom - G.v);
            if (pt > G.pmax) pt = G.pmax;
            if (pt < -G.pmax) pt = -G.pmax;
            G.p_src += (G.n_mod * pt - G.p_src) * ((double)DCD_TC / (G.tau + (double)DCD_TC));
        }
        G.p_acc = 0;
        for (sub = 0; sub < NSUB; sub++) {
            const double theta = (double)G.sub / (2.0 * NSUB);
            double isum = 0;
            for (c = 0; c < G.n; c++) { plant_sub(&G.ch[c], G.v, dt, theta); isum += G.ch[c].pl.i_bus; }
            G.p_acc += G.v * isum;
            if (G.mode < 0.5) G.v = G.v_set;
            else if (G.mode < 1.5) G.v += (G.p_src / (G.v > 100.0 ? G.v : 100.0) - isum) / (G.n_mod * G.cbus) * dt;
            if (++G.sub >= 2u * NSUB) G.sub = 0;
        }
        G.p_load = G.p_acc / NSUB;
        for (c = 0; c < G.n; c++) G.ch[c].pl.p_bus = G.ch[c].pl.p_acc / NSUB;
        G.t += (double)DCD_TC;
    }
}

EXPORT void h_pwm_cmp(double duty, int stk, int n, int k, unsigned per, unsigned cmp_min, unsigned *c1, unsigned *c2)
{
    dcd_pwm_cmp_t c; dcd_pwm_cmp((float)duty, dcd_pwm_center((uint32_t)stk, (uint32_t)n, (uint32_t)k), per, cmp_min, &c); *c1 = c.cmp1; *c2 = c.cmp2;
}
EXPORT void h_bus_set(double v) { G.v = v; G.v_set = v; }
EXPORT double h_bus_pload(void) { return G.p_load; }
EXPORT void h_stat_reset(int ch) { stat_reset(&G.ch[ch].pl); }
EXPORT void h_sensor_fault(int ch, int adc, int mode, double val) { G.ch[ch].pl.sf_mode[adc] = mode; G.ch[ch].pl.sf_val[adc] = val; }
EXPORT void h_topo_par(int ch, int n_ph)
{
    dcd_params_topo_par(&G.ch[ch].app.par, (uint32_t)n_ph);
    G.ch[ch].pl.l_ph = 550e-6; G.ch[ch].pl.l_sat = 0; G.ch[ch].pl.co1 = 100e-6; G.ch[ch].pl.hw_ov_out = 880.0;
    G.ch[ch].pl.hw_oc = 75.0;               /* GIA DINH: bo so sanh cung dat theo dong moi nhanh */
}

EXPORT void h_can_rx(unsigned id, const unsigned char *data)
{
    dcd_can_frame_t f;
    int c;
    f.id = id; f.dlc = 8u; memcpy(f.data, data, 8);
    for (c = 0; c < G.n; c++) dcd_can_rx(&G.ch[c].app, &f);
}

EXPORT int h_can_tx(unsigned *id, unsigned char *data)
{
    if (G.tx_w - G.tx_r > TXQ) G.tx_r = G.tx_w - TXQ;
    if (G.tx_r == G.tx_w) return 0;
    *id = G.txq[G.tx_r % TXQ].id; memcpy(data, G.txq[G.tx_r % TXQ].data, 8); G.tx_r++;
    return 1;
}

#define FW_FIELDS(X) \
    X("state", a->seq.state) X("phase", a->seq.phase) X("faults", dcd_app_faults(a)) X("warn", a->prot.warn) X("first_fault", a->first_fault) \
    X("fault_count", a->fault_count) X("state_at_fault", a->seq.state_at_fault) X("pwm_on", a->pwm_on) X("dout", a->seq.dout) X("din", a->din) \
    X("i_ref", a->ctrl.i_ref) X("i_cmd", a->ctrl.i_cmd) X("lim", a->ctrl.lim) X("slew_w", a->ctrl.slew_w) X("p_bus", a->ctrl.p_bus) X("p_out", a->ctrl.p_out) \
    X("vpack", a->m.vpack) X("vout", a->m.vout) X("vo1", a->m.vo1) X("vo2", a->m.vo2) X("v1", a->m.v1) X("v2", a->m.v2) X("ipack", a->m.ipack) \
    X("i_out", a->m.i_out) X("il0", a->m.il[0]) X("il1", a->m.il[1]) X("il2", a->m.il[2]) X("duty0", a->ctrl.duty[0]) X("duty1", a->ctrl.duty[1]) \
    X("dv_tgt", a->ctrl.dv_tgt) X("di_bal", a->ctrl.di_bal) X("derate", a->prot.derate) X("n_ready", a->can.n_ready) X("kp_closed", a->kp_closed) \
    X("temp_max", a->prot.temp_max) X("fan_duty", a->fan_duty) X("ah_chg", a->ah_chg) X("ah_dis", a->ah_dis) X("wh_chg", a->wh_chg) X("wh_dis", a->wh_dis) \
    X("open_loaded_cnt", a->seq.open_loaded_cnt) X("t_ms", a->t_ms) X("hw_cause", a->prot.hw_cause) X("ipack_f", a->prot.ipack_f) \
    X("lim_vmax", a->can.lim_vmax) X("lim_vmin", a->can.lim_vmin) X("lim_ichg", a->can.lim_ichg) X("lim_idis", a->can.lim_idis) \
    X("i_trim", a->ctrl.i_trim) X("dab_f", a->prot.dab_f) X("di_f", a->prot.di_f) X("soft_pend", a->prot.soft_pend) X("lockout", a->prot.lockout) X("ipack_f2", a->prot.ipack_f2) X("sat_d", a->ctrl.sat_d) \
    X("vbus_acdc", a->can.vbus_acdc) X("i_pk_hold", a->prot.i_pk_hold) X("bus_k_chg", a->prot.bus_k_chg) X("bus_k_dis", a->prot.bus_k_dis)

EXPORT double h_get(int ch, const char *n)
{
    chan_t *C = &G.ch[ch];
    dcd_app_t *a = &C->app;
    plant_t *P = &C->pl;
    if (!strncmp(n, "pl.", 3)) {
#define X(f) if (!strcmp(n + 3, #f)) return P->f;
        PL_FIELDS(X)
#undef X
    } else if (!strncmp(n, "st.", 3)) {
#define X(f) if (!strcmp(n + 3, #f)) return P->f;
        ST_FIELDS(X)
#undef X
    } else if (!strncmp(n, "par.", 4)) {
#define XF(f) if (!strcmp(n + 4, #f)) return (double)a->par.f;
        PAR_TABLE(XF, XF)
#undef XF
    } else if (!strncmp(n, "bus.", 4)) {
        if (!strcmp(n + 4, "v")) return G.v;
        if (!strcmp(n + 4, "p")) return G.p_load;
        if (!strcmp(n + 4, "p_src")) return G.p_src;
        if (!strcmp(n + 4, "t")) return G.t;
    } else {
#define X(s, e) if (!strcmp(n, s)) return (double)(e);
        FW_FIELDS(X)
#undef X
    }
    return -9.99e99;                        /* ten sai: tra gia tri khong the nham */
}

EXPORT int h_set(int ch, const char *n, double v)
{
    chan_t *C = &G.ch[ch];
    dcd_app_t *a = &C->app;
    plant_t *P = &C->pl;
    if (!strncmp(n, "pl.", 3)) {
#define X(f) if (!strcmp(n + 3, #f)) { P->f = v; return 1; }
        PL_FIELDS(X)
#undef X
    } else if (!strncmp(n, "par.", 4)) {
#define XF(f) if (!strcmp(n + 4, #f)) { a->par.f = (float)v; return 1; }
#define XU(f) if (!strcmp(n + 4, #f)) { a->par.f = (uint32_t)v; return 1; }
        PAR_TABLE(XF, XU)
#undef XF
#undef XU
    } else if (!strncmp(n, "bus.", 4)) {
        if (!strcmp(n + 4, "mode")) { G.mode = v; return 1; }
        if (!strcmp(n + 4, "v")) { G.v = v; G.v_set = v; return 1; }
        if (!strcmp(n + 4, "n_mod")) { G.n_mod = v; return 1; }
        if (!strcmp(n + 4, "cbus")) { G.cbus = v; return 1; }
        if (!strcmp(n + 4, "pmax")) { G.pmax = v; return 1; }
        if (!strcmp(n + 4, "tau")) { G.tau = v; return 1; }
        if (!strcmp(n + 4, "vnom")) { G.vnom = v; return 1; }
    }
    return 0;
}
