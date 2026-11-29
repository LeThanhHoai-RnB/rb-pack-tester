/*
 * test_dbc.c — Unit-test engine giải DBC trên PC (gcc, không cần MCU).
 * Build:  gcc -I../inc ../src/dbc_decode.c ../src/dbc_table_example.c test_dbc.c -o test_dbc
 * Chạy:   ./test_dbc
 */
#include "dbc_decode.h"
#include <stdio.h>
#include <string.h>
#include <math.h>

extern const dbc_message_t g_dbc_table[];
extern const uint16_t      g_dbc_table_count;

static int fail = 0;
static void chk(const char *n, float got, float exp) {
    if (fabsf(got - exp) > 0.05f) { printf("  FAIL %s: got %.3f exp %.3f\n", n, got, exp); fail++; }
    else                           printf("  ok   %s = %.3f\n", n, got);
}

int main(void) {
    /* khung pack 0x100: V=700.0, I=-50.0, SOC=75, Tmax=35, mincell=3600 */
    uint8_t d[8]; memset(d,0,8);
    int v = (int)(700.0/0.1);  d[0]=v&0xFF; d[1]=(v>>8)&0xFF;      /* 7000 */
    int i = ((int)(-50.0/0.1)) & 0xFFFF; d[2]=i&0xFF; d[3]=(i>>8)&0xFF; /* -500 */
    d[4] = (int)(75/0.5);       /* 150 */
    d[5] = (uint8_t)(int8_t)35; /* 35 */
    int mv = 3600;              d[6]=mv&0xFF; d[7]=(mv>>8)&0x0F;

    uint16_t total = dbc_total_signals(g_dbc_table, g_dbc_table_count);
    dbc_sig_state_t st[64]; memset(st,0,sizeof(st));
    dbc_decode_frame(g_dbc_table, g_dbc_table_count, 0x100, true, d, 8, st, 1000);

    printf("Decode 0x100:\n");
    chk("PackVoltage", st[0].value, 700.0f);
    chk("PackCurrent", st[1].value, -50.0f);
    chk("SOC",         st[2].value, 75.0f);
    chk("MaxCellTemp", st[3].value, 35.0f);
    chk("MinCellmV",   st[4].value, 3600.0f);

    printf("Flags PackVoltage: received=%d valid=%d\n",
           !!(st[0].flags&DBC_FLAG_RECEIVED), !!(st[0].flags&DBC_FLAG_VALID));

    /* stale sau timeout */
    dbc_mark_stale(g_dbc_table, g_dbc_table_count, st, 1000 + 300);
    printf("Sau 300ms: stale=%d\n", !!(st[0].flags&DBC_FLAG_STALE));

    printf(fail ? "\n== CO LOI ==\n" : "\n== PASS ==\n");
    return fail ? 1 : 0;
}
