/* hal_hrtim.c - PWM cho 2 bo ha ap xep chong (bo A = Timer A, bo B = Timer C; bang BRD_HRTIM_LEG_TIM) hoac toi 4 nhanh song song.
 * Master: dem len 32 kHz; su kien chu ky -> (a) kich ADC injected, (b) nap gia tri so sanh moi cho Timer A..D.
 * Timer A..D: dem len 16 kHz, khoi dong dong thoi voi Master -> su kien Master roi vao 0 va giua chu ky.
 * Ngo 1 = van "noi nguon" (SET tai CMP1, RESET tai CMP2); ngo 2 = van bu, qua bo tao dead-time.
 * Tam xung do dcd_pwm_center() dat: STK = 0.5 va 0.0 -> hai lan lay mau deu roi vao giua xung / giua khoang tat cua CA HAI bo.
 * Loi FLT1 (chot cung, thap = cat) -> moi ngo ra ve muc khong tich cuc, doc lap voi phan mem.
 * CHUA LAM: mo-dun 3 muc (NPC) can 8 tin hieu va thu tu tat van ngoai truoc - chi lam khi phan cung chot dung mo-dun do. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"
#include "../core/dcd_pwm.h"

static const uint8_t s_tim[4] = BRD_HRTIM_LEG_TIM;
static uint32_t s_oen;                                  /* bit 2t = ngo 1, 2t + 1 = ngo 2 cua timer t (TA1 TA2 TB1 TB2 ...) */
#define OEN_ALL     s_oen

void hal_hrtim_init(void)
{
    uint32_t i;
    RCC->APB2ENR |= RCC_APB2ENR_HRTIM1EN;

    HRTIM1->sCommonRegs.DLLCR = HRTIM_DLLCR_CALEN | HRTIM_DLLCR_CALRTE_1 | HRTIM_DLLCR_CALRTE_0 | HRTIM_DLLCR_CAL;
    while (!(HRTIM1->sCommonRegs.ISR & HRTIM_ISR_DLLRDY)) { }

    /* ngo vao loi 1: chan ngoai, tich cuc muc thap, loc so ngan [KIEM gia tri loc] */
    HRTIM1->sCommonRegs.FLTINR1 = HRTIM_FLTINR1_FLT1E | (3u << HRTIM_FLTINR1_FLT1F_Pos);

    HRTIM1->sMasterRegs.MPER = BRD_HRTIM_MPER;
    HRTIM1->sMasterRegs.MCR = HRTIM_MCR_CONT | HRTIM_MCR_PREEN | HRTIM_MCR_MREPU | BRD_HRTIM_CKPSC;
    HRTIM1->sCommonRegs.ADC2R = HRTIM_ADC2R_AD2MPER;             /* ADC trigger 2 tai su kien chu ky Master */

    for (i = 0, s_oen = 0u; i < BRD_N_LEG; i++) s_oen |= 3u << (2u * s_tim[i]);
    for (i = 0; i < BRD_N_LEG; i++) {
        HRTIM_Timerx_TypeDef *t = &HRTIM1->sTimerxRegs[s_tim[i]];
        dcd_pwm_cmp_t c;
        dcd_pwm_cmp(0.5f, dcd_pwm_center(BRD_TOPO_STK, BRD_N_LEG, i), BRD_HRTIM_PER, BRD_HRTIM_CMP_MIN, &c);
        t->PERxR = BRD_HRTIM_PER;
        t->CMP1xR = c.cmp1;
        t->CMP2xR = c.cmp2;
        t->DTxR = (BRD_HRTIM_DTPRSC << HRTIM_DTR_DTPRSC_Pos)
                | (BRD_HRTIM_DT_COUNTS << HRTIM_DTR_DTR_Pos) | (BRD_HRTIM_DT_COUNTS << HRTIM_DTR_DTF_Pos);
        t->SETx1R = HRTIM_SET1R_CMP1;
        t->RSTx1R = HRTIM_RST1R_CMP2;
        t->OUTxR = HRTIM_OUTR_DTEN | HRTIM_OUTR_FAULT1_1 | HRTIM_OUTR_FAULT2_1;      /* loi: ca 2 ngo khong tich cuc */
        t->FLTxR = HRTIM_FLTR_FLT1EN;
        t->TIMxCR = HRTIM_TIMCR_CONT | HRTIM_TIMCR_PREEN | HRTIM_TIMCR_MSTU | BRD_HRTIM_CKPSC;
    }
    HRTIM1->sCommonRegs.ODISR = OEN_ALL;
}

void hal_hrtim_start(void)
{
    /* mot lenh ghi duy nhat -> cac bo dem chay dong bo */
    uint32_t i, en = HRTIM_MCR_MCEN;
    for (i = 0; i < BRD_N_LEG; i++) en |= HRTIM_MCR_TACEN << s_tim[i];        /* TACEN, TBCEN, TCCEN, TDCEN la 4 bit lien tiep */
    HRTIM1->sMasterRegs.MCR |= en;
}

void hal_hrtim_fault_enable_comp(void)
{
    uint32_t i;
    for (i = 0; i < BRD_N_LEG; i++) HRTIM1->sTimerxRegs[s_tim[i]].FLTxR |= HRTIM_FLTR_FLT4EN | HRTIM_FLTR_FLT6EN;
}

uint32_t hal_hrtim_fault_active(void)
{
    if (hal_comp_tripped()) return 1u;
    return (GPIOA->IDR & (1u << BRD_FLT_IN_PIN)) ? 0u : 1u;
}

void hal_hrtim_write(const float *duty, uint32_t enable)
{
    uint32_t k;
    dcd_pwm_cmp_t c;
    if (!enable) { HRTIM1->sCommonRegs.ODISR = OEN_ALL; return; }             /* khoa xung co hieu luc ngay, khong cho preload */
    for (k = 0; k < BRD_N_LEG; k++) {
        dcd_pwm_cmp(duty[k], dcd_pwm_center(BRD_TOPO_STK, BRD_N_LEG, k), BRD_HRTIM_PER, BRD_HRTIM_CMP_MIN, &c);
        HRTIM1->sTimerxRegs[s_tim[k]].CMP1xR = c.cmp1;
        HRTIM1->sTimerxRegs[s_tim[k]].CMP2xR = c.cmp2;
    }
    HRTIM1->sCommonRegs.OENR = OEN_ALL;
}
