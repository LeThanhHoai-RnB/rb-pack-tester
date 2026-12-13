/* afe_nvm.c - bang tham so co ma so, hieu chuan, dong goi ban luu (xem afe_nvm.h). */
#include <stddef.h>
#include <string.h>
#include "afe_app.h"

#define PF(id, field, lo, hi)        { (id), AFE_PAR_F32, 0u, (uint32_t)offsetof(afe_app_t, par.field), (lo), (hi) }
#define PFR(id, field, lo, hi)       { (id), AFE_PAR_F32, AFE_PAR_FL_REINIT, (uint32_t)offsetof(afe_app_t, par.field), (lo), (hi) }
#define PU(id, field, lo, hi)        { (id), AFE_PAR_U32, 0u, (uint32_t)offsetof(afe_app_t, par.field), (lo), (hi) }
#define PCAL(ch)                     { (uint16_t)(0x1000u + (ch)), AFE_PAR_F32, 0u, \
                                       (uint32_t)(offsetof(afe_app_t, scale.cal) + sizeof(float) * (ch)), 0.90f, 1.10f }

/* Nhom ma: 0x01xx dinh muc + ung dung, 0x02xx dieu khien, 0x03xx bao ve luoi, 0x04xx bao ve / phu tro, 0x10xx hieu chuan.
 * KHONG doi ma da cap; tham so moi lay ma moi. Gioi han la gioi han AN TOAN de nhap, khong phai gia tri khuyen dung. */
static const afe_par_desc_t tab[] = {
    /* ---- dinh muc + ung dung ---- */
    PFR(0x0100u, vll_nom, 380.0f, 480.0f),
    PFR(0x0101u, vll_nom_lo, 342.0f, 480.0f),
    PFR(0x0102u, f_nom, 50.0f, 60.0f),
    PF(0x0103u, p_rated, 5000.0f, 50000.0f),
    PF(0x0104u, vdc_ref_nom, 840.0f, 900.0f),
    PF(0x0105u, vdc_set_min, 800.0f, 880.0f),
    PF(0x0106u, vdc_set_max, 880.0f, 920.0f),
    PU(0x0110u, app_mode, 0.0f, 1.0f),
    PF(0x0111u, q_max, 0.0f, 50000.0f),
    PF(0x0112u, pq_ramp, 10000.0f, 5.0e6f),
    PU(0x0113u, q_prio, 0.0f, 1.0f),
    PF(0x0114u, pq_vbus_lo, 760.0f, 870.0f),
    PF(0x0115u, pq_vbus_hi, 890.0f, 940.0f),
    PF(0x0116u, pq_vbus_band, 5.0f, 60.0f),
    PU(0x0117u, pq_timeout_ms, 100.0f, 10000.0f),
    /* ---- dieu khien ---- */
    PF(0x0200u, kp_i, 0.3f, 4.0f),
    PF(0x0201u, ki_i, 50.0f, 3000.0f),
    PF(0x0202u, kr6, 0.0f, 2000.0f),
    PF(0x0203u, wv, 100.0f, 800.0f),
    PF(0x0204u, ff_load, 0.0f, 1.0f),
    PF(0x0205u, droop_v, 0.0f, 35.0f),
    PF(0x0206u, droop_tau, 0.0002f, 0.02f),
    PF(0x0207u, ff_tau, 0.0f, 0.02f),
    PF(0x0208u, i_max, 20.0f, 135.0f),
    PF(0x0209u, ff_a, 0.002f, 0.2f),
    PF(0x020Au, vref_ramp, 200.0f, 5000.0f),
    PF(0x020Bu, ai_k, 0.0f, 30.0f),
    PF(0x020Cu, ai_i_max, 0.0f, 40.0f),
    /* ---- bao ve luoi ---- */
    PF(0x0300u, grid_v_pct, 5.0f, 30.0f),
    PU(0x0301u, grid_v_ms, 100.0f, 60000.0f),
    PF(0x0302u, grid_v_pct_fast, 15.0f, 50.0f),
    PU(0x0303u, grid_v_fast_ms, 20.0f, 5000.0f),
    PF(0x0304u, grid_f_hz, 0.2f, 5.0f),
    PU(0x0305u, grid_f_ms, 60.0f, 60000.0f),
    PF(0x0306u, unbal_pct, 2.0f, 20.0f),
    PU(0x0307u, unbal_ms, 100.0f, 60000.0f),
    PF(0x0308u, rocof_hz_s, 0.5f, 20.0f),
    PU(0x0309u, rocof_ms, 40.0f, 2000.0f),
    PF(0x030Au, island_jump_deg, 6.0f, 45.0f),
    PU(0x030Bu, grid_ok_ms, 500.0f, 600000.0f),
    /* ---- bao ve / phu tro ---- */
    PF(0x0400u, t_warn, 50.0f, 85.0f),
    PF(0x0401u, t_trip, 60.0f, 95.0f),
    PF(0x0402u, fan_t_min, 20.0f, 60.0f),
    PF(0x0403u, fan_t_max, 40.0f, 85.0f),
    PF(0x0404u, fan_rpm_min, 0.0f, 5000.0f),
    PU(0x0405u, can_timeout_ms, 200.0f, 5000.0f),
    PU(0x0406u, dc_precharge_en, 0.0f, 1.0f),
    PU(0x0407u, restart_lock_ms, 5000.0f, 600000.0f),
    PU(0x0408u, discharge_try_max, 1.0f, 10.0f),            /* khong cho 0 (= khong gioi han) qua CAN */
    PU(0x0409u, discharge_cool_ms, 60000.0f, 3600000.0f),
    /* ---- hieu chuan: he so nhan tung kenh ADC nhanh (1.0 = danh nghia) ---- */
    PCAL(AFE_ADC_IA), PCAL(AFE_ADC_IB), PCAL(AFE_ADC_IC), PCAL(AFE_ADC_VGA), PCAL(AFE_ADC_VGB), PCAL(AFE_ADC_VGC),
    PCAL(AFE_ADC_VDCP), PCAL(AFE_ADC_VDCN), PCAL(AFE_ADC_IDC), PCAL(AFE_ADC_VOUT),
};
#define NTAB ((uint32_t)(sizeof(tab) / sizeof(tab[0])))

uint32_t afe_par_count(void) { return NTAB; }
const afe_par_desc_t *afe_par_desc(uint32_t idx) { return idx < NTAB ? &tab[idx] : 0; }

const afe_par_desc_t *afe_par_find(uint32_t id)
{
    uint32_t i;
    for (i = 0; i < NTAB; i++) if (tab[i].id == id) return &tab[i];
    return 0;
}

static uint32_t rd_raw(const afe_app_t *a, const afe_par_desc_t *d)
{
    uint32_t raw;
    memcpy(&raw, (const uint8_t *)a + d->off, 4u);      /* float va uint32 deu 4 byte */
    return raw;
}

int afe_par_get(const afe_app_t *a, uint32_t id, uint32_t *raw)
{
    const afe_par_desc_t *d = afe_par_find(id);
    if (!d) return AFE_PAR_E_ID;
    *raw = rd_raw(a, d);
    return AFE_PAR_OK;
}

int afe_par_set(afe_app_t *a, uint32_t id, uint32_t raw)
{
    const afe_par_desc_t *d = afe_par_find(id);
    float v;
    if (!d) return AFE_PAR_E_ID;
    if (d->type == AFE_PAR_F32) {
        memcpy(&v, &raw, 4u);
        if (!(v >= d->min && v <= d->max)) return AFE_PAR_E_RANGE;       /* NaN cung roi vao day */
    } else {
        if (raw > 0x00FFFFFFu) return AFE_PAR_E_RANGE;
        v = (float)raw;
        if (v < d->min || v > d->max) return AFE_PAR_E_RANGE;
    }
    if (rd_raw(a, d) != raw) {
        memcpy((uint8_t *)a + d->off, &raw, 4u);
        a->nvm.dirty = 1u;
        if (d->flags & AFE_PAR_FL_REINIT) a->nvm.reinit_req = 1u;
    }
    return AFE_PAR_OK;
}

/* CRC-32 (da thuc 0xEDB88320, giong zlib) - tinh tung bit, chi chay luc luu / nap */
uint32_t afe_crc32(const uint8_t *d, uint32_t n)
{
    uint32_t c = 0xFFFFFFFFu, i, k;
    for (i = 0; i < n; i++) {
        c ^= d[i];
        for (k = 0; k < 8u; k++) c = (c & 1u) ? ((c >> 1) ^ 0xEDB88320u) : (c >> 1);
    }
    return c ^ 0xFFFFFFFFu;
}

static void put32(uint8_t *d, uint32_t v) { d[0] = (uint8_t)v; d[1] = (uint8_t)(v >> 8); d[2] = (uint8_t)(v >> 16); d[3] = (uint8_t)(v >> 24); }
static uint32_t get32(const uint8_t *d) { return (uint32_t)d[0] | ((uint32_t)d[1] << 8) | ((uint32_t)d[2] << 16) | ((uint32_t)d[3] << 24); }
static uint32_t get16(const uint8_t *d) { return (uint32_t)d[0] | ((uint32_t)d[1] << 8); }

/* dau: [0..3] dau hieu, [4..5] phien ban dinh dang, [6..7] so muc, [8..11] so thu tu, [12..15] CRC32 cua (byte 0..11 + cac muc) */
uint32_t afe_nvm_pack(const afe_app_t *a, uint8_t *buf, uint32_t max, uint32_t seq)
{
    const uint32_t len = AFE_NVM_HDR + 8u * NTAB;
    uint32_t i, crc;
    uint8_t *e = buf + AFE_NVM_HDR;
    if (len > max || len > AFE_NVM_MAX_BYTES) return 0u;
    put32(&buf[0], AFE_NVM_MAGIC);
    buf[4] = (uint8_t)AFE_NVM_FMT; buf[5] = 0u;
    buf[6] = (uint8_t)(NTAB & 0xFFu); buf[7] = (uint8_t)(NTAB >> 8);
    put32(&buf[8], seq);
    for (i = 0; i < NTAB; i++, e += 8) {
        e[0] = (uint8_t)(tab[i].id & 0xFFu); e[1] = (uint8_t)(tab[i].id >> 8);
        e[2] = tab[i].type; e[3] = 0u;
        put32(&e[4], rd_raw(a, &tab[i]));
    }
    crc = afe_crc32(buf, 12u);
    crc = afe_crc32(buf + AFE_NVM_HDR, 8u * NTAB) ^ (crc * 0x9E3779B1u);     /* ghep 2 doan (dau + cac muc) */
    put32(&buf[12], crc);
    return len;
}

int afe_nvm_check(const uint8_t *buf, uint32_t len, uint32_t *seq)
{
    uint32_t n, crc;
    if (!buf || len < AFE_NVM_HDR) return 0;
    if (get32(&buf[0]) != AFE_NVM_MAGIC || get16(&buf[4]) != AFE_NVM_FMT) return 0;
    n = get16(&buf[6]);
    if (n == 0u || AFE_NVM_HDR + 8u * n > len || AFE_NVM_HDR + 8u * n > AFE_NVM_MAX_BYTES) return 0;
    crc = afe_crc32(buf, 12u);
    crc = afe_crc32(buf + AFE_NVM_HDR, 8u * n) ^ (crc * 0x9E3779B1u);
    if (crc != get32(&buf[12])) return 0;
    if (seq) *seq = get32(&buf[8]);
    return 1;
}

int afe_nvm_pick(const uint8_t *a, uint32_t la, const uint8_t *b, uint32_t lb)
{
    uint32_t sa = 0u, sb = 0u;
    int va = afe_nvm_check(a, la, &sa), vb = afe_nvm_check(b, lb, &sb);
    if (va && vb) return ((int32_t)(sb - sa) > 0) ? 1 : 0;      /* so sanh vong: chiu duoc tran so thu tu */
    if (va) return 0;
    if (vb) return 1;
    return -1;
}

uint32_t afe_nvm_load(afe_app_t *a, const uint8_t *buf, uint32_t len)
{
    afe_nvm_t *s = &a->nvm;
    uint32_t n, i, seq = 0u;
    const uint8_t *e;
    s->n_applied = 0u; s->n_rejected = 0u;
    if (!afe_nvm_check(buf, len, &seq)) {
        s->valid = 0u; s->seq = 0u; s->dirty = 0u;
        return 0u;                                  /* canh bao AFE_W_NVM_DEFAULT do afe_nvm_slow dat */
    }
    n = get16(&buf[6]);
    e = buf + AFE_NVM_HDR;
    for (i = 0; i < n; i++, e += 8) {
        const afe_par_desc_t *d = afe_par_find(get16(&e[0]));
        if (d && d->type == e[2] && afe_par_set(a, d->id, get32(&e[4])) == AFE_PAR_OK) s->n_applied++;
        else s->n_rejected++;
    }
    s->valid = 1u; s->seq = seq; s->dirty = 0u; s->reinit_req = 0u;
    /* cac gia tri dan xuat tu tham so (chua co ngat nao chay) */
    afe_pll_init(&a->pll, &a->par);
    afe_ctrl_init(&a->ctrl, &a->par);
    afe_can_init(a);
    return s->n_applied;
}

uint32_t afe_nvm_save_begin(afe_app_t *a, uint8_t *buf, uint32_t max)
{
    if (!a->nvm.save_req) return 0u;
    return afe_nvm_pack(a, buf, max, a->nvm.seq + 1u);
}

static void rsp_fill(uint8_t *r, uint32_t op, uint32_t st, uint32_t id, uint32_t val)
{
    r[0] = (uint8_t)op; r[1] = (uint8_t)st; r[2] = (uint8_t)(id & 0xFFu); r[3] = (uint8_t)(id >> 8);
    put32(&r[4], val);
}

void afe_nvm_save_end(afe_app_t *a, int ok)
{
    afe_nvm_t *s = &a->nvm;
    if (!s->save_req) return;
    s->save_req = 0u;
    if (ok) { s->seq++; s->valid = 1u; s->dirty = 0u; s->save_fail = 0u; }
    else s->save_fail = 1u;
    rsp_fill(a->can.par_rsp, AFE_PAR_OP_SAVE, ok ? AFE_PAR_OK : AFE_PAR_E_FAIL, 0u, s->seq);
    a->can.par_rsp_pending = 1u;
}

void afe_nvm_slow(afe_app_t *a)
{
    afe_nvm_t *s = &a->nvm;
    if (s->unlock_ms) s->unlock_ms--;
    if (s->valid) a->prot.warn &= ~AFE_W_NVM_DEFAULT; else a->prot.warn |= AFE_W_NVM_DEFAULT;
    if (s->save_fail) a->prot.warn |= AFE_W_NVM_FAIL; else a->prot.warn &= ~AFE_W_NVM_FAIL;
}

/* Yeu cau: [0] lenh, [1] du tru, [2..3] ma tham so (hoac chi so voi READ_IDX), [4..7] gia tri (float IEEE-754 / uint32, byte thap truoc).
 * Tra loi: [0] lenh, [1] ket qua, [2..3] ma, [4..7] gia tri hien hanh.
 * Ghi / mac dinh / luu chi duoc khi: da mo khoa, khoa xung, trang thai STANDBY hoac FAULT, khong co lenh chay. */
int afe_par_request(afe_app_t *a, const uint8_t *req, uint8_t *rsp)
{
    afe_nvm_t *s = &a->nvm;
    const uint32_t op = req[0], id = get16(&req[2]), val = get32(&req[4]);
    const int idle = !a->pwm_on && !a->can.run_cmd && (a->seq.state == AFE_ST_STANDBY || a->seq.state == AFE_ST_FAULT);
    uint32_t cur = 0u;
    int st;

    switch (op) {
    case AFE_PAR_OP_READ:
        st = afe_par_get(a, id, &cur);
        rsp_fill(rsp, op, (uint32_t)st, id, cur);
        return 1;
    case AFE_PAR_OP_READ_IDX: {
        const afe_par_desc_t *d = afe_par_desc(id);
        if (!d) { rsp_fill(rsp, op, AFE_PAR_E_ID, id, 0u); return 1; }
        (void)afe_par_get(a, d->id, &cur);
        rsp_fill(rsp, op, AFE_PAR_OK, d->id, cur);
        rsp[1] = (uint8_t)(AFE_PAR_OK | (d->type << 4));            /* nua cao cua byte ket qua = kieu (0 float, 1 uint32) */
        return 1;
    }
    case AFE_PAR_OP_INFO:
        rsp_fill(rsp, op, AFE_PAR_OK, NTAB, (s->valid ? 1u : 0u) | (s->dirty ? 2u : 0u) | (s->unlock_ms ? 4u : 0u)
                 | (s->save_fail ? 8u : 0u) | ((s->n_rejected & 0xFFu) << 8) | ((s->seq & 0xFFFFu) << 16));
        return 1;
    case AFE_PAR_OP_UNLOCK:
        if (val == AFE_NVM_UNLOCK_KEY) { s->unlock_ms = AFE_NVM_UNLOCK_MS; rsp_fill(rsp, op, AFE_PAR_OK, 0u, 0u); }
        else { s->unlock_ms = 0u; rsp_fill(rsp, op, AFE_PAR_E_LOCKED, 0u, 0u); }
        return 1;
    case AFE_PAR_OP_WRITE:
        if (!s->unlock_ms) st = AFE_PAR_E_LOCKED;
        else if (!idle) st = AFE_PAR_E_BUSY;
        else st = afe_par_set(a, id, val);
        (void)afe_par_get(a, id, &cur);
        rsp_fill(rsp, op, (uint32_t)st, id, cur);
        return 1;
    case AFE_PAR_OP_DEFAULTS:
        if (!s->unlock_ms) st = AFE_PAR_E_LOCKED;
        else if (!idle) st = AFE_PAR_E_BUSY;
        else {
            uint32_t i;
            afe_params_default(&a->par);
            for (i = 0; i < AFE_ADC_FAST_N; i++) a->scale.cal[i] = 1.0f;
            s->dirty = 1u; s->reinit_req = 1u;
            st = AFE_PAR_OK;
        }
        rsp_fill(rsp, op, (uint32_t)st, 0u, 0u);
        return 1;
    case AFE_PAR_OP_SAVE:
        if (!s->unlock_ms) st = AFE_PAR_E_LOCKED;
        else if (!idle || s->save_req) st = AFE_PAR_E_BUSY;
        else { s->save_req = 1u; return 0; }                        /* tra loi khi lop phan cung ghi xong */
        rsp_fill(rsp, op, (uint32_t)st, 0u, s->seq);
        return 1;
    default:
        rsp_fill(rsp, op, AFE_PAR_E_OP, id, 0u);
        return 1;
    }
}
