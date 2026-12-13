/* main.c - CHUA BIEN DICH. Ghep lop core voi phan cung STM32G474.
 *   ngat ADC5 (JEOS, 32 kHz, uu tien cao nhat): doc ADC -> afe_app_fast -> nap gia tri so sanh HRTIM
 *   vong chinh: moi 1 ms (dem tu ngat) -> doc ngo vao, CAN, afe_app_slow, ghi ngo ra, nap watchdog
 * Con thieu (lay tu CubeMX khi chot chan): startup_stm32g474xx.s, system_stm32g4xx.c, file linker, cau hinh EXTI cho FAN_TACH. */
#include "stm32g474xx.h"
#include "board_config.h"
#include "hal.h"

static afe_app_t g_app;
static volatile uint32_t g_slow_due;

void ADC5_IRQHandler(void)
{
    static uint32_t div = 0u;
    afe_fast_in_t in;
    afe_fast_out_t out;

    ADC5->ISR = ADC_ISR_JEOS;
    hal_adc_read_fast(in.adc);
    in.adc[10] = 0u; in.adc[11] = 0u;
    in.hw_trip = hal_hrtim_fault_active();
    afe_app_fast(&g_app, &in, &out);
    hal_hrtim_write(out.duty, out.pwm_enable);
    if (++div >= AFE_SLOW_DIV) { div = 0u; g_slow_due++; }
}

int main(void)
{
    static uint16_t ntc[4] = { 2048u, 2048u, 2048u, 0u };
    afe_slow_in_t sin;
    afe_slow_out_t sout;
    afe_can_frame_t rx, tx[4];
    static uint8_t nvm_buf[AFE_NVM_MAX_BYTES];
    uint32_t n, i;

    hal_clock_init();
    hal_io_init();                       /* moi cuon day o muc 0 */
    afe_app_init(&g_app);
    (void)afe_nvm_load(&g_app, nvm_buf, hal_flash_load(nvm_buf, sizeof(nvm_buf)));   /* khong co ban hop le -> mac dinh + canh bao */
    hal_can_init(hal_addr_read());
    hal_hrtim_init();                    /* ngo ra van bi cam */
    hal_adc_init();
    hal_hrtim_start();                   /* tu day co ngat 32 kHz */
    hal_wdg_start();

    for (;;) {
        if (g_slow_due == 0u) continue;
        __disable_irq(); g_slow_due--; __enable_irq();

        hal_adc_ntc_poll(ntc);
        sin.adc_ntc[0] = ntc[0]; sin.adc_ntc[1] = ntc[1]; sin.adc_ntc[2] = ntc[2]; sin.adc_ntc[3] = 0u;
        sin.din = hal_io_read();
        sin.addr = hal_addr_read();
        sin.fan_rpm = hal_fan_rpm();

        while (hal_can_rx(&rx)) afe_can_rx(&g_app, &rx);
        afe_app_slow(&g_app, &sin, &sout);
        hal_io_write(sout.dout);
        hal_fan_set(sout.fan_duty);
        n = afe_can_tx(&g_app, tx, 4u);
        for (i = 0; i < n; i++) (void)hal_can_tx(&tx[i]);
        if (sout.wdg_kick) hal_wdg_kick();

        /* luu tham so: core chi dat yeu cau khi khoa xung va dang STANDBY / FAULT. Ghi flash mat ~25 ms:
         * tac vu cham bi tre trong luc do (ngat 32 kHz van chay vi ma nam o bank 1). */
        n = afe_nvm_save_begin(&g_app, nvm_buf, sizeof(nvm_buf));
        if (n) {
            int ok = hal_flash_store(nvm_buf, n);
            __disable_irq(); g_slow_due = 0u; __enable_irq();          /* bo cac nhip 1 ms bi don lai */
            hal_wdg_kick();
            afe_nvm_save_end(&g_app, ok);
        }
    }
}
