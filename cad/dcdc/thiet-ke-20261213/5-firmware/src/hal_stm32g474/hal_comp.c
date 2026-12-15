/* hal_comp.c - bo so sanh trong chip chan qua ap hai nua tu ra (F-27: pack tu ngat luc dang sac).
 * Vo1 (PA1) -> COMP1+, Vo2 (PA7) -> COMP2+; nguong = DAC3_CH1 / DAC3_CH2 (DAC noi bo, khong co chan ra), do loi dat qua vo_trip.
 * COMP1 -> loi HRTIM FLT4 (nguon "bo so sanh"); COMP2 -> su kien ngoai EEV6 (nguon 2) -> loi FLT6 (nguon "EEV").
 * COMP2 khong di thang vao FLT1 duoc vi FLT1 dang dung chan PA12 (chot cung cua bo).
 * Loi FLT4 / FLT6 tat moi ngo ra PWM khong qua phan mem; tre chan -> ngo ra ~16 ns (DS12288, dien hinh).
 *
 * Doi chieu 13/12/2026: chan INP, ma INMSEL, bang nguon FLT / EEV khop DS12288 Rev 6 va header HAL / LL cua ST;
 * bang RM0440 doc qua ban sao HTML cua ben thu ba, CHUA doc PDF goc cua ST.
 * CHUA KIEM: (1) mot chan vua la kenh ADC vua la ngo vao bo so sanh - tai lieu ST khong noi ro, dien dan ST bao chay duoc
 * nhung tu lay mau ADC co the lam bo so sanh nhay sai khi nguon tro cao; (2) vi tri bit, cuc tinh loi - phai do tren bo.
 * !!! Chi bien dich thu, chua chay tren chip. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"
#include "../board/board_scaling.h"

static uint32_t code_of(float v_half)
{
    float c = v_half * BRD_VO_V_PER_V * (4095.0f / 3.3f);
    if (c < 0.0f) c = 0.0f;
    if (c > 4095.0f) c = 4095.0f;
    return (uint32_t)c;
}

void hal_comp_init(void)
{
    volatile uint32_t d;
    RCC->AHB2ENR |= RCC_AHB2ENR_DAC3EN;
    RCC->APB2ENR |= RCC_APB2ENR_SYSCFGEN;                    /* COMP dung chung xung nhip voi SYSCFG */
    d = RCC->APB2ENR; (void)d;

    /* DAC3: che do 011 = thuong, khong dem, noi vao ngoai vi trong chip; HFSEL = 10 cho AHB >= 160 MHz */
    DAC3->MCR = DAC_MCR_HFSEL_1 | DAC_MCR_MODE1_0 | DAC_MCR_MODE1_1 | DAC_MCR_MODE2_0 | DAC_MCR_MODE2_1;
    DAC3->DHR12R1 = 4095u; DAC3->DHR12R2 = 4095u;            /* nguong cao nhat cho toi khi loi dat */
    DAC3->CR = DAC_CR_EN1 | DAC_CR_EN2;

    /* INPSEL = 0 (PA1 / PA7), INMSEL = 100 (DAC3_CH1 / DAC3_CH2), tre ~30 mV [KIEM muc tre], khong dao cuc: ra = 1 khi ap > nguong */
    COMP1->CSR = COMP_CSR_INMSEL_2 | COMP_CSR_HYST_1 | COMP_CSR_HYST_0;
    COMP2->CSR = COMP_CSR_INMSEL_2 | COMP_CSR_HYST_1 | COMP_CSR_HYST_0;
    COMP1->CSR |= COMP_CSR_EN; COMP2->CSR |= COMP_CSR_EN;

    /* goi SAU hal_hrtim_init(): EEV6 nguon 2 = COMP2 (EE6SRC = 01), muc cao, khong loc */
    HRTIM1->sCommonRegs.EECR2 = (HRTIM1->sCommonRegs.EECR2 & ~(HRTIM_EECR2_EE6SRC | HRTIM_EECR2_EE6POL | HRTIM_EECR2_EE6SNS)) | HRTIM_EECR2_EE6SRC_0;
    /* FLT4: nguon 01 = COMP1; FLT6: nguon 10 = EEV6; ca hai tich cuc muc cao */
    HRTIM1->sCommonRegs.FLTINR1 |= HRTIM_FLTINR1_FLT4SRC_0 | HRTIM_FLTINR1_FLT4P | HRTIM_FLTINR1_FLT4E;
    HRTIM1->sCommonRegs.FLTINR2 |= HRTIM_FLTINR2_FLT6SRC_1 | HRTIM_FLTINR2_FLT6P | HRTIM_FLTINR2_FLT6E;
    hal_hrtim_fault_enable_comp();
}

void hal_comp_set(float vo_trip)
{
    /* vo_trip = 0: tat lop nay (nguong cao nhat) */
    const uint32_t c = (vo_trip > 0.0f) ? code_of(vo_trip) : 4095u;
    DAC3->DHR12R1 = c; DAC3->DHR12R2 = c;
}

uint32_t hal_comp_tripped(void)
{
    return (HRTIM1->sCommonRegs.ISR & (HRTIM_ISR_FLT4 | HRTIM_ISR_FLT6)) ? 1u : 0u;
}

void hal_comp_clear(void)
{
    HRTIM1->sCommonRegs.ICR = HRTIM_ICR_FLT4C | HRTIM_ICR_FLT6C;
}
