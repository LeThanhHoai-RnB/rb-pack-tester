/* hal_adc.c - 5 ADC, nhom injected 2 kenh moi ADC, kich dong thoi boi HRTIM (su kien chu ky Master, 32 kHz).
 * Ngat JEOS cua ADC5 goi ngat dieu khien trong main.c. Bang kenh: BRD_ADC_MAP (board_config.h).
 * CHUA LAM cho nhanh PAR: loi core muon mau dong = trung binh mot chu ky song mang cua tung nhanh; voi 3 nhanh lech 120 do
 * mot lan kich chung khong roi vao giua gon cua ca 3 -> can kich rieng tung ADC theo timer cua nhanh do. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

typedef struct { ADC_TypeDef *adc; uint8_t ch[2]; uint8_t idx[2]; } adc_map_t;
static const adc_map_t s_map[5] = BRD_ADC_MAP;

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

static void adc_inj2(const adc_map_t *m)
{
    uint32_t k, smp1 = 0u, smp2 = 0u;
    for (k = 0; k < 10u; k++) smp1 |= BRD_ADC_SMP_FAST << (3u * k);
    for (k = 0; k < 9u; k++)  smp2 |= BRD_ADC_SMP_FAST << (3u * k);
    m->adc->SMPR1 = smp1; m->adc->SMPR2 = smp2;
    m->adc->JSQR = (1u << ADC_JSQR_JL_Pos)                                /* 2 lan chuyen doi */
                 | (BRD_ADC_JEXTSEL_HRTIM_TRG2 << ADC_JSQR_JEXTSEL_Pos)
                 | (1u << ADC_JSQR_JEXTEN_Pos)                            /* suon len */
                 | ((uint32_t)m->ch[0] << ADC_JSQR_JSQ1_Pos) | ((uint32_t)m->ch[1] << ADC_JSQR_JSQ2_Pos);
    m->adc->CR |= ADC_CR_JADSTART;                                        /* cho kich ngoai */
}

void hal_adc_init(void)
{
    uint32_t k;
    RCC->AHB2ENR |= RCC_AHB2ENR_ADC12EN | RCC_AHB2ENR_ADC345EN;
    ADC12_COMMON->CCR = (2u << ADC_CCR_PRESC_Pos);                        /* chia 4 = 42.5 MHz */
    ADC345_COMMON->CCR = (2u << ADC_CCR_PRESC_Pos);
    for (k = 0; k < 5u; k++) adc_up(s_map[k].adc);
    for (k = 0; k < 5u; k++) adc_inj2(&s_map[k]);
    ADC5->IER |= ADC_IER_JEOSIE;
    NVIC_SetPriority(ADC5_IRQn, 0);                                       /* uu tien cao nhat */
    NVIC_EnableIRQ(ADC5_IRQn);
}

void hal_adc_read_fast(uint16_t *adc)
{
    uint32_t k;
    for (k = 0; k < (uint32_t)DCD_ADC_FAST_N; k++) adc[k] = 0u;
    for (k = 0; k < 5u; k++) {
        if (s_map[k].idx[0] != BRD_ADC_NONE) adc[s_map[k].idx[0]] = (uint16_t)s_map[k].adc->JDR1;
        if (s_map[k].idx[1] != BRD_ADC_NONE) adc[s_map[k].idx[1]] = (uint16_t)s_map[k].adc->JDR2;
    }
}

/* NTC: nhom regular (ADC va kenh theo BRD_NTC_MAP), kich mem, moi ms doc ket qua kenh truoc va khoi dong kenh ke.
 * Nhom injected (32 kHz) chen ngang nhom regular, khong mat mau. */
void hal_adc_ntc_poll(uint16_t *ntc)
{
    static const struct { ADC_TypeDef *adc; uint8_t ch; } map[4] = BRD_NTC_MAP;
    static uint32_t idx = 0u, started = 0u;
    ADC_TypeDef *adc = map[idx].adc;
    if (started && (adc->ISR & ADC_ISR_EOC)) {
        ntc[idx] = (uint16_t)adc->DR;
        idx = (idx + 1u) & 3u;
        started = 0u;
        adc = map[idx].adc;
    }
    if (!started && !(adc->CR & ADC_CR_ADSTART)) {
        adc->SQR1 = ((uint32_t)map[idx].ch << ADC_SQR1_SQ1_Pos);          /* L = 0: 1 lan chuyen doi */
        adc->CR |= ADC_CR_ADSTART;
        started = 1u;
    }
}
