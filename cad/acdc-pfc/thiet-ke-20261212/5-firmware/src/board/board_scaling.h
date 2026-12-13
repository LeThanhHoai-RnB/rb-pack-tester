/* board_scaling.h - he so doi ADC -> don vi SI, tinh tu tri so linh kien trong schematic (bo S + bo C, trang 3).
 * KHONG phu thuoc vi dieu khien (dung duoc ca tren may tinh).
 * CHUA CHOT: do loi cua khuech dai cach ly (U17..U27) chua co ma linh kien -> gia dinh = 1.
 *
 * Mach do dong (U29/U31/U33/U35): Hall 1:2000 -> R tai 10 Ohm (5 mV/A) -> tang dich muc.
 *   Phien thiet ke da sua 13/12/2026 (TOM-TAT.md muc 5n): dien tro dich muc 11 k noi +3V3A -> V_adc = 1.65 V + 2.5 mV/A,
 *   khop nguong so sanh qua dong OC_REFP / OC_REFN = 2.124 V / 1.176 V (+-190 A). Truoc do la 0.864 V + 2.381 mV/A (sai).
 *   Cac he so duoi day von da theo 1.65 V + 2.5 mV/A nen KHONG doi. Offset dong van duoc tu chuan luc khoi dong. */
#ifndef BOARD_SCALING_H
#define BOARD_SCALING_H

#define BRD_ADC_VREF        3.3f
#define BRD_ADC_FS          4096.0f
#define BRD_ADC_LSB_V       (BRD_ADC_VREF / BRD_ADC_FS)

#define BRD_ISO_GAIN        1.0f                       /* GIA DINH */
#define BRD_DIFF_GAIN       1.5f                       /* 15k / 10k */
/* 13/12/2026 (TOM-TAT.md muc 5as, ho so 24 muc A4): 5 dien tro cao ap doi 400k -> 402k (tong 2.01 MOhm) */
#define BRD_DIV_VG          (4.02e3f / 2014.02e3f)     /* 5 x 402k + 4k02 */
#define BRD_DIV_VHALF       (6.2e3f / 2016.2e3f)       /* 5 x 402k + 6k2 */
#define BRD_DIV_VOUT        (3.3e3f / 2013.3e3f)       /* 5 x 402k + 3k3 */

#define BRD_HALL_RATIO      2000.0f
#define BRD_HALL_BURDEN     10.0f
#define BRD_I_STAGE_GAIN    0.5f                       /* 10k / (10k + 10k) sau khi sua mach, xem ghi chu tren */
#define BRD_I_V_PER_A       (BRD_HALL_BURDEN / BRD_HALL_RATIO * BRD_I_STAGE_GAIN)   /* 2.5 mV/A */

/* don vi SI tren moi buoc ADC */
#define BRD_K_I             (BRD_ADC_LSB_V / BRD_I_V_PER_A)                               /* ~0.3223 A */
#define BRD_K_VG            (BRD_ADC_LSB_V / (BRD_ISO_GAIN * BRD_DIFF_GAIN * BRD_DIV_VG))    /* ~0.2691 V */
#define BRD_K_VHALF         (BRD_ADC_LSB_V / (BRD_ISO_GAIN * BRD_DIFF_GAIN * BRD_DIV_VHALF)) /* ~0.1747 V */
#define BRD_K_VOUT          (BRD_ADC_LSB_V / (BRD_ISO_GAIN * BRD_DIFF_GAIN * BRD_DIV_VOUT))  /* ~0.3277 V */

#define BRD_OFS_BIPOLAR     2048.0f                    /* 1.65 V */
#define BRD_OFS_UNIPOLAR    0.0f

/* chieu duong cua cam bien (+1 / -1): PHAI kiem luc bring-up */
#define BRD_SIGN_IAC        (+1.0f)                    /* duong = dong tu cau ra luoi */
#define BRD_SIGN_IDC        (+1.0f)                    /* duong = dong tu bus ra tang DC/DC */

/* NTC 10k B3435, keo len 10k 0.1 % ve 3V3A */
#define BRD_NTC_RPULL       10000.0f
#define BRD_NTC_R25         10000.0f
#define BRD_NTC_B           3435.0f

#endif
