/*
 * gpio_util.c — GPIO qua character-device /dev/gpiochipN (CLEAN-ROOM, Red-Blue).
 * Không cần libgpiod; dùng ioctl kernel (<linux/gpio.h>). Chỉ Linux.
 */
#include "gpio_util.h"
#ifdef __linux__
#include <stdio.h>
#include <string.h>
#include <fcntl.h>
#include <unistd.h>
#include <sys/ioctl.h>
#include <linux/gpio.h>

int gpio_request(int chip, int line, int output, int init_val)
{
    char path[32]; snprintf(path, sizeof(path), "/dev/gpiochip%d", chip);
    int cfd = open(path, O_RDONLY);
    if (cfd < 0) return -1;
    struct gpiohandle_request req; memset(&req, 0, sizeof(req));
    req.lineoffsets[0] = (uint32_t)line;
    req.lines = 1;
    req.flags = output ? GPIOHANDLE_REQUEST_OUTPUT : GPIOHANDLE_REQUEST_INPUT;
    if (output) req.default_values[0] = (uint8_t)(init_val ? 1 : 0);
    strncpy(req.consumer_label, "rb-tester", sizeof(req.consumer_label)-1);
    int rc = ioctl(cfd, GPIO_GET_LINEHANDLE_IOCTL, &req);
    close(cfd);
    if (rc < 0) return -1;
    return req.fd;   /* line handle fd */
}

int gpio_set(int lfd, int val)
{
    struct gpiohandle_data d; memset(&d, 0, sizeof(d));
    d.values[0] = (uint8_t)(val ? 1 : 0);
    return ioctl(lfd, GPIOHANDLE_SET_LINE_VALUES_IOCTL, &d) < 0 ? -1 : 0;
}

int gpio_get(int lfd)
{
    struct gpiohandle_data d; memset(&d, 0, sizeof(d));
    if (ioctl(lfd, GPIOHANDLE_GET_LINE_VALUES_IOCTL, &d) < 0) return -1;
    return d.values[0];
}

void gpio_release(int lfd){ if (lfd >= 0) close(lfd); }
#endif
