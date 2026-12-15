/* dcd_params.h - bang tham so. Them / bot tham so thi chay lai test/gen_params.py (bang ten cho ban may tinh).
   [CHOT] = anh Hoai da chot / duyet; [GD] = gia dinh tam vi mach chua chot; [DX] = de xuat cua phien firmware, cho duyet. */
#ifndef DCD_PARAMS_H
#define DCD_PARAMS_H

#include "dcd_types.h"

typedef struct {
    /* ---- cau hinh mach + dinh muc ---- */
    uint32_t n_ph;
    uint32_t topo;
    uint32_t ipack_fitted;
    uint32_t vbin_fitted;
    float i_rated;
    float i_ph_max;
    float p_rated;
    float v_pack_abs_max;
    float v_pack_abs_min;
    float vbus_nom;
    /* ---- dieu khien ---- */
    float l_ph;
    float kp_i;
    float ki_i;
    float vff_tau;
    float d_min;
    float d_max;
    float dt_duty;
    float kp_v;
    float ki_v;
    float p_slew_nom;
    float p_slew_ff_lost;
    float slew_k;
    uint32_t acdc_n_nom;
    float v_slew_floor;
    float i_slew_max;
    float k_os;
    float os_i_max;
    float k_np;
    float np_dv_max;
    float np_i_sat;
    float bus_lo_start;
    float bus_lo_end;
    float bus_hi_start;
    float bus_hi_end;
    float ki_trim;
    float i_trim_max;
    float vmatch_kp;
    float vmatch_i;
    float kp_i_open;
    float ki_i_open;
    /* ---- bao ve nhanh (ngat 32 kHz) ---- */
    float oc_sw;
    uint32_t oc_sw_n;
    float out_oc;
    uint32_t out_oc_n;
    float vbus_ov;
    float vhalf_ov;
    uint32_t ov_n;
    float vout_ov_abs;
    float pack_ov_margin;
    uint32_t pack_ov_n;
    float short_dv;
    uint32_t short_n;
    float short_tau;
    float bus_margin;
    uint32_t bus_margin_n;
    float sens_i_thr;
    uint32_t sens_i_n;
    float sens_i_tau;
    /* ---- bao ve cham (1 ms) ---- */
    float pack_ov_slow;
    uint32_t pack_ov_ms;
    float pack_uv_margin;
    uint32_t pack_uv_ms;
    float vbus_uv_run;
    uint32_t vbus_uv_ms;
    float np_imbal;
    float os_imbal;
    uint32_t np_imbal_ms;
    float rev_v;
    float sens_v_thr;
    uint32_t sens_v_ms;
    float sens_vm_thr;
    uint32_t sens_vm_ms;
    float sens_vm_i_min;
    float sens_bus_thr;
    float sens_bus_trip;
    uint32_t sens_bus_ms;
    float ph_imbal_a;
    uint32_t ph_imbal_ms;
    float overload_pct;
    uint32_t overload_ms;
    float t_warn;
    float t_trip;
    uint32_t t_trip_ms;
    float fan_t_min;
    float fan_t_max;
    float fan_duty_min;
    float fan_rpm_min;
    uint32_t fan_fail_ms;
    uint32_t aux_fb_ms;
    uint32_t can_timeout_ms;
    uint32_t soft_ramp_ms;
    uint32_t lim_timeout_ms;
    uint32_t acdc_timeout_ms;
    uint32_t acdc_diag_ms;
    uint32_t acdc_need;
    uint32_t acdc_mask;
    uint32_t slow_stall_n;
    /* ---- trinh tu ---- */
    uint32_t init_timeout_ms;
    uint32_t check_ms;
    uint32_t bus_wait_ms;
    float bus_start_min;
    float busp_dv;
    uint32_t busp_ok_ms;
    uint32_t busp_min_ms;
    uint32_t busp_timeout_ms;
    uint32_t busp_dead_ms;
    float busp_dead_ratio;
    uint32_t kbp_overlap_ms;
    float win_tol_v;
    float weld_dv;
    uint32_t weld_wait_ms;
    uint32_t weld_chk_ms;
    float prechg_tol_v;
    uint32_t prechg_min_ms;
    uint32_t prechg_ok_ms;
    uint32_t prechg_timeout_ms;
    float self_v0;
    uint32_t self_timeout_ms;
    float stop_i;
    uint32_t stop_wait_ms;
    float kopen_i;
    uint32_t kopen_ok_ms;
    uint32_t kopen_wait_ms;
    float disch_v;
    uint32_t disch_act_ms;
    uint32_t disch_timeout_ms;
    uint32_t restart_lock_ms;
    uint32_t flt_rst_ms;
    /* ---- bo sung sau soat cheo luot 2 (13/12/2026) ---- */
    float vb_tau;
    float hr_min_v;
    float hr_span_v;
    float lim_oc_a;
    float lim_oc_pct;
    uint32_t lim_oc_ms;
    float i_off_a;
    uint32_t i_off_n;
    uint32_t i_off_hold_n;
    uint32_t ilock_en;
    uint32_t par_peer;
    float share_a;
    uint32_t share_ms;
    float fan_derate;
    uint32_t os_imbal_ms;
    uint32_t weld_probe_ms;
    float weld_probe_frac;
    float vlim_tau;
    float np_ready_v;
    uint32_t cmp_en;
    float cmp_margin;
    float cmp_max;
    uint32_t kp_drop_ms;
    float open_dv;
    float open_i;
    uint32_t open_n;
    float np_imbal_idle;
} dcd_params_t;

void dcd_params_default(dcd_params_t *p);
/* ghi de cac tham so phu thuoc mach cho nhanh PAR (phuong an A: n nhanh 2 muc xen ke) */
void dcd_params_topo_par(dcd_params_t *p, uint32_t n_ph);

#endif
