/* hal_fdcan.c - FDCAN1, CAN co dien 500 kbit/s, 11 bit. Nhan MOI khung chuan vao FIFO0 (loi core tu loc theo ID:
 * lenh cua tram cho kenh nay + Status / MeasDC / Diag cua moi mo-dun AC->DC). Phat qua hang doi TX (3 o).
 * Bo nho ban tin cua G4 co bo cuc co dinh: FIFO0 tai +0xB0, vung TX tai +0x278, moi phan tu 18 tu. [KIEM RM0440] */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

#define RAM_RXF0    (SRAMCAN_BASE + 0x00B0u)
#define RAM_TXBUF   (SRAMCAN_BASE + 0x0278u)
#define ELEM_WORDS  18u

void hal_can_init(void)
{
    RCC->CCIPR = (RCC->CCIPR & ~RCC_CCIPR_FDCANSEL) | RCC_CCIPR_FDCANSEL_1;       /* nguon xung = PCLK1 */
    RCC->APB1ENR1 |= RCC_APB1ENR1_FDCANEN;
    FDCAN1->CCCR |= FDCAN_CCCR_INIT;
    while (!(FDCAN1->CCCR & FDCAN_CCCR_INIT)) { }
    FDCAN1->CCCR |= FDCAN_CCCR_CCE;
    FDCAN1->CCCR &= ~(FDCAN_CCCR_FDOE | FDCAN_CCCR_BRSE);                         /* CAN co dien */
    FDCAN1->NBTP = (BRD_CAN_NSJW << FDCAN_NBTP_NSJW_Pos) | (BRD_CAN_NBRP << FDCAN_NBTP_NBRP_Pos)
                 | (BRD_CAN_NTSEG1 << FDCAN_NBTP_NTSEG1_Pos) | (BRD_CAN_NTSEG2 << FDCAN_NBTP_NTSEG2_Pos);
    FDCAN1->RXGFC = 0u;                                                           /* khong loc: khung chuan khong khop -> FIFO0 */
    FDCAN1->TXBC = FDCAN_TXBC_TFQM;                                               /* hang doi theo ID */
    FDCAN1->CCCR &= ~FDCAN_CCCR_INIT;
}

int hal_can_rx(dcd_can_frame_t *f)
{
    uint32_t s = FDCAN1->RXF0S, gi, k;
    const volatile uint32_t *e;
    if (!(s & FDCAN_RXF0S_F0FL)) return 0;
    gi = (s & FDCAN_RXF0S_F0GI) >> FDCAN_RXF0S_F0GI_Pos;
    e = (const volatile uint32_t *)(RAM_RXF0 + gi * ELEM_WORDS * 4u);
    if (e[0] & (1u << 30)) { FDCAN1->RXF0A = gi; return hal_can_rx(f); }          /* khung mo rong: bo qua */
    f->id = (e[0] >> 18) & 0x7FFu;
    f->dlc = (e[1] >> 16) & 0xFu;
    if (f->dlc > 8u) f->dlc = 8u;
    for (k = 0; k < 8u; k++) f->data[k] = (uint8_t)(e[2u + (k >> 2)] >> (8u * (k & 3u)));
    FDCAN1->RXF0A = gi;
    return 1;
}

int hal_can_tx(const dcd_can_frame_t *f)
{
    uint32_t s = FDCAN1->TXFQS, pi;
    volatile uint32_t *e;
    if (s & FDCAN_TXFQS_TFQF) return 0;                                           /* day: bo khung nay, core phat lai o chu ky sau */
    pi = (s & FDCAN_TXFQS_TFQPI) >> FDCAN_TXFQS_TFQPI_Pos;
    e = (volatile uint32_t *)(RAM_TXBUF + pi * ELEM_WORDS * 4u);
    e[0] = (f->id & 0x7FFu) << 18;
    e[1] = (f->dlc & 0xFu) << 16;
    e[2] = (uint32_t)f->data[0] | ((uint32_t)f->data[1] << 8) | ((uint32_t)f->data[2] << 16) | ((uint32_t)f->data[3] << 24);
    e[3] = (uint32_t)f->data[4] | ((uint32_t)f->data[5] << 8) | ((uint32_t)f->data[6] << 16) | ((uint32_t)f->data[7] << 24);
    FDCAN1->TXBAR = 1u << pi;
    return 1;
}
