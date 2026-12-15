/* hal_clock.c - HSE 8 MHz -> PLL -> SYSCLK 170 MHz (che do boost), AHB = APB1 = APB2 = 170 MHz. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

void hal_clock_init(void)
{
    volatile uint32_t i;
    SCB->CPACR |= (0xFu << 20);                                  /* bat FPU (CP10, CP11) */
    RCC->APB1ENR1 |= RCC_APB1ENR1_PWREN;
    PWR->CR5 &= ~PWR_CR5_R1MODE;                                 /* Range 1 boost: can cho > 150 MHz */
    FLASH->ACR = (FLASH->ACR & ~FLASH_ACR_LATENCY) | FLASH_ACR_LATENCY_4WS | FLASH_ACR_PRFTEN;

    RCC->CR |= RCC_CR_HSEON;
    while (!(RCC->CR & RCC_CR_HSERDY)) { }
    /* 8 MHz / M(2) x N(85) / R(2) = 170 MHz */
    RCC->PLLCFGR = RCC_PLLCFGR_PLLSRC_HSE | ((2u - 1u) << RCC_PLLCFGR_PLLM_Pos) | (85u << RCC_PLLCFGR_PLLN_Pos) | RCC_PLLCFGR_PLLREN;
    RCC->CR |= RCC_CR_PLLON;
    while (!(RCC->CR & RCC_CR_PLLRDY)) { }
    /* len > 80 MHz: di qua AHB / 2 it nhat 1 us (RM0440) */
    RCC->CFGR = (RCC->CFGR & ~RCC_CFGR_HPRE) | RCC_CFGR_HPRE_DIV2;
    RCC->CFGR = (RCC->CFGR & ~RCC_CFGR_SW) | RCC_CFGR_SW_PLL;
    while ((RCC->CFGR & RCC_CFGR_SWS) != RCC_CFGR_SWS_PLL) { }
    for (i = 0; i < 200u; i++) { }
    RCC->CFGR &= ~RCC_CFGR_HPRE;
}
