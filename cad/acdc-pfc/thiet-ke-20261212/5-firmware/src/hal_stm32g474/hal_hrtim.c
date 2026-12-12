/* hal_hrtim.c - CHUA BIEN DICH. 12 ngo ra PWM 3 muc co dead-time + ngo vao loi cung FLT1 + kich ADC.
 * Master: dem len 32 kHz, su kien chu ky -> (a) kich ADC injected, (b) chuyen gia tri preload cua Timer A..F.
 * Timer A..F: dem len 16 kHz, cung bo chia, khoi dong dong thoi voi Master -> su kien Master roi vao dau va giua chu ky.
 * Ngo 1 moi timer: SET tai CMP1, RESET tai CMP2; ngo 2 = bu cua ngo 1 qua bo tao dead-time.
 * Loi FLT1 (PWM_EN_OUTER thap) -> moi ngo ra ve muc khong tich cuc, doc lap voi phan mem.
 * Thu tu tat van NPC: van NGOAI (S1, S4) tat truoc, van TRONG (S2, S3) tat sau >= 3 us:
 *   - khi chot cung cat: mach AND ngoai (U40..U43) lo viec nay;
 *   - khi phan mem dung: ham hal_hrtim_write tat ngoai truoc, lan ngat sau (31 us) moi tat trong; bat thi nguoc lai. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"
#include "../core/afe_pwm.h"

#define OEN_OUTER   0x999u      /* TA1 TB2 TC1 TD2 TE1 TF2 = S1x, S4x */
#define OEN_INNER   0x666u      /* TA2 TB1 TC2 TD1 TE2 TF1 = S3x, S2x */

static uint32_t s_stage;        /* 0 = tat het, 1 = chi van trong, 2 = tat ca */

void hal_hrtim_init(void)
{
    uint32_t i;
    RCC->APB2ENR |= RCC_APB2ENR_HRTIM1EN;

    /* hieu chuan DLL, lap lai dinh ky */
    HRTIM1->sCommonRegs.DLLCR = HRTIM_DLLCR_CALEN | HRTIM_DLLCR_CALRTE_1 | HRTIM_DLLCR_CALRTE_0 | HRTIM_DLLCR_CAL;
    while (!(HRTIM1->sCommonRegs.ISR & HRTIM_ISR_DLLRDY)) { }

    /* ngo vao loi 1: chan ngoai, tich cuc muc thap, co loc so ngan (kiem lai gia tri loc) */
    HRTIM1->sCommonRegs.FLTINR1 = HRTIM_FLTINR1_FLT1E | (3u << HRTIM_FLTINR1_FLT1F_Pos);   /* FLT1P = 0: muc thap; FLT1SRC = 0: chan */

    /* Master 32 kHz */
    HRTIM1->sMasterRegs.MPER = BRD_HRTIM_MPER;
    HRTIM1->sMasterRegs.MCR = HRTIM_MCR_CONT | HRTIM_MCR_PREEN | HRTIM_MCR_MREPU | BRD_HRTIM_CKPSC;
    /* kich ADC (trigger 2 -> nhom injected) tai su kien chu ky Master */
    HRTIM1->sCommonRegs.ADC2R = HRTIM_ADC2R_AD2MPER;

    for (i = 0; i < 6u; i++) {
        HRTIM_Timerx_TypeDef *t = &HRTIM1->sTimerxRegs[i];
        t->PERxR = BRD_HRTIM_PER;
        t->CMP1xR = BRD_HRTIM_CMP_NEVER;                 /* chua SET */
        t->CMP2xR = BRD_HRTIM_PER / 2u + BRD_HRTIM_CMP_MIN;
        t->DTxR = (BRD_HRTIM_DTPRSC << HRTIM_DTR_DTPRSC_Pos)
                | (BRD_HRTIM_DT_COUNTS << HRTIM_DTR_DTR_Pos) | (BRD_HRTIM_DT_COUNTS << HRTIM_DTR_DTF_Pos);
        t->SETx1R = HRTIM_SET1R_CMP1;
        t->RSTx1R = HRTIM_RST1R_CMP2;
        /* dead-time bat; khi loi FLT1: ca 2 ngo ve khong tich cuc (FAULTx = 10) */
        t->OUTxR = HRTIM_OUTR_DTEN | HRTIM_OUTR_FAULT1_1 | HRTIM_OUTR_FAULT2_1;
        t->FLTxR = HRTIM_FLTR_FLT1EN;
        /* dem lien tuc, preload, cap nhat theo su kien cap nhat cua Master (2 lan moi chu ky) */
        t->TIMxCR = HRTIM_TIMCR_CONT | HRTIM_TIMCR_PREEN | HRTIM_TIMCR_MSTU | BRD_HRTIM_CKPSC;
    }
    HRTIM1->sCommonRegs.ODISR = OEN_OUTER | OEN_INNER;
    s_stage = 0u;
}

void hal_hrtim_start(void)
{
    /* mot lenh ghi duy nhat -> 7 bo dem chay dong bo */
    HRTIM1->sMasterRegs.MCR |= HRTIM_MCR_MCEN | HRTIM_MCR_TACEN | HRTIM_MCR_TBCEN | HRTIM_MCR_TCCEN
                             | HRTIM_MCR_TDCEN | HRTIM_MCR_TECEN | HRTIM_MCR_TFCEN;
}

uint32_t hal_hrtim_fault_active(void)
{
    /* doc thang muc chan FLT1 (PWM_EN_OUTER): thap = dang cat. [TAM] PA12 */
    return (GPIOA->IDR & (1u << 12)) ? 0u : 1u;
}

void hal_hrtim_write(const float duty[3], uint32_t enable)
{
    uint32_t ph;
    afe_pwm_cmp_t a, b;

    for (ph = 0; ph < 3u; ph++) {
        afe_pwm_phase(enable ? duty[ph] : 0.0f, BRD_HRTIM_PER, BRD_HRTIM_CMP_MIN, BRD_HRTIM_CMP_NEVER, &a, &b);
        HRTIM1->sTimerxRegs[BRD_TIM_S1S3(ph)].CMP1xR = a.cmp1;
        HRTIM1->sTimerxRegs[BRD_TIM_S1S3(ph)].CMP2xR = a.cmp2;
        HRTIM1->sTimerxRegs[BRD_TIM_S2S4(ph)].CMP1xR = b.cmp1;
        HRTIM1->sTimerxRegs[BRD_TIM_S2S4(ph)].CMP2xR = b.cmp2;
    }
    if (enable) {
        if (s_stage == 0u) { HRTIM1->sCommonRegs.OENR = OEN_INNER; s_stage = 1u; }
        else if (s_stage == 1u) { HRTIM1->sCommonRegs.OENR = OEN_OUTER; s_stage = 2u; }
    } else {
        if (s_stage == 2u) { HRTIM1->sCommonRegs.ODISR = OEN_OUTER; s_stage = 1u; }
        else if (s_stage == 1u) { HRTIM1->sCommonRegs.ODISR = OEN_INNER; s_stage = 0u; }
    }
}
