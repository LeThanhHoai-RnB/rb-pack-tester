/* afe_params.h - bang tham so (he so dieu khien, nguong bao ve, thoi gian trinh tu).
 * Cot "Nguon" trong afe_params.c ghi ro: so lay tu tai lieu thiet ke nao, so nao la DE XUAT moi kem ly do. */
#ifndef AFE_PARAMS_H
#define AFE_PARAMS_H

#include "afe_types.h"

typedef struct {
    /* ---- dinh muc ---- */
    float vll_nom;          /* V hieu dung day-day (400) */
    float vll_nom_lo;       /* V: dinh muc thap cua luoi 380/400 V, dung cho nguong thap ap */
    float f_nom;            /* Hz */
    float p_rated;          /* W */
    float vdc_ref_nom;      /* V */
    float vdc_set_min, vdc_set_max;   /* dai cho phep cua lenh dat ap bus qua CAN */

    /* ---- ung dung ---- */
    uint32_t app_mode;      /* afe_app_mode_t */
    float q_max;            /* var: gioi han lenh cong suat phan khang */
    float pq_ramp;          /* W/s va var/s: doc cua lenh P, Q */
    uint32_t q_prio;        /* 1 = uu tien Q khi cham gioi han dong (mac dinh 0 = uu tien P) */
    float pq_vbus_lo, pq_vbus_hi;   /* V: cua so ap bus trong che do P/Q; ngoai cua so lenh P bi bop / dao chieu de keo bus ve */
    float pq_vbus_band;     /* V: be rong vung bop */
    uint32_t pq_timeout_ms; /* mat PQCmd qua thoi gian nay -> P, Q ve 0 */

    /* ---- dieu khien (lay tu sim_afe.py) ---- */
    float l_c;              /* H: L1 + L2 dung cho khu ghep */
    float c_bus;            /* F: dien dung toan bus (2 nua noi tiep) */
    float kp_i, ki_i;       /* PI dong */
    float kr6;              /* bo cong huong bac 6 trong khung dq */
    float wv;               /* rad/s: bang thong vong ap bus */
    float k_np;             /* can bang diem giua */
    float np_i_sat;         /* A: id bao hoa cho he so can bang */
    float ff_load;          /* he so bu tai tu Hall DC (1 = bu du) */
    float droop_v;          /* V: do sut gia tri dat ap bus o cong suat dinh muc p_rated (chia tai khi nhieu mo-dun chung bus DC); 0 = tat */
    float droop_tau;        /* s: loc cong suat dung cho droop */
    float ff_tau;           /* s: loc thong thap cho thanh phan bu tai; 0 = khong loc (mot mo-dun). Bat buoc > 0 khi chung bus DC */
    float i_max;            /* A dinh: gioi han dong dat */
    float p_lim_margin;     /* he so du khi doi gioi han cong suat (phia DC) -> gioi han dong AC */
    float dtc;              /* he so bu dead-time (1 = bu du) */
    float tdead;            /* s */
    float dt_i_sat;         /* A: dong bao hoa ham dau cua bu dead-time */
    float ff_a;             /* he so loc tin hieu bu ap luoi (moi mau) */
    float vn_tau;           /* s: loc ap dung de doi cong suat -> dong */
    float vref_ramp;        /* V/s: doc nang bus */
    float pll_kp, pll_ki;
    float ang_adv;          /* so chu ky dieu khien bu tre goc, tinh tu thoi diem lay mau */
    float p_ff_slew;        /* W/s: gioi han doc cua thanh phan bu tai; 0 = khong gioi han (mac dinh, xem TOM-TAT) */
    float p_load_slew_warn; /* W/s: nguong canh bao tai doi nhanh (yeu cau 10b) */
    float p_slew_nom;       /* W/s: doc cong suat tai cho phep khi bu tai hop le (bao ra CAN) */
    float p_slew_ff_lost;   /* W/s: doc cho phep khi mat bu tai (yeu cau 10c) */
    uint32_t obs_en;        /* 1 = bat nguon doi chieu thu hai cho Hall DC (uoc luong tu P luoi va tu bus) */
    float obs_tau;          /* s: hang so loc cua uoc luong */
    uint32_t obs_chk_n;     /* so mau 32 kHz lien tiep Hall lech qua ff_chk_w thi coi la hong */
    float ff_chk_w;         /* W: lech |P Hall DC - P luoi| coi la bu tai khong hop le; 0 = tat giam sat */
    uint32_t ff_chk_ms;

    /* ---- bao ve nhanh (trong ngat) ---- */
    float oc_sw;            /* A dinh */
    uint32_t oc_sw_n;       /* so mau lien tiep */
    float vhalf_ov;         /* V moi nua bus */
    float vbus_ov;          /* V toan bus */
    uint32_t ov_n;
    float vg_ov_fast;       /* he so tren bien do pha dinh muc */
    uint32_t vg_ov_fast_n;
    float island_jump_deg;  /* nhay goc pha */
    uint32_t island_jump_n;

    /* ---- bao ve cham (tac vu 1 ms) ---- */
    float grid_v_pct;       /* % : muc dat 10 / 20 / 30 */
    float grid_v_tol_pct;   /* % : du sai so do cong vao nguong */
    uint32_t grid_v_ms;
    float grid_v_pct_fast;  /* % */
    uint32_t grid_v_fast_ms;
    float grid_f_hz;        /* Hz : muc dat 1..5 */
    uint32_t grid_f_ms;
    float unbal_pct;
    uint32_t unbal_ms;
    float phase_loss_pct;   /* % ap pha dinh muc */
    uint32_t phase_loss_ms;
    uint32_t pll_unlock_ms;
    float rocof_hz_s;
    uint32_t rocof_ms;
    float ai_k;             /* A/Hz: hoi tiep duong dong phan khang theo lech tan (chong tach dao chu dong); 0 = tat */
    float ai_i_max;         /* A */
    float vbus_uv_run;      /* V */
    uint32_t vbus_uv_ms;
    float np_imbal;         /* V */
    uint32_t np_imbal_ms;
    float i_rms_cont;       /* A hieu dung lien tuc */
    float overload_pct;     /* % */
    uint32_t overload_ms;
    float idc_oc;           /* A */
    uint32_t idc_oc_ms;
    float t_warn, t_trip;   /* do C */
    uint32_t t_trip_ms;
    float fan_t_min, fan_t_max;   /* do C: quat chay min / max */
    float fan_duty_min;
    float fan_rpm_min;
    uint32_t fan_fail_ms;
    uint32_t aux_fb_ms;     /* thoi gian cho tiep diem phu */
    uint32_t can_timeout_ms;
    uint32_t slow_stall_n;  /* so ngat lien tiep ma tac vu cham khong chay -> loi */

    /* ---- trinh tu ---- */
    uint32_t init_timeout_ms;
    uint32_t grid_ok_ms;
    uint32_t k6_settle_ms;
    float ss_ac_ratio;      /* bus phai dat ti le nay cua dinh ap day */
    uint32_t ss_ac_min_ms, ss_ac_timeout_ms, ss_ac_dead_ms;
    float ss_ac_dead_v;
    uint32_t k1_k2_overlap_ms;
    float ramp_tol_v;
    uint32_t ramp_ok_ms, ramp_timeout_ms;
    uint32_t dc_precharge_en;
    float ss_dc_tol_v;
    uint32_t ss_dc_min_ms, ss_dc_timeout_ms;
    uint32_t k3_k5_overlap_ms;
    float stop_p_w;
    uint32_t stop_wait_ms;
    float discharge_v;
    uint32_t discharge_timeout_ms;
    float discharge_rel_v;      /* dang xa: chi nha K6 khi ap bus duoi muc nay */
    uint32_t k1_reclose_ms;     /* ms toi thieu giua luc ha va luc nang lai lenh K1 */
    uint32_t k1_aux_en;         /* 1 = K1 co tiep diem phu ve chan K1_AUX; 0 = khong co (ro-le han bo), dung uoc luong theo thoi gian */
    uint32_t k1_time_ms;        /* thoi gian coi nhu K1 da dong / da nha sau lenh (khi khong co tiep diem phu) */
    float k1_open_i;            /* chi mo K1 khi dinh dong pha duoi muc nay ... */
    uint32_t k1_open_ok_ms;     /* ... lien tuc chung nay ms sau khi khoa xung */
    uint32_t k1_open_wait_ms;   /* cho toi da; het thoi gian thi van mo va bao AFE_F_K1_FB */
    uint32_t discharge_chk_ms;  /* cua so kiem "bus co dang tut khong" khi dang xa */
    uint32_t discharge_try_max; /* so lan lien tiep duoc thu xa ma bus khong tut; du so nay thi xoa loi KHONG cho thu nua (0 = khong gioi han) */
    uint32_t discharge_cool_ms; /* sau lan thu hong cuoi cung bang nay ms thi bo dem ve 0 (cho dien tro xa nguoi) */
    float discharge_chk_ratio;  /* het cua so ma ap con > ty le nay x ap dau cua so -> bus dang bi nuoi, ngat dien tro xa */
    uint32_t restart_lock_ms;
    uint32_t flt_rst_ms;
} afe_params_t;

void afe_params_default(afe_params_t *p);

/* gia tri dan xuat */
static inline float afe_vm_nom(const afe_params_t *p) { return p->vll_nom * 0.8164965809f; }  /* bien do pha = Vll * sqrt(2/3) */

#endif
