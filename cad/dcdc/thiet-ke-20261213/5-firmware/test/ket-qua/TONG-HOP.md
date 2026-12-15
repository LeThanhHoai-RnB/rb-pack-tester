# Tổng hợp kết quả test firmware DC→DC

Sinh bởi `test/run_all.py` lúc 13/12/2026 17:42. Mọi số là **mô phỏng trên máy tính** (mã C thật + mô hình mạch), chưa có số đo trên chip.

| Việc | Kết quả | Thời gian | Dòng cuối |
|---|---|---|---|
| `gen_params` | đạt | 0 s | par_table.h: 155 tham so |
| `gen_dbc` | đạt | 0 s | da sinh rb_dcdc.dbc (4 kenh) va bang-ban-tin.md |
| `build_host` | đạt | 1 s | khong co canh bao (-Wall -Wextra) |
| `build_arm` | đạt | 2 s |   25756	      8	   2532	  28296	   6e88	(TOTALS) |
| `test_pwm` | đạt | 0 s | == test_pwm: 3 / 3 dat (0.0 s) |
| `test_can` | đạt | 1 s | == test_can: 5 / 5 dat (0.8 s) |
| `test_seq_STK` | đạt | 13 s | == test_seq [STK]: 22 / 22 dat (12.6 s) |
| `run_closed_loop_STK` | đạt | 10 s | == run_closed_loop [STK]: 11 / 11 dat (9.4 s) |
| `run_bus4_STK` | đạt | 3 s | == run_bus4 [STK]: 5 / 5 dat (2.9 s) |
| `run_with_acdc_STK` | đạt | 18 s | KET LUAN: DAT - AC->DC van RUN, khong loi, sau khi DC/DC khoa xung tuc thi o 50 kW |
| `run_with_acdc_STK_xa` | đạt | 17 s | KET LUAN: DAT - AC->DC van RUN, khong loi, sau khi DC/DC khoa xung tuc thi o 50 kW |
