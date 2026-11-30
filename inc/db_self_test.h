#pragma once
/* Self-test DBC: kiểm decode C khớp giá trị expected (sinh từ Python).
 * Cách dùng trong main() ở build debug:
 *   if (rb_db_self_test() != 0) { for(;;){} }
 * 0 = pass, >0 = số lỗi. */
int rb_db_self_test(void);
