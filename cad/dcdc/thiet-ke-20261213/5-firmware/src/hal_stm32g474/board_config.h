/* board_config.h - gan chan va hang so phan cung cho bo dieu khien kenh DC/DC (STM32G474, LQFP100).
 * !!! [TAM] = TAM DAT de bien dich duoc. Chan, kenh ADC, AF phai chot bang CubeMX theo so do cua phien phan cung
 *     (1-phan-cung/giao-cho-firmware.md) truoc khi nap chip. Chua co bo mach nao chay ma nay. */
#ifndef BOARD_CONFIG_H
#define BOARD_CONFIG_H

#include "../core/dcd_types.h"

/* ---- nhanh mach: 1 = hai bo ha ap xep chong (phuong an B, anh Hoai chot 13/12/2026); 0 = n nhanh song song (KHONG duoc chon) ---- */
#define BRD_TOPO_STK            1u
#define BRD_N_LEG               2u          /* STK: 2; PAR: 3 */

/* ---- dong ho ---- */
#define BRD_HSE_HZ              8000000u    /* [TAM] thach anh 8 MHz */
#define BRD_SYSCLK_HZ           170000000u

/* ---- HRTIM: f_HRTIM = 170 MHz x 32 = 5.44 GHz; CKPSC = 3 (chia 8) -> 680 MHz ---- */
#define BRD_HRTIM_CKPSC         3u
#define BRD_HRTIM_PER           42500u      /* 680 MHz / 16 kHz  (Timer A..D, dem len) */
#define BRD_HRTIM_MPER          21250u      /* 680 MHz / 32 kHz  (Master: kich ADC + cap nhat 2 lan moi chu ky song mang) */
#define BRD_HRTIM_CMP_MIN       0x30u       /* [KIEM RM0440] gia tri so sanh nho nhat voi CKPSC = 3 */
#define BRD_HRTIM_DTPRSC        3u          /* t_DTG = t_HRTIM x 2^3 / 8 = 1 / 170 MHz = 5.88 ns  [KIEM RM0440] */
#define BRD_HRTIM_DT_COUNTS     255u        /* 255 x 5.88 ns = 1.5 us (giao-cho-firmware.md) */

/* ---- HRTIM: bo A = Timer A (PA8 / PA9), bo B = Timer C (PB12 / PB13) theo giao-cho-firmware.md ban 1 (dung lai bo C cua AC->DC) ---- */
#define BRD_HRTIM_LEG_TIM       { 0u, 2u, 1u, 3u }  /* chi so timer (0 = A .. 3 = D) cua nhanh 0..3 */

/* ---- ADC: nhom injected 2 kenh moi ADC, kich boi HRTIM ADC trigger 2 ---- */
#define BRD_ADC_JEXTSEL_HRTIM_TRG2  28u     /* [KIEM RM0440 bang JEXTSEL cua tung ADC] */
#define BRD_ADC_SMP_FAST        2u          /* 12.5 chu ky ADC */
#define BRD_ADC_NONE            0xFFu       /* o khong dung */
/* moi ADC: {kenh ADC, chi so DCD_ADC_*} cho JSQ1 va JSQ2. Dong cuon cam o JSQ1 de lay mau dong thoi.
 * STK theo giao-cho-firmware.md ban 1 (DE XUAT cua phan cung, chot khi co schematic):
 *   iLA PA0 = ADC1 IN1, Vo1 PA1 = ADC1 IN2, iLB PA6 = ADC2 IN3, Vo2 PA7 = ADC2 IN4, Vbus truoc KB PB1 = ADC3 IN1,
 *   Vpack PE11 = ADC345 IN15, Vu PE14 = ADC4 IN1, Ipack PE15 = ADC4 IN2, Vl PE10 = ADC345 IN14 */
#if BRD_TOPO_STK
#define BRD_ADC_MAP { \
    { ADC1, {  1u,  2u }, { DCD_ADC_IL1,   DCD_ADC_VO1   } }, \
    { ADC2, {  3u,  4u }, { DCD_ADC_IL2,   DCD_ADC_VO2   } }, \
    { ADC3, {  1u, 15u }, { DCD_ADC_VBIN,  DCD_ADC_VPACK } }, \
    { ADC4, {  1u,  2u }, { DCD_ADC_VBP,   DCD_ADC_IPACK } }, \
    { ADC5, { 14u, 14u }, { DCD_ADC_VBN,   BRD_ADC_NONE  } } }
#else   /* PAR: KHONG DUOC CHON - so kenh tam dat, chi de bien dich */
#define BRD_ADC_MAP { \
    { ADC1, {  1u,  2u }, { DCD_ADC_IL1,   DCD_ADC_VO1   } }, \
    { ADC2, {  3u,  4u }, { DCD_ADC_IL2,   DCD_ADC_VBIN  } }, \
    { ADC3, {  1u,  5u }, { DCD_ADC_IL3,   DCD_ADC_VPACK } }, \
    { ADC4, {  3u,  4u }, { DCD_ADC_IPACK, DCD_ADC_VBP   } }, \
    { ADC5, {  1u,  2u }, { DCD_ADC_VBN,   DCD_ADC_IL4   } } }
#endif
/* NTC (nhom regular): tan nhiet PE12 = ADC345 IN16 (doc bang ADC5), cuon cam PE8 = ADC345 IN6 (ADC5), PE9 = ADC3 IN2 (CHI co tren ADC3).
 * O thu 4 khong co cam bien: doc lai o thu 2. */
#define BRD_NTC_MAP { { ADC5, 16u }, { ADC5, 6u }, { ADC3, 2u }, { ADC5, 6u } }

/* ---- GPIO: theo bang chan bo C cua AC->DC (cad/acdc-pfc/.../so-do-chan-mcu.csv) + giao-cho-firmware.md ban 1. [TAM] = chua co trong bang ---- */
#define BRD_PIN(port, pin)      { port, pin }
#define BRD_NOPIN               { 0, 0 }
/* ngo ra, theo thu tu bit DCD_DO_*: KPOS, KNEG, KB, KBP, DIS_OUT, DIS_IN, FLT_RST, LED_RUN, LED_FLT.
 * KB PD8, KBP PD9, KP+ PD10, KP- PD11, Kxa (tu vao) PD12. Mach KHONG co ro-le xa tu ra (DIS_OUT): bo trong.
 * FLT_RST# PD14 tich cuc muc thap. Kxa la ro-le THUONG DONG (Q2-3): cap dien cuon hut = NGUNG xa -> dao muc (core: 1 = xa). */
#define BRD_DO_PINS { BRD_PIN(GPIOD, 10), BRD_PIN(GPIOD, 11), BRD_PIN(GPIOD, 8), BRD_PIN(GPIOD, 9), BRD_NOPIN, \
                      BRD_PIN(GPIOD, 12), BRD_PIN(GPIOD, 14), BRD_PIN(GPIOE, 0), BRD_PIN(GPIOE, 1) }
#define BRD_DO_N                9u
#define BRD_DO_INVERT           (DCD_DO_DIS_IN | DCD_DO_FLT_RST)
/* ngo vao, theo thu tu bit DCD_DI_*: EPO_OK, KPOS_AUX, KNEG_AUX, KB_AUX, OC_FLT, OV_FLT, DRV_FLT, LATCHED, ILOCK_OK.
 * EPO_OK PE2, tiep diem phu KB PE3, KP+ PE4, KP- PE5; OC_FLT# PD2, OV_FLT# PD3, DRV_FLT# PD4 (muc thap = loi), chot loi PD7 (cao = da cat).
 * [TAM] ILOCK_OK PE6: khoa lien dong dau noi pack chua co trong bang chan (F-23) - chua co chan thi dat ilock_en = 0. */
#define BRD_DI_PINS { BRD_PIN(GPIOE, 2), BRD_PIN(GPIOE, 4), BRD_PIN(GPIOE, 5), BRD_PIN(GPIOE, 3), BRD_PIN(GPIOD, 2), \
                      BRD_PIN(GPIOD, 3), BRD_PIN(GPIOD, 4), BRD_PIN(GPIOD, 7), BRD_PIN(GPIOE, 6) }
#define BRD_DI_N                9u
#define BRD_DI_INVERT           (DCD_DI_OC_FLT | DCD_DI_OV_FLT | DCD_DI_DRV_FLT)
#define BRD_DIP_PINS { BRD_PIN(GPIOC, 0), BRD_PIN(GPIOC, 1), BRD_PIN(GPIOC, 2), BRD_PIN(GPIOC, 3) }   /* ADDR0..3, dong = 0 */
#define BRD_WDG_PIN             BRD_PIN(GPIOD, 13)  /* [TAM] xung nuoi watchdog NGOAI (N6): phan cung chua ve (soat cheo P-3) */
#define BRD_FLT_IN_PIN          12u                 /* PA12 = HRTIM1_FLT1 (AF13): chot cung, thap = dang cat */
#define BRD_FAN_TACH_PIN        5u                  /* PB5 -> EXTI5, 2 xung / vong */
#define BRD_FAN_PPR             2u
/* HRTIM: PA8 = TA1, PA9 = TA2, PB12 = TC1, PB13 = TC2 (AF13).  FDCAN1: PD0 = RX, PD1 = TX (AF9).  Quat: PB4 = TIM3_CH1 (AF2). */

/* ---- FDCAN 500 kbit/s tu PCLK1 170 MHz: chia 20 -> 8.5 MHz, 17 tq / bit, lay mau 82 % ---- */
#define BRD_CAN_NBRP            19u
#define BRD_CAN_NTSEG1          12u
#define BRD_CAN_NTSEG2          2u
#define BRD_CAN_NSJW            2u

#endif
