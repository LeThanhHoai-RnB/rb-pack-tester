/*
 * hal_glue.c — Nối HAL STM32G4 (CubeMX) vào logic bridge. CLEAN-ROOM (Red-Blue).
 *
 * Giả định project CubeMX đã sinh: hfdcan1/2/3, hspi1, hiwdg, (huart1/2/3), và các
 * MX_*_Init(). File này KHÔNG thay HAL — chỉ nối callback + cấu hình filter/start.
 *
 * Biên dịch TRONG project CubeMX (có stm32g4xx_hal.h). Ngoài project, các extern dưới
 * đây chưa có -> đó là chủ ý (file này không build độc lập).
 */
#include "hal_glue.h"

/* bridge_main.c */
extern void bridge_init(void);
extern void bridge_loop(void);
extern void bridge_on_canfd_rx(uint8_t ch, uint32_t id, int ext, const uint8_t *data, uint8_t len);

/* ==== chỉ biên dịch trong project có HAL G4 ==== */
#if defined(STM32G4) || defined(USE_HAL_DRIVER)
#include "main.h"            /* CubeMX: khai báo handle + HAL */

extern FDCAN_HandleTypeDef hfdcan1, hfdcan2, hfdcan3;
extern SPI_HandleTypeDef   hspi1;
extern IWDG_HandleTypeDef  hiwdg;

/* --- các hàm bridge_main.c yêu cầu (nối sang HAL) --- */
uint32_t hal_now_ms(void){ return HAL_GetTick(); }
uint8_t  hal_read_strap(uint8_t idx){
    /* đặt nhãn 2 chân strap là STRAP0/STRAP1 trong CubeMX (User Label) */
    if (idx == 0) return (HAL_GPIO_ReadPin(STRAP0_GPIO_Port, STRAP0_Pin) == GPIO_PIN_SET) ? 1 : 0;
    return (HAL_GPIO_ReadPin(STRAP1_GPIO_Port, STRAP1_Pin) == GPIO_PIN_SET) ? 1 : 0;
}
void hal_iwdg_refresh(void){ HAL_IWDG_Refresh(&hiwdg); }

/* khung SPI do bridge_main.c đóng gói — ta cần con trỏ+độ dài để DMA.
 * Đơn giản: bridge_main giữ g_tx; ở đây expose qua getter. */
extern const void *bridge_tx_ptr(void);
extern uint32_t    bridge_tx_len(void);

/* CAN-FD DLC code -> số byte */
static uint8_t dlc2len(uint32_t dlc){
    static const uint8_t t[16] = {0,1,2,3,4,5,6,7,8,12,16,20,24,32,48,64};
    return t[dlc & 0xF];
}

/* map instance -> kênh 0..2 */
static int fdcan_ch(FDCAN_GlobalTypeDef *inst){
    if (inst == FDCAN1) return 0;
    if (inst == FDCAN2) return 1;
    if (inst == FDCAN3) return 2;
    return -1;
}

/* HAL gọi khi FDCAN RX FIFO0 có khung (bật IT trong CubeMX) */
void HAL_FDCAN_RxFifo0Callback(FDCAN_HandleTypeDef *hfdcan, uint32_t its){
    if ((its & FDCAN_IT_RX_FIFO0_NEW_MESSAGE) == 0) return;
    int ch = fdcan_ch(hfdcan->Instance);
    if (ch < 0) return;
    FDCAN_RxHeaderTypeDef rh;
    uint8_t data[64];
    while (HAL_FDCAN_GetRxFifoFillLevel(hfdcan, FDCAN_RX_FIFO0) > 0){
        if (HAL_FDCAN_GetRxMessage(hfdcan, FDCAN_RX_FIFO0, &rh, data) != HAL_OK) break;
        uint32_t id  = rh.Identifier;
        int ext      = (rh.IdType == FDCAN_EXTENDED_ID);
        uint8_t len  = dlc2len(rh.DataLength >> 16); /* DataLength là mã DLC đã dịch tùy HAL ver */
        bridge_on_canfd_rx((uint8_t)ch, id, ext, data, len);
    }
}

/* filter: nhận mọi ID vào FIFO0 (lọc cụ thể theo bảng DBC của anh thì cấu hình thêm) */
static void cfg_accept_all(FDCAN_HandleTypeDef *h){
    HAL_FDCAN_ConfigGlobalFilter(h, FDCAN_ACCEPT_IN_RX_FIFO0, FDCAN_ACCEPT_IN_RX_FIFO0,
                                 FDCAN_REJECT_REMOTE, FDCAN_REJECT_REMOTE);
    HAL_FDCAN_ActivateNotification(h, FDCAN_IT_RX_FIFO0_NEW_MESSAGE, 0);
    HAL_FDCAN_Start(h);
}

void hal_glue_start(void){
    bridge_init();
    cfg_accept_all(&hfdcan1);
    cfg_accept_all(&hfdcan2);
    cfg_accept_all(&hfdcan3);
    /* arm SPI slave DMA lần đầu (controller sẽ clock ra để đọc) */
    HAL_SPI_Transmit_DMA(&hspi1, (uint8_t*)bridge_tx_ptr(), (uint16_t)bridge_tx_len());
}

void hal_glue_service(void){
    bridge_loop();   /* đã gồm dbc_mark_stale + đóng gói + hal_iwdg_refresh() */
    /* khi DMA xong 1 khung, HAL_SPI_TxCpltCallback re-arm (xem dưới) */
}

/* re-arm sau mỗi lần controller đọc xong 1 khung */
void HAL_SPI_TxCpltCallback(SPI_HandleTypeDef *hspi){
    if (hspi->Instance == SPI1->Instance)
        HAL_SPI_Transmit_DMA(&hspi1, (uint8_t*)bridge_tx_ptr(), (uint16_t)bridge_tx_len());
}
#endif /* STM32G4 */
