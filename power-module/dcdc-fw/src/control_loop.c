/*
 * control_loop.c — CC/CV/CP đa tầng min-select + anti-windup. CLEAN-ROOM (Red-Blue).
 * Thuần C (OS-free) -> unit-test + chạy ở ngắt điều khiển trên MCU (G4/HRTIM).
 */
#include "control_loop.h"

static float clampf(float x, float lo, float hi){ return x<lo?lo:(x>hi?hi:x); }

void pi_init(pi_t *p, float kp, float ki, float lo, float hi){
    p->kp=kp; p->ki=ki; p->out_min=lo; p->out_max=hi; p->integ=0.0f;
}
void pi_reset(pi_t *p){ p->integ=0.0f; }
float pi_out(const pi_t *p, float err){
    return clampf(p->kp*err + p->integ, p->out_min, p->out_max);
}
void pi_accum(pi_t *p, float err, float dt){
    p->integ = clampf(p->integ + p->ki*err*dt, p->out_min, p->out_max);
}

void dcdc_gains_default(dcdc_gains_t *g){
    /* GIÁ TRỊ MẪU — phải tune theo topo/tần số/cảm biến thật. Chỉ để test logic. */
    g->kp_i=0.002f; g->ki_i=0.5f;    /* vòng dòng nhanh */
    g->kp_v=0.001f; g->ki_v=0.2f;    /* vòng áp chậm hơn */
    g->kp_p=1e-6f;  g->ki_p=2e-4f;   /* vòng công suất */
    g->duty_min=0.0f; g->duty_max=1.0f;
}

void dcdc_ctl_init(dcdc_ctl_t *c, const dcdc_gains_t *g){
    pi_init(&c->cc, g->kp_i, g->ki_i, g->duty_min, g->duty_max);
    pi_init(&c->cv, g->kp_v, g->ki_v, g->duty_min, g->duty_max);
    pi_init(&c->cp, g->kp_p, g->ki_p, g->duty_min, g->duty_max);
    c->active=0; c->duty=0.0f; c->tripped=false;
}

float dcdc_ctl_step(dcdc_ctl_t *c, const dcdc_cmd_t *cmd, float v_meas, float i_meas, float dt){
    /* bảo vệ cứng: vượt trần -> cắt (duty=0), xả tích phân */
    if (!cmd->enable || v_meas > cmd->v_limit || i_meas > cmd->i_limit){
        c->tripped = (v_meas > cmd->v_limit || i_meas > cmd->i_limit);
        pi_reset(&c->cc); pi_reset(&c->cv); pi_reset(&c->cp);
        c->duty = 0.0f; return 0.0f;
    }
    c->tripped = false;

    /* lỗi 3 vòng (mô hình CHARGE: tăng duty -> tăng dòng/áp vào pin) */
    float ei = cmd->i_set - i_meas;
    float ev = cmd->v_set - v_meas;
    float p_meas = v_meas * i_meas;
    float ep = (cmd->p_set > 0.0f) ? (cmd->p_set - p_meas) : 1e30f;

    float dcc = pi_out(&c->cc, ei);
    float dcv = pi_out(&c->cv, ev);
    float dcp = (cmd->p_set > 0.0f) ? pi_out(&c->cp, ep) : 1e30f;

    /* min-select: vòng nào đòi duty NHỎ NHẤT đang giới hạn -> nó cầm lái */
    float duty = dcc; int sel = 0;
    if (dcv < duty){ duty = dcv; sel = 1; }
    if (dcp < duty){ duty = dcp; sel = 2; }
    duty = clampf(duty, 0.0f, 1.0f);

    /* anti-windup: chỉ tích phân vòng được chọn; các vòng khác giữ nguyên */
    if (sel == 0) pi_accum(&c->cc, ei, dt);
    else if (sel == 1) pi_accum(&c->cv, ev, dt);
    else pi_accum(&c->cp, ep, dt);

    c->active = sel; c->duty = duty;
    return duty;
    /* DISCHARGE: cấu trúc đối xứng (dòng/áp đảo dấu theo quy ước van hai chiều);
       map duty->hướng xả ở lớp PWM. Để TODO theo topo cụ thể của anh. */
}

const char *dcdc_mode_name(int a){ return a==0?"CC":a==1?"CV":a==2?"CP":"?"; }
