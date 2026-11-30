#include "can_bridge.h"

/* ---------------------------------------------------------------------------
 * Module cầu: RX (FDCAN/USART) -> giải DBC -> SPI -> controller
 *             TX ngược: mã hoá DBC -> FDCAN/USART (gửi lệnh/setpoint).
 * Hiện là khung logic (không phụ thuộc HAL). Điền HAL FDCAN/USART/SPI ở các TODO.
 * ------------------------------------------------------------------------- */

static const rb_dbc_message_t *s_msg_table[RB_MAX_MESSAGES];
static uint8_t s_msg_count = 0;

/* RX buffer (chờ controller kéo qua SPI). */
static rb_can_frame_t s_rx_frames[RB_MAX_MESSAGES];
static volatile uint16_t s_rx_head = 0;   /* producer (ISR) */
static volatile uint16_t s_rx_tail = 0;   /* consumer (poll) */

/* TX buffer (chờ FDCAN/USART gửi đi). */
static rb_can_frame_t s_tx_frames[RB_MAX_MESSAGES];
static volatile uint16_t s_tx_head = 0;
static volatile uint16_t s_tx_tail = 0;

void rb_can_bridge_register_message(const rb_dbc_message_t *msg)
{
    if (msg && s_msg_count < RB_MAX_MESSAGES) {
        s_msg_table[s_msg_count++] = msg;
    }
}

void rb_can_bridge_register_table(const rb_dbc_message_t *const *table, int count)
{
    for (int i = 0; i < count; i++) {
        rb_can_bridge_register_message(table[i]);
    }
}

void rb_can_bridge_init(void)
{
    s_msg_count = 0;
    s_rx_head = 0;
    s_rx_tail = 0;
    s_tx_head = 0;
    s_tx_tail = 0;
    /* TODO HAL: init FDCAN1/2/3 (CAN-FD) hoặc USART (RS485) theo strap mode,
     *         init SPI slave, bật ngắt RX. */
}

/* --- RX --- */
void rb_can_bridge_on_frame(uint32_t id, const uint8_t *data, uint8_t len)
{
    const rb_dbc_message_t *msg = 0;
    for (uint8_t i = 0; i < s_msg_count; i++) {
        if (s_msg_table[i]->can_id == id) { msg = s_msg_table[i]; break; }
    }

    if (!msg || len > 64) return;

    double phys[RB_MAX_SIGNALS_PER_MSG];
    if (rb_dbc_decode_message(msg, data, len, phys) != 0) return;

    uint16_t next = (uint16_t)((s_rx_head + 1) % RB_MAX_MESSAGES);
    if (next == s_rx_tail) return;      /* buffer đầy -> bỏ frame */

    s_rx_frames[s_rx_head].can_id = id;
    s_rx_frames[s_rx_head].dlc = len;
    for (uint8_t i = 0; i < len; i++) {
        s_rx_frames[s_rx_head].data[i] = data[i];
    }
    /* TODO: gắn thêm giá trị vật lý phys[] nếu muốn đẩy signal đã giải. */
    (void)phys;
    s_rx_head = next;
}

/* --- TX (encode) --- */
void rb_can_bridge_send_frame(uint32_t id, const uint8_t *data, uint8_t len)
{
    uint16_t next = (uint16_t)((s_tx_head + 1) % RB_MAX_MESSAGES);
    if (next == s_tx_tail) return;      /* TX đầy -> bỏ */

    s_tx_frames[s_tx_head].can_id = id;
    s_tx_frames[s_tx_head].dlc = (uint8_t)(len > 64 ? 64 : len);
    for (uint8_t i = 0; i < s_tx_frames[s_tx_head].dlc; i++) {
        s_tx_frames[s_tx_head].data[i] = data[i];
    }
    s_tx_head = next;
}

void rb_can_bridge_send_message(const rb_dbc_message_t *msg, const double *values)
{
    uint8_t buf[64] = {0};
    if (!msg || !values) return;
    if (rb_dbc_encode_message(msg, values, buf, msg->dlc) != 0) return;
    rb_can_bridge_send_frame(msg->can_id, buf, msg->dlc);
}

/* --- poll --- */
static void rb_can_bridge_tx_flush(void)
{
    /* TODO HAL: gửi từng frame s_tx_frames[s_tx_tail] qua FDCAN/USART. */
    while (s_tx_tail != s_tx_head) {
        s_tx_tail = (uint16_t)((s_tx_tail + 1) % RB_MAX_MESSAGES);
    }
}

void rb_can_bridge_poll(void)
{
    /* TODO HAL: nếu controller (SPI master) đang kéo, đẩy 1 frame RX
     * từ s_rx_frames[s_rx_tail] qua SPI. */
    while (s_rx_tail != s_rx_head) {
        break;   /* chưa có HAL -> thoát để tránh vòng lặp vô hạn */
    }

    rb_can_bridge_tx_flush();
}
