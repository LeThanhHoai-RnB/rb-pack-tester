/* hal_adc.c - CHUA BIEN DICH. 5 ADC, nhom injected 2 kenh moi ADC, kich dong thoi boi HRTIM (su kien chu ky Master).
 * Ngat JEOS cua ADC5 (ADC ket thuc sau cung vi cung thoi gian lay mau) goi ngat dieu khien trong main.c. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

static void adc_up(ADC_TypeDef *adc)
{
    volatile uint32_t i;
    adc->CR &= ~ADC_CR_DEEPPWD;
    adc->CR |= ADC_CR_ADVREGEN;
    for (i = 0; i < 4000u; i++) { }                      /* >= 20 us */
    adc->CR |= ADC_CR_ADCAL;
    while (adc->CR & ADC_CR_ADCAL) { }
    adc->ISR = ADC_ISR_ADRDY;
    adc->CR |= ADC_CR_ADEN;
    while (!(adc->ISR & ADC_ISR_ADRDY)) { }
}

static void adc_inj2(ADC_TypeDef *adc, uint32_t ch1, uint32_t ch2)
{
    /* thoi gian lay mau cho moi kenh (don gian: dat het) */
    adc->SMPR1 = 0u; adc->SMPR2 = 0u;
    { uint32_t k; for (k = 0; k < 10u; k++) adc->SMPR1 |= BRD_ADC_SMP_FAST << (3u * k);
                  for (k = 0; k < 9u; k++)  adc->SMPR2 |= BRD_ADC_SMP_FAST << (3u * k); }
    adc->JSQR = (1u << ADC_JSQR_JL_Pos)                                   /* 2 lan chuyen doi */
              | (BRD_ADC_JEXTSEL_HRTIM_TRG2 << ADC_JSQR_JEXTSEL_Pos)
              | (1u << ADC_JSQR_JEXTEN_Pos)                               /* suon len */
              | (ch1 << ADC_JSQR_JSQ1_Pos) | (ch2 << ADC_JSQR_JSQ2_Pos);
    adc->CR |= ADC_CR_JADSTART;                                           /* cho kich ngoai */
}

void hal_adc_init(void)
{
    RCC->AHB2ENR |= RCC_AHB2ENR_ADC12EN | RCC_AHB2ENR_ADC345EN;
    ADC12_COMMON->CCR = (2u << ADC_CCR_PRESC_Pos);                        /* SYSCLK / 4 = 42.5 MHz */
    ADC345_COMMON->CCR = (2u << ADC_CCR_PRESC_Pos);
    adc_up(ADC1); adc_up(ADC2); adc_up(ADC3); adc_up(ADC4); adc_up(ADC5);
    adc_inj2(ADC1, BRD_ADC1_CH_IA, BRD_ADC1_CH_VGA);
    adc_inj2(ADC2, BRD_ADC2_CH_IB, BRD_ADC2_CH_VGB);
    adc_inj2(ADC3, BRD_ADC3_CH_IC, BRD_ADC3_CH_VGC);
    adc_inj2(ADC4, BRD_ADC4_CH_VDCP, BRD_ADC4_CH_IDC);
    adc_inj2(ADC5, BRD_ADC5_CH_VDCN, BRD_ADC5_CH_VOUT);
    ADC5->IER |= ADC_IER_JEOSIE;
    NVIC_SetPriority(ADC5_IRQn, 0);                                       /* uu tien cao nhat */
    NVIC_EnableIRQ(ADC5_IRQn);
}

void hal_adc_read_fast(uint16_t *adc)
{
    /* LUU Y: dong va ap luoi cua cung mot pha duoc lay mau lech nhau 1 lan chuyen doi (~0.4 us) - bo qua duoc */
    adc[AFE_ADC_IA] = (uint16_t)ADC1->JDR1;   adc[AFE_ADC_VGA] = (uint16_t)ADC1->JDR2;
    adc[AFE_ADC_IB] = (uint16_t)ADC2->JDR1;   adc[AFE_ADC_VGB] = (uint16_t)ADC2->JDR2;
    adc[AFE_ADC_IC] = (uint16_t)ADC3->JDR1;   adc[AFE_ADC_VGC] = (uint16_t)ADC3->JDR2;
    adc[AFE_ADC_VDCP] = (uint16_t)ADC4->JDR1; adc[AFE_ADC_IDC] = (uint16_t)ADC4->JDR2;
    adc[AFE_ADC_VDCN] = (uint16_t)ADC5->JDR1; adc[AFE_ADC_VOUT] = (uint16_t)ADC5->JDR2;
}

/* NTC: nhom regular, kich mem, moi ms doc ket qua kenh truoc va khoi dong kenh ke.
 * NTC1, NTC2 tren ADC5; NTC3 (PE9) chi co tren ADC3. Nhom injected (32 kHz) chen ngang nhom regular, khong mat mau. */
void hal_adc_ntc_poll(uint16_t *ntc)
{
    static const uint32_t ch[3] = { BRD_ADC5_CH_NTC1, BRD_ADC5_CH_NTC2, BRD_ADC3_CH_NTC3 };
    static uint32_t idx = 0u, started = 0u;
    ADC_TypeDef *adc = (idx == 2u) ? ADC3 : ADC5;
    if (started && (adc->ISR & ADC_ISR_EOC)) {
        ntc[idx] = (uint16_t)adc->DR;
        idx = (idx + 1u) % 3u;
        started = 0u;
        adc = (idx == 2u) ? ADC3 : ADC5;
    }
    if (!started && !(adc->CR & ADC_CR_ADSTART)) {
        adc->SQR1 = (ch[idx] << ADC_SQR1_SQ1_Pos);                        /* L = 0: 1 lan chuyen doi */
        adc->CR |= ADC_CR_ADSTART;
        started = 1u;
    }
}
