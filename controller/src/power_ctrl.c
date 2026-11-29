/*
 * power_ctrl.c — Điều khiển bộ nguồn (CLEAN-ROOM, Red-Blue). Hiện thực power_hal_t.
 *   AC/DC : Modbus-RTU qua RS485 (termios serial)
 *   DC/DC : SocketCAN (gửi setpoint, nhận đo về, cache)
 * Thanh ghi / CAN-ID / hệ số ở hw_config.h — ĐIỀN theo module của anh.
 */
#include "control_hal.h"
#include "hw_config.h"
#include <stdio.h>
#include <string.h>

#ifdef __linux__
#include <fcntl.h>
#include <unistd.h>
#include <termios.h>
#include <sys/socket.h>
#include <sys/ioctl.h>
#include <net/if.h>
#include <linux/can.h>
#include <linux/can/raw.h>

static int ser_fd = -1;        /* RS485 AC/DC */
static int can_fd = -1;        /* DC/DC */
static float dcdc_v[HW_NUM_CHAN], dcdc_i[HW_NUM_CHAN];  /* cache đo DC/DC */

/* ---------- Modbus RTU ---------- */
static uint16_t mb_crc(const uint8_t *b, int n){
    uint16_t c = 0xFFFF;
    for (int i=0;i<n;i++){ c ^= b[i];
        for (int k=0;k<8;k++) c = (c&1) ? (c>>1)^0xA001 : (c>>1); }
    return c;
}
static int mb_txn(const uint8_t *req, int rlen, uint8_t *resp, int maxresp){
    if (ser_fd < 0) return -1;
    tcflush(ser_fd, TCIOFLUSH);
    if (write(ser_fd, req, rlen) != rlen) return -1;
    /* đọc đáp (đơn giản: chờ tối đa vài ms; sản phẩm thật nên dùng timeout/poll) */
    int got = 0;
    for (int tries=0; tries<20 && got<maxresp; tries++){
        int r = (int)read(ser_fd, resp+got, maxresp-got);
        if (r > 0) got += r; else usleep(1000);
        if (got >= 5) break;
    }
    return got;
}
static int mb_write_reg(uint8_t addr, uint16_t reg, uint16_t val){
    uint8_t q[8] = { addr, 0x06, (uint8_t)(reg>>8),(uint8_t)reg, (uint8_t)(val>>8),(uint8_t)val, 0,0 };
    uint16_t c = mb_crc(q,6); q[6]=(uint8_t)c; q[7]=(uint8_t)(c>>8);
    uint8_t r[8]; return mb_txn(q,8,r,sizeof(r)) >= 6 ? 0 : -1;
}
static int mb_read_input(uint8_t addr, uint16_t reg, uint16_t *out){
    uint8_t q[8] = { addr, 0x04, (uint8_t)(reg>>8),(uint8_t)reg, 0,1, 0,0 };
    uint16_t c = mb_crc(q,6); q[6]=(uint8_t)c; q[7]=(uint8_t)(c>>8);
    uint8_t r[16]; int n = mb_txn(q,8,r,sizeof(r));
    if (n < 7 || r[1] != 0x04) return -1;
    *out = (uint16_t)((r[3]<<8)|r[4]);
    return 0;
}

/* ---------- SocketCAN DC/DC ---------- */
static void can_poll(void){
    if (can_fd < 0) return;
    struct can_frame f;
    while (read(can_fd, &f, sizeof(f)) == (int)sizeof(f)){
        for (int ch=0; ch<HW_NUM_CHAN; ch++) if (f.can_id == HW_DCDC_RXID[ch] && f.can_dlc>=4){
            int16_t v = (int16_t)((f.data[0]<<8)|f.data[1]);
            int16_t i = (int16_t)((f.data[2]<<8)|f.data[3]);
            dcdc_v[ch] = v * DCDC_V_SCALE; dcdc_i[ch] = i * DCDC_I_SCALE;
        }
    }
}
static int can_send(uint32_t id, const uint8_t *d, int n){
    if (can_fd < 0) return -1;
    struct can_frame f; memset(&f,0,sizeof(f));
    f.can_id = id; f.can_dlc = (uint8_t)n; memcpy(f.data, d, (size_t)n);
    return write(can_fd, &f, sizeof(f)) == (int)sizeof(f) ? 0 : -1;
}

/* ---------- power_hal_t ---------- */
static void pw_set(int ch, char mode, float value, float v_limit, float i_limit){
    if (ch>=HW_NUM_CHAN) return;
    /* AC/DC: đặt bus (Modbus) */
    mb_write_reg(HW_ACDC_ADDR[ch], ACDC_REG_VSET, (uint16_t)(v_limit / ACDC_V_SCALE));
    mb_write_reg(HW_ACDC_ADDR[ch], ACDC_REG_ISET, (uint16_t)(i_limit / ACDC_I_SCALE));
    /* DC/DC: gửi setpoint (mode + value + limit) qua CAN */
    int16_t raw = (int16_t)(value / DCDC_V_SCALE);  /* ví dụ; tùy mode */
    uint8_t d[8] = { (uint8_t)mode, (uint8_t)(raw>>8),(uint8_t)raw,
                     (uint8_t)((int16_t)(v_limit/DCDC_V_SCALE)>>8),(uint8_t)(int16_t)(v_limit/DCDC_V_SCALE),
                     (uint8_t)((int16_t)(i_limit/DCDC_I_SCALE)>>8),(uint8_t)(int16_t)(i_limit/DCDC_I_SCALE), 0 };
    can_send(HW_DCDC_TXID[ch], d, 8);
}
static void pw_en(int ch, bool on){
    if (ch>=HW_NUM_CHAN) return;
    mb_write_reg(HW_ACDC_ADDR[ch], ACDC_REG_ONOFF, on?1:0);
    uint8_t d[2] = { 0xFF, on?1:0 };   /* lệnh on/off DC/DC (quy ước của anh) */
    can_send(HW_DCDC_TXID[ch], d, 2);
}
static bool pw_meas(int ch, float *v, float *i){
    if (ch>=HW_NUM_CHAN) return false;
    can_poll();                         /* cập nhật cache DC/DC */
    *v = dcdc_v[ch]; *i = dcdc_i[ch];
    return true;
}

static const power_hal_t PWR = { pw_set, pw_en, pw_meas };

static int open_serial(const char *dev, int baud){
    int fd = open(dev, O_RDWR | O_NOCTTY | O_NONBLOCK);
    if (fd < 0) return -1;
    struct termios t; tcgetattr(fd, &t); cfmakeraw(&t);
    speed_t sp = (baud==9600)?B9600:(baud==19200)?B19200:(baud==115200)?B115200:B9600;
    cfsetispeed(&t,sp); cfsetospeed(&t,sp);
    t.c_cflag |= CLOCAL|CREAD; t.c_cflag &= ~CRTSCTS;
    tcsetattr(fd, TCSANOW, &t);
    return fd;
}
static int open_can(const char *ifname){
    int s = socket(PF_CAN, SOCK_RAW, CAN_RAW);
    if (s < 0) return -1;
    struct ifreq ifr; memset(&ifr,0,sizeof(ifr));
    strncpy(ifr.ifr_name, ifname, IFNAMSIZ-1);
    if (ioctl(s, SIOCGIFINDEX, &ifr) < 0){ close(s); return -1; }
    struct sockaddr_can a; memset(&a,0,sizeof(a));
    a.can_family = AF_CAN; a.can_ifindex = ifr.ifr_ifindex;
    if (bind(s,(struct sockaddr*)&a,sizeof(a)) < 0){ close(s); return -1; }
    int fl = fcntl(s, F_GETFL, 0); fcntl(s, F_SETFL, fl|O_NONBLOCK);
    return s;
}

const power_hal_t *power_ctrl_init(void){
    ser_fd = open_serial(HW_ACDC_SERIAL, HW_ACDC_BAUD);
    if (ser_fd < 0) fprintf(stderr, "power: mo RS485 %s loi\n", HW_ACDC_SERIAL);
    can_fd = open_can(HW_DCDC_CAN_IF);
    if (can_fd < 0) fprintf(stderr, "power: mo CAN %s loi (ip link set %s up type can bitrate %d)\n",
                            HW_DCDC_CAN_IF, HW_DCDC_CAN_IF, HW_DCDC_BITRATE);
    return &PWR;
}
#else
const power_hal_t *power_ctrl_init(void){ return 0; }
#endif
