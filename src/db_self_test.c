/* Self-test firmware (bare-metal, KHÔNG stdio): trả về số lỗi. */
#include "db_self_test.h"
#include "db_test_vectors.h"

static double rb_abs(double x) { return x < 0.0 ? -x : x; }

int rb_db_self_test(void)
{
    int fails = 0;

    /* decode check: C decode == expected (sinh từ Python) */
    for (int t = 0; t < RB_DB_TEST_COUNT; t++) {
        const rb_test_vector_t *v = &s_db_test_vectors[t];
        double out[8];
        rb_dbc_decode_message(v->msg, v->data, 8, out);
        for (int i = 0; i < v->num_expected; i++) {
            if (rb_abs(out[i] - v->expected[i]) > 0.001) {
                fails++;
            }
        }
    }

    /* encode check: C encode == bytes kỳ vọng (Python encode) */
    for (int t = 0; t < RB_DB_ENCODE_COUNT; t++) {
        const rb_encode_test_vector_t *v = &s_db_encode_vectors[t];
        uint8_t buf[8] = {0};
        rb_dbc_encode_message(v->msg, v->values, buf, 8);
        for (int i = 0; i < v->msg->dlc; i++) {
            if (buf[i] != v->expected_bytes[i]) {
                fails++;
            }
        }
    }

    return fails;
}
