/* hal_flash.c - CHUA CHAY TREN CHIP. Luu ban tham so + hieu chuan vao flash trong cua STM32G474 (khong can linh kien ngoai).
 * Viet theo tri nho ve RM0440 chuong FLASH + ten thanh ghi CMSIS; trinh tu mo khoa / xoa / ghi PHAI doi chieu lai RM0440.
 *
 * Hai o luu A / B = 2 trang 2 kB cuoi cua bank 2 (BRD_NVM_PAGE_A / _B trong board_config.h), ghi luan phien:
 * o hien hanh la o co CRC dung va so thu tu lon hon; lan luu ke tiep xoa + ghi o CON LAI -> mat dien giua chung van con ban cu.
 * DIEU KIEN: chip o che do 2 bank (option bit DBANK = 1, mac dinh cua G474xE) va file linker KHONG cap 2 trang nay cho ma.
 * Ma chay o bank 1 nen ngat dieu khien 32 kHz van chay trong luc xoa trang cua bank 2 (xoa 1 trang ~22 ms).
 * Chi goi khi khoa xung (core chi cho luu o STANDBY / FAULT). */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

#define SLOT_ADDR(i)    (FLASH_BASE + BRD_NVM_BANK2_BASE_OFS + BRD_NVM_PAGE_SIZE * ((i) ? BRD_NVM_PAGE_B : BRD_NVM_PAGE_A))
#define ERR_MASK        (FLASH_SR_OPERR | FLASH_SR_PROGERR | FLASH_SR_WRPERR | FLASH_SR_PGAERR | FLASH_SR_SIZERR | FLASH_SR_PGSERR \
                         | FLASH_SR_MISERR | FLASH_SR_FASTERR)

static int s_cur = -1;      /* o hien hanh: 0 = A, 1 = B, -1 = chua co */

static int wait_idle(void)
{
    uint32_t n = 0u;
    while (FLASH->SR & FLASH_SR_BSY) { if (++n > 20000000u) return 0; }
    return 1;
}

/* Doc ban luu hop le moi nhat vao buf; tra so byte (0 = khong co ban nao hop le). */
uint32_t hal_flash_load(uint8_t *buf, uint32_t max)
{
    const uint8_t *a = (const uint8_t *)SLOT_ADDR(0), *b = (const uint8_t *)SLOT_ADDR(1);
    const uint8_t *src;
    uint32_t i, n = (max < AFE_NVM_MAX_BYTES) ? max : AFE_NVM_MAX_BYTES;
    s_cur = afe_nvm_pick(a, AFE_NVM_MAX_BYTES, b, AFE_NVM_MAX_BYTES);
    if (s_cur < 0) return 0u;
    src = s_cur ? b : a;
    for (i = 0; i < n; i++) buf[i] = src[i];
    return n;
}

/* Xoa o con lai roi ghi buf vao do; doc lai so sanh. Tra 1 = thanh cong. */
int hal_flash_store(const uint8_t *buf, uint32_t len)
{
    const int tgt = (s_cur == 0) ? 1 : 0;
    const uint32_t page = tgt ? BRD_NVM_PAGE_B : BRD_NVM_PAGE_A;
    volatile uint32_t *dst = (volatile uint32_t *)SLOT_ADDR(tgt);
    const uint8_t *chk = (const uint8_t *)SLOT_ADDR(tgt);
    uint32_t i, ok = 1u;

    if (len == 0u || len > BRD_NVM_PAGE_SIZE) return 0;
    if (!wait_idle()) return 0;
    if (FLASH->CR & FLASH_CR_LOCK) { FLASH->KEYR = 0x45670123u; FLASH->KEYR = 0xCDEF89ABu; }
    if (FLASH->CR & FLASH_CR_LOCK) return 0;
    FLASH->SR = ERR_MASK | FLASH_SR_EOP;                                   /* xoa co loi cu (ghi 1 de xoa) */

    /* xoa trang */
    FLASH->CR = (FLASH->CR & ~(FLASH_CR_PNB | FLASH_CR_PG | FLASH_CR_MER1 | FLASH_CR_MER2))
              | FLASH_CR_PER | FLASH_CR_BKER | (page << FLASH_CR_PNB_Pos);
    FLASH->CR |= FLASH_CR_STRT;
    if (!wait_idle() || (FLASH->SR & ERR_MASK)) ok = 0u;
    FLASH->CR &= ~(FLASH_CR_PER | FLASH_CR_BKER | FLASH_CR_PNB);

    /* ghi tung tu kep 64 bit (2 lan ghi 32 bit lien tiep) */
    if (ok) {
        FLASH->CR |= FLASH_CR_PG;
        for (i = 0; i < len && ok; i += 8u) {
            uint32_t w[2] = { 0xFFFFFFFFu, 0xFFFFFFFFu }, k;
            for (k = 0; k < 8u && (i + k) < len; k++)
                w[k >> 2] = (w[k >> 2] & ~(0xFFu << (8u * (k & 3u)))) | ((uint32_t)buf[i + k] << (8u * (k & 3u)));
            dst[i >> 2] = w[0];
            dst[(i >> 2) + 1u] = w[1];
            if (!wait_idle() || (FLASH->SR & ERR_MASK)) ok = 0u;
            FLASH->SR = FLASH_SR_EOP;
        }
        FLASH->CR &= ~FLASH_CR_PG;
    }
    FLASH->CR |= FLASH_CR_LOCK;

    for (i = 0; i < len && ok; i++) if (chk[i] != buf[i]) ok = 0u;         /* doc lai */
    if (ok) s_cur = tgt;
    return (int)ok;
}
