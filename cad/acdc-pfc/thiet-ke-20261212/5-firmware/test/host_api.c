/* host_api.c - lop boc de chay DUNG ma core tren may tinh (thu vien dong, goi tu Python qua ctypes).
 * Chi dung cho kiem chung; khong nam trong ban cho chip. */
#include <string.h>
#include <math.h>
#include "../src/core/afe_app.h"
#include "../src/core/afe_pwm.h"
#include "../src/board/board_scaling.h"

#if defined(_WIN32)
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif

static afe_app_t g;

typedef struct { const char *name; void *p; int is_u32; } ent_t;
#define EF(x) { #x, (void *)&g.x, 0 }
#define EU(x) { #x, (void *)&g.x, 1 }

static const ent_t tab[] = {
    /* tham so */
    EF(par.vll_nom), EF(par.vll_nom_lo), EF(par.grid_v_tol_pct), EF(par.f_nom), EF(par.p_rated), EF(par.vdc_ref_nom), EF(par.vdc_set_min), EF(par.vdc_set_max),
    EF(par.l_c), EF(par.c_bus), EF(par.kp_i), EF(par.ki_i), EF(par.kr6), EF(par.wv), EF(par.k_np), EF(par.np_i_sat),
    EF(par.ff_load), EF(par.droop_v), EF(par.droop_tau), EF(par.ff_tau), EF(par.i_max), EF(par.p_lim_margin), EF(par.dtc), EF(par.tdead), EF(par.dt_i_sat), EF(par.ff_a), EF(par.vn_tau),
    EF(par.vref_ramp), EF(par.pll_kp), EF(par.pll_ki), EF(par.ang_adv), EF(par.p_ff_slew), EF(par.p_load_slew_warn), EU(par.k1_reclose_ms), EU(seq.k1_off_ms), EF(par.p_slew_nom), EF(par.p_slew_ff_lost), EF(par.ff_chk_w), EU(par.ff_chk_ms), EF(prot.pdc_f), EF(prot.pac_f), EU(prot.ff_lost),
    EF(par.oc_sw), EU(par.oc_sw_n), EF(par.vhalf_ov), EF(par.vbus_ov), EU(par.ov_n), EF(par.vg_ov_fast), EU(par.vg_ov_fast_n),
    EF(par.island_jump_deg), EU(par.island_jump_n),
    EF(par.grid_v_pct), EU(par.grid_v_ms), EF(par.grid_v_pct_fast), EU(par.grid_v_fast_ms), EF(par.grid_f_hz), EU(par.grid_f_ms),
    EF(par.unbal_pct), EU(par.unbal_ms), EF(par.phase_loss_pct), EU(par.phase_loss_ms), EU(par.pll_unlock_ms),
    EF(par.rocof_hz_s), EU(par.rocof_ms), EF(par.ai_k), EF(par.ai_i_max), EF(par.vbus_uv_run), EU(par.vbus_uv_ms),
    EF(par.np_imbal), EU(par.np_imbal_ms), EF(par.i_rms_cont), EF(par.overload_pct), EU(par.overload_ms),
    EF(par.idc_oc), EU(par.idc_oc_ms), EF(par.t_warn), EF(par.t_trip), EU(par.t_trip_ms), EF(par.fan_t_min), EF(par.fan_t_max),
    EF(par.fan_duty_min), EF(par.fan_rpm_min), EU(par.fan_fail_ms), EU(par.aux_fb_ms), EU(par.can_timeout_ms), EU(par.slow_stall_n),
    EU(par.init_timeout_ms), EU(par.grid_ok_ms), EU(par.k6_settle_ms), EF(par.ss_ac_ratio), EU(par.ss_ac_min_ms),
    EU(par.ss_ac_timeout_ms), EU(par.ss_ac_dead_ms), EF(par.ss_ac_dead_v), EU(par.k1_k2_overlap_ms), EF(par.ramp_tol_v),
    EU(par.ramp_ok_ms), EU(par.ramp_timeout_ms), EU(par.dc_precharge_en), EF(par.ss_dc_tol_v), EU(par.ss_dc_min_ms),
    EU(par.ss_dc_timeout_ms), EU(par.k3_k5_overlap_ms), EF(par.stop_p_w), EU(par.stop_wait_ms), EF(par.discharge_v),
    EU(par.discharge_timeout_ms), EU(par.restart_lock_ms), EU(par.flt_rst_ms),
    EU(par.app_mode), EF(par.q_max), EF(par.pq_ramp), EU(par.q_prio), EF(par.pq_vbus_lo), EF(par.pq_vbus_hi), EF(par.pq_vbus_band), EU(par.pq_timeout_ms),
    EF(scale.cal[0]), EF(scale.cal[1]), EF(scale.cal[2]), EF(scale.cal[3]), EF(scale.cal[4]), EF(scale.cal[5]), EF(scale.cal[6]), EF(scale.cal[7]), EF(scale.cal[8]), EF(scale.cal[9]),
    EU(nvm.valid), EU(nvm.seq), EU(nvm.n_applied), EU(nvm.n_rejected), EU(nvm.dirty), EU(nvm.save_req), EU(nvm.save_fail), EU(nvm.unlock_ms), EU(nvm.reinit_req),
    EF(ctrl.p_cmd), EF(ctrl.q_cmd), EU(ctrl.pq_on), EF(ctrl.p_r), EF(ctrl.q_r), EU(ctrl.pq_lim), EF(can.p_set), EF(can.q_set), EU(can.pq_age_ms),
    /* quan sat */
    EF(m.ia), EF(m.ib), EF(m.ic), EF(m.vga), EF(m.vgb), EF(m.vgc), EF(m.v1), EF(m.v2), EF(m.idc), EF(m.vout),
    EF(pll.th), EF(pll.w), EF(pll.vd), EF(pll.vq), EF(pll.vdf), EF(pll.vdn), EF(pll.f_hz), EF(pll.vq_lp), EF(pll.jump_rad),
    EF(pll.seq_lp), EF(pll.neg2_lp), EF(pll.vrms[0]), EF(pll.vrms[1]), EF(pll.vrms[2]), EF(pll.irms[0]), EF(pll.irms[1]), EF(pll.irms[2]),
    EF(ctrl.vref), EF(ctrl.vref_target), EF(ctrl.id), EF(ctrl.iq), EF(ctrl.idref), EF(ctrl.iqref), EF(ctrl.xv), EF(ctrl.p_ac), EF(ctrl.q_ac),
    EF(ctrl.pl_lp), EF(ctrl.pl_obs), EF(ctrl.pl_hall), EF(ctrl.obs_hall), EU(ctrl.hall_bad), EU(par.obs_en), EF(par.obs_tau), EU(par.obs_chk_n), EF(ctrl.pl_droop), EF(ctrl.vref_eff), EF(ctrl.id_lim_rect), EF(ctrl.id_lim_regen), EU(ctrl.sat_i), EU(ctrl.sat_v),
    EU(prot.grid_viol), EU(prot.grid_ok), EU(prot.pll_lock), EF(prot.vrms_avg), EF(prot.vrms_max), EF(prot.vrms_min), EF(prot.irms_max),
    EF(prot.unbal_pct), EF(prot.rocof), EF(prot.temp[0]), EF(prot.temp[1]), EF(prot.temp[2]), EF(prot.temp_max), EF(prot.derate),
    EU(prot.warn), EU(prot.hw_guess), EU(prot.hw_cause), EF(prot.i_pk_hold),
    EU(seq.state), EU(seq.t_state), EU(seq.phase), EU(seq.dout), EU(seq.ready), EU(seq.state_at_fault), EU(seq.t_restart), EU(seq.join_live), EU(seq.dis_hold), EU(seq.dis_on), EU(seq.k1_est), EF(seq.i_win),
    EU(par.k1_aux_en), EU(par.k1_time_ms), EF(par.k1_open_i), EU(par.k1_open_ok_ms), EU(par.k1_open_wait_ms), EF(par.discharge_rel_v), EU(par.discharge_chk_ms), EU(par.discharge_try_max), EU(par.discharge_cool_ms), EU(seq.dis_fail_n), EF(par.discharge_chk_ratio),
    EU(can.run_cmd), EU(can.mode), EF(can.vset), EF(can.p_lim_rect), EF(can.p_lim_regen), EU(can.rx_age_ms),
    EU(fault_fast), EU(fault_slow), EU(pwm_req), EU(pwm_on), EU(ai_enable), EU(grid_prot_on), EU(hw_trip_en),
    EU(t_ms), EU(addr), EU(first_fault), EU(fault_count), EU(log_idx), EF(fan_duty),
    EF(scale.offset[0]), EF(scale.offset[1]), EF(scale.offset[2]), EF(scale.offset[8]), EU(scale.cal_done), EU(scale.cal_fail),
};
#define NTAB (sizeof(tab) / sizeof(tab[0]))

static const ent_t *find(const char *name)
{
    unsigned i;
    for (i = 0; i < NTAB; i++) if (strcmp(tab[i].name, name) == 0) return &tab[i];
    return 0;
}

EXPORT void h_init(void) { afe_app_init(&g); }

/* ---- luu tham so: mo phong lop phan cung (2 o flash nam o phia Python) ---- */
EXPORT uint32_t h_nvm_load(const uint8_t *buf, uint32_t len) { return afe_nvm_load(&g, len ? buf : 0, len); }
EXPORT int h_nvm_pick(const uint8_t *a, uint32_t la, const uint8_t *b, uint32_t lb) { return afe_nvm_pick(a, la, b, lb); }
EXPORT uint32_t h_nvm_save_begin(uint8_t *buf, uint32_t max) { return afe_nvm_save_begin(&g, buf, max); }
EXPORT void h_nvm_save_end(int ok) { afe_nvm_save_end(&g, ok); }
EXPORT uint32_t h_par_count(void) { return afe_par_count(); }
EXPORT int h_par_desc(uint32_t idx, uint32_t *id, uint32_t *type, float *lo, float *hi)
{
    const afe_par_desc_t *d = afe_par_desc(idx);
    if (!d) return -1;
    *id = d->id; *type = d->type; *lo = d->min; *hi = d->max;
    return 0;
}

EXPORT int h_get(const char *name, double *v)
{
    const ent_t *e = find(name);
    if (!e) return -1;
    *v = e->is_u32 ? (double)*(uint32_t *)e->p : (double)*(float *)e->p;
    return 0;
}

EXPORT int h_set(const char *name, double v)
{
    const ent_t *e = find(name);
    if (!e) return -1;
    if (e->is_u32) *(uint32_t *)e->p = (uint32_t)v; else *(float *)e->p = (float)v;
    return 0;
}

EXPORT void h_fast(const uint16_t *adc10, uint32_t hw_trip, float *duty3, uint32_t *pwm_en)
{
    afe_fast_in_t in; afe_fast_out_t out;
    int i;
    for (i = 0; i < 10; i++) in.adc[i] = adc10[i];
    in.adc[10] = in.adc[11] = 0u; in.hw_trip = hw_trip;
    afe_app_fast(&g, &in, &out);
    duty3[0] = out.duty[0]; duty3[1] = out.duty[1]; duty3[2] = out.duty[2];
    *pwm_en = out.pwm_enable;
}

EXPORT void h_slow(const uint16_t *ntc3, uint32_t din, uint32_t addr, float fan_rpm, uint32_t *dout, float *fan_duty, uint32_t *wdg)
{
    afe_slow_in_t in; afe_slow_out_t out;
    in.adc_ntc[0] = ntc3[0]; in.adc_ntc[1] = ntc3[1]; in.adc_ntc[2] = ntc3[2]; in.adc_ntc[3] = 0u;
    in.din = din; in.addr = addr; in.fan_rpm = fan_rpm;
    afe_app_slow(&g, &in, &out);
    *dout = out.dout; *fan_duty = out.fan_duty; *wdg = out.wdg_kick;
}

EXPORT void h_can_rx(uint32_t id, const uint8_t *data, uint32_t dlc)
{
    afe_can_frame_t f; int i;
    f.id = id; f.dlc = dlc;
    for (i = 0; i < 8; i++) f.data[i] = data[i];
    afe_can_rx(&g, &f);
}

/* tra so ban tin; ids[k], data[8*k .. 8*k+7] */
EXPORT uint32_t h_can_tx(uint32_t *ids, uint8_t *data, uint32_t max)
{
    afe_can_frame_t f[8]; uint32_t n, k; int i;
    if (max > 8u) max = 8u;
    n = afe_can_tx(&g, f, max);
    for (k = 0; k < n; k++) { ids[k] = f[k].id; for (i = 0; i < 8; i++) data[8u * k + (uint32_t)i] = f[k].data[i]; }
    return n;
}

EXPORT void h_log(uint32_t idx, uint32_t *t_ms, uint32_t *code, uint32_t *state, float *vdc, float *ipk)
{
    const afe_log_entry_t *e = &g.log[idx % AFE_LOG_N];
    *t_ms = e->t_ms; *code = e->code; *state = e->state; *vdc = e->vdc; *ipk = e->ipk;
}

EXPORT void h_pwm_phase(float m, uint32_t per, uint32_t cmp_min, uint32_t never, uint16_t *out4)
{
    afe_pwm_cmp_t a, b;
    afe_pwm_phase(m, per, cmp_min, never, &a, &b);
    out4[0] = a.cmp1; out4[1] = a.cmp2; out4[2] = b.cmp1; out4[3] = b.cmp2;
}

EXPORT float h_ntc(uint16_t adc) { return afe_ntc_degc(adc); }

/* ---------- bo tao tin hieu tong hop cho test may trang thai / bao ve (khong co mach luc) ----------
 * Tao n mau 32 kHz: luoi sin (bien do tung pha, tan so, thu tu pha), dong sin dong pha voi ap, ap bus, dong DC.
 * Dung ngay sau mau ma firmware bat xung neu stop_on_pwm != 0. Tra so mau da chay. */
typedef struct {
    float vph_rms[3];       /* ap pha hieu dung tung pha */
    float f_hz;
    float seq;              /* +1 thuan, -1 nghich */
    float i_pk;             /* bien do dong pha (dong pha voi ap; + = ra luoi) */
    float v1, v2, idc, vout;
    float i_dc_ofs;         /* cong them vao ca 3 dong pha (thu offset) */
    float phase_jump;       /* rad: cong 1 lan vao goc luoi roi tu xoa */
    uint32_t hw_trip;
} h_synth_t;

static double s_ang;

static uint16_t to_adc(float x, float gain, float ofs)
{
    float c = x / gain + ofs + 0.5f;
    if (c < 0.0f) c = 0.0f;
    if (c > 4095.0f) c = 4095.0f;
    return (uint16_t)c;
}

EXPORT uint32_t h_fast_synth(h_synth_t *s, uint32_t n, uint32_t stop_on_pwm, float *duty3, uint32_t *pwm_en, double *angle)
{
    uint32_t k;
    afe_fast_in_t in; afe_fast_out_t out;
    const float r2 = 1.414213562f;
    out.duty[0] = out.duty[1] = out.duty[2] = 0.0f; out.pwm_enable = 0u;
    s_ang += (double)s->phase_jump; s->phase_jump = 0.0f;
    for (k = 0; k < n; k++) {
        double a = s_ang, sh = 2.0943951023931953 * (double)s->seq;
        float ca = (float)cos(a), cb = (float)cos(a - sh), cc = (float)cos(a + sh);
        in.adc[AFE_ADC_VGA] = to_adc(r2 * s->vph_rms[0] * ca, BRD_K_VG, BRD_OFS_BIPOLAR);
        in.adc[AFE_ADC_VGB] = to_adc(r2 * s->vph_rms[1] * cb, BRD_K_VG, BRD_OFS_BIPOLAR);
        in.adc[AFE_ADC_VGC] = to_adc(r2 * s->vph_rms[2] * cc, BRD_K_VG, BRD_OFS_BIPOLAR);
        in.adc[AFE_ADC_IA] = to_adc(s->i_pk * ca + s->i_dc_ofs, BRD_K_I, BRD_OFS_BIPOLAR);
        in.adc[AFE_ADC_IB] = to_adc(s->i_pk * cb + s->i_dc_ofs, BRD_K_I, BRD_OFS_BIPOLAR);
        in.adc[AFE_ADC_IC] = to_adc(s->i_pk * cc + s->i_dc_ofs, BRD_K_I, BRD_OFS_BIPOLAR);
        in.adc[AFE_ADC_VDCP] = to_adc(s->v1, BRD_K_VHALF, BRD_OFS_UNIPOLAR);
        in.adc[AFE_ADC_VDCN] = to_adc(s->v2, BRD_K_VHALF, BRD_OFS_UNIPOLAR);
        in.adc[AFE_ADC_IDC] = to_adc(s->idc, BRD_K_I, BRD_OFS_BIPOLAR);
        in.adc[AFE_ADC_VOUT] = to_adc(s->vout, BRD_K_VOUT, BRD_OFS_UNIPOLAR);
        in.adc[10] = in.adc[11] = 0u; in.hw_trip = s->hw_trip;
        afe_app_fast(&g, &in, &out);
        s_ang += 6.283185307179586 * (double)s->f_hz / 32000.0;
        if (s_ang > 6.283185307179586) s_ang -= 6.283185307179586;
        if (stop_on_pwm && out.pwm_enable) { k++; break; }
    }
    duty3[0] = out.duty[0]; duty3[1] = out.duty[1]; duty3[2] = out.duty[2];
    *pwm_en = out.pwm_enable; *angle = s_ang;
    return k;
}

EXPORT void h_synth_angle(double a) { s_ang = a; }
