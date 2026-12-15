/* main.c - ghep lop core voi phan cung STM32G474. DA BIEN DICH THU, CHUA lien ket, CHUA chay tren chip.
 *   ngat ADC5 (JEOS, 32 kHz, uu tien cao nhat): doc ADC -> dcd_app_fast -> nap gia tri so sanh HRTIM
 *   vong chinh: moi 1 ms (dem tu ngat) -> doc ngo vao, CAN, dcd_app_slow, ghi ngo ra, nap watchdog
 * Con thieu (lay tu CubeMX khi chot chan): startup_stm32g474xx.s, system_stm32g4xx.c, file linker.
 * Chua co: luu tham so / hieu chuan vao flash (ParReq / ParRsp chua lam). */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

static dcd_app_t g_app;
static volatile uint32_t g_slow_due;

void ADC5_IRQHandler(void)
{
    static uint32_t div = 0u;
    dcd_fast_in_t in;
    dcd_fast_out_t out;

    ADC5->ISR = ADC_ISR_JEOS;
    in.adc[11] = 0u;
    hal_adc_read_fast(in.adc);
    in.hw_trip = hal_hrtim_fault_active();
    dcd_app_fast(&g_app, &in, &out);
    hal_hrtim_write(out.duty, out.pwm_enable);
    if (++div >= DCD_SLOW_DIV) { div = 0u; g_slow_due++; }
}

int main(void)
{
    static uint16_t ntc[4] = { 2048u, 2048u, 2048u, 2048u };
    dcd_slow_in_t sin;
    dcd_slow_out_t sout;
    dcd_can_frame_t rx, tx[4];
    uint32_t n, i;

    hal_clock_init();
    hal_io_init();                       /* moi cuon day o muc 0 */
    dcd_app_init(&g_app);
    hal_can_init();
    hal_hrtim_init();                    /* ngo ra van bi cam */
    hal_adc_init();
    hal_comp_init();                     /* bo so sanh ap ra (F-27); nguong cao nhat cho toi khi loi dat */
    hal_hrtim_start();                   /* tu day co ngat 32 kHz */
    hal_wdg_start();

    for (;;) {
        if (g_slow_due == 0u) continue;
        __disable_irq(); g_slow_due--; __enable_irq();

        hal_adc_ntc_poll(ntc);
        for (i = 0; i < 4u; i++) sin.adc_ntc[i] = ntc[i];
        sin.din = hal_io_read();
        sin.addr = hal_addr_read();
        sin.fan_rpm = hal_fan_rpm();

        while (hal_can_rx(&rx)) dcd_can_rx(&g_app, &rx);
        dcd_app_slow(&g_app, &sin, &sout);
        hal_io_write(sout.dout);
        hal_comp_set(sout.vo_trip);
        if (sout.dout & DCD_DO_FLT_RST) hal_comp_clear();
        hal_fan_set(sout.fan_duty);
        n = dcd_can_tx(&g_app, tx, 4u);
        for (i = 0; i < n; i++) (void)hal_can_tx(&tx[i]);
        if (sout.wdg_kick) hal_wdg_kick();
    }
}
