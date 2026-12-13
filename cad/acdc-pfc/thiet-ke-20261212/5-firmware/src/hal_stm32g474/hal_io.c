/* hal_io.c - CHUA BIEN DICH. GPIO (contactor, tiep diem phu, EPO, DIP, LED, xung xoa loi), quat, watchdog.
 * So do chan TAM - xem board_config.h. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

static void pin_mode(GPIO_TypeDef *g, uint32_t pin, uint32_t mode)       /* 0 vao, 1 ra, 2 AF, 3 analog */
{
    g->MODER = (g->MODER & ~(3u << (2u * pin))) | (mode << (2u * pin));
}
static void pin_af(GPIO_TypeDef *g, uint32_t pin, uint32_t af)
{
    pin_mode(g, pin, 2u);
    g->AFR[pin >> 3] = (g->AFR[pin >> 3] & ~(0xFu << (4u * (pin & 7u)))) | (af << (4u * (pin & 7u)));
    g->OSPEEDR |= (2u << (2u * pin));
}
static void pin_pull(GPIO_TypeDef *g, uint32_t pin, uint32_t pull)       /* 1 keo len, 2 keo xuong */
{
    g->PUPDR = (g->PUPDR & ~(3u << (2u * pin))) | (pull << (2u * pin));
}

static volatile uint32_t s_tach_edges;

void hal_io_init(void)
{
    uint32_t i;
    RCC->AHB2ENR |= RCC_AHB2ENR_GPIOAEN | RCC_AHB2ENR_GPIOBEN | RCC_AHB2ENR_GPIOCEN | RCC_AHB2ENR_GPIODEN | RCC_AHB2ENR_GPIOEEN;

    /* ngo ra contactor: dat muc 0 TRUOC khi chuyen sang che do ra (khong de cuon day nhay luc reset) */
    BRD_PORT_K->BSRR = (0x3Fu << (BRD_PIN_K1_CMD + 16u));
    for (i = 0; i < 6u; i++) pin_mode(BRD_PORT_K, BRD_PIN_K1_CMD + i, 1u);
    /* FLT_RST#, DRV_RST#: nghi = muc cao */
    BRD_PORT_CTL->BSRR = (1u << BRD_PIN_FLT_RST_N) | (1u << BRD_PIN_DRV_RST_N);
    pin_mode(BRD_PORT_CTL, BRD_PIN_FLT_RST_N, 1u); pin_mode(BRD_PORT_CTL, BRD_PIN_DRV_RST_N, 1u);
    pin_mode(BRD_PORT_LED, BRD_PIN_LED_RUN, 1u); pin_mode(BRD_PORT_LED, BRD_PIN_LED_FLT, 1u);

    /* ngo vao */
    pin_mode(BRD_PORT_IN, BRD_PIN_EPO_OK, 0u); pin_mode(BRD_PORT_IN, BRD_PIN_K1_AUX, 0u);
    pin_mode(BRD_PORT_IN, BRD_PIN_K3_AUX, 0u); pin_mode(BRD_PORT_IN, BRD_PIN_K4_AUX, 0u);
    { uint32_t i; for (i = BRD_PIN_OC_FLT_N; i <= BRD_PIN_FAULT_LATCHED; i++) pin_mode(BRD_PORT_FLT, i, 0u); }   /* PD2..PD7: vao */
    for (i = 0; i < 4u; i++) { pin_mode(BRD_PORT_ADDR, BRD_PIN_ADDR0 + i, 0u); pin_pull(BRD_PORT_ADDR, BRD_PIN_ADDR0 + i, 1u); }

    /* HRTIM: 12 ngo ra + FLT1 [TAM] */
    pin_af(GPIOA, 8u, 13u); pin_af(GPIOA, 9u, 13u); pin_af(GPIOA, 10u, 13u); pin_af(GPIOA, 11u, 13u);
    pin_af(GPIOB, 12u, 13u); pin_af(GPIOB, 13u, 13u); pin_af(GPIOB, 14u, 13u); pin_af(GPIOB, 15u, 13u);
    pin_af(GPIOC, 8u, 3u); pin_af(GPIOC, 9u, 3u); pin_af(GPIOC, 6u, 13u); pin_af(GPIOC, 7u, 13u);
    pin_af(GPIOA, 12u, 13u);
    /* FDCAN1 [TAM] PD0 RX, PD1 TX */
    pin_af(GPIOD, 0u, 9u); pin_af(GPIOD, 1u, 9u);
    /* chan analog: mac dinh sau reset da la analog (MODER = 11) */

    /* quat: TIM3_CH1 [TAM] PB4 AF2, PWM 25 kHz */
    RCC->APB1ENR1 |= RCC_APB1ENR1_TIM3EN;
    pin_af(GPIOB, 4u, 2u);
    TIM3->PSC = 0u;
    TIM3->ARR = BRD_SYSCLK_HZ / BRD_FAN_PWM_HZ - 1u;
    TIM3->CCR1 = 0u;
    TIM3->CCMR1 = (6u << TIM_CCMR1_OC1M_Pos) | TIM_CCMR1_OC1PE;
    TIM3->CCER = TIM_CCER_CC1E;
    TIM3->CR1 = TIM_CR1_ARPE | TIM_CR1_CEN;
    s_tach_edges = 0u;
    /* FAN_TACH = PB5: cau hinh ngat ngoai (EXTI5) hoac bat xung TIM3_CH2 goi hal_fan_tach_isr - chua viet */
}

void hal_io_write(uint32_t dout)
{
    uint32_t set = 0u, clr = 0u, i;
    for (i = 0; i < 6u; i++) {
        if (dout & (1u << i)) set |= 1u << (BRD_PIN_K1_CMD + i); else clr |= 1u << (BRD_PIN_K1_CMD + i);
    }
    BRD_PORT_K->BSRR = set | (clr << 16);
    /* cac duong xoa loi tich cuc muc thap */
    BRD_PORT_CTL->BSRR = (dout & AFE_DO_FLT_RST) ? (1u << (BRD_PIN_FLT_RST_N + 16u)) : (1u << BRD_PIN_FLT_RST_N);
    BRD_PORT_CTL->BSRR = (dout & AFE_DO_DRV_RST) ? (1u << (BRD_PIN_DRV_RST_N + 16u)) : (1u << BRD_PIN_DRV_RST_N);
    BRD_PORT_LED->BSRR = (dout & AFE_DO_LED_RUN) ? (1u << BRD_PIN_LED_RUN) : (1u << (BRD_PIN_LED_RUN + 16u));
    BRD_PORT_LED->BSRR = (dout & AFE_DO_LED_FLT) ? (1u << BRD_PIN_LED_FLT) : (1u << (BRD_PIN_LED_FLT + 16u));
}

uint32_t hal_io_read(void)
{
    uint32_t idr = BRD_PORT_IN->IDR, d = 0u;
    if (idr & (1u << BRD_PIN_EPO_OK)) d |= AFE_DI_EPO_OK;
    /* K1_AUX: 3 tiep diem phu THUONG DONG noi tiep tu +24 V. Chan cao = ca 3 tiep diem chinh MO; thap = it nhat mot ro-le dong
     * (hoac dinh, hoac dut day). Dao muc o day: AFE_DI_K1_AUX = 1 nghia la "K1 khong mo het". */
    if (!(idr & (1u << BRD_PIN_K1_AUX))) d |= AFE_DI_K1_AUX;
    if (idr & (1u << BRD_PIN_K3_AUX)) d |= AFE_DI_K3_AUX;
    if (idr & (1u << BRD_PIN_K4_AUX)) d |= AFE_DI_K4_AUX;
    idr = BRD_PORT_FLT->IDR;                                          /* muc thap = loi -> dao thanh 1 = dang bao loi */
    if (!(idr & (1u << BRD_PIN_OC_FLT_N)))    d |= AFE_DI_OC_FLT;
    if (!(idr & (1u << BRD_PIN_OV_FLT_N)))    d |= AFE_DI_OV_FLT;
    if (!(idr & (1u << BRD_PIN_DRV_FLT_A_N))) d |= AFE_DI_DRV_A;
    if (!(idr & (1u << BRD_PIN_DRV_FLT_B_N))) d |= AFE_DI_DRV_B;
    if (!(idr & (1u << BRD_PIN_DRV_FLT_C_N))) d |= AFE_DI_DRV_C;
    if (idr & (1u << BRD_PIN_FAULT_LATCHED))  d |= AFE_DI_LATCHED;
    return d;
}

uint32_t hal_addr_read(void)
{
    return (~(BRD_PORT_ADDR->IDR >> BRD_PIN_ADDR0)) & 0x0Fu;         /* cong tac ON keo xuong GND -> dao bit */
}

void hal_fan_set(float duty)
{
    if (duty < 0.0f) duty = 0.0f;
    if (duty > 1.0f) duty = 1.0f;
    TIM3->CCR1 = (uint32_t)(duty * (float)(TIM3->ARR + 1u));
}

void hal_fan_tach_isr(void) { s_tach_edges++; }

/* goi moi 1 ms; cap nhat moi 1 s */
float hal_fan_rpm(void)
{
    static uint32_t ms = 0u, last = 0u;
    static float rpm = 0.0f;
    if (++ms >= 1000u) {
        uint32_t e = s_tach_edges;
        rpm = (float)(e - last) * 60.0f / (float)BRD_FAN_PULSES_PER_REV;
        last = e; ms = 0u;
    }
    return rpm;
}

void hal_wdg_start(void)
{
    IWDG->KR = 0xCCCCu;                 /* khoi dong (bat LSI) */
    IWDG->KR = 0x5555u;                 /* mo khoa ghi */
    IWDG->PR = BRD_IWDG_PRESC;
    IWDG->RLR = BRD_IWDG_RELOAD;
    while (IWDG->SR) { }
    IWDG->KR = 0xAAAAu;
}

void hal_wdg_kick(void) { IWDG->KR = 0xAAAAu; }
