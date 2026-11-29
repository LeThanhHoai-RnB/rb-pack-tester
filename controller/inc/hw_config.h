/*
 * hw_config.h — Ánh xạ phần cứng (CLEAN-ROOM, Red-Blue). ĐIỀN THEO MÁY CỦA ANH.
 * Tập trung mọi "số" phần cứng ở đây để relay/power/safety không hardcode rải rác.
 */
#ifndef RB_HW_CONFIG_H
#define RB_HW_CONFIG_H
#include <stdint.h>

#define HW_NUM_CHAN   3

/* ---- GPIO relay: dùng gpiochip character-device (/dev/gpiochipN) + offset line ---- */
/* mỗi kênh 4 relay + 1 input phản hồi contactor. {chip, line}. Điền đúng SBC của anh. */
typedef struct { int chip; int line; } gpio_pin_t;
typedef struct {
    gpio_pin_t c1;        /* contactor chính */
    gpio_pin_t r1;        /* precharge */
    gpio_pin_t bms_plus;  /* cấp nguồn BMS */
    gpio_pin_t kl15;      /* đánh thức BMS */
    gpio_pin_t main_fb;   /* input: aux phản hồi contactor */
} chan_gpio_t;

static const chan_gpio_t HW_CHAN_GPIO[HW_NUM_CHAN] = {
    /* ch0 */ { {0, 0}, {0, 1}, {0, 2}, {0, 3}, {0, 16} },
    /* ch1 */ { {0, 4}, {0, 5}, {0, 6}, {0, 7}, {0, 17} },
    /* ch2 */ { {0, 8}, {0, 9}, {0,10}, {0,11}, {0, 18} },
};
#define HW_GPIO_ACTIVE_HIGH 1   /* relay đóng khi mức cao? */

/* ---- EPO + interlock input ---- */
static const gpio_pin_t HW_EPO_PIN  = { 0, 24 };
#define HW_EPO_ACTIVE_LOW 1     /* EPO kích = mức thấp (thường đóng, hở khi nhấn) */
static const gpio_pin_t HW_DOOR_PIN = { 0, 25 };   /* interlock cửa tủ */
#define HW_DOOR_OPEN_LOW  1     /* cửa mở = mức thấp (công tắc thường đóng) */
static const gpio_pin_t HW_FUSE_PIN = { 0, 26 };   /* trạng thái cầu chì (OK=cao) */
#define HW_FUSE_OK_HIGH   1
/* IMD (giám sát cách điện): nhiều cách đọc (analog/Modbus/tần số). Điền nguồn ở safety_io.c.
   Dưới đây là chân "IMD fault" dạng tiếp điểm (tuỳ IMD có xuất). <0 = không dùng. */
static const gpio_pin_t HW_IMD_FAULT_PIN = { 0, 27 };
#define HW_IMD_FAULT_HIGH 1     /* mức báo cách điện kém */

/* ---- AC/DC: RS485 Modbus-RTU ---- */
#define HW_ACDC_SERIAL   "/dev/ttyS1"
#define HW_ACDC_BAUD     9600
/* địa chỉ Modbus theo kênh (AC/DC addr 1..n) */
static const uint8_t HW_ACDC_ADDR[HW_NUM_CHAN] = { 1, 2, 3 };
/* thanh ghi (holding) — ĐIỀN theo datasheet module của anh */
#define ACDC_REG_ONOFF    0x0001
#define ACDC_REG_VSET     0x0002
#define ACDC_REG_ISET     0x0003
#define ACDC_REG_VMEAS    0x0010   /* input reg */
#define ACDC_REG_IMEAS    0x0011

/* ---- DC/DC: SocketCAN ---- */
#define HW_DCDC_CAN_IF   "can1"
#define HW_DCDC_BITRATE  500000
/* CAN ID theo kênh (DC/DC addr) — ĐIỀN theo module của anh */
static const uint32_t HW_DCDC_TXID[HW_NUM_CHAN] = { 0x201, 0x202, 0x203 }; /* lệnh */
static const uint32_t HW_DCDC_RXID[HW_NUM_CHAN] = { 0x281, 0x282, 0x283 }; /* đo về */

/* hệ số quy đổi (raw<->phys) — ĐIỀN theo module */
#define ACDC_V_SCALE  0.1f
#define ACDC_I_SCALE  0.1f
#define DCDC_V_SCALE  0.1f
#define DCDC_I_SCALE  0.1f

#endif /* RB_HW_CONFIG_H */
