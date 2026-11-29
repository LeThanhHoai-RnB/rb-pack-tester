/*
 * bridge_main.c — Khung firmware MODULE CẦU (STM32G4) — CLEAN-ROOM (Red-Blue)
 *
 * Cấu trúc (HAL do CubeMX sinh; file này là "bộ não" anh thêm vào):
 *   - detect_mode(): đọc 2 chân strap -> D1(CAN-FD)/D2(RS485)/aux
 *   - 3x FDCAN RX (FIFO) -> dbc_decode_frame() -> g_states[]
 *   - main loop: quét stale + đóng gói spi_status_frame_t cho SPI slave (DMA)
 *   - IWDG refresh
 *
 * TODO tích hợp CubeMX: bật FDCAN1/2/3 (CAN-FD, 500k/2M, ISO theo pack),
 *   SPI1 slave + DMA, USART1/2/3 (chế độ D2), 2 GPIO strap input, IWDG.
 */
#include "dbc_decode.h"
#include "spi_proto.h"
#include <string.h>

/* từ dbc_table_example.c (thay bằng bảng thật) */
extern const dbc_message_t g_dbc_table[];
extern const uint16_t      g_dbc_table_count;

/* trạng thái signal cho 3 kênh (FDCAN1/2/3). Cấp theo tổng signal của bảng. */
#define MAX_SIG  SPI_MAX_SIGNALS
static dbc_sig_state_t g_states[3][MAX_SIG];
static spi_status_frame_t g_tx;   /* khung gửi lên controller qua SPI DMA */
static uint8_t  g_mode;
static uint8_t  g_module_id;
static volatile uint16_t g_bus_err;

/* ===== cần HAL (CubeMX) hiện thực — chữ ký để glue ===== */
extern uint32_t hal_now_ms(void);                 /* HAL_GetTick */
extern uint8_t  hal_read_strap(uint8_t idx);      /* đọc chân strap 0/1 */
extern void     hal_iwdg_refresh(void);
/* FDCAN RX: HAL callback gọi vào hàm này khi có khung (ch=0..2) */
void bridge_on_canfd_rx(uint8_t ch, uint32_t id, int ext, const uint8_t *data, uint8_t len);
/* USART RX (chế độ D2) tương tự */
void bridge_on_rs485_rx(uint8_t ch, const uint8_t *frame, uint8_t len);

/* ---- mode strap: 2 chân -> chế độ (giống phát hiện ở A9) ---- */
static uint8_t detect_mode(void)
{
    uint8_t a = hal_read_strap(0);
    uint8_t b = hal_read_strap(1);
    if (!a && !b) return 0;   /* D1 CAN-FD  */
    if (!a &&  b) return 1;   /* D2 RS485   */
    return 2;                 /* aux/dự phòng */
}

/* ---- FDCAN RX -> giải DBC vào kênh tương ứng ---- */
void bridge_on_canfd_rx(uint8_t ch, uint32_t id, int ext, const uint8_t *data, uint8_t len)
{
    if (ch > 2) return;
    dbc_decode_frame(g_dbc_table, g_dbc_table_count, id, ext ? true : false, data, len,
                     g_states[ch], hal_now_ms());
}

/* getter khung SPI cho hal_glue (DMA) */
const void *bridge_tx_ptr(void) { return &g_tx; }
uint32_t    bridge_tx_len(void) {
    return (uint32_t)((uint8_t *)&g_tx.sigs[g_tx.sig_count] - (uint8_t *)&g_tx);
}

void bridge_on_rs485_rx(uint8_t ch, const uint8_t *frame, uint8_t len)
{
    /* D2: tách header/ID từ khung RS485 rồi gọi dbc_decode_frame (tùy giao thức pack) */
    (void)ch; (void)frame; (void)len;
    /* TODO: parse khung RS485 của pack -> id/data -> dbc_decode_frame */
}

/* ---- đóng gói khung trạng thái SPI ---- */
static void build_spi_frame(void)
{
    g_tx.magic = SPI_PROTO_MAGIC;
    g_tx.ver   = SPI_PROTO_VER;
    g_tx.mode  = g_mode;
    g_tx.module_id = g_module_id;
    g_tx.seq++;
    g_tx.uptime_ms = hal_now_ms();
    g_tx.bus_err   = g_bus_err;

    uint16_t n = 0;
    for (uint8_t ch = 0; ch < 3 && n < SPI_MAX_SIGNALS; ch++) {
        uint16_t total = dbc_total_signals(g_dbc_table, g_dbc_table_count);
        for (uint16_t s = 0; s < total && n < SPI_MAX_SIGNALS; s++) {
            dbc_sig_state_t *st = &g_states[ch][s];
            if (st->flags & DBC_FLAG_RECEIVED) {
                g_tx.sigs[n].value  = st->value;
                g_tx.sigs[n].flags  = st->flags;
                g_tx.sigs[n].ch     = ch;
                g_tx.sigs[n].sig_id = s;
                n++;
            }
        }
    }
    g_tx.sig_count = n;
    g_tx.crc16 = 0;
    g_tx.crc16 = rb_crc16((const uint8_t *)&g_tx,
                          (uint32_t)((uint8_t *)&g_tx.sigs[n] - (uint8_t *)&g_tx));
}

void bridge_init(void)
{
    memset(g_states, 0, sizeof(g_states));
    memset(&g_tx, 0, sizeof(g_tx));
    g_mode = detect_mode();
    g_module_id = 0; /* TODO: đọc strap/EEPROM địa chỉ module */
    /* TODO: theo g_mode, HAL khởi động FDCAN (D1) hoặc USART (D2) */
}

/* gọi trong vòng while(1) của main() do CubeMX sinh */
void bridge_loop(void)
{
    uint32_t now = hal_now_ms();
    for (uint8_t ch = 0; ch < 3; ch++)
        dbc_mark_stale(g_dbc_table, g_dbc_table_count, g_states[ch], now);
    build_spi_frame();
    /* TODO: HAL_SPI_Transmit_DMA(&hspi1, &g_tx, sizeof đã dùng) — slave, controller clock */
    hal_iwdg_refresh();
}

/* CRC-16/CCITT-FALSE (poly 0x1021, init 0xFFFF) — clean-room */
uint16_t rb_crc16(const uint8_t *buf, uint32_t len)
{
    uint16_t crc = 0xFFFF;
    for (uint32_t i = 0; i < len; i++) {
        crc ^= (uint16_t)buf[i] << 8;
        for (uint8_t b = 0; b < 8; b++)
            crc = (crc & 0x8000) ? (uint16_t)((crc << 1) ^ 0x1021) : (uint16_t)(crc << 1);
    }
    return crc;
}
