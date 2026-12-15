/* dcd_params.c - gia tri mac dinh Mac dinh = nhanh STK (phuong an B). */
#include "dcd_params.h"

void dcd_params_default(dcd_params_t *p)
{
    /* ---- cau hinh mach + dinh muc ---- */
    p->n_ph = 2u;                            /* [GD] so cuon cam: STK luon 2; PAR 1..4 */
    p->topo = DCD_TOPO_STK;                  /* [CHOT] phuong an B xep chong: anh Hoai chot 13/12/2026 */
    p->ipack_fitted = 1u;                    /* [DX] 1 = co cam bien dong pack rieng (de xuat lap: do chinh xac + nguon doi chieu) */
    p->vbin_fitted = 1u;                     /* [GD] giao-cho-firmware.md ban 1: co kenh do ap bus truoc KB; 0 = dung ap bus mo-dun AC->DC bao qua CAN */
    p->i_rated = 150.0f;                     /* [CHOT] A: O-02 = +-150 A, anh Hoai quyet 13/12/2026 */
    p->i_ph_max = 162.0f;                    /* [DX] A: tran lenh dong moi cuon cam (dinh muc + can bang + hieu chinh) */
    p->p_rated = 50000.0f;                   /* [CHOT] W: O-01 */
    p->v_pack_abs_max = 800.0f;              /* [CHOT] V: O-03 */
    p->v_pack_abs_min = 50.0f;               /* [CHOT] V: O-03 */
    p->vbus_nom = 880.0f;                    /* [CHOT] V: C-02 */
    /* ---- dieu khien ---- */
    p->l_ph = 230.0e-6f;                     /* [GD] H: giao-cho-firmware.md ban 1: 230 uH o dong 0, >= 160 uH o 200 A (bu thuan + vung thoi gian chet dung so nay) */
    p->kp_i = 0.8f;                          /* [DX] V/A: bang thong vong dong ~550 Hz voi 230 uH. 1.7 (1.2 kHz) thi cong huong tu ra - cap dai (>= 20 uH, 20 mohm) tu kich */
    p->ki_i = 1000.0f;                       /* [DX] V/(A.s): diem khong ~200 Hz */
    p->vff_tau = 100.0e-6f;                  /* [DX] s: loc ap tu ra lam bu thuan */
    p->d_min = 0.055f;                       /* [GD] giao-cho-firmware.md ban 1: do rong xung 0.054..0.952 */
    p->d_max = 0.95f;                        /* [GD]  */
    p->dt_duty = 0.024f;                     /* [GD] thoi gian chet 1.5 us x 16 kHz: duty hieu dung giam chung nay theo chieu dong (bu vao duty + dung cho uoc luong PBus) */
    p->kp_v = 1.0f;                          /* [DX] A/V: khau gioi han ap (CV) */
    p->ki_v = 1000.0f;                       /* [DX] A/(V.s) */
    p->slew_k = 0.75f;                       /* [DX] he so du tru: dP/dt tai bus = (Vpack + I.dV/dI).dI/dt + nang luong cuon cam, lon hon Vpack.dI/dt toi ~25 % */
    p->p_slew_nom = 10.0e6f;                 /* [CHOT] W/s moi kenh: C-07, D-07 */
    p->p_slew_ff_lost = 1.0e6f;              /* [CHOT] W/s: C-08, D-08 */
    p->acdc_n_nom = 4u;                      /* [CHOT] Q2-5 (anh Hoai 13/12/2026): doc moi kenh = SlewLimit nho nhat x (so mo-dun Ready) / 4; 0 = tat */
    p->v_slew_floor = 50.0f;                 /* [DX] V: ap nho nhat de doi doc cong suat -> doc dong */
    p->i_slew_max = 150.0e3f;                /* [DX] A/s: tran tuyet doi cua doc dong (150 A trong 1 ms) */
    p->k_os = 0.40f;                         /* [DX] A/V: vong chia ap hai nua tu ra (STK) */
    p->os_i_max = 10.0f;                      /* [DX] A: lech lenh dong toi da giua hai bo (STK) */
    p->k_np = 1.5f;                          /* [DX] V/V: lech ap ra dat theo lech hai nua bus (STK). PHAI > Vpack / Vbus (~0.91): hai bo xep chong tu no KHONG on dinh khi sac */
    p->np_dv_max = 40.0f;                    /* [DX] V */
    p->np_i_sat = 1.0f;                     /* [DX] A: duoi muc nay tac dung can bang giam tuyen tinh (dong = 0 thi khong can bang duoc) */
    p->bus_lo_start = 830.0f;                /* [DX] V: bus tut -> bop dong SAC tuyen tinh ve 0 tai bus_lo_end */
    p->bus_lo_end = 800.0f;                  /* [DX]  */
    p->bus_hi_start = 925.0f;                /* [DX] V: bus vot -> bop dong XA */
    p->bus_hi_end = 945.0f;                  /* [DX] duoi 950 V (D-01) */
    p->ki_trim = 200.0f;                     /* [DX] 1/s: hieu chinh cham lenh dong theo cam bien dong pack (sai so lay mau do thoi gian chet) */
    p->i_trim_max = 3.0f;                    /* [DX] A */
    p->vmatch_kp = 0.3f;                     /* [DX] A/V: khop ap tu ra voi ap pack truoc khi dong KP */
    p->kp_i_open = 1.7f;                     /* [DX] V/A: do loi vong dong khi KP mo (khop ap / xa tu): khong co cap nen dung bang thong ~1.2 kHz */
    p->ki_i_open = 2100.0f;                  /* [DX] V/(A.s) */
    p->vmatch_i = 5.0f;                      /* [DX] A */
    /* ---- bao ve nhanh (ngat 32 kHz) ---- */
    p->oc_sw = 185.0f;                       /* [DX] A: MAU dong cuon cam (lay o giua xung = gia tri trung binh). Mach cung +-200 A tuc thoi; gon dinh ~15-21 A o 150 A */
    p->oc_sw_n = 2u;                         /* [DX] mau */
    p->out_oc = 175.0f;                      /* [DX] A: cam bien dong pack (117 % dinh muc) */
    p->out_oc_n = 4u;                        /* [DX]  */
    p->vbus_ov = 955.0f;                     /* [DX] V: D-01 cam cat <= 950; mach cung ~960 (D-02) */
    p->vhalf_ov = 484.0f;                    /* [CHOT] V moi nua: mach cung 488 V moi nua (bo dieu khien dung lai; he thong chot 13/12/2026, 04-soat-cheo.md muc 2.9 X-1) */
    p->ov_n = 3u;                            /* [DX]  */
    p->vout_ov_abs = 830.0f;                 /* [DX] V: tran tuyet doi ap ra */
    p->pack_ov_margin = 10.0f;               /* [DX] V tren VMax cua tram: cat nhanh */
    p->pack_ov_n = 3u;                       /* [DX] mau (~94 us) */
    p->short_dv = 100.0f;                    /* [DX] V: ap ra tut duoi gia tri loc cham qua muc nay -> ngan mach */
    p->short_n = 3u;                         /* [DX]  */
    p->short_tau = 0.010f;                   /* [DX] s */
    p->bus_margin = 20.0f;                   /* [DX] V: D-03 */
    p->bus_margin_n = 4u;                    /* [DX]  */
    p->sens_i_thr = 15.0f;                   /* [DX] A: 10 % dinh muc */
    p->sens_i_n = 96u;                       /* [DX] 3 ms */
    p->sens_i_tau = 0.001f;                  /* [DX] s */
    /* ---- bao ve cham (1 ms) ---- */
    p->pack_ov_slow = 3.0f;                  /* [DX] V tren VMax */
    p->pack_ov_ms = 500u;                    /* [DX]  */
    p->pack_uv_margin = 10.0f;               /* [DX] V duoi VMin */
    p->pack_uv_ms = 200u;                    /* [DX]  */
    p->vbus_uv_run = 780.0f;                 /* [DX] V: D-01 cam cat >= 790 */
    p->vbus_uv_ms = 20u;                     /* [DX]  */
    p->np_imbal = 30.0f;                     /* [GD] V: lech hai nua bus (giao-cho-firmware.md ban 1, yeu cau 6) */
    p->os_imbal = 40.0f;                     /* [DX] V: lech hai nua tu ra so voi dich (STK) */
    p->np_imbal_ms = 20u;                    /* [DX] van chap day nua bus len rat nhanh: 20 ms (mach cung 480 V la lop truoc) */
    p->rev_v = 10.0f;                        /* [DX] V: ap pack am qua muc nay = nguoc cuc */
    p->sens_v_thr = 20.0f;                   /* [DX] V: |Vout - Vpack| khi da dong */
    p->sens_v_ms = 50u;                      /* [DX]  */
    p->sens_vm_thr = 60.0f;                  /* [DX] V: |duty x Vbus - Vout| */
    p->sens_vm_ms = 100u;                    /* [DX]  */
    p->sens_vm_i_min = 10.0f;                /* [DX] A */
    p->sens_bus_thr = 30.0f;                 /* [DX] V: lech voi ap bus AC->DC bao (chi canh bao) */
    p->sens_bus_trip = 60.0f;                /* [DX] V: lech qua muc nay (cung thoi gian) -> loi SENSOR_V */
    p->sens_bus_ms = 1000u;                  /* [DX]  */
    p->ph_imbal_a = 15.0f;                   /* [DX] A (PAR) */
    p->ph_imbal_ms = 200u;                   /* [DX]  */
    p->overload_pct = 110.0f;                /* [DX]  */
    p->overload_ms = 10000u;                 /* [DX]  */
    p->t_warn = 75.0f;                       /* [GD]  */
    p->t_trip = 85.0f;                       /* [GD]  */
    p->t_trip_ms = 2000u;                    /* [GD]  */
    p->fan_t_min = 35.0f;                    /* [GD]  */
    p->fan_t_max = 65.0f;                    /* [GD]  */
    p->fan_duty_min = 0.25f;                 /* [GD]  */
    p->fan_rpm_min = 800.0f;                 /* [GD]  */
    p->fan_fail_ms = 5000u;                  /* [GD] quat dung chung nay -> canh bao FAN_FAIL + giam dong (Q2-4) */
    p->aux_fb_ms = 100u;                     /* [DX] contactor 250 A (phan cung doi 13/12): dong / nha <= vai chuc ms - chua co datasheet, kiem lai */
    p->can_timeout_ms = 200u;                /* [DX] 01-giao-dien.md 2.4 (lenh 20 ms) */
    p->soft_ramp_ms = 500u;                  /* [DX] loi khong khan cap / mat lenh khi dang chay: ha dong theo doc toi da chung nay roi moi khoa xung */
    p->lim_timeout_ms = 1000u;               /* [DX] mat Lim: canh bao; dang noi pack thi giu nguong cuoi */
    p->acdc_timeout_ms = 200u;               /* [DX] Status cua AC->DC */
    p->acdc_diag_ms = 300u;                  /* [CHOT] D-08 */
    p->acdc_need = 1u;                       /* [CHOT] D-04: phai co mo-dun AC->DC Ready */
    p->acdc_mask = 0xFFFEu;                  /* [GD] bit n = mo-dun AC->DC dia chi n thuoc cung bus */
    p->slow_stall_n = 320u;                  /* [DX]  */
    /* ---- trinh tu ---- */
    p->init_timeout_ms = 3000u;              /* [DX]  */
    p->check_ms = 200u;                      /* [DX] ap pack on dinh 200 ms (01-giao-dien.md 3.2) */
    p->bus_wait_ms = 5000u;                  /* [DX]  */
    p->bus_start_min = 790.0f;               /* [DX] V: bus toi thieu de dong KB / noi pack */
    p->busp_dv = 20.0f;                      /* [DX] V: chenh truoc khi dong KB (01-giao-dien.md 1.3) */
    p->busp_ok_ms = 20u;                     /* [DX]  */
    p->busp_min_ms = 100u;                   /* [DX]  */
    p->busp_timeout_ms = 3000u;              /* [GD] phu thuoc dien tro nap mem */
    p->busp_dead_ms = 300u;                  /* [GD]  */
    p->busp_dead_ratio = 0.2f;               /* [GD]  */
    p->kbp_overlap_ms = 50u;                 /* [DX]  */
    p->win_tol_v = 5.0f;                     /* [DX]  */
    p->weld_dv = 20.0f;                      /* [DX] V */
    p->weld_wait_ms = 3000u;                 /* [GD] phu thuoc dien tro xa tu ra */
    p->weld_chk_ms = 100u;                   /* [DX]  */
    p->prechg_tol_v = 4.0f;                  /* [DX] V: D-06 doi <= 5 V luc dong KP+; de 1 V cho sai so do va troi trong luc tiep diem dong */
    p->prechg_min_ms = 50u;                  /* [DX]  */
    p->prechg_ok_ms = 20u;                   /* [DX]  */
    p->prechg_timeout_ms = 3000u;            /* [DX]  */
    p->self_v0 = 5.0f;                       /* [DX] V: kieu pack tu tien nap - ap hai phia phai duoi muc nay moi dong KP */
    p->self_timeout_ms = 5000u;              /* [DX] 01-giao-dien.md 3.2 */
    p->stop_i = 3.0f;                        /* [DX] A */
    p->stop_wait_ms = 3000u;                 /* [DX] dung thuong: cho doc ha xong (doc thap nhat 0.25 MW/s o 800 V mat ~0.3 s); het gio -> loi OVERLOAD */
    p->kopen_i = 3.0f;                       /* [DX] A */
    p->kopen_ok_ms = 3u;                     /* [DX]  */
    p->kopen_wait_ms = 20u;                  /* [DX] loi thuong: cho dong ve 0 toi da 20 ms roi mo; EPO: mo NGAY */
    p->disch_v = 60.0f;                      /* [CHOT] V: D-13 */
    p->disch_act_ms = 1000u;                 /* [DX] xa chu dong tu ra ve bus toi da */
    p->disch_timeout_ms = 5500u;             /* [DX] D-13 doi 5 s; dien tro xa 5.6 kohm: 3.8 - 4.1 s (phan cung tinh tay) */
    p->restart_lock_ms = 1000u;              /* [DX]  */
    p->flt_rst_ms = 20u;                     /* [DX]  */
    /* ---- bo sung sau soat cheo luot 2 (13/12/2026) ---- */
    p->vb_tau = 0.001f;                      /* [GD] s: loc ap nua bus truoc khi chia ra do rong xung (giao-cho-firmware.md ban 1, yeu cau 3) */
    p->hr_min_v = 5.0f;                      /* [DX] V: du tru ap (d_max - dt_duty) x Vbus - Vpack duoi muc nay -> dong sac = 0 (Q2-1) */
    p->hr_span_v = 30.0f;                    /* [DX] V: du tru tu hr_min_v toi hr_min_v + hr_span_v -> dong sac tang tuyen tinh toi 100 % */
    p->lim_oc_a = 5.0f;                      /* [DX] A: dong do vuot Lim cua tram qua (lim_oc_a + lim_oc_pct %) -> OUT_OC (F-15) */
    p->lim_oc_pct = 5.0f;                    /* [DX] % */
    p->lim_oc_ms = 20u;                      /* [DX]  */
    p->i_off_a = 10.0f;                      /* [DX] A: da khoa xung i_off_n mau ma dong con tren muc nay -> I_NOT_OFF (F-03) */
    p->i_off_n = 64u;                        /* [DX] mau (2 ms; dong tat qua di-ot trong < 0.4 ms theo phan cung) */
    p->i_off_hold_n = 16u;                   /* [DX] mau (0.5 ms) */
    p->ilock_en = 0u;                        /* [CHOT] bo C khong co chan rieng: khoa lien dong dau noi mac noi tiep nguon cuon hut contactor (1-phan-cung/04 muc 11, X-6). Firmware thay qua tiep diem phu (kp_drop_ms). 1 = co chan rieng */
    p->par_peer = 0u;                        /* [DX] dia chi kenh ghep song song cung pack (0 = khong ghep): so dong voi kenh do (F-25) */
    p->share_a = 15.0f;                      /* [DX] A: lech dong voi kenh ban qua muc nay share_ms -> canh bao SHARE_MISMATCH */
    p->share_ms = 1000u;                     /* [DX]  */
    p->fan_derate = 0.5f;                    /* [GD] he so dong khi mat quat (Q2-4): so that cho phan cung + co khi */
    p->os_imbal_ms = 200u;                   /* [DX] lech hai nua tu ra */
    p->weld_probe_ms = 100u;                 /* [GD] xa tu vao: sau chung nay ap phai giam >= weld_probe_frac, khong thi ngat xa + loi WELD (F-12) */
    p->cmp_en = 1u;                          /* [DX] F-27: bo so sanh trong chip tren hai kenh ap nua tu ra, khoa xung khong qua phan mem */
    p->cmp_margin = 25.0f;                   /* [DX] V moi nua, tren (VMax + pack_ov_margin) / 2: cho cho lech hai nua do vong can bang (toi +-20 V) */
    p->cmp_max = 436.0f;                     /* [GD] V moi nua: tran (mach cung phan cung neu 440 V moi nua) */
    p->np_ready_v = 15.0f;                   /* [CHOT] V: D-17 - hai nua bus lech qua muc nay thi khong cho noi pack (khong bao san sang) */
    p->kp_drop_ms = 2u;                      /* [DX] contactor pack da dong ma tiep diem phu nha ngoai lenh (rut dau noi / mat nguon cuon hut): khoa xung sau chung nay */
    p->open_dv = 25.0f;                      /* [DX] V: F-27 pack tu ngat luc sac - ap ra vuot gia tri loc cham qua muc nay ... */
    p->open_i = 10.0f;                       /* [DX] A: ... trong khi cuon cam con mang dong nay ma dong pack do duoc < 30 % */
    p->open_n = 2u;                          /* [DX] mau */
    p->vlim_tau = 0.0003f;                   /* [DX] s: loc ap pack truoc khau gioi han ap. Khong loc: gon cong huong cap - tu ra (~7 kHz voi 5 uH + 200 uF moi nua, pack 20 mohm) bi khau CV khuech dai */
    p->np_imbal_idle = 60.0f;                /* [DX] V: nguong lech hai nua bus khi KHONG co dong (khong co luc can bang). Tu vao lech dung sai 5 % da lech 44 V sau nap mem - xem rui ro P4 */
    p->weld_probe_frac = 0.03f;              /* [GD] dien tro xa 5.6 kohm x 250 uF (phan cung, X-5): hang so thoi gian ~1.4 s, 100 ms giam ~7 % */
}

void dcd_params_topo_par(dcd_params_t *p, uint32_t n_ph)
{
    if (n_ph < 1u) n_ph = 1u;
    if (n_ph > DCD_NPH_MAX) n_ph = DCD_NPH_MAX;
    p->topo = DCD_TOPO_PAR; p->n_ph = n_ph;
    /* !!! NHANH PAR KHONG DUOC CHON (anh Hoai chot phuong an B 13/12/2026): giu ma de tham khao, KHONG chinh / KHONG kiem o 150 A */
    p->i_ph_max = 1.1f * p->i_rated / (float)n_ph;
    p->l_ph = 550.0e-6f;            /* [GD] 01-phuong-an-cau-hinh.md muc 4 */
    p->kp_i = 2.0f; p->ki_i = 2500.0f; p->kp_i_open = 4.1f; p->ki_i_open = 5200.0f;   /* [DX] cung bang thong ~1.2 kHz */
    p->oc_sw = 1.5f * p->i_rated / (float)n_ph + 10.0f;   /* [DX] */
    p->ph_imbal_a = 5.0f;           /* [DX] moi nhanh co PI rieng nen binh thuong lech ~0 */
    p->ipack_fitted = 1u;           /* PAR bat buoc co cam bien dong tong lam nguon doi chieu */
}
