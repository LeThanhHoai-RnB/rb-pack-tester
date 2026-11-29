/* hal_glue_pfc.h — nối pfc_control vào HAL STM32G4 (HRTIM 3 pha/ADC/relay). CLEAN-ROOM. */
#ifndef RB_HAL_GLUE_PFC_H
#define RB_HAL_GLUE_PFC_H
void pfc_glue_start(void);     /* precharge bus -> đóng relay lưới -> start điều khiển */
void pfc_glue_service(void);   /* giám sát + watchdog + báo controller */
#endif
