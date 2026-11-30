#include "server.h"
#include "log.h"

#include <sys/socket.h>
#include <netinet/in.h>
#include <arpa/inet.h>
#include <unistd.h>
#include <fcntl.h>
#include <errno.h>
#include <string.h>

static int s_listen_fd = -1;
static int s_client_fd = -1;

int rb_server_init(uint16_t port)
{
    int one = 1;
    struct sockaddr_in addr;

    s_listen_fd = socket(AF_INET, SOCK_STREAM, 0);
    if (s_listen_fd < 0) { RB_LOG_ERROR("socket: %s", strerror(errno)); return -1; }

    setsockopt(s_listen_fd, SOL_SOCKET, SO_REUSEADDR, &one, sizeof(one));

    memset(&addr, 0, sizeof(addr));
    addr.sin_family      = AF_INET;
    addr.sin_addr.s_addr = htonl(INADDR_ANY);
    addr.sin_port        = htons(port);

    if (bind(s_listen_fd, (struct sockaddr *)&addr, sizeof(addr)) < 0) {
        RB_LOG_ERROR("bind: %s", strerror(errno)); return -1;
    }
    if (listen(s_listen_fd, 1) < 0) {
        RB_LOG_ERROR("listen: %s", strerror(errno)); return -1;
    }
    fcntl(s_listen_fd, F_SETFL, O_NONBLOCK);

    RB_LOG_INFO("server listening on port %u", port);
    return 0;
}

int rb_server_poll(rb_proto_frame_t *cmd)
{
    static uint8_t  rxbuf[RB_PROTO_HDR_LEN + RB_PROTO_MAX_PAYLOAD + 2];
    static uint16_t rxlen = 0;
    ssize_t n;

    if (s_client_fd < 0) {
        s_client_fd = accept(s_listen_fd, NULL, NULL);
        if (s_client_fd < 0) return 0;   /* chưa có client (EAGAIN) */
        fcntl(s_client_fd, F_SETFL, O_NONBLOCK);
        RB_LOG_INFO("host connected");
        rxlen = 0;
    }

    n = recv(s_client_fd, rxbuf + rxlen, sizeof(rxbuf) - rxlen, 0);
    if (n <= 0) {
        if (n < 0 && (errno == EAGAIN || errno == EWOULDBLOCK)) return 0;
        close(s_client_fd);
        s_client_fd = -1;
        rxlen = 0;
        RB_LOG_WARN("host disconnected");
        return 0;
    }
    rxlen += (uint16_t)n;

    if (rb_proto_parse(rxbuf, rxlen, cmd) == 0) {
        rxlen = 0;   /* D1: 1 lệnh = 1 khung; reset buffer */
        return 1;
    }
    return 0;
}

int rb_server_send(const uint8_t *buf, uint16_t len)
{
    ssize_t n;
    if (s_client_fd < 0) return -1;
    n = send(s_client_fd, buf, len, 0);
    return (n == (ssize_t)len) ? 0 : -1;
}

void rb_server_close(void)
{
    if (s_client_fd >= 0) close(s_client_fd);
    if (s_listen_fd >= 0) close(s_listen_fd);
    s_client_fd = -1;
    s_listen_fd = -1;
}
