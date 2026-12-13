/* hal.h - giao dien lop phan cung STM32G474 cho bo C.
 * !!! CHUA BIEN DICH CHO ARM, CHUA CHAY TREN CHIP. Viet theo tri nho ve RM0440 + ten thanh ghi CMSIS (stm32g474xx.h);
 * tung bit phai duoc doi chieu lai voi RM0440 va so do chan phai chot bang CubeMX (xem board_config.h). */
#ifndef HAL_H
#define HAL_H

#include <stdint.h>
#include "../core/afe_app.h"

void hal_clock_init(void);              /* HSE 8 MHz -> PLL 170 MHz */
void hal_io_init(void);                 /* GPIO, quat, IWDG */
void hal_io_write(uint32_t dout);       /* AFE_DO_* */
uint32_t hal_io_read(void);             /* AFE_DI_* */
uint32_t hal_addr_read(void);           /* DIP 0..15 */
void hal_fan_set(float duty);
float hal_fan_rpm(void);
void hal_fan_tach_isr(void);
void hal_wdg_start(void);
void hal_wdg_kick(void);

void hal_hrtim_init(void);
void hal_hrtim_start(void);
void hal_hrtim_write(const float duty[3], uint32_t enable);   /* goi trong ngat 32 kHz */
uint32_t hal_hrtim_fault_active(void);

void hal_adc_init(void);
void hal_adc_read_fast(uint16_t *adc);  /* 10 kenh theo AFE_ADC_* */
void hal_adc_ntc_poll(uint16_t *ntc);   /* goi moi ms: moi lan 1 kenh */

/* luu tham so + hieu chuan (hal_flash.c) */
uint32_t hal_flash_load(uint8_t *buf, uint32_t max);    /* tra so byte cua ban luu hop le moi nhat, 0 = khong co */
int hal_flash_store(const uint8_t *buf, uint32_t len);  /* 1 = ghi + doc lai dung */

void hal_can_init(uint32_t addr);
int hal_can_rx(afe_can_frame_t *f);     /* 1 = co ban tin */
int hal_can_tx(const afe_can_frame_t *f);

#endif
