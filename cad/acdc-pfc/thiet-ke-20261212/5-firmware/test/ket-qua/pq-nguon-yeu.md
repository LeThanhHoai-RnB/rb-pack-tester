### Ung dung P/Q, kich ban `nguon-yeu`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 880 V + 0.5 Ohm, gioi han 20 A.

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0xA00, lenh P bi bop boi cua so ap bus trong 1064 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +18.50 | +1.01 | +18.44 | 26.8 | 1.41 | 40 | 922.1 |
| -50 | +0 | -16.70 | +0.99 | -16.75 | 24.0 | 1.41 | 37 | 837.4 |
| -40 | +30 | -16.61 | +30.99 | -16.75 | 49.5 | 0.74 | 70 | 837.3 |
| +0 | -30 | +0.10 | -28.98 | -0.01 | 42.8 | 0.80 | 69 | 880.0 |
| +50 | +30 | +18.57 | +31.09 | +18.44 | 51.4 | 0.92 | 74 | 922.1 |

Tu luc Ready: bus 837 .. 923 V, dong L1 dinh 74 A, nua bus lon nhat 467 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

