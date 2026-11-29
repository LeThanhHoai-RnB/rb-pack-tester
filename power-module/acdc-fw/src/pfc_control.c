/*
 * pfc_control.c — VOC cho AC/DC PFC hai chiều (OS-free). CLEAN-ROOM (Red-Blue).
 */
#include "pfc_control.h"
#include <math.h>

#ifndef M_PI
#define M_PI 3.14159265358979f
#endif
#define TWO_PI (2.0f*M_PI)

static float clampf(float x, float lo, float hi){ return x<lo?lo:(x>hi?hi:x); }
static void pi2_init(pi2_t *p, float kp, float ki, float lo, float hi){ p->kp=kp;p->ki=ki;p->integ=0;p->imin=lo;p->imax=hi; }
static float pi2_step(pi2_t *p, float err, float dt){
    p->integ = clampf(p->integ + p->ki*err*dt, p->imin, p->imax);
    return clampf(p->kp*err + p->integ, p->imin, p->imax);
}

void pfc_cfg_default(pfc_cfg_t *c){
    c->pll_kp=180.0f; c->pll_ki=3200.0f;    /* PLL ~ băng thông vài chục Hz */
    c->kp_i=10.0f; c->ki_i=2000.0f;         /* vòng dòng */
    c->kp_v=2.0f;  c->ki_v=40.0f;           /* vòng bus (chậm hơn) */
    c->L=2e-3f; c->f_grid=50.0f;
    c->vbus_ref=750.0f; c->id_lim=200.0f;
}

void pfc_init(pfc_ctl_t *s, const pfc_cfg_t *cfg){
    s->pll_kp=cfg->pll_kp; s->pll_ki=cfg->pll_ki; s->pll_integ=0;
    s->omega0 = TWO_PI*cfg->f_grid; s->omega=s->omega0; s->theta=0;
    pi2_init(&s->id_pi, cfg->kp_i, cfg->ki_i, -1e6f, 1e6f);
    pi2_init(&s->iq_pi, cfg->kp_i, cfg->ki_i, -1e6f, 1e6f);
    pi2_init(&s->bus_pi, cfg->kp_v, cfg->ki_v, -cfg->id_lim, cfg->id_lim); /* ra = id_ref */
    s->L=cfg->L; s->vbus_ref=cfg->vbus_ref; s->id_lim=cfg->id_lim;
    s->id=s->iq=s->ed=s->eq=0; s->vbus=0; s->duty_a=s->duty_b=s->duty_c=0.5f; s->tripped=false;
}

/* Clarke (amplitude-invariant) */
static void clarke(const float x[3], float *al, float *be){
    *al = (2.0f/3.0f)*(x[0] - 0.5f*x[1] - 0.5f*x[2]);
    *be = (1.0f/sqrtf(3.0f))*(x[1] - x[2]);
}
static void park(float al, float be, float th, float *d, float *q){
    float c=cosf(th), s=sinf(th);
    *d = al*c + be*s;
    *q = -al*s + be*c;
}
static void inv_park(float d, float q, float th, float *al, float *be){
    float c=cosf(th), s=sinf(th);
    *al = d*c - q*s;
    *be = d*s + q*c;
}

void pfc_step(pfc_ctl_t *s, const float e_abc[3], const float i_abc[3], float vbus, float dt){
    s->vbus = vbus;
    /* 1. Clarke */
    float eal,ebe,ial,ibe; clarke(e_abc,&eal,&ebe); clarke(i_abc,&ial,&ibe);
    /* 2. PLL: Park áp lưới bằng theta; khoá eq->0.
       CHUẨN HOÁ sai số theo biên áp lưới -> eq_n = sin(θg-θ) ∈ [-1,1] (gain PLL không phụ thuộc mức áp). */
    float ed,eq; park(eal,ebe,s->theta,&ed,&eq);
    float emag = sqrtf(eal*eal + ebe*ebe);
    float eqn = (emag > 1.0f) ? eq/emag : eq;
    s->pll_integ += s->pll_ki*eqn*dt;
    s->omega = s->omega0 + s->pll_kp*eqn + s->pll_integ;
    s->theta += s->omega*dt;
    if (s->theta >= TWO_PI) s->theta -= TWO_PI;
    else if (s->theta < 0) s->theta += TWO_PI;
    s->ed=ed; s->eq=eq;
    /* 3. Park dòng */
    float id,iq; park(ial,ibe,s->theta,&id,&iq);
    s->id=id; s->iq=iq;
    /* 4. vòng bus -> id_ref (bus cao -> cần xả về lưới -> id_ref âm) */
    float id_ref = pi2_step(&s->bus_pi, s->vbus_ref - vbus, dt);
    float iq_ref = 0.0f;   /* PF~1 */
    /* 5. vòng dòng dq + decoupling + feedforward
       di_d/dt = (ed - ud + wL*iq)/L ; đặt ud = ed + wL*iq - X_d, X_d=PI(id_ref-id) */
    float wL = s->omega * s->L;
    float xd = pi2_step(&s->id_pi, id_ref - id, dt);
    float xq = pi2_step(&s->iq_pi, iq_ref - iq, dt);
    float ud = ed + wL*iq - xd;
    float uq = eq - wL*id - xq;
    /* 6. inverse Park/Clarke -> u_abc, điều chế theo vbus */
    float ual,ube; inv_park(ud,uq,s->theta,&ual,&ube);
    float ua = ual;
    float ub = -0.5f*ual + (sqrtf(3.0f)/2.0f)*ube;
    float uc = -0.5f*ual - (sqrtf(3.0f)/2.0f)*ube;
    float half = 0.5f*(vbus>1.0f?vbus:1.0f);
    s->duty_a = clampf(0.5f + ua/(2.0f*half), 0.0f, 1.0f);
    s->duty_b = clampf(0.5f + ub/(2.0f*half), 0.0f, 1.0f);
    s->duty_c = clampf(0.5f + uc/(2.0f*half), 0.0f, 1.0f);
}

float pfc_theta(const pfc_ctl_t *s){ return s->theta; }
