/*
 * hal_glue_pfc.c — nối pfc_control (VOC) vào phần cứng STM32G4. CLEAN-ROOM (Red-Blue).
 * Vòng điều khiển chạy trong NGẮT ADC (lấy mẫu đồng bộ PWM ở F_SW): đọc e_abc/i_abc/vbus
 * -> pfc_step -> ghi 3 compare HRTIM (điều chế 3 pha + dead-time).
 */
#include "hal_glue_pfc.h"
#include "pfc_control.h"

static pfc_ctl_t g_pfc;
#define F_SW  20000.0f           /* tần số PWM/điều khiển (Hz) */

#if defined(STM32G4) || defined(USE_HAL_DRIVER)
#include "main.h"
extern ADC_HandleTypeDef   hadc1;     /* 7 kênh: ea,eb,ec,ia,ib,ic,vbus (scan + DMA) */
extern HRTIM_HandleTypeDef hhrtim1;   /* 3 timer cho 3 nhánh cầu */
extern FDCAN_HandleTypeDef hfdcan1;   /* (tùy) báo trạng thái về controller */
extern IWDG_HandleTypeDef  hiwdg;

#define HRTIM_PERIOD   8500u
/* hệ số quy đổi raw ADC -> V/A (TODO hiệu chuẩn theo mạch sensing của anh) */
#define ESCALE  0.30f
#define EOFFS   2048.0f
#define ISCALE  0.10f
#define IOFFS   2048.0f
#define VBSCALE 0.40f

static volatile uint16_t adc[7];   /* DMA */

static void set3(float da, float db, float dc){
    uint32_t pa=(uint32_t)(da*HRTIM_PERIOD), pb=(uint32_t)(db*HRTIM_PERIOD), pc=(uint32_t)(dc*HRTIM_PERIOD);
    __HAL_HRTIM_SETCOMPARE(&hhrtim1, HRTIM_TIMERINDEX_TIMER_A, HRTIM_COMPAREUNIT_1, pa);
    __HAL_HRTIM_SETCOMPARE(&hhrtim1, HRTIM_TIMERINDEX_TIMER_B, HRTIM_COMPAREUNIT_1, pb);
    __HAL_HRTIM_SETCOMPARE(&hhrtim1, HRTIM_TIMERINDEX_TIMER_C, HRTIM_COMPAREUNIT_1, pc);
}

void HAL_ADC_ConvCpltCallback(ADC_HandleTypeDef *hadc){
    if (hadc->Instance != hadc1.Instance) return;
    float e[3] = { (adc[0]-EOFFS)*ESCALE, (adc[1]-EOFFS)*ESCALE, (adc[2]-EOFFS)*ESCALE };
    float i[3] = { (adc[3]-IOFFS)*ISCALE, (adc[4]-IOFFS)*ISCALE, (adc[5]-IOFFS)*ISCALE };
    float vbus = adc[6]*VBSCALE;
    pfc_step(&g_pfc, e, i, vbus, 1.0f/F_SW);
    set3(g_pfc.duty_a, g_pfc.duty_b, g_pfc.duty_c);
}

void pfc_glue_start(void){
    pfc_cfg_t cfg; pfc_cfg_default(&cfg);
    pfc_init(&g_pfc, &cfg);
    /* TODO trình tự: precharge bus (qua điện trở) -> chờ vbus ~ đỉnh lưới -> đóng relay lưới
       -> bật ADC/HRTIM. Bảo vệ đảo pha/mất pha trước khi chạy. */
    HAL_ADC_Start_DMA(&hadc1, (uint32_t*)adc, 7);
    HAL_HRTIM_WaveformOutputStart(&hhrtim1,
        HRTIM_OUTPUT_TA1|HRTIM_OUTPUT_TA2|HRTIM_OUTPUT_TB1|HRTIM_OUTPUT_TB2|HRTIM_OUTPUT_TC1|HRTIM_OUTPUT_TC2);
    HAL_HRTIM_WaveformCounterStart(&hhrtim1,
        HRTIM_TIMERID_TIMER_A|HRTIM_TIMERID_TIMER_B|HRTIM_TIMERID_TIMER_C);
}

void pfc_glue_service(void){
    HAL_IWDG_Refresh(&hiwdg);
    /* TODO: báo vbus/trạng thái/fault về controller qua FDCAN nếu cần */
}
#else
void pfc_glue_start(void){ (void)g_pfc; }
void pfc_glue_service(void){}
#endif
