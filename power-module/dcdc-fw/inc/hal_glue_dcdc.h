/* hal_glue_dcdc.h — nối control_loop vào HAL STM32G4 (HRTIM/ADC/CAN). CLEAN-ROOM (Red-Blue). */
#ifndef RB_HAL_GLUE_DCDC_H
#define RB_HAL_GLUE_DCDC_H
void dcdc_glue_start(void);     /* sau MX_*_Init, trước while(1): init loop + start HRTIM/ADC/CAN */
void dcdc_glue_service(void);   /* trong while(1): gửi đo về controller định kỳ + watchdog */
#endif
