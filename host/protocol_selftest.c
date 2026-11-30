/* protocol_selftest.c — in khung (hex) để so với host_client.py (C == Python). */
#include <stdio.h>
#include "protocol.h"

static void dump(const uint8_t *b, uint16_t n)
{
    for (uint16_t i = 0; i < n; i++) printf("%02X ", b[i]);
    printf("\n");
}

int main(void)
{
    uint8_t buf[64];
    uint16_t len;
    uint8_t status[4] = { 1, 1, 0, 0 };   /* IDLE, epo=1, bms=0, fault=0 */

    rb_proto_build(RB_CMD_STATUS_REQ, 0, 0, 0, buf, sizeof(buf), &len);
    printf("STATUS_REQ: "); dump(buf, len);

    rb_proto_build(RB_CMD_STATUS_RSP, 0, status, 4, buf, sizeof(buf), &len);
    printf("STATUS_RSP: "); dump(buf, len);

    rb_proto_build(RB_CMD_START, 0, 0, 0, buf, sizeof(buf), &len);
    printf("START:      "); dump(buf, len);

    return 0;
}
