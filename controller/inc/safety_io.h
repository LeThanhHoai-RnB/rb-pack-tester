/* safety_io.h — đọc tín hiệu an toàn từ phần cứng vào safety_input_t. CLEAN-ROOM (Red-Blue). */
#ifndef RB_SAFETY_IO_H
#define RB_SAFETY_IO_H
#include "safety_supervisor.h"
int  safety_io_init(void);              /* mở GPIO door/fuse/imd; 0 OK */
void safety_io_read(safety_input_t *in);/* điền door/fuse/imd/(ov/oc/ot nếu có) */
#endif
