/*
 * safety_io.c — đọc interlock/IMD/fuse từ GPIO (CLEAN-ROOM, Red-Blue).
 * EPO đã đọc ở safety.c (safety_hal). File này đọc THÊM: cửa tủ, cầu chì, IMD.
 * OV/OC/OT phần cứng: nối theo mạch của anh (để TODO).
 */
#include "safety_io.h"
#include "hw_config.h"
#include "gpio_util.h"

#ifdef __linux__
static int door_fd=-1, fuse_fd=-1, imd_fd=-1;

int safety_io_init(void){
    door_fd = gpio_request(HW_DOOR_PIN.chip, HW_DOOR_PIN.line, 0, 0);
    fuse_fd = gpio_request(HW_FUSE_PIN.chip, HW_FUSE_PIN.line, 0, 0);
    imd_fd  = gpio_request(HW_IMD_FAULT_PIN.chip, HW_IMD_FAULT_PIN.line, 0, 0);
    return 0;
}

void safety_io_read(safety_input_t *in){
    /* cửa tủ */
    if (door_fd >= 0){ int v = gpio_get(door_fd);
        in->door_open = HW_DOOR_OPEN_LOW ? (v==0) : (v==1); }
    /* cầu chì */
    if (fuse_fd >= 0){ int v = gpio_get(fuse_fd);
        in->fuse_ok = HW_FUSE_OK_HIGH ? (v==1) : (v==0); }
    else in->fuse_ok = true;
    /* IMD: nếu chỉ có tiếp điểm fault -> map ra kΩ thô (fault -> dưới ngưỡng trip) */
    if (imd_fd >= 0){ int v = gpio_get(imd_fd);
        bool fault = HW_IMD_FAULT_HIGH ? (v==1) : (v==0);
        in->imd_kohm = fault ? 50.0f : 1000.0f;   /* fault -> trip; OK -> tốt */
    } else {
        in->imd_kohm = -1.0f;   /* không lắp IMD -> supervisor bỏ qua */
    }
    /* TODO: IMD analog/Modbus đọc kΩ thật; OV/OC/OT phần cứng (nếu có chân) */
}
#else
int  safety_io_init(void){ return 0; }
void safety_io_read(safety_input_t *in){ in->fuse_ok=true; in->imd_kohm=-1.0f; }
#endif
