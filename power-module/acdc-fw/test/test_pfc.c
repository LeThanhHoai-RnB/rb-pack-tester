/*
 * test_pfc.c — unit-test PFC VOC bằng mô phỏng lưới 3 pha (PC gcc). CLEAN-ROOM (Red-Blue).
 * Build: gcc -Iinc src/pfc_control.c test/test_pfc.c -o test_pfc -lm && ./test_pfc
 * (Đã cross-check độc lập bằng C#/dotnet -> PASS: PLL khoá, bus ổn, PF~1, hai chiều.)
 */
#include "pfc_control.h"
#include <stdio.h>
#include <math.h>

#define TWO_PI 6.2831853f
static int fails=0;
#define CHK(c,n) do{ if(!(c)){printf("  FAIL %s\n",n);fails++;} else printf("  ok %s\n",n);}while(0)

int main(void){
    pfc_cfg_t cfg; pfc_cfg_default(&cfg);
    pfc_ctl_t s; pfc_init(&s,&cfg);

    float Vm=311, fg=50, L=2e-3f, R=0.1f, C=4700e-6f, dt=5e-5f;
    float i[3]={0,0,0}, vbus=750, thetaG=0.5f, iload=0;
    float eqA=0,vbA=0,iqA=0,idA=0,lockA=0; int n=0;
    int N=(int)(0.3f/dt);
    for (int k=0;k<N;k++){
        float t=k*dt;
        if (t>0.10f) iload=20;     /* tải rút 20A */
        if (t>0.20f) iload=-20;    /* DC/DC xả -> bơm vào bus (regen) */
        thetaG += TWO_PI*fg*dt; if (thetaG>=TWO_PI) thetaG-=TWO_PI;
        float e[3]={ Vm*cosf(thetaG), Vm*cosf(thetaG-TWO_PI/3), Vm*cosf(thetaG+TWO_PI/3) };
        pfc_step(&s,e,i,vbus,dt);
        float ua=(s.duty_a-0.5f)*vbus, ub=(s.duty_b-0.5f)*vbus, uc=(s.duty_c-0.5f)*vbus;
        i[0]+=(e[0]-ua-R*i[0])/L*dt; i[1]+=(e[1]-ub-R*i[1])/L*dt; i[2]+=(e[2]-uc-R*i[2])/L*dt;
        float pdc=ua*i[0]+ub*i[1]+uc*i[2];
        vbus += ((pdc/vbus)-iload)/C*dt; if (vbus<50) vbus=50;
        if (t>0.28f){ eqA+=fabsf(s.eq); vbA+=vbus; iqA+=s.iq; idA+=s.id;
                      lockA+=cosf(s.theta-thetaG); n++; }
    }
    eqA/=n; vbA/=n; iqA/=n; idA/=n; lockA/=n;
    printf("  PLL |eq|=%.2f cos(θ-θg)=%.3f | Bus=%.1fV id=%.1f iq=%.1f\n", eqA, lockA, vbA, idA, iqA);
    CHK(lockA>0.98f, "PLL khoá lưới");
    CHK(fabsf(vbA-750)<15, "Bus ổn ~750V (có regen)");
    CHK(fabsf(iqA)<10, "PF~1 (iq~0)");
    CHK(idA<0, "hai chiều: regen -> id âm");

    printf(fails?"\n== CO LOI ==\n":"\n== PASS ==\n");
    return fails?1:0;
}
