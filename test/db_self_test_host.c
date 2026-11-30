/* Self-test HOST (chạy trên PC): in từng giá trị decode/encode + PASS/FAIL.
 * Build: tcc -I inc -I generated -I test test/db_self_test_host.c src/dbc_engine.c
 * Chạy và so với `python dbc_tool.py decode ...` trên cùng khung. */
#include <stdio.h>
#include "db_test_vectors.h"

static double rb_abs(double x) { return x < 0.0 ? -x : x; }

static int run_decode_tests(void)
{
    int fails = 0;
    for (int t = 0; t < RB_DB_TEST_COUNT; t++) {
        const rb_test_vector_t *v = &s_db_test_vectors[t];
        double out[8];
        rb_dbc_decode_message(v->msg, v->data, 8, out);

        printf("[decode] 0x%03X %s:", v->msg->can_id, v->msg->name);
        for (int i = 0; i < v->num_expected; i++) {
            int ok = rb_abs(out[i] - v->expected[i]) <= 0.001;
            if (!ok) fails++;
            printf(" %s=%.6f(exp %.6f)%s",
                   v->msg->signals[i].name, out[i], v->expected[i],
                   ok ? "" : " [FAIL]");
        }
        printf("\n");
    }
    return fails;
}

static int run_encode_tests(void)
{
    int fails = 0;
    for (int t = 0; t < RB_DB_ENCODE_COUNT; t++) {
        const rb_encode_test_vector_t *v = &s_db_encode_vectors[t];
        uint8_t buf[8] = {0};
        rb_dbc_encode_message(v->msg, v->values, buf, 8);

        printf("[encode] 0x%03X %s: ", v->msg->can_id, v->msg->name);
        int ok = 1;
        for (int i = 0; i < v->msg->dlc; i++) {
            if (buf[i] != v->expected_bytes[i]) { ok = 0; fails++; }
        }
        for (int i = 0; i < v->msg->dlc; i++) printf("%02X ", buf[i]);
        printf("-> %s\n", ok ? "OK" : "[FAIL] (expected:");
        if (!ok) {
            for (int i = 0; i < v->msg->dlc; i++) printf("%02X ", v->expected_bytes[i]);
            printf(")");
        }
    }
    return fails;
}

int main(void)
{
    int fails = run_decode_tests() + run_encode_tests();
    printf("%s: %d failures\n", fails == 0 ? "ALL PASS" : "FAIL", fails);
    return fails == 0 ? 0 : 1;
}
