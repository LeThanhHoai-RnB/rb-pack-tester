/*
 * test_wire.c — kiểm wire_parse_profile khớp định dạng host (proto.py). OS-free.
 * Build: gcc -Iinc -I../firmware-bridge/inc src/host_server.c src/step_engine.c test/test_wire.c -o test_wire
 */
#include "host_server.h"
#include <stdio.h>
#include <string.h>

uint32_t ctl_now_ms(void){ return 0; }  /* step_engine cần, không dùng ở đây */

static void put_f(uint8_t *b, float f){ uint32_t u; memcpy(&u,&f,4);
    b[0]=u&0xFF; b[1]=(u>>8)&0xFF; b[2]=(u>>16)&0xFF; b[3]=(u>>24)&0xFF; }
static void put_u32(uint8_t *b, uint32_t u){ b[0]=u&0xFF;b[1]=(u>>8)&0xFF;b[2]=(u>>16)&0xFF;b[3]=(u>>24)&0xFF; }
static void put_i16(uint8_t *b, int16_t v){ uint16_t u=(uint16_t)v; b[0]=u&0xFF;b[1]=(u>>8)&0xFF; }

int main(void){
    uint8_t p[2 + 2*WIRE_STEP_SIZE]; int o=0;
    p[o++]=1;    /* ch=1 */
    p[o++]=2;    /* 2 steps */
    /* step0: CC target=10, vcut=750, icut=1, dur=0, loop_to=0, loop_count=0 */
    p[o++]=STEP_CC; put_f(p+o,10.0f);o+=4; put_f(p+o,750.0f);o+=4; put_f(p+o,1.0f);o+=4;
    put_u32(p+o,0);o+=4; put_i16(p+o,0);o+=2; put_i16(p+o,0);o+=2;
    /* step1: REST dur=5000 */
    p[o++]=STEP_REST; put_f(p+o,0);o+=4; put_f(p+o,0);o+=4; put_f(p+o,0);o+=4;
    put_u32(p+o,5000);o+=4; put_i16(p+o,0);o+=2; put_i16(p+o,0);o+=2;

    test_step_t steps[8]; int ch=-1;
    int n = wire_parse_profile(p, o, &ch, steps, 8);
    int fail=0;
    #define CHK(c) do{ if(!(c)){ printf("FAIL %s\n",#c); fail++; } }while(0)
    CHK(n==2); CHK(ch==1);
    CHK(steps[0].type==STEP_CC); CHK(steps[0].target==10.0f); CHK(steps[0].v_cutoff==750.0f);
    CHK(steps[1].type==STEP_REST); CHK(steps[1].duration_ms==5000);
    printf(fail?"== CO LOI ==\n":"== PASS ==\n");
    return fail?1:0;
}
