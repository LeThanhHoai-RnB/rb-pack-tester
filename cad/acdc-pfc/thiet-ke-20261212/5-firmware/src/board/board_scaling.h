/* board_scaling.h - he so doi ADC -> don vi SI, tinh tu tri so linh kien trong schematic (bo S + bo C, trang 3).
 * KHONG phu thuoc vi dieu khien (dung duoc ca tren may tinh).
 * CHUA CHOT: do loi cua khuech dai cach ly (U17..U27) chua co ma linh kien -> gia dinh = 1.
 *
 * !!! PHAT HIEN CAN PHIEN THIET KE XEM LAI (mach do dong, U29/U31/U33/U35):
 *   Theo netlist: Hall 1:2000 -> R tai 10 Ohm (5 mV/A) -> 1k + 10k vao IN+, 10k tu VREF 1.65 V vao IN+, op-amp dem.
 *   Tinh ra: V_adc = 0.864 V + 2.381 mV/A  (tam 0.864 V, KHONG phai 1.65 V).
 *   Nhung nguong so sanh qua dong OC_REFP/OC_REFN = 2.124 V / 1.176 V chi khop +-190 A neu V_adc = 1.65 V + 2.5 mV/A.
 *   Voi mach hien tai, o dong 0 A dien ap 0.864 V < 1.176 V -> OC_FLT# se bao loi lien tuc.
 *   Firmware dung Y DINH THIET KE (1.65 V + 2.5 mV/A). Offset dong duoc tu chuan luc khoi dong nen chi do loi phu thuoc mach. */
#ifndef BOARD_SCALING_H
#define BOARD_SCALING_H

#define BRD_ADC_VREF        3.3f
#define BRD_ADC_FS          4096.0f
#define BRD_ADC_LSB_V       (BRD_ADC_VREF / BRD_ADC_FS)

#define BRD_ISO_GAIN        1.0f                       /* GIA DINH */
#define BRD_DIFF_GAIN       1.5f                       /* 15k / 10k */
#define BRD_DIV_VG          (4.02e3f / 2004.02e3f)     /* 5 x 400k + 4k02 */
#define BRD_DIV_VHALF       (6.2e3f / 2006.2e3f)       /* 5 x 400k + 6k2 */
#define BRD_DIV_VOUT        (3.3e3f / 2003.3e3f)       /* 5 x 400k + 3k3 */

#define BRD_HALL_RATIO      2000.0f
#define BRD_HALL_BURDEN     10.0f
#define BRD_I_STAGE_GAIN    0.5f                       /* y dinh thiet ke, xem canh bao tren */
#define BRD_I_V_PER_A       (BRD_HALL_BURDEN / BRD_HALL_RATIO * BRD_I_STAGE_GAIN)   /* 2.5 mV/A */

/* don vi SI tren moi buoc ADC */
#define BRD_K_I             (BRD_ADC_LSB_V / BRD_I_V_PER_A)                               /* ~0.3223 A */
#define BRD_K_VG            (BRD_ADC_LSB_V / (BRD_ISO_GAIN * BRD_DIFF_GAIN * BRD_DIV_VG))    /* ~0.2678 V */
#define BRD_K_VHALF         (BRD_ADC_LSB_V / (BRD_ISO_GAIN * BRD_DIFF_GAIN * BRD_DIV_VHALF)) /* ~0.1738 V */
#define BRD_K_VOUT          (BRD_ADC_LSB_V / (BRD_ISO_GAIN * BRD_DIFF_GAIN * BRD_DIV_VOUT))  /* ~0.3261 V */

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
