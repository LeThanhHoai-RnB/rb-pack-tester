/* board_scaling.h - he so doi ADC -> don vi SI.
 * !!! GIA DINH TAM: chua co schematic DC/DC. Kenh dong theo 1-phan-cung/giao-cho-firmware.md nhap 0
 * (Hall 1:2000 + dien tro 10 ohm, lech 1.65 V, nhu bo AC->DC); thang do ap la gia dinh cua phien firmware.
 * Khi phien phan cung chot mach do thi CHI sua file nay. KHONG phu thuoc vi dieu khien. */
#ifndef BOARD_SCALING_H
#define BOARD_SCALING_H

#define BRD_ADC_VREF        3.3f
#define BRD_ADC_FS          4096.0f
#define BRD_ADC_LSB_V       (BRD_ADC_VREF / BRD_ADC_FS)

/* dong cuon cam va dong pack: 1:2000 x 10 ohm = 5 mV/A quanh 1.65 V -> +-330 A toan thang */
#define BRD_IL_V_PER_A      0.005f
#define BRD_IPACK_V_PER_A   0.005f
/* ap nua bus: 0..550 V;  ap nua tu ra / tu ra: 0..1000 V;  ap pack (luong cuc): +-1000 V quanh 1.65 V;  ap bus truoc KB: 0..1100 V */
#define BRD_VHALF_V_PER_V   (3.3f / 550.0f)
#define BRD_VO_V_PER_V      (3.3f / 1000.0f)
#define BRD_VPACK_V_PER_V   (1.65f / 1000.0f)
#define BRD_VBIN_V_PER_V    (3.3f / 1100.0f)

#define BRD_K_IL            (BRD_ADC_LSB_V / BRD_IL_V_PER_A)       /* ~0.161 A / buoc */
#define BRD_K_IPACK         (BRD_ADC_LSB_V / BRD_IPACK_V_PER_A)
#define BRD_K_VHALF         (BRD_ADC_LSB_V / BRD_VHALF_V_PER_V)    /* ~0.134 V / buoc */
#define BRD_K_VO            (BRD_ADC_LSB_V / BRD_VO_V_PER_V)       /* ~0.244 V / buoc */
#define BRD_K_VPACK         (BRD_ADC_LSB_V / BRD_VPACK_V_PER_V)    /* ~0.488 V / buoc */
#define BRD_K_VBIN          (BRD_ADC_LSB_V / BRD_VBIN_V_PER_V)     /* ~0.269 V / buoc */

#define BRD_OFS_BIPOLAR     2048.0f
#define BRD_OFS_UNIPOLAR    0.0f

/* NTC 10k B3435, keo len 10k ve 3V3A (nhu bo AC->DC) */
#define BRD_NTC_RPULL       10000.0f
#define BRD_NTC_R25         10000.0f
#define BRD_NTC_B           3435.0f

#endif
