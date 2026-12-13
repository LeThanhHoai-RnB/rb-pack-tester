### Ung dung P/Q, kich ban `nguon-yeu`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 1100 V + 0.5 Ohm, gioi han 20 A.

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2501 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0xA00, lenh P bi bop boi cua so ap bus trong 1010 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +23.12 | +1.05 | +23.01 | 33.6 | 1.12 | 52 | 1150.7 |
| -50 | +0 | -20.87 | +0.97 | -20.97 | 30.0 | 1.31 | 45 | 1048.3 |
| -40 | +30 | -20.80 | +31.01 | -20.97 | 52.5 | 0.82 | 75 | 1048.3 |
| +0 | -30 | +0.04 | -29.03 | -0.12 | 42.8 | 0.77 | 74 | 1099.9 |
| +50 | +30 | +23.18 | +31.14 | +23.01 | 55.1 | 0.86 | 79 | 1150.7 |

Tu luc Ready: bus 1048 .. 1151 V, dong L1 dinh 80 A, nua bus lon nhat 580 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

