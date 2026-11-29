/*
 * host_server.c — Server TCP controller<->host. CLEAN-ROOM (Red-Blue).
 * Phần wire_parse_profile() là OS-free (compile mọi nền). Phần socket chỉ Linux.
 */
#include "host_server.h"
#include <string.h>

/* đọc LE an toàn (không phụ thuộc alignment/endian máy) */
static uint16_t rd_u16(const uint8_t *p){ return (uint16_t)(p[0] | (p[1]<<8)); }
static uint32_t rd_u32(const uint8_t *p){ return (uint32_t)(p[0] | (p[1]<<8) | (p[2]<<16) | ((uint32_t)p[3]<<24)); }
static int16_t  rd_i16(const uint8_t *p){ return (int16_t)rd_u16(p); }
static float    rd_f32(const uint8_t *p){ uint32_t u = rd_u32(p); float f; memcpy(&f,&u,4); return f; }

int wire_parse_profile(const uint8_t *payload, int len, int *ch,
                       test_step_t *steps, int max_steps)
{
    if (len < 2) return -1;
    *ch = payload[0];
    int n = payload[1];
    if (n > max_steps) return -1;
    if (len < 2 + n * WIRE_STEP_SIZE) return -1;
    const uint8_t *p = payload + 2;
    for (int i = 0; i < n; i++, p += WIRE_STEP_SIZE) {
        steps[i].type        = (step_type_t)p[0];
        steps[i].target      = rd_f32(p + 1);
        steps[i].v_cutoff    = rd_f32(p + 5);
        steps[i].i_cutoff    = rd_f32(p + 9);
        steps[i].duration_ms = rd_u32(p + 13);
        steps[i].loop_to     = rd_i16(p + 17);
        steps[i].loop_count  = rd_i16(p + 19);
    }
    return n;
}

/* ================= Linux socket ================= */
#ifdef __linux__
#include <stdio.h>
#include <stdlib.h>
#include <fcntl.h>
#include <unistd.h>
#include <errno.h>
#include <sys/socket.h>
#include <netinet/in.h>
#include <netinet/tcp.h>
#include <arpa/inet.h>
#include <poll.h>

#define MAX_CLIENTS 4
#define RXBUF 4096
static int   cli_fd[MAX_CLIENTS];
static uint8_t cli_buf[MAX_CLIENTS][RXBUF];
static int   cli_len[MAX_CLIENTS];

static void set_nonblock(int fd){ int fl=fcntl(fd,F_GETFL,0); fcntl(fd,F_SETFL,fl|O_NONBLOCK); }

int host_server_init(int port)
{
    for (int i=0;i<MAX_CLIENTS;i++){ cli_fd[i]=-1; cli_len[i]=0; }
    int s = socket(AF_INET, SOCK_STREAM, 0);
    if (s < 0) return -1;
    int on = 1; setsockopt(s, SOL_SOCKET, SO_REUSEADDR, &on, sizeof(on));
    struct sockaddr_in a; memset(&a,0,sizeof(a));
    a.sin_family=AF_INET; a.sin_addr.s_addr=INADDR_ANY; a.sin_port=htons((uint16_t)port);
    if (bind(s,(struct sockaddr*)&a,sizeof(a))<0 || listen(s,4)<0){ close(s); return -1; }
    set_nonblock(s);
    printf("host_server: listen %d\n", port);
    return s;
}

static void add_client(int fd){
    for (int i=0;i<MAX_CLIENTS;i++) if (cli_fd[i]<0){ cli_fd[i]=fd; cli_len[i]=0; return; }
    close(fd); /* đầy */
}
static void drop_client(int i){ if (cli_fd[i]>=0){ close(cli_fd[i]); cli_fd[i]=-1; cli_len[i]=0; } }

static void dispatch(int i, const host_cmd_cb_t *cb)
{
    /* xử lý mọi khung đủ trong buffer client i */
    uint8_t *b = cli_buf[i];
    int off = 0;
    while (cli_len[i] - off >= (int)sizeof(host_hdr_t)) {
        uint16_t magic = rd_u16(b+off);
        if (magic != HOST_MAGIC){ drop_client(i); return; }
        uint8_t  ver = b[off+2]; uint8_t type = b[off+3];
        uint16_t ln  = rd_u16(b+off+4);
        if (ver != HOST_VER){ drop_client(i); return; }
        int need = (int)sizeof(host_hdr_t) + ln;
        if (cli_len[i] - off < need) break;             /* chờ thêm */
        const uint8_t *pl = b + off + sizeof(host_hdr_t);
        if (type == HT_LOAD_PROFILE) {
            static test_step_t tmp[64]; int ch;
            int n = wire_parse_profile(pl, ln, &ch, tmp, 64);
            if (n >= 0 && cb && cb->on_load) cb->on_load(ch, tmp, n, cb->user);
        } else if (type == HT_START && ln >= 1) {
            if (cb && cb->on_start) cb->on_start(pl[0], cb->user);
        } else if (type == HT_STOP && ln >= 1) {
            if (cb && cb->on_stop) cb->on_stop(pl[0], cb->user);
        } /* HT_PING: bỏ qua */
        off += need;
    }
    if (off > 0){ memmove(b, b+off, cli_len[i]-off); cli_len[i] -= off; }
}

void host_server_poll(int srv, const host_cmd_cb_t *cb)
{
    /* accept mới */
    for (;;) {
        int c = accept(srv, NULL, NULL);
        if (c < 0) break;
        set_nonblock(c);
        int on=1; setsockopt(c, IPPROTO_TCP, TCP_NODELAY, &on, sizeof(on));
        add_client(c);
    }
    /* đọc từng client */
    for (int i=0;i<MAX_CLIENTS;i++){
        if (cli_fd[i]<0) continue;
        for (;;) {
            int space = RXBUF - cli_len[i];
            if (space <= 0){ drop_client(i); break; }
            int r = (int)recv(cli_fd[i], cli_buf[i]+cli_len[i], space, 0);
            if (r > 0){ cli_len[i]+=r; dispatch(i, cb); if (cli_fd[i]<0) break; }
            else if (r == 0){ drop_client(i); break; }
            else { if (errno==EAGAIN||errno==EWOULDBLOCK) break; drop_client(i); break; }
        }
    }
}

void host_server_broadcast(const tele_rec_t *recs, int n)
{
    uint8_t frame[sizeof(host_hdr_t) + 64*sizeof(tele_rec_t)];
    if (n > 64) n = 64;
    uint16_t ln = (uint16_t)(n * sizeof(tele_rec_t));
    /* header LE */
    frame[0]=HOST_MAGIC&0xFF; frame[1]=HOST_MAGIC>>8; frame[2]=HOST_VER; frame[3]=HT_TELEMETRY;
    frame[4]=ln&0xFF; frame[5]=ln>>8;
    memcpy(frame+sizeof(host_hdr_t), recs, ln);
    int total = (int)sizeof(host_hdr_t) + ln;
    for (int i=0;i<MAX_CLIENTS;i++){
        if (cli_fd[i]<0) continue;
        ssize_t w = send(cli_fd[i], frame, total, MSG_NOSIGNAL);
        if (w < 0 && errno!=EAGAIN && errno!=EWOULDBLOCK) drop_client(i);
    }
}

void host_server_close(int srv){
    for (int i=0;i<MAX_CLIENTS;i++) drop_client(i);
    if (srv>=0) close(srv);
}
#endif /* __linux__ */
