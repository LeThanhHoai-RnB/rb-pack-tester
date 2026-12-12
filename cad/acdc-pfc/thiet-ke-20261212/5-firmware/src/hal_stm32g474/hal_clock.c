/* hal_clock.c - CHUA BIEN DICH. HSE 8 MHz -> PLL (M = 2, N = 85, R = 2) -> SYSCLK 170 MHz, dai dien ap 1 che do boost. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

void hal_clock_init(void)
{
    RCC->APB1ENR1 |= RCC_APB1ENR1_PWREN;
    PWR->CR5 &= ~PWR_CR5_R1MODE;                         /* boost: bat buoc khi > 150 MHz */

    RCC->CR |= RCC_CR_HSEON;
    while (!(RCC->CR & RCC_CR_HSERDY)) { }

    FLASH->ACR = (FLASH->ACR & ~FLASH_ACR_LATENCY) | FLASH_ACR_LATENCY_4WS | FLASH_ACR_PRFTEN;

    RCC->PLLCFGR = RCC_PLLCFGR_PLLSRC_HSE
                 | ((BRD_PLL_M - 1u) << RCC_PLLCFGR_PLLM_Pos)
                 | (BRD_PLL_N << RCC_PLLCFGR_PLLN_Pos)
                 | RCC_PLLCFGR_PLLREN;                  /* PLLR = 00 -> chia 2 */
    RCC->CR |= RCC_CR_PLLON;
    while (!(RCC->CR & RCC_CR_PLLRDY)) { }

    /* RM0440: khi len > 80 MHz phai qua buoc trung gian AHB/2 it nhat 1 us */
    RCC->CFGR = (RCC->CFGR & ~RCC_CFGR_HPRE) | RCC_CFGR_HPRE_DIV2;
    RCC->CFGR = (RCC->CFGR & ~RCC_CFGR_SW) | RCC_CFGR_SW_PLL;
    while ((RCC->CFGR & RCC_CFGR_SWS) != RCC_CFGR_SWS_PLL) { }
    { volatile uint32_t i; for (i = 0; i < 200u; i++) { } }
    RCC->CFGR = (RCC->CFGR & ~RCC_CFGR_HPRE) | RCC_CFGR_HPRE_DIV1;

    /* nguon xung ADC = SYSCLK, FDCAN = PCLK1 */
    RCC->CCIPR = (RCC->CCIPR & ~(RCC_CCIPR_ADC12SEL | RCC_CCIPR_ADC345SEL | RCC_CCIPR_FDCANSEL))
               | RCC_CCIPR_ADC12SEL_1 | RCC_CCIPR_ADC345SEL_1 | RCC_CCIPR_FDCANSEL_1;
    SystemCoreClock = BRD_SYSCLK_HZ;
}
