### Ung dung P/Q, kich ban `nguon-yeu`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 880 V + 0.5 Ohm, gioi han 20 A.

- t = 2801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 3401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0xA00, lenh P bi bop boi cua so ap bus trong 1063 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +18.50 | +0.99 | +18.44 | 26.8 | 1.53 | 40 | 922.1 |
| -50 | +0 | -16.68 | +0.98 | -16.75 | 24.0 | 1.45 | 37 | 837.4 |
| -40 | +30 | -16.60 | +30.99 | -16.75 | 49.5 | 0.73 | 71 | 837.3 |
| +0 | -30 | +0.09 | -28.98 | -0.01 | 42.7 | 0.82 | 69 | 880.0 |
| +50 | +30 | +18.57 | +31.08 | +18.44 | 51.4 | 0.78 | 74 | 922.1 |

Tu luc Ready: bus 837 .. 923 V, dong L1 dinh 74 A, nua bus lon nhat 466 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

