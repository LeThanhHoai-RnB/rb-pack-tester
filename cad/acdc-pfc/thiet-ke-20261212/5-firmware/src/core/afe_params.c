/* afe_params.c - gia tri mac dinh cua bang tham so.
 * Ky hieu nguon:
 *   [02]   = 02-thong-so-va-tinh-toan.md        [00]  = 00-yeu-cau.md
 *   [03]   = 2-mo-phong/03-ket-qua-mo-phong.md  [SIM] = 2-mo-phong/sim_afe.py (P0)
 *   [DX]   = DE XUAT cua phien firmware, tai lieu thiet ke chua co so nay; ly do ghi ben canh; ky su phai chot. */
#include "afe_params.h"

void afe_params_default(afe_params_t *p)
{
    /* dinh muc */
    p->vll_nom = 400.0f;            /* [02] muc 1 */
    p->vll_nom_lo = 380.0f;         /* [00] #3-#4: luoi 380/400 V, dai lam viec 342..440 V = 380 - 10 % .. 400 + 10 % */
    p->f_nom = 50.0f;               /* [02] */
    p->p_rated = 50000.0f;          /* [00] #1 */
    p->vdc_ref_nom = 880.0f;        /* anh Hoai chot "Bus 880 V" 13/12/2026 (contactor DC 1000 V, pack < 800 V); truoc do 1100 V */
    p->vdc_set_min = 840.0f;        /* [DX] can duoi cua dai qua do cho phep 840..920 V */
    p->vdc_set_max = 895.0f;        /* [DX] 895 + vot ~20 V luc dao chieu < 920 V */

    /* ung dung */
    p->app_mode = AFE_APP_BUS;      /* mac dinh: bo sac / tram test pack */
    p->q_max = 30000.0f;            /* [DX] 0.6 x dinh muc (he so cong suat 0.8 khi P = 40 kW); dong dinh van bi kep boi i_max */
    p->pq_ramp = 500000.0f;         /* [DX] 0 -> dinh muc trong 0.1 s */
    p->q_prio = 0u;
    p->pq_vbus_lo = 832.0f;         /* [DX] duoi can duoi 840 V cua dai qua do */
    p->pq_vbus_hi = 928.0f;         /* [DX] tren can tren 920 V, duoi nguong cat phan mem 950 V */
    p->pq_vbus_band = 16.0f;
    p->pq_timeout_ms = 500u;

    /* dieu khien - toan bo tu [SIM] */
    p->l_c = 350e-6f;               /* L1 300 uH + L2 50 uH */
    p->c_bus = 1500e-6f;            /* 3000 uF noi tiep 3000 uF */
    p->kp_i = 1.54f;
    p->ki_i = 677.0f;
    p->kr6 = 600.0f;
    p->wv = 376.9911184f;           /* 2*pi*60 */
    p->k_np = 2.0f;
    p->np_i_sat = 10.0f;
    p->ff_load = 1.0f;
    /* Chia tai khi 4 mo-dun chung bus DC (anh Hoai chot cau hinh 13/12/2026; thu bang test/run_parallel.py):
     * droop 22 V = 2 % o 50 kW -> bus 1078 V khi chinh luu du tai, 1122 V khi tra luoi du tai.
     * Sai so do ap bus 0.3 % (3.3 V) giua cac mo-dun -> lech chia tai ~7.5 kW. Mot mo-dun chay rieng: dat droop_v = 0, ff_tau = 0. */
    p->droop_v = 17.6f;             /* [DX] 2 % cua 880 V (truoc: 22 V tren 1100 V) -> bus xac lap 862..898 V, trong dai 840..920 V */
    p->droop_tau = 0.001f;          /* [DX] 5 ms: thu 4 mo-dun khong on dinh */
    p->ff_tau = 0.001f;             /* [DX] 0 (khong loc): 4 mo-dun dao dong ~330 Hz; 1 ms: on dinh, bus 1067..1132 V khi dao 400 kW tuc thi */
    p->i_max = 135.0f;
    p->p_lim_margin = 1.15f;        /* [DX] gioi han cong suat tinh o phia DC; dong AC can them ton hao (~2.5 %) va phan du de vong ap keo bus ve.
                                     * Thu vong kin: dat dung 1.00 thi o 50 kW chinh luu bus tut 1066 V va khong hoi lai. */
    p->dtc = 1.0f;
    p->tdead = 1.5e-6f;             /* [02] */
    p->dt_i_sat = 4.0f;
    p->ff_a = 0.01f;                /* [DX] sim_afe.py dung 0.05. Voi 4 mo-dun chung bien ap, phan dien khang ro chung bi nhan 4:
                                       0.05 chi on dinh toi ~640 uH tuong duong, 0.01 toi ~1000 uH (TOM-TAT muc 11.2).
                                       Anh Hoai chot 0.01 ngay 13/12/2026. */
    p->vn_tau = 0.02f;
    p->vref_ramp = 2670.0f;
    p->pll_kp = 178.0f;
    p->pll_ki = 15791.0f;
    p->ang_adv = 1.5f;              /* [DX] dung ly thuyet: lay mau tai t, ap dung tu t+Tc den t+2Tc, tam = t+1.5Tc.
                                       [SIM] cong 1.5 vao goc DA tien 1 buoc (tuong duong 2.5); lech 0.56 do, kiem chung chay ca hai. */
    p->p_ff_slew = 0.0f;            /* [DX] KHONG gioi han doc bu tai: neu tai that su nhay buoc ma bu tai bi ham 10 MW/s thi tu bus
                                       phai ganh 500 J (dao 100 kW) -> bus vot ~1370 V, vuot nguong cat. Yeu cau 10b la rang buoc cua tang DC/DC. */
    p->p_load_slew_warn = 12.0e6f;  /* [00] #10b: 10 MW/s, +20 % du sai so do */
    p->p_slew_nom = 10.0e6f;        /* [00] #10b */
    p->p_slew_ff_lost = 1.0e6f;     /* [00] #10c: anh Hoai duyet 1 MW/s 13/12/2026 (2.5 MW/s van cat qua ap khi co droop) */
    p->obs_en = 1u;                 /* [DX] */
    p->obs_tau = 0.001f;            /* [DX] 1 ms */
    p->obs_chk_n = 96u;             /* [DX] 3 ms */
    p->ff_chk_w = 10000.0f;         /* [DX] 20 % dinh muc; ton hao ~2 % */
    p->ff_chk_ms = 50u;             /* anh Hoai quyet 13/12/2026 (truoc: 300 ms, qua cham: Hall DC doc 0 lam ca 4 mo-dun cat qua ap) */

    /* bao ve nhanh */
    p->oc_sw = 185.0f;              /* [DX] ngay duoi nguong cung +-190 A [02]; tren dinh qua do xau nhat 182 A [03] -> khong cat nham, chi du phong khi bo so sanh hong */
    p->oc_sw_n = 2u;                /* [DX] 2 mau lien tiep (62 us) de bo qua 1 mau nhieu */
    p->vhalf_ov = 475.0f;           /* phien thiet ke 13/12: duoi nguong cung 488.3 V/nua (976.5 V; chuoi 5 x 402k, dien tro nguong 1k15), tren 442 V xac lap + qua do */
    p->vbus_ov = 950.0f;            /* phien thiet ke 13/12: giua can tren qua do 920 V va nguong cung 977 V */
    p->ov_n = 3u;
    p->vg_ov_fast = 1.35f;          /* [DX] bien do tuc thoi > 135 % : tren muc dat lon nhat 30 % cua [00] #4 */
    p->vg_ov_fast_n = 64u;          /* 2 ms */
    p->island_jump_deg = 20.0f;     /* [DX] thu vong kin: dao chieu 100 kW tuc thi qua bien ap uk 6 % + luoi 342 V lam goc nhay toi 14 do (khong giu du 2 ms);
                                     * 12 do (muc thuong dat cua ro-le nhay vec-to) qua sat -> nang len 20 do. Voi doc tai 10 MW/s goc nhay chi 4 do. */
    p->island_jump_n = 64u;         /* 2 ms */

    /* bao ve cham */
    p->grid_v_pct = 10.0f;          /* [00] #4: muc dat 10/20/30 %, mac dinh 10 % = dung dai lam viec */
    p->grid_v_tol_pct = 2.0f;       /* [DX] 2 % sai so do: nguong thuc = 335 V / 449 V, de khong cat nham ngay tai bien 342 / 440 V */
    p->grid_v_ms = 1000u;           /* [DX] cap 1 cham 1 s de vuot qua sut ap ngan (thong le cac quy dinh dau noi, chua tra van ban) */
    p->grid_v_pct_fast = 30.0f;     /* [00] #4: muc lon nhat */
    p->grid_v_fast_ms = 100u;       /* [DX] cap 2 nhanh 5 chu ky */
    p->grid_f_hz = 2.0f;            /* [00] #5: muc dat 1..5 Hz; chon 2 Hz de vung khong phat hien tach dao hep hon 5 Hz */
    p->grid_f_ms = 200u;            /* [DX] 10 chu ky cho phep do tan on dinh */
    p->unbal_pct = 10.0f;           /* [DX] luoi cong nghiep cho phep ~3 % ; mat 1 pha cho ~50 % -> 10 % khong cat nham ma van bat duoc */
    p->unbal_ms = 1000u;
    p->phase_loss_pct = 50.0f;      /* [DX] 1 pha duoi 50 % dinh muc */
    p->phase_loss_ms = 60u;         /* 3 chu ky */
    p->pll_unlock_ms = 100u;        /* [DX] */
    p->rocof_hz_s = 5.0f;           /* [DX] rong de khong cat nham luc buoc tai; phai chinh theo do thuc te */
    p->rocof_ms = 100u;
    p->ai_k = 14.0f;                /* [DX] A/Hz. Tai RLC Qf = 2.5, 50 kW: dQ/df cua tai = 2*P*Qf/f0 = 5000 var/Hz; bo bien doi phai > the:
                                       1.5 * 326.6 V * k > 5000 -> k > 10.2 A/Hz; lay 14. (Muc cu 6 A/Hz chi du cho Qf = 1:
                                       mo hinh khong cat duoc tai Qf = 2.5 - anh Hoai chot 14 A/Hz ngay 13/12/2026.) */
    p->ai_i_max = 30.0f;            /* [DX] 30 A -> 14.7 kvar -> day tan lech 2.9 Hz (tai Qf = 2.5) > muc cat 2 Hz. Neu dat grid_f_hz lon hon phai tang theo. */
    p->vbus_uv_run = 700.0f;        /* [DX] tren ap chinh luu tu nhien 622 V (luoi 440 V), duoi day qua do; truoc 900 V o bus 1100 V */
    p->vbus_uv_ms = 10u;
    p->np_imbal = 40.0f;            /* [DX] lech 40 V -> nua cao = 460 V + gon, con duoi 475 V */
    p->np_imbal_ms = 100u;
    p->i_rms_cont = 85.0f;          /* [02] dong luoi luc luoi thap 342 V */
    p->overload_pct = 110.0f;       /* [DX] 93.5 A; bo dieu khien tu gioi han 135 A dinh = 95.5 A hieu dung */
    p->overload_ms = 10000u;
    p->idc_oc = 77.0f;              /* [DX] 1.3 x 50 kW / 840 V = 77 A; duoi cau chi DC 80 A (du phong mong: 4 %) */
    p->idc_oc_ms = 100u;
    p->t_warn = 80.0f;              /* [DX] bat dau giam cong suat; tan nhiet thiet ke 85 do C o 45 do C moi truong [02] */
    p->t_trip = 90.0f;              /* [DX] 5 K tren diem thiet ke */
    p->t_trip_ms = 2000u;
    p->fan_t_min = 40.0f;           /* [DX] */
    p->fan_t_max = 70.0f;
    p->fan_duty_min = 0.30f;
    p->fan_rpm_min = 500.0f;        /* [DX] phu thuoc quat chon */
    p->fan_fail_ms = 5000u;
    p->aux_fb_ms = 200u;            /* [DX] contactor 115 A dong/nha thuong < 100 ms; x2 */
    p->can_timeout_ms = 500u;       /* [DX] lenh gui chu ky 100 ms; mat 5 ban tin lien tiep */
    p->slow_stall_n = 320u;         /* 10 ms */

    /* trinh tu */
    p->init_timeout_ms = 3000u;
    p->grid_ok_ms = 1000u;          /* [DX] luoi phai dat lien tuc 1 s truoc khi cho khoi dong */
    p->k6_settle_ms = 50u;
    p->ss_ac_ratio = 0.90f;         /* [03]: bus > 90 % dinh luoi truoc khi dong K1 */
    p->ss_ac_min_ms = 500u;         /* [02]: 547 V sau 0.5 s */
    p->ss_ac_timeout_ms = 3000u;    /* [DX] 3 x thoi gian danh nghia 1 s [03] */
    p->ss_ac_dead_ms = 300u;        /* [DX] sau 300 ms bus phai > 50 V, neu khong: K2 khong dong hoac bus chap. K2 = contactor 3RT2018 dong 30..100 ms (13/12/2026; truoc la 200 ms cho ro-le) */
    p->ss_ac_dead_v = 50.0f;
    p->k1_k2_overlap_ms = 200u;     /* [03]/ngspice: K2 mo 0.2 s sau khi K1 dong */
    p->ramp_tol_v = 10.0f;
    p->ramp_ok_ms = 50u;
    p->ramp_timeout_ms = 2000u;     /* doc 2670 V/s: 566 -> 880 V mat 0.12 s */
    p->dc_precharge_en = 1u;
    p->ss_dc_tol_v = 20.0f;         /* [DX] chenh ap khi dong K3 */
    p->ss_dc_min_ms = 250u;         /* K3 dong sau K4 >= 270 ms: cuon ECP150B hut 50 W trong ~0.2 s, khong de 2 xung hut chong nhau (anh Hoai chot 13/12/2026) */
    p->ss_dc_timeout_ms = 5000u;    /* [02]: 95 % sau 1 s voi tu cua chinh no; tu bus chung chua biet -> x5 */
    p->k3_k5_overlap_ms = 100u;
    p->stop_p_w = 1000.0f;
    p->stop_wait_ms = 200u;         /* tang DC/DC ha 50 kW voi 10 MW/s mat 5 ms */
    p->discharge_v = 60.0f;         /* [00] #15 */
    p->discharge_rel_v = 40.0f;     /* phien thiet ke 13/12/2026: K6 (G9KJ-1A) chi duoc nha khi bus < 40 V */
    p->k1_aux_en = 1u;              /* K1 = 3 x Omron G9KA-1A1B-E (anh Hoai duyet 13/12): 3 tiep diem phu thuong dong noi tiep ve K1_AUX */
    p->k1_reclose_ms = 5000u;       /* mach hut-giu cuon K1: tu 10 uF xa qua 100 kOhm -> sau khi ha K1_CMD phai cho >= 5 s moi duoc nang lai (phien thiet ke 13/12) */
    p->k1_time_ms = 50u;          /* G9KA-1A theo datasheet K335-E1-13 (phien thiet ke doc 13/12): dong <= 30 ms, nha <= 20 ms (ma -1A1B-E); 50 ms = co du phong */
    p->k1_open_i = 5.0f;            /* [DX] tren nhieu + lech offset cua cam bien (~1 A), rat nho so voi dong dinh muc 102 A dinh */
    p->k1_open_ok_ms = 5u;          /* [DX] */
    p->k1_open_wait_ms = 200u;      /* [DX] sau khoa xung dong qua cuon cam tat trong < 1 ms neu bus > dinh ap luoi */
    p->discharge_chk_ms = 500u;     /* [DX] R31 = 750 Ohm (13/12/2026, TOM-TAT.md 5ax) x 1500 uF = 1.125 s: sau 0.5 s ap phai con 64 %; 750 Ohm tren bus 880 V = 1.03 kW -> toi da ~0.52 kJ moi lan thu */
    p->discharge_chk_ratio = 0.85f; /* [DX] giua 0.64 (xa binh thuong, 750 Ohm) va 1.0 (bus bi nuoi) */
    p->discharge_try_max = 3u;      /* [DX] anh Hoai 13/12/2026: gioi han so lan thu xa. 3 x 516 J = 1.5 kJ roi khoa */
    p->discharge_cool_ms = 600000u; /* [DX] 10 phut: dien tro xa HS300 nguoi, roi moi cho thu lai */
    p->discharge_timeout_ms = 8000u;/* [00] #15: <= 5 s; thiet ke 3.0 s danh dinh, 4.0 s xau nhat (750 Ohm); cho them roi bao loi */
    p->restart_lock_ms = 10000u;    /* [DX] cho dien tro nap 22 Ohm (112 J/lan) va dien tro xa 750 Ohm (581 J/lan o bus 880 V) nguoi; phai tinh lai theo dien tro chon */
    p->flt_rst_ms = 10u;
}
