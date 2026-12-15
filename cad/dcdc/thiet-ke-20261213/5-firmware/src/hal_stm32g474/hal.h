/* hal.h - giao dien lop phan cung STM32G474 cho bo dieu khien kenh DC/DC.
 * !!! DA BIEN DICH THU cho Cortex-M4F (test/build_arm.py), CHUA lien ket, CHUA chay tren chip.
 * Viet theo ten thanh ghi CMSIS (stm32g474xx.h); tung bit phai doi chieu lai voi RM0440, chan chot bang CubeMX. */
#ifndef HAL_H
#define HAL_H

#include <stdint.h>
#include "../core/dcd_app.h"

void hal_clock_init(void);              /* HSE 8 MHz -> PLL 170 MHz */
void hal_io_init(void);                 /* GPIO (moi cuon day o muc 0), quat, do toc do quat */
void hal_io_write(uint32_t dout);       /* DCD_DO_* */
uint32_t hal_io_read(void);             /* DCD_DI_* */
uint32_t hal_addr_read(void);           /* DIP 0..15 */
void hal_fan_set(float duty);
float hal_fan_rpm(void);                /* goi moi ms */
void hal_wdg_start(void);               /* IWDG ~10 ms */
void hal_wdg_kick(void);                /* IWDG + dao chan nuoi watchdog ngoai */

void hal_hrtim_init(void);              /* ngo ra bi cam */
void hal_hrtim_start(void);
void hal_hrtim_write(const float *duty, uint32_t enable);     /* goi trong ngat 32 kHz */
uint32_t hal_hrtim_fault_active(void);
void hal_hrtim_fault_enable_comp(void); /* them FLT4 + FLT6 (bo so sanh ap ra) vao moi timer */

void hal_comp_init(void);               /* COMP1 / COMP2 + DAC3 -> FLT4 / FLT6; goi sau hal_hrtim_init() */
void hal_comp_set(float vo_trip);       /* V moi nua tu ra; 0 = tat */
uint32_t hal_comp_tripped(void);
void hal_comp_clear(void);

void hal_adc_init(void);
void hal_adc_read_fast(uint16_t *adc);  /* 11 kenh theo DCD_ADC_*; kenh khong lap = 0 */
void hal_adc_ntc_poll(uint16_t *ntc);   /* goi moi ms: moi lan 1 kenh */

void hal_can_init(void);
int hal_can_rx(dcd_can_frame_t *f);     /* 1 = co ban tin */
int hal_can_tx(const dcd_can_frame_t *f);

#endif
