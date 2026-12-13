/* afe_seq.c - may trang thai va trinh tu dong/cat (tac vu 1 ms).
 *
 *  INIT -> STANDBY -> PRECHG_AC -> CLOSE_K1 -> BUS_RAMP -> PRECHG_DC -> CLOSE_DC -> RUN
 *                         ^                                                          |
 *                         |            STOPPING -> DISCHARGE -> (STANDBY) <----------+
 *  Bat ky trang thai nao co loi -> FAULT (khoa xung trong ngat, nha moi cuon day) -> lenh xoa -> INIT
 *
 *  Contactor/ro-le (theo schematic):
 *   K1 ro-le AC chinh            K2 ro-le nap mem AC (3 x 22 Ohm)
 *   K3 contactor DC+             K4 contactor DC-
 *   K5 ro-le nap mem DC (220 Ohm song song K3)
 *   K1 = 3 ro-le han bo (khong tiep diem phu, khong cat duoi tai): chi mo sau khoa xung + dong ve 0 (k1_open_ok).
 *   K6 ro-le xa THUONG MO (750 Ohm): cuon CO dien = dang xa; chi dong khi xung da khoa va K1/K3/K4 da mo (idle_k6).
 *      Mat nguon dieu khien hay EPO -> K6 mo, bus chi xa cham qua dien tro can bang.
 *  Moi cuon day lay +24V_SAFE qua vong EPO: EPO ho thi phan cung tu nha het, khong phu thuoc phan mem. */
#include "afe_app.h"

static void go(afe_app_t *a, uint32_t st)
{
    a->seq.state = st; a->seq.t_state = 0u; a->seq.phase = 0u; a->seq.t_phase = 0u; a->seq.t_ok = 0u;
}

static void set_fault(afe_app_t *a, uint32_t code) { a->fault_slow |= AFE_FBIT(code); }

void afe_seq_init(afe_app_t *a)
{
    afe_seq_t *s = &a->seq;
    s->state = AFE_ST_INIT; s->t_state = 0u; s->phase = 0u; s->t_phase = 0u;
    s->dout = 0u; s->ready = 0u; s->t_ok = 0u;
    s->t_restart = a->par.restart_lock_ms;       /* lan dau khong phai cho */
    s->join_live = 0u;
    s->state_at_fault = AFE_ST_INIT;
    s->dis_ms = 0u; s->dis_v0 = 0.0f; s->dis_hold = 0u; s->dis_on = 0u; s->dis_fail_n = 0u; s->dis_cool_ms = 0u;
    s->k1_est = 0u; s->k1_tmr = 0u; s->k1_off_ms = 0u; s->i_win = 0.0f;
    a->pwm_req = 0u; a->ai_enable = 0u; a->grid_prot_on = 0u; a->hw_trip_en = 0u;
}

static float absf_(float x) { return x < 0.0f ? -x : x; }

/* Gia tri dat ap bus truoc khi dong K3. Bus DC chung dang mang tai nam lech khoi gia tri dat mot luong droop
 * (toi +-droop_v); mo-dun vao sau phai dua bus cua minh ve dung ap bus chung, neu khong chenh ap qua K3 khong bao gio
 * nho hon ss_dc_tol_v. Chi bam theo khi bus chung DANG SONG: seq.join_live duoc chot luc ket thuc BUS_RAMP (K4/K5 con mo)
 * neu ap cong DC da nam trong cua so droop quanh gia tri dat; tu ngo ra chua co dien thi giu gia tri dat. */
static float join_vref(const afe_app_t *a)
{
    float win = 1.5f * a->par.droop_v + 5.0f;
    float d = a->m.vout - a->can.vset;
    (void)win; (void)d;
    if (a->seq.join_live) return afe_clampf(a->m.vout, a->can.vset - win, a->can.vset + win);
    return a->can.vset;
}

/* K1 dang dong? Co tiep diem phu thi doc chan; khong co (ro-le han bo G9KA) thi uoc luong theo lenh + thoi gian. */
static uint32_t k1_closed(const afe_app_t *a, const afe_slow_in_t *in)
{
    return a->par.k1_aux_en ? ((in->din & AFE_DI_K1_AUX) ? 1u : 0u) : a->seq.k1_est;
}

/* K1 la ro-le han bo, KHONG cat duoc duoi tai: chi mo sau khi da khoa xung va dinh dong pha < k1_open_i lien tuc k1_open_ok_ms.
 * t = ms ke tu luc muon mo. Tra 0 = cho tiep, 1 = duoc mo, 2 = het thoi gian cho (van mo, nguoi goi bao AFE_F_K1_FB).
 * Gioi han: cam bien do dong phia cau; dong qua tu loc 20 uF (~1.5 A hieu dung) van chay qua K1 luc mo - khong do duoc.
 * EPO ho thi phan cung cat +24V_SAFE: K1 nha ngay, phan mem khong tri hoan duoc. */
static int k1_open_ok(afe_app_t *a, uint32_t t)
{
    const afe_params_t *p = &a->par;
    afe_seq_t *s = &a->seq;
    if (!a->pwm_on && s->i_win < p->k1_open_i) s->t_ok++; else s->t_ok = 0u;
    if (s->t_ok >= p->k1_open_ok_ms) return 1;
    return (t > p->k1_open_wait_ms) ? 2 : 0;
}

/* Lenh ro-le xa K6 khi KHONG chay (INIT, STANDBY, DISCHARGE, FAULT). K6 THUONG MO: tra AFE_DO_K6 = hut = DANG XA; 0 = khong xa.
 * Dien tro xa 750 Ohm chi chiu xung (xa tu cua chinh mo-dun, ~0.6 kJ o bus 880 V). No KHONG duoc nam tren mot bus dang co nguon nuoi.
 *  1) chi xa khi: xung da khoa, K1 da mo (k1_busy = 0 va K1 khong con dong), tiep diem phu K3 va K4 bao mo;
 *  2) dang xa ma ap bus khong tut (het cua so discharge_chk_ms ap con > discharge_chk_ratio x ap dau cua so) -> ngat xa,
 *     bao AFE_F_DISCHARGE, giu toi khi xoa loi. Lop nay khong dua vao tiep diem phu.
 *     !!! Lop 2 buoc K6 nha khi bus con ap (toi 0.9 A DC o 880 V), trai yeu cau "chi nha khi bus < 40 V" cua ro-le:
 *     chap nhan hong ro-le xa de khoi dot dien tro 1.2 kW lien tuc - CHO PHIEN THIET KE XAC NHAN. Tat lop 2: discharge_chk_ms = 0.
 *     Moi lan xoa loi la mot lan thu nua (~0.5 kJ vao dien tro). Sau discharge_try_max lan lien tiep, xoa loi KHONG mo lai
 *     dis_hold va AFE_F_DISCHARGE duoc bao lai ngay; bo dem ve 0 khi mot lan xa xong binh thuong, sau discharge_cool_ms
 *     ke tu lan thu hong cuoi, hoac khi mat nguon dieu khien.
 *  3) binh thuong: bat dau xa khi bus >= discharge_v, chi nha khi bus < discharge_rel_v.
 * Mat nguon dieu khien: K6 mo, bus chi xa cham qua dien tro can bang (~7 phut theo phien thiet ke) - phan mem khong lam gi duoc. */
static uint32_t idle_k6(afe_app_t *a, const afe_slow_in_t *in, float vdc, uint32_t k1_busy)
{
    const afe_params_t *p = &a->par;
    afe_seq_t *s = &a->seq;
    if (a->pwm_on || k1_busy || k1_closed(a, in) || (in->din & (AFE_DI_K3_AUX | AFE_DI_K4_AUX))) { s->dis_ms = 0u; s->dis_on = 0u; return 0u; }
    if (s->dis_hold) { s->dis_on = 0u; return 0u; }
    if (!s->dis_on) {
        if (vdc < p->discharge_v) return 0u;
        s->dis_on = 1u; s->dis_ms = 0u;
    } else if (vdc < p->discharge_rel_v) { s->dis_on = 0u; s->dis_fail_n = 0u; return 0u; }     /* xa xong binh thuong: xoa bo dem */
    if (p->discharge_chk_ms > 0u) {
        if (s->dis_ms == 0u) s->dis_v0 = vdc;
        if (++s->dis_ms >= p->discharge_chk_ms) {
            s->dis_ms = 0u;
            if (vdc > p->discharge_chk_ratio * s->dis_v0) {
                float vrect = 1.414213562f * AFE_SQRT3 * a->prot.vrms_avg;      /* dinh ap day = muc chinh luu tu nhien */
                s->dis_hold = 1u; s->dis_on = 0u; a->fault_slow |= AFE_FBIT(AFE_F_DISCHARGE);
                if (s->dis_fail_n < 0xFFFFu) s->dis_fail_n++;
                s->dis_cool_ms = 0u;
                /* K1 khong co tiep diem phu: bus bi giu quanh muc chinh luu cua luoi (80..110 %) khi K1/K2 deu duoc lenh mo
                 * -> nghi K1 (hoac K2) dinh. Bus bi giu cao hon han (bus DC chung) -> K3/K4, chi bao DISCHARGE. */
                if (a->prot.vrms_avg > 100.0f && vdc > 0.80f * vrect && vdc < 1.10f * vrect) a->fault_slow |= AFE_FBIT(AFE_F_K1_FB);
                return 0u;
            }
        }
    }
    return AFE_DO_K6;
}

void afe_seq_step(afe_app_t *a, const afe_slow_in_t *in)
{
    const afe_params_t *p = &a->par;
    afe_seq_t *s = &a->seq;
    const float vdc = a->m.v1 + a->m.v2;
    if (s->dis_fail_n > 0u && ++s->dis_cool_ms >= p->discharge_cool_ms) { s->dis_fail_n = 0u; s->dis_cool_ms = 0u; }
    const uint32_t run = a->can.run_cmd;
    uint32_t led = 0u;

    /* dinh dong trong 1 ms vua qua (ngat ghi max, o day doc roi xoa; mat 1 mau do tranh chap la chap nhan duoc) */
    s->i_win = a->prot.i_win_max; a->prot.i_win_max = 0.0f;
    /* uoc luong K1 theo lenh cua chu ky truoc */
    {
        uint32_t cmd = (s->dout & AFE_DO_K1) ? 1u : 0u;
        if (cmd != s->k1_est) { if (++s->k1_tmr >= p->k1_time_ms) { s->k1_est = cmd; s->k1_tmr = 0u; } }
        else s->k1_tmr = 0u;
        if (cmd) s->k1_off_ms = 0u; else if (s->k1_off_ms < 0xFFFFFFFFu) s->k1_off_ms++;
    }

    if (s->t_state < 0xFFFFFFFFu) s->t_state++;
    if (s->t_phase < 0xFFFFFFFFu) s->t_phase++;
    if (s->t_restart < 0xFFFFFFFFu) s->t_restart++;

    /* co loi -> FAULT ngay (xung da bi khoa trong ngat) */
    if (afe_app_faults(a) && s->state != AFE_ST_FAULT) {
        s->state_at_fault = s->state;
        if (s->state >= AFE_ST_PRECHG_AC) s->t_restart = 0u;
        go(a, AFE_ST_FAULT);
    }

    switch (s->state) {

    case AFE_ST_INIT:
        /* buoc 0: xung xoa chot cung + driver; buoc 1: chuan offset dong; buoc 2: kiem dieu kien */
        a->pwm_req = 0u; a->ai_enable = 0u; a->grid_prot_on = 0u; a->hw_trip_en = 0u; s->ready = 0u;
        s->dout = idle_k6(a, in, vdc, 0u);
        if (s->phase == 0u) {
            s->dout |= AFE_DO_FLT_RST | AFE_DO_DRV_RST;
            if (s->t_phase >= p->flt_rst_ms) { s->phase = 1u; s->t_phase = 0u; afe_meas_cal_start(&a->scale, 8192u); }
        } else if (s->phase == 1u) {
            if (a->scale.cal_done) {
                if (a->scale.cal_fail) set_fault(a, AFE_F_SELFTEST);
                else { s->phase = 2u; s->t_phase = 0u; }
            }
        } else {
            if (a->addr == 0u) set_fault(a, AFE_F_ADDR);
            else if (!a->hw_trip_now && !k1_closed(a, in) && !(in->din & (AFE_DI_K3_AUX | AFE_DI_K4_AUX)) && s->t_phase >= 20u) {
                a->hw_trip_en = 1u;
                go(a, AFE_ST_STANDBY);
            }
        }
        if (s->state == AFE_ST_INIT && s->t_state > p->init_timeout_ms)
            set_fault(a, a->hw_trip_now ? AFE_F_HW_TRIP : AFE_F_SELFTEST);
        break;

    case AFE_ST_STANDBY:
        a->pwm_req = 0u; a->ai_enable = 0u; a->grid_prot_on = 0u; s->ready = 0u;
        s->dout = idle_k6(a, in, vdc, 0u);              /* xa not neu bus con >= discharge_v; binh thuong K6 mo */
        a->prot.warn &= ~(AFE_W_START_INHIBIT | AFE_W_RESTART_WAIT);
        if (run) {
            /* hai ly do cho doc lap, bao ca hai de tram biet dang cho gi */
            uint32_t wait = (s->t_restart < p->restart_lock_ms || s->k1_off_ms < p->k1_reclose_ms) ? 1u : 0u;
            uint32_t inh = (!a->prot.grid_ok || a->prot.temp_max > p->t_warn || s->dis_on) ? 1u : 0u;   /* dang xa: chua khoi dong */
            if (wait) a->prot.warn |= AFE_W_RESTART_WAIT;
            if (inh) a->prot.warn |= AFE_W_START_INHIBIT;
            if (!wait && !inh) go(a, AFE_ST_PRECHG_AC);
        }
        break;

    case AFE_ST_PRECHG_AC:
        a->grid_prot_on = 1u;
        s->dout = 0u;                                   /* K6 da mo tu STANDBY; cho k6_settle_ms roi moi dong K2 */
        if (s->t_state > p->k6_settle_ms) {
            uint32_t tt = s->t_state - p->k6_settle_ms;
            float target = p->ss_ac_ratio * 1.414213562f * AFE_SQRT3 * a->prot.vrms_avg;    /* 90 % dinh ap day do duoc */
            s->dout |= AFE_DO_K2;
            if (tt > p->ss_ac_dead_ms && vdc < p->ss_ac_dead_v) set_fault(a, AFE_F_SS_AC);
            else if (tt >= p->ss_ac_min_ms && vdc >= target) go(a, AFE_ST_CLOSE_K1);
            else if (tt > p->ss_ac_timeout_ms) set_fault(a, AFE_F_SS_AC);
        }
        if (!run && s->state == AFE_ST_PRECHG_AC) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_CLOSE_K1:
        /* buoc 0: dong K1 (K2 van dong), cho tiep diem phu; buoc 1: giu chong 200 ms roi mo K2 */
        s->dout = AFE_DO_K2 | AFE_DO_K1;
        if (s->phase == 0u) {
            if (k1_closed(a, in)) { s->phase = 1u; s->t_phase = 0u; }
            /* co tiep diem phu ma khong dong: afe_prot_slow bao AFE_F_K1_FB. Khong co tiep diem phu: K1 khong dong thi
             * bus khong nang duoc sau khi K2 mo -> AFE_F_BUS_RAMP / BUS_UV */
        } else if (s->t_phase >= p->k1_k2_overlap_ms) {
            go(a, AFE_ST_BUS_RAMP);
        }
        if (!run && s->state == AFE_ST_CLOSE_K1) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_BUS_RAMP:
        s->dout = AFE_DO_K1;                /* K2 da mo */
        if (s->t_state >= 20u) {                        /* cho K2 nha han roi moi bat xung */
            a->ctrl.vref_target = a->can.vset;
            a->pwm_req = 1u;
            if (a->pwm_on && absf_(vdc - a->can.vset) < p->ramp_tol_v && a->ctrl.vref == a->ctrl.vref_target) s->t_ok++;
            else s->t_ok = 0u;
            if (s->t_ok >= p->ramp_ok_ms) {
                float win = 1.5f * p->droop_v + 5.0f, d = a->m.vout - a->can.vset;
                s->join_live = (p->droop_v > 0.0f && d > -win && d < win) ? 1u : 0u;
                go(a, AFE_ST_PRECHG_DC);
            }
            else if (s->t_state > p->ramp_timeout_ms) set_fault(a, AFE_F_BUS_RAMP);
        }
        if (!run && s->state == AFE_ST_BUS_RAMP) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_PRECHG_DC:
        /* dong K4 (cuc am) + K5 (220 Ohm) de can bang voi bus DC chung / tu ngo vao tang DC/DC */
        a->ctrl.vref_target = join_vref(a);
        if (p->dc_precharge_en) s->dout = AFE_DO_K1 | AFE_DO_K4 | AFE_DO_K5;
        else s->dout = AFE_DO_K1 | AFE_DO_K4;
        if ((in->din & AFE_DI_K4_AUX) && s->t_state >= p->ss_dc_min_ms && absf_(vdc - a->m.vout) < p->ss_dc_tol_v) s->t_ok++;
        else s->t_ok = 0u;
        if (s->t_ok >= 20u) go(a, AFE_ST_CLOSE_DC);
        else if (s->t_state > p->ss_dc_timeout_ms) set_fault(a, AFE_F_SS_DC);
        if (!run && s->state == AFE_ST_PRECHG_DC) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_CLOSE_DC:
        a->ctrl.vref_target = join_vref(a);
        s->dout = AFE_DO_K1 | AFE_DO_K4 | AFE_DO_K3 | (p->dc_precharge_en ? AFE_DO_K5 : 0u);
        if (s->phase == 0u) {
            if (in->din & AFE_DI_K3_AUX) { s->phase = 1u; s->t_phase = 0u; }
        } else if (s->t_phase >= p->k3_k5_overlap_ms) {
            go(a, AFE_ST_RUN);
        }
        if (!run && s->state == AFE_ST_CLOSE_DC) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_RUN:
        a->ctrl.vref_target = a->can.vset;
        s->dout = AFE_DO_K1 | AFE_DO_K3 | AFE_DO_K4;
        s->ready = 1u; a->ai_enable = 1u;
        led = AFE_DO_LED_RUN;
        if (!run) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_STOPPING:
        /* buoc 0: bao "khong san sang", cho tang DC/DC ha tai; buoc 1: khoa xung, mo K3/K4/K5/K2; buoc 2: mo K1 */
        s->ready = 0u; a->ai_enable = 0u;
        if (s->phase == 0u) {
            if (!a->pwm_on || absf_(a->ctrl.pl_lp) < p->stop_p_w || s->t_phase >= p->stop_wait_ms) { s->phase = 1u; s->t_phase = 0u; }
        }
        if (s->phase == 1u) {
            a->pwm_req = 0u;
            s->dout &= AFE_DO_K1;
            if (!a->pwm_on && !(in->din & (AFE_DI_K3_AUX | AFE_DI_K4_AUX)) && s->t_phase >= 20u) {
                int ok = k1_open_ok(a, s->t_phase);          /* K1 chi mo khi dong da ve 0 */
                if (ok == 2) set_fault(a, AFE_F_K1_FB);
                if (ok) { s->phase = 2u; s->t_phase = 0u; }
            } else s->t_ok = 0u;
            /* K3/K4 khong nha (dinh tiep diem): afe_prot_slow bao AFE_F_KDC_FB */
        } else if (s->phase == 2u) {
            s->dout = 0u;
            if (!k1_closed(a, in) && s->t_phase >= 20u) { a->grid_prot_on = 0u; s->t_restart = 0u; go(a, AFE_ST_DISCHARGE); }
        }
        break;

    case AFE_ST_DISCHARGE:
        a->pwm_req = 0u; a->grid_prot_on = 0u;
        s->dout = idle_k6(a, in, vdc, 0u);              /* dong K6 -> xa qua 750 Ohm */
        if (vdc < p->discharge_v) go(a, AFE_ST_STANDBY);
        else if (s->t_state > p->discharge_timeout_ms) set_fault(a, AFE_F_DISCHARGE);
        break;

    case AFE_ST_FAULT:
    default:
        a->pwm_req = 0u; a->ai_enable = 0u; a->grid_prot_on = 0u; s->ready = 0u;
        /* K2..K5 nha ngay. K1 (khong cat duoc duoi tai): giu toi khi xung da khoa va dong ve 0, toi da k1_open_wait_ms.
         * buoc 0 = dang giu K1; buoc 1 = K1 da duoc lenh mo. Sau do moi xa bus (idle_k6). */
        {
            uint32_t k1 = 0u;
            if (s->phase == 0u) {
                if (s->dout & AFE_DO_K1) {
                    int ok = k1_open_ok(a, s->t_phase);
                    if (ok == 2) set_fault(a, AFE_F_K1_FB);
                    if (ok) { s->phase = 1u; s->t_phase = 0u; } else k1 = AFE_DO_K1;
                } else { s->phase = 1u; s->t_phase = 0u; }
            }
            s->dout = k1 | idle_k6(a, in, vdc, k1);
        }
        led = AFE_DO_LED_FLT;
        /* chi xoa loi khi da bo lenh chay (khong tu khoi dong lai) va co suon len cua bit FaultReset */
        if (a->can.clear_req && !run && s->t_state >= 100u && s->phase == 1u) {
            a->fault_slow = 0u;
            a->clear_fast_req = 1u;              /* ngat se xoa fault_fast, hw_guess, dinh dong */
            a->hw_trip_en = 0u;                  /* chot cung con giu toi khi INIT phat xung FLT_RST#: tam bo qua, neu khong ngat se bao lai ngay */
            a->first_fault = 0u; a->faults_logged = 0u; a->prot.hw_cause = 0u; s->dis_ms = 0u;
            if (p->discharge_try_max > 0u && s->dis_fail_n >= p->discharge_try_max) a->fault_slow |= AFE_FBIT(AFE_F_DISCHARGE);   /* het luot thu: giu khoa */
            else s->dis_hold = 0u;
            go(a, AFE_ST_INIT);
        }
        break;
    }
    a->can.clear_req = 0u;

    if (s->state != AFE_ST_RUN && s->state != AFE_ST_FAULT && ((a->t_ms >> 9) & 1u)) led = AFE_DO_LED_RUN;   /* nhay ~1 Hz */
    s->dout = (s->dout & 0xFFu) | led;
}
