/* hal_fdcan.c - CHUA BIEN DICH. FDCAN1 o che do CAN 2.0 chuan 500 kbit/s (phan cung ho tro CAN-FD, chua dung).
 * Bo nho ban tin cua G4 co bo cuc co dinh: 28 bo loc chuan (4 byte) | 8 bo loc mo rong (8 byte) | RX FIFO0 3 x 72 byte |
 * RX FIFO1 3 x 72 | su kien TX 3 x 8 | bo dem TX 3 x 72. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

#define RAM_BASE        SRAMCAN_BASE
#define RAM_FLSSA       (RAM_BASE + 0x000u)
#define RAM_RF0SA       (RAM_BASE + 0x0B0u)
#define RAM_TFQSA       (RAM_BASE + 0x278u)
#define ELEM_SIZE       72u

void hal_can_init(uint32_t addr)
{
    volatile uint32_t *flt = (volatile uint32_t *)RAM_FLSSA;

    RCC->APB1ENR1 |= RCC_APB1ENR1_FDCANEN;
    FDCAN1->CCCR |= FDCAN_CCCR_INIT;
    while (!(FDCAN1->CCCR & FDCAN_CCCR_INIT)) { }
    FDCAN1->CCCR |= FDCAN_CCCR_CCE;
    FDCAN1->CCCR &= ~(FDCAN_CCCR_FDOE | FDCAN_CCCR_BRSE);                 /* khung CAN co dien */
    FDCAN_CONFIG->CKDIV = 0u;
    FDCAN1->NBTP = ((BRD_CAN_SJW - 1u) << FDCAN_NBTP_NSJW_Pos) | ((BRD_CAN_PRESC - 1u) << FDCAN_NBTP_NBRP_Pos)
                 | ((BRD_CAN_TSEG1 - 1u) << FDCAN_NBTP_NTSEG1_Pos) | ((BRD_CAN_TSEG2 - 1u) << FDCAN_NBTP_NTSEG2_Pos);

    /* 3 bo loc chuan: chi nhan dung ID cua mo-dun nay vao FIFO0 (Cmd 0x100, ParReq 0x580, PQCmd 0x680, + addr); con lai tu choi */
    flt[0] = (2u << 30) | (1u << 27) | ((0x100u + addr) << 16) | 0x7FFu;  /* SFT = 10 (ID + mat na), SFEC = 001 (FIFO0) */
    flt[1] = (2u << 30) | (1u << 27) | ((0x580u + addr) << 16) | 0x7FFu;
    flt[2] = (2u << 30) | (1u << 27) | ((0x680u + addr) << 16) | 0x7FFu;
    FDCAN1->RXGFC = (3u << FDCAN_RXGFC_LSS_Pos) | (2u << FDCAN_RXGFC_ANFS_Pos) | (2u << FDCAN_RXGFC_ANFE_Pos)
                  | FDCAN_RXGFC_RRFS | FDCAN_RXGFC_RRFE;
    FDCAN1->TXBC &= ~FDCAN_TXBC_TFQM;                                     /* che do FIFO */
    FDCAN1->CCCR &= ~FDCAN_CCCR_INIT;
}

int hal_can_rx(afe_can_frame_t *f)
{
    uint32_t st = FDCAN1->RXF0S, gi, w0, w1, i;
    volatile uint32_t *e;
    if (!(st & FDCAN_RXF0S_F0FL)) return 0;
    gi = (st & FDCAN_RXF0S_F0GI) >> FDCAN_RXF0S_F0GI_Pos;
    e = (volatile uint32_t *)(RAM_RF0SA + gi * ELEM_SIZE);
    w0 = e[0]; w1 = e[1];
    f->id = (w0 >> 18) & 0x7FFu;
    f->dlc = (w1 >> 16) & 0x0Fu;
    if (f->dlc > 8u) f->dlc = 8u;
    for (i = 0; i < 8u; i++) f->data[i] = (uint8_t)(e[2u + (i >> 2)] >> (8u * (i & 3u)));
    FDCAN1->RXF0A = gi;
    return ((w0 & (1u << 30)) == 0u) ? 1 : 0;                              /* bo khung ID mo rong */
}

int hal_can_tx(const afe_can_frame_t *f)
{
    uint32_t pi, i;
    volatile uint32_t *e;
    if (FDCAN1->TXFQS & FDCAN_TXFQS_TFQF) return 0;                       /* day: bo ban tin nay (so do se gui lai o chu ky sau) */
    pi = (FDCAN1->TXFQS & FDCAN_TXFQS_TFQPI) >> FDCAN_TXFQS_TFQPI_Pos;
    e = (volatile uint32_t *)(RAM_TFQSA + pi * ELEM_SIZE);
    e[0] = (f->id & 0x7FFu) << 18;
    e[1] = (f->dlc & 0x0Fu) << 16;
    e[2] = 0u; e[3] = 0u;
    for (i = 0; i < 8u; i++) e[2u + (i >> 2)] |= (uint32_t)f->data[i] << (8u * (i & 3u));
    FDCAN1->TXBAR = 1u << pi;
    return 1;
}
