/* afe_seq.c - may trang thai va trinh tu dong/cat (tac vu 1 ms).
 *
 *  INIT -> STANDBY -> PRECHG_AC -> CLOSE_K1 -> BUS_RAMP -> PRECHG_DC -> CLOSE_DC -> RUN
 *                         ^                                                          |
 *                         |            STOPPING -> DISCHARGE -> (STANDBY) <----------+
 *  Bat ky trang thai nao co loi -> FAULT (khoa xung trong ngat, nha moi cuon day) -> lenh xoa -> INIT
 *
 *  Contactor/ro-le (theo schematic):
 *   K1 contactor AC chinh        K2 ro-le nap mem AC (3 x 22 Ohm)
 *   K3 contactor DC+             K4 contactor DC-
 *   K5 ro-le nap mem DC (220 Ohm song song K3)
 *   K6 ro-le xa THUONG DONG (1 kOhm): cuon KHONG co dien = dang xa. Mat nguon dieu khien hay EPO -> tu xa.
 *      Khi khong chay, lenh K6 do idle_k6() quyet dinh (khong xa len mot bus dang bi nuoi).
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
    s->dis_ms = 0u; s->dis_v0 = 0.0f; s->dis_hold = 0u;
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

/* Lenh ro-le xa K6 khi KHONG chay (INIT, STANDBY, DISCHARGE, FAULT). Tra AFE_DO_K6 = hut = KHONG xa; 0 = nha = xa.
 * Dien tro xa 1 kOhm chi chiu xung (xa tu cua chinh mo-dun, ~0.9 kJ). No KHONG duoc nam tren mot bus dang co nguon nuoi:
 * bus DC chung do mo-dun khac giu (K3/K4 dinh) hay luoi qua diode (K1 dinh) -> 1.2 kW lien tuc. Hai lop chan:
 *  1) tiep diem phu K3 hoac K4 con bao dong -> khong xa (02-thong-so-va-tinh-toan.md: chi xa khi K3 va K4 bao mo);
 *  2) dang xa ma ap bus khong tut (het cua so discharge_chk_ms ap con > discharge_chk_ratio x ap dau cua so) -> ngat xa,
 *     bao AFE_F_DISCHARGE, giu toi khi xoa loi. Lop nay khong dua vao tiep diem phu (tiep diem phu co the khong phai loai guong).
 * Gioi han: mat nguon dieu khien / EPO thi K6 thuong dong tu nha, phan mem khong chan duoc - viec cua phan cung.
 * Neu K6 doi thanh loai thuong mo thi chi can dao muc o ham nay va o lop HAL. */
static uint32_t idle_k6(afe_app_t *a, const afe_slow_in_t *in, float vdc)
{
    const afe_params_t *p = &a->par;
    afe_seq_t *s = &a->seq;
    if (in->din & (AFE_DI_K3_AUX | AFE_DI_K4_AUX)) { s->dis_ms = 0u; return AFE_DO_K6; }
    if (s->dis_hold) return AFE_DO_K6;
    if (vdc < p->discharge_v) { s->dis_ms = 0u; return 0u; }
    if (s->dis_ms == 0u) s->dis_v0 = vdc;
    if (++s->dis_ms >= p->discharge_chk_ms) {
        s->dis_ms = 0u;
        if (vdc > p->discharge_chk_ratio * s->dis_v0) {
            s->dis_hold = 1u; a->fault_slow |= AFE_FBIT(AFE_F_DISCHARGE);
            return AFE_DO_K6;
        }
    }
    return 0u;
}

void afe_seq_step(afe_app_t *a, const afe_slow_in_t *in)
{
    const afe_params_t *p = &a->par;
    afe_seq_t *s = &a->seq;
    const float vdc = a->m.v1 + a->m.v2;
    const uint32_t run = a->can.run_cmd;
    uint32_t led = 0u;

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
        s->dout = idle_k6(a, in, vdc);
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
            else if (!a->hw_trip_now && !(in->din & (AFE_DI_K1_AUX | AFE_DI_K3_AUX | AFE_DI_K4_AUX)) && s->t_phase >= 20u) {
                a->hw_trip_en = 1u;
                go(a, AFE_ST_STANDBY);
            }
        }
        if (s->state == AFE_ST_INIT && s->t_state > p->init_timeout_ms)
            set_fault(a, a->hw_trip_now ? AFE_F_HW_TRIP : AFE_F_SELFTEST);
        break;

    case AFE_ST_STANDBY:
        a->pwm_req = 0u; a->ai_enable = 0u; a->grid_prot_on = 0u; s->ready = 0u;
        s->dout = idle_k6(a, in, vdc);                  /* binh thuong K6 nha -> dien tro xa noi vao bus */
        a->prot.warn &= ~(AFE_W_START_INHIBIT | AFE_W_RESTART_WAIT);
        if (run) {
            if (s->t_restart < p->restart_lock_ms) a->prot.warn |= AFE_W_RESTART_WAIT;
            else if (!a->prot.grid_ok || a->prot.temp_max > p->t_warn) a->prot.warn |= AFE_W_START_INHIBIT;
            else go(a, AFE_ST_PRECHG_AC);
        }
        break;

    case AFE_ST_PRECHG_AC:
        a->grid_prot_on = 1u;
        s->dout = AFE_DO_K6;                            /* ngat dien tro xa truoc */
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
        s->dout = AFE_DO_K6 | AFE_DO_K2 | AFE_DO_K1;
        if (s->phase == 0u) {
            if (in->din & AFE_DI_K1_AUX) { s->phase = 1u; s->t_phase = 0u; }
            /* khong dong: afe_prot_slow bao AFE_F_K1_FB sau aux_fb_ms */
        } else if (s->t_phase >= p->k1_k2_overlap_ms) {
            go(a, AFE_ST_BUS_RAMP);
        }
        if (!run && s->state == AFE_ST_CLOSE_K1) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_BUS_RAMP:
        s->dout = AFE_DO_K6 | AFE_DO_K1;                /* K2 da mo */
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
        if (p->dc_precharge_en) s->dout = AFE_DO_K6 | AFE_DO_K1 | AFE_DO_K4 | AFE_DO_K5;
        else s->dout = AFE_DO_K6 | AFE_DO_K1 | AFE_DO_K4;
        if ((in->din & AFE_DI_K4_AUX) && s->t_state >= p->ss_dc_min_ms && absf_(vdc - a->m.vout) < p->ss_dc_tol_v) s->t_ok++;
        else s->t_ok = 0u;
        if (s->t_ok >= 20u) go(a, AFE_ST_CLOSE_DC);
        else if (s->t_state > p->ss_dc_timeout_ms) set_fault(a, AFE_F_SS_DC);
        if (!run && s->state == AFE_ST_PRECHG_DC) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_CLOSE_DC:
        a->ctrl.vref_target = join_vref(a);
        s->dout = AFE_DO_K6 | AFE_DO_K1 | AFE_DO_K4 | AFE_DO_K3 | (p->dc_precharge_en ? AFE_DO_K5 : 0u);
        if (s->phase == 0u) {
            if (in->din & AFE_DI_K3_AUX) { s->phase = 1u; s->t_phase = 0u; }
        } else if (s->t_phase >= p->k3_k5_overlap_ms) {
            go(a, AFE_ST_RUN);
        }
        if (!run && s->state == AFE_ST_CLOSE_DC) go(a, AFE_ST_STOPPING);
        break;

    case AFE_ST_RUN:
        a->ctrl.vref_target = a->can.vset;
        s->dout = AFE_DO_K6 | AFE_DO_K1 | AFE_DO_K3 | AFE_DO_K4;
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
            s->dout &= (AFE_DO_K6 | AFE_DO_K1);
            if (!a->pwm_on && !(in->din & (AFE_DI_K3_AUX | AFE_DI_K4_AUX)) && s->t_phase >= 20u) { s->phase = 2u; s->t_phase = 0u; }
            /* K3/K4 khong nha (dinh tiep diem): afe_prot_slow bao AFE_F_KDC_FB */
        } else if (s->phase == 2u) {
            s->dout &= AFE_DO_K6;
            if (!(in->din & AFE_DI_K1_AUX) && s->t_phase >= 20u) { a->grid_prot_on = 0u; s->t_restart = 0u; go(a, AFE_ST_DISCHARGE); }
        }
        break;

    case AFE_ST_DISCHARGE:
        a->pwm_req = 0u; a->grid_prot_on = 0u;
        s->dout = idle_k6(a, in, vdc);                  /* nha K6 -> xa qua 1 kOhm */
        if (vdc < p->discharge_v) go(a, AFE_ST_STANDBY);
        else if (s->t_state > p->discharge_timeout_ms) set_fault(a, AFE_F_DISCHARGE);
        break;

    case AFE_ST_FAULT:
    default:
        a->pwm_req = 0u; a->ai_enable = 0u; a->grid_prot_on = 0u; s->ready = 0u;
        s->dout = idle_k6(a, in, vdc);                  /* K1..K5 mo; K6 nha -> xa bus, TRU KHI K3/K4 chua mo hoac bus dang bi nuoi */
        led = AFE_DO_LED_FLT;
        /* chi xoa loi khi da bo lenh chay (khong tu khoi dong lai) va co suon len cua bit FaultReset */
        if (a->can.clear_req && !run && s->t_state >= 100u) {
            a->fault_slow = 0u;
            a->clear_fast_req = 1u;              /* ngat se xoa fault_fast, hw_guess, dinh dong */
            a->hw_trip_en = 0u;                  /* chot cung con giu toi khi INIT phat xung FLT_RST#: tam bo qua, neu khong ngat se bao lai ngay */
            a->first_fault = 0u; a->faults_logged = 0u; a->prot.hw_cause = 0u; s->dis_hold = 0u; s->dis_ms = 0u;
            go(a, AFE_ST_INIT);
        }
        break;
    }
    a->can.clear_req = 0u;

    if (s->state != AFE_ST_RUN && s->state != AFE_ST_FAULT && ((a->t_ms >> 9) & 1u)) led = AFE_DO_LED_RUN;   /* nhay ~1 Hz */
    s->dout = (s->dout & 0xFFu) | led;
}
