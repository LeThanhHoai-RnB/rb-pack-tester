/* dcd_seq.c - may trang thai (tac vu 1 ms). Ten trang thai theo 0-he-thong/01-giao-dien.md muc 2.3.
 *
 *  INIT -> STANDBY -(Run)-> PRECHG_BUS -> STANDBY_BUS -(Connect)-> PRECHG_PACK -> CONNECTED -(Mode != 0)-> RUN
 *  RUN -(Mode = 0)-> STOPPING -> CONNECTED
 *  CONNECTED / RUN -(Connect = 0 hoac Run = 0)-> [STOPPING ->] DISCONNECT -> DISCHARGE -> STANDBY_BUS (Run = 1) / STANDBY (Run = 0)
 *  bat ky -(loi)-> FAULT -(FaultReset khi Run = 0)-> STANDBY
 *
 * Nguyen tac:
 *  - Phia bus: nap mem tu vao qua KBP (dien tro) toi khi chenh <= busp_dv, dong KB, mo KBP.
 *  - Phia pack, kieu 0 (khop ap): chi dong khi khong nguoc cuc, ap pack trong cua so Lim, bus cao hon pack (D-03),
 *    dong KP- truoc (neu KP+ dinh thi tu ra nhay len ap pack -> bat duoc), bo bien doi nang tu ra toi ap pack
 *    (chenh <= prechg_tol_v, D-06), roi dong KP+. KHONG co dien tro tien nap phia pack (O-10).
 *  - Phia pack, kieu 1 (pack tu tien nap): hai phia ~0 V thi dong KP-, KP+ luc khoa xung; cho BMS nap tu ra.
 *  - Dung thuong: ha dong ve 0 theo doc -> khoa xung -> cho dong < kopen_i -> mo KP -> xa tu ra.
 *  - Loi khong khan cap (prot.soft_pend): ha dong ve 0 theo doc (toi da soft_ramp_ms) -> bao loi -> khoa xung.
 *  - Loi khac: khoa xung ngay; cho dong ve 0 toi da kopen_wait_ms roi mo moi contactor.
 *  - Dong khong tat sau khi khoa xung (I_NOT_OFF, F-03): mo contactor NGAY nhu dung khan, cam chay lai.
 *  - Xa tu vao (F-12): chi khi KB + KBP da lenh mo va tiep diem phu bao mo; 100 ms dau ap phai giam, khong thi ngat xa + WELD.
 *  - Loi dinh tiep diem / I_NOT_OFF: cam chay lai (prot.lockout), FaultReset khong xoa (F-10).
 *  - Dung khan (EPO): khoa xung roi mo ro-le NGAY trong cung nhip 1 ms, khong cho dong ve 0 (anh Hoai quyet 07/12/2026).
 *    (Vong dung khan bang day da cat cuon hut va khoa xung khong qua firmware - D-15; day chi la lop phan mem.) */
#include "dcd_app.h"

static void enter(dcd_seq_t *s, uint32_t st)
{
    s->state = st; s->t_state = 0u; s->phase = 0u; s->t_phase = 0u; s->t_ok = 0u; s->t_iok = 0u;
}

static void next_phase(dcd_seq_t *s, uint32_t ph) { s->phase = ph; s->t_phase = 0u; s->t_ok = 0u; }

void dcd_seq_init(dcd_app_t *a)
{
    dcd_seq_t *s = &a->seq;
    enter(s, DCD_ST_INIT);
    s->dout = 0u; s->ready = 0u; s->t_restart = 0xFFFFu; s->state_at_fault = 0u; s->i_win = 0.0f;
    s->pmode = 0u; s->open_loaded_cnt = 0u;
    s->t_soft = 0u; s->t_kb_off = 0xFFFFu; s->t_dis = 0u; s->v_dis0 = 0.0f; s->dis_block = 0u;
}

static void fail(dcd_app_t *a, uint32_t code) { a->fault_slow |= DCD_FBIT(code); }

/* dong da ve 0 du lau chua? */
static int i_zero(dcd_app_t *a)
{
    dcd_seq_t *s = &a->seq;
    if (s->i_win < a->par.kopen_i) { if (s->t_iok < 0xFFFFu) s->t_iok++; } else s->t_iok = 0u;
    return s->t_iok >= a->par.kopen_ok_ms;
}

/* Dien tro xa tu vao (F-12). Tra DCD_DO_DIS_IN neu duoc phep xa.
 * Dieu kien: KB va KBP da lenh mo >= 20 ms VA tiep diem phu KB bao mo. Tu con giu dien nen KHONG the xac nhan bang dien ap truoc khi
 * dat tai; vi vay xac nhan bang dien ap trong weld_probe_ms dau: ap tu vao phai giam >= weld_probe_frac, khong thi ngat xa ngay
 * (dien tro chi ganh bus toi da weld_probe_ms) va bao WELD. Logic "1 = xa"; ro-le la loai thuong dong (Q2-3) - dao muc o HAL. */
static uint32_t dis_in(dcd_app_t *a, const dcd_slow_in_t *in, float vb)
{
    dcd_seq_t *s = &a->seq;
    const dcd_params_t *p = &a->par;
    if (s->t_kb_off < 20u || (in->din & DCD_DI_KB_AUX) || s->dis_block) { s->t_dis = 0u; return 0u; }
    if (s->t_dis == 0u) s->v_dis0 = vb;
    if (s->t_dis < 0xFFFFu) s->t_dis++;
    if (s->t_dis == p->weld_probe_ms && s->v_dis0 > 100.0f && vb > (1.0f - p->weld_probe_frac) * s->v_dis0) {
        s->dis_block = 1u; fail(a, DCD_F_WELD); return 0u;
    }
    return DCD_DO_DIS_IN;
}

static int ok_for(dcd_seq_t *s, int cond, uint32_t ms)
{
    if (cond) { if (s->t_ok < 0xFFFFu) s->t_ok++; } else s->t_ok = 0u;
    return s->t_ok >= ms;
}

void dcd_seq_step(dcd_app_t *a, const dcd_slow_in_t *in)
{
    const dcd_params_t *p = &a->par;
    const dcd_meas_t *m = &a->m;
    dcd_seq_t *s = &a->seq;
    dcd_can_t *c = &a->can;
    const float vb = m->v1 + m->v2;
    const float vref = p->vbin_fitted ? m->vbin : c->vbus_acdc;            /* ap bus phia truoc KB */
    const int fresh = c->rx_seen && c->rx_age_ms <= p->can_timeout_ms;
    const int run = c->run_cmd && fresh;
    const int connect = c->connect_cmd && fresh;
    const int lim_ok = c->lim_seen != 0u;
    const int acdc_ok = !p->acdc_need || c->n_ready > 0u;
    const int bus_ok = acdc_ok && vb >= p->bus_start_min;
    const int epo_ok = (in->din & DCD_DI_EPO_OK) != 0u;
    const int ilock_ok = !p->ilock_en || (in->din & DCD_DI_ILOCK_OK) != 0u;
    const float win_lo = dcd_maxf(a->ctrl.v_lim_min - p->win_tol_v, p->v_pack_abs_min);
    const float win_hi = dcd_minf(a->ctrl.v_lim_max + p->win_tol_v, p->v_pack_abs_max);
    uint32_t faults;

    /* dinh dong trong 1 ms vua qua (ngat ghi max, o day doc roi xoa) */
    s->i_win = a->prot.i_win_max; a->prot.i_win_max = 0.0f;

    if (s->t_state < 0xFFFFFFFFu) s->t_state++;
    if (s->t_phase < 0xFFFFFFFFu) s->t_phase++;
    if (s->t_restart < 0xFFFFFFFFu) s->t_restart++;
    if (s->dout & (DCD_DO_KB | DCD_DO_KBP)) s->t_kb_off = 0u; else if (s->t_kb_off < 0xFFFFu) s->t_kb_off++;

    /* loi khong khan cap dang cho: ep lenh ve 0 theo doc; xong (hoac het soft_ramp_ms, hoac khong con phat xung) moi bao loi */
    if (a->prot.soft_pend) {
        int done = !a->pwm_on || a->ctrl.vmatch || !(s->state == DCD_ST_RUN || s->state == DCD_ST_STOPPING)
                   || (dcd_absf(a->ctrl.i_ref) < 0.5f && dcd_absf(a->prot.ipack_f2) < p->stop_i) || s->t_soft >= p->soft_ramp_ms;
        a->ctrl.zero_req = 1u;
        if (done) { a->fault_slow |= a->prot.soft_pend; a->prot.soft_pend = 0u; s->t_soft = 0u; }
        else s->t_soft++;
    } else s->t_soft = 0u;

    faults = dcd_app_faults(a);
    a->prot.lockout |= faults & DCD_F_LOCKOUT_MASK;
    if (faults && s->state != DCD_ST_FAULT) {
        s->state_at_fault = s->state;
        enter(s, DCD_ST_FAULT);
        a->pwm_req = 0u; s->ready = 0u; a->ctrl.vmatch = 0u; a->ctrl.zero_req = 1u;
    }

    switch (s->state) {
    case DCD_ST_INIT:
        s->dout = (s->t_state <= p->flt_rst_ms) ? DCD_DO_FLT_RST : 0u;      /* xoa chot cung luc cap nguon */
        a->pwm_req = 0u; a->ctrl.zero_req = 1u;
        if (s->t_state == 5u) dcd_meas_cal_start(&a->scale, 8000u);        /* 0.25 s */
        if (a->scale.cal_done) {
            if (a->scale.cal_fail) fail(a, DCD_F_SELFTEST);
            else if (a->addr == 0u) fail(a, DCD_F_SELFTEST);               /* dia chi DIP = 0 */
            else { a->hw_trip_en = 1u; enter(s, DCD_ST_STANDBY); }
        } else if (s->t_state > p->init_timeout_ms) fail(a, DCD_F_SELFTEST);
        break;

    case DCD_ST_STANDBY: {
        const int src_ok = acdc_ok && vref >= p->bus_start_min;
        s->dout = dis_in(a, in, vb); a->pwm_req = 0u; s->ready = 0u; a->ctrl.zero_req = 1u; a->ctrl.vmatch = 0u;
        if (src_ok) a->prot.warn &= ~DCD_W_BUS_NOT_READY; else a->prot.warn |= DCD_W_BUS_NOT_READY;
        if (run && s->t_restart < p->restart_lock_ms) a->prot.warn |= DCD_W_RESTART_WAIT; else a->prot.warn &= ~DCD_W_RESTART_WAIT;
        if (run) {
            if (src_ok && epo_ok && s->t_restart >= p->restart_lock_ms) { a->prot.warn &= ~DCD_W_START_INHIBIT; enter(s, DCD_ST_PRECHG_BUS); }
            else a->prot.warn |= DCD_W_START_INHIBIT;
        } else a->prot.warn &= ~DCD_W_START_INHIBIT;
        break;
    }

    case DCD_ST_PRECHG_BUS:
        a->pwm_req = 0u;
        if (!run) { enter(s, DCD_ST_DISCHARGE); next_phase(s, 2u); break; }
        if (s->phase == 0u) {
            s->dout = DCD_DO_KBP;
            if (s->t_phase > p->busp_dead_ms && vb < p->busp_dead_ratio * vref) { fail(a, DCD_F_PRECHG_BUS); break; }
            if (ok_for(s, vref - vb <= p->busp_dv && vb >= p->bus_start_min - p->busp_dv, p->busp_ok_ms) && s->t_phase >= p->busp_min_ms) {
                s->dout = DCD_DO_KBP | DCD_DO_KB; next_phase(s, 1u);
            } else if (s->t_phase > p->busp_timeout_ms) fail(a, DCD_F_PRECHG_BUS);
        } else if (s->phase == 1u) {
            if (in->din & DCD_DI_KB_AUX) next_phase(s, 2u);                      /* qua aux_fb_ms -> loi KB_FB */
        } else if (s->t_phase >= p->kbp_overlap_ms) {
            s->dout = DCD_DO_KB;
            enter(s, DCD_ST_STANDBY_BUS);
        }
        break;

    case DCD_ST_STANDBY_BUS:
        s->dout = DCD_DO_KB; a->pwm_req = 0u; s->ready = 0u; a->ctrl.zero_req = 1u; a->ctrl.vmatch = 0u;
        if (bus_ok) a->prot.warn &= ~DCD_W_BUS_NOT_READY; else a->prot.warn |= DCD_W_BUS_NOT_READY;
        if (!run) { enter(s, DCD_ST_DISCHARGE); break; }
        if (connect) {
            /* D-17: hai nua bus con lech (tu lech dung sai, dien tro can bang keo ve cham) thi chua san sang */
            const int np_ok = (p->topo != DCD_TOPO_STK) || dcd_absf(a->m.v1 - a->m.v2) <= p->np_ready_v;
            if (lim_ok && bus_ok && epo_ok && ilock_ok && np_ok) { a->prot.warn &= ~DCD_W_START_INHIBIT; s->pmode = c->prechg_mode; enter(s, DCD_ST_PRECHG_PACK); }
            else a->prot.warn |= DCD_W_START_INHIBIT;
        } else a->prot.warn &= ~DCD_W_START_INHIBIT;
        break;

    case DCD_ST_PRECHG_PACK:
        if (!run || !connect) { a->pwm_req = 0u; enter(s, DCD_ST_DISCONNECT); break; }
        if (s->pmode == 0u) {
            /* ---------- kieu 0: tram khop ap ---------- */
            if (s->phase == 0u) {
                /* KP mo. Nguoc cuc do dcd_prot_slow bat (ap pack am). */
                s->dout = DCD_DO_KB; a->pwm_req = 0u; a->ctrl.vmatch = 0u;
                if (s->t_phase < p->check_ms) break;
                if (m->vpack < win_lo || m->vpack > win_hi) { fail(a, DCD_F_PACK_WINDOW); break; }
                if (vb < m->vpack + p->bus_margin + 10.0f || !bus_ok) {         /* bus chua cao hon pack: cho, khong dong */
                    a->prot.warn |= DCD_W_BUS_NOT_READY;
                    if (s->t_phase > p->bus_wait_ms) fail(a, DCD_F_BUS_UV);
                    break;
                }
                a->prot.warn &= ~DCD_W_BUS_NOT_READY;
                /* tu ra dang bam ap pack du KP mo: hoac dien tich con lai (dien tro xa se keo xuong), hoac ca hai cuc dinh */
                if (dcd_absf(m->vout - m->vpack) < p->weld_dv) {
                    s->dout = DCD_DO_KB | DCD_DO_DIS_OUT;
                    if (s->t_phase > p->check_ms + p->weld_wait_ms) fail(a, DCD_F_WELD);
                    break;
                }
                s->dout = DCD_DO_KB | DCD_DO_KNEG; next_phase(s, 1u);
            } else if (s->phase == 1u) {
                /* KP- da lenh dong. Neu KP+ dinh thi tu ra nhay len ap pack ngay */
                if (!(in->din & DCD_DI_KNEG_AUX)) { s->t_ok = 0u; break; }           /* qua aux_fb_ms -> loi KNEG_FB */
                if (dcd_absf(m->vout - m->vpack) < 0.5f * p->weld_dv) { fail(a, DCD_F_WELD); break; }
                if (++s->t_ok >= p->weld_chk_ms) { a->ctrl.v_tgt = m->vpack; a->ctrl.vmatch = 1u; a->pwm_req = 1u; next_phase(s, 2u); }
            } else if (s->phase == 2u) {
                a->ctrl.v_tgt = m->vpack;
                if (ok_for(s, dcd_absf(m->vpack - m->vout) <= p->prechg_tol_v, p->prechg_ok_ms) && s->t_phase >= p->prechg_min_ms) {
                    a->pwm_req = 0u; next_phase(s, 3u);
                } else if (s->t_phase > p->prechg_timeout_ms) fail(a, DCD_F_PRECHG);
            } else if (s->phase == 3u) {
                if (a->pwm_on) break;                                               /* cho ngat khoa xung */
                a->ctrl.vmatch = 0u;
                /* D-06: xung da khoa, do lai. Chenh > prechg_tol_v (< 5 V) thi KHONG dong: khop lai, het prechg_timeout_ms thi loi */
                if (dcd_absf(m->vpack - m->vout) > p->prechg_tol_v) {
                    if (s->t_state > p->check_ms + p->weld_wait_ms + p->prechg_timeout_ms) { fail(a, DCD_F_PRECHG); break; }
                    a->ctrl.v_tgt = m->vpack; a->ctrl.vmatch = 1u; a->pwm_req = 1u; next_phase(s, 2u); break;
                }
                s->dout |= DCD_DO_KPOS; next_phase(s, 4u);
            } else {
                if ((in->din & DCD_DI_KPOS_AUX) && ++s->t_ok >= 20u) enter(s, DCD_ST_CONNECTED);   /* qua aux_fb_ms -> loi KPOS_FB */
            }
        } else {
            /* ---------- kieu 1: pack tu tien nap ---------- */
            a->pwm_req = 0u; a->ctrl.vmatch = 0u;
            if (s->phase == 0u) {
                s->dout = DCD_DO_KB | DCD_DO_DIS_OUT;
                if (s->t_phase < p->check_ms) break;
                if (dcd_absf(m->vpack) > p->self_v0) { fail(a, DCD_F_PACK_WINDOW); break; }   /* coc pack da co ap: phai dung kieu 0 */
                if (!bus_ok) { a->prot.warn |= DCD_W_BUS_NOT_READY; if (s->t_phase > p->bus_wait_ms) fail(a, DCD_F_BUS_UV); break; }
                a->prot.warn &= ~DCD_W_BUS_NOT_READY;
                if (m->vout > p->self_v0) { if (s->t_phase > p->check_ms + p->weld_wait_ms) fail(a, DCD_F_PRECHG); break; }
                s->dout = DCD_DO_KB | DCD_DO_KNEG; next_phase(s, 1u);
            } else if (s->phase == 1u) {
                if ((in->din & DCD_DI_KNEG_AUX) && ++s->t_ok >= 20u) { s->dout |= DCD_DO_KPOS; next_phase(s, 2u); }
            } else if (s->phase == 2u) {
                if (in->din & DCD_DI_KPOS_AUX) next_phase(s, 3u);
            } else {
                /* cho BMS dong ro-le tien nap cua pack: ap coc tang, duong, vao cua so va on dinh */
                if (ok_for(s, m->vpack >= win_lo && m->vpack <= win_hi && dcd_absf(m->vout - m->vpack) < p->sens_v_thr, p->check_ms))
                    enter(s, DCD_ST_CONNECTED);
                else if (s->t_phase > p->self_timeout_ms) fail(a, DCD_F_PRECHG);
            }
        }
        break;

    case DCD_ST_CONNECTED:
        s->dout = DCD_DO_KB | DCD_DO_KP_ALL; a->pwm_req = 0u; s->ready = 0u; a->ctrl.zero_req = 1u; a->ctrl.vmatch = 0u;
        if (bus_ok) a->prot.warn &= ~DCD_W_BUS_NOT_READY; else a->prot.warn |= DCD_W_BUS_NOT_READY;
        if (!run || !connect) { enter(s, DCD_ST_DISCONNECT); break; }
        if (c->mode != DCD_MODE_IDLE) {
            if (bus_ok && lim_ok) { a->prot.warn &= ~DCD_W_START_INHIBIT; a->pwm_req = 1u; enter(s, DCD_ST_RUN); }
            else a->prot.warn |= DCD_W_START_INHIBIT;
        } else a->prot.warn &= ~DCD_W_START_INHIBIT;
        break;

    case DCD_ST_RUN:
        s->dout = DCD_DO_KB | DCD_DO_KP_ALL | DCD_DO_LED_RUN; a->pwm_req = 1u; s->ready = 1u;
        /* mat lenh hoac co loi khong khan cap dang cho: ha dong ve 0 theo doc */
        a->ctrl.zero_req = (fresh && !a->prot.soft_pend) ? 0u : 1u;
        if (fresh && (c->mode == DCD_MODE_IDLE || !c->run_cmd || !c->connect_cmd)) { s->ready = 0u; enter(s, DCD_ST_STOPPING); }
        break;

    case DCD_ST_STOPPING:
        a->ctrl.zero_req = 1u; s->ready = 0u;
        if ((dcd_absf(a->ctrl.i_ref) < 0.5f && dcd_absf(a->prot.ipack_f) < p->stop_i) || !a->pwm_on) {
            a->pwm_req = 0u;
            enter(s, (run && connect) ? DCD_ST_CONNECTED : DCD_ST_DISCONNECT);
        } else if (s->t_state > p->stop_wait_ms) fail(a, DCD_F_SENSOR_I);     /* lenh da ve 0 ma dong do khong ve: vong dong khong con tin duoc -> khoa xung */
        break;

    case DCD_ST_DISCONNECT:
        a->pwm_req = 0u; s->ready = 0u; a->ctrl.zero_req = 1u;
        if (s->phase == 0u) {
            int z = i_zero(a);
            if (a->pwm_on) break;
            a->ctrl.vmatch = 0u;
            if (z || s->t_phase > p->kopen_wait_ms) {
                if (!z && (s->dout & DCD_DO_KP_ALL)) { a->prot.warn |= DCD_W_OPEN_LOADED; s->open_loaded_cnt++; }
                s->dout &= ~(DCD_DO_KP_ALL | DCD_DO_LED_RUN); next_phase(s, 1u);
            }
        } else {
            /* cho ca hai tiep diem phu bao mo (khong mo -> loi K*_FB sau aux_fb_ms) */
            if (!(in->din & (DCD_DI_KPOS_AUX | DCD_DI_KNEG_AUX)) && s->t_phase >= 20u) enter(s, DCD_ST_DISCHARGE);
        }
        break;

    case DCD_ST_DISCHARGE:
        s->ready = 0u; a->ctrl.zero_req = 1u;
        if (s->phase == 0u) {
            /* xa chu dong: day dien tich tu ra nguoc ve bus (D-13); dung khi < disch_v hoac het disch_act_ms */
            int can_act = (s->dout & DCD_DO_KB) && vb >= m->vout + p->bus_margin && vb >= p->bus_start_min - 2.0f * p->busp_dv;
            if (m->vout > p->disch_v && can_act && s->t_phase <= p->disch_act_ms) { a->ctrl.v_tgt = 0.0f; a->ctrl.vmatch = 1u; a->pwm_req = 1u; }
            else { a->pwm_req = 0u; next_phase(s, 1u); }
        } else if (s->phase == 1u) {
            a->pwm_req = 0u;
            if (a->pwm_on) break;
            a->ctrl.vmatch = 0u;
            s->dout |= DCD_DO_DIS_OUT;
            if (m->vout < p->disch_v) next_phase(s, 2u);
            else if (s->t_phase > p->disch_timeout_ms)
                fail(a, (dcd_absf(m->vout - m->vpack) < p->weld_dv && m->vpack > p->disch_v) ? DCD_F_WELD : DCD_F_DISCHARGE);
        } else {
            a->pwm_req = 0u; a->ctrl.vmatch = 0u;
            if (run && (s->dout & DCD_DO_KB)) { s->dout = DCD_DO_KB; enter(s, DCD_ST_STANDBY_BUS); break; }
            s->dout = DCD_DO_DIS_OUT | dis_in(a, in, vb);                           /* nha KB (va KBP); xa tu vao chi khi da xac nhan KB mo (F-12) */
            if (!(in->din & DCD_DI_KB_AUX) && vb < p->disch_v && s->t_phase >= 20u) { s->dout &= DCD_DO_DIS_IN; s->t_restart = 0u; enter(s, DCD_ST_STANDBY); }
            else if (s->t_phase > p->disch_timeout_ms)
                fail(a, (vref > p->disch_v && dcd_absf(vb - vref) < p->weld_dv) ? DCD_F_WELD : DCD_F_DISCHARGE);
        }
        break;

    case DCD_ST_FAULT:
    default:
        a->pwm_req = 0u; s->ready = 0u; a->ctrl.zero_req = 1u; a->ctrl.vmatch = 0u;
        s->dout &= ~(DCD_DO_LED_RUN | DCD_DO_FLT_RST);
        s->dout |= DCD_DO_LED_FLT;
        if (s->phase == 0u) {
            /* EPO va I_NOT_OFF (van chap, khoa xung vo dung): mo ngay. Loi khac: xung da khoa trong ngat, dong tat qua di-ot -> cho toi da kopen_wait_ms */
            int z = i_zero(a);
            if ((faults & (DCD_FBIT(DCD_F_EPO) | DCD_FBIT(DCD_F_I_NOT_OFF))) || !(s->dout & DCD_DO_K_ALL)) { s->dout &= ~DCD_DO_K_ALL; next_phase(s, 1u); }
            else if (z || s->t_phase > p->kopen_wait_ms) {
                if (!z && (s->dout & DCD_DO_KP_ALL)) { a->prot.warn |= DCD_W_OPEN_LOADED; s->open_loaded_cnt++; }
                s->dout &= ~DCD_DO_K_ALL; next_phase(s, 1u);
            }
        } else if (s->phase == 1u) {
            s->dout &= ~DCD_DO_K_ALL;
            /* xa thu dong, chi khi tiep diem phu xac nhan da mo (khong dat dien tro xa len pack / len bus) */
            if (!(in->din & (DCD_DI_KPOS_AUX | DCD_DI_KNEG_AUX)) && s->t_phase >= 20u) s->dout |= DCD_DO_DIS_OUT; else s->dout &= ~DCD_DO_DIS_OUT;
            s->dout = (s->dout & ~DCD_DO_DIS_IN) | dis_in(a, in, vb);
            if (c->clear_req) {
                c->clear_req = 0u;
                if (!c->run_cmd && epo_ok && !a->prot.lockout) next_phase(s, 2u);     /* F-10: loi dinh tiep diem / van chap khong xoa duoc */
            }
        } else {
            /* xoa loi: keo xoa chot cung flt_rst_ms, xoa bitmap, ve STANDBY (loi con ton tai se tu bat lai) */
            s->dout = DCD_DO_FLT_RST | DCD_DO_LED_FLT;
            if (s->t_phase >= p->flt_rst_ms) {
                s->dout = 0u;
                a->fault_slow = 0u; a->clear_fast_req = 1u;
                dcd_prot_clear_slow(a);
                a->prot.warn &= ~DCD_W_OPEN_LOADED;
                a->first_fault = 0u;
                s->t_restart = 0u;
                enter(s, DCD_ST_STANDBY);
            }
        }
        break;
    }
    if (s->state != DCD_ST_FAULT) c->clear_req = 0u;       /* FaultReset chi co nghia khi dang loi */
}
