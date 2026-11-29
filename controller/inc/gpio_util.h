/* gpio_util.h — GPIO chardev helper (Linux). CLEAN-ROOM (Red-Blue). */
#ifndef RB_GPIO_UTIL_H
#define RB_GPIO_UTIL_H
int  gpio_request(int chip, int line, int output, int init_val); /* -> line fd, <0 lỗi */
int  gpio_set(int lfd, int val);
int  gpio_get(int lfd);
void gpio_release(int lfd);
#endif
