/*
 * host_server.h — Server TCP controller<->host (CLEAN-ROOM, Red-Blue).
 * Tách parse wire (OS-free) khỏi socket (Linux) để test được.
 */
#ifndef RB_HOST_SERVER_H
#define RB_HOST_SERVER_H
#include <stdint.h>
#include "step_engine.h"
#include "host_proto.h"

#define WIRE_STEP_SIZE 21   /* type u8 + 3 float + u32 + 2 int16 */

/* --- OS-free: parse payload HT_LOAD_PROFILE -> ch + steps[] ---
 * trả số step (>=0), -1 nếu payload hỏng. */
int wire_parse_profile(const uint8_t *payload, int len, int *ch,
                       test_step_t *steps, int max_steps);

/* --- Linux socket --- */
typedef struct {
    void (*on_load)(int ch, const test_step_t *steps, int nsteps, void *user);
    void (*on_start)(int ch, void *user);
    void (*on_stop)(int ch, void *user);
    void *user;
} host_cmd_cb_t;

int  host_server_init(int port);                 /* listen fd, <0 lỗi */
void host_server_poll(int srv, const host_cmd_cb_t *cb);          /* non-blocking */
void host_server_broadcast(const tele_rec_t *recs, int n);         /* -> mọi client */
void host_server_close(int srv);

#endif /* RB_HOST_SERVER_H */
