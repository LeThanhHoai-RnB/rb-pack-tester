/* hal_io.c - GPIO (cuon day contactor, tiep diem phu, DIP dia chi), quat (TIM3_CH1 25 kHz + dem xung toc do), IWDG,
 * xung nuoi watchdog ngoai (N6). Bang chan + muc tich cuc o board_config.h. Chua co bo mach nao chay ma nay. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

typedef struct { GPIO_TypeDef *port; uint8_t pin; } pin_t;
static const pin_t s_do[BRD_DO_N] = BRD_DO_PINS;
static const pin_t s_di[BRD_DI_N] = BRD_DI_PINS;
static const pin_t s_dip[4] = BRD_DIP_PINS;
static const pin_t s_wdg = BRD_WDG_PIN;
static volatile uint32_t s_tach;

static void pin_mode(GPIO_TypeDef *g, uint32_t pin, uint32_t mode)       /* 0 vao, 1 ra, 2 AF, 3 analog */
{
    g->MODER = (g->MODER & ~(3u << (2u * pin))) | (mode << (2u * pin));
}
static void pin_af(GPIO_TypeDef *g, uint32_t pin, uint32_t af)
{
    pin_mode(g, pin, 2u);
    g->AFR[pin >> 3] = (g->AFR[pin >> 3] & ~(0xFu << (4u * (pin & 7u)))) | (af << (4u * (pin & 7u)));
}
static void pin_pull(GPIO_TypeDef *g, uint32_t pin, uint32_t pupd)       /* 1 keo len, 2 keo xuong */
{
    g->PUPDR = (g->PUPDR & ~(3u << (2u * pin))) | (pupd << (2u * pin));
}

void hal_io_init(void)
{
    uint32_t k;
    RCC->AHB2ENR |= RCC_AHB2ENR_GPIOAEN | RCC_AHB2ENR_GPIOBEN | RCC_AHB2ENR_GPIOCEN | RCC_AHB2ENR_GPIODEN | RCC_AHB2ENR_GPIOEEN;
    RCC->APB1ENR1 |= RCC_APB1ENR1_TIM3EN;
    RCC->APB2ENR |= RCC_APB2ENR_SYSCFGEN;

    hal_io_write(0u);                                                              /* muc khong tich cuc truoc khi thanh ngo ra */
    for (k = 0; k < BRD_DO_N; k++) if (s_do[k].port) pin_mode(s_do[k].port, s_do[k].pin, 1u);
    /* ngo vao: keo xuong. Tin hieu tich cuc cao (EPO_OK, tiep diem phu, ILOCK_OK): dut day = khong tich cuc = an toan.
     * Tin hieu loi tich cuc thap (OC / OV / DRV_FLT#): dut day = doc thap = BAO LOI. */
    for (k = 0; k < BRD_DI_N; k++) { pin_mode(s_di[k].port, s_di[k].pin, 0u); pin_pull(s_di[k].port, s_di[k].pin, 2u); }
    for (k = 0; k < 4u; k++) { pin_mode(s_dip[k].port, s_dip[k].pin, 0u); pin_pull(s_dip[k].port, s_dip[k].pin, 1u); }
    s_wdg.port->BSRR = 1u << (s_wdg.pin + 16u); pin_mode(s_wdg.port, s_wdg.pin, 1u);

    /* HRTIM (AF13): Timer A = PA8 / PA9, Timer B = PA10 / PA11, Timer C = PB12 / PB13, Timer D = PB14 / PB15; FLT1 = PA12 */
    {
        static const uint8_t tim[4] = BRD_HRTIM_LEG_TIM;
        for (k = 0; k < BRD_N_LEG; k++) {
            GPIO_TypeDef *g = (tim[k] < 2u) ? GPIOA : GPIOB;
            uint32_t p0 = (tim[k] < 2u) ? 8u + 2u * tim[k] : 12u + 2u * (tim[k] - 2u);
            pin_af(g, p0, 13u); pin_af(g, p0 + 1u, 13u);
        }
    }
    pin_af(GPIOA, BRD_FLT_IN_PIN, 13u); pin_pull(GPIOA, BRD_FLT_IN_PIN, 2u);       /* dut day = dang cat */
    /* FDCAN1: PD0 RX, PD1 TX: AF9 */
    pin_af(GPIOD, 0u, 9u); pin_af(GPIOD, 1u, 9u);

    /* quat: TIM3_CH1 tren PB4 (AF2), 25 kHz */
    pin_af(GPIOB, 4u, 2u);
    TIM3->PSC = 0u; TIM3->ARR = BRD_SYSCLK_HZ / 25000u - 1u; TIM3->CCR1 = 0u;
    TIM3->CCMR1 = TIM_CCMR1_OC1M_2 | TIM_CCMR1_OC1M_1 | TIM_CCMR1_OC1PE;
    TIM3->CCER = TIM_CCER_CC1E;
    TIM3->CR1 = TIM_CR1_ARPE | TIM_CR1_CEN;

    /* toc do quat: PB5 -> EXTI5, suon len */
    pin_mode(GPIOB, BRD_FAN_TACH_PIN, 0u); pin_pull(GPIOB, BRD_FAN_TACH_PIN, 1u);
    SYSCFG->EXTICR[BRD_FAN_TACH_PIN >> 2] = (SYSCFG->EXTICR[BRD_FAN_TACH_PIN >> 2] & ~(0xFu << (4u * (BRD_FAN_TACH_PIN & 3u))))
                                          | (1u << (4u * (BRD_FAN_TACH_PIN & 3u)));          /* cong B */
    EXTI->RTSR1 |= 1u << BRD_FAN_TACH_PIN;
    EXTI->IMR1 |= 1u << BRD_FAN_TACH_PIN;
    NVIC_SetPriority(EXTI9_5_IRQn, 3);
    NVIC_EnableIRQ(EXTI9_5_IRQn);
}

void EXTI9_5_IRQHandler(void)
{
    if (EXTI->PR1 & (1u << BRD_FAN_TACH_PIN)) { EXTI->PR1 = 1u << BRD_FAN_TACH_PIN; s_tach++; }
}

void hal_io_write(uint32_t dout)
{
    uint32_t k;
    dout ^= BRD_DO_INVERT;
    for (k = 0; k < BRD_DO_N; k++)
        if (s_do[k].port) s_do[k].port->BSRR = (dout & (1u << k)) ? (1u << s_do[k].pin) : (1u << (s_do[k].pin + 16u));
}

uint32_t hal_io_read(void)
{
    uint32_t k, v = 0u;
    for (k = 0; k < BRD_DI_N; k++) if (s_di[k].port->IDR & (1u << s_di[k].pin)) v |= 1u << k;
    return v ^ BRD_DI_INVERT;
}

uint32_t hal_addr_read(void)
{
    uint32_t k, v = 0u;
    for (k = 0; k < 4u; k++) if (!(s_dip[k].port->IDR & (1u << s_dip[k].pin))) v |= 1u << k;
    return v;
}

void hal_fan_set(float duty)
{
    if (duty < 0.0f) duty = 0.0f;
    if (duty > 1.0f) duty = 1.0f;
    TIM3->CCR1 = (uint32_t)(duty * (float)(TIM3->ARR + 1u));
}

float hal_fan_rpm(void)
{
    static uint32_t ms = 0u, last = 0u;
    static float rpm = 0.0f;
    if (++ms >= 500u) {
        uint32_t n = s_tach, d = n - last;
        last = n; ms = 0u;
        rpm = (float)d * (120.0f / (float)BRD_FAN_PPR);          /* xung trong 0.5 s -> vong / phut */
    }
    return rpm;
}

void hal_wdg_start(void)
{
    IWDG->KR = 0xCCCCu;
    IWDG->KR = 0x5555u;
    IWDG->PR = 0u;                  /* LSI 32 kHz / 4 = 8 kHz */
    IWDG->RLR = 80u;                /* ~10 ms */
    while (IWDG->SR) { }
    IWDG->KR = 0xAAAAu;
}

void hal_wdg_kick(void)
{
    IWDG->KR = 0xAAAAu;
    s_wdg.port->ODR ^= 1u << s_wdg.pin;          /* watchdog ngoai nhan xung 500 Hz; dung yen -> khoa driver */
}
