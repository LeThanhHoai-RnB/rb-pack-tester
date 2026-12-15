/* dcd_can.c - giao thuc CAN cua kenh DC/DC (DE XUAT, cho anh Hoai duyet; bang day du: can/bang-ban-tin.md, can/rb_dcdc.dbc).
 * CAN chuan 11 bit, 8 byte, Intel, 500 kbit/s, CHUNG duong voi mo-dun AC->DC (O-16).
 * ID = goc cua AC->DC + 0x10 + m (m = dia chi kenh 1..15) theo 0-he-thong/01-giao-dien.md muc 2.1 -> khong trung AC->DC (goc + n).
 * Kenh NGHE truc tiep (khong phat) ba ban tin cua moi mo-dun AC->DC: Status 0x180+n, MeasDC 0x280+n, Diag 0x700+n (D-09).
 * Khong dung ID / ten tin hieu cua hang nao khac. */
#include "dcd_app.h"

#define ID_CMD      0x110u
#define ID_STATUS   0x190u
#define ID_MEAS     0x210u
#define ID_MEAS2    0x290u
#define ID_MEASAUX  0x310u
#define ID_FAULT    0x390u
#define ID_LIM      0x410u
#define ID_ENERGY   0x490u
#define ID_INFO     0x510u
/* 0x590 ParReq / 0x610 ParRsp: de danh (doc / ghi tham so) - CHUA lam */
#define ID_DIAG     0x710u

#define ID_ACDC_STATUS  0x180u
#define ID_ACDC_MEASDC  0x280u
#define ID_ACDC_DIAG    0x700u

static uint32_t get16(const uint8_t *d) { return (uint32_t)d[0] | ((uint32_t)d[1] << 8); }
static float gets16(const uint8_t *d) { return (float)(int16_t)get16(d); }
static void put16(uint8_t *d, float v, float lo, float hi)
{
    int32_t x;
    v = dcd_clampf(v, lo, hi);
    x = (int32_t)(v >= 0.0f ? v + 0.5f : v - 0.5f);
    d[0] = (uint8_t)(x & 0xFF); d[1] = (uint8_t)((x >> 8) & 0xFF);
}
static void putu16(uint8_t *d, float v) { put16(d, v, 0.0f, 65535.0f); }
static void puts16(uint8_t *d, float v) { put16(d, v, -32768.0f, 32767.0f); }
static uint8_t putu8(float v) { return (uint8_t)dcd_clampf(v + 0.5f, 0.0f, 255.0f); }
static uint8_t puts8(float v) { v = dcd_clampf(v, -128.0f, 127.0f); return (uint8_t)(int8_t)(v >= 0.0f ? v + 0.5f : v - 0.5f); }

void dcd_can_init(dcd_app_t *a)
{
    dcd_can_t *c = &a->can;
    uint32_t n;
    c->connect_cmd = 0u; c->run_cmd = 0u; c->mode = 0u; c->prechg_mode = 0u;
    c->clear_req = 0u; c->reset_bit_prev = 0u; c->eclr_req = 0u; c->eclr_bit_prev = 0u;
    c->i_set = 0.0f; c->v_set = 0.0f; c->p_set = 0.0f;
    c->lim_vmax = 0.0f; c->lim_vmin = 0.0f; c->lim_ichg = 0.0f; c->lim_idis = 0.0f;
    c->lim_seen = 0u; c->lim_age_ms = 0xFFFFu;
    c->alive_prev = 0xFFu; c->rx_seen = 0u; c->rx_age_ms = 0xFFFFu;
    c->alive_tx = 0u; c->t_tx = 0u; c->fault_sent = 0u; c->warn_sent = 0u; c->diag_sent = 0u;
    for (n = 0u; n < DCD_ACDC_N; n++) {
        c->acdc[n].age_st = c->acdc[n].age_dg = c->acdc[n].age_meas = 0xFFFFu;
        c->acdc[n].ready = 0u; c->acdc[n].ff_lost = 0u; c->acdc[n].slew_w = 0.0f; c->acdc[n].p_avail = 0.0f; c->acdc[n].vbus = 0.0f;
    }
    c->n_ready = 0u; c->ff_lost_any = 0u; c->diag_lost_any = 0u; c->p_avail_sum = 0.0f; c->vbus_acdc = 0.0f;
    c->peer_i = 0.0f; c->peer_age_ms = 0xFFFFu;
}

void dcd_can_rx(dcd_app_t *a, const dcd_can_frame_t *f)
{
    dcd_can_t *c = &a->can;
    const uint8_t *d = f->data;
    const uint32_t base = f->id & 0x7F0u, n = f->id & 0x0Fu;

    if (f->dlc < 8u || n == 0u) return;

    /* ---- mo-dun AC->DC cung bus ---- */
    if (base == ID_ACDC_STATUS || base == ID_ACDC_MEASDC || base == ID_ACDC_DIAG) {
        dcd_acdc_t *m = &c->acdc[n];
        if (!(a->par.acdc_mask & (1u << n))) return;
        if (base == ID_ACDC_STATUS) { m->ready = d[1] & 1u; m->p_avail = (float)get16(d + 6) * 100.0f; m->age_st = 0u; }
        else if (base == ID_ACDC_MEASDC) { m->vbus = (float)get16(d) * 0.1f; m->age_meas = 0u; }
        else { m->slew_w = (float)get16(d + 4) * 1.0e5f; m->ff_lost = d[6] & 1u; m->age_dg = 0u; }
        return;
    }

    /* kenh ghep song song cung pack (F-25): nghe dong pack kenh ban bao trong Meas */
    if (base == ID_MEAS && a->par.par_peer != 0u && n == a->par.par_peer && n != a->addr) { c->peer_i = gets16(d + 2) * 0.01f; c->peer_age_ms = 0u; return; }

    if (n != a->addr) return;

    if (base == ID_CMD) {
        uint32_t alive = d[1] & 0x0Fu, rst = (d[0] >> 1) & 1u, ecl = (d[0] >> 7) & 1u, mode = (d[0] >> 4) & 7u;
        c->run_cmd = d[0] & 1u;
        c->connect_cmd = (d[0] >> 2) & 1u;
        c->prechg_mode = (d[0] >> 3) & 1u;
        c->mode = (mode <= DCD_MODE_CP) ? mode : DCD_MODE_IDLE;
        if (rst && !c->reset_bit_prev && !c->run_cmd) c->clear_req = 1u;      /* suon len, chi khi Run = 0 */
        c->reset_bit_prev = rst;
        if (ecl && !c->eclr_bit_prev) c->eclr_req = 1u;
        c->eclr_bit_prev = ecl;
        c->i_set = gets16(d + 2) * 0.01f;
        c->v_set = (float)get16(d + 4) * 0.1f;
        c->p_set = gets16(d + 6) * 10.0f;
        /* AliveCounter phai doi thi moi tinh la lenh con song (tram treo ma van phat lai khung cu -> coi nhu mat lenh) */
        if (alive != c->alive_prev) { c->rx_age_ms = 0u; c->rx_seen = 1u; }
        c->alive_prev = alive;
    } else if (base == ID_LIM) {
        float vmax = (float)get16(d) * 0.1f, vmin = (float)get16(d + 2) * 0.1f;
        float ichg = (float)get16(d + 4) * 0.1f, idis = (float)get16(d + 6) * 0.1f;
        const uint32_t st = a->seq.state;
        if (vmax <= vmin) return;                                             /* vo nghia: bo */
        if (!c->lim_seen || st < DCD_ST_PRECHG_PACK || st > DCD_ST_STOPPING) {
            c->lim_vmax = vmax; c->lim_vmin = vmin; c->lim_ichg = ichg; c->lim_idis = idis;
        } else {
            /* dang noi pack: chi nhan gia tri CHAT hon (01-giao-dien.md 2.2) */
            if (vmax < c->lim_vmax) c->lim_vmax = vmax;
            if (vmin > c->lim_vmin) c->lim_vmin = vmin;
            if (ichg < c->lim_ichg) c->lim_ichg = ichg;
            if (idis < c->lim_idis) c->lim_idis = idis;
        }
        c->lim_seen = 1u; c->lim_age_ms = 0u;
    }
}

/* goi moi ms truoc bao ve: tuoi ban tin, tong hop cac mo-dun AC->DC */
void dcd_can_slow(dcd_app_t *a)
{
    dcd_can_t *c = &a->can;
    const dcd_params_t *p = &a->par;
    uint32_t n, nr = 0u, nv = 0u, ff = 0u, dl = 0u;
    float ps = 0.0f, vs = 0.0f;

    if (c->rx_age_ms < 0xFFFFu) c->rx_age_ms++;
    if (c->lim_age_ms < 0xFFFFu) c->lim_age_ms++;
    if (c->peer_age_ms < 0xFFFFu) c->peer_age_ms++;
    for (n = 1u; n < DCD_ACDC_N; n++) {
        dcd_acdc_t *m = &c->acdc[n];
        if (m->age_st < 0xFFFFu) m->age_st++;
        if (m->age_dg < 0xFFFFu) m->age_dg++;
        if (m->age_meas < 0xFFFFu) m->age_meas++;
        if (m->ready && m->age_st <= p->acdc_timeout_ms) {
            nr++; ps += m->p_avail;
            if (m->age_dg > p->acdc_diag_ms) dl = 1u; else if (m->ff_lost) ff = 1u;
            if (m->age_meas <= 500u) { vs += m->vbus; nv++; }
        }
    }
    c->n_ready = nr; c->ff_lost_any = ff; c->diag_lost_any = dl; c->p_avail_sum = ps;
    c->vbus_acdc = nv ? vs / (float)nv : 0.0f;
}

static void frame(dcd_can_frame_t *f, uint32_t id)
{
    uint32_t i;
    f->id = id; f->dlc = 8u;
    for (i = 0u; i < 8u; i++) f->data[i] = 0u;
}

/* goi moi ms tu vong chinh; tra so khung can phat */
uint32_t dcd_can_tx(dcd_app_t *a, dcd_can_frame_t *out, uint32_t max)
{
    dcd_can_t *c = &a->can;
    const dcd_params_t *p = &a->par;
    const dcd_meas_t *m = &a->m;
    const uint32_t faults = dcd_app_faults(a) | a->prot.soft_pend, warn = a->prot.warn | a->prot.hw_cause;
    const uint32_t t = c->t_tx++, ad = a->addr, dout = a->seq.dout, din = a->din;
    const uint32_t slew01 = (uint32_t)(a->ctrl.slew_w * 1.0e-4f + 0.5f);      /* 0.01 MW/s */
    uint32_t nf = 0u;
    uint8_t *d;

    if (ad == 0u) return 0u;                                                  /* dia chi khong hop le: khong phat */

    if (t % 20u == 0u && nf < max) {
        frame(&out[nf], ID_MEAS + ad); d = out[nf++].data;
        puts16(d, m->vpack * 10.0f); puts16(d + 2, a->prot.ipack_f2 * 100.0f);
        putu16(d + 4, a->prot.vbus_f * 10.0f); puts16(d + 6, a->ctrl.p_bus * 0.1f);
    }
    if (t % 50u == 1u && nf < max) {
        frame(&out[nf], ID_STATUS + ad); d = out[nf++].data;
        c->alive_tx = (c->alive_tx + 1u) & 0x0Fu;
        d[0] = (uint8_t)((a->seq.state & 0x0Fu) | (c->alive_tx << 4));
        d[1] = (uint8_t)((a->seq.ready ? 1u : 0u) | (a->pwm_on ? 2u : 0u) | ((din & DCD_DI_EPO_OK) ? 4u : 0u) | (a->hw_trip_now ? 8u : 0u)
             | ((a->prot.derate < 1.0f || a->prot.bus_k_chg < 1.0f || a->prot.bus_k_dis < 1.0f) ? 16u : 0u)
             | ((a->ctrl.slew_w < 0.99f * p->p_slew_nom) ? 32u : 0u) | (c->lim_seen ? 64u : 0u) | ((warn & DCD_W_BUS_NOT_READY) ? 0u : 128u));
        d[2] = (uint8_t)((a->ctrl.lim & 0x3Fu) | ((a->prot.derate < 1.0f) ? 0x40u : 0u) | (a->prot.lockout ? 0x80u : 0u));
        d[3] = (uint8_t)(((dout & DCD_DO_KB) ? 1u : 0u) | ((dout & DCD_DO_KBP) ? 2u : 0u) | ((dout & DCD_DO_KPOS) ? 4u : 0u) | ((dout & DCD_DO_KNEG) ? 8u : 0u)
             | ((din & DCD_DI_KB_AUX) ? 16u : 0u) | ((din & DCD_DI_KPOS_AUX) ? 32u : 0u) | ((din & DCD_DI_KNEG_AUX) ? 64u : 0u));
        d[4] = (uint8_t)a->first_fault;
        d[5] = (uint8_t)((ad & 0x0Fu) | ((c->mode & 7u) << 4));
        putu16(d + 6, p->p_rated * a->prot.derate * 0.1f);                    /* PAvail 0.01 kW */
    }
    if (t % 100u == 2u && nf < max) {
        uint32_t k;
        frame(&out[nf], ID_MEAS2 + ad); d = out[nf++].data;
        putu16(d, m->vout * 10.0f); putu16(d + 2, (p->vbin_fitted ? m->vbin : c->vbus_acdc) * 10.0f);
        for (k = 0u; k < DCD_NPH_MAX; k++) d[4u + k] = puts8(a->prot.il_f[k] * 0.5f);       /* 2 A / buoc: +-254 A */
    }
    if ((t % 200u == 3u || faults != c->fault_sent || warn != c->warn_sent) && nf < max) {
        frame(&out[nf], ID_FAULT + ad); d = out[nf++].data;
        d[0] = (uint8_t)faults; d[1] = (uint8_t)(faults >> 8); d[2] = (uint8_t)(faults >> 16); d[3] = (uint8_t)(faults >> 24);
        d[4] = (uint8_t)warn; d[5] = (uint8_t)(warn >> 8);
        d[6] = (uint8_t)(a->fault_count > 255u ? 255u : a->fault_count);
        d[7] = (uint8_t)a->seq.state_at_fault;
        c->fault_sent = faults; c->warn_sent = warn;
    }
    if (t % 100u == 4u && nf < max) {
        frame(&out[nf], ID_ENERGY + ad); d = out[nf++].data;
        putu16(d, (float)(a->ah_chg * 100.0)); putu16(d + 2, (float)(a->ah_dis * 100.0));
        putu16(d + 4, (float)(a->wh_chg * 0.1)); putu16(d + 6, (float)(a->wh_dis * 0.1));
    }
    if ((t % 100u == 5u || slew01 != c->diag_sent) && nf < max) {
        frame(&out[nf], ID_DIAG + ad); d = out[nf++].data;
        d[0] = (uint8_t)slew01; d[1] = (uint8_t)(slew01 >> 8);
        d[2] = (uint8_t)((c->n_ready & 0x0Fu) | (c->ff_lost_any ? 16u : 0u) | (c->diag_lost_any ? 32u : 0u));
        d[3] = (uint8_t)(a->seq.open_loaded_cnt > 255u ? 255u : a->seq.open_loaded_cnt);
        d[4] = puts8(m->v1 - m->v2); d[5] = puts8(m->vo1 - m->vo2);
        d[6] = putu8(a->prot.i_pk_hold);
        d[7] = (uint8_t)(a->seq.phase & 0xFFu);
        c->diag_sent = slew01;
    }
    if (t % 500u == 6u && nf < max) {
        frame(&out[nf], ID_MEASAUX + ad); d = out[nf++].data;
        d[0] = putu8(a->prot.temp[0] + 40.0f); d[1] = putu8(a->prot.temp[1] + 40.0f); d[2] = putu8(a->prot.temp[2] + 40.0f);
        d[3] = putu8(a->prot.temp_max + 40.0f); d[4] = putu8(a->fan_duty * 100.0f);
        putu16(d + 5, a->prot.fan_rpm);
    }
    if (t % 1000u == 7u && nf < max) {
        frame(&out[nf], ID_INFO + ad); d = out[nf++].data;
        d[0] = DCD_FW_VER_MAJOR; d[1] = DCD_FW_VER_MINOR; d[2] = DCD_CAN_PROTO_VER;
        d[3] = (uint8_t)((((p->topo == DCD_TOPO_STK) ? 2u : p->n_ph) & 0x0Fu) | ((p->topo & 0x0Fu) << 4));
        putu16(d + 4, p->i_rated * 10.0f);
        d[6] = putu8(p->p_rated * 0.001f); d[7] = putu8(p->v_pack_abs_max * 0.1f);
    }
    return nf;
}
