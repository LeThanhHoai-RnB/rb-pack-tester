/*
 * test_control.c — unit-test vòng CC/CV/CP bằng mô phỏng sạc pin (PC gcc). CLEAN-ROOM.
 * Build: gcc -Iinc src/control_loop.c test/test_control.c -o test_control && ./test_control
 * (Đã cross-check độc lập bằng C#/dotnet -> PASS.)
 */
#include "control_loop.h"
#include <stdio.h>
#include <math.h>

static int fails=0;
#define CHK(c,n) do{ if(!(c)){printf("  FAIL %s\n",n);fails++;} else printf("  ok %s\n",n);}while(0)

int main(void){
    dcdc_gains_t g; dcdc_gains_default(&g);
    dcdc_ctl_t c; dcdc_ctl_init(&c, &g);
    dcdc_cmd_t cmd = { DIR_CHARGE, 100.0f, 700.0f, 0.0f, 150.0f, 750.0f, true };

    /* plant: di/dt=(duty*Vbus - Vterm - i*Resr)/L ; Vterm=Voc+i*Rint ; Voc+=i*dt/Cap */
    float Vbus=800, L=1e-3f, Resr=0.02f, Rint=0.02f, Cap=2.0f, dt=1e-4f;
    float Voc=600, i=0, iCC=0; int nCC=0; float lastV=0,lastI=0; int lastMode=0;
    for (int k=0;k<200000;k++){
        float Vterm=Voc+i*Rint;
        float duty=dcdc_ctl_step(&c,&cmd,Vterm,i,dt);
        float di=(duty*Vbus - Vterm - i*Resr)/L;
        i += di*dt; if(i<0)i=0;
        Voc += i*dt/Cap;
        if (Vterm<690.0f && k>2000){ iCC+=i; nCC++; }
        lastV=Vterm; lastI=i; lastMode=c.active;
    }
    if(nCC) iCC/=nCC;
    printf("  CC dòng tb=%.1f A | cuối: V=%.1f I=%.1f mode=%s\n", iCC, lastV, lastI, dcdc_mode_name(lastMode));
    CHK(fabsf(iCC-100.0f)<5.0f, "CC giữ ~100A");
    CHK(lastV<=702.0f, "CV giữ ~700V");
    CHK(lastI<100.0f, "CV dòng giảm");
    CHK(lastMode==1, "cuối ở CV");

    dcdc_ctl_t c2; dcdc_ctl_init(&c2,&g);
    float d=dcdc_ctl_step(&c2,&cmd, 760.0f, 10.0f, dt);
    CHK(d==0.0f && c2.tripped, "trip khi V>vLim");

    printf(fails?"\n== CO LOI ==\n":"\n== PASS ==\n");
    return fails?1:0;
}
