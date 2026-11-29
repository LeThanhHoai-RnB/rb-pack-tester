/*
 * test_dbc_pack.c — kiểm giải mã DBC pack mẫu (PC gcc). CLEAN-ROOM (Red-Blue).
 * Build: gcc -Iinc src/dbc_decode.c src/dbc_pack_sample.c test/test_dbc_pack.c -lm -o test_dbc_pack
 */
#include "dbc_decode.h"
#include "pack_sig.h"
#include <stdio.h>
#include <string.h>
#include <math.h>

extern const dbc_message_t g_dbc_table[];
extern const uint16_t      g_dbc_table_count;

static int fails=0;
static void chk(const char *n, float got, float exp){
    if (fabsf(got-exp)>0.05f){ printf("  FAIL %s: %.3f != %.3f\n",n,got,exp); fails++; }
    else printf("  ok %s = %.3f\n",n,got);
}

int main(void){
    dbc_sig_state_t st[PS_SIGNAL_COUNT]; memset(st,0,sizeof(st));
    uint8_t d[8];

    /* 0x100 PackState: V=720 I=-30 SOC=80 SOH=95 */
    memset(d,0,8);
    int v=(int)(720.0/0.1); d[0]=v&0xFF; d[1]=(v>>8)&0xFF;
    int i=((int)(-30.0/0.1))&0xFFFF; d[2]=i&0xFF; d[3]=(i>>8)&0xFF;
    int soc=(int)(80.0/0.01); d[4]=soc&0xFF; d[5]=(soc>>8)&0xFF;
    d[6]=95;
    dbc_decode_frame(g_dbc_table,g_dbc_table_count,0x100,true,d,8,st,1000);
    chk("PackVoltage", st[PS_PACK_V].value, 720.0f);
    chk("PackCurrent", st[PS_PACK_I].value, -30.0f);
    chk("SOC",         st[PS_SOC].value, 80.0f);
    chk("SOH",         st[PS_SOH].value, 95.0f);

    /* 0x101 Limits: CCL=150 DCL=200 Vmax=750 Vmin=550 */
    memset(d,0,8);
    int ccl=(int)(150.0/0.1); d[0]=ccl&0xFF; d[1]=(ccl>>8)&0xFF;
    int dcl=(int)(200.0/0.1); d[2]=dcl&0xFF; d[3]=(dcl>>8)&0xFF;
    int vmx=(int)(750.0/0.1); d[4]=vmx&0xFF; d[5]=(vmx>>8)&0xFF;
    int vmn=(int)(550.0/0.1); d[6]=vmn&0xFF; d[7]=(vmn>>8)&0xFF;
    dbc_decode_frame(g_dbc_table,g_dbc_table_count,0x101,true,d,8,st,1000);
    chk("CCL", st[PS_CCL].value, 150.0f);
    chk("DCL", st[PS_DCL].value, 200.0f);
    chk("VmaxCharge", st[PS_VMAX_CHG].value, 750.0f);

    /* 0x104 Status: HV=1, ContactorPos=1, ChargeAllow=1, Iso=1500, HB=42 */
    memset(d,0,8);
    d[0]=0x01|0x04|0x40;          /* HV_Status=1, bit2 ContPos, bit6 ChgAllow */
    int iso=1500; d[3]=iso&0xFF; d[4]=(iso>>8)&0xFF;   /* start24 len16 -> byte3,4 */
    d[5]=42;                      /* Heartbeat start40 -> byte5 */
    dbc_decode_frame(g_dbc_table,g_dbc_table_count,0x104,true,d,8,st,1000);
    chk("HV_Status", st[PS_HV_STATUS].value, 1.0f);
    chk("ContactorPos", st[PS_CONT_POS].value, 1.0f);
    chk("ChargeAllow", st[PS_CHG_ALLOW].value, 1.0f);
    chk("Isolation kOhm", st[PS_ISO_KOHM].value, 1500.0f);
    chk("Heartbeat", st[PS_HEARTBEAT].value, 42.0f);

    printf(fails?"\n== CO LOI ==\n":"\n== PASS ==\n");
    return fails?1:0;
}
