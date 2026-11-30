#ifndef RB_DB_TEST_VECTORS_H
#define RB_DB_TEST_VECTORS_H
/* ---------------------------------------------------------------------------
 * db_test_vectors.h — test vector DÙNG CHUNG cho self-test C (firmware + host).
 * Giá trị expected được sinh/kiểm từ Python (dbc_tool.py + bms_sim.py), nên
 * self-test này chính là phép so sánh "decode C == decode Python" trên cùng khung.
 * ------------------------------------------------------------------------- */
#include "dbc_engine.h"
#include "dbc_table.h"

typedef struct {
    const rb_dbc_message_t *msg;
    uint8_t                data[8];
    double                 expected[8];
    int                    num_expected;
} rb_test_vector_t;

static const rb_test_vector_t s_db_test_vectors[] = {
    /* 0x100 status/heartbeat/soc */
    { &s_msg_RB_BmsStatus,
      {0x01, 0x00, 0x20, 0x03, 0x00, 0x00, 0x00, 0x00},
      {1.0, 0.0, 80.0}, 3 },

    /* 0x101 pack_voltage (Motorola big-endian) + pack_current (signed Motorola) */
    { &s_msg_RB_PackVoltCurr,
      {0xCB, 0x20, 0x00, 0x64, 0x00, 0x00, 0x00, 0x00},
      {52.0, 10.0}, 2 },

    /* 0x102 nhiệt độ (signed, offset -40) */
    { &s_msg_RB_PackTemp,
      {0x41, 0x40, 0x42, 0x00, 0x00, 0x00, 0x00, 0x00},
      {25.0, 24.0, 26.0}, 3 },

    /* 0x110 cell 0..3 (16-bit Intel) */
    { &s_msg_RB_CellVolt0,
      {0xE0, 0x7E, 0xF4, 0x7E, 0x08, 0x7F, 0xE0, 0x7E},
      {3.248, 3.25, 3.252, 3.248}, 4 },
};

#define RB_DB_TEST_COUNT ((int)(sizeof(s_db_test_vectors) / sizeof(s_db_test_vectors[0])))

/* --- Encode test vector: giá trị vật lý -> khung thô (expected = Python) --- */
typedef struct {
    const rb_dbc_message_t *msg;
    double                  values[8];        /* theo thứ tự signal */
    uint8_t                 expected_bytes[8];/* khung kỳ vọng (Python encode) */
    int                     num_values;
} rb_encode_test_vector_t;

static const rb_encode_test_vector_t s_db_encode_vectors[] = {
    { &s_msg_RB_PackVoltCurr,
      {52.0, 10.0},
      {0xCB, 0x20, 0x00, 0x64, 0x00, 0x00, 0x00, 0x00}, 2 },

    { &s_msg_RB_BmsStatus,
      {1.0, 0.0, 80.0},
      {0x01, 0x00, 0x20, 0x03, 0x00, 0x00, 0x00, 0x00}, 3 },

    { &s_msg_RB_PackTemp,
      {25.0, 24.0, 26.0},
      {0x41, 0x40, 0x42, 0x00, 0x00, 0x00, 0x00, 0x00}, 3 },
};

#define RB_DB_ENCODE_COUNT ((int)(sizeof(s_db_encode_vectors) / sizeof(s_db_encode_vectors[0])))

#endif /* RB_DB_TEST_VECTORS_H */
