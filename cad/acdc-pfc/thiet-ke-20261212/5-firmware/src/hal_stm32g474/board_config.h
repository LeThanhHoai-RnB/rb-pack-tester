/* board_config.h - TAT CA nhung gi phu thuoc so do chan / cau hinh ngoai vi cua bo C (STM32G474VET6, LQFP100).
 *
 * !!! CHUA CHOT !!!  Schematic ghi ro so do chan cua U44 con TAM ("chot bang CubeMX").
 * Moi dong co chu [TAM] la GIA DINH cua phien firmware, chon sao cho moi tin hieu roi vao mot chan CO chuc nang do
 * theo tri nho ve datasheet STM32G474xE - PHAI doi chieu lai bang CubeMX truoc khi ve PCB bo C va truoc khi bien dich.
 * Khi so do chan chot: chi sua file nay (va bang kenh ADC), khong sua lop core. */
#ifndef BOARD_CONFIG_H
#define BOARD_CONFIG_H

/* ---------------- xung nhip ---------------- */
#define BRD_HSE_HZ              8000000u        /* Y1 8 MHz (schematic) */
#define BRD_SYSCLK_HZ           170000000u      /* PLL: /2 x85 /2, che do boost */
#define BRD_PLL_M               2u
#define BRD_PLL_N               85u

/* ---------------- HRTIM ----------------
 * fHRCK = 170 MHz x 32 / 2^CKPSC. CKPSC = 3 -> 680 MHz (1.47 ns).
 * Timer A..F dem len, chu ky 16 kHz = 42500 buoc; Master 32 kHz = 21250 buoc: su kien chu ky Master roi dung vao
 * dau va giua chu ky cua A..F -> kich ADC + cap nhat thanh ghi so sanh (cap nhat kep). */
#define BRD_HRTIM_CKPSC         3u
#define BRD_HRTIM_FHRCK_HZ      680000000u
#define BRD_HRTIM_PER           42500u          /* 680e6 / 16e3 */
#define BRD_HRTIM_MPER          21250u          /* 680e6 / 32e3 */
#define BRD_HRTIM_CMP_MIN       24u             /* gia tri so sanh nho nhat hop le voi CKPSC = 3 (kiem lai RM0440) */
#define BRD_HRTIM_CMP_NEVER     0xFFF0u         /* > PER: khong bao gio trung -> khong tao su kien */
/* dead-time 1.5 us: tDTG = tHRTIM x 2^DTPRSC / 8; DTPRSC = 3 -> 1/170 MHz = 5.88 ns; 1.5 us = 255 buoc (toi da 511) */
#define BRD_HRTIM_DTPRSC        3u
#define BRD_HRTIM_DT_COUNTS     255u

/* Gan timer -> van (theo ten net trong C-netlist.txt: MCU_PWM_<van><pha>):
 *   pha A: Timer A ngo 1 = S1A (ngoai tren), ngo 2 = S3A (trong duoi, bu cua S1A)
 *          Timer B ngo 1 = S2A (trong tren), ngo 2 = S4A (ngoai duoi, bu cua S2A)
 *   pha B: Timer C / D,  pha C: Timer E / F  (cung quy tac) */
#define BRD_TIM_S1S3(ph)        ((ph) * 2u)         /* chi so sTimerxRegs: 0 = A, 2 = C, 4 = E */
#define BRD_TIM_S2S4(ph)        ((ph) * 2u + 1u)    /* 1 = B, 3 = D, 5 = F */

/* chan ngo ra HRTIM [TAM] */
/*   TA1 PA8  (AF13) MCU_PWM_1A     TA2 PA9  (AF13) MCU_PWM_3A
 *   TB1 PA10 (AF13) MCU_PWM_2A     TB2 PA11 (AF13) MCU_PWM_4A
 *   TC1 PB12 (AF13) MCU_PWM_1B     TC2 PB13 (AF13) MCU_PWM_3B
 *   TD1 PB14 (AF13) MCU_PWM_2B     TD2 PB15 (AF13) MCU_PWM_4B
 *   TE1 PC8  (AF3)  MCU_PWM_1C     TE2 PC9  (AF3)  MCU_PWM_3C
 *   TF1 PC6  (AF13) MCU_PWM_2C     TF2 PC7  (AF13) MCU_PWM_4C
 *   FLT1 PA12 (AF13) <- PWM_EN_OUTER (muc THAP = chot cung da cat) */
#define BRD_HRTIM_FLT_ACTIVE_LOW    1

/* ---------------- ADC [TAM] ----------------
 * 5 ADC lay mau dong thoi bang nhom injected, kich boi HRTIM ADC trigger 2 (su kien chu ky Master).
 *   ADC1: JSQ1 = IA,   JSQ2 = VGA        ADC2: JSQ1 = IB,   JSQ2 = VGB
 *   ADC3: JSQ1 = IC,   JSQ2 = VGC        ADC4: JSQ1 = VDCP, JSQ2 = IDC
 *   ADC5: JSQ1 = VDCN, JSQ2 = VOUT       nhom regular (kich mem): NTC1, NTC2 tren ADC5; NTC3 tren ADC3
 * So kenh da doi chieu voi bang chan cua phien thiet ke (1-schematic/so-do-chan-mcu.csv, theo datasheet
 * ST DS12288 Rev 6 bang 12) ngay 13/12/2026. Luu y: kenh 7..10 cua ADC3/4/5 la PD10..PD13 (K3..K6_CMD) -
 * KHONG duoc dung cac so kenh nay. Chua kiem bang CubeMX / tren chip. */
#define BRD_ADC1_CH_IA          1u      /* PA0 */
#define BRD_ADC1_CH_VGA         2u      /* PA1 */
#define BRD_ADC2_CH_IB          3u      /* PA6 */
#define BRD_ADC2_CH_VGB         4u      /* PA7 */
#define BRD_ADC3_CH_IC          12u     /* PB0 */
#define BRD_ADC3_CH_VGC         1u      /* PB1 */
#define BRD_ADC4_CH_VDCP        1u      /* PE14 */
#define BRD_ADC4_CH_IDC         2u      /* PE15 */
#define BRD_ADC5_CH_VDCN        14u     /* PE10 = ADC345_IN14 */
#define BRD_ADC5_CH_VOUT        15u     /* PE11 = ADC345_IN15 */
#define BRD_ADC5_CH_NTC1        16u     /* PE12 = ADC345_IN16 */
#define BRD_ADC5_CH_NTC2        6u      /* PE8 = ADC345_IN6 */
#define BRD_ADC3_CH_NTC3        2u      /* PE9 = ADC3_IN2 (chan nay KHONG co tren ADC5) */
#define BRD_ADC_JEXTSEL_HRTIM_TRG2   19u    /* [TAM] ma chon nguon kich injected = hrtim_adc_trg2; PHAI tra bang JEXTSEL trong RM0440 cho tung ADC */
#define BRD_ADC_SMP_FAST        2u      /* 12.5 chu ky ADC (kiem voi tro khang nguon 100 Ohm + 10 nF) */

/* ---------------- GPIO [TAM] ---------------- */
/* ngo ra (muc cao = tich cuc, tru cac chan co dau #) */
#define BRD_PORT_K              GPIOD
#define BRD_PIN_K1_CMD          8u
#define BRD_PIN_K2_CMD          9u
#define BRD_PIN_K3_CMD          10u
#define BRD_PIN_K4_CMD          11u
#define BRD_PIN_K5_CMD          12u
#define BRD_PIN_K6_CMD          13u
#define BRD_PORT_CTL            GPIOD
#define BRD_PIN_FLT_RST_N       14u     /* FLT_RST#  : THAP = xoa chot */
#define BRD_PIN_DRV_RST_N       15u     /* DRV_RST#  : THAP = xoa loi driver */
#define BRD_PORT_LED            GPIOE
#define BRD_PIN_LED_RUN         0u
#define BRD_PIN_LED_FLT         1u
/* ngo vao */
#define BRD_PORT_IN             GPIOE
#define BRD_PIN_EPO_OK          2u      /* cao = vong EPO kin (opto U46 dan) - kiem lai cuc tinh */
#define BRD_PIN_K1_AUX          3u      /* cao = dong (chia ap 24 V -> 3.1 V) */
#define BRD_PIN_K3_AUX          4u
#define BRD_PIN_K4_AUX          5u
/* duong bao loi ve MCU (bo C sua 13/12/2026, so-do-chan-mcu.csv): cong D, muc THAP = loi (rieng FAULT_LATCHED: CAO = da cat).
 * Chua kiem tren bo: co can keo len trong chip hay mach ngoai da co. */
#define BRD_PORT_FLT            GPIOD
#define BRD_PIN_OC_FLT_N        2u
#define BRD_PIN_OV_FLT_N        3u
#define BRD_PIN_DRV_FLT_A_N     4u
#define BRD_PIN_DRV_FLT_B_N     5u
#define BRD_PIN_DRV_FLT_C_N     6u
#define BRD_PIN_FAULT_LATCHED   7u
#define BRD_PORT_ADDR           GPIOC
#define BRD_PIN_ADDR0           0u      /* DIP noi GND khi ON, keo len trong MCU -> doc dao */
/* ADDR1..3 = PC1..PC3 */
/* quat: TIM3_CH1 (PB4) PWM 25 kHz; FAN_TACH = PB5 (TIM3_CH2 hoac EXTI5) - chan do phien thiet ke dat tren PCB bo C.
 * UART go loi: USART3 TX/RX = PC10/PC11 (da dat tren PCB; firmware chua dung UART). */
#define BRD_FAN_PWM_HZ          25000u
#define BRD_FAN_PULSES_PER_REV  2u

/* ---------------- FDCAN1 [TAM]: PD0 RX, PD1 TX (AF9) ---------------- */
/* CAN 2.0 chuan 500 kbit/s tu 170 MHz: chia 20 -> 8.5 MHz, 17 tq: 1 + 13 + 3 (diem lay mau 82 %) */
#define BRD_CAN_PRESC           20u
#define BRD_CAN_TSEG1           13u
#define BRD_CAN_TSEG2           3u
#define BRD_CAN_SJW             2u

/* ---------------- watchdog ---------------- */
/* IWDG: LSI 32 kHz / 4 = 8 kHz, nap lai 80 -> 10 ms */
#define BRD_IWDG_PRESC          0u
#define BRD_IWDG_RELOAD         80u

/* ---------------- luu tham so trong flash [TAM] ----------------
 * STM32G474VET6: 512 kB, che do 2 bank (DBANK = 1) -> moi bank 256 kB = 128 trang 2 kB.
 * Dung 2 trang cuoi cua bank 2 (0x0807F000, 0x0807F800). File linker phai de trong vung nay. PHAI doi chieu RM0440. */
#define BRD_NVM_PAGE_SIZE       2048u
#define BRD_NVM_BANK2_BASE_OFS  0x40000u    /* bank 2 bat dau tai FLASH_BASE + 256 kB */
#define BRD_NVM_PAGE_A          126u        /* so trang trong bank 2 */
#define BRD_NVM_PAGE_B          127u

#endif
