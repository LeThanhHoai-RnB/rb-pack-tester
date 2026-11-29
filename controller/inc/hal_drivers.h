/* hal_drivers.h — khởi tạo HAL phần cứng thật (Linux). CLEAN-ROOM (Red-Blue). */
#ifndef RB_HAL_DRIVERS_H
#define RB_HAL_DRIVERS_H
#include "control_hal.h"
const relay_hal_t  *relay_ctrl_init(void);   /* relay_ctrl.c  */
const power_hal_t  *power_ctrl_init(void);   /* power_ctrl.c  */
const safety_hal_t *safety_init(void);       /* safety.c      */
#endif
