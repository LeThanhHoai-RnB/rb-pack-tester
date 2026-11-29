/*
 * hal_glue_dcdc.c — nối control_loop (CC/CV/CP) vào phần cứng STM32G4. CLEAN-ROOM (Red-Blue).
 * Vòng điều khiển chạy trong NGẮT ADC (kết thúc chuyển đổi, trigger bởi HRTIM ở F_SW).
 *
 * Biên dịch TRONG project CubeMX G4 (có stm32g4xx_hal.h). Ngoài project, phần #if là chủ ý.
 */
#include "hal_glue_dcdc.h"
#include "control_loop.h"
#include "comm_proto.h"

/* trạng thái dùng chung ISR/main */
static dcdc_ctl_t  g_ctl;
static dcdc_cmd_t  g_cmd;
static volatile float g_v, g_i;   /* đo gần nhất */

#define F_SW   50000.0f           /* tần số chuyển mạch/điều khiển (Hz) — theo thiết kế của anh */

/* ==== chỉ biên dịch trong project có HAL G4 ==== */
#if defined(STM32G4) || defined(USE_HAL_DRIVER)
#include "main.h"
extern ADC_HandleTypeDef   hadc1;     /* đo V bus-out + I (2 kênh, scan) */
extern HRTIM_HandleTypeDef hhrtim1;
extern FDCAN_HandleTypeDef hfdcan1;
extern IWDG_HandleTypeDef  hiwdg;

/* CấU HÌNH theo mạch của anh: kênh ADC, hệ số quy đổi raw->V/A, timer/compare HRTIM */
#define HRTIM_TIMER    HRTIM_TIMERINDEX_TIMER_A
#define HRTIM_CMP      HRTIM_COMPAREUNIT_1
#define HRTIM_PERIOD   27200u          /* chu kỳ HRTIM (tùy F_SW & clock) */
#define ADC_VSCALE     0.25f           /* raw->V  (TODO đo hiệu chuẩn) */
#define ADC_ISCALE     0.05f           /* raw->A  */
#define ADC_IOFFSET    2048.0f         /* offset dòng hai chiều (giữa thang) */

static volatile uint16_t adc_buf[2];   /* DMA: [0]=V, [1]=I */

static void set_duty(float duty){
    if (duty < 0) duty = 0; if (duty > 1) duty = 1;
    uint32_t cmp = (uint32_t)(duty * HRTIM_PERIOD);
    __HAL_HRTIM_SETCOMPARE(&hhrtim1, HRTIM_TIMER, HRTIM_CMP, cmp);
}

/* NGẮT: ADC chuyển đổi xong (trigger bởi HRTIM mỗi chu kỳ) -> 1 bước điều khiển */
void HAL_ADC_ConvCpltCallback(ADC_HandleTypeDef *hadc){
    if (hadc->Instance != hadc1.Instance) return;
    float v = adc_buf[0] * ADC_VSCALE;
    float i = (adc_buf[1] - ADC_IOFFSET) * ADC_ISCALE;
    g_v = v; g_i = i;
    float duty = dcdc_ctl_step(&g_ctl, &g_cmd, v, i, 1.0f/F_SW);
    set_duty(duty);
}

/* NGẮT CAN: nhận lệnh từ controller -> cập nhật g_cmd */
void HAL_FDCAN_RxFifo0Callback(FDCAN_HandleTypeDef *h, uint32_t its){
    if ((its & FDCAN_IT_RX_FIFO0_NEW_MESSAGE) == 0) return;
    FDCAN_RxHeaderTypeDef rh; uint8_t d[8];
    while (HAL_FDCAN_GetRxFifoFillLevel(h, FDCAN_RX_FIFO0) > 0){
        if (HAL_FDCAN_GetRxMessage(h, FDCAN_RX_FIFO0, &rh, d) != HAL_OK) break;
        /* chỉ nhận ID lệnh của module này (filter trong CubeMX) */
        comm_parse_cmd(d, (int)(rh.DataLength >> 16), &g_cmd); /* DataLength: mã DLC tùy HAL ver */
    }
}

void dcdc_glue_start(void){
    dcdc_gains_t g; dcdc_gains_default(&g);
    dcdc_ctl_init(&g_ctl, &g);
    g_cmd.dir=DIR_CHARGE; g_cmd.i_set=0; g_cmd.v_set=0; g_cmd.p_set=0;
    g_cmd.i_limit=200; g_cmd.v_limit=1000; g_cmd.enable=false;  /* chờ lệnh enable */
    HAL_ADC_Start_DMA(&hadc1, (uint32_t*)adc_buf, 2);
    /* HRTIM start output + timer (dead-time cấu hình trong CubeMX) */
    HAL_HRTIM_WaveformOutputStart(&hhrtim1, HRTIM_OUTPUT_TA1 | HRTIM_OUTPUT_TA2);
    HAL_HRTIM_WaveformCounterStart(&hhrtim1, HRTIM_TIMERID_TIMER_A);
    HAL_FDCAN_ActivateNotification(&hfdcan1, FDCAN_IT_RX_FIFO0_NEW_MESSAGE, 0);
    HAL_FDCAN_Start(&hfdcan1);
}

void dcdc_glue_service(void){
    /* gửi đo về controller (ID đo của module) định kỳ */
    static uint32_t last=0; uint32_t now=HAL_GetTick();
    if (now - last >= 20){ last = now;
        uint8_t d[8] = {0}; comm_build_meas(d, g_v, g_i);
        FDCAN_TxHeaderTypeDef th = {0};
        th.Identifier = 0x281;            /* = HW_DCDC_RXID của controller cho module này */
        th.IdType = FDCAN_EXTENDED_ID; th.TxFrameType = FDCAN_DATA_FRAME;
        th.DataLength = FDCAN_DLC_BYTES_8;
        HAL_FDCAN_AddMessageToTxFifoQ(&hfdcan1, &th, d);
    }
    HAL_IWDG_Refresh(&hiwdg);
}
#else
void dcdc_glue_start(void){ (void)g_ctl; (void)g_cmd; (void)g_v; (void)g_i; }
void dcdc_glue_service(void){}
#endif
