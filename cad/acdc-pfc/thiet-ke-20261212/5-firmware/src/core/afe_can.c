/* afe_can.c - giao thuc CAN cua Red-Blue cho mo-dun AC/DC (tu dinh nghia; file DBC: can/rb_acdc.dbc).
 * Khung CAN 2.0 chuan, ID 11 bit, 8 byte, byte thap truoc (Intel). Toc do de xuat 500 kbit/s.
 * n = dia chi mo-dun doc tu DIP (1..15; 0 = chua dat -> loi AFE_F_ADDR).
 *
 *   0x100+n  RB_ACDC_Cmd      tram -> mo-dun, chu ky 100 ms (mat > 500 ms khi dang chay -> loi CAN_TIMEOUT)
 *   0x180+n  RB_ACDC_Status   50 ms
 *   0x200+n  RB_ACDC_MeasAC   100 ms
 *   0x280+n  RB_ACDC_MeasDC   50 ms
 *   0x300+n  RB_ACDC_MeasAux  500 ms
 *   0x380+n  RB_ACDC_Fault    200 ms + ngay khi bitmap loi doi
 *   0x400+n  RB_ACDC_Vph      200 ms
 *   0x480+n  RB_ACDC_Iph      200 ms
 *   0x500+n  RB_ACDC_Info     1000 ms
 *   0x580+n  RB_ACDC_ParReq   tram -> mo-dun, theo su kien (doc / ghi / luu tham so, xem afe_nvm.h)
 *   0x600+n  RB_ACDC_ParRsp   tra loi, theo su kien
 *   0x680+n  RB_ACDC_PQCmd    tram -> mo-dun, chu ky 100 ms (lenh P, Q)
 */
#include "afe_app.h"

#define ID_CMD      0x100u
#define ID_STATUS   0x180u
#define ID_MEAS_AC  0x200u
#define ID_MEAS_DC  0x280u
#define ID_MEAS_AUX 0x300u
#define ID_FAULT    0x380u
#define ID_VPH      0x400u
#define ID_IPH      0x480u
#define ID_INFO     0x500u
#define ID_PAR_REQ  0x580u
#define ID_PAR_RSP  0x600u
#define ID_PQ_CMD   0x680u
#define ID_DIAG     0x700u

void afe_can_init(afe_app_t *a)
{
    afe_can_t *c = &a->can;
    c->run_cmd = 0u; c->clear_req = 0u; c->reset_bit_prev = 0u; c->mode = AFE_MODE_BIDIR;
    c->vset = a->par.vdc_ref_nom; c->p_lim_rect = a->par.p_rated; c->p_lim_regen = a->par.p_rated;
    c->alive_prev = 0xFFu; c->rx_seen = 0u; c->rx_age_ms = 0xFFFFFFFFu;
    c->alive_tx = 0u; c->t_tx = 0u; c->fault_sent = 0u; c->diag_sent = 0u;
    c->p_set = 0.0f; c->q_set = 0.0f; c->pq_age_ms = 0xFFFFFFFFu; c->par_rsp_pending = 0u;
}

static void put16(uint8_t *d, uint32_t v) { d[0] = (uint8_t)(v & 0xFFu); d[1] = (uint8_t)((v >> 8) & 0xFFu); }
static uint32_t get16(const uint8_t *d) { return (uint32_t)d[0] | ((uint32_t)d[1] << 8); }
static uint32_t u16sat(float x) { return x <= 0.0f ? 0u : (x >= 65535.0f ? 65535u : (uint32_t)(x + 0.5f)); }
static uint32_t s16sat(float x)
{
    int32_t v = (int32_t)(x >= 0.0f ? x + 0.5f : x - 0.5f);
    if (v > 32767) v = 32767;
    if (v < -32768) v = -32768;
    return (uint32_t)v & 0xFFFFu;
}
static uint32_t u8sat(float x) { return x <= 0.0f ? 0u : (x >= 255.0f ? 255u : (uint32_t)(x + 0.5f)); }

/* ---- nhan lenh ----
 * byte0: bit0 Run, bit1 FaultReset (suon len), bit2..3 Mode (0 hai chieu, 1 chi chinh luu, 2 chi tra luoi)
 * byte1: bit0..3 AliveCounter (phai doi sau moi ban tin; lap lai = ban tin "dong bang", khong duoc tinh)
 * byte2..3: VbusSet  0.1 V   (0 = dung mac dinh 880 V)
 * byte4..5: PLimRect 0.1 kW  (0xFFFF = khong gioi han them)
 * byte6..7: PLimRegen 0.1 kW (0xFFFF = khong gioi han them) */
void afe_can_rx(afe_app_t *a, const afe_can_frame_t *f)
{
    afe_can_t *c = &a->can;
    const afe_params_t *p = &a->par;
    uint32_t alive, rst, mode, v;
    float vset, pr, pg;

    if (a->addr == 0u || f->dlc != 8u) return;
    if (f->id == ID_PAR_REQ + a->addr) {                /* kenh tham so */
        if (afe_par_request(a, f->data, c->par_rsp)) c->par_rsp_pending = 1u;
        return;
    }
    if (f->id == ID_PQ_CMD + a->addr) {                 /* lenh P, Q: byte0..1 PSet 0.01 kW co dau, byte2..3 QSet 0.01 kvar co dau */
        int32_t pi = (int32_t)(int16_t)get16(&f->data[0]), qi = (int32_t)(int16_t)get16(&f->data[2]);
        float ps = 10.0f * (float)pi, qs = 10.0f * (float)qi;
        if (afe_absf(ps) > p->p_rated || afe_absf(qs) > p->q_max) a->prot.warn |= AFE_W_CMD_RANGE;
        c->p_set = afe_clampf(ps, -p->p_rated, p->p_rated);
        c->q_set = afe_clampf(qs, -p->q_max, p->q_max);
        c->pq_age_ms = 0u;
        return;
    }
    if (f->id != (ID_CMD + a->addr)) return;
    alive = f->data[1] & 0x0Fu;
    if (alive == c->alive_prev) return;                 /* ban tin lap: bo, de timeout tu chay */
    c->alive_prev = alive;

    mode = (f->data[0] >> 2) & 0x03u;
    if (mode > AFE_MODE_REGEN_ONLY) { a->prot.warn |= AFE_W_CMD_RANGE; return; }   /* lenh sai: khong chap nhan ca ban tin */

    a->prot.warn &= ~AFE_W_CMD_RANGE;
    v = get16(&f->data[2]);
    vset = (v == 0u) ? p->vdc_ref_nom : 0.1f * (float)v;
    if (vset < p->vdc_set_min) { vset = p->vdc_set_min; a->prot.warn |= AFE_W_CMD_RANGE; }
    if (vset > p->vdc_set_max) { vset = p->vdc_set_max; a->prot.warn |= AFE_W_CMD_RANGE; }
    v = get16(&f->data[4]); pr = (v == 0xFFFFu) ? p->p_rated : 100.0f * (float)v;
    v = get16(&f->data[6]); pg = (v == 0xFFFFu) ? p->p_rated : 100.0f * (float)v;
    if (pr > p->p_rated) { pr = p->p_rated; a->prot.warn |= AFE_W_CMD_RANGE; }
    if (pg > p->p_rated) { pg = p->p_rated; a->prot.warn |= AFE_W_CMD_RANGE; }

    c->vset = vset; c->p_lim_rect = pr; c->p_lim_regen = pg; c->mode = mode;
    c->run_cmd = f->data[0] & 0x01u;
    rst = (f->data[0] >> 1) & 0x01u;
    if (rst && !c->reset_bit_prev) c->clear_req = 1u;
    c->reset_bit_prev = rst;
    c->rx_seen = 1u; c->rx_age_ms = 0u;
}

static void frame(afe_can_frame_t *f, uint32_t id)
{
    uint32_t i;
    f->id = id; f->dlc = 8u;
    for (i = 0; i < 8u; i++) f->data[i] = 0u;
}

uint32_t afe_can_tx(afe_app_t *a, afe_can_frame_t *out, uint32_t max)
{
    afe_can_t *c = &a->can;
    const afe_prot_t *pr = &a->prot;
    const afe_seq_t *s = &a->seq;
    const uint32_t n = a->addr;
    const uint32_t faults = afe_app_faults(a);
    const uint32_t warn = pr->warn | pr->hw_guess | pr->hw_cause;
    const float vdc = a->m.v1 + a->m.v2;
    uint32_t k = 0u, t;
    uint8_t *d;

    if (n == 0u) return 0u;                              /* chua co dia chi: im lang, khong chiem ID cua mo-dun khac */
    t = c->t_tx++;

    if (c->par_rsp_pending && k < max) {                 /* tra loi kenh tham so */
        uint32_t i;
        frame(&out[k], ID_PAR_RSP + n);
        for (i = 0; i < 8u; i++) out[k].data[i] = c->par_rsp[i];
        c->par_rsp_pending = 0u;
        k++;
    }
    if ((t % 50u) == 0u && k < max) {                    /* Status */
        float pav = a->par.p_rated * pr->derate;
        frame(&out[k], ID_STATUS + n); d = out[k].data;
        d[0] = (uint8_t)s->state;
        d[1] = (uint8_t)((s->ready ? 1u : 0u) | (a->pwm_on ? 2u : 0u) | (pr->grid_ok ? 4u : 0u) | (pr->pll_lock ? 8u : 0u)
             | ((a->din & AFE_DI_EPO_OK) ? 16u : 0u) | (a->hw_trip_now ? 32u : 0u)
             | ((warn & AFE_W_TEMP_DERATE) ? 64u : 0u) | ((warn & (AFE_W_START_INHIBIT | AFE_W_RESTART_WAIT)) ? 128u : 0u));
        d[2] = (uint8_t)((s->dout & 0x3Fu) | ((a->par.k1_aux_en ? (a->din & AFE_DI_K1_AUX) : s->k1_est) ? 64u : 0u) | ((a->din & AFE_DI_K3_AUX) ? 128u : 0u));
        d[3] = (uint8_t)(((a->din & AFE_DI_K4_AUX) ? 1u : 0u) | ((c->mode & 3u) << 1) | ((warn & AFE_W_I_LIMIT) ? 8u : 0u)
             | (warn ? 16u : 0u) | ((warn & AFE_W_LOAD_SLEW) ? 32u : 0u)
             | (a->ctrl.pq_on ? 64u : 0u) | (a->nvm.valid ? 128u : 0u));
        d[4] = (uint8_t)a->first_fault;
        d[5] = (uint8_t)((c->alive_tx & 0x0Fu) | ((n & 0x0Fu) << 4));
        put16(&d[6], u16sat(pav * 0.01f));
        c->alive_tx++;
        k++;
    }
    if ((t % 100u) == 3u && k < max) {                   /* MeasAC */
        frame(&out[k], ID_MEAS_AC + n); d = out[k].data;
        put16(&d[0], u16sat(pr->vrms_avg * AFE_SQRT3 * 10.0f));                 /* ap day 0.1 V */
        put16(&d[2], u16sat((a->pll.irms[0] + a->pll.irms[1] + a->pll.irms[2]) * (10.0f / 3.0f)));
        put16(&d[4], u16sat(a->pll.f_hz * 100.0f));
        put16(&d[6], s16sat(-a->ctrl.p_ac * 0.01f * (a->pwm_on ? 1.0f : 0.0f)));   /* 0.01 kW, duong = luoi -> bus */
        k++;
    }
    if ((t % 50u) == 7u && k < max) {                    /* MeasDC */
        frame(&out[k], ID_MEAS_DC + n); d = out[k].data;
        put16(&d[0], u16sat(vdc * 10.0f));
        put16(&d[2], s16sat((a->m.v1 - a->m.v2) * 10.0f));
        put16(&d[4], u16sat(a->m.vout * 10.0f));
        put16(&d[6], s16sat(a->ctrl.pl_lp / (vdc > 100.0f ? vdc : 100.0f) * 10.0f));  /* dong DC loc, 0.1 A, duong = ra tang sau */
        k++;
    }
    if ((t % 500u) == 11u && k < max) {                  /* MeasAux */
        frame(&out[k], ID_MEAS_AUX + n); d = out[k].data;
        d[0] = (uint8_t)u8sat(pr->temp[0] + 40.0f);
        d[1] = (uint8_t)u8sat(pr->temp[1] + 40.0f);
        d[2] = (uint8_t)u8sat(pr->temp[2] + 40.0f);
        d[3] = (uint8_t)u8sat(a->fan_duty * 100.0f);
        put16(&d[4], s16sat(a->ctrl.q_ac * 0.01f * (a->pwm_on ? 1.0f : 0.0f)));    /* 0.01 kvar, duong = phat ra luoi */
        d[6] = (uint8_t)u8sat(pr->unbal_pct * 2.0f);                                /* 0.5 % */
        d[7] = 10u;                                                                 /* doc cong suat cho phep cua tai: 10 MW/s */
        k++;
    }
    if ((((t % 200u) == 13u) || faults != c->fault_sent) && k < max) {   /* Fault */
        frame(&out[k], ID_FAULT + n); d = out[k].data;
        d[0] = (uint8_t)(faults & 0xFFu); d[1] = (uint8_t)((faults >> 8) & 0xFFu);
        d[2] = (uint8_t)((faults >> 16) & 0xFFu); d[3] = (uint8_t)((faults >> 24) & 0xFFu);
        put16(&d[4], warn & 0xFFFFu);
        d[6] = (uint8_t)(a->fault_count & 0xFFu);
        d[7] = (uint8_t)s->state_at_fault;
        c->fault_sent = faults;
        k++;
    }
    if ((((t % 100u) == 29u) || (warn & 0xFFFF0000u) != c->diag_sent) && k < max) {   /* Diag */
        frame(&out[k], ID_DIAG + n); d = out[k].data;
        d[0] = (uint8_t)(warn & 0xFFu); d[1] = (uint8_t)((warn >> 8) & 0xFFu);
        d[2] = (uint8_t)((warn >> 16) & 0xFFu); d[3] = (uint8_t)((warn >> 24) & 0xFFu);
        put16(&d[4], u16sat(((warn & AFE_W_FF_LOST) ? a->par.p_slew_ff_lost : a->par.p_slew_nom) * 1.0e-5f));
        d[6] = (uint8_t)((warn & AFE_W_FF_LOST) ? 1u : 0u); d[7] = 0u;
        c->diag_sent = warn & 0xFFFF0000u;
        k++;
    }
    if ((t % 200u) == 17u && k < max) {                  /* Vph */
        frame(&out[k], ID_VPH + n); d = out[k].data;
        put16(&d[0], u16sat(a->pll.vrms[0] * 10.0f));
        put16(&d[2], u16sat(a->pll.vrms[1] * 10.0f));
        put16(&d[4], u16sat(a->pll.vrms[2] * 10.0f));
        put16(&d[6], s16sat(pr->rocof * 100.0f));
        k++;
    }
    if ((t % 200u) == 19u && k < max) {                  /* Iph */
        frame(&out[k], ID_IPH + n); d = out[k].data;
        put16(&d[0], u16sat(a->pll.irms[0] * 10.0f));
        put16(&d[2], u16sat(a->pll.irms[1] * 10.0f));
        put16(&d[4], u16sat(a->pll.irms[2] * 10.0f));
        put16(&d[6], u16sat(pr->i_pk_hold * 10.0f));
        k++;
    }
    if ((t % 1000u) == 23u && k < max) {                 /* Info */
        frame(&out[k], ID_INFO + n); d = out[k].data;
        d[0] = (uint8_t)AFE_FW_VER_MAJOR; d[1] = (uint8_t)AFE_FW_VER_MINOR; d[2] = (uint8_t)AFE_CAN_PROTO_VER; d[3] = (uint8_t)n;
        put16(&d[4], u16sat(a->par.p_rated * 0.01f));
        put16(&d[6], u16sat(a->par.vdc_ref_nom * 10.0f));
        k++;
    }
    return k;
}
