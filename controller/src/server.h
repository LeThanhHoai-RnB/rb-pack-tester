#ifndef RB_SERVER_H
#define RB_SERVER_H
/* TCP server host <-> controller (non-blocking, 1 client). */
#include <stdint.h>
#include "protocol.h"

int  rb_server_init(uint16_t port);            /* socket + bind + listen */
int  rb_server_poll(rb_proto_frame_t *cmd);    /* nhận lệnh (1 = có khung hợp lệ) */
int  rb_server_send(const uint8_t *buf, uint16_t len);  /* gửi phản hồi */
void rb_server_close(void);

#endif /* RB_SERVER_H */
